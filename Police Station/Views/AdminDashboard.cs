using Police_Station.Data;
using Police_Station.Models;
using Police_Station.Services;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace Police_Station.Views
{
    public partial class AdminDashboard : UserControl
    {
        public AdminDashboard()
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
        public void LoadList()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var users = context.Users.Where(c => c.IsAdmin == false).Select(c => c.Name).ToArray();
                    usersList.Items.Clear();
                    usersList.Items.AddRange(users);
                    users.Prepend("");
                    string[] agents = { " " };
                    agents = agents.Concat(users).ToArray();
                    AgentLists.Items.Clear();
                    AgentLists.Items.AddRange(agents);
                    Clear();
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

        private void usersList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (usersList.SelectedIndex == -1)
            {
                ClearData.Text = "تفريغ البيانات";
                SaveData.Text = "أضافة مستخدم";
            }
            else
            {
                try
                {
                    using (var context = new AppDbContext())
                    {
                        var user = context.Users.FirstOrDefault(c => c.Name == usersList.Text);
                        userName.Text = user.UserName;
                        NameTxt.Text = user.Name ?? "";
                        userPassword.Text = user.Password;
                        CanAdd.Checked = user.CanAdd;
                        CanEdit.Checked = user.CanEdit;
                        CanDelete.Checked = user.CanDelete;
                        ClearData.Text = "مسح المستخدم";
                        SaveData.Text = "تعديل البيانات";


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

        private void ClearData_Click(object sender, EventArgs e)
        {
            if (ClearData.Text == "تفريغ البيانات")
            {
                Clear();
            }
            else
            {
                try
                {
                    if (Authority.IsAdmin())
                    {
                        var msg = MessageBox.Show("هل أنت متأكد", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (msg == DialogResult.Yes)
                        {
                            using (var context = new AppDbContext())
                            {
                                var user = context.Users.FirstOrDefault(u => u.Name == usersList.Text);
                                context.Users.Remove(user);
                                context.SaveChanges();
                                MessageBox.Show("تم مسح المستخدم بنجاح", "معلومه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                Clear();
                                LoadList();




                            }
                        }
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
        private void Clear()
        {
            usersList.SelectedIndex = -1;
            userName.Text = "";
            NameTxt.Text = "";
            userPassword.Text = "";
            CanAdd.Checked = false;
            CanEdit.Checked = false;
            CanDelete.Checked = false;
            ClearData.Text = "تفريغ البيانات";
            SaveData.Text = "اضافة مستخدم";
        }

        private void SaveData_Click(object sender, EventArgs e)
        {
            try
            {
                if (Authority.IsAdmin())
                {
                    if (SaveData.Text == "اضافة مستخدم")
                    {
                        using (var context = new AppDbContext())
                        {
                            Users user = new Users()
                            {
                                Name = userName.Text,
                                Password = userPassword.Text,
                                UserName = NameTxt.Text,
                                CanAdd = CanAdd.Checked,
                                CanEdit = CanEdit.Checked,
                                CanDelete = CanDelete.Checked,
                                IsAdmin = false,
                            };

                            //if (!user.IsValid(out string error))
                            //{
                            //    MessageBox.Show(error, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            //    return;
                            //}


                            context.Users.Add(user);
                            context.SaveChanges();
                            MessageBox.Show("تمت الاضافة بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Clear();
                            LoadList();
                        }
                    }
                    else
                    {
                        using (var context = new AppDbContext())
                        {
                            var User = context.Users.FirstOrDefault(u => u.Name == usersList.Text);


                            User.Name = userName.Text;
                            User.UserName = NameTxt.Text;
                            User.Password = userPassword.Text;
                            User.CanAdd = CanAdd.Checked;
                            User.CanEdit = CanEdit.Checked;
                            User.CanDelete = CanDelete.Checked;
                            User.IsAdmin = false;

                            //if (!User.IsValid(out string error))
                            //{
                            //    MessageBox.Show(error, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            //}

                            //context.Users.Update(User);
                            context.SaveChanges();
                            MessageBox.Show("تم تعديل المستخدم بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Clear();
                            LoadList();
                        }
                    }




                }
                else
                {
                    MessageBox.Show("لا يمكنك التعديل علي البيانات \nيجب ان تتطلب الصلاحية من المهندس المختص", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);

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

        private void SearchBtn_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var Logs = context.Logs.Where(x => x.Description.Contains(SearchTxt.Text) && x.Name.Contains(AgentLists.Text) && x.DateTime.Date >= fromDate.Value.Date && x.DateTime.Date <= ToDate.Value.Date).ToList();
                    data.Rows.Clear();
                    data.RowCount = Logs.Count == 0 ? 1 : Logs.Count;
                    var i = 0;
                    foreach (var log in Logs)
                    {
                        var row = data.Rows[i].Cells;
                        row[0].Value = log.Name;
                        row[1].Value = log.Description;
                        row[2].Value = log.DateTime.ToString("dd/MM/yyyy HH:mm:ss");
                        i++;
                    }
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

        private void ArchiveBtn_Click(object sender, EventArgs e)
        {
            var form = (Form1)this.ParentForm;
            form.home1.archive1.LoadData();
            form.home1.archive1.BringToFront();
        }

        private void CanEdit_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void CanEdit_CheckedChanged_1(object sender, EventArgs e)
        {

        }

        private void CanAdd_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void CanDelete_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void NameTxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void AgentLists_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}