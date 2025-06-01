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
        public void LoadData(Cases EditCase)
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
            AppellantNum.Text = EditCase.AppellantNum;
            InventoryNum.Text = EditCase.InventoryNum;
            CaseNum.Text = EditCase.CaseNum;
            LoadTable(EditCase.SSN, EditCase.Name, "");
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
                    HandleLogs.AddLogs(Authority.User.UserName, 8, EditCase.Name, EditCase.Type);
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
        public void LoadTable(string SSN, string Name, string Cat)
        {
            using (var context = new AppDbContext())
            {
                var list = context.Cases.Where(c => c.IsActive == true && ((!string.IsNullOrEmpty(c.Name) && c.Name == Name) || (!string.IsNullOrEmpty(c.SSN) && c.SSN == SSN))).ToList();
                var sections = list.Select(c => c.Type).Distinct().ToArray();
                sectionLists.Items.Clear();
                sectionLists.Items.AddRange(sections);
                if (Cat != "") list = list.Where(c => c.Type == Cat).ToList();
                data.Rows.Clear();
                int i = 0;
                data.RowCount = list.Count > 0 ? list.Count : 1;
                foreach (var x in list)
                {
                    var row = data.Rows[i].Cells;
                    row[0].Value = x.Id;
                    row[1].Value = x.InventoryNum;
                    row[2].Value = x.AppellantNum;
                    row[3].Value = x.CaseNum;
                    row[4].Value = x.Name;
                    row[5].Value = x.SSN;
                    row[6].Value = x.CaseDescision;
                    row[7].Value = x.Charge;
                    row[8].Value = x.Type;
                    if (!string.IsNullOrEmpty(CrimeAddress) && string.IsNullOrEmpty(x.Address)) CrimeAddress = x.Address;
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
                        oldCase.AppellantNum = AppellantNum.Text;
                        oldCase.InventoryNum = InventoryNum.Text;
                        oldCase.CaseNum = CaseNum.Text;

                        context.SaveChanges();
                        MessageBox.Show("تم تعديل البيانات بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        BackToShowData();
                        if (Authority.IsAdmin() == false)
                            HandleLogs.AddLogs(Authority.User.UserName, 2, oldCase.Name, oldCase.Type);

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
                        HandleLogs.AddLogs(Authority.User.UserName, 1, DeletedCase.Name, DeletedCase.Type);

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
            using (var context = new AppDbContext())
            {
                var list = context.Cases.Where(c => c.IsActive == true && ((!string.IsNullOrEmpty(c.Name) && c.Name == CrimeName) || (!string.IsNullOrEmpty(c.SSN) && c.SSN == CrimeSSN))).ToList();
                if (CrimeType != "") list = list.Where(c => c.Type == CrimeType).ToList();

                var list2 = list.Select(x => new List<string> { x.InventoryNum, x.CaseNum, x.CaseDescision, x.Charge }).ToList();
                List<List<string>> secondTableData = new List<List<string>>
                      {
                        new List<string> { "بلوكامين التنفيذ", "رئيس وحدة المباحث", "مأمور مركز شرطة الفتح" },
                        new List<string> { $"أش/  {Authority.User.UserName}", "/رائد", "/عميد" }
                      };


                for (int i = 0; i < list.Count; i += 15)
                {
                    var x = list2.Skip(i).Take(15).ToList();
                    PdfPrint.GenerateAndPrintCriminalReportWord(
                        CrimeName,
                        CrimeSSN,
                         CrimeAddress, CrimeType.Contains("مستأنف") ? "السيد المستشار رئيس نيابة/ جنوب أسيوط" : "السيد المستشار رئيس نيابة/ ثاني أسيوط"

                         ,
                        x,
                         secondTableData, i + 1
                    );
                }

            }
            HandleLogs.AddLogs(Authority.User.UserName, 9, CrimeName);
        }

        private void data_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                using (var context = new AppDbContext())
                {
                    var Id = int.Parse(data.Rows[e.RowIndex].Cells[0].Value.ToString());
                    var EditCase = new AppDbContext().Cases.Where(x => x.Id == Id).FirstOrDefault();
                    LoadData(EditCase);
                }
            }
        }

        private void sectionLists_SelectedIndexChanged(object sender, EventArgs e)
        {
            CrimeType = sectionLists.Text;
            LoadTable(CrimeSSN, CrimeName, CrimeType);
        }
    }
}