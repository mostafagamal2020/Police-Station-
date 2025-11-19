//// في ملف Home.cs، عدّل الكود كالتالي:

//using Guna.UI2.WinForms;
//using OfficeOpenXml;
//using Police_Station.Data;
//using Police_Station.Models;
//using Police_Station.Services;
//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace Police_Station.Views
//{
//    public partial class Home : UserControl
//    {
//        public Home()
//        {
//            InitializeComponent();
//        }

//        protected override CreateParams CreateParams
//        {
//            get
//            {
//                CreateParams handle = base.CreateParams;
//                handle.ExStyle |= 0x02000000;
//                return handle;
//            }
//        }

//        private void guna2Button2_Click(object sender, EventArgs e)
//        {
//            var btn = (Guna2Button)sender;
//            showData1.LoadPage(btn.Text);
//            ChangeColors(btn);
//            showData1.BringToFront();

//            if (Authority.IsAdmin() == false)
//                try
//                {
//                    HandleLogs.AddLogs(Authority.User.Name, 4, btn.Text);
//                }
//                catch (SqlException ex)
//                {
//                    MessageBox.Show("البرنامج غير قادر علي الاتصال بقاعدة البيانات\nراجع اتصالك بالشبكة أولا", "خطأ في الاتصال بقاعدة البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                }
//                catch (Exception err)
//                {
//                    MessageBox.Show(err.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                }
//        }

//        private void ChangeColors(Control control)
//        {
//            // إعادة تلوين جميع الأزرار والـ ComboBox
//            foreach (Control ctrl in tableLayoutPanel1.Controls)
//            {
//                if (ctrl is Guna2Button button)
//                {
//                    button.FillColor = Color.Black;
//                    button.ForeColor = Color.White;
//                }
//                else if (ctrl is Guna2ComboBox comboBox)
//                {
//                    comboBox.FillColor = Color.Black;
//                    comboBox.ForeColor = Color.White;
//                }
//            }

//            // تلوين الـ Control المحدد
//            if (control is Guna2Button selectedBtn)
//            {
//                selectedBtn.FillColor = Color.White;
//                selectedBtn.ForeColor = Color.Black;
//            }
//            else if (control is Guna2ComboBox selectedCombo)
//            {
//                selectedCombo.FillColor = Color.White;
//                selectedCombo.ForeColor = Color.Black;
//            }
//        }

//        private void AddCrimeBtn_Click(object sender, EventArgs e)
//        {
//            var btn = (Guna2Button)sender;
//            addCrime1.BringToFront();
//            ChangeColors(btn);
//        }



//        private void Searchtxt_KeyDown(object sender, KeyEventArgs e)
//        {
//            if (e.KeyCode == Keys.Enter)
//            {
//                var CasesCountSearch = casesCount.Text;
//                var SearchText = Searchtxt.Text;
//                var SearchFilter = searchFilter.Text;
//                var CaseType = Type.Text;
//                showData1.Search(SearchText, SearchFilter, CasesCountSearch, CaseType);
//                showData1.BringToFront();
//            }
//        }

//        private void AdminDashBtn_Click(object sender, EventArgs e)
//        {
//            adminDashboard1.LoadList();
//            adminDashboard1.BringToFront();
//        }

//        private void LogoutBtn_Click(object sender, EventArgs e)
//        {
//            Form1 form = (Form1)this.Parent;
//            form.login1.BringToFront();
//            try
//            {
//                if (Authority.IsAdmin() == false)
//                    HandleLogs.AddLogs(Authority.User.Name, 7);
//                Authority.User = null;
//            }
//            catch (SqlException ex)
//            {
//                MessageBox.Show("البرنامج غير قادر علي الاتصال بقاعدة البيانات\nراجع اتصالك بالشبكة أولا", "خطأ في الاتصال بقاعدة البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//            catch (Exception err)
//            {
//                MessageBox.Show(err.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void Searchtxt_Enter(object sender, EventArgs e)
//        {
//            if (Searchtxt.Text == "")
//            {
//                Searchtxt.PlaceholderText = string.Empty;
//            }
//        }

//        private void Searchtxt_Leave(object sender, EventArgs e)
//        {
//            if (Searchtxt.Text.Length == 0)
//            {
//                Searchtxt.PlaceholderText = "كلمة البحث";
//            }
//        }

