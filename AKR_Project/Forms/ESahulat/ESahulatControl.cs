using AKR_Project.Models;
using AKR_Project.Services;

namespace AKR_Project.Forms.ESahulat
{
    // ── Small helper: ComboBox item that carries an int ID ─────────────────────
    internal class ESComboItem
    {
        public int    Id   { get; }
        public string Name { get; }
        public ESComboItem(int id, string name) { Id = id; Name = name; }
        public override string ToString() => Name;
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //  ESahulatControl
    // ═══════════════════════════════════════════════════════════════════════════
    public class ESahulatControl : UserControl
    {
        // ── Service ────────────────────────────────────────────────────────────
        private readonly ESahulatService _service = new();

        // ── Stat card labels ───────────────────────────────────────────────────
        private Label lblTotalDeposits  = null!;
        private Label lblTodayEntries   = null!;
        private Label lblTodayIncome    = null!;
        private Label lblTotalIncome    = null!;

        // ── Entry form ─────────────────────────────────────────────────────────
        private TextBox        txtCustomerName = null!;
        private ComboBox       cmbServiceType  = null!;
        private NumericUpDown  nudFee          = null!;
        private NumericUpDown  nudGovtFee      = null!;
        private TextBox        txtNotes        = null!;

        // ── Deposit section ────────────────────────────────────────────────────
        private NumericUpDown nudDeposit     = null!;
        private TextBox       txtDepositDesc = null!;

        // ── Service-type mini-grid ─────────────────────────────────────────────
        private DataGridView dgvServiceTypes = null!;

        // ── Entries tab ────────────────────────────────────────────────────────
        private TextBox       txtSearch   = null!;
        private DateTimePicker dtpFrom    = null!;
        private DateTimePicker dtpTo      = null!;
        private DataGridView  dgvEntries  = null!;
        private Label         lblEntrySummary = null!;

        // ── Deposits tab ───────────────────────────────────────────────────────
        private DateTimePicker dtpDepFrom    = null!;
        private DateTimePicker dtpDepTo      = null!;
        private DataGridView   dgvDeposits   = null!;
        private Label          lblDepSummary = null!;

        // ══════════════════════════════════════════════════════════════════════
        //  CONSTRUCTOR
        // ══════════════════════════════════════════════════════════════════════
        public ESahulatControl()
        {
            this.Dock      = DockStyle.Fill;
            this.BackColor = Color.FromArgb(15, 20, 40);
            BuildLayout();
            RefreshAll();
        }

