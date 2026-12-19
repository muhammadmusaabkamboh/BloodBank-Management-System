# Blood Bank Management System

A desktop blood bank application built with **C# / .NET 8 / Windows Forms**. It manages donors,
patients (receivers), donations, blood stock, requests and reports in one shared local database.

![Logo](Assets/app.ico)

## Quick start

```powershell
cd "C:\Users\DELL\Documents\Default Project\BloodBankMS"
dotnet run
```

Use a registered administrator or staff account to sign in.

New staff accounts can be created from the **Create a new account** link on the login screen.
There is no setup wizard and no registration wall — the app opens straight to the login form.

## Requirements

- Windows 10 / 11
- .NET SDK 8.0 or newer (`dotnet --version`)
- No external database server — SQLite is used through `Microsoft.Data.Sqlite` (restored by NuGet)

## Data storage

Everything is stored in one SQLite file shared by every account:

```
%LOCALAPPDATA%\BloodBankMS\bloodbank.db
```

- Deleting the file recreates a fresh database with demo data on the next launch.
- Data added by one account is immediately visible to every other account.
- All forms listen to the database change event and refresh automatically.

## Features

### Dashboard
- Four KPI cards: donors, receivers, usable units in stock and pending requests.
- One-row blood-group strip showing stock level per group (good / low / out).
- Alerts and reminders in a compact two-column list.
- "Open blood requests" table (pending and rejected only) plus shortcut buttons.

### Donors
- Registers donors with weight, age, gender, group, phone, city and medical conditions.
- **Screening rules:** a donor is blocked when weight is under **50 kg**, age is outside **18–65**,
  or any disease/condition is selected. The reason is shown in a live eligibility banner and
  enforced again before saving.
- Live search and an editable list of registered donors (all columns visible).

### Receivers
- Registers patients with hospital, reason and requested group.
- **Compatibility guard:** a receiver cannot be added when the requested group has no stock.
  If the exact group is unavailable but a compatible group is in stock, the compatible group is
  used and stored as **"Issued as"** (e.g. O+ requested, O− issued).
- Receiver list shows patient, gender, needs, issued-as, phone, city, hospital, reason.

### Donations
- Records a donation against an eligible donor, decrements/increments stock and sets the donor's
  last-donation date.
- Live eligibility banner and a clear single-screen flow.
- Full donation history with donor, group, units, left, collected and expiry dates.

### Inventory
- Stock KPIs (usable units, batches, expiring soon, discarded) and per-batch table.
- Discard expired units with confirmation; expiry is enforced across the app.

### Blood requests
- Create a request for a receiver with units, priority and notes.
- Approve / reject with clear actions; approving consumes stock and writes the issue date.
- **Approved requests leave the open list** but remain visible in Reports.
- Pending and rejected requests stay visible with status pills.
- The notification bell badge shows the pending + urgent count; clicking it opens this panel.

### Reports
- Four reports: donors, receivers, blood issued and donation batches.
- Date range and blood-group filters, CSV export.
- Monthly collected-vs-issued bar chart and stock-distribution donut chart.
- Detailed record table with wrapped headers and a full set of columns.

### Accounts / settings
- Staff accounts with roles, password management and sign-out.
- Login attempts are limited; the app closes after five failures.

## Project structure

| File | Purpose |
| ---- | ------- |
| `Program.cs` | Entry point, login loop and main window lifetime |
| `Db.cs` | SQLite schema, seeding, stock/compatibility/request/report queries |
| `UI.cs` | Theme tokens, DPI helpers, controls (cards, chips, stat cards, tiles, buttons, grid styling) |
| `Charts.cs` | Custom-painted bar chart, donut chart and mini bar |
| `MainForm.cs` / `.Designer.cs` | Navigation shell, header, sidebar, badges |
| `LoginForm.*`, `RegisterForm.*` | Authentication screens |
| `DashboardPanel.*` | Dashboard |
| `DonorsPanel.*` | Donor registration + screening |
| `ReceiversPanel.*` | Receiver registration + compatibility |
| `DonationsPanel.*` | Donation recording |
| `InventoryPanel.*` | Stock batches |
| `RequestsPanel.*` | Request workflow |
| `ReportsPanel.*` | Charts, filters, report table, CSV export |
| `SettingsPanel.*` | Accounts and settings |
| `Assets/app.ico` | Application and window icon (embedded) |

## Editing in the Visual Studio designer

Every screen is a normal `Form` or `UserControl` with a hand-written `*.Designer.cs` containing a
real `InitializeComponent()`. Open `BloodBankMS.csproj` in Visual Studio and double-click any form
in Solution Explorer.

- Layouts are built from `TableLayoutPanel`/`Panel` so controls stay editable and visible.
- Database loading happens in `OnLoad` and is skipped in design mode (`UI.InDesignMode`), so
  panels open populated with their static controls instead of a blank surface.
- Sizes use `UI.Px(...)` helpers, and `AutoScaleMode` is `None`, so the design surface matches the
  runtime layout at the current display scale.

## Notes

- The app uses `SystemAware` DPI mode and a custom scaling helper; at 150% display scale the
  window is clamped to the usable screen area on startup.
- Charts and cards are custom-painted controls; there are no third-party UI dependencies.
- The database is created and seeded automatically; the sample data is inserted only once, when
  the donor table is empty.