//        private void guna2CirclePictureBox1_Click(object sender, EventArgs e)
//        {
//            Searchtxt.Text = "";
//            Searchtxt.Focus();
//        }

//        private void Searchtxt_TextChanged(object sender, EventArgs e)
//        {
//            if (Searchtxt.Text == "")
//                DeleteBtn.Visible = false;
//            else
//            {
//                DeleteBtn.Visible = true;
//            }
//        }

//        private void guna2Button12_Click(object sender, EventArgs e)
//        {
//            detection.BringToFront();
//        }

//        private void searchFilter_SelectedIndexChanged(object sender, EventArgs e)
//        {
//        }

//        private void Searchfilter_KeyDown(object sender, KeyEventArgs e)
//        {
//            Searchtxt_KeyDown(sender, e);
//        }

//        private void caseCount_KeyDown(object sender, KeyEventArgs e)
//        {
//            Searchtxt_KeyDown(sender, e);
//        }

//        private void OtherTypesComboBox_SelectedIndexChanged(object sender, EventArgs e)
//        {
//            if (OtherTypesComboBox.SelectedIndex >= 0) // تجاهل "أخرى"
//            {
//                string selectedType = OtherTypesComboBox.SelectedItem.ToString();

//                // تغيير الألوان
//                ChangeColors(OtherTypesComboBox);

//                // تحميل البيانات
//                showData1.LoadPage(selectedType);
//                showData1.BringToFront();

//                // إضافة Log إذا لم يكن Admin
//                if (Authority.IsAdmin() == false)
//                {
//                    try
//                    {
//                        HandleLogs.AddLogs(Authority.User.Name, 4, selectedType);
//                    }
//                    catch (SqlException ex)
//                    {
//                        MessageBox.Show("البرنامج غير قادر علي الاتصال بقاعدة البيانات\nراجع اتصالك بالشبكة أولا", "خطأ في الاتصال بقاعدة البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    }
//                    catch (Exception err)
//                    {
//                        MessageBox.Show(err.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    }
//                }
//            }
//            else if (OtherTypesComboBox.SelectedIndex == 0)
//            {
//                OtherTypesComboBox.FillColor = Color.Black;
//                OtherTypesComboBox.ForeColor = Color.White;
//            }
//        }

//        private async void PrintSearchBtn_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                // استدعاء دالة الطباعة من showData1
//                await showData1.PrintAllSearchResultsAsync();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"حدث خطأ أثناء الطباعة: {ex.Message}",
//                    "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void ImportExcelBtn_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                // Open file dialog to select Excel file
//                using (OpenFileDialog openFileDialog = new OpenFileDialog())
//                {
//                    openFileDialog.Filter = "Excel Files|*.xlsx;*.xls";
//                    openFileDialog.Title = "اختر ملف Excel";
//                    openFileDialog.InitialDirectory = @"D:\Police-Station first\Police Station\Services\";

//                    if (openFileDialog.ShowDialog() == DialogResult.OK)
//                    {
//                        string filePath = openFileDialog.FileName;

//                        // Show confirmation message
//                        var confirmResult = MessageBox.Show(
//                            $"هل أنت متأكد من استيراد البيانات من الملف:\n{Path.GetFileName(filePath)}",
//                            "تأكيد الاستيراد",
//                            MessageBoxButtons.YesNo,
//                            MessageBoxIcon.Question);

//                        if (confirmResult == DialogResult.Yes)
//                        {
//                            // Show loading cursor
//                            this.Cursor = Cursors.WaitCursor;

//                            // Import data
//                            int importedCount = ReadDataFromExcelFile(filePath);

//                            // Reset cursor
//                            this.Cursor = Cursors.Default;

//                            if (importedCount > 0)
//                            {
//                                MessageBox.Show(
//                                    $"تم استيراد {importedCount} حالة بنجاح",
//                                    "نجح الاستيراد",
//                                    MessageBoxButtons.OK,
//                                    MessageBoxIcon.Information);

