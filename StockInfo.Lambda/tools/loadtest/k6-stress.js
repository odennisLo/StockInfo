import http from "k6/http";
import { check, sleep } from "k6";

export const options = {
  stages: [
    { duration: "30s", target: 20 },
    { duration: "30s", target: 50 },
    { duration: "30s", target: 100 },
    { duration: "30s", target: 0 }
  ]
};

const baseUrl = __ENV.BASE_URL || "http://localhost:5000";
const apiKey = __ENV.API_KEY || "";

export default function () {
  const headers = apiKey ? { "X-Api-Key": apiKey } : {};

  const listRes = http.get(`${baseUrl}/api/v1/stocks?symbol=2330&page=1&pageSize=1`, { headers });
  check(listRes, { "list status 200": (r) => r.status === 200 });

  const detailRes = http.get(`${baseUrl}/api/v1/stocks/2330`, { headers });
  check(detailRes, { "detail status 200": (r) => r.status === 200 });

  const payload = JSON.stringify({ symbol: "2330", side: 1, price: 600, quantity: 1 });
  const orderRes = http.post(`${baseUrl}/api/v1/orders`, payload, {
    headers: { ...headers, "Content-Type": "application/json" }
  });
  check(orderRes, { "order status 201": (r) => r.status === 201 });

  sleep(1);
}