Instructions to add EF Core migrations and apply them.

1. Add EF Core tools and design packages if missing:
   dotnet add package Microsoft.EntityFrameworkCore.Design
   dotnet add package Microsoft.EntityFrameworkCore.SqlServer

2. Add a first migration:
   dotnet ef migrations add InitialCreate

3. Update the database:
   dotnet ef database update

4. Alternative: call context.Database.Migrate() on startup instead of EnsureCreated() to apply migrations at runtime.

Notes:
- Ensure the project with the DbContext is the startup project when running dotnet ef.
- If using Visual Studio, open Package Manager Console and run Add-Migration InitialCreate; Update-Database.
