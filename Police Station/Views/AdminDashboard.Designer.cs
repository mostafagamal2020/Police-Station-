using System.Drawing;
using System.Windows.Forms;

namespace Police_Station.Views
{
    partial class AdminDashboard
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.ArchiveBtn = new Guna.UI2.WinForms.Guna2Button();
            this.label8 = new System.Windows.Forms.Label();
            this.SearchTxt = new Guna.UI2.WinForms.Guna2TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.guna2CustomGradientPanel5 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.label9 = new System.Windows.Forms.Label();
            this.NameTxt = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2CustomGradientPanel4 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.ClearData = new Guna.UI2.WinForms.Guna2Button();
            this.SaveData = new Guna.UI2.WinForms.Guna2Button();
            this.guna2CustomGradientPanel3 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.label3 = new System.Windows.Forms.Label();
            this.userPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2Panel3 = new Guna.UI2.WinForms.Guna2Panel();
            this.usersList = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.guna2CustomGradientPanel1 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.label2 = new System.Windows.Forms.Label();
            this.userName = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2CustomGradientPanel2 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.CanEdit = new Guna.UI2.WinForms.Guna2CheckBox();
            this.CanDelete = new Guna.UI2.WinForms.Guna2CheckBox();
            this.CanAdd = new Guna.UI2.WinForms.Guna2CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.guna2Panel4 = new Guna.UI2.WinForms.Guna2Panel();
            this.data = new Guna.UI2.WinForms.Guna2DataGridView();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.guna2Panel5 = new Guna.UI2.WinForms.Guna2Panel();
            this.AgentLists = new Guna.UI2.WinForms.Guna2ComboBox();
            this.SearchBtn = new Guna.UI2.WinForms.Guna2Button();
            this.ToDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.fromDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.guna2Panel1.SuspendLayout();
            this.guna2Panel2.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.guna2CustomGradientPanel5.SuspendLayout();
            this.guna2CustomGradientPanel4.SuspendLayout();
            this.guna2CustomGradientPanel3.SuspendLayout();
            this.guna2Panel3.SuspendLayout();
            this.guna2CustomGradientPanel1.SuspendLayout();
            this.guna2CustomGradientPanel2.SuspendLayout();
            this.guna2Panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.data)).BeginInit();
            this.guna2Panel5.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.White;
            this.guna2Panel1.Controls.Add(this.ArchiveBtn);
            this.guna2Panel1.Controls.Add(this.label8);
            this.guna2Panel1.Controls.Add(this.SearchTxt);
            this.guna2Panel1.Controls.Add(this.label5);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(1568, 91);
            this.guna2Panel1.TabIndex = 1;
            this.guna2Panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.guna2Panel1_Paint);
            // 
            // ArchiveBtn
            // 
            this.ArchiveBtn.BackColor = System.Drawing.Color.Transparent;
            this.ArchiveBtn.BorderRadius = 10;
            this.ArchiveBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.ArchiveBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.ArchiveBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.ArchiveBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.ArchiveBtn.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(34)))), ((int)(((byte)(104)))));
            this.ArchiveBtn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ArchiveBtn.ForeColor = System.Drawing.Color.White;
            this.ArchiveBtn.Location = new System.Drawing.Point(8, 12);
            this.ArchiveBtn.Name = "ArchiveBtn";
            this.ArchiveBtn.Size = new System.Drawing.Size(226, 73);
            this.ArchiveBtn.TabIndex = 0;
            this.ArchiveBtn.Text = "الارشيف";
            this.ArchiveBtn.Click += new System.EventHandler(this.ArchiveBtn_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(626, 25);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(159, 31);
            this.label8.TabIndex = 1;
            this.label8.Text = "بحث في الحدث";
            // 
            // SearchTxt
            // 
            this.SearchTxt.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.SearchTxt.DefaultText = "";
            this.SearchTxt.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.SearchTxt.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.SearchTxt.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.SearchTxt.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.SearchTxt.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.SearchTxt.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchTxt.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.SearchTxt.Location = new System.Drawing.Point(257, 18);
            this.SearchTxt.Margin = new System.Windows.Forms.Padding(4, 7, 4, 7);
            this.SearchTxt.Name = "SearchTxt";
            this.SearchTxt.PasswordChar = '\0';
            this.SearchTxt.PlaceholderText = "";
            this.SearchTxt.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.SearchTxt.SelectedText = "";
            this.SearchTxt.Size = new System.Drawing.Size(343, 60);
            this.SearchTxt.TabIndex = 2;
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 16.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(1374, 18);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(149, 38);
            this.label5.TabIndex = 3;
            this.label5.Text = "لوحة التحكم";
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.Controls.Add(this.tableLayoutPanel1);
            this.guna2Panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel2.Location = new System.Drawing.Point(0, 91);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(1568, 703);
            this.guna2Panel2.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 700F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.guna2Panel4, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1568, 703);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.guna2CustomGradientPanel5, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.guna2CustomGradientPanel4, 0, 5);
            this.tableLayoutPanel2.Controls.Add(this.guna2CustomGradientPanel3, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.guna2Panel3, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.guna2CustomGradientPanel1, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.guna2CustomGradientPanel2, 0, 4);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(871, 3);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 6;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(694, 697);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // guna2CustomGradientPanel5
            // 
            this.guna2CustomGradientPanel5.Controls.Add(this.label9);
            this.guna2CustomGradientPanel5.Controls.Add(this.NameTxt);
            this.guna2CustomGradientPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2CustomGradientPanel5.Location = new System.Drawing.Point(3, 119);
            this.guna2CustomGradientPanel5.Name = "guna2CustomGradientPanel5";
            this.guna2CustomGradientPanel5.Size = new System.Drawing.Size(688, 110);
            this.guna2CustomGradientPanel5.TabIndex = 0;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(585, 45);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(66, 31);
            this.label9.TabIndex = 0;
            this.label9.Text = "الأسم";
            // 
            // NameTxt
            // 
            this.NameTxt.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.NameTxt.DefaultText = "";
            this.NameTxt.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.NameTxt.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.NameTxt.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.NameTxt.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.NameTxt.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.NameTxt.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NameTxt.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.NameTxt.Location = new System.Drawing.Point(6, 45);
            this.NameTxt.Margin = new System.Windows.Forms.Padding(4, 7, 4, 7);
            this.NameTxt.Name = "NameTxt";
            this.NameTxt.PasswordChar = '\0';
            this.NameTxt.PlaceholderText = "";
            this.NameTxt.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.NameTxt.SelectedText = "";
            this.NameTxt.Size = new System.Drawing.Size(422, 60);
            this.NameTxt.TabIndex = 1;
            this.NameTxt.TextChanged += new System.EventHandler(this.NameTxt_TextChanged);
            // 
            // guna2CustomGradientPanel4
            // 
            this.guna2CustomGradientPanel4.Controls.Add(this.ClearData);
            this.guna2CustomGradientPanel4.Controls.Add(this.SaveData);
            this.guna2CustomGradientPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2CustomGradientPanel4.Location = new System.Drawing.Point(3, 583);
            this.guna2CustomGradientPanel4.Name = "guna2CustomGradientPanel4";
            this.guna2CustomGradientPanel4.Size = new System.Drawing.Size(688, 111);
            this.guna2CustomGradientPanel4.TabIndex = 1;
            // 
            // ClearData
            // 
            this.ClearData.BackColor = System.Drawing.Color.Transparent;
            this.ClearData.BorderRadius = 10;
            this.ClearData.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.ClearData.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.ClearData.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.ClearData.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.ClearData.FillColor = System.Drawing.Color.Maroon;
            this.ClearData.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ClearData.ForeColor = System.Drawing.Color.White;
            this.ClearData.Location = new System.Drawing.Point(6, 28);
            this.ClearData.Name = "ClearData";
            this.ClearData.Size = new System.Drawing.Size(226, 73);
            this.ClearData.TabIndex = 0;
            this.ClearData.Text = "تفريغ البيانات";
            this.ClearData.Click += new System.EventHandler(this.ClearData_Click);
            // 
            // SaveData
            // 
            this.SaveData.BackColor = System.Drawing.Color.Transparent;
            this.SaveData.BorderRadius = 10;
            this.SaveData.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.SaveData.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.SaveData.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.SaveData.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.SaveData.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(34)))), ((int)(((byte)(104)))));
            this.SaveData.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SaveData.ForeColor = System.Drawing.Color.White;
            this.SaveData.Location = new System.Drawing.Point(241, 28);
            this.SaveData.Name = "SaveData";
            this.SaveData.Size = new System.Drawing.Size(226, 73);
            this.SaveData.TabIndex = 1;
            this.SaveData.Text = "اضافة مستخدم";
            this.SaveData.Click += new System.EventHandler(this.SaveData_Click);
            // 
            // guna2CustomGradientPanel3
            // 
            this.guna2CustomGradientPanel3.Controls.Add(this.label3);
            this.guna2CustomGradientPanel3.Controls.Add(this.userPassword);
            this.guna2CustomGradientPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2CustomGradientPanel3.Location = new System.Drawing.Point(3, 351);
            this.guna2CustomGradientPanel3.Name = "guna2CustomGradientPanel3";
            this.guna2CustomGradientPanel3.Size = new System.Drawing.Size(688, 110);
            this.guna2CustomGradientPanel3.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(530, 48);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(122, 31);
            this.label3.TabIndex = 0;
            this.label3.Text = "كلمة المرور";
            // 
            // userPassword
            // 
            this.userPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.userPassword.DefaultText = "";
            this.userPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.userPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.userPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.userPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.userPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.userPassword.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.userPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.userPassword.Location = new System.Drawing.Point(6, 48);
            this.userPassword.Margin = new System.Windows.Forms.Padding(4, 7, 4, 7);
            this.userPassword.Name = "userPassword";
            this.userPassword.PasswordChar = '\0';
            this.userPassword.PlaceholderText = "";
            this.userPassword.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.userPassword.SelectedText = "";
            this.userPassword.Size = new System.Drawing.Size(422, 60);
            this.userPassword.TabIndex = 3;
            // 
            // guna2Panel3
            // 
            this.guna2Panel3.Controls.Add(this.usersList);
            this.guna2Panel3.Controls.Add(this.label1);
            this.guna2Panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel3.Location = new System.Drawing.Point(3, 3);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.Size = new System.Drawing.Size(688, 110);
            this.guna2Panel3.TabIndex = 3;
            // 
            // usersList
            // 
            this.usersList.BackColor = System.Drawing.Color.White;
            this.usersList.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.usersList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.usersList.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.usersList.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.usersList.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.usersList.ForeColor = System.Drawing.Color.Black;
            this.usersList.ItemHeight = 30;
            this.usersList.Items.AddRange(new object[] {
            "hpk",
            "jla"});
            this.usersList.Location = new System.Drawing.Point(6, 53);
            this.usersList.Name = "usersList";
            this.usersList.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.usersList.Size = new System.Drawing.Size(421, 36);
            this.usersList.TabIndex = 0;
            this.usersList.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.usersList.SelectedIndexChanged += new System.EventHandler(this.usersList_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(458, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(186, 31);
            this.label1.TabIndex = 1;
            this.label1.Text = "قائمة المستخدمين";
            // 
            // guna2CustomGradientPanel1
            // 
            this.guna2CustomGradientPanel1.Controls.Add(this.label2);
            this.guna2CustomGradientPanel1.Controls.Add(this.userName);
            this.guna2CustomGradientPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2CustomGradientPanel1.Location = new System.Drawing.Point(3, 235);
            this.guna2CustomGradientPanel1.Name = "guna2CustomGradientPanel1";
            this.guna2CustomGradientPanel1.Size = new System.Drawing.Size(688, 110);
            this.guna2CustomGradientPanel1.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(495, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(150, 31);
            this.label2.TabIndex = 0;
            this.label2.Text = "اسم المستخدم";
            // 
            // userName
            // 
            this.userName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.userName.DefaultText = "";
            this.userName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.userName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.userName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.userName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.userName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.userName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.userName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.userName.Location = new System.Drawing.Point(6, 45);
            this.userName.Margin = new System.Windows.Forms.Padding(4, 7, 4, 7);
            this.userName.Name = "userName";
            this.userName.PasswordChar = '\0';
            this.userName.PlaceholderText = "";
            this.userName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.userName.SelectedText = "";
            this.userName.Size = new System.Drawing.Size(422, 60);
            this.userName.TabIndex = 2;
            this.userName.TabStop = false;
            // 
            // guna2CustomGradientPanel2
            // 
            this.guna2CustomGradientPanel2.Controls.Add(this.CanEdit);
            this.guna2CustomGradientPanel2.Controls.Add(this.CanDelete);
            this.guna2CustomGradientPanel2.Controls.Add(this.CanAdd);
            this.guna2CustomGradientPanel2.Controls.Add(this.label4);
            this.guna2CustomGradientPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2CustomGradientPanel2.Location = new System.Drawing.Point(3, 467);
            this.guna2CustomGradientPanel2.Name = "guna2CustomGradientPanel2";
            this.guna2CustomGradientPanel2.Size = new System.Drawing.Size(688, 110);
            this.guna2CustomGradientPanel2.TabIndex = 5;
            // 
            // CanEdit
            // 
            this.CanEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.CanEdit.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.CanEdit.CheckedState.BorderRadius = 4;
            this.CanEdit.CheckedState.BorderThickness = 1;
            this.CanEdit.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.CanEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CanEdit.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.CanEdit.ForeColor = System.Drawing.Color.Black;
            this.CanEdit.Location = new System.Drawing.Point(180, 36);
            this.CanEdit.Name = "CanEdit";
            this.CanEdit.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.CanEdit.Size = new System.Drawing.Size(110, 30);
            this.CanEdit.TabIndex = 0;
            this.CanEdit.Text = "التعديل";
            this.CanEdit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.CanEdit.UncheckedState.BorderColor = System.Drawing.Color.Transparent;
            this.CanEdit.UncheckedState.BorderRadius = 4;
            this.CanEdit.UncheckedState.BorderThickness = 1;
            this.CanEdit.UncheckedState.FillColor = System.Drawing.Color.Maroon;
            this.CanEdit.UseVisualStyleBackColor = true;
            this.CanEdit.CheckedChanged += new System.EventHandler(this.CanEdit_CheckedChanged_1);
            // 
            // CanDelete
            // 
            this.CanDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.CanDelete.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.CanDelete.CheckedState.BorderRadius = 4;
            this.CanDelete.CheckedState.BorderThickness = 1;
            this.CanDelete.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.CanDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CanDelete.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.CanDelete.ForeColor = System.Drawing.Color.Black;
            this.CanDelete.Location = new System.Drawing.Point(10, 36);
            this.CanDelete.Name = "CanDelete";
            this.CanDelete.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.CanDelete.Size = new System.Drawing.Size(110, 30);
            this.CanDelete.TabIndex = 1;
            this.CanDelete.Text = "المسح";
            this.CanDelete.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.CanDelete.UncheckedState.BorderColor = System.Drawing.Color.Gray;
            this.CanDelete.UncheckedState.BorderRadius = 4;
            this.CanDelete.UncheckedState.BorderThickness = 1;
            this.CanDelete.UncheckedState.FillColor = System.Drawing.Color.Maroon;
            this.CanDelete.CheckedChanged += new System.EventHandler(this.CanDelete_CheckedChanged);
            // 
            // CanAdd
            // 
            this.CanAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.CanAdd.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.CanAdd.CheckedState.BorderRadius = 4;
            this.CanAdd.CheckedState.BorderThickness = 1;
            this.CanAdd.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.CanAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CanAdd.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.CanAdd.ForeColor = System.Drawing.Color.Black;
            this.CanAdd.Location = new System.Drawing.Point(335, 36);
            this.CanAdd.Name = "CanAdd";
            this.CanAdd.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.CanAdd.Size = new System.Drawing.Size(110, 30);
            this.CanAdd.TabIndex = 2;
            this.CanAdd.Text = "الإضافة";
            this.CanAdd.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.CanAdd.UncheckedState.BorderColor = System.Drawing.Color.Gray;
            this.CanAdd.UncheckedState.BorderRadius = 4;
            this.CanAdd.UncheckedState.BorderThickness = 1;
            this.CanAdd.UncheckedState.FillColor = System.Drawing.Color.Maroon;
            this.CanAdd.CheckedChanged += new System.EventHandler(this.CanAdd_CheckedChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(548, 36);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(113, 31);
            this.label4.TabIndex = 3;
            this.label4.Text = "الصلاحيات";
            // 
            // guna2Panel4
            // 
            this.guna2Panel4.Controls.Add(this.data);
            this.guna2Panel4.Controls.Add(this.guna2Panel5);
            this.guna2Panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel4.Location = new System.Drawing.Point(3, 3);
            this.guna2Panel4.Name = "guna2Panel4";
            this.guna2Panel4.Size = new System.Drawing.Size(862, 697);
            this.guna2Panel4.TabIndex = 1;
            // 
            // data
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.data.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.data.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.data.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this.data.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.data.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.data.ColumnHeadersHeight = 37;
            this.data.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.data.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column4,
            this.Column7,
            this.Column12});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.data.DefaultCellStyle = dataGridViewCellStyle3;
            this.data.Dock = System.Windows.Forms.DockStyle.Fill;
            this.data.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.data.GridColor = System.Drawing.Color.Black;
            this.data.Location = new System.Drawing.Point(0, 108);
            this.data.Name = "data";
            this.data.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.data.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.data.RowHeadersVisible = false;
            this.data.RowHeadersWidth = 51;
            this.data.RowTemplate.Height = 24;
            this.data.Size = new System.Drawing.Size(862, 589);
            this.data.TabIndex = 0;
            this.data.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.data.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.data.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.data.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.data.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.data.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.data.ThemeStyle.GridColor = System.Drawing.Color.Black;
            this.data.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.data.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.data.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.data.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.data.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.data.ThemeStyle.HeaderStyle.Height = 37;
            this.data.ThemeStyle.ReadOnly = false;
            this.data.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.data.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this.data.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.data.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black;
            this.data.ThemeStyle.RowsStyle.Height = 24;
            this.data.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            this.data.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.White;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "الاسم";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            // 
            // Column7
            // 
            this.Column7.HeaderText = "الحدث";
            this.Column7.MinimumWidth = 6;
            this.Column7.Name = "Column7";
            // 
            // Column12
            // 
            this.Column12.HeaderText = "التاريخ";
            this.Column12.MinimumWidth = 6;
            this.Column12.Name = "Column12";
            // 
            // guna2Panel5
            // 
            this.guna2Panel5.Controls.Add(this.AgentLists);
            this.guna2Panel5.Controls.Add(this.SearchBtn);
            this.guna2Panel5.Controls.Add(this.ToDate);
            this.guna2Panel5.Controls.Add(this.fromDate);
            this.guna2Panel5.Controls.Add(this.label7);
            this.guna2Panel5.Controls.Add(this.label6);
            this.guna2Panel5.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel5.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel5.Name = "guna2Panel5";
            this.guna2Panel5.Size = new System.Drawing.Size(862, 108);
            this.guna2Panel5.TabIndex = 1;
            // 
            // AgentLists
            // 
            this.AgentLists.BackColor = System.Drawing.Color.White;
            this.AgentLists.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.AgentLists.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.AgentLists.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.AgentLists.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.AgentLists.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.AgentLists.ForeColor = System.Drawing.Color.Black;
            this.AgentLists.ItemHeight = 30;
            this.AgentLists.Items.AddRange(new object[] {
            "hpk",
            "jla"});
            this.AgentLists.Location = new System.Drawing.Point(603, 37);
            this.AgentLists.Name = "AgentLists";
            this.AgentLists.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.AgentLists.Size = new System.Drawing.Size(179, 36);
            this.AgentLists.TabIndex = 0;
            this.AgentLists.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.AgentLists.SelectedIndexChanged += new System.EventHandler(this.AgentLists_SelectedIndexChanged);
            // 
            // SearchBtn
            // 
            this.SearchBtn.BackColor = System.Drawing.Color.Transparent;
            this.SearchBtn.BorderRadius = 10;
            this.SearchBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.SearchBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.SearchBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.SearchBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.SearchBtn.FillColor = System.Drawing.Color.Maroon;
            this.SearchBtn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.SearchBtn.ForeColor = System.Drawing.Color.White;
            this.SearchBtn.Image = global::Police_Station.Properties.Resources.search1;
            this.SearchBtn.Location = new System.Drawing.Point(5, 29);
            this.SearchBtn.Name = "SearchBtn";
            this.SearchBtn.Size = new System.Drawing.Size(58, 54);
            this.SearchBtn.TabIndex = 1;
            this.SearchBtn.Click += new System.EventHandler(this.SearchBtn_Click);
            // 
            // ToDate
            // 
            this.ToDate.AutoRoundedCorners = true;
            this.ToDate.BorderRadius = 5;
            this.ToDate.Checked = true;
            this.ToDate.CustomFormat = "dd/MM/yyyy";
            this.ToDate.FillColor = System.Drawing.Color.White;
            this.ToDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.ToDate.Location = new System.Drawing.Point(79, 37);
            this.ToDate.MaxDate = new System.DateTime(2060, 12, 31, 0, 0, 0, 0);
            this.ToDate.MinDate = new System.DateTime(2010, 1, 1, 0, 0, 0, 0);
            this.ToDate.Name = "ToDate";
            this.ToDate.Size = new System.Drawing.Size(200, 36);
            this.ToDate.TabIndex = 2;
            this.ToDate.Value = new System.DateTime(2025, 1, 18, 0, 0, 0, 0);
            // 
            // fromDate
            // 
            this.fromDate.AutoRoundedCorners = true;
            this.fromDate.BorderRadius = 5;
            this.fromDate.Checked = true;
            this.fromDate.CustomFormat = "dd/MM/yyyy";
            this.fromDate.FillColor = System.Drawing.Color.White;
            this.fromDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.fromDate.Location = new System.Drawing.Point(340, 37);
            this.fromDate.MaxDate = new System.DateTime(2060, 12, 31, 0, 0, 0, 0);
            this.fromDate.MinDate = new System.DateTime(2010, 1, 1, 0, 0, 0, 0);
            this.fromDate.Name = "fromDate";
            this.fromDate.Size = new System.Drawing.Size(200, 36);
            this.fromDate.TabIndex = 3;
            this.fromDate.Value = new System.DateTime(2025, 1, 18, 0, 0, 0, 0);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(285, 29);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(47, 31);
            this.label7.TabIndex = 4;
            this.label7.Text = "الي";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(546, 30);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(42, 31);
            this.label6.TabIndex = 5;
            this.label6.Text = "من";
            // 
            // AdminDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.guna2Panel2);
            this.Controls.Add(this.guna2Panel1);
            this.Name = "AdminDashboard";
            this.Size = new System.Drawing.Size(1568, 794);
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            this.guna2Panel2.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.guna2CustomGradientPanel5.ResumeLayout(false);
            this.guna2CustomGradientPanel5.PerformLayout();
            this.guna2CustomGradientPanel4.ResumeLayout(false);
            this.guna2CustomGradientPanel3.ResumeLayout(false);
            this.guna2CustomGradientPanel3.PerformLayout();
            this.guna2Panel3.ResumeLayout(false);
            this.guna2Panel3.PerformLayout();
            this.guna2CustomGradientPanel1.ResumeLayout(false);
            this.guna2CustomGradientPanel1.PerformLayout();
            this.guna2CustomGradientPanel2.ResumeLayout(false);
            this.guna2CustomGradientPanel2.PerformLayout();
            this.guna2Panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.data)).EndInit();
            this.guna2Panel5.ResumeLayout(false);
            this.guna2Panel5.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel3;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2TextBox userPassword;
        private Guna.UI2.WinForms.Guna2TextBox userName;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel3;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel1;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel2;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel4;
        private Guna.UI2.WinForms.Guna2CheckBox CanDelete;
        private Guna.UI2.WinForms.Guna2CheckBox CanAdd;
        private System.Windows.Forms.Label label4;
        private Guna.UI2.WinForms.Guna2Button ClearData;
        private Guna.UI2.WinForms.Guna2Button SaveData;
        private Guna.UI2.WinForms.Guna2ComboBox usersList;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel4;
        private Guna.UI2.WinForms.Guna2DataGridView data;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column12;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel5;
        private Guna.UI2.WinForms.Guna2DateTimePicker ToDate;
        private Guna.UI2.WinForms.Guna2DateTimePicker fromDate;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private Guna.UI2.WinForms.Guna2Button SearchBtn;
        private Guna.UI2.WinForms.Guna2ComboBox AgentLists;
        private System.Windows.Forms.Label label8;
        private Guna.UI2.WinForms.Guna2TextBox SearchTxt;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel5;
        private System.Windows.Forms.Label label9;
        private Guna.UI2.WinForms.Guna2TextBox NameTxt;
        private Guna.UI2.WinForms.Guna2Button ArchiveBtn;
        private Guna.UI2.WinForms.Guna2CheckBox CanEdit;
    }
}