// API URL logic:
// If you want to call backend directly, set API_BASE = "https://localhost:7143/api"
// If you want webpack proxy to handle it, keep API_BASE = "/api"

export const API_BASE = "/api";

async function request(path, opts = {}) {
  const url = `${API_BASE}${path}`;
  const res = await fetch(url, {
    headers: { "Content-Type": "application/json" },
    ...opts,
  });

  const text = await res.text();

  // Detect HTML
  if (text.trim().startsWith("<")) {
    throw new Error(`Backend returned HTML instead of JSON: ${url}`);
  }

  // Parse JSON
  let body = null;
  try {
    body = text ? JSON.parse(text) : null;
  } catch {
    throw new Error(`Invalid JSON from backend: ${url}`);
  }

  if (!res.ok) {
    const err = new Error("API Error");
    err.status = res.status;
    err.body = body;
    throw err;
  }

  return body;
}

export const EmployeesApi = {
  list: (query = {}) => {
    const qs = new URLSearchParams(query).toString();
    return request(`/employees${qs ? "?" + qs : ""}`);
  },
  get: (id) => request(`/employees/${id}`),
  create: (data) =>
    request(`/employees`, {
      method: "POST",
      body: JSON.stringify(data),
    }),
  update: (id, data) =>
    request(`/employees/${id}`, {
      method: "PUT",
      body: JSON.stringify(data),
    }),
  delete: (id) => request(`/employees/${id}`, { method: "DELETE" }),
};
