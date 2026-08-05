using AKR_Project.Models;
using AKR_Project.Services;

namespace AKR_Project.Forms.PrintShop
{
    // ══════════════════════════════════════════════════════════════════════
    //  Helper: ComboBox item wrapper
    // ══════════════════════════════════════════════════════════════════════
    internal class PSComboItem
    {
        public int    Id   { get; }
        public string Name { get; }
        public PSComboItem(int id, string name) { Id = id; Name = name; }
        public override string ToString() => Name;
    }

    // ══════════════════════════════════════════════════════════════════════
    //  PrintShopControl
    // ══════════════════════════════════════════════════════════════════════
    public class PrintShopControl : UserControl
    {
        // ── Services & State ──────────────────────────────────────────────
        private readonly PrintShopService _svc = new();

        private List<PrintItem>        _items        = new();
        private List<PrintServiceType> _serviceTypes = new();
        private List<PrintSaleItem>    _cartItems     = new();
        private List<PrintPurchaseItem> _purchaseCart = new();

        // ── Tab 1 : Items & Services ──────────────────────────────────────
        private DataGridView dgvItems        = null!;
        private DataGridView dgvServiceTypes = null!;
        private TextBox      txtItemSearch   = null!;
        private Label        lblStatTotal    = null!;
        private Label        lblStatLow      = null!;
        private Label        lblStatOut      = null!;

        // ── Tab 2 : Sale (POS) ────────────────────────────────────────────
        private TextBox        txtSaleSearch   = null!;
        private DataGridView   dgvSaleItems    = null!;
        private NumericUpDown  nudSaleQty      = null!;
        private DataGridView   dgvCart         = null!;
        private NumericUpDown  nudDiscount     = null!;
        private Label          lblSaleTotal    = null!;
        private Label          lblSaleNet      = null!;
        private TextBox        txtSaleNotes    = null!;
        private DataGridView   dgvSaleHistory  = null!;
        private DateTimePicker dtpSaleFrom     = null!;
        private DateTimePicker dtpSaleTo       = null!;

        // ── Tab 3 : Purchase ──────────────────────────────────────────────
        private ComboBox       cmbPurchaseItem    = null!;
        private NumericUpDown  nudPurchaseQty     = null!;
        private NumericUpDown  nudPurchasePrice   = null!;
        private DataGridView   dgvPurchaseCart    = null!;
        private Label          lblPurchaseTotal   = null!;
        private DataGridView   dgvPurchaseHistory = null!;
        private DateTimePicker dtpPurchaseFrom    = null!;
        private DateTimePicker dtpPurchaseTo      = null!;

        // ── Colours ───────────────────────────────────────────────────────
        private static readonly Color ColBg      = Color.FromArgb(15,  20,  40);
        private static readonly Color ColSide    = Color.FromArgb(18,  24,  48);
        private static readonly Color ColCard    = Color.FromArgb(22,  30,  58);
        private static readonly Color ColInput   = Color.FromArgb(30,  42,  75);
        private static readonly Color ColAccent  = Color.FromArgb(41,  128, 185);
        private static readonly Color ColGreen   = Color.FromArgb(39,  174, 96);
        private static readonly Color ColOrange  = Color.FromArgb(230, 126, 34);
        private static readonly Color ColRed     = Color.FromArgb(192, 57,  43);
        private static readonly Color ColPurple  = Color.FromArgb(142, 68,  173);
        private static readonly Color ColYellow  = Color.FromArgb(241, 196, 15);
        private static readonly Color ColHdr     = Color.FromArgb(100, 160, 255);

        // ══════════════════════════════════════════════════════════════════
        //  Constructor
        // ══════════════════════════════════════════════════════════════════
        public PrintShopControl()
        {
            this.Dock      = DockStyle.Fill;
            this.BackColor = ColBg;
            BuildLayout();
            LoadAll();
        }

        // ══════════════════════════════════════════════════════════════════
        //  TOP-LEVEL LAYOUT
        // ══════════════════════════════════════════════════════════════════
        private void BuildLayout()
        {
            var root = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 2,
                BackColor   = Color.Transparent,
                Padding     = new Padding(10)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));  // 0 Title bar
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // 1 Tab control

