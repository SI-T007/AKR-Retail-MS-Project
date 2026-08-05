using System.Drawing;
using System.Drawing.Printing;
using AKR_Project.Models;

namespace AKR_Project.Helpers
{
    public static class PrintHelper
    {
        public static void PrintReceipt(Sale sale, List<SaleItem> items)
        {
            var pd = new PrintDocument();
            pd.PrintPage += (sender, e) => DrawReceipt(e, sale, items);

            var preview = new PrintPreviewDialog
            {
                Document = pd,
                Width = 450,
                Height = 650,
                Text = $"Print Receipt - {sale.InvoiceNumber}",
                StartPosition = FormStartPosition.CenterScreen
            };
            preview.ShowDialog();
        }

        private static void DrawReceipt(PrintPageEventArgs e, Sale sale, List<SaleItem> items)
        {
            var g = e.Graphics;
            if (g == null) return;

            // Thermal paper width is roughly 3 inches (300 hundredths of an inch in PrintPage units)
            // Margins: 10 units left/right
            float startX = 10;
            float startY = 10;
            float width = 280; // 3-inch roll width printable area

            var fontTitle = new Font("Courier New", 12, FontStyle.Bold);
            var fontHeader = new Font("Courier New", 9, FontStyle.Bold);
            var fontRegular = new Font("Courier New", 8.5f, FontStyle.Regular);
            var fontSmall = new Font("Courier New", 7.5f, FontStyle.Regular);
            var fontTotal = new Font("Courier New", 10, FontStyle.Bold);

            var brush = Brushes.Black;
            float y = startY;

            // Centered draw helper
            void DrawCentered(string text, Font font, float currentY)
            {
                var size = g.MeasureString(text, font);
                float x = startX + (width - size.Width) / 2;
                g.DrawString(text, font, brush, x, currentY);
            }

            // 1. Store Header
            DrawCentered("AKR RETAIL STORE", fontTitle, y);
            y += 18;
            DrawCentered("Main Bazaar, City", fontSmall, y);
            y += 12;
            DrawCentered("Tel: 0300-1234567", fontSmall, y);
            y += 16;

            // Divider
            g.DrawString("------------------------------------------", fontRegular, brush, startX, y);
            y += 12;

            // 2. Invoice Details
            g.DrawString($"Invoice: {sale.InvoiceNumber}", fontRegular, brush, startX, y);
            y += 14;
            g.DrawString($"Date:    {sale.Date:dd MMM yyyy HH:mm}", fontRegular, brush, startX, y);
            y += 14;
            g.DrawString("Cashier: Admin", fontRegular, brush, startX, y);
            y += 16;

            // Divider
            g.DrawString("------------------------------------------", fontRegular, brush, startX, y);
            y += 12;

            // 3. Item Headers
            g.DrawString("Item           Qty    Price       Total", fontHeader, brush, startX, y);
            y += 14;
            g.DrawString("------------------------------------------", fontRegular, brush, startX, y);
            y += 12;

            // 4. Items List
            foreach (var item in items)
            {
                string name = item.ProductName;
                if (name.Length > 14) name = name.Substring(0, 12) + "..";

                string qty = item.Quantity.ToString();
                string price = item.Price.ToString("N0");
                string total = item.Total.ToString("N0");

                // Align: name (0), qty (115), price (165), total (225)
                g.DrawString(name, fontRegular, brush, startX, y);
                g.DrawString(qty, fontRegular, brush, startX + 115, y);
                g.DrawString(price, fontRegular, brush, startX + 165, y);
                g.DrawString(total, fontRegular, brush, startX + 225, y);
                y += 14;
            }

            // Divider
            g.DrawString("------------------------------------------", fontRegular, brush, startX, y);
            y += 12;

            // 5. Totals
            g.DrawString("Subtotal:", fontRegular, brush, startX + 90, y);
            g.DrawString($"Rs. {sale.TotalAmount:N2}", fontRegular, brush, startX + 175, y);
            y += 14;

            g.DrawString("Discount:", fontRegular, brush, startX + 90, y);
            g.DrawString($"Rs. {sale.Discount:N2}", fontRegular, brush, startX + 175, y);
            y += 14;

            g.DrawString("NET TOTAL:", fontTotal, brush, startX + 90, y);
            g.DrawString($"Rs. {sale.NetTotal:N2}", fontTotal, brush, startX + 175, y);
            y += 18;

            // Divider
            g.DrawString("------------------------------------------", fontRegular, brush, startX, y);
            y += 12;

            // 6. Footer
            DrawCentered("Thank you for shopping at AKR!", fontRegular, y);
            y += 14;
            DrawCentered("Software Developed by Antigravity", fontSmall, y);
        }

        public static void PrintReport(string title, DataGridView dgv, string summary)
        {
            var pd = new PrintDocument();
            pd.DefaultPageSettings.Landscape = true; // Reports look better in landscape
            pd.PrintPage += (sender, e) => DrawReportGrid(e, title, dgv, summary);

            var preview = new PrintPreviewDialog
            {
                Document = pd,
                Width = 800,
                Height = 600,
                Text = $"Print Report - {title}",
                StartPosition = FormStartPosition.CenterScreen
            };
            preview.ShowDialog();
        }

        private static void DrawReportGrid(PrintPageEventArgs e, string title, DataGridView dgv, string summary)
        {
            var g = e.Graphics;
            if (g == null) return;

            float x = 50;
            float y = 50;
            float printableWidth = e.MarginBounds.Width;

            var fontTitle = new Font("Segoe UI", 16, FontStyle.Bold);
            var fontHeader = new Font("Segoe UI", 10, FontStyle.Bold);
            var fontRegular = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            var fontSummary = new Font("Segoe UI", 11, FontStyle.Bold);

            // Draw Title
            g.DrawString(title.ToUpper(), fontTitle, Brushes.DarkBlue, x, y);
            y += 35;

            // Draw Summary
            g.DrawString(summary, fontSummary, Brushes.Black, x, y);
            y += 35;

            // Get columns info
            int colCount = 0;
            for (int c = 0; c < dgv.Columns.Count; c++)
                if (dgv.Columns[c].Visible) colCount++;

            float colWidth = printableWidth / colCount;

            // Draw Table Headers
            float cx = x;
            for (int c = 0; c < dgv.Columns.Count; c++)
            {
                if (!dgv.Columns[c].Visible) continue;
                g.FillRectangle(Brushes.LightGray, cx, y, colWidth, 24);
                g.DrawRectangle(Pens.Black, cx, y, colWidth, 24);
                g.DrawString(dgv.Columns[c].HeaderText, fontHeader, Brushes.Black, cx + 4, y + 4);
                cx += colWidth;
            }
            y += 24;

            // Draw Rows
            for (int r = 0; r < dgv.Rows.Count; r++)
            {
                cx = x;
                for (int c = 0; c < dgv.Columns.Count; c++)
                {
                    if (!dgv.Columns[c].Visible) continue;
                    g.DrawRectangle(Pens.Gray, cx, y, colWidth, 22);
                    string val = dgv.Rows[r].Cells[c].Value?.ToString() ?? "";
                    g.DrawString(val, fontRegular, Brushes.Black, cx + 4, y + 3);
                    cx += colWidth;
                }
                y += 22;

                // Simple page break handling (not fully paging yet, but works for most screens)
                if (y > e.MarginBounds.Bottom - 40)
                {
                    e.HasMorePages = false; // keep it simple for single page reports
                    break;
                }
            }
        }
    }
}
