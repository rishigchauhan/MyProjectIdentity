# ASP.NET Core Identity: role-based access demo

An **ASP.NET Core 8 MVC** app that shows how to protect pages by **role** with **ASP.NET Core Identity**. Four roles, six seeded demo users, and one page per role, so you can log in as each user and see exactly what they can and can't open.

![.NET 8](https://img.shields.io/badge/.NET-8-512BD4) ![ASP.NET Core Identity](https://img.shields.io/badge/ASP.NET%20Core-Identity-512BD4) ![SQL Server](https://img.shields.io/badge/SQL%20Server-LocalDB-CC2927) ![License: MIT](https://img.shields.io/badge/license-MIT-green)

## Who can open what

| Page | Admin | Manager | Editor | Viewer |
|---|:-:|:-:|:-:|:-:|
| `/Admin/Dashboard` | ✅ | ❌ | ❌ | ❌ |
| `/Manager/Users` | ✅ | ✅ | ❌ | ❌ |
| `/Editor/Content` | ✅ | ✅ | ✅ | ❌ |
| `/Viewer/Reports` | ✅ | ✅ | ✅ | ✅ |

Opening a page your role doesn't allow sends you to an *Access denied* page. It's done with `[Authorize(Roles = "...")]` on each controller.

## Demo users

These are created automatically on first run. They are demo accounts for local testing only.

| Email | Role |
|---|---|
| admin@demo.com | Admin |
| manager@demo.com | Manager |
| editor1@demo.com, editor2@demo.com | Editor |
| viewer1@demo.com, viewer2@demo.com | Viewer |

Password for all of them: `Demo@123`

## Run it

**You need:** .NET 8 SDK and SQL Server LocalDB (comes with Visual Studio). To use another SQL Server, change `ConnectionStrings:DefaultConnection` in `appsettings.json`.

```bash
cd MyProjectIdentity
dotnet run
```

The database is created and seeded on startup (`EnsureCreated` + `DbInitializer`), so there are no migration steps.

## What's inside

- `Data/DbInitializer.cs`: creates the roles and demo users
- `Controllers/*Controller.cs`: one controller per role, each with its `[Authorize]` rule
- `Controllers/AccountController.cs`: login, logout, access denied
- Password rules (digit, upper, lower, symbol, 6+ characters) in `Program.cs`

## License

[MIT](LICENSE)
