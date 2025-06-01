using Microsoft.Data.SqlClient;
using Microsoft.Office.Interop.Word;
using Police_Station.Data;
using Police_Station.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Police_Station.Views
{
    public partial class Archive : UserControl
    {
        public Archive()
        {
            InitializeComponent();
        }
        public void LoadData()
        {
            try
            {
                guna2Panel1.Visible = true;
                data.Columns[10].Visible = false;
                var context = new AppDbContext();
                var list = context.Cases.Where(x => x.IsActive==false).ToList();
                data.Rows.Clear();
                data.RowCount = list.Count == 0 ? 1 : list.Count;
                int i = 0;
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
                    row[13].Value = Properties.Resources.archive;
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

        private void data_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (data.Rows[e.RowIndex].Cells[0].Value != null) 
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
                                   Context.Cases.Remove(DeletedCase);
                                Context.SaveChanges();
                                ReloadData();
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
            else if (e.RowIndex >= 0 && e.ColumnIndex == 13)
            {
                var confirmation = MessageBox.Show("هل تريد استرجاع البيان", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (confirmation == DialogResult.Yes)
                {
                        var Context = new AppDbContext();
                        int CaseId = Convert.ToInt32(data.Rows[e.RowIndex].Cells[0].Value);
                        var DeletedCase = Context.Cases.Where(f => f.Id == CaseId).FirstOrDefault();
                        if (DeletedCase != null)
                            DeletedCase.IsActive = true;
                        Context.SaveChanges();
                        ReloadData();
                }
            }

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

        public void ReloadData()
        {
            LoadData();
        }
    }
}
