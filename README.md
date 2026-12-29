# Smart Secure POS

A Windows desktop point-of-sale application for a retail shop: cashier login with per-user
permissions, a POS screen that builds invoices against product variants, cash sessions
(shifts) with their own invoice numbering, inventory counting, customers and suppliers,
audit logging and a dashboard that surfaces operational alerts. Built with .NET 8, WinForms,
EF Core and SQL Server.

## What the system does

**POS and invoices**

- Product search by name or barcode, variants per product, quantity handling, per-line price
  and cost capture, discount and delivery fee.
- Each invoice stores snapshots of what was sold: product name, variant name, unit price,
  unit cost, and the customer's name, phone and address at the time of the sale, so old
  invoices stay readable after a product is renamed or repriced.
- Stock is decremented when the invoice is created, and the sale is rejected if the variant
  does not have enough quantity.
- Suspend an invoice (park a cart) and complete it later from the suspended invoices list.

**Cash sessions (shifts)**

- Open and close a cash session, transfer a session between cashiers, review shifts, and
  read the session's business date.
- Invoice numbers are issued per session through an `InvoiceNumberCounter` row, so each
  shift has its own sequence.

**Inventory**

- Inventory sessions (stock counts) with session items, so a physical count can be recorded
  and compared against system quantities.
- Products, categories, variants and suppliers, with low-stock alerts on the dashboard.

**Users and permissions**

- Users inherit from `People` (TPT), with a `[Flags] long` permission enum
  (`enPermissions`) covering dashboard, POS, cash session, product, customer, supplier,
  user, audit log and settings operations. A user's permissions are the OR of the granted
  flags, which keeps the check to a bitwise test and the set of permissions in one place.
- Login is validated with FluentValidation; failed logins raise a security alert the
  dashboard shows.

**Audit log**

- `AuditLog` rows with an action enum (POS, cash session, user, product and security events
  such as failed login and licence expiry) and a severity level (information, warning,
  critical), indexed by creation date, creating user and reviewing user, plus a viewer form.

**Preferences and localisation**

- Per-user preferences, quick-access variants, UI theme switching (Guna handlers behind an
  interface) and an Arabic/English language manager driven by `LanguageKeys`.

## Architecture

Three projects, one solution (`SmartPOS.slnx`):

| Project | Target | Role |
| --- | --- | --- |
| `SmartPOS_UILayer` | net8.0-windows, WinForms | Forms, DI container, validators, localisation, theme |
| `ServiceLayer` | net8.0 | One service per feature (`InvoiceService`, `SuspendedInvoiceService`, `CashSessionService`, ...) |
| `RepositoryLayer` | net8.0 | EF Core `SmartPOSDbContext`, entities, repositories, DTOs, enums, configurations |

`SmartPOS_UILayer` -> `ServiceLayer` -> `RepositoryLayer`.

Each repository folder holds the entity configuration (`IEntityTypeConfiguration`), the
repository and its interface, plus a `DTOs` folder for the request/response shapes, so a
feature's SQL and its screen never share a raw entity.

Composition is in `SmartPOS_UILayer/Program.cs` using
`Microsoft.Extensions.DependencyInjection`; configuration (connection string, app name,
developer block) comes from `SmartPOS_UILayer/appsettings.json`.

## Stack

- .NET 8, WinForms
- Entity Framework Core 8 with SQL Server provider
- Guna.UI2.WinForms for the UI controls
- FluentValidation for input rules (login, user registration, password change)
- BCrypt.Net-Next for password hashing
- Microsoft.Extensions.Configuration / DependencyInjection

## Engineering decisions worth noting

- **Snapshots instead of joins for history.** Invoice and invoice-item rows carry the names
  and prices as they were at sale time. Reporting a past day does not depend on the current
  product catalogue.
- **Change tracking is switched off for bulk work.** `InvoiceService.AddAsync` turns
  `AutoDetectChanges` off while it assembles the invoice and its items, then turns it back on
  before saving, which avoids the per-item change-detection pass on large carts.
- **Invoice numbering is per cash session**, not global, so a shift can be reconciled on its
  own. The counter row is created with `LastNumber + 1` inside the same unit of work as the
  invoice.
- **Permissions are a bitmask**, not a join table: cheap to check, easy to display, and the
  enum documents the full permission surface in one file.
- **Statuses are enums, not booleans.** Records carry `enRecordStatus` (active, inactive,
  deleted) instead of a set of flags, and the audit log records the action that moved them.
- **Validation sits at the edge.** FluentValidation runs in the UI layer on the request DTOs,
  while the service layer owns the business rules (stock availability, session state).

## How to run

Requirements: Windows, .NET 8 SDK, SQL Server (the committed connection string assumes
`.\SQLEXPRESS` with Windows authentication).

1. Create and seed the database:
   - `Data Base/Full Data Base.sql` creates `SmartPOSDb` and the schema.
   - `Data Base/Fill Data Seed.sql` inserts demo data.
2. Set `ConnectionStrings:SmartPOSDb` in `SmartPOS_UILayer/appsettings.json`.
3. Build and run:

   ```bash
   dotnet build SmartPOS.slnx
   dotnet run --project SmartPOS_UILayer
   ```

4. Log in with a user created by the seed script.

## What is in the database scripts

| Script | Contents |
| --- | --- |
| `Data Base/Full Data Base.sql` | Creates `SmartPOSDb` and 21 tables with their constraints and indexes: `People`, `Users` (TPT child of `People`), `Customers`, `Suppliers`, `UserPreferences`, `BusinessSettings`, `InvoiceNumberCounters`, `Categories`, `Products`, `ProductVariants`, `UserQuickAccessVariants`, `CashSessions`, `Invoices`, `InvoiceItems`, `SuspendedInvoices`, `SuspendedInvoiceItems`, `ReturnedInvoices`, `ReturnedInvoiceItems`, `InventorySessions`, `InventorySessionItems`, `AuditLogs`. Each table is preceded by a comment block explaining its purpose and relationships. |
| `Data Base/Fill Data Seed.sql` | Demo data for every table so the dashboard, POS and audit screens have content on first run. |

The schema is plain DDL: tables, keys and indexes only. There are no stored procedures,
views or triggers, all query logic lives in the repositories.

## Notes

- The licence check is a placeholder: `LicenseHelper.GetRemainingDays()` returns a fixed
  value and is meant to be replaced with real licence storage. The dashboard alert and the
  licence forms that consume it are in place.
- No automated tests in the repository.
- The app is Windows-only by design (WinForms).
