using iTextSharp.text.pdf;
using Microsoft.EntityFrameworkCore;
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
    public partial class EditCrime : UserControl
    {
        public int CrimeId { get; set; }
        public string CrimeName { get; set; }
        public string CrimeSSN { get; set; }
        public string CrimeAddress { get; set; } = "";
        public string CrimeType { get; set; } = "";
        public string currFile { get; set; }


        private string currentSearchType { get; set; }
        public EditCrime()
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
        public void LoadData(Cases EditCase , string searchTypeFilter)
        {
            CrimeSSN = EditCase.SSN;
            CrimeName = EditCase.Name;
            CrimeAddress = EditCase.Address;
            CrimeId = EditCase.Id;
            Addresstxt.Text = EditCase.Address;
            ChargeTxt.Text = EditCase.Charge;
            NameTxt.Text = EditCase.Name;
            DescisionTxt.Text = EditCase.CaseDescision;
            Type.Text = EditCase.Type;
            SSNText.Text = EditCase.SSN;
            MotherName.Text = EditCase.MotherName;
            InventoryNum.Text = EditCase.InventoryNum;
            CaseNum.Text = EditCase.CaseNum;
            CaseYear.Text = EditCase.CaseYear;
            InventoryYear.Text = EditCase.InventoryYear;
            DateDecision.Text = EditCase.DateDescision;
            SessionDate.Text = EditCase.SessionDate;
            PaymentDate.Text = EditCase.PaymentDate;
            TotalNumber.Text = EditCase.TotalNumber;
            TotalNumberYear.Text = EditCase.TotalNumberYear;
            Actions.Text = EditCase.Actions;
            X13.Text = EditCase.X13;
            //LoadTable(EditCase.SSN, EditCase.Name, "");
            this.currentSearchType = searchTypeFilter;
            LoadTable(EditCase.SSN, EditCase.Name, searchTypeFilter, true);
            try
            {
                using (var context = new AppDbContext())
                {
                    if (EditCase.FileId != 0)
                    {
                        var file = context.CasesFiles.FirstOrDefault(c => c.CasesFilesId == EditCase.FileId);
                        FilesTxt.Text = "\"" + (file?.FileName ?? "") + "\"";
                    }
                }
                if (Authority.IsAdmin() == false)
                    HandleLogs.AddLogs(Authority.User.Name, 8, EditCase.Name, EditCase.Type);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("البرنامج غير قادر علي الاتصال بقاعدة البيانات\nراجع اتصالك بالشبكة أولا", "خطأ في الاتصال بقاعدة البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        bool isReloadingSections = false; 

        public async void LoadTable(string SSN, string Name, string Cat, bool reloadSections = false)
        {
            using (var context = new AppDbContext())
            {
                IQueryable<Cases> query = context.Cases.Where(x => x.IsActive);

                if (!string.IsNullOrEmpty(Name))
                    query = query.Where(c => c.Name == Name);

                if (!string.IsNullOrEmpty(SSN) && SSN != "0")
                    query = query.Where(c => c.SSN == SSN);

                var allCasesList = await query.ToListAsync();

                // تحميل الليست فقط لو المطلوب
                if (reloadSections)
                {
                    isReloadingSections = true; // 🔒 قفل التفاعل المؤقت
                    sectionLists.Items.Clear();
                    sectionLists.Items.Add("عرض الكل");

                    var sections = allCasesList
                        .Select(c => c.Type)
                        .Distinct()
                        .Where(t => !string.IsNullOrEmpty(t))
                        .ToArray();

                    sectionLists.Items.AddRange(sections);
                    sectionLists.SelectedIndex = 0;
                    isReloadingSections = false; // 🔓 فتح التفاعل
                }

                // فلترة القضايا حسب النوع
                List<Cases> filteredCasesList = allCasesList;
                if (!string.IsNullOrEmpty(Cat) && Cat != "عرض الكل")
                {
                    filteredCasesList = filteredCasesList.Where(c => c.Type == Cat).ToList();
                }

                // عرض القضايا
                data.Rows.Clear();
                data.RowCount = filteredCasesList.Count > 0 ? filteredCasesList.Count : 1;

                int i = 0;
                foreach (var x in filteredCasesList)
                {
                    var row = data.Rows[i].Cells;

                    row[0].Value = x.Id;                // Id (مخفي)
                    row[1].Value = x.InventoryNum;      // الحصر
                    row[2].Value = x.InventoryYear;      // الحصر
                    row[3].Value = x.CaseNum;           // المستأنف
                    row[4].Value = x.CaseYear;          // القضية (أو ممكن دمج السنة مع الرقم)
                    row[5].Value = x.Name;              // الاسم
                    row[6].Value = x.SSN;               // الرقم القومي
                    row[7].Value = x.CaseDescision;     // الحكم
                    row[8].Value = x.Charge;            // التهمة
                    row[9].Value = x.Type;              // التصنيف
                    row[10].Value = x.TotalNumber;       // الرقم الكلي
                    row[11].Value = x.TotalNumberYear;       // الرقم الكلي

                    if (!string.IsNullOrEmpty(x.Address))
                        CrimeAddress = x.Address;

                    i++;
                }

            }
        }



        private void InventoryNum_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Suppress the beep sound when Enter is pressed
                e.SuppressKeyPress = true;

                // Move to the next control in the tab order
                this.SelectNextControl((Control)sender, true, true, true, true);
            }
        }

        private void SaveData_Click(object sender, EventArgs e)
        {
            try
            {
                if (Authority.CanEdit())
                {
                    if (Type.SelectedIndex == -1)
                    {
                        MessageBox.Show("يجب ان تختار التصنيف", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    using (var context = new AppDbContext())
                    {
                        // Retrieve the existing case
                        var oldCase = context.Cases.Include(c => c.File).FirstOrDefault(c => c.Id == CrimeId);
                        if (oldCase == null)
                        {
                            MessageBox.Show("القضية غير موجودة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // Save the file to the database if a file is selected
                        CasesFiles files = SaveFileToDatabase(currFile);
                        if (files != null)
                        {
                            if (oldCase.File == null)
                            {
                                // No existing file; add the new file
                                oldCase.File = files;
                                context.CasesFiles.Add(files);
                            }
                            else
                            {
                                // Update the existing file
                                oldCase.File.FileName = files.FileName;
                                oldCase.File.FileContent = files.FileContent;
                            }
                        }

                        // Update the case details
                        oldCase.Address = Addresstxt.Text;
                        oldCase.Charge = ChargeTxt.Text;
                        oldCase.Name = NameTxt.Text;
                        oldCase.CaseDescision = DescisionTxt.Text;
                        oldCase.Type = Type.Text;
                        oldCase.SSN = SSNText.Text;
                        oldCase.MotherName = MotherName.Text;
                        oldCase.InventoryNum = InventoryNum.Text;
                        oldCase.CaseNum = CaseNum.Text;
                        oldCase.CaseYear = CaseYear.Text;
                        oldCase.InventoryYear = InventoryYear.Text;
                        oldCase.DateDescision = DateDecision.Text;
                        oldCase.SessionDate = SessionDate.Text;
                        oldCase.PaymentDate = PaymentDate.Text;
                        oldCase.TotalNumber = TotalNumber.Text;
                        oldCase.TotalNumberYear = TotalNumberYear.Text;
                        oldCase.Actions = Actions.Text;
                        oldCase.X13 = X13.Text;

                        context.SaveChanges();
                        MessageBox.Show("تم تعديل البيانات بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        BackToShowData();
                        if (Authority.IsAdmin() == false)
                            HandleLogs.AddLogs(Authority.User.Name, 2, oldCase.Name, oldCase.Type);

                    }
                }
                else
                {
                    MessageBox.Show("لا يمكنك التعديل علي البيانات \nيجب ان تتطلب الصلاحية من الظابط المختص", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("البرنامج غير قادر علي الاتصال بقاعدة البيانات\nراجع اتصالك بالشبكة أولا", "خطأ في الاتصال بقاعدة البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearData_Click(object sender, EventArgs e)
        {
            try
            {


                if (Authority.CanDelete())
                {
                    var context = new AppDbContext();
                    var DeletedCase = context.Cases.Where(c => c.Id == CrimeId).FirstOrDefault();
                    DeletedCase.IsActive = false;
                    context.SaveChanges();
                    MessageBox.Show("تم مسح البيانات بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    BackToShowData();
                    if (Authority.IsAdmin() == false)
                        HandleLogs.AddLogs(Authority.User.Name, 1, DeletedCase.Name, DeletedCase.Type);

                }
                else
                {
                    MessageBox.Show("لا يمكنك مسح البيانات \nيجب ان تتطلب الصلاحية من الظابط المختص", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("البرنامج غير قادر علي الاتصال بقاعدة البيانات\nراجع اتصالك بالشبكة أولا", "خطأ في الاتصال بقاعدة البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BackToShowData()
        {
            var home = (Home)this.Parent.Parent;

            home.showData1.BringToFront();
            home.showData1.ReloadData();
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "All files (*.*)|*.*";
                openFileDialog.Title = "اختر الملف *";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    if (new FileInfo(openFileDialog.FileName).Length <= 1000 * 1024 * 1024) // 1000 MB limit
                    {
                        currFile = openFileDialog.FileName;
                        FilesTxt.Text = "\"" + Path.GetFileName(currFile) + "\"";
                    }
                    else
                    {
                        MessageBox.Show("حجم الملف أكبر من 1000 ميجا بايت", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private CasesFiles SaveFileToDatabase(string filePath)
        {
            if (filePath == "" || filePath == null)
            {
                return null;
            }

            var fileEntity = new CasesFiles
            {
                FileName = Path.GetFileName(filePath),
                FileContent = File.ReadAllBytes(filePath)
            };
            return fileEntity;

        }

        private void PrintBtn_Click(object sender, EventArgs e)
        {
            try
            {
                // Show loading state
                PrintBtn.Enabled = false;
                PrintBtn.Text = "جاري التحميل...";
                this.Cursor = Cursors.WaitCursor;

                using (var context = new AppDbContext())
                {
                    
                    var query = context.Cases.Where(c => c.IsActive);

                    if(!string.IsNullOrEmpty(CrimeName))
                        query = query.Where(c => c.Name == CrimeName);
                    //if (!string.IsNullOrEmpty(CrimeSSN) && CrimeSSN != "0")
                    //{
                    //    query = query.Where(c => c.SSN == CrimeSSN);
                    //}

                    if (string.IsNullOrEmpty(CrimeName) && (string.IsNullOrEmpty(CrimeSSN) || CrimeSSN == "0"))
                    {
                        MessageBox.Show("يجب تحديد اسم المجرم أو الرقم القومي", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Apply crime type filter only if not "عرض الكل"
                    if (!string.IsNullOrEmpty(CrimeType) && CrimeType != "عرض الكل")
                    {
                        query = query.Where(c => c.Type == CrimeType);
                    }


                    var list = query.ToList();

                    // Check if any data found
                    if (list.Count == 0)
                    {
                        MessageBox.Show("لا توجد بيانات مطابقة للمعايير المحددة", "لا توجد بيانات", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // Debug: Show what data was found
                    var result = MessageBox.Show($"تم العثور على {list.Count} سجل للطباعة", "تأكيد البيانات", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.No)
                    {
                        MessageBox.Show("تم إلغاء الطباعة", "إلغاء", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // Prepare table data
                    // Prepare table data
                    var list2 = list.Select(x => new List<string>
                    {
                        // الحصر / السنة
                        (!string.IsNullOrEmpty(x.InventoryNum) && !string.IsNullOrEmpty(x.InventoryYear))
                            ? $"{x.InventoryNum}/{x.InventoryYear}"
                            : (!string.IsNullOrEmpty(x.InventoryNum) ? x.InventoryNum : "") +
                              (!string.IsNullOrEmpty(x.InventoryYear) ? (!string.IsNullOrEmpty(x.InventoryNum) ? "/" : "") + x.InventoryYear : ""),

                        // القضية / السنة
                        (!string.IsNullOrEmpty(x.CaseNum) && !string.IsNullOrEmpty(x.CaseYear))
                            ? $"{x.CaseNum}/{x.CaseYear}"
                            : (!string.IsNullOrEmpty(x.CaseNum) ? x.CaseNum : "") +
                              (!string.IsNullOrEmpty(x.CaseYear) ? (!string.IsNullOrEmpty(x.CaseNum) ? "/" : "") + x.CaseYear : ""),

                        // الرقم الكلي / السنة
                        (!string.IsNullOrEmpty(x.TotalNumber) && !string.IsNullOrEmpty(x.TotalNumberYear))
                            ? $"{x.TotalNumber}/{x.TotalNumberYear}"
                            : (!string.IsNullOrEmpty(x.TotalNumber) ? x.TotalNumber : "") +
                              (!string.IsNullOrEmpty(x.TotalNumberYear) ? (!string.IsNullOrEmpty(x.TotalNumber) ? "/" : "") + x.TotalNumberYear : ""),

                        // الحكم
                        x.CaseDescision ?? "",

                        // التهمة
                        x.Charge ?? ""
                    }).ToList();

                    // Signature table data
                    List<List<string>> secondTableData = new List<List<string>>
                            {
                                new List<string> { "بلوكامين التنفيذ", "ضابط تنفيذ الاحكام", "رئيس وحدة المباحث", "مأمور مركز شرطة ديروط" },
                                new List<string> { "/اش", "/رائد", "/رائد", "/عميد" },
                                new List<string> { Authority.User.UserName ?? "", "احمد حجازي", "محمود مرسي", "شريف السرس" }
                            };

                    // Determine target text
                    string target = CrimeType != null && CrimeType.Contains("مستأنف") ?
                        "السيد المستشار مدير نيابة/  ديروط" :
                        "السيد المستشار مدير نيابة/ ديروط";

                    // Print logic
                    if (list2.Count <= 15)
                    {
                        // Single document
                        PrintBtn.Text = "جاري الطباعة...";
                        PdfPrint.GenerateAndPrintCriminalReportWord(
                            CrimeName ?? "",
                            CrimeSSN ?? "",
                            CrimeAddress ?? "",
                            target,
                            list2,
                            secondTableData,
                            1
                        );
                        MessageBox.Show("تم الانتهاء من الطباعة", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        // Multiple documents - batch processing
                        int totalBatches = (int)Math.Ceiling((double)list2.Count / 15);

                        for (int i = 0; i < list2.Count; i += 15)
                        {
                            int batchNumber = (i / 15) + 1;
                            PrintBtn.Text = $"طباعة {batchNumber} من {totalBatches}";

                            var batch = list2.Skip(i).Take(15).ToList();

                            // FIXED: Correct index calculation for sequential numbering
                            int startingIndex = i + 1;

                            PdfPrint.GenerateAndPrintCriminalReportWord(
                                CrimeName ?? "",
                                CrimeSSN ?? "",
                                CrimeAddress ?? "",
                                target,
                                batch,
                                secondTableData,
                                startingIndex
                            );

                            // Small delay between prints to prevent COM issues
                            if (i + 15 < list2.Count)
                            {
                                System.Threading.Thread.Sleep(1000);
                            }
                        }

                        MessageBox.Show($"تم الانتهاء من طباعة {totalBatches} صفحة", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                // Log the action
                HandleLogs.AddLogs(Authority.User.Name, 9, CrimeName);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في عملية الطباعة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Reset UI state
                PrintBtn.Enabled = true;
                PrintBtn.Text = "طباعة";
                this.Cursor = Cursors.Default;
            }
        }

        private void data_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                using (var context = new AppDbContext())
                {
                    var Id = int.Parse(data.Rows[e.RowIndex].Cells[0].Value.ToString());
                    var EditCase = new AppDbContext().Cases.Where(x => x.Id == Id).FirstOrDefault();
                    LoadData(EditCase, this.currentSearchType);
                }
            }
        }

        private void sectionLists_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isReloadingSections) return; 
            CrimeType = sectionLists.Text;
            LoadTable(CrimeSSN, CrimeName, CrimeType, false);
        }


        private void Type_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void data_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void data_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            grid.Rows[e.RowIndex].Cells["ColumnCounter"].Value = rowIdx;
        }

    }
}