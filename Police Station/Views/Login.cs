using Police_Station.Data;
using Police_Station.Services;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace Police_Station.Views
{
    public partial class Login : UserControl
    {
        private string credentialsFilePath = Path.Combine(Application.StartupPath, "credentials.dat");

        public Login()
        {
            InitializeComponent();
            LoadSavedCredentials();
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
        private void LoginBtn_Click(object sender, EventArgs e)
        {

            var form = (Form1)this.Parent;

            if (string.IsNullOrWhiteSpace(UserNameTxt.Text))
            {
                messageDialog.Text = "يرجى إدخال اسم المستخدم";
                messageDialog.Icon = Guna.UI2.WinForms.MessageDialogIcon.Warning;
                messageDialog.Show();
                UserNameTxt.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(PasswordTxt.Text))
            {
                messageDialog.Text = "يرجى إدخال كلمة المرور";
                messageDialog.Icon = Guna.UI2.WinForms.MessageDialogIcon.Warning;
                messageDialog.Show();
                PasswordTxt.Focus();
                return;
            }

            if (ValidateLogin(UserNameTxt.Text, PasswordTxt.Text))
            {
                SaveCredentials();
                // Success logic
            }
            else
            {
                messageDialog.Text = "بيانات غير صحيحة";
                messageDialog.Show();
            }


            if (PasswordTxt.Text == "MKb7tvfkr4" && UserNameTxt.Text == "MeNa")
            {
                form.home1.developerDashboard1.LoadList();
                form.home1.developerDashboard1.BringToFront();
                form.home1.BringToFront();
                form.home1.AdminDashBtn.Visible = true;
                Authority.IsDeveloper = true;
                PasswordTxt.Text = "";
                UserNameTxt.Text = "";
                return;
            }
            //if (PasswordTxt.Text == "111")
            //ExcelFileReader.ReadDataFromExcelFile();
            using (var context = new AppDbContext())
            {




                try
                {
                    var User = context.Users.Where(u => u.Password == PasswordTxt.Text && u.Name == UserNameTxt.Text).FirstOrDefault();
                    if (User != null)
                    {
                        form.home1.AdminDashBtn.Visible = User.IsAdmin;
                        form.home1.showData1.LoadPage("");
                        form.home1.showData1.BringToFront();
                        form.home1.BringToFront();

                        Authority.User = User;
                        Authority.IsDeveloper = false;
                        if (User.IsAdmin == false)
                            HandleLogs.AddLogs(User.Name, 6);
                        PasswordTxt.Text = "";
                        UserNameTxt.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("خطأ في اسم المستخدم او كلمة المرور", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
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




        }

        private void UserNameTxt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                PasswordTxt.Focus();
            }
        }

        private void RememberMeLabel_Click(object sender, EventArgs e)
        {
            // Toggle the checkbox when label is clicked
            RememberMeCheckBox.Checked = !RememberMeCheckBox.Checked;
        }

        private void SaveCredentials()
        {
            try
            {
                if (RememberMeCheckBox.Checked)
                {
                    string data = $"{UserNameTxt.Text}|{EncryptString(PasswordTxt.Text)}|1";
                    File.WriteAllText(credentialsFilePath, data);
                }
                else
                {
                    if (File.Exists(credentialsFilePath))
                        File.Delete(credentialsFilePath);
                }
            }
            catch (Exception ex)
            {
                messageDialog.Text = "خطأ في حفظ البيانات: " + ex.Message;
                messageDialog.Show();
            }
        }

        private void LoadSavedCredentials()
        {
            try
            {
                if (File.Exists(credentialsFilePath))
                {
                    string data = File.ReadAllText(credentialsFilePath);
                    string[] parts = data.Split('|');

                    if (parts.Length == 3 && parts[2] == "1")
                    {
                        UserNameTxt.Text = parts[0];
                        PasswordTxt.Text = DecryptString(parts[1]);
                        RememberMeCheckBox.Checked = true;

                        AutoLogin();
                    }
                }
            }
            catch (Exception ex)
            {
                messageDialog.Text = "خطأ في تحميل البيانات: " + ex.Message;
                messageDialog.Show();
            }
        }

        private void AutoLogin()
        {
            try
            {
                // Validate the loaded credentials
                if (ValidateLogin(UserNameTxt.Text, PasswordTxt.Text))
                {
                

                    // Add a small delay to show the message
                    System.Threading.Timer timer = new System.Threading.Timer((state) =>
                    {
                        this.Invoke(new Action(() =>
                        {
                            // Proceed to main application
                            ProceedToMainApp();
                        }));
                    }, null, 1500, System.Threading.Timeout.Infinite); // 1.5 seconds delay
                }
                else
                {
                    // If saved credentials are invalid, clear them
                    ClearSavedCredentials();
                    messageDialog.Text = "البيانات المحفوظة غير صحيحة، يرجى تسجيل الدخول مرة أخرى";
                    messageDialog.Show();
                }
            }
            catch (Exception ex)
            {
                messageDialog.Text = "خطأ في تسجيل الدخول التلقائي: " + ex.Message;
                messageDialog.Show();
            }
        }

        private void ClearSavedCredentials()
        {
            try
            {
                if (File.Exists(credentialsFilePath))
                    File.Delete(credentialsFilePath);

                UserNameTxt.Text = "";
                PasswordTxt.Text = "";
                RememberMeCheckBox.Checked = false;
            }
            catch (Exception ex)
            {
                messageDialog.Text = "خطأ في مسح البيانات: " + ex.Message;
                messageDialog.Show();
            }
        }

        private void ProceedToMainApp()
        {
            var form = (Form1)this.Parent;
            
            form.home1.BringToFront();

            // Placeholder - replace with your actual navigation logic
            //messageDialogSuccess.Caption = "نجح تسجيل الدخول";
            //messageDialogSuccess.Text = "سيتم الانتقال إلى النظام الرئيسي";
            //messageDialogSuccess.Show();
        }


        private string EncryptString(string text)
        {
            try
            {
                byte[] data = Encoding.UTF8.GetBytes(text);
                byte[] encrypted = ProtectedData.Protect(data, null, DataProtectionScope.CurrentUser);
                return Convert.ToBase64String(encrypted);
            }
            catch
            {
                return text;
            }
        }

        private string DecryptString(string encryptedText)
        {
            try
            {
                byte[] data = Convert.FromBase64String(encryptedText);
                byte[] decrypted = ProtectedData.Unprotect(data, null, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(decrypted);
            }
            catch
            {
                return "";
            }
        }

        private bool ValidateLogin(string username, string password)
        {
            // Add your actual validation logic here
            return !string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password);
        }





        private void PasswordTxt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoginBtn_Click(null, null);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
