using AKR_Project.Models;
using AKR_Project.Services;

namespace AKR_Project.Forms.Bank
{
    // ─────────────────────────────────────────────────────────────────────────
    //  Helper combo item
    // ─────────────────────────────────────────────────────────────────────────
    internal class BankComboItem
    {
        public int    Id   { get; }
        public string Name { get; }
        public BankComboItem(int id, string name) { Id = id; Name = name; }
        public override string ToString() => Name;
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  BankControl
    // ─────────────────────────────────────────────────────────────────────────
    public class BankControl : UserControl
    {
        // ── services / data ──────────────────────────────────────────────────
        private readonly BankService _service = new();
        private List<BankAccount> _banks = new();

        // ── controls we need to reference later ──────────────────────────────
        private FlowLayoutPanel pnlCards         = null!;
        private Label           lblTotalBalance   = null!;
        private ComboBox        cmbBank           = null!;
        private ComboBox        cmbFilter         = null!;
        private NumericUpDown   nudAmount         = null!;
        private TextBox         txtDescription    = null!;
        private DataGridView    dgvTransactions   = null!;
        private DateTimePicker  dtpFrom           = null!;
        private DateTimePicker  dtpTo             = null!;

        // ── accent palette ───────────────────────────────────────────────────
        private static readonly Color[] CardAccents =
        {
            Color.FromArgb(41,  128, 185),   // blue
            Color.FromArgb(39,  174, 96),    // green
            Color.FromArgb(230, 126, 34),    // orange
            Color.FromArgb(142, 68,  173),   // purple
            Color.FromArgb(231, 76,  60),    // red
            Color.FromArgb(26,  188, 156),   // teal
        };

        // ═════════════════════════════════════════════════════════════════════
        //  Constructor
        // ═════════════════════════════════════════════════════════════════════
        public BankControl()
        {
            this.Dock      = DockStyle.Fill;
            this.BackColor = Color.FromArgb(15, 20, 40);
            BuildLayout();
            LoadBanks();
            LoadTransactions();
        }

