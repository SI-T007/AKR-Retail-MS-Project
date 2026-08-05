using AKR_Project.Models;
using AKR_Project.Services;

namespace AKR_Project.Forms.EasyLoad
{
    internal class ELComboItem
    {
        public string Name { get; }
        public int Id { get; }
        public ELComboItem(string name, int id) { Name = name; Id = id; }
        public override string ToString() => Name;
    }

    public class EasyLoadControl : UserControl
    {
        private readonly EasyLoadService _service = new();
        private List<EasyLoadNetwork> _networks = new();

        private DataGridView dgvTransactions = null!;
        private ComboBox cmbNetwork = null!, cmbFilterNetwork = null!;
        private NumericUpDown nudAmount = null!;
        private Label lblTotalBalance = null!;

        public EasyLoadControl()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(15, 20, 40);
            BuildLayout();
            LoadNetworks();
            LoadTransactions();
        }

        // ══════════════════════════════════════════════════════════════
        //  LAYOUT  —  TableLayoutPanel + FlowLayoutPanel
        // ══════════════════════════════════════════════════════════════
        private void BuildLayout()
        {
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 4,
                BackColor   = Color.Transparent,
                Padding     = new Padding(8)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));   // 0 Title
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // 1 Network Cards (FlowLayoutPanel)
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));   // 2 Total Balance Bar
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // 3 Split: Action | Transactions

            // Title
            root.Controls.Add(new Label
            {
                Text      = "📱  EasyLoad Network Balances",
                Font      = new Font("Segoe UI Black", 14f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            // Network Cards Flow Panel
            var pnlCards = new FlowLayoutPanel
            {
                Name          = "pnlCards",
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = true,
                BackColor     = Color.Transparent,
                Padding       = new Padding(0, 4, 0, 4)
            };
            root.Controls.Add(pnlCards, 0, 1);

            // Total Bar
            var pnlTotalBar = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(22, 30, 58) };
            var lblTotalTitle = new Label { Text = "💰  Total EasyLoad Balance:", Font = new Font("Segoe UI Semibold", 12f), ForeColor = Color.FromArgb(140, 180, 255), AutoSize = true, Location = new Point(20, 13) };
            lblTotalBalance = new Label { Text = "Rs. 0.00", Font = new Font("Segoe UI Black", 14f, FontStyle.Bold), ForeColor = Color.FromArgb(39, 174, 96), AutoSize = true, Location = new Point(280, 10) };
            pnlTotalBar.Controls.AddRange(new Control[] { lblTotalTitle, lblTotalBalance });
            root.Controls.Add(pnlTotalBar, 0, 2);

            // Split Panel (Action & History)
            var split = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 2,
                RowCount    = 1,
                BackColor   = Color.Transparent,
                Margin      = new Padding(0, 8, 0, 0)
            };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38)); // Left: Action panel
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62)); // Right: Transactions history
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            split.Controls.Add(BuildLeftActionPanel(),   0, 0);
            split.Controls.Add(BuildRightHistoryPanel(), 1, 0);
            root.Controls.Add(split, 0, 3);

            this.Controls.Add(root);
        }

        private Panel BuildLeftActionPanel()
        {
            var pnl = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.FromArgb(22, 30, 58),
                Margin    = new Padding(0, 0, 6, 0)
            };
            pnl.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 5, BackColor = Color.FromArgb(41, 128, 185) });

            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 6,
                BackColor   = Color.Transparent,
                Padding     = new Padding(14, 10, 14, 10)
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 38)); // 0 Title
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 58)); // 1 Network Combo
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 58)); // 2 Amount
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 50)); // 3 Load Buttons
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 46)); // 4 Refresh Button
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // 5 Spacer

            tbl.Controls.Add(new Label { Text = "💳  Load Transaction", Font = new Font("Segoe UI Black", 12f, FontStyle.Bold), ForeColor = Color.White, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);

            // Network Selection Row
            var tblNet = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Color.Transparent };
            tblNet.RowStyles.Add(new RowStyle(SizeType.Absolute, 18));
            tblNet.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tblNet.Controls.Add(new Label { Text = "SELECT NETWORK", Font = new Font("Segoe UI", 8f, FontStyle.Bold), ForeColor = Color.FromArgb(100, 150, 220), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
            cmbNetwork = new ComboBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11f), BackColor = Color.FromArgb(35, 50, 90), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, DropDownStyle = ComboBoxStyle.DropDownList };
            tblNet.Controls.Add(cmbNetwork, 0, 1);
            tbl.Controls.Add(tblNet, 0, 1);

            // Amount Row
            var tblAmt = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Color.Transparent };
            tblAmt.RowStyles.Add(new RowStyle(SizeType.Absolute, 18));
            tblAmt.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tblAmt.Controls.Add(new Label { Text = "AMOUNT (Rs.)", Font = new Font("Segoe UI", 8f, FontStyle.Bold), ForeColor = Color.FromArgb(100, 150, 220), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
            nudAmount = new NumericUpDown { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11f), BackColor = Color.FromArgb(35, 50, 90), ForeColor = Color.White, Minimum = 1, Maximum = 999999, DecimalPlaces = 2, BorderStyle = BorderStyle.FixedSingle };
            tblAmt.Controls.Add(nudAmount, 0, 1);
            tbl.Controls.Add(tblAmt, 0, 2);

            // Add & Sell Flow
            var flowActions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, BackColor = Color.Transparent };
            var btnAdd = MakeBtn("➕  Add Balance", Color.FromArgb(39, 174, 96));
            btnAdd.Size = new Size(135, 38);
            btnAdd.Click += BtnAdd_Click;

            var btnSell = MakeBtn("📤  Sell Load", Color.FromArgb(230, 126, 34));
            btnSell.Size = new Size(130, 38);
            btnSell.Click += BtnSell_Click;

            flowActions.Controls.AddRange(new Control[] { btnAdd, btnSell });
            tbl.Controls.Add(flowActions, 0, 3);

            // Refresh Button
            var btnRefresh = MakeBtn("🔄  Refresh Data", Color.FromArgb(41, 128, 185));
            btnRefresh.Dock = DockStyle.Fill;
            btnRefresh.Click += (s, e) => { LoadNetworks(); LoadTransactions(); };
            tbl.Controls.Add(btnRefresh, 0, 4);

            pnl.Controls.Add(tbl);
            return pnl;
        }

        private Panel BuildRightHistoryPanel()
        {
            var pnl = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.FromArgb(22, 30, 58),
                Margin    = new Padding(6, 0, 0, 0)
            };
            pnl.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 5, BackColor = Color.FromArgb(142, 68, 173) });

            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 4,
                BackColor   = Color.Transparent,
                Padding     = new Padding(14, 10, 14, 10)
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));  // 0 Title
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 18));  // 1 Filter Label
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));  // 2 Filter Bar
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // 3 Grid

            tbl.Controls.Add(new Label { Text = "📋  Transaction History", Font = new Font("Segoe UI Black", 12f, FontStyle.Bold), ForeColor = Color.White, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
            tbl.Controls.Add(new Label { Text = "FILTER BY NETWORK", Font = new Font("Segoe UI", 8f, FontStyle.Bold), ForeColor = Color.FromArgb(100, 150, 220), Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 0, 1);

            // Filter Flow Panel
            var flowFilter = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, BackColor = Color.Transparent };
            cmbFilterNetwork = new ComboBox { Width = 180, Font = new Font("Segoe UI", 10.5f), BackColor = Color.FromArgb(35, 50, 90), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 2, 8, 0) };
            
            var btnFilterTx = MakeBtn("🔍 Filter", Color.FromArgb(41, 128, 185));
            btnFilterTx.Size = new Size(90, 30);
            btnFilterTx.Click += (s, e) => LoadTransactions();

            flowFilter.Controls.AddRange(new Control[] { cmbFilterNetwork, btnFilterTx });
            tbl.Controls.Add(flowFilter, 0, 2);

            // Transactions Grid
            dgvTransactions = MakeGrid();
            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTxId", HeaderText = "ID", Width = 55 });
            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTxNetwork", HeaderText = "Network", Width = 110 });
            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTxType", HeaderText = "Type", Width = 80 });
            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTxAmount", HeaderText = "Amount", Width = 120 });
            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTxDate", HeaderText = "Date", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvTransactions.CellFormatting += DgvTx_CellFormatting;
            tbl.Controls.Add(dgvTransactions, 0, 3);

            pnl.Controls.Add(tbl);
            return pnl;
        }

        // ══════════════════════════════════════════════════════════════
        //  HELPERS
        // ══════════════════════════════════════════════════════════════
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
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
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

        // ══════════════════════════════════════════════════════════════
        //  DATA LOGIC
        // ══════════════════════════════════════════════════════════════
        private void LoadNetworks()
        {
            _networks = _service.GetAllNetworks();
            cmbNetwork.Items.Clear();
            cmbFilterNetwork.Items.Clear();
            cmbFilterNetwork.Items.Add(new ELComboItem("All Networks", 0));

            // Update network cards
            var pnlCards = this.Controls.Find("pnlCards", true).FirstOrDefault() as FlowLayoutPanel;
            pnlCards?.Controls.Clear();

            Color[] colors = { Color.FromArgb(41, 128, 185), Color.FromArgb(39, 174, 96), Color.FromArgb(230, 126, 34), Color.FromArgb(142, 68, 173) };
            for (int i = 0; i < _networks.Count; i++)
            {
                var net = _networks[i];
                cmbNetwork.Items.Add(new ELComboItem(net.NetworkName, net.NetworkId));
                cmbFilterNetwork.Items.Add(new ELComboItem(net.NetworkName, net.NetworkId));

                var card = new Panel { Size = new Size(280, 110), BackColor = Color.FromArgb(22, 30, 58), Margin = new Padding(0, 0, 12, 12) };
                var bar  = new Panel { Dock = DockStyle.Top, Height = 5, BackColor = colors[i % colors.Length] };
                card.Controls.Add(bar);

                var tbl = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 1,
                    RowCount = 3,
                    BackColor = Color.Transparent,
                    Padding = new Padding(16, 8, 16, 8)
                };
                tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
                tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
                tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

                var lNet = new Label
                {
                    Text = net.NetworkName,
                    Font = new Font("Segoe UI Black", 13f, FontStyle.Bold),
                    ForeColor = Color.White,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Margin = new Padding(0)
                };

                var lBal = new Label
                {
                    Text = $"Rs. {net.Balance:N2}",
                    Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                    ForeColor = net.Balance < 500 ? Color.FromArgb(255, 80, 80) : colors[i % colors.Length],
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Margin = new Padding(0)
                };

                var lStatus = new Label
                {
                    Text = net.Balance < 500 ? "⚠ Low Balance" : "✔ OK",
                    Font = new Font("Segoe UI Semibold", 9.5f),
                    ForeColor = net.Balance < 500 ? Color.FromArgb(255, 150, 0) : Color.FromArgb(100, 200, 100),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleRight,
                    Margin = new Padding(0)
                };

                tbl.Controls.Add(lNet, 0, 0);
                tbl.Controls.Add(lBal, 0, 1);
                tbl.Controls.Add(lStatus, 0, 2);

                card.Controls.Add(tbl);
                pnlCards?.Controls.Add(card);
            }

            if (cmbNetwork.Items.Count > 0) cmbNetwork.SelectedIndex = 0;
            if (cmbFilterNetwork.Items.Count > 0) cmbFilterNetwork.SelectedIndex = 0;

            decimal total = _networks.Sum(n => n.Balance);
            lblTotalBalance.Text = $"Rs. {total:N2}";
            lblTotalBalance.ForeColor = total < 1000 ? Color.FromArgb(255, 80, 80) : Color.FromArgb(39, 174, 96);
        }

        private void LoadTransactions()
        {
            dgvTransactions.Rows.Clear();
            int netId = (cmbFilterNetwork.SelectedItem as ELComboItem)?.Id ?? 0;
            foreach (var tx in _service.GetTransactions(netId))
                dgvTransactions.Rows.Add(tx.TransactionId, tx.NetworkName, tx.Type, $"Rs. {tx.Amount:N2}", tx.Date.ToString("dd MMM yyyy  HH:mm"));
        }

        private void DgvTx_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvTransactions.Columns[e.ColumnIndex].Name != "colTxType") return;
            string? type = dgvTransactions.Rows[e.RowIndex].Cells["colTxType"].Value?.ToString();
            if (type == null) return;
            var cellStyle = e.CellStyle;
            if (cellStyle == null) return;
            cellStyle.ForeColor = type == "Add" ? Color.FromArgb(39, 174, 96) : Color.FromArgb(230, 126, 34);
            cellStyle.Font = new Font("Segoe UI Semibold", 9.5f);
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (cmbNetwork.SelectedItem is not ELComboItem net) return;
            var (ok, msg) = _service.AddBalance(net.Id, nudAmount.Value);
            if (ok) { MessageBox.Show(msg, "Balance Added", MessageBoxButtons.OK, MessageBoxIcon.Information); LoadNetworks(); LoadTransactions(); }
            else MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnSell_Click(object? sender, EventArgs e)
        {
            if (cmbNetwork.SelectedItem is not ELComboItem net) return;
            var (ok, msg) = _service.SellLoad(net.Id, nudAmount.Value, net.Name);
            if (ok) { MessageBox.Show(msg, "Load Sold", MessageBoxButtons.OK, MessageBoxIcon.Information); LoadNetworks(); LoadTransactions(); }
            else MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
