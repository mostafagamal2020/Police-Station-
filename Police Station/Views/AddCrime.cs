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
            Addresstxt.Text = "";
            ChargeTxt.Text = "";
            NameTxt.Text = "";
            SSNText.Text = "";
            DescisionTxt.Text = "";
            Type.SelectedIndex = -1;
            AppellantNum.Text = "";
            InventoryNum.Text = "";
            CaseNum.Text = "";
            FilesTxt.Text = "";
            currFile = "";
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


                    //if(SSNText.Text.Length != 14)
                    //{
                    //    MessageBox.Show("يجب ان يكون رقم البطاقة مكون من 14 رقم", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //    return;
                    //}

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
                        AppellantNum = AppellantNum.Text,
                        InventoryNum = InventoryNum.Text,
                        CaseNum = CaseNum.Text,
                        IsActive = true,
                        File = new CasesFiles()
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
                        HandleLogs.AddLogs(Authority.User.UserName, 0, NewCase.Name, NewCase.Type);
                    /*  LocalDatabase local = new LocalDatabase();
                      var httpClient = new HttpClient();
                      var syncData = new SyncDatabases(local, context, httpClient);
                      syncData.OnDataChanged();*/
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
                //string ssn = SSNText.Text.Trim();

                //// Check if SSN is exactly 14 digits
                //if (ssn.Length != 14 || !ssn.All(char.IsDigit))
                //{
                //    MessageBox.Show("الرقم القومي يجب أن يحتوي على 14 رقمًا فقط.", "تحقق من الرقم", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //    SSNText.Focus();
                //    e.SuppressKeyPress = true;
                //    return; // Don't move focus
                //}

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
                    if (new FileInfo(openFileDialog.FileName).Length <= 1000 * 1024 * 1024) // 10 MB limit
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


    }
}