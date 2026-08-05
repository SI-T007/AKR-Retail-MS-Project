using AKR_Project.Database;
using Microsoft.Data.SqlClient;

namespace AKR_Project.Database
{
    public static class DatabaseInitializer
    {
        public static void Initialize()
        {
            EnsureLocalDbInstance();   // ← Auto-create/start LocalDB instance
            CreateDatabaseIfNotExists();
            CreateTablesIfNotExist();
            SeedDefaultData();
        }

        /// <summary>
        /// Ensures the MSSQLLocalDB instance exists and is running.
        /// Runs automatically on first launch — client doesn't need to do anything manually.
        /// </summary>
        private static void EnsureLocalDbInstance()
        {
            try
            {
                RunLocalDbCommand("create \"MSSQLLocalDB\"");
                RunLocalDbCommand("start \"MSSQLLocalDB\"");
                System.Threading.Thread.Sleep(1500); // Give it time to start
            }
            catch { /* sqllocaldb may not be in PATH — silently continue */ }
        }

        private static void RunLocalDbCommand(string arguments)
        {
            try
            {
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName               = "sqllocaldb",
                    Arguments              = arguments,
                    RedirectStandardOutput = true,
                    RedirectStandardError  = true,
                    UseShellExecute        = false,
                    CreateNoWindow         = true
                };
                using var proc = System.Diagnostics.Process.Start(psi);
                proc?.WaitForExit(5000);
            }
            catch { /* ignore if sqllocaldb not found */ }
        }

        private static void CreateDatabaseIfNotExists()
        {
            // Connect to master to create the DB
            var builder = new SqlConnectionStringBuilder(DatabaseHelper.ConnectionString) { InitialCatalog = "master" };
            using var conn = new SqlConnection(builder.ConnectionString);
            conn.Open();
            string sql = @"IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'AKR_RetailDB')
                           BEGIN CREATE DATABASE AKR_RetailDB END";
            using var cmd = new SqlCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }

        private static void CreateTablesIfNotExist()
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            string[] tables = new[]
            {
                // CATEGORIES
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='CATEGORIES' AND xtype='U')
                  CREATE TABLE CATEGORIES (
                    CategoryId INT PRIMARY KEY IDENTITY(1,1),
                    CategoryName NVARCHAR(100) NOT NULL
                  )",

