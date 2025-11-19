using Guna.UI2.WinForms;
using Police_Station.Data;
using Police_Station.Models;
using Police_Station.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Police_Station.Views
{
    public partial class Detection : UserControl
    {
        private PrintDocument printDocument;
        private PrintPreviewDialog printPreviewDialog;
        private int currentRow = 0;
        private int rowsPerPage = 0;
        private int totalPages = 0;
        private int currentPage = 0;
        public string currFile;
        public string InventoryFrom = "";
        public string InventoryTo = "";
        public string YearFrom = "";
        public string YearTo = "";


        public Detection()
        {
            InitializeComponent();
            InitializePrintComponents();
            ConfigureLayout();
            //InitializeDataGrid();
            //LoadSampleData();
        }
        private void ConfigureLayout()
        {
            // Suspend layout updates during configuration
            this.SuspendLayout();

            // Main container settings
            this.Dock = DockStyle.Fill;

            // Top panel configuration - reduce height to minimize space
            this.guna2Panel1.Dock = DockStyle.Top;
            this.guna2Panel1.Height = 180; // Reduced from 300 to 180
            this.guna2Panel1.Padding = new Padding(10, 10, 10, 5); // Add padding for better spacing

            // Bottom panel (DataGridView container) - fill remaining space
            this.guna2Panel2.Dock = DockStyle.Fill;
            this.guna2Panel3.Dock = DockStyle.Fill;

            // Configure search area controls (left side)
            ConfigureSearchControls();

            // Configure input controls (right side) with consistent positioning
            ConfigureInputControls();

            // Configure title label
            ConfigureTitle();

            // Resume layout updates
            this.ResumeLayout(false);
        }

        private void ConfigureSearchControls()
        {
            // Position search controls on the left side
            this.SearchDataDetection.Location = new Point(20, 20);
            this.SearchDataDetection.Size = new Size(120, 35);

            this.ClearData.Location = new Point(20, 70);
            this.ClearData.Size = new Size(120, 35);

            // Anchor to prevent movement during resize
            this.SearchDataDetection.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.ClearData.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        }

        private void ConfigureInputControls()
        {
            // Define layout constants
            int rowY = 20;              // Single row Y position
            int labelHeight = 25;       // Label height
            int textBoxHeight = 30;     // TextBox height
            int labelToTextBoxSpacing = 5; // Space between label and textbox
            int columnSpacing = 110;    // Space between columns
            int rightMargin = 20;       // Margin from right edge
            int extraSpacing = 20;      // Additional space between التصنيف and لسنة


            // Calculate starting X position from the right
            int startX = this.Width - rightMargin - 100; // Adjust based on rightmost control width

            // SINGLE ROW - 5 controls (Right to Left: من حصر - لسنة - الي حصر - لسنة - التصنيف)

            // Control 1 (Rightmost): من حصر (From Inventory)
            int col1X = startX;
            this.label5.Text = "من حصر";
            this.label5.Location = new Point(col1X, rowY + 70);
            this.label5.Size = new Size(80, labelHeight);
            this.label5.TextAlign = ContentAlignment.MiddleCenter;
            this.label5.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            this.NameTxt.Location = new Point(col1X, rowY + labelHeight + labelToTextBoxSpacing + 70);
            this.NameTxt.Size = new Size(80, textBoxHeight);
            this.NameTxt.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // Control 2: لسنة (From Year)
            int col2X = startX - columnSpacing;
            this.label4.Text = "لسنة";
            this.label4.Location = new Point(col2X, rowY + 70);
            this.label4.Size = new Size(80, labelHeight);
            this.label4.TextAlign = ContentAlignment.MiddleCenter;
            this.label4.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            this.guna2TextBox1.Location = new Point(col2X, rowY + labelHeight + labelToTextBoxSpacing + 70);
            this.guna2TextBox1.Size = new Size(80, textBoxHeight);
            this.guna2TextBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // Control 3: الي حصر (To Inventory)
            int col3X = startX - (columnSpacing * 2);
            this.label3.Text = "الي حصر";
            this.label3.Location = new Point(col3X, rowY + 70);
            this.label3.Size = new Size(80, labelHeight);
            this.label3.TextAlign = ContentAlignment.MiddleCenter;
            this.label3.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            this.guna2TextBox2.Location = new Point(col3X, rowY + labelHeight + labelToTextBoxSpacing + 70);
            this.guna2TextBox2.Size = new Size(80, textBoxHeight);
            this.guna2TextBox2.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // Control 4: لسنة (To Year)
            int col4X = startX - (columnSpacing * 3);
            this.label2.Text = "لسنة";
            this.label2.Location = new Point(col4X, rowY + 70);
            this.label2.Size = new Size(80, labelHeight);
            this.label2.TextAlign = ContentAlignment.MiddleCenter;
            this.label2.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            this.guna2TextBox3.Location = new Point(col4X, rowY + labelHeight + labelToTextBoxSpacing + 70);
            this.guna2TextBox3.Size = new Size(80, textBoxHeight);
            this.guna2TextBox3.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // Control 5 (Leftmost): التصنيف (Classification)
            int col5X = startX - (columnSpacing * 4) - extraSpacing;
            this.label1.Text = "التصنيف";
            this.label1.Location = new Point(col5X, rowY + 70);
            this.label1.Size = new Size(100, labelHeight);
            this.label1.TextAlign = ContentAlignment.MiddleCenter;
            this.label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            this.AgentLists.Location = new Point(col5X - 20, rowY + labelHeight + labelToTextBoxSpacing + 70);
            this.AgentLists.Size = new Size(120, textBoxHeight - 20);
            this.AgentLists.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        }

        private void ConfigureTitle()
        {
            this.label8.Location = new Point((this.Width / 2) - (this.label8.Width / 2) + 70, 30);
            this.label8.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (this.Created)
            {
                ConfigureInputControls();
                ConfigureTitle();
            }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams handle = base.CreateParams;
                handle.ExStyle |= 0x02000000;
                return handle;
            }
        }

      

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void NameTxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void AgentLists_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void SaveData_Click(object sender, EventArgs e)
        {
            var classification = AgentLists.Text;
            var FromYearInventoryNum = NameTxt.Text;
            var ToYearInventoryNum = guna2TextBox2.Text;
            var YearFrom = guna2TextBox1.Text;
            var YearTo = guna2TextBox3.Text;
            Search(FromYearInventoryNum, YearFrom, ToYearInventoryNum, YearTo, classification);
        }

        private void showData1_Load(object sender, EventArgs e)
        {

        }




        private void Search(
    string fromyearinvent = "1",
    string yearfrom = "2010",
    string toyearinvent = "100",
    string yearto = "2020",
    string classification = "الجنايات الاقتصادية")
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    ShowLoadingIndicator(true);

                    // Safe conversion
                    int yearFromInt = SafeConvertToInt(yearfrom, 1900);
                    int yearToInt = SafeConvertToInt(yearto, DateTime.Now.Year);
                    int numFromInt = SafeConvertToInt(fromyearinvent, 0);
                    int numToInt = SafeConvertToInt(toyearinvent, 1000);

                    InventoryFrom = fromyearinvent;
                    InventoryTo = toyearinvent;
                    YearFrom = yearfrom;
                    YearTo = yearto;

                    var query = context.Cases
    .Include(c => c.File)
    .Where(c => c.IsActive &&
        (
            !string.IsNullOrEmpty(c.InventoryYear) ||
            !string.IsNullOrEmpty(c.InventoryNum)
        ) &&
        c.Type == classification
    )
    .AsEnumerable() // Switch to LINQ-to-Objects
    .Where(c =>
        // Case 1
        (!string.IsNullOrEmpty(c.InventoryYear) &&
         int.TryParse(c.InventoryYear, out var y) &&
         y >= yearFromInt && y <= yearToInt &&
         string.IsNullOrEmpty(c.InventoryNum))

        ||

        // Case 2
        (!string.IsNullOrEmpty(c.InventoryNum) &&
         int.TryParse(c.InventoryNum, out var n) &&
         n >= numFromInt && n <= numToInt &&
         string.IsNullOrEmpty(c.InventoryYear))

        ||

        // Case 3
        (!string.IsNullOrEmpty(c.InventoryYear) &&
         int.TryParse(c.InventoryYear, out y) &&
         y >= yearFromInt && y <= yearToInt &&
         !string.IsNullOrEmpty(c.InventoryNum) &&
         int.TryParse(c.InventoryNum, out n) &&
         n >= numFromInt && n <= numToInt)
    )
    .OrderBy(c => c.Id)
    .ToList();

                    var cases = query.OrderBy(c => c.Id).ToList();

                    data.Rows.Clear();

                    if (!cases.Any())
                    {
                        MessageBox.Show("لم يتم العثور على نتائج للبحث المحدد", "لا توجد نتائج",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    int rowIndex = 0;
                    foreach (var x in cases)
                    {
                        try
                        {
                            int newRowIndex = data.Rows.Add();
                            DataGridViewRow row = data.Rows[newRowIndex];

                            row.Cells["Column9"].Value = rowIndex + 1;           // م
                            row.Cells["Column11"].Value = x.Id;                  // Id
                            row.Cells["Column2"].Value = x.InventoryNum ?? "";   // الحصر
                            row.Cells["Column14"].Value = x.InventoryYear ?? ""; // السنة (حصر)
                            row.Cells["Column1"].Value = x.CaseNum ?? "";        // القضية
                            row.Cells["Column15"].Value = x.CaseYear ?? "";      // السنة (قضية)
                            row.Cells["Column23"].Value = x.TotalNumber ?? "";      // الرقم الكلي
                            row.Cells["Column24"].Value = x.TotalNumberYear ?? "";     // سنة الرقم الكلي
                            row.Cells["Column4"].Value = x.Name ?? "";           // الاسم
                            row.Cells["Column13"].Value = x.SSN ?? "";           // الرقم القومي
                            row.Cells["Column5"].Value = x.Address ?? "";        // العنوان
                            row.Cells["Column3"].Value = x.MotherName ?? "";     // اسم الام
                            row.Cells["Column6"].Value = x.CaseDescision ?? "";  // الحكم
                            row.Cells["Column18"].Value = x.DateDescision ?? ""; // تاريخ الحكم
                            row.Cells["Column12"].Value = x.Type ?? "";        // التهمة
                            row.Cells["Column20"].Value = x.X13 ?? "";       // السداد
                            row.Cells["Column21"].Value = x.PaymentDate ?? "";   // تاريخ السداد
                            row.Cells["Column22"].Value = x.SessionDate ?? "";   // تاريخ الجلسة
                            row.Cells["Column19"].Value = x.Actions ?? "";       // التصرفات
                            row.Cells["Column7"].Value = x.Charge ?? "";           // التصنيف

                            if (Properties.Resources.download != null)
                                row.Cells["Column8"].Value = Properties.Resources.download;

                            if (Properties.Resources.delete != null)
                                row.Cells["Column10"].Value = Properties.Resources.delete;

                            rowIndex++;
                        }
                        catch (Exception rowEx)
                        {
                            Console.WriteLine($"Error processing row {rowIndex}: {rowEx.Message}");
                        }
                    }

                    string resultMessage = $"تم العثور على {cases.Count} نتيجة";
                    MessageBox.Show(resultMessage, "نتيجة البحث", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("البرنامج غير قادر علي الاتصال بقاعدة البيانات\nراجع اتصالك بالشبكة أولا",
                    "خطأ في الاتصال بقاعدة البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception err)
            {
                MessageBox.Show($"حدث خطأ غير متوقع: {err.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ShowLoadingIndicator(false);
            }
        }

        // Helper method for safe integer conversion
        private int SafeConvertToInt(string value, int defaultValue)
        {
            if (string.IsNullOrWhiteSpace(value))
                return defaultValue;

            if (int.TryParse(value.Trim(), out int result))
                return result;

            return defaultValue;
        }


        private void guna2Panel3_Paint(object sender, PaintEventArgs e)
        {

        }


        private void ShowLoadingIndicator(bool show)
        {
            if (show)
            {
                SearchDataDetection.Enabled = false;
                ClearData.Enabled = false;

                SearchDataDetection.Text = "جاري البحث..."; // "Searching..."
                this.Cursor = Cursors.WaitCursor;
            }
            else
            {
                SearchDataDetection.Enabled = true;
                ClearData.Enabled = true;
                // Re-enable other buttons

                SearchDataDetection.Text = "بحث"; // "Search"
                this.Cursor = Cursors.Default;
            }
        }




        private void ClearData_Click(object sender, EventArgs e)
        {
            try
            {
                // Show print preview dialog
                if (data.Rows.Count > 0)
                {
                    printPreviewDialog.ShowDialog();
                }
                else
                {
                    MessageBox.Show("لا توجد بيانات للطباعة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في الطباعة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializePrintComponents()
        {
            printDocument = new PrintDocument();

            // Use A3 landscape for more width
            printDocument.DefaultPageSettings.PaperSize = new PaperSize("A3", 1169, 1654);
            printDocument.DefaultPageSettings.Landscape = true;
            printDocument.DefaultPageSettings.Margins = new Margins(15, 15, 15, 15); // Minimal margins

            printDocument.PrintPage += PrintDocument_PrintPage;
            printDocument.BeginPrint += PrintDocument_BeginPrint;

            printPreviewDialog = new PrintPreviewDialog();
            printPreviewDialog.Document = printDocument;
            printPreviewDialog.WindowState = FormWindowState.Maximized;
            printPreviewDialog.PrintPreviewControl.Zoom = 1.0;
        }

        private void PrintDocument_BeginPrint(object sender, PrintEventArgs e)
        {
            currentRow = 0;
            currentPage = 0;

            using (Graphics g = Graphics.FromHwnd(this.Handle))
            {
                float pageHeight = printDocument.DefaultPageSettings.PaperSize.Height -
                                  printDocument.DefaultPageSettings.Margins.Top -
                                  printDocument.DefaultPageSettings.Margins.Bottom;

                float headerHeight = 120; // Optimized header space
                float minRowHeight = 40;

                rowsPerPage = Math.Max(1, (int)((pageHeight - headerHeight) / minRowHeight));
                totalPages = (int)Math.Ceiling((double)data.Rows.Count / rowsPerPage);
            }
        }


        private bool ShouldPrintColumn(int columnIndex)
        {
            DataGridViewColumn column = data.Columns[columnIndex];

            // Hide these columns from printing
            if (!column.Visible ||
                column.HeaderText == "Id" ||
                column.HeaderText == "تحميل الملفات" ||
                column.HeaderText == "مسح" ||
                column.HeaderText == "المستائنف" ||
                column is DataGridViewImageColumn)
            {
                return false;
            }

            return true;
        }

        // New method to calculate cell height based on text content
        private float CalculateCellHeight(string text, Font font, float cellWidth, Graphics g)
        {
            if (string.IsNullOrEmpty(text))
                return 40; // Minimum height for empty cells

            // Create format for measuring with proper wrapping
            StringFormat measureFormat = new StringFormat();
            measureFormat.FormatFlags = StringFormatFlags.DirectionRightToLeft;
            measureFormat.Trimming = StringTrimming.Word;
            measureFormat.FormatFlags |= StringFormatFlags.LineLimit;

            // Use a more accurate width calculation (subtract more padding)
            float availableWidth = Math.Max(cellWidth - 16, 50); // Ensure minimum width

            SizeF layoutSize = new SizeF(availableWidth, float.MaxValue);
            // Measure the text with proper wrapping constraints
            SizeF textSize = g.MeasureString(text, font, layoutSize, measureFormat);
            // Calculate lines needed based on text length and available width
            int estimatedLines = Math.Max(1, (int)Math.Ceiling(textSize.Width / availableWidth));
            if (estimatedLines > 1)
            {
                // Recalculate with proper line wrapping
                textSize = g.MeasureString(text, font, (int)availableWidth, measureFormat);
            }

            // Add generous padding for better text display
            float calculatedHeight = textSize.Height + 20; // Increased padding

            // Ensure minimum height and add extra space for multi-line text
            float minHeight = estimatedLines > 1 ? 60 : 40;
            return Math.Max(calculatedHeight, minHeight);
        }

        // New method to calculate row height for all columns
        private float CalculateRowHeight(DataGridViewRow row, float[] columnWidths, Font cellFont, Graphics g)
        {
            float maxHeight = 40; // Minimum row height
            List<int> rtlColumnOrder = GetRTLColumnOrder();

            foreach (int columnIndex in rtlColumnOrder)
            {
                if (ShouldPrintColumn(columnIndex))
                {
                    string cellValue = row.Cells[columnIndex].Value?.ToString() ?? "";
                    float cellHeight = CalculateCellHeight(cellValue, cellFont, columnWidths[columnIndex], g);
                    maxHeight = Math.Max(maxHeight, cellHeight);
                }
            }

            return maxHeight;
        }

        //    private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        //    {
        //        Graphics g = e.Graphics;
        //        float leftMargin = e.MarginBounds.Left;
        //        float topMargin = e.MarginBounds.Top;
        //        float pageWidth = e.MarginBounds.Width;

        //        Font titleFont = new Font("Arial", 18, FontStyle.Bold);
        //        Font headerFont = new Font("Arial", 12, FontStyle.Bold);
        //        Font subtitleFont = new Font("Segoe UI", 12, FontStyle.Bold);
        //        Font cellFont = new Font("Segoe UI", 14, FontStyle.Regular);
        //        Font infoFont = new Font("Segoe UI", 12, FontStyle.Regular);

        //        SolidBrush blackBrush = new SolidBrush(Color.Black);
        //        SolidBrush headerTextBrush = new SolidBrush(Color.Black);
        //        SolidBrush headerBackBrush = new SolidBrush(Color.White);
        //        SolidBrush alternateRowBrush = new SolidBrush(Color.FromArgb(250, 250, 250));
        //        Pen tableBorderPen = new Pen(Color.Black, 2.0f);
        //        Pen cellBorderPen = new Pen(Color.Black, 1.0f);

        //        float yPosition = topMargin;
        //        int headerHeight = 45;

        //        StringFormat rightAlignFormat = new StringFormat();
        //        rightAlignFormat.Alignment = StringAlignment.Far;
        //        rightAlignFormat.LineAlignment = StringAlignment.Center;
        //        rightAlignFormat.FormatFlags = StringFormatFlags.DirectionRightToLeft;

        //        StringFormat centerFormat = new StringFormat();
        //        centerFormat.Alignment = StringAlignment.Center;
        //        centerFormat.LineAlignment = StringAlignment.Center;
        //        centerFormat.FormatFlags = StringFormatFlags.DirectionRightToLeft;

        //        float rightTextX = leftMargin + pageWidth - 180;

        //        string[] deptLines = {
        //    "مديرية امن أسيوط",
        //    "مركز شرطه ديروط",
        //    "وحدة تنفيذ الاحكام"
        //};

        //        float lineHeight = 25;

        //        for (int i = 0; i < deptLines.Length; i++)
        //        {
        //            RectangleF lineRect = new RectangleF(rightTextX, yPosition + (i * lineHeight),
        //                                               180, lineHeight);
        //            g.DrawString(deptLines[i], subtitleFont, blackBrush, lineRect, centerFormat);
        //        }

        //        yPosition += (deptLines.Length * lineHeight) + 20;

        //        string mainTitle = $"كشف أحكام جنائية من {YearFrom}/{InventoryFrom} إلى رقم {YearTo}/{InventoryTo}";
        //        RectangleF titleRect = new RectangleF(leftMargin, yPosition, pageWidth, 35);
        //        g.DrawString(mainTitle, titleFont, blackBrush, titleRect, centerFormat);

        //        yPosition += 70;

        //        currentPage++;
        //        string pageInfo = $"صفحة {currentPage} من {totalPages}";
        //        g.DrawString(pageInfo, infoFont, blackBrush,
        //                    leftMargin + pageWidth - 100, yPosition);

        //        string dateStr = $"تاريخ الطباعة: {DateTime.Now.ToString("yyyy/MM/dd")}";
        //        g.DrawString(dateStr, infoFont, blackBrush, leftMargin, yPosition);

        //        yPosition += 35;

        //        float[] columnWidths = CalculateConsistentColumnWidths(pageWidth);

        //        float totalTableWidth = 0;
        //        for (int i = 0; i < data.Columns.Count; i++)
        //        {
        //            if (ShouldPrintColumn(i))
        //            {
        //                totalTableWidth += columnWidths[i];
        //            }
        //        }

        //        float tableStartX = leftMargin + pageWidth - totalTableWidth;
        //        float tableStartY = yPosition;

        //        List<int> rtlColumnOrder = GetRTLColumnOrder();

        //        // Draw header
        //        RectangleF headerRowRect = new RectangleF(tableStartX, yPosition, totalTableWidth, headerHeight);
        //        g.FillRectangle(headerBackBrush, headerRowRect);

        //        float xPosition = leftMargin + pageWidth;

        //        foreach (int columnIndex in rtlColumnOrder)
        //        {
        //            if (ShouldPrintColumn(columnIndex))
        //            {
        //                xPosition -= columnWidths[columnIndex];

        //                RectangleF headerCellRect = new RectangleF(xPosition, yPosition,
        //                                                         columnWidths[columnIndex], headerHeight);

        //                g.DrawString(data.Columns[columnIndex].HeaderText, headerFont,
        //                            headerTextBrush, headerCellRect, centerFormat);
        //            }
        //        }

        //        yPosition += headerHeight;

        //        int rowsPrinted = 0;
        //        float dataStartY = yPosition;
        //        List<float> rowHeights = new List<float>(); // Store heights of printed rows

        //        // Print data rows with dynamic heights
        //        while (currentRow < data.Rows.Count && rowsPrinted < rowsPerPage)
        //        {
        //            DataGridViewRow row = data.Rows[currentRow];

        //            // Calculate the height needed for this row
        //            float rowHeight = CalculateRowHeight(row, columnWidths, cellFont, g);

        //            // Check if we have enough space for this row
        //            if (yPosition + rowHeight > e.MarginBounds.Bottom)
        //                break;

        //            rowHeights.Add(rowHeight); // Store this row's height

        //            // Draw alternating row background
        //            if (rowsPrinted % 2 == 1)
        //            {
        //                RectangleF dataRowRect = new RectangleF(tableStartX, yPosition,
        //                                                       totalTableWidth, rowHeight);
        //                g.FillRectangle(alternateRowBrush, dataRowRect);
        //            }

        //            xPosition = leftMargin + pageWidth;

        //            foreach (int columnIndex in rtlColumnOrder)
        //            {
        //                if (ShouldPrintColumn(columnIndex))
        //                {
        //                    xPosition -= columnWidths[columnIndex];

        //                    RectangleF cellRect = new RectangleF(xPosition, yPosition,
        //                                                       columnWidths[columnIndex], rowHeight);

        //                    string cellValue = row.Cells[columnIndex].Value?.ToString() ?? "";

        //                    StringFormat cellFormat = GetCellAlignment(data.Columns[columnIndex].HeaderText);
        //                    cellFormat.FormatFlags |= StringFormatFlags.LineLimit; // Allow line wrapping

        //                    RectangleF textRect = new RectangleF(cellRect.X + 8, cellRect.Y + 8,
        //                                                       cellRect.Width - 16, cellRect.Height - 16);

        //                    g.DrawString(cellValue, cellFont, blackBrush, textRect, cellFormat);
        //                }
        //            }

        //            yPosition += rowHeight;
        //            currentRow++;
        //            rowsPrinted++;
        //        }

        //        // Draw table borders
        //        if (rowsPrinted > 0 || currentPage == 1)
        //        {
        //            float tableEndY = yPosition;

        //            // Draw outer table border
        //            RectangleF tableBorderRect = new RectangleF(tableStartX, tableStartY,
        //                                                       totalTableWidth, tableEndY - tableStartY);
        //            g.DrawRectangle(tableBorderPen, Rectangle.Round(tableBorderRect));

        //            // Draw line under header
        //            g.DrawLine(tableBorderPen, tableStartX, tableStartY + headerHeight,
        //                       tableStartX + totalTableWidth, tableStartY + headerHeight);

        //            // Draw horizontal lines between rows
        //            float currentY = dataStartY;
        //            for (int i = 0; i < rowHeights.Count; i++)
        //            {
        //                currentY += rowHeights[i];
        //                if (i < rowHeights.Count - 1) // Don't draw line after last row
        //                {
        //                    g.DrawLine(cellBorderPen, tableStartX, currentY,
        //                               tableStartX + totalTableWidth, currentY);
        //                }
        //            }

        //            // Draw vertical lines
        //            float currentX = leftMargin + pageWidth;
        //            int columnCount = 0;

        //            foreach (int columnIndex in rtlColumnOrder)
        //            {
        //                if (ShouldPrintColumn(columnIndex))
        //                {
        //                    currentX -= columnWidths[columnIndex];
        //                    columnCount++;

        //                    if (columnCount < rtlColumnOrder.Count(idx => ShouldPrintColumn(idx)))
        //                    {
        //                        g.DrawLine(cellBorderPen, currentX, tableStartY,
        //                                   currentX, tableEndY);
        //                    }
        //                }
        //            }
        //        }

        //        // Handle signatures on last page
        //        bool isLastPage = currentRow >= data.Rows.Count;
        //        if (isLastPage)
        //        {
        //            yPosition += 25;

        //            float signatureHeight = 140;
        //            float signatureWidth = (pageWidth - 60) / 4;
        //            float signatureSpacing = 15;

        //            Font signatureFont = new Font("Segoe UI", 12, FontStyle.Bold);
        //            Font positionFont = new Font("Segoe UI", 11, FontStyle.Bold);

        //            string[] signatureTitles = {
        //            "بلوكامين التنفيذ",
        //            "ضابط تنفيذ الاحكام",
        //            "رئيس وحدة المباحث",
        //            "مأمور المركز"
        //        };

        //                string[] signatureNames = {
        //            "محمد مهران ",
        //            " احمد حجازي",
        //             "محمود مرسي",
        //           "شريف السرس"
        //        };

        //                string[] positions = {
        //                "آش /",
        //                "رائد /",
        //                "رائد /",
        //                "عميد /"
        //        };

        //            float totalSignatureWidth = (signatureWidth * 4) + (signatureSpacing * 3);
        //            float startX = leftMargin + (pageWidth - totalSignatureWidth) / 2;

        //            for (int i = 0; i < signatureTitles.Length; i++)
        //            {
        //                float signatureX = startX + totalSignatureWidth - ((i + 1) * signatureWidth) - (i * signatureSpacing);

        //                RectangleF titleRect1 = new RectangleF(signatureX + 5, yPosition + 10,
        //                                                     signatureWidth - 10, 20);
        //                g.DrawString(signatureTitles[i], signatureFont, blackBrush, titleRect1, centerFormat);

        //                RectangleF positionRect = new RectangleF(signatureX + 5, yPosition + 65,
        //                                                        signatureWidth - 10, 18);
        //                g.DrawString(positions[i], positionFont, blackBrush, positionRect, centerFormat);

        //                RectangleF nameRect = new RectangleF(signatureX + 5, yPosition + 95,
        //                                                   signatureWidth - 10, 18);
        //                g.DrawString(signatureNames[i], signatureFont, blackBrush, nameRect, centerFormat);
        //            }

        //            signatureFont?.Dispose();
        //            positionFont?.Dispose();
        //        }

        //        e.HasMorePages = currentRow < data.Rows.Count;

        //        // Dispose resources
        //        titleFont?.Dispose();
        //        headerFont?.Dispose();
        //        subtitleFont?.Dispose();
        //        cellFont?.Dispose();
        //        infoFont?.Dispose();
        //        blackBrush?.Dispose();
        //        headerTextBrush?.Dispose();
        //        headerBackBrush?.Dispose();
        //        alternateRowBrush?.Dispose();
        //        tableBorderPen?.Dispose();
        //        cellBorderPen?.Dispose();
        //    }
        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            g.PageUnit = GraphicsUnit.Point;

            float leftMargin = e.MarginBounds.Left;
            float topMargin = e.MarginBounds.Top;
            float rightMargin = e.MarginBounds.Right;
            float pageWidth = e.MarginBounds.Width;

            // Fonts - optimized sizes
            Font headerOrgFont = new Font("Segoe UI", 9, FontStyle.Bold);
            Font titleFont = new Font("Segoe UI", 12, FontStyle.Bold);
            Font headerFont = new Font("Segoe UI", 7, FontStyle.Bold);
            Font cellFont = new Font("Segoe UI", 6.5f);
            Font footerFont = new Font("Segoe UI", 7);

            SolidBrush blackBrush = new SolidBrush(Color.Black);
            SolidBrush headerBackBrush = new SolidBrush(Color.FromArgb(0, 112, 192));
            SolidBrush alternateRowBrush = new SolidBrush(Color.FromArgb(230, 240, 255));
            Pen tableBorderPen = new Pen(Color.Black, 0.5f);

            float yPosition = topMargin;
            float centerX = (leftMargin + rightMargin) / 2;

            StringFormat rightAlign = new StringFormat
            {
                Alignment = StringAlignment.Far,
                LineAlignment = StringAlignment.Near,
                FormatFlags = StringFormatFlags.DirectionRightToLeft
            };

            StringFormat centerFormat = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.DirectionRightToLeft
            };

            // Header section - compact layout
            if (currentRow == 0)
            {
                // Organization info - 3 lines on the right
                g.DrawString("مديرية امن أسيوط", headerOrgFont, blackBrush,
                    new PointF(rightMargin, yPosition), rightAlign);
                yPosition += 14;
                g.DrawString("مركز شرطه ديروط", headerOrgFont, blackBrush,
                    new PointF(rightMargin, yPosition), rightAlign);
                yPosition += 14;
                g.DrawString("وحدة تنفيذ الاحكام", headerOrgFont, blackBrush,
                    new PointF(rightMargin, yPosition), rightAlign);

                // Reset to align title properly
                yPosition = topMargin + 18;
            }
            else
            {
                yPosition = topMargin;
            }

            // Title centered
            string mainTitle = $"كشف أحكام جنائية من {YearFrom}/{InventoryFrom} إلى رقم {YearTo}/{InventoryTo}";
            SizeF titleSize = g.MeasureString(mainTitle, titleFont);
            g.DrawString(mainTitle, titleFont, blackBrush,
                new PointF(centerX - titleSize.Width / 2, yPosition));
            yPosition += 22;

            // Date and page info on same line
            currentPage++;
            string dateStr = $"تاريخ الطباعة: {DateTime.Now:yyyy/MM/dd HH:mm}";
            g.DrawString(dateStr, footerFont, blackBrush, leftMargin, yPosition);

            string pageInfo = $"صفحة {currentPage} من {totalPages}";
            SizeF pageSize = g.MeasureString(pageInfo, footerFont);
            g.DrawString(pageInfo, footerFont, blackBrush,
                new PointF(rightMargin - pageSize.Width, yPosition));
            yPosition += 18;

            // Define columns matching ShowData exactly
            string[] headers = {
        "م", "الحصر", "السنة", "القضية", "السنة",
        "الرقم الكلي", "سنة\nالرقم الكلي", "الاسم", "العنوان",
        "اسم الأم", "الحكم", "تاريخ\nالحكم", "التهمة",
        "السداد", "تاريخ\nالسداد", "تاريخ\nالجلسة", "التصرفات", "التصنيف"
    };

            // Optimized column widths to fit A3 landscape perfectly
            float[] columnWidths = {
        22,  // م
        38,  // الحصر
        32,  // السنة
        38,  // القضية
        32,  // السنة
        42,  // الرقم الكلي
        38,  // سنة الرقم الكلي
        115, // الاسم
        75,  // العنوان
        68,  // اسم الأم
        88,  // الحكم
        48,  // تاريخ الحكم
        95,  // التهمة
        45,  // السداد
        48,  // تاريخ السداد
        48,  // تاريخ الجلسة
        62,  // التصرفات
        62   // التصنيف
    };

            // Verify total width fits
            float totalTableWidth = 0;
            foreach (float width in columnWidths)
                totalTableWidth += width;

            // Adjust starting position to center table if needed
            float tableStartX = leftMargin;
            if (totalTableWidth < pageWidth)
            {
                tableStartX = leftMargin + (pageWidth - totalTableWidth) / 2;
            }

            float headerHeight = 38;
            float currentX = tableStartX + totalTableWidth; // Start from right

            // Draw table header
            for (int i = 0; i < headers.Length; i++)
            {
                currentX -= columnWidths[i];
                RectangleF headerRect = new RectangleF(currentX, yPosition, columnWidths[i], headerHeight);

                g.FillRectangle(headerBackBrush, headerRect);

                StringFormat headerFormat = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center,
                    FormatFlags = StringFormatFlags.DirectionRightToLeft
                };

                g.DrawString(headers[i], headerFont, Brushes.White, headerRect, headerFormat);
                g.DrawRectangle(tableBorderPen, headerRect.X, headerRect.Y, headerRect.Width, headerRect.Height);
            }

            yPosition += headerHeight;

            // Print data rows
            int rowsPrinted = 0;
            int maxItemsPerPage = 20; // Increased to fit more rows

            while (currentRow < data.Rows.Count && rowsPrinted < maxItemsPerPage)
            {
                DataGridViewRow row = data.Rows[currentRow];
                float rowHeight = 38; // Slightly smaller for more rows

                // Check if we have space
                if (yPosition + rowHeight > e.MarginBounds.Bottom - 45)
                    break;

                // Prepare row data
                string[] rowData = new string[18];
                try
                {
                    rowData[0] = (currentRow + 1).ToString();                      // م
                    rowData[1] = row.Cells["Column2"]?.Value?.ToString() ?? "";    // الحصر
                    rowData[2] = row.Cells["Column14"]?.Value?.ToString() ?? "";   // السنة (حصر)
                    rowData[3] = row.Cells["Column1"]?.Value?.ToString() ?? "";    // القضية
                    rowData[4] = row.Cells["Column15"]?.Value?.ToString() ?? "";   // السنة (قضية)
                    rowData[5] = row.Cells["Column23"]?.Value?.ToString() ?? "";   // الرقم الكلي
                    rowData[6] = row.Cells["Column24"]?.Value?.ToString() ?? "";   // سنة الرقم الكلي
                    rowData[7] = row.Cells["Column4"]?.Value?.ToString() ?? "";    // الاسم
                    rowData[8] = row.Cells["Column5"]?.Value?.ToString() ?? "";    // العنوان
                    rowData[9] = row.Cells["Column3"]?.Value?.ToString() ?? "";    // اسم الأم
                    rowData[10] = row.Cells["Column6"]?.Value?.ToString() ?? "";   // الحكم
                    rowData[11] = row.Cells["Column18"]?.Value?.ToString() ?? "";  // تاريخ الحكم
                    rowData[12] = row.Cells["Column12"]?.Value?.ToString() ?? "";  // التهمة
                    rowData[13] = row.Cells["Column20"]?.Value?.ToString() ?? "";  // السداد
                    rowData[14] = row.Cells["Column21"]?.Value?.ToString() ?? "";  // تاريخ السداد
                    rowData[15] = row.Cells["Column22"]?.Value?.ToString() ?? "";  // تاريخ الجلسة
                    rowData[16] = row.Cells["Column19"]?.Value?.ToString() ?? "";  // التصرفات
                    rowData[17] = row.Cells["Column7"]?.Value?.ToString() ?? "";   // التصنيف
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error reading row {currentRow}: {ex.Message}");
                    currentRow++;
                    continue;
                }

                // Draw cells
                currentX = tableStartX + totalTableWidth;
                for (int i = 0; i < rowData.Length; i++)
                {
                    currentX -= columnWidths[i];
                    RectangleF cellRect = new RectangleF(currentX, yPosition, columnWidths[i], rowHeight);

                    // Alternating row background
                    if (rowsPrinted % 2 == 0)
                        g.FillRectangle(Brushes.White, cellRect);
                    else
                        g.FillRectangle(alternateRowBrush, cellRect);

                    // Draw text with proper formatting
                    StringFormat cellFormat = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center,
                        FormatFlags = StringFormatFlags.DirectionRightToLeft,
                        Trimming = StringTrimming.EllipsisCharacter
                    };

                    g.DrawString(rowData[i], cellFont, blackBrush, cellRect, cellFormat);
                    g.DrawRectangle(tableBorderPen, cellRect.X, cellRect.Y, cellRect.Width, cellRect.Height);
                }

                yPosition += rowHeight;
                currentRow++;
                rowsPrinted++;
            }

            // Footer with signatures on last page
            bool isLastPage = currentRow >= data.Rows.Count;
            if (isLastPage)
            {
                yPosition += 25;

                // Signature section - 4 signatures in a row
                float signatureWidth = (totalTableWidth - 45) / 4;
                float signatureSpacing = 15;

                Font signatureFont = new Font("Segoe UI", 9, FontStyle.Bold);
                Font positionFont = new Font("Segoe UI", 8);

                string[] signatureTitles = {
            "بلوكامين التنفيذ",
            "ضابط تنفيذ الاحكام",
            "رئيس وحدة المباحث",
            "مأمور المركز"
        };

                string[] signatureNames = {
            Authority.User.UserName ?? "",
            "احمد حجازي",
            "محمود مرسي",
            "شريف السرس"
        };

                string[] positions = {
            "آش /",
            "رائد /",
            "رائد /",
            "عميد /"
        };

                float totalSignatureWidth = (signatureWidth * 4) + (signatureSpacing * 3);
                float sigStartX = tableStartX + (totalTableWidth - totalSignatureWidth) / 2;

                for (int i = 0; i < signatureTitles.Length; i++)
                {
                    float signatureX = sigStartX + totalSignatureWidth - ((i + 1) * signatureWidth) - (i * signatureSpacing);

                    // Title
                    RectangleF titleRect = new RectangleF(signatureX, yPosition,
                                                         signatureWidth, 18);
                    g.DrawString(signatureTitles[i], signatureFont, blackBrush, titleRect, centerFormat);

                    // Position
                    RectangleF positionRect = new RectangleF(signatureX, yPosition + 35,
                                                            signatureWidth, 16);
                    g.DrawString(positions[i], positionFont, blackBrush, positionRect, centerFormat);

                    // Name
                    RectangleF nameRect = new RectangleF(signatureX, yPosition + 55,
                                                       signatureWidth, 18);
                    g.DrawString(signatureNames[i], signatureFont, blackBrush, nameRect, centerFormat);
                }

                signatureFont?.Dispose();
                positionFont?.Dispose();
            }

            e.HasMorePages = currentRow < data.Rows.Count;

            // Dispose resources
            headerOrgFont?.Dispose();
            titleFont?.Dispose();
            headerFont?.Dispose();
            cellFont?.Dispose();
            footerFont?.Dispose();
            blackBrush?.Dispose();
            headerBackBrush?.Dispose();
            alternateRowBrush?.Dispose();
            tableBorderPen?.Dispose();
        }
        private List<int> GetRTLColumnOrder()
        {
            // Define the correct Arabic RTL order matching ShowData exactly
            string[] desiredOrder = {
                "م",              // Serial number (rightmost)
                "الحصر",          // Inventory number
                "السنة",          // Inventory year
                "القضية",         // Case number
                "السنة",          // Case year (duplicate header)
                "الرقم الكلي",    // Total number
                "سنة الرقم الكلي", // Total year
                "الاسم",          // Name
                "الرقم القومي",   // National ID
                "العنوان",        // Address
                "اسم الام",       // Mother's name
                "الحكم",          // Verdict
                "تاريخ الحكم",    // Verdict date
                "التهمة",         // Charge
                "السداد",         // Payment
                "تاريخ السداد",   // Payment date
                "تاريخ الجلسة",   // Session date
                "التصرفات",       // Actions
                "التصنيف"         // Classification (leftmost)
            };

            List<int> columnOrder = new List<int>();

            // Add columns in the desired RTL order
            foreach (string headerText in desiredOrder)
            {
                for (int i = 0; i < data.Columns.Count; i++)
                {
                    if (data.Columns[i].HeaderText == headerText &&
                        ShouldPrintColumn(i) &&
                        !columnOrder.Contains(i))
                    {
                        columnOrder.Add(i);
                        break;
                    }
                }
            }

            // Add any remaining visible columns
            for (int i = 0; i < data.Columns.Count; i++)
            {
                if (ShouldPrintColumn(i) && !columnOrder.Contains(i))
                {
                    columnOrder.Add(i);
                }
            }

            return columnOrder;
        }
        private StringFormat GetCellAlignment(string headerText)
        {
            StringFormat format = new StringFormat();
            format.LineAlignment = StringAlignment.Near; // Changed from Center to Near for better multi-line display
            format.Trimming = StringTrimming.Word; // Changed from EllipsisCharacter to Word for better wrapping
            format.FormatFlags = StringFormatFlags.DirectionRightToLeft;

            // Center align for numbers and codes
            if (headerText == "م" || headerText == "الحصر" || headerText == "السنة" ||
                headerText == "القضية" || headerText == "الحكم" || headerText == "المستائنف")
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center; // Keep center alignment for single-line content
            }
            else
            {
                // Right align for Arabic text (names, addresses, etc.)
                format.Alignment = StringAlignment.Near; // This will be right-aligned due to RTL flag
            }

            return format;
        }

        private float[] CalculateConsistentColumnWidths(float totalWidth)
        {
            int visibleColumns = 0;
            for (int i = 0; i < data.Columns.Count; i++)
            {
                if (ShouldPrintColumn(i))
                {
                    visibleColumns++;
                }
            }

            float[] widths = new float[data.Columns.Count];
            float availableWidth = totalWidth;

            if (visibleColumns == 0) return widths;

            Dictionary<string, float> columnWidthRatios = new Dictionary<string, float>
    {
        {"م", 0.03f},           // Serial number
        {"الحصر", 0.06f},       // Inventory number
        {"السنة", 0.05f},       // Year (both)
        {"القضية", 0.08f},      // Case number
        {"الاسم", 0.15f},       // Name
        {"الرقم القومي", 0.12f}, // National ID
        {"العنوان", 0.18f},     // Address
        {"اسم الام", 0.10f},    // Mother's name
        {"الحكم", 0.12f},       // Verdict
        {"تاريخ الحكم", 0.08f}, // Verdict date
        {"التهمة", 0.12f},      // Charge
        {"التصنيف", 0.09f}      // Classification
    };

            for (int i = 0; i < data.Columns.Count; i++)
            {
                if (ShouldPrintColumn(i))
                {
                    string headerText = data.Columns[i].HeaderText;
                    float ratio = columnWidthRatios.ContainsKey(headerText) ?
                                 columnWidthRatios[headerText] : 0.1f;

                    widths[i] = availableWidth * ratio;
                }
                else
                {
                    widths[i] = 0;
                }
            }

            return widths;
        }
        private void data_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }


}