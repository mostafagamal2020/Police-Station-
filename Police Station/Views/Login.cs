using Guna.UI2.WinForms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Police_Station.Data;
using Police_Station.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Police_Station.Views
{
    public partial class Login : UserControl
    {
        public Login()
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
            //    if (PasswordTxt.Text == "")
            //      ExcelFileReader.ReadDataFromExcelFile();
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
                            HandleLogs.AddLogs(User.UserName, 6);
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
