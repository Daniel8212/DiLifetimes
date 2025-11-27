# DiLifetimesDemo
Demo project for Service Lifetimes (Transient, Scoped, Singleton) in ASP.NET Core (.NET 8)

## Run
- Open `DiLifetimesDemo.sln` in Visual Studio
- Set DiLifetimesDemo as startup project and run (F5)
- Open Swagger at: `https://localhost:{port}/swagger` or visit `/`

## Endpoints
- GET /api/diagnostics/lifetimes
- GET /api/scopes/compare
- GET /api/singletons/safe-scoped

## Sample curl
curl -k https://localhost:5001/api/diagnostics/lifetimes
