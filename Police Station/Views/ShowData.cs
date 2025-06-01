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
    public partial class ShowData : UserControl
    {
        public string Category;
        public ShowData()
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
        public void LoadPage(string item)
        {
            label1.Text = item;
            Category = item;

            LoadData();

        }
        private void LoadData()
        {
            try
            {
                guna2Panel1.Visible = true;
                data.Columns[10].Visible = false;
                var context = new AppDbContext();
                var list = context.Cases.Where(x => x.Type == Category && x.IsActive == true).ToList();
                data.Rows.Clear();
                data.RowCount = list.Count == 0 ? 1 : list.Count;
                int i = 0;
                if (Category == "مستأنف") data.Columns[3].Visible = true; else data.Columns[3].Visible = false;
                if (list.Count > 0)
                    list = OrderByInventoryNumber(list);
                foreach (var x in list)
                {
                    var row = data.Rows[i].Cells;
                    row[0].Value = x.Id;
                    row[1].Value = i + 1;
                    row[2].Value = x.InventoryNum;
                    row[3].Value = x.AppellantNum;
                    row[4].Value = x.CaseNum;
                    row[5].Value = x.Name;
                    row[6].Value = x.SSN;
                    row[7].Value = x.Address;
                    row[8].Value = x.CaseDescision;
                    row[9].Value = x.Charge;
                    row[11].Value = Properties.Resources.download;
                    row[12].Value = Properties.Resources.delete;
                    i++;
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
        private void data_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {

                var Id = int.Parse(data.Rows[e.RowIndex].Cells[0].Value.ToString());
                var home = (Home)this.Parent.Parent;
                var EditCase = new AppDbContext().Cases.Where(x => x.Id == Id).FirstOrDefault();
                home.editCrime1.LoadData(EditCase);
                home.editCrime1.BringToFront();
            }

        }
        public void ReloadData()
        {
            LoadData();
        }
        private void RetrieveFileFromDatabase(int fileId, string Name, string Type)
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var fileEntity = context.CasesFiles.FirstOrDefault(f => f.CasesFilesId == fileId);

                    if (fileEntity.FileContent != null)
                    {
                        using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                        {
                            saveFileDialog.FileName = fileEntity.FileName; // Default file name
                            saveFileDialog.Filter = "All files (*.*)|*.*"; // Allow saving as any file type
                            saveFileDialog.Title = "Save the file";

                            if (saveFileDialog.ShowDialog() == DialogResult.OK)
                            {
                                // Save file to selected path
                                File.WriteAllBytes(saveFileDialog.FileName, fileEntity.FileContent);

                                MessageBox.Show($"تم حفظ الملف بنجاح في:\n{saveFileDialog.FileName}",
                                                "تمت العملية",
                                                MessageBoxButtons.OK,
                                                MessageBoxIcon.Information);
                                if (Authority.IsAdmin() == false)
                                    HandleLogs.AddLogs(Authority.User.UserName, 5, Name, Type);

                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("لا يوجد ملف!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void data_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1 && data.Rows[e.RowIndex].Cells[0].Value != null)
                if (e.RowIndex >= 0 && e.ColumnIndex == 11)
                {
                    // Get the file ID from the current row
                    int CaseId = Convert.ToInt32(data.Rows[e.RowIndex].Cells[0].Value);
                    var File = new AppDbContext().Cases.Where(f => f.Id == CaseId).FirstOrDefault();

                    // Call the RetrieveFileFromDatabase function
                    RetrieveFileFromDatabase(File.FileId, File.Name, File.Type);
                }
                else if (e.RowIndex >= 0 && e.ColumnIndex == 12)
                {
                    try
                    {
                        if (Authority.CanDelete())
                        {

                            var response = MessageBox.Show("هل أنت متاكد من أنك تريد مسح البيان", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                            if (response == DialogResult.Yes)
                            {
                                var confirmation = MessageBox.Show("سيتم مسح البيان نهائيا\nهل انت متأكد", "نحذير", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                                if (confirmation == DialogResult.Yes)
                                {
                                    var Context = new AppDbContext();
                                    int CaseId = Convert.ToInt32(data.Rows[e.RowIndex].Cells[0].Value);
                                    var DeletedCase = Context.Cases.Where(f => f.Id == CaseId).FirstOrDefault();
                                    if (DeletedCase != null)
                                        DeletedCase.IsActive = false;
                                    Context.SaveChanges();
                                    ReloadData();
                                    if (Authority.IsAdmin() == false)
                                        HandleLogs.AddLogs(Authority.User.UserName, 1, DeletedCase.Name, DeletedCase.Type);

                                }

                            }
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
        }
        public void Search(string searchTerm)
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    guna2Panel1.Visible = false;


                    data.Columns[10].Visible = true;
                    data.Columns[3].Visible = true;
                    int i = 0;

                    // Ensure the search term is not null
                    searchTerm = searchTerm?.ToLower() ?? "";

                    // Perform the search
                    var Cases = context.Cases
                        .Include(c => c.File) // Include related files if needed
                        .Where(c => c.IsActive == true && (
                            c.Name.ToLower().Contains(searchTerm) ||
                            c.Address.ToLower().Contains(searchTerm) ||
                            c.Type.ToLower().Contains(searchTerm) ||
                            c.InventoryNum.ToLower().Contains(searchTerm) ||
                            c.CaseNum.ToLower().Contains(searchTerm) ||
                            c.SSN.ToLower().Contains(searchTerm) ||
                            c.AppellantNum.ToLower().Contains(searchTerm) ||
                            c.CaseDescision.ToLower().Contains(searchTerm) ||
                            c.Charge.ToLower().Contains(searchTerm) ||
                            (c.File != null && c.File.FileName.ToLower().Contains(searchTerm))) // Search in file name
                        )
                        .ToList();
                    data.Rows.Clear();
                    data.RowCount = Cases.Count == 0 ? 1 : Cases.Count;
                    if (Cases.Count > 0)
                        Cases = OrderByInventoryNumber(Cases);
                    foreach (var x in Cases)
                    {
                        var row = data.Rows[i].Cells;
                        row[0].Value = x.Id;
                        row[1].Value = i + 1;
                        row[2].Value = x.InventoryNum;
                        row[3].Value = x.AppellantNum;
                        row[4].Value = x.CaseNum;
                        row[5].Value = x.Name;
                        row[6].Value = x.SSN;
                        row[7].Value = x.Address;
                        row[8].Value = x.CaseDescision;
                        row[9].Value = x.Charge;
                        row[10].Value = x.Type;
                        row[11].Value = Properties.Resources.download;
                        row[12].Value = Properties.Resources.delete;
                        i++;
                    }
                    if (Cases.Count == 0)
                    {
                        MessageBox.Show("لا يوجد مطابقة مع كلمة البحث", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    if (Authority.IsAdmin() == false)
                        HandleLogs.AddLogs(Authority.User.UserName, 3, searchTerm);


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
        public List<Cases> OrderByInventoryNumber(List<Cases> cases)
        {
            Dictionary<int, string> results = new Dictionary<int, string>();
            foreach (Cases item in cases)
            {
                string x = "";
                if (item.InventoryNum!=null&&item.InventoryNum.Contains('/'))
                {
                     x +=string.IsNullOrEmpty(item.InventoryNum)? "" + item.InventoryNum?.Split('/')[1] ?? "":"";
                    results.Add(item.Id, x);
                }
                else
                    results.Add(item.Id, item.InventoryNum);
            }
            var list = results.OrderBy(x => x.Value).ToList();
            var result = new List<Cases>();
            foreach (var item in list)
            {
                var orderedCase = cases.Where(x => x.Id == item.Key).FirstOrDefault();
                result.Add(orderedCase);
            }
            return result;

        }
    }
}