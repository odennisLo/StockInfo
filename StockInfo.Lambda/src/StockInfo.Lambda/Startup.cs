using Microsoft.AspNetCore.Mvc;
using StockInfo.Lambda.Filters;
using StockInfo.Lambda.Interfaces.Repositories;
using StockInfo.Lambda.Interfaces.Services;
using StockInfo.Lambda.Middleware;
using StockInfo.Lambda.Models;
using StockInfo.Lambda.Repositories;
using StockInfo.Lambda.Services;

namespace StockInfo.Lambda;

public class Startup(IConfiguration configuration)
{
    public IConfiguration Configuration { get; } = configuration;

    // This method gets called by the runtime. Use this method to add services to the container
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers(options => { options.Filters.Add<ApiResponseFilter>(); });
        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState
                    .Where(entry => entry.Value?.Errors.Count > 0)
                    .Select(entry => $"{entry.Key}: {string.Join(", ", entry.Value?.Errors.Select(error => error.ErrorMessage) ?? Array.Empty<string>())}")
                    .ToArray();

                var error = new ApiError("VALIDATION_ERROR", string.Join(" | ", errors));
                return new BadRequestObjectResult(error);
            };
        });

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
        services.AddMemoryCache();
        services.AddHttpClient<IStockRepository, TwseStockRepository>();

        services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
        services.AddScoped<IStockService, StockService>();
        services.AddScoped<IOrderService, OrderService>();
    }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseMiddleware<ExceptionHandlingMiddleware>();

        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseHttpsRedirection();

        app.UseRouting();

        app.UseMiddleware<ApiKeyMiddleware>();

        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
            endpoints.MapGet("/",
                async context =>
                {
                    await context.Response.WriteAsync("Welcome to running ASP.NET Core on AWS Lambda");
                });
        });
    }
}