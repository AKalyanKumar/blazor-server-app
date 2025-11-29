# Blazor Server App (sample)

This is a scaffolded Blazor Server app with:
- .NET 8 target (change to your installed SDK if needed)
- EF Core with SQLite (app.db)
- Simple Employee CRUD page (Pages/Employees.razor)

How to run:
1. Install .NET 8 SDK (or change TargetFramework in .csproj to your installed SDK).
2. From the project folder run:
   dotnet restore
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   dotnet run
3. Open https://localhost:5001 in your browser.

Notes:
- The Program.cs will apply migrations on startup; if you prefer manual migrations, remove the migration block.
- This is a minimal template for cloning and extending. Add Authentication, Authorization, APIs, and components as needed.
