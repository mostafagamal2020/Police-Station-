using Guna.UI2.WinForms;
using Police_Station.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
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
        private void guna2Button2_Click(object sender, EventArgs e)
        {
            var btn = (Guna2Button)sender;
            showData1.LoadPage(btn.Text);
            ChangeColors(btn);
            showData1.BringToFront();

            if (Authority.IsAdmin() == false)
                try
                {
                    HandleLogs.AddLogs(Authority.User.UserName, 4, btn.Text);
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


        private void ChangeColors(Guna2Button button)
        {
            var list = tableLayoutPanel1.Controls;
            foreach (Guna2Button item in list)
            {
                if (item == button)
                {
                    item.ForeColor = Color.Black;
                    item.FillColor = Color.White;

                }
                else
                {
                    item.ForeColor = Color.White;
                    item.FillColor = Color.Black;
                }
            }
        }

        private void AddCrimeBtn_Click(object sender, EventArgs e)
        {
            var btn = (Guna2Button)sender;
            addCrime1.BringToFront();
            ChangeColors(btn);
        }

        private void Searchtxt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                showData1.Search(Searchtxt.Text);
                showData1.BringToFront();
            }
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
                    HandleLogs.AddLogs(Authority.User.UserName, 7);
                Authority.User = null;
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
                Searchtxt.PlaceholderText = "كلمة البحث";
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
    }
}