        // ═════════════════════════════════════════════════════════════════════
        //  LAYOUT
        // ═════════════════════════════════════════════════════════════════════
        private void BuildLayout()
        {
            var root = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 5,
                BackColor   = Color.Transparent,
                Padding     = new Padding(10)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));   // 0  Title
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));        // 1  Bank cards
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));   // 2  Total balance bar
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));   // 3  Button row (Add/Edit/Delete)
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // 4  Split: form | history

            // ── 0: Title ─────────────────────────────────────────────────────
            root.Controls.Add(new Label
            {
                Text      = "🏦  Bank / Cash Management",
                Font      = new Font("Segoe UI Black", 15f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            // ── 1: Bank cards flow panel ─────────────────────────────────────
            pnlCards = new FlowLayoutPanel
            {
                Name          = "pnlCards",
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = true,
                BackColor     = Color.Transparent,
                Padding       = new Padding(0, 4, 0, 4),
                AutoSize      = true,
                AutoSizeMode  = AutoSizeMode.GrowAndShrink
            };
            root.Controls.Add(pnlCards, 0, 1);

            // ── 2: Total balance bar ─────────────────────────────────────────
            var pnlTotalBar = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.FromArgb(22, 30, 58)
            };
            // Left accent strip
            pnlTotalBar.Controls.Add(new Panel
            {
                Dock      = DockStyle.Left,
                Width     = 5,
                BackColor = Color.FromArgb(39, 174, 96)
            });

            var lblTotalTitle = new Label
            {
                Text      = "💰  Total Bank Balance:",
                Font      = new Font("Segoe UI Semibold", 12f),
                ForeColor = Color.FromArgb(140, 180, 255),
                AutoSize  = true,
                Location  = new Point(22, 14)
            };
            lblTotalBalance = new Label
            {
                Text      = "Rs. 0.00",
                Font      = new Font("Segoe UI Black", 14f, FontStyle.Bold),
                ForeColor = Color.FromArgb(39, 174, 96),
                AutoSize  = true,
                Location  = new Point(290, 12)
            };
            pnlTotalBar.Controls.AddRange(new Control[] { lblTotalTitle, lblTotalBalance });
            root.Controls.Add(pnlTotalBar, 0, 2);

            // ── 3: Action buttons row ────────────────────────────────────────
            var pnlBtnRow = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.Transparent
            };
            var flowBtns = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = false,
                BackColor     = Color.Transparent,
                Padding       = new Padding(0, 6, 0, 0)
            };

            var btnAddBank = MakeBtn("➕  Add Bank",    Color.FromArgb(39, 174, 96));
            btnAddBank.Size   = new Size(140, 36);
            btnAddBank.Click += BtnAddBank_Click;

            var btnEditBank = MakeBtn("✏️  Edit Bank",  Color.FromArgb(41, 128, 185));
            btnEditBank.Size   = new Size(140, 36);
            btnEditBank.Click += BtnEditBank_Click;

            var btnDeleteBank = MakeBtn("🗑️  Delete Bank", Color.FromArgb(192, 57, 43));
            btnDeleteBank.Size   = new Size(148, 36);
            btnDeleteBank.Click += BtnDeleteBank_Click;

            flowBtns.Controls.AddRange(new Control[] { btnAddBank, btnEditBank, btnDeleteBank });
            pnlBtnRow.Controls.Add(flowBtns);
            root.Controls.Add(pnlBtnRow, 0, 3);

            // ── 4: Split panel ───────────────────────────────────────────────
            var split = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 2,
                RowCount    = 1,
                BackColor   = Color.Transparent,
                Margin      = new Padding(0, 4, 0, 0)
            };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 420));  // Left: transaction form
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,  100));  // Right: history
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            split.Controls.Add(BuildLeftFormPanel(),    0, 0);
            split.Controls.Add(BuildRightHistoryPanel(),1, 0);
            root.Controls.Add(split, 0, 4);

            this.Controls.Add(root);
        }

        // ─────────────────────────────────────────────────────────────────────
        //  Left: CashIn / CashOut form
        // ─────────────────────────────────────────────────────────────────────
        private Panel BuildLeftFormPanel()
        {
            var pnl = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.FromArgb(22, 30, 58),
                Margin    = new Padding(0, 0, 6, 0)
            };
            // Top accent bar
            pnl.Controls.Add(new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 5,
                BackColor = Color.FromArgb(39, 174, 96)
            });

            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 7,
                BackColor   = Color.Transparent,
                Padding     = new Padding(16, 12, 16, 12)
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));  // 0 Title
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));  // 1 Bank combo
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));  // 2 Amount
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));  // 3 Description
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 10));  // 4 Spacer
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));  // 5 CashIn / CashOut buttons
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent,  100)); // 6 Spacer

            // Title
            tbl.Controls.Add(new Label
            {
                Text      = "💳  Cash Transaction",
                Font      = new Font("Segoe UI Black", 12f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            // Bank combo
            var tblBank = MakeLabeledField("SELECT BANK", out cmbBank);
            tbl.Controls.Add(tblBank, 0, 1);

            // Amount
            var tblAmt = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Color.Transparent };
            tblAmt.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
            tblAmt.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tblAmt.Controls.Add(new Label
            {
                Text      = "AMOUNT (Rs.)",
                Font      = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 150, 220),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft
            }, 0, 0);
            nudAmount = new NumericUpDown
            {
                Dock          = DockStyle.Fill,
                Font          = new Font("Segoe UI", 11f),
                BackColor     = Color.FromArgb(35, 50, 90),
                ForeColor     = Color.White,
                Minimum       = 1,
                Maximum       = 9_999_999,
                DecimalPlaces = 2,
                BorderStyle   = BorderStyle.FixedSingle
            };
            tblAmt.Controls.Add(nudAmount, 0, 1);
            tbl.Controls.Add(tblAmt, 0, 2);

            // Description
            var tblDesc = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Color.Transparent };
            tblDesc.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
            tblDesc.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tblDesc.Controls.Add(new Label
            {
                Text      = "DESCRIPTION",
                Font      = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 150, 220),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft
            }, 0, 0);
            txtDescription = new TextBox
            {
                Dock        = DockStyle.Fill,
                Font        = new Font("Segoe UI", 10.5f),
                BackColor   = Color.FromArgb(35, 50, 90),
                ForeColor   = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Multiline   = false
            };
            tblDesc.Controls.Add(txtDescription, 0, 1);
            tbl.Controls.Add(tblDesc, 0, 3);

            // Spacer
            tbl.Controls.Add(new Panel { BackColor = Color.Transparent }, 0, 4);

            // CashIn / CashOut buttons
            var flowTx = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = false,
                BackColor     = Color.Transparent
            };

            var btnCashIn = MakeBtn("⬇️  Cash In",  Color.FromArgb(39, 174, 96));
            btnCashIn.Size   = new Size(170, 42);
            btnCashIn.Font   = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold);
            btnCashIn.Click += BtnCashIn_Click;

            var btnCashOut = MakeBtn("⬆️  Cash Out", Color.FromArgb(192, 57, 43));
            btnCashOut.Size   = new Size(170, 42);
            btnCashOut.Font   = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold);
            btnCashOut.Click += BtnCashOut_Click;

            flowTx.Controls.AddRange(new Control[] { btnCashIn, btnCashOut });
            tbl.Controls.Add(flowTx, 0, 5);

            pnl.Controls.Add(tbl);
            return pnl;
        }

        // ─────────────────────────────────────────────────────────────────────
        //  Right: Transaction History panel
        // ─────────────────────────────────────────────────────────────────────
        private Panel BuildRightHistoryPanel()
        {
            var pnl = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.FromArgb(22, 30, 58),
                Margin    = new Padding(6, 0, 0, 0)
            };
            // Top accent bar
            pnl.Controls.Add(new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 5,
                BackColor = Color.FromArgb(41, 128, 185)
            });

            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 3,
                BackColor   = Color.Transparent,
                Padding     = new Padding(14, 10, 14, 10)
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));   // 0 Title
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));   // 1 Filter bar
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent,  100));  // 2 Grid

            // Title
            tbl.Controls.Add(new Label
            {
                Text      = "📋  Transaction History",
                Font      = new Font("Segoe UI Black", 12f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            // Filter bar
            var flowFilter = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = false,
                BackColor     = Color.Transparent,
                Padding       = new Padding(0, 6, 0, 0)
            };

            // Filter bank combo
            cmbFilter = new ComboBox
            {
                Width        = 165,
                Font         = new Font("Segoe UI", 10f),
                BackColor    = Color.FromArgb(35, 50, 90),
                ForeColor    = Color.White,
                FlatStyle    = FlatStyle.Flat,
                DropDownStyle= ComboBoxStyle.DropDownList,
                Margin       = new Padding(0, 0, 8, 0)
            };

            // Date pickers
            dtpFrom = new DateTimePicker
            {
                Width     = 140,
                Font      = new Font("Segoe UI", 9.5f),
                Format    = DateTimePickerFormat.Short,
                Value     = DateTime.Today.AddMonths(-1),
                Margin    = new Padding(0, 0, 6, 0),
                CalendarForeColor  = Color.White,
                CalendarMonthBackground = Color.FromArgb(22, 30, 58),
                CalendarTitleBackColor  = Color.FromArgb(41, 128, 185),
                CalendarTitleForeColor  = Color.White
            };

            var lblTo = new Label
            {
                Text      = "to",
                Font      = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(140, 180, 255),
                AutoSize  = false,
                Width     = 22,
                TextAlign = ContentAlignment.MiddleCenter,
                Margin    = new Padding(0, 0, 4, 0)
            };

            dtpTo = new DateTimePicker
            {
                Width     = 140,
                Font      = new Font("Segoe UI", 9.5f),
                Format    = DateTimePickerFormat.Short,
                Value     = DateTime.Today,
                Margin    = new Padding(0, 0, 8, 0),
                CalendarForeColor  = Color.White,
                CalendarMonthBackground = Color.FromArgb(22, 30, 58),
                CalendarTitleBackColor  = Color.FromArgb(41, 128, 185),
                CalendarTitleForeColor  = Color.White
            };

            var btnFilter = MakeBtn("🔍  Filter", Color.FromArgb(41, 128, 185));
            btnFilter.Size   = new Size(100, 32);
            btnFilter.Click += (s, e) => LoadTransactions();

            flowFilter.Controls.AddRange(new Control[] { cmbFilter, dtpFrom, lblTo, dtpTo, btnFilter });
            tbl.Controls.Add(flowFilter, 0, 1);

            // Grid
            dgvTransactions = MakeGrid();

            // colTxId – hidden
            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name       = "colTxId",
                HeaderText = "ID",
                Width      = 50,
                Visible    = false
            });
            // colTxBank
            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name       = "colTxBank",
                HeaderText = "Bank",
                Width      = 130
            });
            // colTxType
            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name       = "colTxType",
                HeaderText = "Type",
                Width      = 90
            });
            // colTxAmount
            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name       = "colTxAmount",
                HeaderText = "Amount",
                Width      = 110
            });
            // colTxDesc
            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name             = "colTxDesc",
                HeaderText       = "Description",
                AutoSizeMode     = DataGridViewAutoSizeColumnMode.Fill
            });
            // colTxDate
            dgvTransactions.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name       = "colTxDate",
                HeaderText = "Date",
                Width      = 150
            });

            dgvTransactions.CellFormatting += DgvTx_CellFormatting;
            tbl.Controls.Add(dgvTransactions, 0, 2);

            pnl.Controls.Add(tbl);
            return pnl;
        }

        // ═════════════════════════════════════════════════════════════════════
        //  HELPER FACTORY METHODS
        // ═════════════════════════════════════════════════════════════════════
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
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(41, 128, 185);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Padding            = new Padding(4, 0, 0, 0);
            dgv.AlternatingRowsDefaultCellStyle.BackColor      = Color.FromArgb(26, 35, 65);
            dgv.ColumnHeadersDefaultCellStyle.BackColor        = Color.FromArgb(15, 22, 50);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor        = Color.FromArgb(100, 160, 255);
            dgv.ColumnHeadersDefaultCellStyle.Font             = new Font("Segoe UI Semibold", 10f);
            dgv.ColumnHeadersDefaultCellStyle.Padding          = new Padding(4, 0, 0, 0);
            dgv.ColumnHeadersHeight                            = 38;
            dgv.ColumnHeadersBorderStyle                       = DataGridViewHeaderBorderStyle.None;
            dgv.EnableHeadersVisualStyles                      = false;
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
                Margin    = new Padding(0, 0, 8, 0),
                AutoSize  = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Light(color, 0.20f);
            btn.MouseLeave += (s, e) => btn.BackColor = color;
            return btn;
        }

        /// <summary>
        /// Creates a two-row (label + combo) field panel and outputs the ComboBox.
        /// </summary>
        private TableLayoutPanel MakeLabeledField(string caption, out ComboBox combo)
        {
            var tbl = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Color.Transparent };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tbl.Controls.Add(new Label
            {
                Text      = caption,
                Font      = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 150, 220),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft
            }, 0, 0);
            combo = new ComboBox
            {
                Dock          = DockStyle.Fill,
                Font          = new Font("Segoe UI", 11f),
                BackColor     = Color.FromArgb(35, 50, 90),
                ForeColor     = Color.White,
                FlatStyle     = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            tbl.Controls.Add(combo, 0, 1);
            return tbl;
        }

        /// <summary>
        /// Builds a styled Label + TextBox pair for dialog forms.
        /// </summary>
        private static (Label lbl, TextBox txt) MakeDialogField(string caption, Panel parent, int top)
        {
            var lbl = new Label
            {
                Text      = caption,
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 150, 220),
                Location  = new Point(20, top),
                Size      = new Size(360, 18)
            };
            var txt = new TextBox
            {
                Font        = new Font("Segoe UI", 11f),
                BackColor   = Color.FromArgb(35, 50, 90),
                ForeColor   = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location    = new Point(20, top + 20),
                Size        = new Size(360, 30)
            };
            parent.Controls.AddRange(new Control[] { lbl, txt });
            return (lbl, txt);
        }

        /// <summary>
        /// Builds a styled Label + NumericUpDown pair for dialog forms.
        /// </summary>
        private static (Label lbl, NumericUpDown nud) MakeDialogNumericField(string caption, Panel parent, int top)
        {
            var lbl = new Label
            {
                Text      = caption,
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 150, 220),
                Location  = new Point(20, top),
                Size      = new Size(360, 18)
            };
            var nud = new NumericUpDown
            {
                Font          = new Font("Segoe UI", 11f),
                BackColor     = Color.FromArgb(35, 50, 90),
                ForeColor     = Color.White,
                BorderStyle   = BorderStyle.FixedSingle,
                Location      = new Point(20, top + 20),
                Size          = new Size(360, 30),
                Minimum       = 0,
                Maximum       = 9_999_999,
                DecimalPlaces = 2
            };
            parent.Controls.AddRange(new Control[] { lbl, nud });
            return (lbl, nud);
        }

        // ═════════════════════════════════════════════════════════════════════
        //  BANK CARDS
        // ═════════════════════════════════════════════════════════════════════
        private void RefreshBankCards()
        {
            pnlCards.Controls.Clear();

            for (int i = 0; i < _banks.Count; i++)
            {
                var bank   = _banks[i];
                var accent = CardAccents[i % CardAccents.Length];
                var card   = BuildBankCard(bank, accent);

                // Clicking a card selects that bank in cmbBank / cmbFilter
                int capturedId = bank.BankId;
                card.Click += (s, e) => SelectBankInCombos(capturedId);
                foreach (Control child in card.Controls)
                    child.Click += (s, e) => SelectBankInCombos(capturedId);

                pnlCards.Controls.Add(card);
            }

            // Total balance summary card
            decimal total  = _service.GetTotalBalance();
            var     totCard = BuildTotalCard(total);
            pnlCards.Controls.Add(totCard);

            // Update big balance label
            lblTotalBalance.Text      = $"Rs. {total:N2}";
            lblTotalBalance.ForeColor = total > 0
                ? Color.FromArgb(39, 174, 96)
                : Color.FromArgb(231, 76, 60);
        }

        private Panel BuildBankCard(BankAccount bank, Color accent)
        {
            var card = new Panel
            {
                Size      = new Size(240, 118),
                BackColor = Color.FromArgb(22, 30, 58),
                Margin    = new Padding(0, 0, 12, 10),
                Cursor    = Cursors.Hand
            };
            card.Controls.Add(new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 5,
                BackColor = accent
            });

            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 3,
                BackColor   = Color.Transparent,
                Padding     = new Padding(14, 6, 14, 6)
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            tbl.Controls.Add(new Label
            {
                Text      = bank.BankName,
                Font      = new Font("Segoe UI Black", 11f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin    = new Padding(0)
            }, 0, 0);

            tbl.Controls.Add(new Label
            {
                Text      = bank.AccountTitle,
                Font      = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(160, 180, 220),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin    = new Padding(0)
            }, 0, 1);

            Color balColor = bank.Balance > 0
                ? Color.FromArgb(39, 174, 96)
                : Color.FromArgb(231, 76, 60);

            tbl.Controls.Add(new Label
            {
                Text      = $"Rs. {bank.Balance:N2}",
                Font      = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = balColor,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin    = new Padding(0)
            }, 0, 2);

            card.Controls.Add(tbl);
            return card;
        }

        private Panel BuildTotalCard(decimal total)
        {
            var card = new Panel
            {
                Size      = new Size(240, 118),
                BackColor = Color.FromArgb(25, 35, 70),
                Margin    = new Padding(0, 0, 12, 10),
                Cursor    = Cursors.Default
            };
            card.Controls.Add(new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 5,
                BackColor = Color.FromArgb(41, 128, 185)
            });

            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 2,
                BackColor   = Color.Transparent,
                Padding     = new Padding(14, 8, 14, 8)
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            tbl.Controls.Add(new Label
            {
                Text      = "📊  Total Balance",
                Font      = new Font("Segoe UI Semibold", 10f),
                ForeColor = Color.FromArgb(120, 170, 255),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin    = new Padding(0)
            }, 0, 0);

            tbl.Controls.Add(new Label
            {
                Text      = $"Rs. {total:N2}",
                Font      = new Font("Segoe UI Black", 14f, FontStyle.Bold),
                ForeColor = Color.FromArgb(41, 128, 185),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin    = new Padding(0)
            }, 0, 1);

            card.Controls.Add(tbl);
            return card;
        }

        // ═════════════════════════════════════════════════════════════════════
        //  DATA LOAD
        // ═════════════════════════════════════════════════════════════════════
        private void LoadBanks()
        {
            _banks = _service.GetAllBanks();

            // Rebuild combos
            cmbBank.Items.Clear();
            cmbFilter.Items.Clear();
            cmbFilter.Items.Add(new BankComboItem(0, "All Banks"));

            foreach (var b in _banks)
            {
                cmbBank.Items.Add(new BankComboItem(b.BankId, b.BankName));
                cmbFilter.Items.Add(new BankComboItem(b.BankId, b.BankName));
            }

            if (cmbBank.Items.Count   > 0) cmbBank.SelectedIndex   = 0;
            if (cmbFilter.Items.Count > 0) cmbFilter.SelectedIndex  = 0;

            RefreshBankCards();
        }

        private void LoadTransactions()
        {
            dgvTransactions.Rows.Clear();

            int bankId = (cmbFilter.SelectedItem as BankComboItem)?.Id ?? 0;
            var txList = _service.GetTransactions(
                bankId : bankId,
                from   : dtpFrom.Value.Date,
                to     : dtpTo.Value.Date.AddDays(1).AddSeconds(-1)
            );

            foreach (var tx in txList)
            {
                dgvTransactions.Rows.Add(
                    tx.TransactionId,
                    tx.BankName,
                    tx.Type,
                    $"Rs. {tx.Amount:N2}",
                    tx.Description,
                    tx.Date.ToString("dd MMM yyyy  HH:mm")
                );
            }
        }

        // ═════════════════════════════════════════════════════════════════════
        //  CELL FORMATTING
        // ═════════════════════════════════════════════════════════════════════
        private void DgvTx_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvTransactions.Columns[e.ColumnIndex].Name != "colTxType") return;

            string? type = dgvTransactions.Rows[e.RowIndex].Cells["colTxType"].Value?.ToString();
            if (type == null) return;

            var cellStyle = e.CellStyle;
            if (cellStyle == null) return;

            cellStyle.Font      = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold);
            cellStyle.ForeColor = type == "CashIn"
                ? Color.FromArgb(39, 174, 96)
                : Color.FromArgb(231, 76, 60);
        }

        // ═════════════════════════════════════════════════════════════════════
        //  COMBO SELECTION HELPER
        // ═════════════════════════════════════════════════════════════════════
        private void SelectBankInCombos(int bankId)
        {
            foreach (BankComboItem item in cmbBank.Items)
            {
                if (item.Id == bankId)
                {
                    cmbBank.SelectedItem = item;
                    break;
                }
            }
        }

        // ═════════════════════════════════════════════════════════════════════
        //  BUTTON EVENT HANDLERS
        // ═════════════════════════════════════════════════════════════════════

        // ── Cash In ──────────────────────────────────────────────────────────
        private void BtnCashIn_Click(object? sender, EventArgs e)
        {
            if (cmbBank.SelectedItem is not BankComboItem sel)
            {
                ShowWarning("Please select a bank first.");
                return;
            }
            if (nudAmount.Value <= 0)
            {
                ShowWarning("Amount must be greater than zero.");
                return;
            }

            var (ok, msg) = _service.CashIn(sel.Id, nudAmount.Value, txtDescription.Text.Trim());
            if (ok)
            {
                ShowInfo(msg, "Cash In Successful");
                LoadBanks();
                LoadTransactions();
                nudAmount.Value      = 1;
                txtDescription.Text  = string.Empty;
            }
            else
            {
                ShowWarning(msg);
            }
        }

        // ── Cash Out ─────────────────────────────────────────────────────────
        private void BtnCashOut_Click(object? sender, EventArgs e)
        {
            if (cmbBank.SelectedItem is not BankComboItem sel)
            {
                ShowWarning("Please select a bank first.");
                return;
            }
            if (nudAmount.Value <= 0)
            {
                ShowWarning("Amount must be greater than zero.");
                return;
            }

            var (ok, msg) = _service.CashOut(sel.Id, nudAmount.Value, txtDescription.Text.Trim());
            if (ok)
            {
                ShowInfo(msg, "Cash Out Successful");
                LoadBanks();
                LoadTransactions();
                nudAmount.Value      = 1;
                txtDescription.Text  = string.Empty;
            }
            else
            {
                ShowWarning(msg);
            }
        }

        // ── Add Bank ─────────────────────────────────────────────────────────
        private void BtnAddBank_Click(object? sender, EventArgs e)
        {
            var dlg = new BankAccountDialog(null, isDark: true);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            if (dlg.Result == null) return;

            var (ok, msg) = _service.AddBank(dlg.Result);
            if (ok)
            {
                ShowInfo(msg, "Bank Added");
                LoadBanks();
                LoadTransactions();
            }
            else
            {
                ShowWarning(msg);
            }
        }

        // ── Edit Bank ─────────────────────────────────────────────────────────
        private void BtnEditBank_Click(object? sender, EventArgs e)
        {
            if (_banks.Count == 0)
            {
                ShowWarning("No banks available to edit.");
                return;
            }

            // Pick the currently selected bank from the combo or prompt a picker
            int selectedId = (cmbBank.SelectedItem as BankComboItem)?.Id ?? 0;
            BankAccount? toEdit = _banks.FirstOrDefault(b => b.BankId == selectedId)
                                  ?? _banks[0];

            var dlg = new BankAccountDialog(toEdit, isDark: true);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            if (dlg.Result == null) return;

            var (ok, msg) = _service.UpdateBank(dlg.Result);
            if (ok)
            {
                ShowInfo(msg, "Bank Updated");
                LoadBanks();
                LoadTransactions();
            }
            else
            {
                ShowWarning(msg);
            }
        }

        // ── Delete Bank ───────────────────────────────────────────────────────
        private void BtnDeleteBank_Click(object? sender, EventArgs e)
        {
            if (_banks.Count == 0)
            {
                ShowWarning("No banks available to delete.");
                return;
            }

            int selectedId = (cmbBank.SelectedItem as BankComboItem)?.Id ?? 0;
            BankAccount? toDelete = _banks.FirstOrDefault(b => b.BankId == selectedId)
                                    ?? _banks[0];

            var confirm = MessageBox.Show(
                $"Are you sure you want to delete bank:\n\n  {toDelete.BankName}\n  Account: {toDelete.AccountNo}\n\nThis action cannot be undone.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );
            if (confirm != DialogResult.Yes) return;

            var (ok, msg) = _service.DeleteBank(toDelete.BankId);
            if (ok)
            {
                ShowInfo(msg, "Bank Deleted");
                LoadBanks();
                LoadTransactions();
            }
            else
            {
                ShowWarning(msg);
            }
        }

        // ═════════════════════════════════════════════════════════════════════
        //  UTILITY
        // ═════════════════════════════════════════════════════════════════════
        private static void ShowInfo(string msg, string title = "Success")
            => MessageBox.Show(msg, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

        private static void ShowWarning(string msg, string title = "Validation")
            => MessageBox.Show(msg, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    // ═════════════════════════════════════════════════════════════════════════
    //  INLINE DIALOG  —  Add / Edit Bank Account
    // ═════════════════════════════════════════════════════════════════════════
    internal class BankAccountDialog : Form
    {
        public BankAccount? Result { get; private set; }

        private readonly BankAccount? _existing;
        private TextBox txtBankName     = null!;
        private TextBox txtAccountTitle = null!;
        private TextBox txtAccountNo    = null!;
        private NumericUpDown nudOpening = null!;

        public BankAccountDialog(BankAccount? existing, bool isDark = true)
        {
            _existing = existing;
            InitializeComponent(isDark);
        }

        private void InitializeComponent(bool isDark)
        {
            bool isAdd = _existing == null;

            this.Text            = isAdd ? "➕  Add New Bank" : "✏️  Edit Bank";
            this.Size            = new Size(420, isAdd ? 440 : 380);
            this.MinimumSize     = this.Size;
            this.MaximumSize     = this.Size;
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.BackColor       = Color.FromArgb(18, 24, 48);
            this.ForeColor       = Color.White;
            this.Font            = new Font("Segoe UI", 10f);

            // Top accent strip
            var strip = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 5,
                BackColor = Color.FromArgb(41, 128, 185)
            };
            this.Controls.Add(strip);

            // Title label
            var lblTitle = new Label
            {
                Text      = isAdd ? "🏦  Add New Bank Account" : "✏️  Edit Bank Account",
                Font      = new Font("Segoe UI Black", 13f, FontStyle.Bold),
                ForeColor = Color.White,
                Location  = new Point(0, 14),
                Size      = new Size(420, 36),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblTitle);

            // Content panel
            var pnl = new Panel
            {
                Location  = new Point(0, 60),
                Size      = new Size(420, isAdd ? 320 : 260),
                BackColor = Color.Transparent
            };
            this.Controls.Add(pnl);

            int y = 10;

            (_, txtBankName)     = AddDialogField("Bank Name",      pnl, ref y);
            (_, txtAccountTitle) = AddDialogField("Account Title",  pnl, ref y);
            (_, txtAccountNo)    = AddDialogField("Account Number", pnl, ref y);

            if (isAdd)
            {
                (_, nudOpening) = AddDialogNumericField("Opening Balance (Rs.)", pnl, ref y);
            }

            // Pre-fill if editing
            if (_existing != null)
            {
                txtBankName.Text     = _existing.BankName;
                txtAccountTitle.Text = _existing.AccountTitle;
                txtAccountNo.Text    = _existing.AccountNo;
            }

            // Button row
            int btnY = isAdd ? 395 : 340;
            var btnSave = new Button
            {
                Text      = isAdd ? "✅  Save Bank" : "✅  Update Bank",
                Font      = new Font("Segoe UI Semibold", 10.5f),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand,
                Location  = new Point(20, btnY),
                Size      = new Size(175, 40)
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            var btnCancel = new Button
            {
                Text      = "❌  Cancel",
                Font      = new Font("Segoe UI Semibold", 10.5f),
                BackColor = Color.FromArgb(75, 85, 110),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand,
                Location  = new Point(210, btnY),
                Size      = new Size(175, 40),
                DialogResult = DialogResult.Cancel
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            this.Controls.AddRange(new Control[] { btnSave, btnCancel });
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        private static (Label lbl, TextBox txt) AddDialogField(string caption, Panel parent, ref int y)
        {
            var lbl = new Label
            {
                Text      = caption,
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 150, 220),
                Location  = new Point(20, y),
                Size      = new Size(360, 18)
            };
            y += 20;
            var txt = new TextBox
            {
                Font        = new Font("Segoe UI", 11f),
                BackColor   = Color.FromArgb(35, 50, 90),
                ForeColor   = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location    = new Point(20, y),
                Size        = new Size(360, 30)
            };
            y += 50;
            parent.Controls.AddRange(new Control[] { lbl, txt });
            return (lbl, txt);
        }

        private static (Label lbl, NumericUpDown nud) AddDialogNumericField(string caption, Panel parent, ref int y)
        {
            var lbl = new Label
            {
                Text      = caption,
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 150, 220),
                Location  = new Point(20, y),
                Size      = new Size(360, 18)
            };
            y += 20;
            var nud = new NumericUpDown
            {
                Font          = new Font("Segoe UI", 11f),
                BackColor     = Color.FromArgb(35, 50, 90),
                ForeColor     = Color.White,
                BorderStyle   = BorderStyle.FixedSingle,
                Location      = new Point(20, y),
                Size          = new Size(360, 30),
                Minimum       = 0,
                Maximum       = 9_999_999,
                DecimalPlaces = 2
            };
            y += 50;
            parent.Controls.AddRange(new Control[] { lbl, nud });
            return (lbl, nud);
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBankName.Text))
            {
                MessageBox.Show("Bank Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBankName.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtAccountTitle.Text))
            {
                MessageBox.Show("Account Title is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAccountTitle.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtAccountNo.Text))
            {
                MessageBox.Show("Account Number is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAccountNo.Focus();
                return;
            }

            bool isAdd = _existing == null;
            decimal opening = isAdd && nudOpening != null ? nudOpening.Value : (_existing?.OpeningBalance ?? 0);

            Result = new BankAccount
            {
                BankId         = _existing?.BankId ?? 0,
                BankName       = txtBankName.Text.Trim(),
                AccountTitle   = txtAccountTitle.Text.Trim(),
                AccountNo      = txtAccountNo.Text.Trim(),
                OpeningBalance = opening,
                Balance        = _existing?.Balance ?? opening
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
