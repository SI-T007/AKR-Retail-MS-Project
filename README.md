# AKR Retail & EasyLoad Management System

A modern, responsive, and robust Desktop POS & EasyLoad Management system built with **Windows Forms (.NET 8.0)** and **Microsoft SQL Server**. It follows clean software engineering principles, employing a modular Service-Repository architecture, dynamic responsive layout grids, and secure cryptographic authentication.

---

## 🚀 Key Modules & Features

### 1. Modern Authentication System
* **Frameless Form Design**: A modern, sleek dark-themed login interface (`FormBorderStyle = FormBorderStyle.None`) with smooth title controls (Min/Exit) and click-and-drag window movement handlers.
* **Glow-Border Text Fields**: Inputs are enclosed in custom containers that paint glowing borders (`#2980b9`) dynamically upon focus.
* **Security**: Password hashing powered by `BCrypt.Net-Next`.

### 2. Live Dashboard
* **Dynamic KPI Stats**: Displays total products, out-of-stock counts, low stock warnings, mobile balance values, and sales totals (daily/weekly/monthly/profits).
* **Automatic Refreshing**: Live feeds reload metrics every 30 seconds via background timers.

### 3. Inventory & Category Management
* **Product CRUD**: Add, edit, and delete products, with built-in profit margin calculations (relative margins in Rs. and % based on purchase/selling prices).
* **Relational Category CRUD**: Manage product categories on a dedicated management tab. Forms connect category selectors through relational IDs to prevent database mapping bugs.

### 4. Purchase Entry
* **Select & Cart Flow**: Select products, enter bulk purchase prices and quantities, add them to a transaction cart, and calculate totals.
* **Auto Stock Increment**: Saving purchases automatically increments the matching warehouse inventory stock.

### 5. Sales & POS Checkout
* **Checkout Cart**: Real-time sales transactions, subtotal summing, and customizable invoice discounts.
* **Stock Guard Validation**: POS checks stock availability dynamically when items are added to the cart, preventing overselling.

### 6. Billing & Printing Engine
* **Thermal Printing**: Formats cash receipts on standard 3-inch (monospaced Courier New) layouts showing invoice details, customer totals, discounts, and cashier records.
* **Landscape Reports Exporter**: Draws generic datagrids onto landscape papers with headers and paging.

### 7. EasyLoad Telecom Cards
* **Network Balance Cards**: Flow-layout network cards (Jazz, Telenor, Ufone, Zong) displaying real-time balances.
* **3-Row Card Layout**: Isolates network titles, amount balances, and status alerts on separate vertical rows to avoid clipping on high-DPI scaling.
* **Safe Deposit/Dispensation**: Operations for adding balance and selling loads with transaction history logging.

### 8. Business Reporting
* **Reports Filters**: Generate records for Sales, Purchases, Inventory, Profit/Loss, and EasyLoad filtered by date.
* **Excel Exports**: Exports datagrids directly to spreadsheet formats (`.xlsx`) via `OfficeOpenXml` (EPPlus).

### 9. Alert Notifications
* **Alert Engine**: Auto-checks stock and EasyLoad levels to generate safety notifications. It throttles notifications so only one alert is generated per message per day.

### 10. Database Backups
* **Automated SQL Backup Logs**: Automatically runs hourly checks to generate SQL backups.
* **Manual Backups**: Creates secure database copies immediately, defaulting to a custom desktop folder.

---

## 🛠️ Technology Stack
* **Language**: C# 12.0
* **Framework**: .NET 8.0 (Windows Forms)
* **Database**: MS SQL Server (LocalDB / Express)
* **Libraries**:
  - `Microsoft.Data.SqlClient` (Database connections)
  - `BCrypt.Net-Next` (Password security hashing)
  - `EPPlus` (Office OpenXML spreadsheet exports)

---

## 📁 Project Directory Structure
```text
AKR_Project/
│
├── README.md                          # Main project documentation
├── AKR_Project.slnx                   # Solution metadata
└── AKR_Project/
    ├── Program.cs                     # Application entry point
    │
    ├── /Database
    │   ├── DatabaseHelper.cs          # Connection string & SQL client builder
    │   └── DatabaseInitializer.cs     # Schema creation & initial database seeding
    │
    ├── /Models                        # Domain entities (User, Product, Category, etc.)
    ├── /Repositories                  # Direct SQL query executions and mapping logic
    ├── /Services                      # Core business services & input validations
    ├── /Helpers                       # Receipt printing, password hashing, session context
    │
    └── /Forms                         # GUI Controls, Modules, and Custom dialogs
        ├── LoginForm.cs               # Login GUI & custom titlebar drag handlers
        ├── MainForm.cs                # Main container form & sidebar navigation Case
        ├── /Dashboard                 # Statistics & alerts flow row
        ├── /Inventory                 # Products list, Category CRUD & Product edit dialog
        ├── /Purchase                  # Cart entry & history lookups
        ├── /Sales                     # POS checkout grids
        ├── /EasyLoad                  # 3-row layout balance cards
        ├── /Reports                   # Date range filters & Excel exports
        ├── /Notifications             # Read/Unread notification purger
        └── /Backup                    # SQL database backup logs control
```

---

## ⚙️ Installation & Running

### 1. Database Configuration
By default, the application connects to **MSSQL LocalDB** (`(localdb)\MSSQLLocalDB`). If you are running MS SQL Server Express or standard databases, you can modify the connection string in:
* `AKR_Project/Database/DatabaseHelper.cs`

### 2. First Run Seeding
On the first launch, the `DatabaseInitializer` will:
1. Verify if `AKR_RetailDB` database exists, and create it.
2. Form all tables, primary keys, and relational constraints.
3. Seed default mobile network profiles (Jazz, Zong, Ufone, Telenor), categories (General, Beverages, Snacks, etc.), and create the initial Admin account.

### 3. Default Login Credentials
* **Username**: `admin`
* **Password**: `admin123`

### 4. Build and Run Commands
From the directory containing the `.csproj` file (`AKR_Project/AKR_Project/`), execute:
```powershell
# Restore dependencies and build the solution
dotnet build

# Launch the desktop POS interface
dotnet run
```