            // Title
            root.Controls.Add(new Label
            {
                Text      = "🖨️  Print Shop Management",
                Font      = new Font("Segoe UI Black", 15f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            // TabControl
            var tc = new TabControl
            {
                Dock      = DockStyle.Fill,
                Font      = new Font("Segoe UI Semibold", 10.5f),
                Padding   = new Point(16, 6)
            };
            ApplyTabControlStyle(tc);

            tc.TabPages.Add(BuildTabItemsServices());
            tc.TabPages.Add(BuildTabSale());
            tc.TabPages.Add(BuildTabPurchase());

            root.Controls.Add(tc, 0, 1);
            this.Controls.Add(root);
        }

        private static void ApplyTabControlStyle(TabControl tc)
        {
            tc.DrawMode = TabDrawMode.OwnerDrawFixed;
            tc.DrawItem += (s, e) =>
            {
                var tab = tc.TabPages[e.Index];
                bool sel = e.Index == tc.SelectedIndex;
                using var bgBrush = new SolidBrush(sel ? Color.FromArgb(22, 30, 58) : Color.FromArgb(15, 20, 40));
                e.Graphics.FillRectangle(bgBrush, e.Bounds);
                if (sel)
                {
                    using var accentBrush = new SolidBrush(Color.FromArgb(41, 128, 185));
                    e.Graphics.FillRectangle(accentBrush, e.Bounds.X, e.Bounds.Bottom - 3, e.Bounds.Width, 3);
                }
                var textColor = sel ? Color.White : Color.FromArgb(130, 160, 210);
                TextRenderer.DrawText(e.Graphics, tab.Text, tab.Font ?? tc.Font,
                    e.Bounds, textColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            tc.SelectedIndexChanged += (s, e) => tc.Invalidate();
        }

        // ══════════════════════════════════════════════════════════════════
        //  TAB 1 — Items & Services
        // ══════════════════════════════════════════════════════════════════
        private TabPage BuildTabItemsServices()
        {
            var page = MakeTabPage("📋  Items & Services");

            var split = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 2,
                RowCount    = 1,
                BackColor   = Color.Transparent,
                Padding     = new Padding(4)
            };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            split.Controls.Add(BuildItemsPanel(),        0, 0);
            split.Controls.Add(BuildServiceTypesPanel(), 1, 0);

            page.Controls.Add(split);
            return page;
        }

        // ── Left: Items ───────────────────────────────────────────────────
        private Panel BuildItemsPanel()
        {
            var pnl = MakeCardPanel(ColAccent);

            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 5,
                BackColor   = Color.Transparent,
                Padding     = new Padding(12, 8, 12, 8)
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));  // 0 Title
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));  // 1 Stat cards
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));  // 2 Search bar
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // 3 Grid
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));  // 4 Buttons

            // Title
            tbl.Controls.Add(new Label
            {
                Text      = "📦  Inventory Items",
                Font      = new Font("Segoe UI Black", 12f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            // Stat cards row
            var statFlow = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = false,
                BackColor     = Color.Transparent,
                Padding       = new Padding(0, 4, 0, 4)
            };

            lblStatTotal = BuildStatLabel("📦  Total Items", "0", ColAccent);
            lblStatLow   = BuildStatLabel("⚠️  Low Stock",   "0", ColOrange);
            lblStatOut   = BuildStatLabel("❌  Out of Stock", "0", ColRed);

            statFlow.Controls.Add(MakeStatCard("Total Items", lblStatTotal, ColAccent));
            statFlow.Controls.Add(MakeStatCard("Low Stock",   lblStatLow,   ColOrange));
            statFlow.Controls.Add(MakeStatCard("Out of Stock", lblStatOut,  ColRed));
            tbl.Controls.Add(statFlow, 0, 1);

            // Search bar
            var searchFlow = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = false,
                BackColor     = Color.Transparent
            };
            var lblSrch = new Label { Text = "Search:", Font = new Font("Segoe UI Semibold", 10f), ForeColor = ColHdr, AutoSize = false, Width = 68, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(0, 4, 4, 0) };
            txtItemSearch = new TextBox
            {
                Width     = 260,
                Font      = new Font("Segoe UI", 10.5f),
                BackColor = ColInput,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin    = new Padding(0, 3, 6, 0)
            };
            txtItemSearch.TextChanged += (s, e) => LoadItems();
            var btnSearch = MakeBtn("🔍", ColAccent);
            btnSearch.Size  = new Size(38, 32);
            btnSearch.Click += (s, e) => LoadItems();
            searchFlow.Controls.AddRange(new Control[] { lblSrch, txtItemSearch, btnSearch });
            tbl.Controls.Add(searchFlow, 0, 2);

            // Grid
            dgvItems = MakeGrid();
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colItemId",   HeaderText = "ID",         Width = 50,  Visible = false });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colItemName", HeaderText = "Item Name",  AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colItemUnit", HeaderText = "Unit",       Width = 62 });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colItemStock",HeaderText = "Stock",      Width = 62 });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colItemPP",   HeaderText = "Buy Price",  Width = 95 });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colItemSP",   HeaderText = "Sale Price", Width = 95 });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colItemMin",  HeaderText = "Min Stock",  Width = 88 });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colItemStat", HeaderText = "Status",     Width = 70 });
            dgvItems.CellFormatting += DgvItems_CellFormatting;
            tbl.Controls.Add(dgvItems, 0, 3);

            // Buttons
            var btnFlow = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = false,
                BackColor     = Color.Transparent,
                Padding       = new Padding(0, 4, 0, 0)
            };
            var btnAddItem  = MakeBtn("➕ Add Item",    ColGreen);
            var btnEditItem = MakeBtn("✏️ Edit Item",   ColAccent);
            var btnDelItem  = MakeBtn("🗑️ Delete Item", ColRed);
            foreach (var b in new[] { btnAddItem, btnEditItem, btnDelItem }) b.Size = new Size(120, 36);
            btnAddItem.Click  += BtnAddItem_Click;
            btnEditItem.Click += BtnEditItem_Click;
            btnDelItem.Click  += BtnDeleteItem_Click;
            btnFlow.Controls.AddRange(new Control[] { btnAddItem, btnEditItem, btnDelItem });
            tbl.Controls.Add(btnFlow, 0, 4);

            pnl.Controls.Add(tbl);
            return pnl;
        }

        // ── Right: Service Types ──────────────────────────────────────────
        private Panel BuildServiceTypesPanel()
        {
            var pnl = MakeCardPanel(ColPurple);
            pnl.Margin = new Padding(8, 0, 0, 0);

            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 4,
                BackColor   = Color.Transparent,
                Padding     = new Padding(12, 8, 12, 8)
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

            tbl.Controls.Add(new Label
            {
                Text      = "🏷️  Service Types",
                Font      = new Font("Segoe UI Black", 12f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            tbl.Controls.Add(new Label
            {
                Text      = "Dynamic categories for print jobs",
                Font      = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(120, 160, 220),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 1);

            dgvServiceTypes = MakeGrid();
            dgvServiceTypes.Columns.Add(new DataGridViewTextBoxColumn { Name = "colStId",   HeaderText = "ID",   Width = 50,  Visible = false });
            dgvServiceTypes.Columns.Add(new DataGridViewTextBoxColumn { Name = "colStName", HeaderText = "Service Type Name", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            tbl.Controls.Add(dgvServiceTypes, 0, 2);

            var btnFlow = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = false,
                BackColor     = Color.Transparent,
                Padding       = new Padding(0, 4, 0, 0)
            };
            var btnAddSt  = MakeBtn("➕ Add Type",    ColGreen);
            var btnEditSt = MakeBtn("✏️ Edit Type",   ColAccent);
            var btnDelSt  = MakeBtn("🗑️ Delete Type", ColRed);
            foreach (var b in new[] { btnAddSt, btnEditSt, btnDelSt }) b.Size = new Size(108, 36);
            btnAddSt.Click  += BtnAddServiceType_Click;
            btnEditSt.Click += BtnEditServiceType_Click;
            btnDelSt.Click  += BtnDeleteServiceType_Click;
            btnFlow.Controls.AddRange(new Control[] { btnAddSt, btnEditSt, btnDelSt });
            tbl.Controls.Add(btnFlow, 0, 3);

            pnl.Controls.Add(tbl);
            return pnl;
        }

        // ══════════════════════════════════════════════════════════════════
        //  TAB 2 — Sale (POS)
        // ══════════════════════════════════════════════════════════════════
        private TabPage BuildTabSale()
        {
            var page = MakeTabPage("💳  Sale (POS)");

            var outer = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 2,
                BackColor   = Color.Transparent,
                Padding     = new Padding(4)
            };
            outer.RowStyles.Add(new RowStyle(SizeType.Percent, 62));  // POS area
            outer.RowStyles.Add(new RowStyle(SizeType.Percent, 38));  // History area

            // ── POS Area ─────────────────────────────────────────────────
            var posSplit = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 2,
                RowCount    = 1,
                BackColor   = Color.Transparent
            };
            posSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 420));
            posSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            posSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            posSplit.Controls.Add(BuildSaleLeftPanel(),  0, 0);
            posSplit.Controls.Add(BuildSaleRightPanel(), 1, 0);
            outer.Controls.Add(posSplit, 0, 0);

            // ── Sale History ─────────────────────────────────────────────
            outer.Controls.Add(BuildSaleHistoryPanel(), 0, 1);

            page.Controls.Add(outer);
            return page;
        }

        private Panel BuildSaleLeftPanel()
        {
            var pnl = MakeCardPanel(ColGreen);
            pnl.Margin = new Padding(0, 0, 6, 0);

            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 5,
                BackColor   = Color.Transparent,
                Padding     = new Padding(12, 8, 12, 8)
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

            tbl.Controls.Add(new Label
            {
                Text      = "🛒  Select Item",
                Font      = new Font("Segoe UI Black", 12f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            // Search row
            var searchFlow = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = false,
                BackColor     = Color.Transparent
            };
            var lblSS = new Label { Text = "Search Item:", Font = new Font("Segoe UI Semibold", 9.5f), ForeColor = ColHdr, AutoSize = false, Width = 85, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(0, 5, 4, 0) };
            txtSaleSearch = new TextBox
            {
                Width       = 272,
                Font        = new Font("Segoe UI", 10.5f),
                BackColor   = ColInput,
                ForeColor   = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin      = new Padding(0, 3, 0, 0)
            };
            txtSaleSearch.TextChanged += (s, e) => FilterSaleItems();
            searchFlow.Controls.AddRange(new Control[] { lblSS, txtSaleSearch });
            tbl.Controls.Add(searchFlow, 0, 1);

            // Items grid
            dgvSaleItems = MakeGrid();
            dgvSaleItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSIId",    HeaderText = "ID",         Width = 50, Visible = false });
            dgvSaleItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSIName",  HeaderText = "Item",       AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvSaleItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSIStock", HeaderText = "Stock",      Width = 65 });
            dgvSaleItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSIPrice", HeaderText = "Sale Price", Width = 85 });
            dgvSaleItems.CellDoubleClick += DgvSaleItems_CellDoubleClick;
            tbl.Controls.Add(dgvSaleItems, 0, 2);

            // Qty row
            var qtyFlow = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = false,
                BackColor     = Color.Transparent
            };
            var lblQ = new Label { Text = "Quantity:", Font = new Font("Segoe UI Semibold", 10f), ForeColor = ColHdr, AutoSize = false, Width = 72, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(0, 4, 6, 0) };
            nudSaleQty = new NumericUpDown
            {
                Width       = 90,
                Minimum     = 1,
                Maximum     = 9999,
                Value       = 1,
                Font        = new Font("Segoe UI", 10.5f),
                BackColor   = ColInput,
                ForeColor   = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin      = new Padding(0, 3, 0, 0)
            };
            qtyFlow.Controls.AddRange(new Control[] { lblQ, nudSaleQty });
            tbl.Controls.Add(qtyFlow, 0, 3);

            // Add to cart button
            var btnAddCart = MakeBtn("➕  Add to Cart", ColGreen);
            btnAddCart.Dock   = DockStyle.Fill;
            btnAddCart.Font   = new Font("Segoe UI Black", 11f, FontStyle.Bold);
            btnAddCart.Click += BtnAddToCart_Click;
            tbl.Controls.Add(btnAddCart, 0, 4);

            pnl.Controls.Add(tbl);
            return pnl;
        }

        private Panel BuildSaleRightPanel()
        {
            var pnl = MakeCardPanel(ColOrange);
            pnl.Margin = new Padding(6, 0, 0, 0);

            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 7,
                BackColor   = Color.Transparent,
                Padding     = new Padding(12, 8, 12, 8)
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));   // 0 Title
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // 1 Cart grid
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));   // 2 Discount row
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));   // 3 Total labels
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));   // 4 Notes
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));   // 5 Save btn
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));   // 6 Clear btn

            tbl.Controls.Add(new Label
            {
                Text      = "🧾  Sale Cart",
                Font      = new Font("Segoe UI Black", 12f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            // Cart grid
            dgvCart = MakeGrid();
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCartId",    HeaderText = "ID",    Width = 45, Visible = false });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCartName",  HeaderText = "Item",  AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCartQty",   HeaderText = "Qty",   Width = 55 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCartPrice", HeaderText = "Price", Width = 80 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCartTotal", HeaderText = "Total", Width = 85 });

            // Remove button column
            var removeCol = new DataGridViewButtonColumn
            {
                Name       = "colCartRemove",
                HeaderText = "",
                Text       = "✕",
                UseColumnTextForButtonValue = true,
                Width      = 38,
                FlatStyle  = FlatStyle.Flat
            };
            dgvCart.Columns.Add(removeCol);
            dgvCart.CellClick += DgvCart_CellClick;
            tbl.Controls.Add(dgvCart, 0, 1);

            // Discount row
            var discFlow = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = false,
                BackColor     = Color.Transparent
            };
            discFlow.Controls.Add(new Label { Text = "Discount: Rs.", Font = new Font("Segoe UI Semibold", 10f), ForeColor = ColHdr, AutoSize = false, Width = 105, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(0, 5, 6, 0) });
            nudDiscount = new NumericUpDown
            {
                Width         = 130,
                Minimum       = 0,
                Maximum       = 999999,
                DecimalPlaces = 2,
                Font          = new Font("Segoe UI", 11f),
                BackColor     = ColInput,
                ForeColor     = Color.White,
                BorderStyle   = BorderStyle.FixedSingle,
                Margin        = new Padding(0, 3, 0, 0)
            };
            nudDiscount.ValueChanged += (s, e) => RefreshSaleTotals();
            discFlow.Controls.Add(nudDiscount);
            tbl.Controls.Add(discFlow, 0, 2);

            // Total labels
            var totPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(12, 18, 38) };
            lblSaleTotal = new Label
            {
                Text      = "TOTAL:  Rs. 0.00",
                Font      = new Font("Segoe UI Black", 13f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize  = false,
                Dock      = DockStyle.None,
                Location  = new Point(12, 4),
                Size      = new Size(330, 24)
            };
            lblSaleNet = new Label
            {
                Text      = "NET:      Rs. 0.00",
                Font      = new Font("Segoe UI Black", 13f, FontStyle.Bold),
                ForeColor = ColGreen,
                AutoSize  = false,
                Dock      = DockStyle.None,
                Location  = new Point(12, 30),
                Size      = new Size(330, 24)
            };
            totPanel.Controls.AddRange(new Control[] { lblSaleTotal, lblSaleNet });
            tbl.Controls.Add(totPanel, 0, 3);

            // Notes
            var notesFlow = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = false,
                BackColor     = Color.Transparent
            };
            notesFlow.Controls.Add(new Label { Text = "Notes:", Font = new Font("Segoe UI Semibold", 10f), ForeColor = ColHdr, AutoSize = false, Width = 50, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(0, 5, 6, 0) });
            txtSaleNotes = new TextBox
            {
                Width       = 300,
                Font        = new Font("Segoe UI", 10f),
                BackColor   = ColInput,
                ForeColor   = Color.FromArgb(160, 190, 230),
                BorderStyle = BorderStyle.FixedSingle,
                Margin      = new Padding(0, 3, 0, 0)
            };
            PlaceholderHelper.SetPlaceholder(txtSaleNotes, "Notes (optional)");
            notesFlow.Controls.Add(txtSaleNotes);
            tbl.Controls.Add(notesFlow, 0, 4);

            // Save button
            var btnSave = MakeBtn("💾  Save Sale", ColGreen);
            btnSave.Dock  = DockStyle.Fill;
            btnSave.Font  = new Font("Segoe UI Black", 12f, FontStyle.Bold);
            btnSave.Click += BtnSaveSale_Click;
            tbl.Controls.Add(btnSave, 0, 5);

            // Clear button
            var btnClear = MakeBtn("🗑️  Clear Cart", ColRed);
            btnClear.Dock  = DockStyle.Fill;
            btnClear.Font  = new Font("Segoe UI Semibold", 10.5f);
            btnClear.Click += (s, e) => ClearCart();
            tbl.Controls.Add(btnClear, 0, 6);

            pnl.Controls.Add(tbl);
            return pnl;
        }

        private Panel BuildSaleHistoryPanel()
        {
            var pnl = MakeCardPanel(ColPurple);
            pnl.Margin = new Padding(0, 6, 0, 0);

            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 3,
                BackColor   = Color.Transparent,
                Padding     = new Padding(12, 6, 12, 6)
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            tbl.Controls.Add(new Label
            {
                Text      = "📅  Sale History",
                Font      = new Font("Segoe UI Black", 11f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            // Date filter row
            var filterFlow = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = false,
                BackColor     = Color.Transparent
            };
            filterFlow.Controls.Add(MakeLabel("From:", 45));
            dtpSaleFrom = MakeDatePicker();
            dtpSaleFrom.Value = DateTime.Today.AddDays(-30);
            filterFlow.Controls.Add(dtpSaleFrom);
            filterFlow.Controls.Add(MakeLabel("  To:", 38));
            dtpSaleTo = MakeDatePicker();
            filterFlow.Controls.Add(dtpSaleTo);
            var btnFilter = MakeBtn("🔍 Filter", ColAccent);
            btnFilter.Size  = new Size(90, 30);
            btnFilter.Click += (s, e) => LoadSaleHistory();
            filterFlow.Controls.Add(btnFilter);
            tbl.Controls.Add(filterFlow, 0, 1);

            dgvSaleHistory = MakeGrid();
            dgvSaleHistory.Columns.Add(new DataGridViewTextBoxColumn { Name = "colShId",    HeaderText = "Sale #",   Width = 70 });
            dgvSaleHistory.Columns.Add(new DataGridViewTextBoxColumn { Name = "colShDate",  HeaderText = "Date",     Width = 160 });
            dgvSaleHistory.Columns.Add(new DataGridViewTextBoxColumn { Name = "colShTotal", HeaderText = "Total",    Width = 110 });
            dgvSaleHistory.Columns.Add(new DataGridViewTextBoxColumn { Name = "colShDisc",  HeaderText = "Discount", Width = 90 });
            dgvSaleHistory.Columns.Add(new DataGridViewTextBoxColumn { Name = "colShNet",   HeaderText = "Net",      AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvSaleHistory.Columns.Add(new DataGridViewTextBoxColumn { Name = "colShNotes", HeaderText = "Notes",   Width = 180 });
            tbl.Controls.Add(dgvSaleHistory, 0, 2);

            pnl.Controls.Add(tbl);
            return pnl;
        }

        // ══════════════════════════════════════════════════════════════════
        //  TAB 3 — Purchase
        // ══════════════════════════════════════════════════════════════════
        private TabPage BuildTabPurchase()
        {
            var page = MakeTabPage("🛒  Purchase");

            var outer = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 2,
                BackColor   = Color.Transparent,
                Padding     = new Padding(4)
            };
            outer.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
            outer.RowStyles.Add(new RowStyle(SizeType.Percent, 40));

            var posSplit = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 2,
                RowCount    = 1,
                BackColor   = Color.Transparent
            };
            posSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 420));
            posSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            posSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            posSplit.Controls.Add(BuildPurchaseLeftPanel(),  0, 0);
            posSplit.Controls.Add(BuildPurchaseRightPanel(), 1, 0);
            outer.Controls.Add(posSplit, 0, 0);

            outer.Controls.Add(BuildPurchaseHistoryPanel(), 0, 1);
            page.Controls.Add(outer);
            return page;
        }

        private Panel BuildPurchaseLeftPanel()
        {
            var pnl = MakeCardPanel(ColAccent);
            pnl.Margin = new Padding(0, 0, 6, 0);

            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 6,
                BackColor   = Color.Transparent,
                Padding     = new Padding(14, 10, 14, 10)
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

            tbl.Controls.Add(new Label
            {
                Text      = "📦  Purchase Entry",
                Font      = new Font("Segoe UI Black", 12f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            // Item combo
            tbl.Controls.Add(BuildLabeledControl("ITEM", MakePurchaseItemCombo()), 0, 1);

            // Qty
            nudPurchaseQty = new NumericUpDown
            {
                Dock        = DockStyle.Fill,
                Minimum     = 1,
                Maximum     = 99999,
                Value       = 1,
                Font        = new Font("Segoe UI", 11f),
                BackColor   = ColInput,
                ForeColor   = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            tbl.Controls.Add(BuildLabeledControl("QUANTITY", nudPurchaseQty), 0, 2);

            // Price
            nudPurchasePrice = new NumericUpDown
            {
                Dock          = DockStyle.Fill,
                Minimum       = 0,
                Maximum       = 9999999,
                DecimalPlaces = 2,
                Font          = new Font("Segoe UI", 11f),
                BackColor     = ColInput,
                ForeColor     = Color.White,
                BorderStyle   = BorderStyle.FixedSingle
            };
            tbl.Controls.Add(BuildLabeledControl("PURCHASE PRICE (Rs.)", nudPurchasePrice), 0, 3);

            tbl.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent }, 0, 4);

            // Add to cart button
            var btnAdd = MakeBtn("➕  Add to Cart", ColGreen);
            btnAdd.Dock   = DockStyle.Fill;
            btnAdd.Font   = new Font("Segoe UI Black", 11f, FontStyle.Bold);
            btnAdd.Click += BtnAddToPurchaseCart_Click;
            tbl.Controls.Add(btnAdd, 0, 5);

            pnl.Controls.Add(tbl);
            return pnl;
        }

        private ComboBox MakePurchaseItemCombo()
        {
            cmbPurchaseItem = new ComboBox
            {
                Dock          = DockStyle.Fill,
                Font          = new Font("Segoe UI", 11f),
                BackColor     = ColInput,
                ForeColor     = Color.White,
                FlatStyle     = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            return cmbPurchaseItem;
        }

        private Panel BuildPurchaseRightPanel()
        {
            var pnl = MakeCardPanel(ColOrange);
            pnl.Margin = new Padding(6, 0, 0, 0);

            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 5,
                BackColor   = Color.Transparent,
                Padding     = new Padding(12, 8, 12, 8)
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

            tbl.Controls.Add(new Label
            {
                Text      = "🧾  Purchase Cart",
                Font      = new Font("Segoe UI Black", 12f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            dgvPurchaseCart = MakeGrid();
            dgvPurchaseCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPCId",    HeaderText = "ID",    Width = 45, Visible = false });
            dgvPurchaseCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPCName",  HeaderText = "Item",  AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvPurchaseCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPCQty",   HeaderText = "Qty",   Width = 60 });
            dgvPurchaseCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPCPrice", HeaderText = "Price", Width = 85 });
            dgvPurchaseCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPCTotal", HeaderText = "Total", Width = 90 });
            var pcRemove = new DataGridViewButtonColumn
            {
                Name       = "colPCRemove",
                HeaderText = "",
                Text       = "✕",
                UseColumnTextForButtonValue = true,
                Width      = 38,
                FlatStyle  = FlatStyle.Flat
            };
            dgvPurchaseCart.Columns.Add(pcRemove);
            dgvPurchaseCart.CellClick += DgvPurchaseCart_CellClick;
            tbl.Controls.Add(dgvPurchaseCart, 0, 1);

            lblPurchaseTotal = new Label
            {
                Text      = "TOTAL:  Rs. 0.00",
                Font      = new Font("Segoe UI Black", 14f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.FromArgb(12, 18, 38)
            };
            tbl.Controls.Add(lblPurchaseTotal, 0, 2);

            var btnSave = MakeBtn("💾  Save Purchase", ColAccent);
            btnSave.Dock  = DockStyle.Fill;
            btnSave.Font  = new Font("Segoe UI Black", 12f, FontStyle.Bold);
            btnSave.Click += BtnSavePurchase_Click;
            tbl.Controls.Add(btnSave, 0, 3);

            var btnClear = MakeBtn("🗑️  Clear", ColRed);
            btnClear.Dock  = DockStyle.Fill;
            btnClear.Font  = new Font("Segoe UI Semibold", 10.5f);
            btnClear.Click += (s, e) => ClearPurchaseCart();
            tbl.Controls.Add(btnClear, 0, 4);

            pnl.Controls.Add(tbl);
            return pnl;
        }

        private Panel BuildPurchaseHistoryPanel()
        {
            var pnl = MakeCardPanel(ColPurple);
            pnl.Margin = new Padding(0, 6, 0, 0);

            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 3,
                BackColor   = Color.Transparent,
                Padding     = new Padding(12, 6, 12, 6)
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            tbl.Controls.Add(new Label
            {
                Text      = "📅  Purchase History",
                Font      = new Font("Segoe UI Black", 11f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            var filterFlow = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = false,
                BackColor     = Color.Transparent
            };
            filterFlow.Controls.Add(MakeLabel("From:", 45));
            dtpPurchaseFrom = MakeDatePicker();
            dtpPurchaseFrom.Value = DateTime.Today.AddDays(-30);
            filterFlow.Controls.Add(dtpPurchaseFrom);
            filterFlow.Controls.Add(MakeLabel("  To:", 38));
            dtpPurchaseTo = MakeDatePicker();
            filterFlow.Controls.Add(dtpPurchaseTo);
            var btnFilter = MakeBtn("🔍 Filter", ColAccent);
            btnFilter.Size  = new Size(90, 30);
            btnFilter.Click += (s, e) => LoadPurchaseHistory();
            filterFlow.Controls.Add(btnFilter);
            tbl.Controls.Add(filterFlow, 0, 1);

            dgvPurchaseHistory = MakeGrid();
            dgvPurchaseHistory.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPhId",    HeaderText = "Purchase #", Width = 90 });
            dgvPurchaseHistory.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPhDate",  HeaderText = "Date",       Width = 180 });
            dgvPurchaseHistory.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPhTotal", HeaderText = "Total Amount", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            tbl.Controls.Add(dgvPurchaseHistory, 0, 2);

            pnl.Controls.Add(tbl);
            return pnl;
        }

        // ══════════════════════════════════════════════════════════════════
        //  HELPERS — UI Factories
        // ══════════════════════════════════════════════════════════════════
        private static TabPage MakeTabPage(string title)
        {
            var p = new TabPage(title)
            {
                BackColor = Color.FromArgb(15, 20, 40),
                ForeColor = Color.White,
                Font      = new Font("Segoe UI Semibold", 10.5f),
                Padding   = new Padding(6)
            };
            return p;
        }

        private static Panel MakeCardPanel(Color accentColor)
        {
            var pnl = new Panel { Dock = DockStyle.Fill, BackColor = ColCard };
            var bar = new Panel   { Dock = DockStyle.Top, Height = 5, BackColor = accentColor };
            pnl.Controls.Add(bar);
            return pnl;
        }

        private DataGridView MakeGrid()
        {
            var dgv = new DataGridView
            {
                Dock                = DockStyle.Fill,
                BackgroundColor     = Color.FromArgb(18, 25, 50),
                GridColor           = Color.FromArgb(35, 50, 85),
                BorderStyle         = BorderStyle.None,
                RowHeadersVisible   = false,
                AllowUserToAddRows  = false,
                ReadOnly            = true,
                SelectionMode       = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect         = false,
                Font                = new Font("Segoe UI", 10f),
                RowTemplate         = { Height = 32 },
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
            };
            dgv.DefaultCellStyle.BackColor          = Color.FromArgb(22, 30, 58);
            dgv.DefaultCellStyle.ForeColor          = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = ColAccent;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Padding            = new Padding(4, 0, 0, 0);
            dgv.AlternatingRowsDefaultCellStyle.BackColor        = Color.FromArgb(26, 35, 65);
            dgv.ColumnHeadersDefaultCellStyle.BackColor          = Color.FromArgb(15, 22, 50);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor          = ColHdr;
            dgv.ColumnHeadersDefaultCellStyle.Font               = new Font("Segoe UI Semibold", 10f);
            dgv.ColumnHeadersDefaultCellStyle.Padding            = new Padding(4, 0, 0, 0);
            dgv.ColumnHeadersHeight      = 38;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            return dgv;
        }

        private Button MakeBtn(string text, Color color)
        {
            var btn = new Button
            {
                Text      = text,
                Font      = new Font("Segoe UI Semibold", 9.5f),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand,
                Margin    = new Padding(0, 0, 6, 0),
                AutoSize  = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Light(color, 0.2f);
            btn.MouseLeave += (s, e) => btn.BackColor = color;
            return btn;
        }

        private static Label MakeLabel(string text, int width) =>
            new Label
            {
                Text      = text,
                Font      = new Font("Segoe UI Semibold", 9.5f),
                ForeColor = ColHdr,
                AutoSize  = false,
                Width     = width,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin    = new Padding(0, 5, 4, 0)
            };

        private static DateTimePicker MakeDatePicker() =>
            new DateTimePicker
            {
                Format    = DateTimePickerFormat.Short,
                Value     = DateTime.Today,
                Width     = 120,
                Font      = new Font("Segoe UI", 10f),
                CalendarForeColor  = Color.White,
                CalendarMonthBackground = Color.FromArgb(22, 30, 58),
                Margin    = new Padding(0, 3, 8, 0)
            };

        private static Label BuildStatLabel(string icon, string value, Color color) =>
            new Label
            {
                Text      = value,
                Font      = new Font("Segoe UI Black", 22f, FontStyle.Bold),
                ForeColor = color,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

        private static Panel MakeStatCard(string title, Label valueLabel, Color accentColor)
        {
            var card = new Panel
            {
                Size      = new Size(138, 78),
                BackColor = Color.FromArgb(18, 25, 52),
                Margin    = new Padding(0, 0, 10, 0)
            };
            var bar = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = accentColor };
            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 2,
                BackColor   = Color.Transparent,
                Padding     = new Padding(6, 4, 6, 4)
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var lbl = new Label
            {
                Text      = title.ToUpper(),
                Font      = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(120, 155, 210),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            tbl.Controls.Add(lbl, 0, 0);
            tbl.Controls.Add(valueLabel, 0, 1);

            card.Controls.Add(tbl);
            card.Controls.Add(bar);
            return card;
        }

        private static Panel BuildLabeledControl(string labelText, Control ctrl)
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            var lbl = new Label
            {
                Text      = labelText,
                Font      = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = ColHdr,
                Dock      = DockStyle.Top,
                Height    = 18,
                TextAlign = ContentAlignment.BottomLeft
            };
            ctrl.Dock = DockStyle.Fill;
            // Order matters: add ctrl first so lbl (Dock.Top) sits above
            p.Controls.Add(ctrl);
            p.Controls.Add(lbl);
            return p;
        }

        // ══════════════════════════════════════════════════════════════════
        //  DATA LOAD
        // ══════════════════════════════════════════════════════════════════
        private void LoadAll()
        {
            LoadItems();
            LoadServiceTypes();
            FilterSaleItems();
            PopulatePurchaseItemCombo();
            LoadSaleHistory();
            LoadPurchaseHistory();
        }

        private void LoadItems()
        {
            string search = txtItemSearch?.Text ?? "";
            _items = _svc.GetAllItems(search);

            dgvItems.Rows.Clear();
            foreach (var item in _items)
            {
                string status = item.IsOutOfStock ? "Out of Stock"
                              : item.IsLowStock   ? "Low Stock"
                              :                     "OK";
                dgvItems.Rows.Add(
                    item.ItemId,
                    item.ItemName,
                    item.Unit,
                    item.StockQty,
                    $"Rs. {item.PurchasePrice:N2}",
                    $"Rs. {item.SalePrice:N2}",
                    item.MinStockLevel,
                    status);
            }

            // Update stat cards
            if (lblStatTotal != null)
            {
                lblStatTotal.Text = _items.Count.ToString();
                lblStatLow.Text   = _items.Count(i => i.IsLowStock && !i.IsOutOfStock).ToString();
                lblStatOut.Text   = _items.Count(i => i.IsOutOfStock).ToString();
            }
        }

        private void LoadServiceTypes()
        {
            _serviceTypes = _svc.GetServiceTypes();
            dgvServiceTypes.Rows.Clear();
            foreach (var st in _serviceTypes)
                dgvServiceTypes.Rows.Add(st.ServiceTypeId, st.ServiceTypeName);
        }

        private void FilterSaleItems()
        {
            string search = txtSaleSearch?.Text?.Trim() ?? "";
            var filtered = string.IsNullOrEmpty(search)
                ? _items
                : _items.Where(i => i.ItemName.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();

            dgvSaleItems.Rows.Clear();
            foreach (var item in filtered)
                dgvSaleItems.Rows.Add(item.ItemId, item.ItemName, item.StockQty, $"Rs. {item.SalePrice:N2}");
        }

        private void PopulatePurchaseItemCombo()
        {
            if (cmbPurchaseItem == null) return;
            cmbPurchaseItem.Items.Clear();
            foreach (var item in _items)
                cmbPurchaseItem.Items.Add(new PSComboItem(item.ItemId, item.ItemName));
            if (cmbPurchaseItem.Items.Count > 0) cmbPurchaseItem.SelectedIndex = 0;
        }

        private void LoadSaleHistory()
        {
            var sales = _svc.GetSales(dtpSaleFrom?.Value, dtpSaleTo?.Value.AddDays(1));
            dgvSaleHistory.Rows.Clear();
            foreach (var s in sales)
                dgvSaleHistory.Rows.Add(s.SaleId, s.Date.ToString("dd MMM yyyy  HH:mm"), $"Rs. {s.TotalAmount:N2}", $"Rs. {s.Discount:N2}", $"Rs. {s.NetTotal:N2}", s.Notes);
        }

        private void LoadPurchaseHistory()
        {
            var purchases = _svc.GetPurchases(dtpPurchaseFrom?.Value, dtpPurchaseTo?.Value.AddDays(1));
            dgvPurchaseHistory.Rows.Clear();
            foreach (var p in purchases)
                dgvPurchaseHistory.Rows.Add(p.PurchaseId, p.Date.ToString("dd MMM yyyy  HH:mm"), $"Rs. {p.TotalAmount:N2}");
        }

        // ══════════════════════════════════════════════════════════════════
        //  CELL FORMATTING
        // ══════════════════════════════════════════════════════════════════
        private void DgvItems_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvItems.Rows.Count) return;
            var row = dgvItems.Rows[e.RowIndex];

            string? status = row.Cells["colItemStat"].Value?.ToString();
            if (status == null) return;

            var cellStyle = e.CellStyle;
            if (cellStyle == null) return;

            if (status == "Out of Stock")
            {
                row.DefaultCellStyle.BackColor          = Color.FromArgb(60, 20, 20);
                row.DefaultCellStyle.ForeColor          = Color.FromArgb(255, 140, 140);
                row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(140, 40, 40);
            }
            else if (status == "Low Stock")
            {
                row.DefaultCellStyle.BackColor          = Color.FromArgb(55, 45, 10);
                row.DefaultCellStyle.ForeColor          = Color.FromArgb(255, 220, 100);
                row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(130, 100, 20);
            }
            else
            {
                row.DefaultCellStyle.BackColor          = Color.Empty;
                row.DefaultCellStyle.ForeColor          = Color.Empty;
                row.DefaultCellStyle.SelectionBackColor = Color.Empty;
            }

            // Colour the status cell specifically
            if (dgvItems.Columns[e.ColumnIndex].Name == "colItemStat")
            {
                cellStyle.ForeColor = status == "Out of Stock" ? ColRed
                                    : status == "Low Stock"    ? ColYellow
                                    :                            ColGreen;
                cellStyle.Font = new Font("Segoe UI Semibold", 9.5f);
            }
        }

        // ══════════════════════════════════════════════════════════════════
        //  ITEM CRUD EVENT HANDLERS
        // ══════════════════════════════════════════════════════════════════
        private void BtnAddItem_Click(object? sender, EventArgs e)
        {
            using var dlg = new ItemDialog("➕  Add New Item", null);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            var (ok, msg) = _svc.AddItem(dlg.ResultItem!);
            ShowResult(ok, msg, "Item Added");
            if (ok) { LoadItems(); FilterSaleItems(); PopulatePurchaseItemCombo(); }
        }

        private void BtnEditItem_Click(object? sender, EventArgs e)
        {
            if (dgvItems.SelectedRows.Count == 0) { Warn("Please select an item to edit."); return; }
            var row    = dgvItems.SelectedRows[0];
            int itemId = Convert.ToInt32(row.Cells["colItemId"].Value);
            var item   = _items.FirstOrDefault(i => i.ItemId == itemId);
            if (item == null) return;

            using var dlg = new ItemDialog("✏️  Edit Item", item);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            dlg.ResultItem!.ItemId = itemId;
            var (ok, msg) = _svc.UpdateItem(dlg.ResultItem);
            ShowResult(ok, msg, "Item Updated");
            if (ok) { LoadItems(); FilterSaleItems(); PopulatePurchaseItemCombo(); }
        }

        private void BtnDeleteItem_Click(object? sender, EventArgs e)
        {
            if (dgvItems.SelectedRows.Count == 0) { Warn("Please select an item to delete."); return; }
            int itemId = Convert.ToInt32(dgvItems.SelectedRows[0].Cells["colItemId"].Value);
            string name = dgvItems.SelectedRows[0].Cells["colItemName"].Value?.ToString() ?? "";
            if (MessageBox.Show($"Delete item '{name}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            var (ok, msg) = _svc.DeleteItem(itemId);
            ShowResult(ok, msg, "Item Deleted");
            if (ok) { LoadItems(); FilterSaleItems(); PopulatePurchaseItemCombo(); }
        }

        // ══════════════════════════════════════════════════════════════════
        //  SERVICE TYPE CRUD EVENT HANDLERS
        // ══════════════════════════════════════════════════════════════════
        private void BtnAddServiceType_Click(object? sender, EventArgs e)
        {
            string? name = InputBox("➕  Add Service Type", "Enter service type name:");
            if (string.IsNullOrWhiteSpace(name)) return;
            var (ok, msg) = _svc.AddServiceType(name.Trim());
            ShowResult(ok, msg, "Service Type Added");
            if (ok) LoadServiceTypes();
        }

        private void BtnEditServiceType_Click(object? sender, EventArgs e)
        {
            if (dgvServiceTypes.SelectedRows.Count == 0) { Warn("Please select a service type to edit."); return; }
            int    id   = Convert.ToInt32(dgvServiceTypes.SelectedRows[0].Cells["colStId"].Value);
            string cur  = dgvServiceTypes.SelectedRows[0].Cells["colStName"].Value?.ToString() ?? "";
            string? name = InputBox("✏️  Edit Service Type", "Enter new name:", cur);
            if (string.IsNullOrWhiteSpace(name)) return;
            var (ok, msg) = _svc.UpdateServiceType(id, name.Trim());
            ShowResult(ok, msg, "Service Type Updated");
            if (ok) LoadServiceTypes();
        }

        private void BtnDeleteServiceType_Click(object? sender, EventArgs e)
        {
            if (dgvServiceTypes.SelectedRows.Count == 0) { Warn("Please select a service type to delete."); return; }
            int    id   = Convert.ToInt32(dgvServiceTypes.SelectedRows[0].Cells["colStId"].Value);
            string name = dgvServiceTypes.SelectedRows[0].Cells["colStName"].Value?.ToString() ?? "";
            if (MessageBox.Show($"Delete service type '{name}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            var (ok, msg) = _svc.DeleteServiceType(id);
            ShowResult(ok, msg, "Service Type Deleted");
            if (ok) LoadServiceTypes();
        }

        // ══════════════════════════════════════════════════════════════════
        //  SALE (POS) LOGIC
        // ══════════════════════════════════════════════════════════════════
        private void DgvSaleItems_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            AddSelectedItemToCart();
        }

        private void BtnAddToCart_Click(object? sender, EventArgs e) => AddSelectedItemToCart();

        private void AddSelectedItemToCart()
        {
            if (dgvSaleItems.SelectedRows.Count == 0) { Warn("Please select an item from the list."); return; }
            var row    = dgvSaleItems.SelectedRows[0];
            int itemId = Convert.ToInt32(row.Cells["colSIId"].Value);
            var item   = _items.FirstOrDefault(i => i.ItemId == itemId);
            if (item == null) return;

            int qty = (int)nudSaleQty.Value;
            if (item.StockQty < qty) { Warn($"Insufficient stock. Available: {item.StockQty} {item.Unit}"); return; }

            // Merge if already in cart
            var existing = _cartItems.FirstOrDefault(c => c.ItemId == itemId);
            if (existing != null)
            {
                if (item.StockQty < existing.Quantity + qty) { Warn("Insufficient stock for requested quantity."); return; }
                existing.Quantity += qty;
            }
            else
            {
                _cartItems.Add(new PrintSaleItem
                {
                    ItemId   = item.ItemId,
                    ItemName = item.ItemName,
                    Quantity = qty,
                    Price    = item.SalePrice
                });
            }

            RefreshCartGrid();
            nudSaleQty.Value = 1;
        }

        private void RefreshCartGrid()
        {
            dgvCart.Rows.Clear();
            foreach (var ci in _cartItems)
                dgvCart.Rows.Add(ci.ItemId, ci.ItemName, ci.Quantity, $"Rs. {ci.Price:N2}", $"Rs. {ci.Total:N2}", "✕");
            RefreshSaleTotals();
        }

        private void RefreshSaleTotals()
        {
            decimal total   = _cartItems.Sum(c => c.Total);
            decimal disc    = nudDiscount?.Value ?? 0;
            decimal net     = Math.Max(0, total - disc);
            if (lblSaleTotal != null) lblSaleTotal.Text = $"TOTAL:  Rs. {total:N2}";
            if (lblSaleNet   != null) lblSaleNet.Text   = $"NET:    Rs. {net:N2}";
        }

        private void DgvCart_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvCart.Columns[e.ColumnIndex].Name != "colCartRemove") return;
            int itemId = Convert.ToInt32(dgvCart.Rows[e.RowIndex].Cells["colCartId"].Value);
            _cartItems.RemoveAll(c => c.ItemId == itemId);
            RefreshCartGrid();
        }

        private void BtnSaveSale_Click(object? sender, EventArgs e)
        {
            if (_cartItems.Count == 0) { Warn("Cart is empty. Please add items before saving."); return; }

            string notesText = txtSaleNotes?.Text ?? "";
            if (notesText == "Notes (optional)") notesText = "";

            var sale = new PrintSale
            {
                Date     = DateTime.Now,
                Discount = nudDiscount?.Value ?? 0,
                Notes    = notesText,
                Items    = new List<PrintSaleItem>(_cartItems)
            };

            var (ok, msg, _) = _svc.AddSale(sale);
            ShowResult(ok, msg, "Sale Saved");
            if (ok)
            {
                ClearCart();
                LoadItems();
                FilterSaleItems();
                LoadSaleHistory();
            }
        }

        private void ClearCart()
        {
            _cartItems.Clear();
            dgvCart.Rows.Clear();
            if (nudDiscount != null) nudDiscount.Value = 0;
            if (txtSaleNotes != null) txtSaleNotes.Clear();
            RefreshSaleTotals();
        }

        // ══════════════════════════════════════════════════════════════════
        //  PURCHASE LOGIC
        // ══════════════════════════════════════════════════════════════════
        private void BtnAddToPurchaseCart_Click(object? sender, EventArgs e)
        {
            if (cmbPurchaseItem.SelectedItem is not PSComboItem selected) { Warn("Please select an item."); return; }
            int qty   = (int)nudPurchaseQty.Value;
            decimal price = nudPurchasePrice.Value;

            var existing = _purchaseCart.FirstOrDefault(c => c.ItemId == selected.Id);
            if (existing != null)
                existing.Quantity += qty;
            else
                _purchaseCart.Add(new PrintPurchaseItem
                {
                    ItemId   = selected.Id,
                    ItemName = selected.Name,
                    Quantity = qty,
                    Price    = price
                });

            RefreshPurchaseCartGrid();
            nudPurchaseQty.Value   = 1;
            nudPurchasePrice.Value = 0;
        }

        private void RefreshPurchaseCartGrid()
        {
            dgvPurchaseCart.Rows.Clear();
            foreach (var ci in _purchaseCart)
                dgvPurchaseCart.Rows.Add(ci.ItemId, ci.ItemName, ci.Quantity, $"Rs. {ci.Price:N2}", $"Rs. {ci.Total:N2}", "✕");

            decimal total = _purchaseCart.Sum(c => c.Total);
            if (lblPurchaseTotal != null) lblPurchaseTotal.Text = $"TOTAL:  Rs. {total:N2}";
        }

        private void DgvPurchaseCart_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvPurchaseCart.Columns[e.ColumnIndex].Name != "colPCRemove") return;
            int itemId = Convert.ToInt32(dgvPurchaseCart.Rows[e.RowIndex].Cells["colPCId"].Value);
            _purchaseCart.RemoveAll(c => c.ItemId == itemId);
            RefreshPurchaseCartGrid();
        }

        private void BtnSavePurchase_Click(object? sender, EventArgs e)
        {
            if (_purchaseCart.Count == 0) { Warn("Purchase cart is empty."); return; }

            var purchase = new PrintPurchase
            {
                Date  = DateTime.Now,
                Items = new List<PrintPurchaseItem>(_purchaseCart)
            };

            var (ok, msg) = _svc.AddPurchase(purchase);
            ShowResult(ok, msg, "Purchase Saved");
            if (ok)
            {
                ClearPurchaseCart();
                LoadItems();
                FilterSaleItems();
                PopulatePurchaseItemCombo();
                LoadPurchaseHistory();
            }
        }

        private void ClearPurchaseCart()
        {
            _purchaseCart.Clear();
            dgvPurchaseCart.Rows.Clear();
            if (lblPurchaseTotal != null) lblPurchaseTotal.Text = "TOTAL:  Rs. 0.00";
        }

        // ══════════════════════════════════════════════════════════════════
        //  UTILITY
        // ══════════════════════════════════════════════════════════════════
        private static void ShowResult(bool ok, string msg, string title)
        {
            if (ok) MessageBox.Show(msg, title,  MessageBoxButtons.OK, MessageBoxIcon.Information);
            else    MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static void Warn(string msg) =>
            MessageBox.Show(msg, "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private string? InputBox(string title, string prompt, string defaultValue = "")
        {
            using var dlg = new InputBoxDialog(title, prompt, defaultValue);
            dlg.ShowDialog(this);
            return dlg.InputValue;
        }
    }

    // ══════════════════════════════════════════════════════════════════════
    //  Placeholder helper (inline, no external dependency)
    // ══════════════════════════════════════════════════════════════════════
    internal static class PlaceholderHelper
    {
        public static void SetPlaceholder(TextBox tb, string placeholder)
        {
            tb.Text      = placeholder;
            tb.ForeColor = Color.FromArgb(100, 130, 170);

            tb.Enter += (s, e) =>
            {
                if (tb.Text == placeholder)
                {
                    tb.Text      = "";
                    tb.ForeColor = Color.White;
                }
            };
            tb.Leave += (s, e) =>
            {
                if (string.IsNullOrEmpty(tb.Text))
                {
                    tb.Text      = placeholder;
                    tb.ForeColor = Color.FromArgb(100, 130, 170);
                }
            };
        }
    }

    // ══════════════════════════════════════════════════════════════════════
    //  InputBoxDialog  (simple dark-themed single-line input dialog)
    // ══════════════════════════════════════════════════════════════════════
    internal class InputBoxDialog : Form
    {
        public string? InputValue { get; private set; }

        private readonly TextBox _txt;

        public InputBoxDialog(string title, string prompt, string defaultValue = "")
        {
            this.Text            = title;
            this.Size            = new Size(400, 180);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.BackColor       = Color.FromArgb(22, 30, 58);
            this.ForeColor       = Color.White;
            this.Font            = new Font("Segoe UI", 10f);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;

            var lbl = new Label
            {
                Text      = prompt,
                Location  = new Point(16, 20),
                Size      = new Size(356, 22),
                ForeColor = Color.FromArgb(140, 180, 255)
            };

            _txt = new TextBox
            {
                Location    = new Point(16, 50),
                Size        = new Size(356, 30),
                BackColor   = Color.FromArgb(30, 42, 75),
                ForeColor   = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font        = new Font("Segoe UI", 11f),
                Text        = defaultValue
            };

            var btnOk = new Button
            {
                Text      = "✔  OK",
                Location  = new Point(180, 100),
                Size      = new Size(90, 34),
                BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand
            };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += (s, e) =>
            {
                InputValue   = _txt.Text;
                DialogResult = DialogResult.OK;
                Close();
            };

            var btnCancel = new Button
            {
                Text      = "✕  Cancel",
                Location  = new Point(282, 100),
                Size      = new Size(90, 34),
                BackColor = Color.FromArgb(80, 30, 30),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;
            this.Controls.AddRange(new Control[] { lbl, _txt, btnOk, btnCancel });
        }
    }

    // ══════════════════════════════════════════════════════════════════════
    //  ItemDialog  (dark-themed form for Add/Edit PrintItem)
    // ══════════════════════════════════════════════════════════════════════
    internal class ItemDialog : Form
    {
        public PrintItem? ResultItem { get; private set; }

        private readonly TextBox       txtName         = null!;
        private readonly TextBox       txtUnit         = null!;
        private readonly NumericUpDown nudStock        = null!;
        private readonly NumericUpDown nudPurchase     = null!;
        private readonly NumericUpDown nudSale         = null!;
        private readonly NumericUpDown nudMinStock     = null!;

        private static readonly Color DlgBg    = Color.FromArgb(22, 30, 58);
        private static readonly Color DlgInput = Color.FromArgb(30, 42, 75);

        public ItemDialog(string title, PrintItem? existing)
        {
            this.Text            = title;
            this.Size            = new Size(440, 430);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.BackColor       = DlgBg;
            this.ForeColor       = Color.White;
            this.Font            = new Font("Segoe UI", 10f);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;

            var accentBar = new Panel { Dock = DockStyle.Top, Height = 5, BackColor = Color.FromArgb(41, 128, 185) };

            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 8,
                BackColor   = Color.Transparent,
                Padding     = new Padding(20, 14, 20, 10)
            };
            for (int i = 0; i < 7; i++) tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            txtName = MakeField("ITEM NAME");
            txtUnit = MakeField("UNIT  (e.g. Sheet, Page, Pack)");
            txtUnit.Text = existing?.Unit ?? "Sheet";

            nudStock    = MakeNud(0,    999999, 0,  false);
            nudPurchase = MakeNud(0, 9999999,  2, false);
            nudSale     = MakeNud(0, 9999999,  2, false);
            nudMinStock = MakeNud(0,    999999, 0,  false);

            if (existing != null)
            {
                txtName.Text         = existing.ItemName;
                txtUnit.Text         = existing.Unit;
                nudStock.Value       = existing.StockQty;
                nudPurchase.Value    = existing.PurchasePrice;
                nudSale.Value        = existing.SalePrice;
                nudMinStock.Value    = existing.MinStockLevel;
            }

            tbl.Controls.Add(LabeledRow("ITEM NAME",                    txtName),     0, 0);
            tbl.Controls.Add(LabeledRow("UNIT",                          txtUnit),     0, 1);
            tbl.Controls.Add(LabeledRow("STOCK QUANTITY",                nudStock),    0, 2);
            tbl.Controls.Add(LabeledRow("PURCHASE PRICE (Rs.)",          nudPurchase), 0, 3);
            tbl.Controls.Add(LabeledRow("SALE PRICE (Rs.)",              nudSale),     0, 4);
            tbl.Controls.Add(LabeledRow("MINIMUM STOCK LEVEL (Alert at)", nudMinStock), 0, 5);

            // Buttons
            var btnFlow = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                BackColor     = Color.Transparent,
                Padding       = new Padding(0, 8, 0, 0)
            };
            var btnSave = new Button
            {
                Text      = "💾  Save",
                Size      = new Size(110, 38),
                BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand,
                Font      = new Font("Segoe UI Semibold", 10f)
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            var btnCancel = new Button
            {
                Text      = "✕  Cancel",
                Size      = new Size(110, 38),
                BackColor = Color.FromArgb(80, 30, 30),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand,
                Font      = new Font("Segoe UI Semibold", 10f),
                Margin    = new Padding(6, 0, 0, 0)
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            btnFlow.Controls.AddRange(new Control[] { btnSave, btnCancel });
            tbl.Controls.Add(btnFlow, 0, 6);

            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
            this.Controls.Add(tbl);
            this.Controls.Add(accentBar);
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Item name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ResultItem = new PrintItem
            {
                ItemName      = txtName.Text.Trim(),
                Unit          = string.IsNullOrWhiteSpace(txtUnit.Text) ? "Sheet" : txtUnit.Text.Trim(),
                StockQty      = (int)nudStock.Value,
                PurchasePrice = nudPurchase.Value,
                SalePrice     = nudSale.Value,
                MinStockLevel = (int)nudMinStock.Value
            };
            DialogResult = DialogResult.OK;
            Close();
        }

        private static TextBox MakeField(string placeholder)
        {
            return new TextBox
            {
                Dock        = DockStyle.Fill,
                Font        = new Font("Segoe UI", 11f),
                BackColor   = DlgInput,
                ForeColor   = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private static NumericUpDown MakeNud(decimal min, decimal max, int decimals, bool dummy)
        {
            return new NumericUpDown
            {
                Dock          = DockStyle.Fill,
                Minimum       = min,
                Maximum       = max,
                DecimalPlaces = decimals,
                Font          = new Font("Segoe UI", 11f),
                BackColor     = DlgInput,
                ForeColor     = Color.White,
                BorderStyle   = BorderStyle.FixedSingle
            };
        }

        private static Panel LabeledRow(string labelText, Control ctrl)
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            var lbl = new Label
            {
                Text      = labelText,
                Font      = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 160, 255),
                Dock      = DockStyle.Top,
                Height    = 18,
                TextAlign = ContentAlignment.BottomLeft
            };
            ctrl.Dock = DockStyle.Fill;
            p.Controls.Add(ctrl);
            p.Controls.Add(lbl);
            return p;
        }
    }
}
