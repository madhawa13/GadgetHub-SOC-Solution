# The Gadget Hub - SOC/SOA Solution

## Overview
The Gadget Hub is a Service-Oriented Computing (SOC) solution that connects customers with multiple distributors (TechWorld, ElectroCom, and Gadget Central) to find the best prices and availability for gadgets.

## Architecture

### Microservices Architecture
- **Product Catalog Service** - Manages product information and catalog
- **Quotation Service** - Handles distributor quotation requests and comparisons
- **Order Management Service** - Manages customer orders and order lifecycle
- **Distributor Integration Service** - Interfaces with external distributor APIs
- **Notification Service** - Handles customer communications and updates
- **API Gateway** - Single entry point with routing, authentication, and rate limiting

### Technology Stack
- **.NET 8** - Core framework for all services
- **ASP.NET Core Web API** - RESTful API implementation
- **Entity Framework Core** - Data access layer
- **SQL Server** - Primary database
- **Redis** - Caching and session management
- **RabbitMQ** - Message queuing for async communication
- **Docker** - Containerization
- **Swagger/OpenAPI** - API documentation

## Business Process Flow

1. **Customer Order** → Customer browses and adds items to cart
2. **Quotation Request** → System requests quotes from all distributors
3. **Distributor Response** → Each distributor returns price, stock, delivery time
4. **Quotation Comparison** → System selects best option(s)
5. **Order Placement** → Order placed with chosen distributor(s)
6. **Order Confirmation** → Distributor confirms with order ID
7. **Customer Notification** → Customer updated with status and tracking

## SOC/SOA Benefits

### Maintainability
- **Independent Services** - Each service can be updated without affecting others
- **Clear Separation of Concerns** - Business logic isolated by domain
- **Modular Design** - Easy to modify or replace individual components

### Scalability
- **Horizontal Scaling** - Scale individual services based on demand
- **Load Distribution** - Distribute load across service instances
- **Resource Optimization** - Allocate resources where needed most

### Flexibility
- **Technology Diversity** - Different services can use different technologies
- **Easy Integration** - Simple to add new distributors or channels
- **Business Agility** - Quick adaptation to changing business requirements

## Getting Started

### Prerequisites
- .NET 8 SDK
- SQL Server (LocalDB or full instance)
- Docker Desktop (optional)
- Visual Studio 2022 or VS Code

### Running the Solution
1. Clone the repository
2. Restore NuGet packages: `dotnet restore`
3. Update database: `dotnet ef database update`
4. Run services: `dotnet run` (each service)
5. Access API Gateway: `https://localhost:7000`

## Testing Strategy
- **Unit Tests** - Individual service logic testing
- **Integration Tests** - Service-to-service communication testing
- **Functional Tests** - End-to-end business process testing
- **Performance Tests** - Load and stress testing

## Deployment Options
- **Container Orchestration** - Kubernetes or Docker Swarm
- **Cloud Services** - Azure Container Apps or AWS ECS
- **Microservices Platform** - Service Fabric or Istio
