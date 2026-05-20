# StudentManagementAPI

ASP.NET Core Web API sample that manages students using Entity Framework Core,
SQL Server, Repository Pattern, and a Service Layer.

## Run locally

1. Update `StudentManagementAPI/appsettings.json` with your SQL Server details.
2. Apply the initial migration:

   ```bash
   dotnet ef database update --project StudentManagementAPI
   ```

3. Start the API:

   ```bash
   dotnet run --project StudentManagementAPI
   ```

Swagger is available at `/swagger` in the development environment.
