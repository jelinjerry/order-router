# 🚀 Order Router API

A high-performance .NET 10 Web API designed to route multi-item orders to the most optimal suppliers. It leverages complex eligibility rules—including product categories, geographic coverage, and mail-order capabilities—and applies optimization strategies like **Fewest Shipments** to minimize logistics costs.

---

## 🛠️ Prerequisites

Before you begin, ensure you have the following installed:
- **[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)**
- **[Docker](https://docs.docker.com/get-docker/)** (optional, for containerized deployment)

---

## 🏃 Getting Started

### 1. Run the Project Locally
You can launch the API directly from the repository root using the .NET CLI:

```bash
# Run the API project
dotnet run --project src/OrderRouter.Api/OrderRouter.Api.csproj
```

The API will be available at: **[http://localhost:5125](http://localhost:5125)**

### 2. Interactive API Documentation
When running in `Development` mode, you can explore and test the endpoints using Swagger UI:
- **URL**: [http://localhost:5125/swagger](http://localhost:5125/swagger)

### 3. Running Tests
The project includes a comprehensive suite of unit and integration tests. Run them all from the root:

```bash
# Execute all tests in the solution
dotnet test
```

---

## 🐳 Docker Deployment

### Using Docker Compose (Recommended)
This is the easiest way to get the full environment up and running with all configurations pre-set.

```bash
# Build and start the container
docker compose up --build
```

- **API URL**: `http://localhost:5125`
- **Health Check**: `http://localhost:5125/health`

### Using Docker CLI
If you prefer building and running the image manually:

```bash
# 1. Build the image
docker build -t order-router .

# 2. Run the container
# We map host port 5125 to container port 8080
docker run -p 5125:8080 --name order-router -e ASPNETCORE_ENVIRONMENT=Development order-router
```

---

## 🛣️ API Endpoints

### `POST /api/route`
Routes an order to the most suitable suppliers based on the provided items and customer location.

**Sample Request Body:**
```json
{
  "order_id": "ORD-001",
  "customer_zip": "10015",
  "mail_order": false,
  "items": [
    { "product_code": "WC-STD-001", "quantity": 1 },
    { "product_code": "OX-PORT-024", "quantity": 1 }
  ]
}
```

### `GET /health`
Returns the operational status of the API.

---

## 🏗️ Project Architecture

The solution follows **Clean Architecture** (Onion) principles, ensuring high testability and separation of concerns:

- **`src/OrderRouter.Domain`**: Pure business logic, core entities, enums, and interfaces. No dependencies.
- **`src/OrderRouter.Application`**: Use cases, DTOs, eligibility filters, and routing strategy logic.
- **`src/OrderRouter.Infrastructure`**: Data persistence (CSV parsing), repository implementations, and external configurations.
- **`src/OrderRouter.Api`**: The Presentation layer. Contains Controllers, Middleware, and API-specific configurations.
- **`tests/`**: Contains dedicated test projects for each architectural layer.
- **`data/`**: Source CSV files acting as the system's database for suppliers and products.

---

## 📜 License
This project is for internal use and demonstration purposes.