//                                // Refresh the data if you have a refresh method
//                                // RefreshData();
//                            }
//                            else
//                            {
//                                MessageBox.Show(
//                                    "لم يتم العثور على بيانات صالحة في الملف",
//                                    "تحذير",
//                                    MessageBoxButtons.OK,
//                                    MessageBoxIcon.Warning);
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                this.Cursor = Cursors.Default;
//                MessageBox.Show(
//                    $"حدث خطأ أثناء استيراد البيانات:\n{ex.Message}",
//                    "خطأ",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);
//            }
//        }

//        public static int ReadDataFromExcelFile(string filePath)
//        {
//            using (var context = new AppDbContext())
//            {
//                ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

//                if (!File.Exists(filePath))
//                {
//                    throw new FileNotFoundException($"Excel file not found at: {filePath}");
//                }

//                using (ExcelPackage package = new ExcelPackage(new FileInfo(filePath)))
//                {
//                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
//                    var list = new List<Cases>();
//                    var rows = worksheet.Dimension?.Rows ?? 0;

//                    if (rows < 2) // No data rows (only header or empty)
//                    {
//                        return 0;
//                    }

//                    for (int i = 2; i <= rows; i++) // Start from row 2, skip header
//                    {
//                        try
//                        {
//                            var crimeCase = new Cases()
//                            {
//                                InventoryNum = worksheet.Cells[i, 2].Value?.ToString() ?? "",
//                                InventoryYear = worksheet.Cells[i, 3].Value?.ToString() ?? "",
//                                CaseNum = worksheet.Cells[i, 4].Value?.ToString() ?? "",
//                                CaseYear = worksheet.Cells[i, 5].Value?.ToString() ?? "",
//                                Name = worksheet.Cells[i, 6].Value?.ToString() ?? "",
//                                Address = worksheet.Cells[i, 7].Value?.ToString() ?? "",
//                                CaseDescision = worksheet.Cells[i, 8].Value?.ToString() ?? "",
//                                DateDescision = worksheet.Cells[i, 9].Value?.ToString() ?? "",
//                                Charge = worksheet.Cells[i, 10].Value?.ToString() ?? "",
//                                Type = worksheet.Cells[i, 11].Value?.ToString() ?? "",
//                                File = new CasesFiles(),
//                                IsActive = true,
//                                MotherName = "",
//                                X13 = "لم يسدد",
//                                TotalNumberYear = "",
//                                PaymentDate = "",
//                                SessionDate = "",
//                                TotalNumber = "",
//                                Actions = ""
//                            };

//                            list.Add(crimeCase);
//                        }
//                        catch (Exception ex)
//                        {
//                            // Log error for this row but continue processing
//                            Console.WriteLine($"Error processing row {i}: {ex.Message}");
//                        }
//                    }

//                    if (list.Any())
//                    {
//                        context.Cases.AddRange(list);
//                        context.SaveChanges();
//                        return list.Count;
//                    }

//                    return 0;
//                }
//            }
//        }
//    }
//}


