# CoreBankingMiniSystem

A multi-layered core banking and fund-transfer engine built on **.NET 10**, **ASP.NET Core**, **Entity Framework Core**, and **SQL Server**. The solution demonstrates transactional consistency, optimistic concurrency control, pluggable fee calculation rules, JWT-secured REST endpoints, legacy WCF service contracts, and an interactive MVC operations portal.

![Operations Portal Preview](screenshot.png)

## Solution Architecture

The repository is structured into six decoupled projects following Clean Architecture and SOLID principles:

* **`Banking.Domain`** — Core domain entities (`Account`, `TransactionLog`), service abstractions (`ITransferService`), and fee strategy contracts (`IFeeCalculationStrategy`) with zero external infrastructure dependencies.
* **`Banking.Infrastructure`** — Entity Framework Core `DbContext`, SQL Server persistence, database migrations, and `TransferService` implementing `ReadCommitted` transactions alongside `RowVersion` optimistic concurrency checks.
* **`Banking.Api`** — RESTful Web API exposing token issuance, fund execution, and account statement queries, protected via JWT Bearer authentication and centralized exception handling middleware.
* **`Banking.Web`** — ASP.NET Core MVC client portal providing an interface for acquiring bearer tokens, executing internal or interbank (Paya) transfers, and inspecting transaction logs with XSS-safe DOM rendering.
* **`Banking.LegacyWcf`** — WCF service contracts (`[ServiceContract]`, `[OperationContract]`, `[DataContract]`) modeling legacy SOAP/SOA balance inquiry integration.
* **`Banking.Tests`** — Automated unit test suite built with **xUnit** and EF Core In-Memory provider verifying overdraft protection, fee deductions, and ledger balance updates.

## Key Engineering Highlights

* **Data Integrity & Concurrency:** Fund transfers execute inside explicit database transactions (`IsolationLevel.ReadCommitted`) paired with SQL Server `[Timestamp]` (`RowVersion`) tokens to prevent race conditions and negative balances under concurrent requests.
* **Extensible Fee Engine (Open/Closed Principle):** Transfer fees are resolved dynamically via `IEnumerable<IFeeCalculationStrategy>` (`InternalTransferFeeStrategy` and `PayaTransferFeeStrategy`), allowing new settlement rails to be added without modifying core transfer orchestration.
* **Defense-in-Depth Security:**
  * Bearer JWT validation (`Issuer`, `Audience`, `Lifetime`, and `SigningKey` checks).
  * Strict input validation via `DataAnnotations` and regex account-number constraints.
  * Parameterized EF Core queries preventing SQL injection.
  * Sanitized exception responses via `GlobalExceptionMiddleware` so stack traces never leak to callers.
  * DOM manipulation using `textContent` instead of `innerHTML` in the MVC client to eliminate XSS vectors.

## Tech Stack

| Layer | Technology |
| :--- | :--- |
| Runtime & Language | .NET 10, C# 13 |
| Web & API | ASP.NET Core Web API, ASP.NET Core MVC, Swagger / OpenAPI |
| Data Access | Entity Framework Core 10, SQL Server (LocalDB) |
| Legacy Integration | WCF / `System.ServiceModel.Primitives` |
| Security | `Microsoft.AspNetCore.Authentication.JwtBearer` |
| Testing | xUnit, `Microsoft.EntityFrameworkCore.InMemory` |

## Getting Started

### Prerequisites

* Visual Studio 2022 / 2026 (with ASP.NET and web development + Data storage workloads)
* .NET 10 SDK
* SQL Server or SQL Server LocalDB

### 1. Configure Connection String & JWT Settings

Update `Banking.Api/appsettings.json` if your SQL Server instance differs from LocalDB:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CoreBankingPracticeDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "ReplaceWithYourOwn256BitSecretKeyHere!",
    "Issuer": "CoreBankingApi",
    "Audience": "CoreBankingClients"
  }
}
```

### 2. Apply Database Migrations

In Visual Studio, open **Package Manager Console**, set **Default project** to `Banking.Infrastructure`, and run:

```powershell
Update-Database -StartupProject Banking.Api
```

The initial migration seeds two active test accounts (`1001001001` with `50,000,000` IRR and `2002002002` with `10,000,000` IRR).

### 3. Run the Solution

1. Right-click the solution in **Solution Explorer** and select **Configure Startup Projects**.
2. Choose **Multiple startup projects** and set both `Banking.Api` and `Banking.Web` to **Start**.
3. Ensure `API_BASE` in `Banking.Web/Views/Home/Index.cshtml` matches the local port defined in `Banking.Api/Properties/launchSettings.json`.
4. Press `F5` to launch both services.

## API Reference

| Method | Endpoint | Auth | Description |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/transfers/token` | Anonymous | Issues a signed JWT for test credentials (`admin` / `Bank@1234`) |
| `POST` | `/api/transfers` | Bearer JWT | Executes an atomic transfer (`Internal` or `Paya`) with fee calculation |
| `GET` | `/api/transfers/statement/{accountNumber}` | Bearer JWT | Returns the latest 20 ledger entries for the specified account |

## Running Tests

Open **Test > Run All Tests** in Visual Studio, or execute via CLI:

```bash
dotnet test CoreBankingMiniSystem.slnx
```

## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details. 