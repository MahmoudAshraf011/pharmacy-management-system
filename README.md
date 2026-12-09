# Pharmacy Management System

A desktop ERP for pharmacy and medical-supply businesses, built with **C# / .NET 9 / Windows Forms** on top of **Entity Framework Core** and **SQL Server**.

It covers the full daily cycle of a pharmacy: selling at the counter, buying from suppliers, managing stock down to the batch and expiry date, tracking what customers and suppliers owe, and printing the paperwork — plus integrations with Egyptian online-pharmacy marketplaces.

> This repository publishes the form files I wrote for the application, together with screenshots of those screens running. The rest of the project — the data layer, the services, the shared models and the other modules — is proprietary and is not published here.

## What is in this repository

| File | What it is |
| --- | --- |
| `SuppliersForm.cs` / `SuppliersForm.Designer.cs` | Supplier list, add/edit, delete and search |
| `CustomersForm.cs` / `CustomersForm.Designer.cs` | Customer list, add/edit, delete and search |
| `PurchaseInvoiceForm.cs` / `PurchaseInvoiceForm.Designer.cs` | Purchase invoice entry: supplier, items, quantities, prices, discounts and totals |
| `SalesInvoiceForm.cs` / `SalesInvoiceForm.Designer.cs` | Counter sales invoice: customer, items, multi-unit pricing, payment type and totals |
| `SalesInvoicesReportForm.cs` / `SalesInvoicesReportForm.Designer.cs` | Sales invoices report filtered by date, invoice number and item code, with invoice and item details |
| `screenshot-*.jpg` | The running screens, with test data |

These are parts of a much larger solution, not a standalone application. They will not build or run on their own: they call services (`SuppliersService`, `CustomersService`, `SalesService`, `PurchasesService`, `StockService`, …) and a `DbContext` created by `DbConfig`, and they depend on the shared models, the EF Core schema and the rest of the forms. The `Designer.cs` files are the WinForms layout code behind each screen.

The screenshots come from my own test database, so the names, phone numbers, items and amounts in them are test data, not real records.

## My role

I worked on this application at **Codena Digital Solutions**, where I built the following modules on the company's live ERP codebase, in C# and Windows Forms with EF Core and SQL Server.

- **Sales**: counter sales invoicing with multi-unit pricing and unit conversion, batch-aware selling, held invoices, and sales returns.
- **Purchasing**: purchase invoices and purchase returns, supplier ledger entries, supplier balances and supplier price history.
- **Customers**: customer records with opening balances, customer ledger, and account statements.
- **Suppliers**: supplier records with opening balances, supplier ledger, and account statements.
- **Reports**: the reporting screens over sales, purchases, stock and customer/supplier balances.

Other areas of the system, such as batch and expiry-date inventory, stocktaking, employee permissions and the online-pharmacy integrations, were outside my modules.

## Screenshots

Supplier, customer and invoice screens running against the test database:

![Customers list](screenshot-customers.jpg)

![Purchase invoice](screenshot-purchase-invoice.jpg)

![Sales invoice](screenshot-sales-invoice.jpg)

![Sales invoices report](screenshot-sales-report.jpg)

## Features

### Sales & point of sale
- Sales invoicing with multi-unit pricing (box / strip / single unit) and automatic unit conversion
- Batch-aware selling that deducts from the correct expiry batch
- Held (suspended) invoices, invoice picker, and cash-drawer handling
- Sales returns, with the returned quantity going back into its original batch
- 80 mm thermal receipt printing (FastReport template) and configurable print settings
- Share an invoice with the customer over WhatsApp in one click

### Purchasing
- Purchase invoices with lines, discounts, and per-unit prices
- Purchase returns linked to the original invoice
- Automatic supplier ledger entries and supplier balance tracking
- Supplier price history: every price change is recorded so you can see how a supplier's cost moved over time

### Inventory
- Items with groups, units, unit prices, barcodes, and minimum/maximum stock levels
- Stock batches with production and expiry dates, so near-expiry stock is visible and sellable first
- Multiple warehouses and inter-warehouse movement
- Stocktaking (physical count) with adjustment reasons
- Inventory transaction log for every movement in and out

### Customers & suppliers
- Customer and supplier records with opening balances
- Customer and supplier ledgers (debit / credit running balance)
- Account statements for any period
- Customer calls log, customer item groups, and customer offers

### Employees & permissions
- Employee records with properties and job titles
- Role-based permissions (roles, permissions, role-permission mapping) enforced on the UI
- Login screen with hashed user accounts

### Reports
- Sales invoice reports and purchase invoice reports
- Customer and supplier statements
- Item sales reports and customer-items reports
- Barcode label printing with configurable layouts

### Online pharmacy integrations
Screens for pulling and pushing orders with Egyptian online-pharmacy platforms: **Aumet**, **Chefaa**, **iSupply**, **Vezita**, and **Insta**.

### Other
- Arabic right-to-left interface throughout
- Database created and seeded automatically on first run (migrations + seed data)
- General settings, pharmacy info, and operating settings screens

---

## Tech stack

| Layer | Technology |
| --- | --- |
| Language | C# 13 |
| Runtime | .NET 9 (Windows) |
| UI | Windows Forms, custom RTL Arabic layout |
| Data access | Entity Framework Core 9 |
| Database | Microsoft SQL Server (LocalDB / SQLEXPRESS) |
| Reporting | FastReport (.frx templates), Microsoft Report Viewer, custom DataGridView printing |
| Auth | Hashed credentials, role/permission model |

---

## Architecture

A pragmatic three-layer split, kept deliberately simple so a small team can move fast:

- **Data layer:** EF Core entities and a single `DbContext` that exposes the whole model, with the database schema fully versioned through EF Core migrations.
- **Services layer:** the querying and business rules, one service per domain area, plus database configuration, the migration/seed bootstrap, and a single place for the SQL Server connection string.
- **UI layer:** WinForms screens grouped by domain (sales, purchases, items, inventory, store, partners, reports, employees, settings, online integrations). The forms stay thin and call into the services.

The files published here are the **UI layer** for five of those screens.

---

## Running it

It doesn't run from this repository alone. The full application targets Windows 10/11 with the .NET 9 SDK and SQL Server (Express or LocalDB); on first launch it applies its migrations, creates the database, and seeds the reference data. Without the data and service layers, these forms are published for reading, not for building.

---

## Status

The schema and the sales, purchasing and stock core are complete and stable. The marketplace integration screens were the newest area and kept evolving as the providers changed their APIs.

---

## Ownership

The application as a whole is proprietary. This repository publishes only the form files I wrote for it, plus screenshots of those screens.
