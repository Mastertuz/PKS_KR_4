# KR_4 - Tourist Guide

ASP.NET Core MVC practice project based on "Помощь по практике №4.pptx".

## What is included

- `City` and `Attraction` models
- `TourGuideContext` with EF Core and seed data
- `CitiesController` and `AttractionsController`
- Razor views for city list, city details and attraction details
- CSS styling in `wwwroot/css/site.css`

## How to run in Rider

1. Open the folder `KR_4` or the file `KR_4.csproj`.
2. Restore NuGet packages.
3. Open the built-in terminal and run:

```powershell
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

4. Open the URL printed by ASP.NET Core.

## Notes

- The project uses LocalDB by default.
- If LocalDB is unavailable on your machine, replace the connection string in `appsettings.json`.
