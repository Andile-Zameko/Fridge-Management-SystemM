# Fridge Management System

ASP.NET Core MVC application targeting .NET 8.

## Run locally

1. Install the .NET 8 SDK.
2. Set the database connection string in your environment as
   `ConnectionStrings__Conn`. Do not commit credentials to `appsettings.json`.
3. Restore and run the project:

   ```powershell
   dotnet restore FridgeManagementSystem/FridgeManagementSystem.csproj
   dotnet run --project FridgeManagementSystem/FridgeManagementSystem.csproj
   ```

The public source copy intentionally does not include database credentials.
