# E-Commerce / Healthcare Sample Solution

Short description
A small sample monorepo containing an E-Commerce API and a Healthcare web app. Built with .NET 8 and C# 12, using Entity Framework Core for data access.

Key technologies
- .NET 8
- C# 12
- ASP.NET Core Web APIs
- Entity Framework Core
- SQL Server (or any provider configured in connection string)

Prerequisites
- .NET 8 SDK
- Visual Studio 2022 (or later) with ASP.NET and web development workload
- (Optional) `dotnet-ef` for migrations:

Quick start (Visual Studio)
1. Open the solution in Visual Studio.
2. Set the appropriate project as Startup Project (right-click project > Set as Startup Project).
3. Ensure your connectionstring is configured in `appsettings.json` or secrets (example below).
4. Run the application: __Debug > Start Debugging__ (F5).

Quick start (CLI)
1. Restore and build:
