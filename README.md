# Travel Agency

An academic ASP.NET Core MVC prototype for a travel-agency website, focused on initial domain modeling and identity infrastructure.

## Implemented
- MVC home and privacy pages and shared Razor layout.
- ASP.NET Core Identity backed by SQL Server and EF Core.
- Initial identity schema migration.
- Category, Direction and Tour model definitions with data annotations.

## Stack
C#, .NET 8, ASP.NET Core MVC, Razor, Entity Framework Core, SQL Server, Identity, Bootstrap.

## Local setup
Install .NET 8 and configure a local SQL Server database. Set `ConnectionStrings__DefaultConnection` through the environment or local user secrets.
```bash
dotnet restore
dotnet run --project TravelAgency/TravelAgency.csproj
```
Apply the existing identity migration to your local development database using compatible EF Core tools before using authentication.

## Status
Early prototype. Tour, category and direction models are not yet exposed as an operational catalog through the database context and controllers. Booking, search and payment flows are not implemented. Complete the domain integration and tests before presenting it as a functional travel platform. No runtime testing was performed in this review.
