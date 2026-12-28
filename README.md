# Copper Cup API

**Live site:** https://coppercup-demo.runasp.net  
**Swagger:** https://coppercup-demo.runasp.net/swagger

A demo coffee shop: ASP.NET Core 6 Web API with SQL Server, Redis, JWT authentication and Stripe (test mode only).
The compiled Angular site in `Talabat.APis/wwwroot` is served by the same app.
Frontend source: https://github.com/Gouda695/copper-cup-web

This is a portfolio project. Nothing is sold, and only Stripe test keys are accepted.

## Features
- Product catalogue with search, sorting, filtering and paging, cached in Redis
- Registration and login with account lockout
- Redis basket, saved address, checkout and order history
- Card payments in Stripe test mode, checked on the server before an order is marked paid
- Swagger UI at `/swagger`

## Configuration
Set these as environment variables. Never commit real values.

| Variable | Value |
|---|---|
| `ConnectionStrings__DefaultConnection` | SQL Server connection string |
| `ConnectionStrings__IdentityConnection` | May be the same database |
| `ConnectionStrings__RedisConnection` | `host:port,password=...,ssl=true,abortConnect=false` |
| `JWT__Key` | Random string, 32+ characters |
| `JWT__ValidIssuer`, `JWT__ValidAudience` | Site URL and an audience name |
| `ApiBaseUrl`, `FrontBaseUrl` | Site URL (`ApiBaseUrl` ends with `/`) |
| `StripeKeys__SecretKey` | `sk_test_...` |

The database is migrated and seeded on startup. No user accounts are seeded.

## Run
```
dotnet run --project Talabat.APis
```

Test card: `4242 4242 4242 4242`, any future date, any CVC.