        // ══════════════════════════════════════════════════════════════════════
        //  MASTER LAYOUT
        // ══════════════════════════════════════════════════════════════════════
        private void BuildLayout()
        {
            var root = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 3,
                BackColor   = Color.Transparent,
                Padding     = new Padding(10, 8, 10, 8)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));  // 0 Title
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 118)); // 1 Stat cards
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // 2 Main content

            // ── Title ──────────────────────────────────────────────────────────
            root.Controls.Add(new Label
            {
                Text      = "🪪  Nadra E-Sahulat",
                Font      = new Font("Segoe UI Black", 15f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            // ── Stat cards ─────────────────────────────────────────────────────
            root.Controls.Add(BuildStatCardsRow(), 0, 1);

            // ── Main split ─────────────────────────────────────────────────────
            var split = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 2,
                RowCount    = 1,
                BackColor   = Color.Transparent,
                Margin      = new Padding(0, 6, 0, 0)
            };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 450)); // Left
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); // Right
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            split.Controls.Add(BuildLeftPanel(),  0, 0);
            split.Controls.Add(BuildRightPanel(), 1, 0);
            root.Controls.Add(split, 0, 2);

            this.Controls.Add(root);
        }

        // ══════════════════════════════════════════════════════════════════════
        //  STAT CARDS
        // ══════════════════════════════════════════════════════════════════════
        private FlowLayoutPanel BuildStatCardsRow()
        {
            var flow = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = false,
                BackColor     = Color.Transparent,
                Padding       = new Padding(0, 4, 0, 4)
            };

            var (c1, l1) = MakeStatCard("💰 Total Deposits",  "Rs. 0.00", Color.FromArgb(41, 128, 185));
            var (c2, l2) = MakeStatCard("📋 Today Entries",   "0",        Color.FromArgb(142, 68, 173));
            var (c3, l3) = MakeStatCard("💵 Today Income",    "Rs. 0.00", Color.FromArgb(39, 174, 96));
            var (c4, l4) = MakeStatCard("📊 Total Income (All)", "Rs. 0.00", Color.FromArgb(22, 160, 133));

            lblTotalDeposits = l1;
            lblTodayEntries  = l2;
            lblTodayIncome   = l3;
            lblTotalIncome   = l4;

            flow.Controls.AddRange(new Control[] { c1, c2, c3, c4 });
            return flow;
        }

        private (Panel card, Label valueLabel) MakeStatCard(string title, string value, Color accentColor)
        {
            var card = new Panel
            {
                Size      = new Size(220, 100),
                BackColor = Color.FromArgb(22, 30, 58),
                Margin    = new Padding(0, 0, 12, 0)
            };
            // Accent top bar
            card.Controls.Add(new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 4,
                BackColor = accentColor
            });

            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 2,
                BackColor   = Color.Transparent,
                Padding     = new Padding(14, 8, 14, 8)
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            tbl.Controls.Add(new Label
            {
                Text      = title,
                Font      = new Font("Segoe UI Semibold", 9f),
                ForeColor = Color.FromArgb(140, 180, 255),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            var lblVal = new Label
            {
                Text      = value,
                Font      = new Font("Segoe UI Black", 14f, FontStyle.Bold),
                ForeColor = accentColor,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            tbl.Controls.Add(lblVal, 0, 1);

            card.Controls.Add(tbl);
            return (card, lblVal);
        }

        // ══════════════════════════════════════════════════════════════════════
        //  LEFT PANEL
        // ══════════════════════════════════════════════════════════════════════
        private Panel BuildLeftPanel()
        {
            var outer = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.Transparent,
                Margin    = new Padding(0, 0, 8, 0)
            };

            var scroll = new Panel
            {
                Dock        = DockStyle.Fill,
                BackColor   = Color.Transparent,
                AutoScroll  = true
            };

            // ── Section A: New Customer Entry ──────────────────────────────────
            var secA = BuildSectionPanel("New Customer Entry", Color.FromArgb(41, 128, 185));
            var tblA = new TableLayoutPanel
            {
                Dock        = DockStyle.Top,
                ColumnCount = 1,
                RowCount    = 7,
                BackColor   = Color.Transparent,
                Padding     = new Padding(14, 8, 14, 14),
                AutoSize    = true
            };
            tblA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tblA.RowStyles.Add(new RowStyle(SizeType.Absolute, 60)); // Customer Name
            tblA.RowStyles.Add(new RowStyle(SizeType.Absolute, 60)); // Service Type
            tblA.RowStyles.Add(new RowStyle(SizeType.Absolute, 60)); // Fee
            tblA.RowStyles.Add(new RowStyle(SizeType.Absolute, 70)); // Govt Fee + hint
            tblA.RowStyles.Add(new RowStyle(SizeType.Absolute, 90)); // Notes
            tblA.RowStyles.Add(new RowStyle(SizeType.Absolute, 50)); // Save button
            tblA.RowStyles.Add(new RowStyle(SizeType.Absolute, 12)); // Bottom padding

            tblA.Controls.Add(MakeFieldRow("Customer Name:", out txtCustomerName), 0, 0);

            // Service Type row (combo)
            var rowSvc = MakeLabeledCombo("Service Type:", out cmbServiceType);
            tblA.Controls.Add(rowSvc, 0, 1);

            tblA.Controls.Add(MakeNudRow("Fee Charged (Rs.):", out nudFee, 0, 99999, 2), 0, 2);

            // Govt Fee row with hint label
            var rowGovt = MakeNudRowWithHint("Govt Fee (Rs.):", out nudGovtFee, 0, 99999, 2, "for reference only");
            tblA.Controls.Add(rowGovt, 0, 3);

            tblA.Controls.Add(MakeNotesRow("Notes:", out txtNotes), 0, 4);

            var btnSave = MakeBtn("💾  Save Entry", Color.FromArgb(39, 174, 96));
            btnSave.Dock   = DockStyle.Fill;
            btnSave.Height = 40;
            btnSave.Font   = new Font("Segoe UI Semibold", 11f);
            btnSave.Click += BtnSaveEntry_Click;
            tblA.Controls.Add(btnSave, 0, 5);
            tblA.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent }, 0, 6);

            secA.Controls.Add(tblA);

            // ── Section B: Deposit + Service Types ────────────────────────────
            var secB = BuildSectionPanel("Add Wallet Deposit", Color.FromArgb(22, 160, 133));
            var tblB = new TableLayoutPanel
            {
                Dock        = DockStyle.Top,
                ColumnCount = 1,
                RowCount    = 9,
                BackColor   = Color.Transparent,
                Padding     = new Padding(14, 8, 14, 14),
                AutoSize    = true
            };
            tblB.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tblB.RowStyles.Add(new RowStyle(SizeType.Absolute, 62)); // Deposit amount
            tblB.RowStyles.Add(new RowStyle(SizeType.Absolute, 52)); // Desc textbox
            tblB.RowStyles.Add(new RowStyle(SizeType.Absolute, 48)); // Add Deposit btn
            tblB.RowStyles.Add(new RowStyle(SizeType.Absolute, 18)); // Divider
            tblB.RowStyles.Add(new RowStyle(SizeType.Absolute, 30)); // Section label
            tblB.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));// Service types grid
            tblB.RowStyles.Add(new RowStyle(SizeType.Absolute, 46)); // CRUD buttons
            tblB.RowStyles.Add(new RowStyle(SizeType.Absolute, 12)); // Bottom padding

            tblB.Controls.Add(MakeNudRow("Deposit Amount (Rs.):", out nudDeposit, 1, 9999999, 2), 0, 0);

            // Deposit description textbox
            txtDepositDesc = new TextBox
            {
                Dock        = DockStyle.Fill,
                BackColor   = Color.FromArgb(35, 50, 90),
                ForeColor   = Color.FromArgb(160, 170, 190),
                Font        = new Font("Segoe UI", 10.5f),
                BorderStyle = BorderStyle.FixedSingle,
                Text        = "Deposit description..."
            };
            WirePlaceholder(txtDepositDesc, "Deposit description...");
            tblB.Controls.Add(txtDepositDesc, 0, 1);

            var btnAddDep = MakeBtn("💰  Add Deposit", Color.FromArgb(41, 128, 185));
            btnAddDep.Dock   = DockStyle.Fill;
            btnAddDep.Click += BtnAddDeposit_Click;
            tblB.Controls.Add(btnAddDep, 0, 2);

            // Divider
            var divider = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.FromArgb(40, 55, 90),
                Margin    = new Padding(0, 6, 0, 6),
                Height    = 1
            };
            tblB.Controls.Add(divider, 0, 3);

            tblB.Controls.Add(new Label
            {
                Text      = "Service Types",
                Font      = new Font("Segoe UI Semibold", 10f),
                ForeColor = Color.FromArgb(140, 180, 255),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 4);

            // Mini service-types grid
            dgvServiceTypes = MakeMiniGrid();
            dgvServiceTypes.Columns.Add(new DataGridViewTextBoxColumn { Name = "colStId",   HeaderText = "ID",           Visible = false });
            dgvServiceTypes.Columns.Add(new DataGridViewTextBoxColumn { Name = "colStName", HeaderText = "Service Name", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvServiceTypes.Dock = DockStyle.Fill;
            tblB.Controls.Add(dgvServiceTypes, 0, 5);

            // CRUD buttons for service types
            var flowCrud = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = false,
                BackColor     = Color.Transparent,
                Margin        = new Padding(0, 4, 0, 0)
            };
            var btnStAdd  = MakeBtn("➕ Add",  Color.FromArgb(39, 174, 96));   btnStAdd.Size  = new Size(88, 32); btnStAdd.Click  += BtnStAdd_Click;
            var btnStEdit = MakeBtn("✏️ Edit", Color.FromArgb(230, 126, 34));  btnStEdit.Size = new Size(88, 32); btnStEdit.Click += BtnStEdit_Click;
            var btnStDel  = MakeBtn("🗑️ Del",  Color.FromArgb(192, 57, 43));   btnStDel.Size  = new Size(80, 32); btnStDel.Click  += BtnStDel_Click;
            flowCrud.Controls.AddRange(new Control[] { btnStAdd, btnStEdit, btnStDel });
            tblB.Controls.Add(flowCrud, 0, 6);

            tblB.Controls.Add(new Panel { BackColor = Color.Transparent }, 0, 7);

            secB.Controls.Add(tblB);

            // Stack both sections in the scroll panel
            // (Add B first so it sits below A in AutoSize stacking)
            secA.Dock = DockStyle.Top;
            secB.Dock = DockStyle.Top;

            scroll.Controls.Add(secB);
            scroll.Controls.Add(secA);
            outer.Controls.Add(scroll);
            return outer;
        }

        // ══════════════════════════════════════════════════════════════════════
        //  RIGHT PANEL  (TabControl)
        // ══════════════════════════════════════════════════════════════════════
        private Panel BuildRightPanel()
        {
            var outer = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.Transparent,
                Margin    = new Padding(8, 0, 0, 0)
            };

            var tabs = new TabControl
            {
                Dock      = DockStyle.Fill,
                Font      = new Font("Segoe UI Semibold", 10.5f),
                BackColor = Color.FromArgb(22, 30, 58),
                ForeColor = Color.White
            };
            tabs.DrawMode    = TabDrawMode.OwnerDrawFixed;
            tabs.ItemSize    = new Size(0, 34);
            tabs.SizeMode    = TabSizeMode.Fixed;
            tabs.DrawItem   += Tabs_DrawItem;
            tabs.Padding     = new Point(16, 6);

            tabs.TabPages.Add(BuildEntriesTab());
            tabs.TabPages.Add(BuildDepositsTab());

            outer.Controls.Add(tabs);
            return outer;
        }

        private TabPage BuildEntriesTab()
        {
            var page = new TabPage("📋  Customer Entries")
            {
                BackColor = Color.FromArgb(22, 30, 58),
                Padding   = new Padding(0)
            };

            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 3,
                BackColor   = Color.Transparent,
                Padding     = new Padding(10, 8, 10, 8)
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 46)); // Filter bar
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Grid
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Summary bar

            // Filter row
            var flowFilter = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = false,
                BackColor     = Color.Transparent
            };

            txtSearch = new TextBox
            {
                Width       = 160,
                Font        = new Font("Segoe UI", 10.5f),
                BackColor   = Color.FromArgb(35, 50, 90),
                ForeColor   = Color.FromArgb(160, 170, 190),
                BorderStyle = BorderStyle.FixedSingle,
                Margin      = new Padding(0, 6, 8, 0),
                Text        = "Search..."
            };
            WirePlaceholder(txtSearch, "Search...");

            dtpFrom = MakeDtp();
            dtpTo   = MakeDtp();
            dtpFrom.Margin = new Padding(0, 6, 8, 0);
            dtpTo.Margin   = new Padding(0, 6, 8, 0);

            var lblFrom = MakeFilterLabel("From:");
            var lblTo   = MakeFilterLabel("To:");

            var btnFilter = MakeBtn("🔍 Filter", Color.FromArgb(41, 128, 185));
            btnFilter.Size   = new Size(90, 32);
            btnFilter.Margin = new Padding(0, 6, 0, 0);
            btnFilter.Click += (s, e) => LoadEntries();

            flowFilter.Controls.AddRange(new Control[] { txtSearch, lblFrom, dtpFrom, lblTo, dtpTo, btnFilter });
            tbl.Controls.Add(flowFilter, 0, 0);

            // Entries grid
            dgvEntries = MakeGrid();
            dgvEntries.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEntryId", HeaderText = "ID",          Visible = false });
            dgvEntries.Columns.Add(new DataGridViewTextBoxColumn { Name = "colName",    HeaderText = "Customer",    Width   = 150 });
            dgvEntries.Columns.Add(new DataGridViewTextBoxColumn { Name = "colService", HeaderText = "Service",     Width   = 140 });
            dgvEntries.Columns.Add(new DataGridViewTextBoxColumn { Name = "colFee",     HeaderText = "Fee Rs.",     Width   = 100 });
            dgvEntries.Columns.Add(new DataGridViewTextBoxColumn { Name = "colGovtFee", HeaderText = "Govt Fee",    Width   = 100 });
            dgvEntries.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNotes",   HeaderText = "Notes",       AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvEntries.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDate",    HeaderText = "Date",        Width   = 155 });
            dgvEntries.CellFormatting += DgvEntries_CellFormatting;
            tbl.Controls.Add(dgvEntries, 0, 1);

            // Summary bar
            lblEntrySummary = new Label
            {
                Dock      = DockStyle.Fill,
                Font      = new Font("Segoe UI Semibold", 10f),
                ForeColor = Color.FromArgb(140, 210, 255),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.FromArgb(18, 25, 50),
                Text      = "Total Entries: 0  |  Total Income: Rs. 0.00",
                Padding   = new Padding(8, 0, 0, 0)
            };
            tbl.Controls.Add(lblEntrySummary, 0, 2);

            page.Controls.Add(tbl);
            return page;
        }

        private TabPage BuildDepositsTab()
        {
            var page = new TabPage("💰  Deposits")
            {
                BackColor = Color.FromArgb(22, 30, 58),
                Padding   = new Padding(0)
            };

            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 3,
                BackColor   = Color.Transparent,
                Padding     = new Padding(10, 8, 10, 8)
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));

            // Filter row
            var flowDepFilter = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = false,
                BackColor     = Color.Transparent
            };

            dtpDepFrom = MakeDtp(); dtpDepFrom.Margin = new Padding(0, 6, 8, 0);
            dtpDepTo   = MakeDtp(); dtpDepTo.Margin   = new Padding(0, 6, 8, 0);

            var lblDepFrom = MakeFilterLabel("From:");
            var lblDepTo   = MakeFilterLabel("To:");

            var btnDepFilter = MakeBtn("🔍 Filter", Color.FromArgb(41, 128, 185));
            btnDepFilter.Size   = new Size(90, 32);
            btnDepFilter.Margin = new Padding(0, 6, 0, 0);
            btnDepFilter.Click += (s, e) => LoadDeposits();

            flowDepFilter.Controls.AddRange(new Control[] { lblDepFrom, dtpDepFrom, lblDepTo, dtpDepTo, btnDepFilter });
            tbl.Controls.Add(flowDepFilter, 0, 0);

            // Deposits grid
            dgvDeposits = MakeGrid();
            dgvDeposits.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDepId",   HeaderText = "ID",          Visible = false });
            dgvDeposits.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDepAmt",  HeaderText = "Amount Rs.",  Width   = 130 });
            dgvDeposits.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDepDesc", HeaderText = "Description", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvDeposits.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDepDate", HeaderText = "Date",        Width   = 155 });
            dgvDeposits.CellFormatting += DgvDeposits_CellFormatting;
            tbl.Controls.Add(dgvDeposits, 0, 1);

            // Summary bar
            lblDepSummary = new Label
            {
                Dock      = DockStyle.Fill,
                Font      = new Font("Segoe UI Semibold", 10f),
                ForeColor = Color.FromArgb(140, 210, 255),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.FromArgb(18, 25, 50),
                Text      = "Total Deposited: Rs. 0.00",
                Padding   = new Padding(8, 0, 0, 0)
            };
            tbl.Controls.Add(lblDepSummary, 0, 2);

            page.Controls.Add(tbl);
            return page;
        }

        // ══════════════════════════════════════════════════════════════════════
        //  HELPERS – UI factory methods
        // ══════════════════════════════════════════════════════════════════════

        /// <summary>Returns a dark-styled section card with a colored top bar and title label.</summary>
        private Panel BuildSectionPanel(string title, Color accentColor)
        {
            var pnl = new Panel
            {
                AutoSize    = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor   = Color.FromArgb(22, 30, 58),
                Margin      = new Padding(0, 0, 0, 10)
            };
            pnl.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 4, BackColor = accentColor });

            var titleLbl = new Label
            {
                Text      = title,
                Font      = new Font("Segoe UI Black", 11.5f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Top,
                Height    = 36,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(14, 0, 0, 0)
            };
            pnl.Controls.Add(titleLbl);
            return pnl;
        }

        /// <summary>Two-row TableLayoutPanel: label row (20px) on top, TextBox below.</summary>
        private TableLayoutPanel MakeFieldRow(string labelText, out TextBox tb)
        {
            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 2,
                BackColor   = Color.Transparent,
                Margin      = new Padding(0),
                Padding     = new Padding(0)
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));  // label
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // input

            tbl.Controls.Add(new Label
            {
                Text      = labelText,
                Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 150, 220),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft,
                Margin    = new Padding(0)
            }, 0, 0);

            tb = new TextBox
            {
                Dock        = DockStyle.Fill,
                Font        = new Font("Segoe UI", 10.5f),
                BackColor   = Color.FromArgb(35, 50, 90),
                ForeColor   = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin      = new Padding(0, 2, 0, 0)
            };
            tbl.Controls.Add(tb, 0, 1);
            return tbl;
        }

        private TableLayoutPanel MakeLabeledCombo(string labelText, out ComboBox cmb)
        {
            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 2,
                BackColor   = Color.Transparent,
                Margin      = new Padding(0),
                Padding     = new Padding(0)
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));  // label
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // combo

            tbl.Controls.Add(new Label
            {
                Text      = labelText,
                Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 150, 220),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft,
                Margin    = new Padding(0)
            }, 0, 0);

            cmb = new ComboBox
            {
                Dock          = DockStyle.Fill,
                Font          = new Font("Segoe UI", 10.5f),
                BackColor     = Color.FromArgb(35, 50, 90),
                ForeColor     = Color.White,
                FlatStyle     = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin        = new Padding(0, 2, 0, 0)
            };
            tbl.Controls.Add(cmb, 0, 1);
            return tbl;
        }

        private TableLayoutPanel MakeNudRow(string labelText, out NumericUpDown nud, decimal min, decimal max, int decimals)
        {
            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 2,
                BackColor   = Color.Transparent,
                Margin      = new Padding(0),
                Padding     = new Padding(0)
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));  // label
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // nud

            tbl.Controls.Add(new Label
            {
                Text      = labelText,
                Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 150, 220),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft,
                Margin    = new Padding(0)
            }, 0, 0);

            nud = new NumericUpDown
            {
                Dock          = DockStyle.Fill,
                Font          = new Font("Segoe UI", 10.5f),
                BackColor     = Color.FromArgb(35, 50, 90),
                ForeColor     = Color.White,
                Minimum       = min,
                Maximum       = max,
                DecimalPlaces = decimals,
                BorderStyle   = BorderStyle.FixedSingle,
                Margin        = new Padding(0, 2, 0, 0)
            };
            tbl.Controls.Add(nud, 0, 1);
            return tbl;
        }

        private TableLayoutPanel MakeNudRowWithHint(string labelText, out NumericUpDown nud, decimal min, decimal max, int decimals, string hint)
        {
            // 3-row layout: label (20px) | nud (fill) | hint (18px)
            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 3,
                BackColor   = Color.Transparent,
                Margin      = new Padding(0),
                Padding     = new Padding(0)
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));  // label
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // nud
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 18));  // hint

            tbl.Controls.Add(new Label
            {
                Text      = labelText,
                Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 150, 220),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft,
                Margin    = new Padding(0)
            }, 0, 0);

            nud = new NumericUpDown
            {
                Dock          = DockStyle.Fill,
                Font          = new Font("Segoe UI", 10.5f),
                BackColor     = Color.FromArgb(35, 50, 90),
                ForeColor     = Color.White,
                Minimum       = min,
                Maximum       = max,
                DecimalPlaces = decimals,
                BorderStyle   = BorderStyle.FixedSingle,
                Margin        = new Padding(0, 2, 0, 0)
            };
            tbl.Controls.Add(nud, 0, 1);

            tbl.Controls.Add(new Label
            {
                Text      = hint,
                Font      = new Font("Segoe UI", 8f, FontStyle.Italic),
                ForeColor = Color.FromArgb(120, 130, 150),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.TopLeft,
                Margin    = new Padding(0)
            }, 0, 2);

            return tbl;
        }

        private TableLayoutPanel MakeNotesRow(string labelText, out TextBox tb)
        {
            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 2,
                BackColor   = Color.Transparent,
                Margin      = new Padding(0),
                Padding     = new Padding(0)
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));  // label
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // textbox

            tbl.Controls.Add(new Label
            {
                Text      = labelText,
                Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 150, 220),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft,
                Margin    = new Padding(0)
            }, 0, 0);

            tb = new TextBox
            {
                Dock        = DockStyle.Fill,
                Font        = new Font("Segoe UI", 10.5f),
                BackColor   = Color.FromArgb(35, 50, 90),
                ForeColor   = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Multiline   = true,
                Margin      = new Padding(0, 2, 0, 0)
            };
            tbl.Controls.Add(tb, 0, 1);
            return tbl;
        }

        private Label MakeFilterLabel(string text) => new Label
        {
            Text      = text,
            Font      = new Font("Segoe UI", 9.5f),
            ForeColor = Color.FromArgb(140, 180, 255),
            AutoSize  = false,
            Width     = 35,
            TextAlign = ContentAlignment.MiddleRight,
            Margin    = new Padding(0, 8, 4, 0)
        };

        private DateTimePicker MakeDtp() => new DateTimePicker
        {
            Width     = 140,
            Font      = new Font("Segoe UI", 10f),
            CalendarMonthBackground = Color.FromArgb(22, 30, 58),
            CalendarForeColor       = Color.White,
            Format    = DateTimePickerFormat.Short,
            Value     = DateTime.Today
        };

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
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
            };
            dgv.RowTemplate.Height = 32;
            dgv.DefaultCellStyle.BackColor          = Color.FromArgb(22, 30, 58);
            dgv.DefaultCellStyle.ForeColor          = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(41, 128, 185);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Padding            = new Padding(4, 0, 0, 0);
            dgv.AlternatingRowsDefaultCellStyle.BackColor       = Color.FromArgb(26, 35, 65);
            dgv.ColumnHeadersDefaultCellStyle.BackColor         = Color.FromArgb(15, 22, 50);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor         = Color.FromArgb(100, 160, 255);
            dgv.ColumnHeadersDefaultCellStyle.Font              = new Font("Segoe UI Semibold", 10f);
            dgv.ColumnHeadersDefaultCellStyle.Padding           = new Padding(4, 0, 0, 0);
            dgv.ColumnHeadersHeight      = 38;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            return dgv;
        }

        private DataGridView MakeMiniGrid()
        {
            var dgv = MakeGrid();
            dgv.RowTemplate.Height = 26;
            dgv.Font               = new Font("Segoe UI", 9.5f);
            dgv.ColumnHeadersHeight = 30;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9f);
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

        /// <summary>Wire up placeholder text behaviour for a TextBox.</summary>
        private static void WirePlaceholder(TextBox tb, string placeholder)
        {
            tb.GotFocus  += (s, e) =>
            {
                if (tb.Text == placeholder)
                {
                    tb.Text      = string.Empty;
                    tb.ForeColor = Color.White;
                }
            };
            tb.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(tb.Text))
                {
                    tb.Text      = placeholder;
                    tb.ForeColor = Color.FromArgb(160, 170, 190);
                }
            };
        }

        // Tab owner-draw (dark look)
        private void Tabs_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (sender is not TabControl tc) return;
            var page = tc.TabPages[e.Index];
            var g    = e.Graphics;

            bool selected = e.Index == tc.SelectedIndex;
            var bgColor   = selected ? Color.FromArgb(41, 128, 185) : Color.FromArgb(18, 24, 48);
            var fgColor   = Color.White;

            using var bgBrush = new SolidBrush(bgColor);
            g.FillRectangle(bgBrush, e.Bounds);

            var textBounds = new Rectangle(e.Bounds.X, e.Bounds.Y, e.Bounds.Width, e.Bounds.Height);
            TextRenderer.DrawText(g, page.Text, new Font("Segoe UI Semibold", 10f), textBounds, fgColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        // ══════════════════════════════════════════════════════════════════════
        //  DATA  —  Load / Refresh
        // ══════════════════════════════════════════════════════════════════════
        private void RefreshAll()
        {
            RefreshStats();
            LoadServiceTypes();
            LoadEntries();
            LoadDeposits();
        }

        private void RefreshStats()
        {
            lblTotalDeposits.Text = $"Rs. {_service.GetTotalDeposits():N2}";
            lblTodayEntries.Text  = _service.GetTodayEntryCount().ToString();
            lblTodayIncome.Text   = $"Rs. {_service.GetTodayIncome():N2}";
            lblTotalIncome.Text   = $"Rs. {_service.GetTotalIncome():N2}";
        }

        private void LoadServiceTypes()
        {
            dgvServiceTypes.Rows.Clear();
            cmbServiceType.Items.Clear();
            foreach (var st in _service.GetServiceTypes())
            {
                dgvServiceTypes.Rows.Add(st.ServiceTypeId, st.ServiceTypeName);
                cmbServiceType.Items.Add(new ESComboItem(st.ServiceTypeId, st.ServiceTypeName));
            }
            if (cmbServiceType.Items.Count > 0) cmbServiceType.SelectedIndex = 0;
        }

        private void LoadEntries()
        {
            dgvEntries.Rows.Clear();
            string search = txtSearch.Text == "Search..." ? "" : txtSearch.Text.Trim();
            var from = dtpFrom.Value.Date;
            var to   = dtpTo.Value.Date.AddDays(1).AddSeconds(-1);
            var entries = _service.GetEntries(from, to, search);
            foreach (var en in entries)
                dgvEntries.Rows.Add(en.EntryId, en.CustomerName, en.ServiceType,
                    $"Rs. {en.Fee:N2}", $"Rs. {en.GovtFee:N2}", en.Notes,
                    en.Date.ToString("dd MMM yyyy  HH:mm"));

            decimal totalIncome = _service.GetTotalIncome(from, to);
            lblEntrySummary.Text = $"Total Entries: {entries.Count}  |  Total Income: Rs. {totalIncome:N2}";
        }

        private void LoadDeposits()
        {
            dgvDeposits.Rows.Clear();
            var from = dtpDepFrom.Value.Date;
            var to   = dtpDepTo.Value.Date.AddDays(1).AddSeconds(-1);
            var deposits = _service.GetDeposits(from, to);
            decimal sum  = 0;
            foreach (var dep in deposits)
            {
                dgvDeposits.Rows.Add(dep.DepositId, $"Rs. {dep.Amount:N2}", dep.Description,
                    dep.Date.ToString("dd MMM yyyy  HH:mm"));
                sum += dep.Amount;
            }
            lblDepSummary.Text = $"Total Deposited: Rs. {sum:N2}";
        }

        // ══════════════════════════════════════════════════════════════════════
        //  CELL FORMATTING
        // ══════════════════════════════════════════════════════════════════════
        private void DgvEntries_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var cellStyle = e.CellStyle;
            if (cellStyle == null) return;

            string? colName = dgvEntries.Columns.Count > e.ColumnIndex
                ? dgvEntries.Columns[e.ColumnIndex].Name
                : null;

            if (colName == "colFee")
            {
                cellStyle.ForeColor = Color.FromArgb(39, 174, 96);
                cellStyle.Font      = new Font("Segoe UI Semibold", 9.5f);
            }
            else if (colName == "colGovtFee")
            {
                cellStyle.ForeColor = Color.FromArgb(230, 126, 34);
                cellStyle.Font      = new Font("Segoe UI", 9.5f);
            }
            else if (colName == "colName")
            {
                cellStyle.Font = new Font("Segoe UI Semibold", 9.5f);
            }
        }

        private void DgvDeposits_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var cellStyle = e.CellStyle;
            if (cellStyle == null) return;

            string? colName = dgvDeposits.Columns.Count > e.ColumnIndex
                ? dgvDeposits.Columns[e.ColumnIndex].Name
                : null;

            if (colName == "colDepAmt")
            {
                cellStyle.ForeColor = Color.FromArgb(22, 160, 133);
                cellStyle.Font      = new Font("Segoe UI Semibold", 9.5f);
            }
        }

        // ══════════════════════════════════════════════════════════════════════
        //  BUTTON HANDLERS
        // ══════════════════════════════════════════════════════════════════════
        private void BtnSaveEntry_Click(object? sender, EventArgs e)
        {
            string customerName = txtCustomerName.Text.Trim();
            if (string.IsNullOrWhiteSpace(customerName))
            {
                MessageBox.Show("Customer name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbServiceType.SelectedItem is not ESComboItem selectedSt)
            {
                MessageBox.Show("Please select a service type.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var entry = new ESahulatEntry
            {
                CustomerName = customerName,
                ServiceType  = selectedSt.Name,
                Fee          = nudFee.Value,
                GovtFee      = nudGovtFee.Value,
                Notes        = txtNotes.Text.Trim()
            };

            var (ok, msg) = _service.AddEntry(entry);
            if (ok)
            {
                MessageBox.Show(msg, "Entry Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCustomerName.Text = string.Empty;
                nudFee.Value         = 0;
                nudGovtFee.Value     = 0;
                txtNotes.Text        = string.Empty;
                if (cmbServiceType.Items.Count > 0) cmbServiceType.SelectedIndex = 0;
                RefreshAll();
            }
            else
            {
                MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnAddDeposit_Click(object? sender, EventArgs e)
        {
            string desc = txtDepositDesc.Text == "Deposit description..." ? "" : txtDepositDesc.Text.Trim();
            var (ok, msg) = _service.AddDeposit(nudDeposit.Value, desc);
            if (ok)
            {
                MessageBox.Show(msg, "Deposit Added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                nudDeposit.Value     = 1;
                txtDepositDesc.Text  = "Deposit description...";
                txtDepositDesc.ForeColor = Color.FromArgb(160, 170, 190);
                RefreshAll();
            }
            else
            {
                MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnStAdd_Click(object? sender, EventArgs e)
        {
            string? name = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter new service type name:", "Add Service Type", "").Trim();
            if (string.IsNullOrWhiteSpace(name)) return;
            var (ok, msg) = _service.AddServiceType(name);
            if (ok)
            {
                LoadServiceTypes();
                LoadEntries();
            }
            else
            {
                MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnStEdit_Click(object? sender, EventArgs e)
        {
            if (dgvServiceTypes.CurrentRow == null) return;
            int    id      = Convert.ToInt32(dgvServiceTypes.CurrentRow.Cells["colStId"].Value);
            string current = dgvServiceTypes.CurrentRow.Cells["colStName"].Value?.ToString() ?? "";
            string? newName = Microsoft.VisualBasic.Interaction.InputBox(
                "Edit service type name:", "Edit Service Type", current).Trim();
            if (string.IsNullOrWhiteSpace(newName)) return;
            var (ok, msg) = _service.UpdateServiceType(id, newName);
            if (ok)
            {
                LoadServiceTypes();
                LoadEntries();
            }
            else
            {
                MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnStDel_Click(object? sender, EventArgs e)
        {
            if (dgvServiceTypes.CurrentRow == null) return;
            int    id   = Convert.ToInt32(dgvServiceTypes.CurrentRow.Cells["colStId"].Value);
            string name = dgvServiceTypes.CurrentRow.Cells["colStName"].Value?.ToString() ?? "";
            var confirm = MessageBox.Show($"Delete service type '{name}'?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;
            var (ok, msg) = _service.DeleteServiceType(id);
            if (ok)
            {
                LoadServiceTypes();
                LoadEntries();
            }
            else
            {
                MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