using Guna.UI2.WinForms;
using OfficeOpenXml;
using Police_Station.Data;
using Police_Station.Models;
using Police_Station.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Police_Station.Views
{
    public partial class Home : UserControl
    {
        public Home()
        {
            InitializeComponent();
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

        #region Search Methods - Enhanced

        // Enhanced search execution from button
        private void executeSearchBtn_Click(object sender, EventArgs e)
        {
            PerformSearch();
        }

        // Centralized search method
        private void PerformSearch()
        {
            var CasesCountSearch = casesCount.Text.Trim();
            var SearchText = Searchtxt.Text.Trim();
            var SearchFilter = searchFilter.Text.Trim();
            var CaseType = Type.Text;
            var CaseNumber = caseNumber.Text.Trim();

            // Visual feedback
            executeSearchBtn.FillColor = Color.FromArgb(0, 130, 116);

            // Call the updated Search method with 5 parameters
            showData1.Search(SearchText, SearchFilter, CasesCountSearch, CaseType, CaseNumber);
            showData1.BringToFront();

            // Reset button color after a short delay
            System.Threading.Tasks.Task.Delay(200).ContinueWith(t =>
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action(() =>
                    {
                        executeSearchBtn.FillColor = Color.FromArgb(0, 150, 136);
                    }));
                }
                else
                {
                    executeSearchBtn.FillColor = Color.FromArgb(0, 150, 136);
                }
            });

            // Log search if not admin
            if (Authority.IsAdmin() == false)
            {
                try
                {
                    HandleLogs.AddLogs(Authority.User.Name, 4, "بحث");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("البرنامج غير قادر علي الاتصال بقاعدة البيانات\nراجع اتصالك بالشبكة أولا",
                        "خطأ في الاتصال بقاعدة البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception err)
                {
                    MessageBox.Show(err.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Clear all search fields
        private void clearSearchBtn_Click(object sender, EventArgs e)
        {
            Searchtxt.Clear();
            searchFilter.Clear();
            casesCount.Clear();
            caseNumber.Clear();
            Type.SelectedIndex = -1;

            // Visual feedback
            clearSearchBtn.FillColor = Color.FromArgb(211, 47, 47);
            System.Threading.Tasks.Task.Delay(200).ContinueWith(t =>
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action(() =>
                    {
                        clearSearchBtn.FillColor = Color.FromArgb(244, 67, 54);
                    }));
                }
                else
                {
                    clearSearchBtn.FillColor = Color.FromArgb(244, 67, 54);
                }
            });

            Searchtxt.Focus();
        }

        // Search on Enter key in main search box
        private void Searchtxt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                PerformSearch();
            }
        }

        // Search on Enter key in case number field
        private void caseNumber_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                PerformSearch();
            }
        }

        // Search on Enter key in filter field
        private void Searchfilter_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                PerformSearch();
            }
        }

        // Search on Enter key in case count field
        private void caseCount_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                PerformSearch();
            }
        }

        #endregion

        #region Navigation Methods

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            var btn = (Guna2Button)sender;
            showData1.LoadPage(btn.Text);
            ChangeColors(btn);
            showData1.BringToFront();

            if (Authority.IsAdmin() == false)
                try
                {
                    HandleLogs.AddLogs(Authority.User.Name, 4, btn.Text);
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("البرنامج غير قادر علي الاتصال بقاعدة البيانات\nراجع اتصالك بالشبكة أولا",
                        "خطأ في الاتصال بقاعدة البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception err)
                {
                    MessageBox.Show(err.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
        }

        private void ChangeColors(Control control)
        {
            // إعادة تلوين جميع الأزرار والـ ComboBox
            foreach (Control ctrl in tableLayoutPanel1.Controls)
            {
                if (ctrl is Guna2Button button)
                {
                    button.FillColor = Color.Black;
                    button.ForeColor = Color.White;
                }
                else if (ctrl is Guna2ComboBox comboBox)
                {
                    comboBox.FillColor = Color.Black;
                    comboBox.ForeColor = Color.White;
                }
            }

            // تلوين الـ Control المحدد
            if (control is Guna2Button selectedBtn)
            {
                selectedBtn.FillColor = Color.White;
                selectedBtn.ForeColor = Color.Black;
            }
            else if (control is Guna2ComboBox selectedCombo)
            {
                selectedCombo.FillColor = Color.White;
                selectedCombo.ForeColor = Color.Black;
            }
        }

        private void AddCrimeBtn_Click(object sender, EventArgs e)
        {
            var btn = (Guna2Button)sender;
            addCrime1.BringToFront();
            ChangeColors(btn);
        }

        private void AdminDashBtn_Click(object sender, EventArgs e)
        {
            adminDashboard1.LoadList();
            adminDashboard1.BringToFront();
        }

        private void LogoutBtn_Click(object sender, EventArgs e)
        {
            Form1 form = (Form1)this.Parent;
            form.login1.BringToFront();
            try
            {
                if (Authority.IsAdmin() == false)
                    HandleLogs.AddLogs(Authority.User.Name, 7);
                Authority.User = null;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("البرنامج غير قادر علي الاتصال بقاعدة البيانات\nراجع اتصالك بالشبكة أولا",
                    "خطأ في الاتصال بقاعدة البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2Button12_Click(object sender, EventArgs e)
        {
            detection.BringToFront();
        }

        private void OtherTypesComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (OtherTypesComboBox.SelectedIndex >= 0)
            {
                string selectedType = OtherTypesComboBox.SelectedItem.ToString();

                // تغيير الألوان
                ChangeColors(OtherTypesComboBox);

                // تحميل البيانات
                showData1.LoadPage(selectedType);
                showData1.BringToFront();

                // إضافة Log إذا لم يكن Admin
                if (Authority.IsAdmin() == false)
                {
                    try
                    {
                        HandleLogs.AddLogs(Authority.User.Name, 4, selectedType);
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("البرنامج غير قادر علي الاتصال بقاعدة البيانات\nراجع اتصالك بالشبكة أولا",
                            "خطأ في الاتصال بقاعدة البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (Exception err)
                    {
                        MessageBox.Show(err.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else if (OtherTypesComboBox.SelectedIndex == 0)
            {
                OtherTypesComboBox.FillColor = Color.Black;
                OtherTypesComboBox.ForeColor = Color.White;
            }
        }

        #endregion

        #region Search TextBox Events

        private void Searchtxt_Enter(object sender, EventArgs e)
        {
            if (Searchtxt.Text == "")
            {
                Searchtxt.PlaceholderText = string.Empty;
            }
        }

        private void Searchtxt_Leave(object sender, EventArgs e)
        {
            if (Searchtxt.Text.Length == 0)
            {
                Searchtxt.PlaceholderText = "ابحث بالاسم...";
            }
        }

        private void guna2CirclePictureBox1_Click(object sender, EventArgs e)
        {
            Searchtxt.Text = "";
            Searchtxt.Focus();
        }

        private void Searchtxt_TextChanged(object sender, EventArgs e)
        {
            if (Searchtxt.Text == "")
                DeleteBtn.Visible = false;
            else
            {
                DeleteBtn.Visible = true;
            }
        }

        private void searchFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        #endregion

        #region Print and Import Methods

        private async void PrintSearchBtn_Click(object sender, EventArgs e)
        {
            try
            {
                // استدعاء دالة الطباعة من showData1
                await showData1.PrintAllSearchResultsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء الطباعة: {ex.Message}",
                    "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void ImportExcelBtn_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "Excel Files|*.xlsx;*.xls";
                    openFileDialog.Title = "اختر ملف Excel";
                    openFileDialog.InitialDirectory = @"D:\Police-Station first\Police Station\Services\";

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        string filePath = openFileDialog.FileName;

                        var confirmResult = MessageBox.Show(
                            $"هل أنت متأكد من استيراد البيانات من الملف:\n{Path.GetFileName(filePath)}",
                            "تأكيد الاستيراد",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        if (confirmResult == DialogResult.Yes)
                        {
                            // Show and initialize progress controls
                            ImportExcelBtn.Enabled = false;
                            progressBarImport.Visible = true;
                            progressBarImport.Value = 0;
                            lblProgress.Visible = true;
                            lblProgress.Text = "0%";
                            lblCount.Visible = true;
                            lblCount.Text = "تم رفع 0 من 0";

                            this.Cursor = Cursors.WaitCursor;

                            // Create progress reporter
                            var progress = new Progress<(int current, int total)>(value =>
                            {
                                int percentage = value.total > 0 ? (int)((value.current * 100.0) / value.total) : 0;

                                // Update progress bar
                                progressBarImport.Value = Math.Min(percentage, 100);

                                // Update labels
                                lblProgress.Text = $"{percentage}%";
                                lblCount.Text = $"تم رفع {value.current} من {value.total}";

                                // Force UI update
                                this.Refresh();
                            });

                            try
                            {
                                // Import data with progress
                                int importedCount = await ReadDataFromExcelFileAsync(filePath, progress);

                                if (importedCount > 0)
                                {
                                    MessageBox.Show(
                                        $"تم استيراد {importedCount} حالة بنجاح",
                                        "نجح الاستيراد",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);

                                    // Refresh data display if needed
                                    // showData1.LoadData();
                                }
                                else
                                {
                                    MessageBox.Show(
                                        "لم يتم العثور على بيانات صالحة في الملف",
                                        "تحذير",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);
                                }
                            }
                            finally
                            {
                                // Hide progress controls and restore UI
                                progressBarImport.Visible = false;
                                lblProgress.Visible = false;
                                lblCount.Visible = false;
                                this.Cursor = Cursors.Default;
                                ImportExcelBtn.Enabled = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Hide progress controls
                progressBarImport.Visible = false;
                lblProgress.Visible = false;
                lblCount.Visible = false;
                this.Cursor = Cursors.Default;
                ImportExcelBtn.Enabled = true;

                MessageBox.Show(
                    $"حدث خطأ أثناء استيراد البيانات:\n{ex.Message}",
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        public static async Task<int> ReadDataFromExcelFileAsync(string filePath, IProgress<(int current, int total)> progress = null)
        {
            return await Task.Run(async () =>
            {
                using (var context = new AppDbContext())
                {
                    ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

                    if (!File.Exists(filePath))
                    {
                        throw new FileNotFoundException($"Excel file not found at: {filePath}");
                    }

                    using (ExcelPackage package = new ExcelPackage(new FileInfo(filePath)))
                    {
                        ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                        var list = new List<Cases>();
                        var rows = worksheet.Dimension?.Rows ?? 0;

                        if (rows < 2) // No data rows (only header or empty)
                        {
                            return 0;
                        }

                        int totalRows = rows - 1; // Exclude header
                        int processedCount = 0;

                        // Report initial progress
                        progress?.Report((0, totalRows));

                        for (int i = 2; i <= rows; i++) // Start from row 2, skip header
                        {
                            try
                            {
                                var crimeCase = new Cases()
                                {
                                    InventoryNum = worksheet.Cells[i, 2].Value?.ToString() ?? "",
                                    InventoryYear = worksheet.Cells[i, 3].Value?.ToString() ?? "",
                                    CaseNum = worksheet.Cells[i, 4].Value?.ToString() ?? "",
                                    CaseYear = worksheet.Cells[i, 5].Value?.ToString() ?? "",
                                    TotalNumber = worksheet.Cells[i, 6].Value?.ToString() ?? "",      // الرقم الكلي
                                    TotalNumberYear = worksheet.Cells[i, 7].Value?.ToString() ?? "",  // السنة
                                    Name = worksheet.Cells[i, 8].Value?.ToString() ?? "",             // المحكوم عليه
                                    Address = worksheet.Cells[i, 9].Value?.ToString() ?? "",          // العنوان
                                    CaseDescision = worksheet.Cells[i, 10].Value?.ToString() ?? "",   // بيان العقوبة
                                    DateDescision = worksheet.Cells[i, 11].Value?.ToString() ?? "",   // تاريخ الحكم
                                    Charge = worksheet.Cells[i, 12].Value?.ToString() ?? "",          // التهمة
                                    X13 = worksheet.Cells[i, 13].Value?.ToString() ?? "",             // السداد
                                    PaymentDate = worksheet.Cells[i, 14].Value?.ToString() ?? "",     // تاريخ السداد
                                    SessionDate = worksheet.Cells[i, 15].Value?.ToString() ?? "",     // تاريخ الجلسة
                                    Actions = worksheet.Cells[i, 16].Value?.ToString() ?? "",         // التصرفات
                                    Type = worksheet.Cells[i, 17].Value?.ToString() ?? "",            // النوع
                                    File = new CasesFiles(),
                                    IsActive = true,
                                    MotherName = "" // ما فيش عمود ظاهر لاسم الأم
                                };

                                if (string.IsNullOrWhiteSpace(crimeCase.CaseNum) && string.IsNullOrWhiteSpace(crimeCase.Name))
                                    continue;

                                list.Add(crimeCase);
                                processedCount++;

                                // Save in batches of 100 and report progress
                                if (list.Count >= 100)
                                {
                                    await context.Cases.AddRangeAsync(list);
                                    await context.SaveChangesAsync();
                                    list.Clear();

                                    // Report progress after saving batch
                                    progress?.Report((processedCount, totalRows));
                                }
                            }
                            catch (Exception ex)
                            {
                                // Log error for this row but continue processing
                                Console.WriteLine($"Error processing row {i}: {ex.Message}");
                            }
                        }

                        // Save remaining items
                        if (list.Any())
                        {
                            await context.Cases.AddRangeAsync(list);
                            await context.SaveChangesAsync();
                        }

                        // Report final progress
                        progress?.Report((processedCount, totalRows));

                        return processedCount;
                    }
                }
            });
        }

        #endregion
    }
}