                // USERS
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='USERS' AND xtype='U')
                  CREATE TABLE USERS (
                    UserId INT PRIMARY KEY IDENTITY(1,1),
                    Username NVARCHAR(100) NOT NULL UNIQUE,
                    PasswordHash NVARCHAR(256) NOT NULL,
                    Role NVARCHAR(50) NOT NULL DEFAULT 'Admin'
                  )",

                // PRODUCTS
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='PRODUCTS' AND xtype='U')
                  CREATE TABLE PRODUCTS (
                    ProductId INT PRIMARY KEY IDENTITY(1,1),
                    Name NVARCHAR(200) NOT NULL,
                    CategoryId INT NOT NULL,
                    StockQuantity INT NOT NULL DEFAULT 0,
                    UnitType NVARCHAR(20) NOT NULL DEFAULT 'Piece',
                    PurchasePrice DECIMAL(18,2) NOT NULL DEFAULT 0,
                    SalePrice DECIMAL(18,2) NOT NULL DEFAULT 0,
                    MinStockLevel INT NOT NULL DEFAULT 5,
                    FOREIGN KEY (CategoryId) REFERENCES CATEGORIES(CategoryId)
                  )",

                // PURCHASES
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='PURCHASES' AND xtype='U')
                  CREATE TABLE PURCHASES (
                    PurchaseId INT PRIMARY KEY IDENTITY(1,1),
                    Date DATETIME NOT NULL DEFAULT GETDATE(),
                    TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0
                  )",

                // PURCHASE_ITEMS
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='PURCHASE_ITEMS' AND xtype='U')
                  CREATE TABLE PURCHASE_ITEMS (
                    PurchaseItemId INT PRIMARY KEY IDENTITY(1,1),
                    PurchaseId INT NOT NULL,
                    ProductId INT NOT NULL,
                    Quantity INT NOT NULL,
                    Price DECIMAL(18,2) NOT NULL,
                    FOREIGN KEY (PurchaseId) REFERENCES PURCHASES(PurchaseId),
                    FOREIGN KEY (ProductId) REFERENCES PRODUCTS(ProductId)
                  )",

                // SALES
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='SALES' AND xtype='U')
                  CREATE TABLE SALES (
                    SaleId INT PRIMARY KEY IDENTITY(1,1),
                    InvoiceNumber NVARCHAR(50) NOT NULL UNIQUE,
                    Date DATETIME NOT NULL DEFAULT GETDATE(),
                    TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
                    Discount DECIMAL(18,2) NOT NULL DEFAULT 0,
                    NetTotal DECIMAL(18,2) NOT NULL DEFAULT 0
                  )",

                // SALE_ITEMS
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='SALE_ITEMS' AND xtype='U')
                  CREATE TABLE SALE_ITEMS (
                    SaleItemId INT PRIMARY KEY IDENTITY(1,1),
                    SaleId INT NOT NULL,
                    ProductId INT NOT NULL,
                    Quantity INT NOT NULL,
                    Price DECIMAL(18,2) NOT NULL,
                    FOREIGN KEY (SaleId) REFERENCES SALES(SaleId),
                    FOREIGN KEY (ProductId) REFERENCES PRODUCTS(ProductId)
                  )",

                // EASYLOAD_NETWORKS
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='EASYLOAD_NETWORKS' AND xtype='U')
                  CREATE TABLE EASYLOAD_NETWORKS (
                    NetworkId INT PRIMARY KEY IDENTITY(1,1),
                    NetworkName NVARCHAR(100) NOT NULL,
                    Balance DECIMAL(18,2) NOT NULL DEFAULT 0
                  )",

                // EASYLOAD_TRANSACTIONS
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='EASYLOAD_TRANSACTIONS' AND xtype='U')
                  CREATE TABLE EASYLOAD_TRANSACTIONS (
                    TransactionId INT PRIMARY KEY IDENTITY(1,1),
                    NetworkId INT NOT NULL,
                    Amount DECIMAL(18,2) NOT NULL,
                    Date DATETIME NOT NULL DEFAULT GETDATE(),
                    Type NVARCHAR(10) NOT NULL DEFAULT 'Sale',
                    FOREIGN KEY (NetworkId) REFERENCES EASYLOAD_NETWORKS(NetworkId)
                  )",

                // NOTIFICATIONS
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='NOTIFICATIONS' AND xtype='U')
                  CREATE TABLE NOTIFICATIONS (
                    NotificationId INT PRIMARY KEY IDENTITY(1,1),
                    Message NVARCHAR(500) NOT NULL,
                    Date DATETIME NOT NULL DEFAULT GETDATE(),
                    Type NVARCHAR(50) NOT NULL,
                    IsRead BIT NOT NULL DEFAULT 0
                  )",

                // BACKUPS
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='BACKUPS' AND xtype='U')
                  CREATE TABLE BACKUPS (
                    BackupId INT PRIMARY KEY IDENTITY(1,1),
                    FilePath NVARCHAR(500) NOT NULL,
                    Date DATETIME NOT NULL DEFAULT GETDATE()
                  )",

                // ── BANK MANAGEMENT ──────────────────────────────────────────

                // BANK_ACCOUNTS
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='BANK_ACCOUNTS' AND xtype='U')
                  CREATE TABLE BANK_ACCOUNTS (
                    BankId         INT PRIMARY KEY IDENTITY(1,1),
                    BankName       NVARCHAR(100) NOT NULL,
                    AccountTitle   NVARCHAR(150) NOT NULL DEFAULT '',
                    AccountNo      NVARCHAR(50)  NOT NULL DEFAULT '',
                    OpeningBalance DECIMAL(18,2) NOT NULL DEFAULT 0,
                    Balance        DECIMAL(18,2) NOT NULL DEFAULT 0
                  )",

                // BANK_TRANSACTIONS
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='BANK_TRANSACTIONS' AND xtype='U')
                  CREATE TABLE BANK_TRANSACTIONS (
                    TransactionId INT PRIMARY KEY IDENTITY(1,1),
                    BankId        INT NOT NULL,
                    Type          NVARCHAR(10)  NOT NULL DEFAULT 'CashIn',
                    Amount        DECIMAL(18,2) NOT NULL,
                    Description   NVARCHAR(300) NOT NULL DEFAULT '',
                    Date          DATETIME      NOT NULL DEFAULT GETDATE(),
                    FOREIGN KEY (BankId) REFERENCES BANK_ACCOUNTS(BankId)
                  )",

                // ── PRINT SHOP MANAGEMENT ────────────────────────────────────

                // PRINT_SERVICE_TYPES (dynamic — client adds)
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='PRINT_SERVICE_TYPES' AND xtype='U')
                  CREATE TABLE PRINT_SERVICE_TYPES (
                    ServiceTypeId   INT PRIMARY KEY IDENTITY(1,1),
                    ServiceTypeName NVARCHAR(150) NOT NULL
                  )",

                // PRINT_ITEMS
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='PRINT_ITEMS' AND xtype='U')
                  CREATE TABLE PRINT_ITEMS (
                    ItemId        INT PRIMARY KEY IDENTITY(1,1),
                    ItemName      NVARCHAR(200) NOT NULL,
                    Unit          NVARCHAR(30)  NOT NULL DEFAULT 'Sheet',
                    StockQty      INT           NOT NULL DEFAULT 0,
                    PurchasePrice DECIMAL(18,2) NOT NULL DEFAULT 0,
                    SalePrice     DECIMAL(18,2) NOT NULL DEFAULT 0,
                    MinStockLevel INT           NOT NULL DEFAULT 10
                  )",

                // PRINT_SALES
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='PRINT_SALES' AND xtype='U')
                  CREATE TABLE PRINT_SALES (
                    SaleId      INT PRIMARY KEY IDENTITY(1,1),
                    Date        DATETIME      NOT NULL DEFAULT GETDATE(),
                    TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
                    Discount    DECIMAL(18,2) NOT NULL DEFAULT 0,
                    NetTotal    DECIMAL(18,2) NOT NULL DEFAULT 0,
                    Notes       NVARCHAR(500) NOT NULL DEFAULT ''
                  )",

                // PRINT_SALE_ITEMS
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='PRINT_SALE_ITEMS' AND xtype='U')
                  CREATE TABLE PRINT_SALE_ITEMS (
                    SaleItemId INT PRIMARY KEY IDENTITY(1,1),
                    SaleId     INT           NOT NULL,
                    ItemId     INT           NOT NULL,
                    Quantity   INT           NOT NULL,
                    Price      DECIMAL(18,2) NOT NULL,
                    FOREIGN KEY (SaleId)  REFERENCES PRINT_SALES(SaleId),
                    FOREIGN KEY (ItemId)  REFERENCES PRINT_ITEMS(ItemId)
                  )",

                // PRINT_PURCHASES
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='PRINT_PURCHASES' AND xtype='U')
                  CREATE TABLE PRINT_PURCHASES (
                    PurchaseId  INT PRIMARY KEY IDENTITY(1,1),
                    Date        DATETIME      NOT NULL DEFAULT GETDATE(),
                    TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0
                  )",

                // PRINT_PURCHASE_ITEMS
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='PRINT_PURCHASE_ITEMS' AND xtype='U')
                  CREATE TABLE PRINT_PURCHASE_ITEMS (
                    PurchaseItemId INT PRIMARY KEY IDENTITY(1,1),
                    PurchaseId     INT           NOT NULL,
                    ItemId         INT           NOT NULL,
                    Quantity       INT           NOT NULL,
                    Price          DECIMAL(18,2) NOT NULL,
                    FOREIGN KEY (PurchaseId) REFERENCES PRINT_PURCHASES(PurchaseId),
                    FOREIGN KEY (ItemId)     REFERENCES PRINT_ITEMS(ItemId)
                  )",

                // ── NADRA E-SAHULAT MANAGEMENT ───────────────────────────────

                // ESAHULAT_SERVICE_TYPES (dynamic — client adds)
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ESAHULAT_SERVICE_TYPES' AND xtype='U')
                  CREATE TABLE ESAHULAT_SERVICE_TYPES (
                    ServiceTypeId   INT PRIMARY KEY IDENTITY(1,1),
                    ServiceTypeName NVARCHAR(150) NOT NULL
                  )",

                // ESAHULAT_DEPOSITS
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ESAHULAT_DEPOSITS' AND xtype='U')
                  CREATE TABLE ESAHULAT_DEPOSITS (
                    DepositId   INT PRIMARY KEY IDENTITY(1,1),
                    Amount      DECIMAL(18,2) NOT NULL,
                    Description NVARCHAR(300) NOT NULL DEFAULT '',
                    Date        DATETIME      NOT NULL DEFAULT GETDATE()
                  )",

                // ESAHULAT_ENTRIES
                @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ESAHULAT_ENTRIES' AND xtype='U')
                  CREATE TABLE ESAHULAT_ENTRIES (
                    EntryId      INT PRIMARY KEY IDENTITY(1,1),
                    CustomerName NVARCHAR(200) NOT NULL,
                    ServiceType  NVARCHAR(150) NOT NULL,
                    Fee          DECIMAL(18,2) NOT NULL DEFAULT 0,
                    GovtFee      DECIMAL(18,2) NOT NULL DEFAULT 0,
                    Notes        NVARCHAR(500) NOT NULL DEFAULT '',
                    Date         DATETIME      NOT NULL DEFAULT GETDATE()
                  )"
            };

            foreach (var sql in tables)
            {
                using var cmd = new SqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
            }
        }

        private static void SeedDefaultData()
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            // Seed admin user if none exists
            string checkUser = "SELECT COUNT(*) FROM USERS";
            using var checkCmd = new SqlCommand(checkUser, conn);
            int userCount = (int)checkCmd.ExecuteScalar()!;

            if (userCount == 0)
            {
                string hashedPassword = BCrypt.Net.BCrypt.HashPassword("admin123");
                string insertUser = "INSERT INTO USERS (Username, PasswordHash, Role) VALUES ('admin', @hash, 'Admin')";
                using var insCmd = new SqlCommand(insertUser, conn);
                insCmd.Parameters.AddWithValue("@hash", hashedPassword);
                insCmd.ExecuteNonQuery();
            }

            // Seed default categories if none exist
            string checkCats = "SELECT COUNT(*) FROM CATEGORIES";
            using var checkCatCmd = new SqlCommand(checkCats, conn);
            int catCount = (int)checkCatCmd.ExecuteScalar()!;

            if (catCount == 0)
            {
                string[] categories = { "General", "Beverages", "Snacks", "Dairy", "Cleaning", "Stationery" };
                foreach (var cat in categories)
                {
                    string insertCat = "INSERT INTO CATEGORIES (CategoryName) VALUES (@name)";
                    using var catCmd = new SqlCommand(insertCat, conn);
                    catCmd.Parameters.AddWithValue("@name", cat);
                    catCmd.ExecuteNonQuery();
                }
            }

            // Seed EasyLoad networks if none exist
            string checkNets = "SELECT COUNT(*) FROM EASYLOAD_NETWORKS";
            using var checkNetCmd = new SqlCommand(checkNets, conn);
            int netCount = (int)checkNetCmd.ExecuteScalar()!;

            if (netCount == 0)
            {
                string[] networks = { "Jazz", "Zong", "Ufone", "Telenor" };
                foreach (var net in networks)
                {
                    string insertNet = "INSERT INTO EASYLOAD_NETWORKS (NetworkName, Balance) VALUES (@name, 0)";
                    using var netCmd = new SqlCommand(insertNet, conn);
                    netCmd.Parameters.AddWithValue("@name", net);
                    netCmd.ExecuteNonQuery();
                }
            }

            // Seed Print Shop service types if none exist
            string checkPrint = "SELECT COUNT(*) FROM PRINT_SERVICE_TYPES";
            using var checkPrintCmd = new SqlCommand(checkPrint, conn);
            int printCount = (int)checkPrintCmd.ExecuteScalar()!;

            if (printCount == 0)
            {
                string[] printTypes = { "B&W Photocopy", "Color Print", "Lamination", "Binding", "Sticker Print", "Card Print" };
                foreach (var pt in printTypes)
                {
                    string insertPt = "INSERT INTO PRINT_SERVICE_TYPES (ServiceTypeName) VALUES (@name)";
                    using var ptCmd = new SqlCommand(insertPt, conn);
                    ptCmd.Parameters.AddWithValue("@name", pt);
                    ptCmd.ExecuteNonQuery();
                }
            }

            // Seed Nadra E-Sahulat service types if none exist
            string checkESah = "SELECT COUNT(*) FROM ESAHULAT_SERVICE_TYPES";
            using var checkESahCmd = new SqlCommand(checkESah, conn);
            int esahCount = (int)checkESahCmd.ExecuteScalar()!;

            if (esahCount == 0)
            {
                string[] esahTypes = { "CNIC Renewal", "CNIC New", "Birth Certificate", "Death Certificate", "Domicile", "FRC", "Character Certificate" };
                foreach (var st in esahTypes)
                {
                    string insertSt = "INSERT INTO ESAHULAT_SERVICE_TYPES (ServiceTypeName) VALUES (@name)";
                    using var stCmd = new SqlCommand(insertSt, conn);
                    stCmd.Parameters.AddWithValue("@name", st);
                    stCmd.ExecuteNonQuery();
                }
            }
        }
    }
}
