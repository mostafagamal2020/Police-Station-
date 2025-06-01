using Guna.UI2.WinForms;
using Police_Station.Data;
using Police_Station.Models;
using Police_Station.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Police_Station.Views
{
    public partial class DeveloperDashboard : UserControl
    {
        public DeveloperDashboard()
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
            try { 
            using (var context = new AppDbContext())
            {
                var users = context.Users.Where(c => c.IsAdmin == false).Select(c => c.Name).ToArray();
                usersList.Items.Clear();
                usersList.Items.AddRange(users);
                var Officers = context.Users.Where(c => c.IsAdmin == true).Select(c => c.Name).ToArray();
                OfficersList.Items.Clear();
                OfficersList.Items.AddRange(Officers);
                    // ClearOfficers();
                    // ClearAgents();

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
        private void ClearOfficers()
        {
            OfficersList.SelectedIndex = -1;
            OfficersName.Text = "";
            OfficersPassword.Text = "";
            OfficerUserName.Text = "";
            ClearOfficersBtn.Text = "تفريغ البيانات";
            SaveOfficerBtn.Text = "اضافة مستخدم";
        }
        private void ClearAgents()
        {
            usersList.SelectedIndex = -1;
            userName.Text = "";
            AgentName.Text = "";
            userPassword.Text = "";
            CanAdd.Checked = false;
            CanEdit.Checked = false;
            CanDelete.Checked = false;
            ClearData.Text = "تفريغ البيانات";
            SaveData.Text = "اضافة مستخدم";
        }

        private void ClearOfficersBtn_Click(object sender, EventArgs e)
        {
            var btn = (Guna2Button)sender;
            if (btn.Text == "تفريغ البيانات")
            {
                if (btn == ClearOfficersBtn)
                    ClearOfficers();
                else ClearAgents();
            }
            else
            {
                try { 
                if (Authority.IsAdmin())
                {
                    var msg = MessageBox.Show("هل أنت متأكد", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (msg == DialogResult.Yes)
                    {
                        using (var context = new AppDbContext())
                        {
                            var user = context.Users.FirstOrDefault(u => u.Name == OfficersList.Text);
                            context.Users.Remove(user);
                            context.SaveChanges();
                            MessageBox.Show("تم مسح المستخدم بنجاح", "معلومه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            if (btn == ClearOfficersBtn)
                                ClearOfficers();
                            else ClearAgents();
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

        private void SaveData_Click(object sender, EventArgs e)
        {
            try {
                if (Authority.IsDeveloper)
                {
                    if (SaveData.Text == "اضافة مستخدم")
                    {

                        using (var context = new AppDbContext())
                        {
                            var check = context.Users.Where(c => c.Name == userName.Text).Any();
                            if (check)
                            {
                                MessageBox.Show("يوجد مستخدم بنفس الأسم", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            Users user = new Users()
                            {
                                Name = userName.Text,
                                UserName = AgentName.Text,
                                Password = userPassword.Text,
                                CanAdd = CanAdd.Checked,
                                CanEdit = CanEdit.Checked,
                                CanDelete = CanDelete.Checked,
                                IsAdmin = false,
                            };
                            context.Users.Add(user);
                            context.SaveChanges();
                            MessageBox.Show("تمت الاضافة بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearAgents();
                            LoadList();
                        }
                    }
                    else
                    {
                        using (var context = new AppDbContext())
                        {
                            var User = context.Users.FirstOrDefault(u => u.Name == usersList.Text);


                            User.Name = userName.Text;
                            User.Password = userPassword.Text;
                            User.UserName = AgentName.Text;
                            User.CanAdd = CanAdd.Checked;
                            User.CanEdit = CanEdit.Checked;
                            User.CanDelete = CanDelete.Checked;
                            User.IsAdmin = false;

                            //context.Users.Update(User);
                            context.SaveChanges();
                            MessageBox.Show("تم تعديل المستخدم بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearAgents();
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

        private void SaveOfficerBtn_Click(object sender, EventArgs e)
        {
            try {
                if (Authority.IsDeveloper)
                {
                    if (SaveOfficerBtn.Text == "اضافة مستخدم")
                    {
                        using (var context = new AppDbContext())
                        {
                            var check = context.Users.Where(c => c.Name == OfficersName.Text).Any();
                            if (check)
                            {
                                MessageBox.Show("يوجد مستخدم بنفس الأسم", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            Users user = new Users()
                            {
                                Name = OfficersName.Text,
                                UserName = OfficerUserName.Text,
                                Password = OfficersPassword.Text,
                                CanAdd = true,
                                CanEdit = true,
                                CanDelete = true,
                                IsAdmin = true,
                            };
                            context.Users.Add(user);
                            context.SaveChanges();
                            MessageBox.Show("تمت الاضافة بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearOfficers();
                            LoadList();
                        }
                    }
                    else
                    {
                        using (var context = new AppDbContext())
                        {
                            var User = context.Users.FirstOrDefault(u => u.Name == OfficersName.Text);


                            User.Name = OfficersName.Text;
                            User.UserName = OfficerUserName.Text;
                            User.Password = OfficersPassword.Text;
                            User.CanAdd = true;
                            User.CanEdit = true;
                            User.CanDelete = true;
                            User.IsAdmin = true;

                            //context.Users.Update(User);
                            context.SaveChanges();
                            MessageBox.Show("تم تعديل المستخدم بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearOfficers();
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

        private void OfficersList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (OfficersList.SelectedIndex == -1)
            {
                ClearOfficersBtn.Text = "تفريغ البيانات";
                SaveOfficerBtn.Text = "أضافة مستخدم";
            }
            else
            {
                try
                {
                    using (var context = new AppDbContext())
                    {
                        var user = context.Users.FirstOrDefault(c => c.Name == OfficersList.Text);
                        OfficersName.Text = user.Name;
                        OfficerUserName.Text=user.UserName!=null?user.UserName:"";
                        OfficersPassword.Text = user.Password;
                        ClearOfficersBtn.Text = "مسح المستخدم";
                        SaveOfficerBtn.Text = "تعديل البيانات";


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

        private void usersList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (usersList.SelectedIndex == -1)
            {
                ClearData.Text = "تفريغ البيانات";
                SaveData.Text = "أضافة مستخدم";
            }
            else
            {
                try { 
                using (var context = new AppDbContext())
                {
                    var user = context.Users.FirstOrDefault(c => c.Name == usersList.Text);
                    userName.Text = user.Name;
                    AgentName.Text = user.UserName;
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
            var btn = (Guna2Button)sender;
            if (btn.Text == "تفريغ البيانات")
            {
                    ClearAgents();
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
                                ClearAgents();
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
    }
}