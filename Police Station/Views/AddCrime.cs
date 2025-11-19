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
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Police_Station.Views
{
    public partial class AddCrime : UserControl
    {
        public string currFile;
        public AddCrime()
        {
            InitializeComponent();
            InitializeDateTimePickers();
        }

        private void InitializeDateTimePickers()
        {
            //// Set default values for date pickers
            //JudgmentDatePicker.Value = DateTime.Now;
            //PaymentDatePicker.Value = DateTime.Now;

            //// Make date pickers optional by setting ShowCheckBox to true if available
            //// JudgmentDatePicker.ShowCheckBox = true;
            //// PaymentDatePicker.ShowCheckBox = true;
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

        private void ClearData_Click(object sender, EventArgs e)
        {
            // تفريغ جميع الحقول
            Type.SelectedIndex = -1;
            InventoryNum.Text = "";
            InventoryYear.Text = "";
            CaseNum.Text = "";
            CaseYear.Text = "";
            MotherName.Text = "";
            NameTxt.Text = "";
            SSNText.Text = "";
            Addresstxt.Text = "";
            ChargeTxt.Text = "";
            DescisionTxt.Text = "";
            FilesTxt.Text = "";

            // الحقول الجديدة
            PaymentDate.Text = "";
            TotalNumber.Text = "";
            TotalNumberYear.Text = "";
            SessionDate.Text = "";
            Actions.Text = "";
            DateDescision.Text = "";
            X13.Text = "";

            // إعادة التركيز على أول حقل
            Type.Focus();
        }

        private void SaveData_Click(object sender, EventArgs e)
        {
            try
            {
                if (Authority.CanAdd())
                {
                    if (Type.SelectedIndex == -1)
                    {
                        MessageBox.Show("يجب ان تختار التصنيف", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var context = new AppDbContext();
                    CasesFiles files = SaveFileToDatabase(currFile);

                    Cases NewCase = new Cases()
                    {
                        Address = Addresstxt.Text,
                        Charge = ChargeTxt.Text,
                        Name = NameTxt.Text,
                        CaseDescision = DescisionTxt.Text,
                        Type = Type.Text,
                        SSN = SSNText.Text,
                        MotherName = MotherName.Text,
                        InventoryNum = InventoryNum.Text,
                        InventoryYear = InventoryYear.Text,
                        CaseNum = CaseNum.Text,
                        CaseYear = CaseYear.Text,
                        IsActive = true,
                        File = new CasesFiles(),

                        // New fields - you may need to add these properties to your Cases model
                        DateDescision = DateDescision.Text,
                        PaymentDate = PaymentDate.Text,
                        TotalNumberYear = TotalNumberYear.Text,
                        TotalNumber = TotalNumber.Text,
                        Actions = Actions.Text,
                        SessionDate = SessionDate.Text,
                        X13 = X13.Text
                    };

                    if (files != null)
                    {
                        context.CasesFiles.Add(files);
                        NewCase.File = files;
                    }

                    context.Cases.Add(NewCase);
                    context.SaveChanges();
                    MessageBox.Show("تم الحفظ بنجاح", "نجحت", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearData_Click(null, null);

                    if (Authority.IsAdmin() == false)
                        HandleLogs.AddLogs(Authority.User.Name, 0, NewCase.Name, NewCase.Type);
                }
                else
                {
                    MessageBox.Show("لا يمكنك الاضافة الرجاء طلب الصلاحية من الظابط المختص", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void InventoryNum_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Suppress beep and move to next control
                e.SuppressKeyPress = true;
                this.SelectNextControl((Control)sender, true, true, true, true);
            }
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
            using (var context = new AppDbContext())
            {
                var fileEntity = new CasesFiles
                {
                    FileName = Path.GetFileName(filePath),
                    FileContent = File.ReadAllBytes(filePath)
                };
                return fileEntity;
            }
        }

        private void Type_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Handle type selection change if needed
        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {
            // Handle table layout paint event if needed
        }

        private void label2_Click(object sender, EventArgs e)
        {
            // Handle label click if needed
        }

        // Additional event handlers for new controls can be added here
        private void JudgmentDatePicker_ValueChanged(object sender, EventArgs e)
        {
            // Handle judgment date change if needed
        }

        private void PaymentDatePicker_ValueChanged(object sender, EventArgs e)
        {
            // Handle payment date change if needed
        }
    }
}