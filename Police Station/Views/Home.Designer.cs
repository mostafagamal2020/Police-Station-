using System.Drawing;

namespace Police_Station.Views
{
    partial class Home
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
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.DeleteBtn = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.AdminDashBtn = new Guna.UI2.WinForms.Guna2Button();
            this.LogoutBtn = new Guna.UI2.WinForms.Guna2Button();
            this.Searchtxt = new Guna.UI2.WinForms.Guna2TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.archive1 = new Police_Station.Views.Archive();
            this.showData1 = new Police_Station.Views.ShowData();
            this.editCrime1 = new Police_Station.Views.EditCrime();
            this.developerDashboard1 = new Police_Station.Views.DeveloperDashboard();
            this.adminDashboard1 = new Police_Station.Views.AdminDashboard();
            this.addCrime1 = new Police_Station.Views.AddCrime();
            this.guna2Panel3 = new Guna.UI2.WinForms.Guna2Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.guna2Button11 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button10 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button9 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button8 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button7 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button6 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button5 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button4 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button3 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button2 = new Guna.UI2.WinForms.Guna2Button();
            this.AddCrimeBtn = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DeleteBtn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.guna2Panel2.SuspendLayout();
            this.guna2Panel3.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(34)))), ((int)(((byte)(104)))));
            this.guna2Panel1.Controls.Add(this.DeleteBtn);
            this.guna2Panel1.Controls.Add(this.AdminDashBtn);
            this.guna2Panel1.Controls.Add(this.LogoutBtn);
            this.guna2Panel1.Controls.Add(this.Searchtxt);
            this.guna2Panel1.Controls.Add(this.label1);
            this.guna2Panel1.Controls.Add(this.guna2PictureBox1);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(1123, 123);
            this.guna2Panel1.TabIndex = 0;
            // 
            // DeleteBtn
            // 
            this.DeleteBtn.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.DeleteBtn.BackColor = System.Drawing.Color.White;
            this.DeleteBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.DeleteBtn.Image = global::Police_Station.Properties.Resources.close;
            this.DeleteBtn.ImageRotate = 0F;
            this.DeleteBtn.Location = new System.Drawing.Point(396, 54);
            this.DeleteBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.DeleteBtn.Name = "DeleteBtn";
            this.DeleteBtn.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.DeleteBtn.Size = new System.Drawing.Size(26, 28);
            this.DeleteBtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.DeleteBtn.TabIndex = 6;
            this.DeleteBtn.TabStop = false;
            this.DeleteBtn.Visible = false;
            this.DeleteBtn.Click += new System.EventHandler(this.guna2CirclePictureBox1_Click);
            // 
            // AdminDashBtn
            // 
            this.AdminDashBtn.BorderRadius = 15;
            this.AdminDashBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.AdminDashBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.AdminDashBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.AdminDashBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.AdminDashBtn.FillColor = System.Drawing.Color.White;
            this.AdminDashBtn.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminDashBtn.ForeColor = System.Drawing.Color.Black;
            this.AdminDashBtn.Image = global::Police_Station.Properties.Resources.logout;
            this.AdminDashBtn.Location = new System.Drawing.Point(194, 38);
            this.AdminDashBtn.Margin = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.AdminDashBtn.Name = "AdminDashBtn";
            this.AdminDashBtn.Size = new System.Drawing.Size(158, 58);
            this.AdminDashBtn.TabIndex = 5;
            this.AdminDashBtn.Text = "لوحة التحكم";
            this.AdminDashBtn.Click += new System.EventHandler(this.AdminDashBtn_Click);
            // 
            // LogoutBtn
            // 
            this.LogoutBtn.BorderRadius = 15;
            this.LogoutBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.LogoutBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.LogoutBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.LogoutBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.LogoutBtn.FillColor = System.Drawing.Color.White;
            this.LogoutBtn.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LogoutBtn.ForeColor = System.Drawing.Color.Black;
            this.LogoutBtn.Image = global::Police_Station.Properties.Resources.logout;
            this.LogoutBtn.Location = new System.Drawing.Point(8, 38);
            this.LogoutBtn.Margin = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.LogoutBtn.Name = "LogoutBtn";
            this.LogoutBtn.Size = new System.Drawing.Size(171, 58);
            this.LogoutBtn.TabIndex = 4;
            this.LogoutBtn.Text = "تسجيل الخروج";
            this.LogoutBtn.Click += new System.EventHandler(this.LogoutBtn_Click);
            // 
            // Searchtxt
            // 
            this.Searchtxt.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.Searchtxt.BackColor = System.Drawing.Color.Transparent;
            this.Searchtxt.BorderRadius = 10;
            this.Searchtxt.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Searchtxt.DefaultText = "";
            this.Searchtxt.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.Searchtxt.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.Searchtxt.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.Searchtxt.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.Searchtxt.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.Searchtxt.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Searchtxt.ForeColor = System.Drawing.Color.Black;
            this.Searchtxt.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.Searchtxt.IconLeft = global::Police_Station.Properties.Resources.search;
            this.Searchtxt.Location = new System.Drawing.Point(370, 38);
            this.Searchtxt.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.Searchtxt.Name = "Searchtxt";
            this.Searchtxt.PasswordChar = '\0';
            this.Searchtxt.PlaceholderForeColor = System.Drawing.Color.Black;
            this.Searchtxt.PlaceholderText = "كلمة البحث";
            this.Searchtxt.SelectedText = "";
            this.Searchtxt.Size = new System.Drawing.Size(280, 58);
            this.Searchtxt.TabIndex = 3;
            this.Searchtxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.Searchtxt.TextChanged += new System.EventHandler(this.Searchtxt_TextChanged);
            this.Searchtxt.Enter += new System.EventHandler(this.Searchtxt_Enter);
            this.Searchtxt.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Searchtxt_KeyDown);
            this.Searchtxt.Leave += new System.EventHandler(this.Searchtxt_Leave);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(676, 38);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(234, 46);
            this.label1.TabIndex = 2;
            this.label1.Text = "مركز شرطة الفتح";
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2PictureBox1.Image = global::Police_Station.Properties.Resources.Egyptian_Police_Emblem_svg;
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(988, 9);
            this.guna2PictureBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(119, 109);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox1.TabIndex = 0;
            this.guna2PictureBox1.TabStop = false;
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.BackColor = System.Drawing.Color.White;
            this.guna2Panel2.Controls.Add(this.archive1);
            this.guna2Panel2.Controls.Add(this.showData1);
            this.guna2Panel2.Controls.Add(this.editCrime1);
            this.guna2Panel2.Controls.Add(this.developerDashboard1);
            this.guna2Panel2.Controls.Add(this.adminDashboard1);
            this.guna2Panel2.Controls.Add(this.addCrime1);
            this.guna2Panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel2.Location = new System.Drawing.Point(0, 123);
            this.guna2Panel2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(974, 529);
            this.guna2Panel2.TabIndex = 1;
            // 
            // archive1
            // 
            this.archive1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.archive1.Location = new System.Drawing.Point(0, 0);
            this.archive1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.archive1.Name = "archive1";
            this.archive1.Size = new System.Drawing.Size(974, 529);
            this.archive1.TabIndex = 5;
            // 
            // showData1
            // 
            this.showData1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.showData1.Location = new System.Drawing.Point(0, 0);
            this.showData1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.showData1.Name = "showData1";
            this.showData1.Size = new System.Drawing.Size(974, 529);
            this.showData1.TabIndex = 3;
            // 
            // editCrime1
            // 
            this.editCrime1.CrimeAddress = "";
            this.editCrime1.CrimeId = 0;
            this.editCrime1.CrimeName = null;
            this.editCrime1.CrimeSSN = null;
            this.editCrime1.CrimeType = "";
            this.editCrime1.currFile = null;
            this.editCrime1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.editCrime1.Location = new System.Drawing.Point(0, 0);
            this.editCrime1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.editCrime1.Name = "editCrime1";
            this.editCrime1.Size = new System.Drawing.Size(974, 529);
            this.editCrime1.TabIndex = 4;
            // 
            // developerDashboard1
            // 
            this.developerDashboard1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.developerDashboard1.Location = new System.Drawing.Point(0, 0);
            this.developerDashboard1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.developerDashboard1.Name = "developerDashboard1";
            this.developerDashboard1.Size = new System.Drawing.Size(974, 529);
            this.developerDashboard1.TabIndex = 2;
            // 
            // adminDashboard1
            // 
            this.adminDashboard1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.adminDashboard1.Location = new System.Drawing.Point(0, 0);
            this.adminDashboard1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.adminDashboard1.Name = "adminDashboard1";
            this.adminDashboard1.Size = new System.Drawing.Size(974, 529);
            this.adminDashboard1.TabIndex = 1;
            // 
            // addCrime1
            // 
            this.addCrime1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.addCrime1.Location = new System.Drawing.Point(0, 0);
            this.addCrime1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.addCrime1.Name = "addCrime1";
            this.addCrime1.Size = new System.Drawing.Size(974, 529);
            this.addCrime1.TabIndex = 0;
            // 
            // guna2Panel3
            // 
            this.guna2Panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(34)))), ((int)(((byte)(104)))));
            this.guna2Panel3.Controls.Add(this.tableLayoutPanel1);
            this.guna2Panel3.Dock = System.Windows.Forms.DockStyle.Right;
            this.guna2Panel3.Location = new System.Drawing.Point(974, 123);
            this.guna2Panel3.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.Size = new System.Drawing.Size(149, 529);
            this.guna2Panel3.TabIndex = 2;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.guna2Button11, 0, 10);
            this.tableLayoutPanel1.Controls.Add(this.guna2Button10, 0, 11);
            this.tableLayoutPanel1.Controls.Add(this.guna2Button9, 0, 9);
            this.tableLayoutPanel1.Controls.Add(this.guna2Button1, 0, 8);
            this.tableLayoutPanel1.Controls.Add(this.guna2Button8, 0, 7);
            this.tableLayoutPanel1.Controls.Add(this.guna2Button7, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.guna2Button6, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.guna2Button5, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.guna2Button4, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.guna2Button3, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.guna2Button2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.AddCrimeBtn, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(5);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 12;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(149, 529);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // guna2Button11
            // 
            this.guna2Button11.BackColor = System.Drawing.Color.Transparent;
            this.guna2Button11.BorderRadius = 15;
            this.guna2Button11.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button11.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button11.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button11.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Button11.FillColor = System.Drawing.Color.Black;
            this.guna2Button11.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button11.ForeColor = System.Drawing.Color.White;
            this.guna2Button11.Location = new System.Drawing.Point(8, 448);
            this.guna2Button11.Margin = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.guna2Button11.Name = "guna2Button11";
            this.guna2Button11.Size = new System.Drawing.Size(133, 28);
            this.guna2Button11.TabIndex = 11;
            this.guna2Button11.Text = "احكام ا د ط";
            this.guna2Button11.Click += new System.EventHandler(this.guna2Button2_Click);
            // 
            // guna2Button10
            // 
            this.guna2Button10.BackColor = System.Drawing.Color.Transparent;
            this.guna2Button10.BorderRadius = 15;
            this.guna2Button10.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button10.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button10.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button10.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Button10.FillColor = System.Drawing.Color.Black;
            this.guna2Button10.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button10.ForeColor = System.Drawing.Color.White;
            this.guna2Button10.Location = new System.Drawing.Point(8, 492);
            this.guna2Button10.Margin = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.guna2Button10.Name = "guna2Button10";
            this.guna2Button10.Size = new System.Drawing.Size(133, 29);
            this.guna2Button10.TabIndex = 10;
            this.guna2Button10.Text = "أخرى";
            this.guna2Button10.Click += new System.EventHandler(this.guna2Button2_Click);
            // 
            // guna2Button9
            // 
            this.guna2Button9.BackColor = System.Drawing.Color.Transparent;
            this.guna2Button9.BorderRadius = 15;
            this.guna2Button9.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button9.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button9.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button9.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Button9.FillColor = System.Drawing.Color.Black;
            this.guna2Button9.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button9.ForeColor = System.Drawing.Color.White;
            this.guna2Button9.Location = new System.Drawing.Point(8, 404);
            this.guna2Button9.Margin = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.guna2Button9.Name = "guna2Button9";
            this.guna2Button9.Size = new System.Drawing.Size(133, 28);
            this.guna2Button9.TabIndex = 9;
            this.guna2Button9.Text = "أحداث مستأنف";
            this.guna2Button9.Click += new System.EventHandler(this.guna2Button2_Click);
            // 
            // guna2Button1
            // 
            this.guna2Button1.BackColor = System.Drawing.Color.Transparent;
            this.guna2Button1.BorderRadius = 15;
            this.guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Button1.FillColor = System.Drawing.Color.Black;
            this.guna2Button1.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button1.ForeColor = System.Drawing.Color.White;
            this.guna2Button1.Location = new System.Drawing.Point(8, 360);
            this.guna2Button1.Margin = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.Size = new System.Drawing.Size(133, 28);
            this.guna2Button1.TabIndex = 8;
            this.guna2Button1.Text = "أحداث جزئي";
            this.guna2Button1.Click += new System.EventHandler(this.guna2Button2_Click);
            // 
            // guna2Button8
            // 
            this.guna2Button8.BackColor = System.Drawing.Color.Transparent;
            this.guna2Button8.BorderRadius = 15;
            this.guna2Button8.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button8.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button8.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button8.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Button8.FillColor = System.Drawing.Color.Black;
            this.guna2Button8.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button8.ForeColor = System.Drawing.Color.White;
            this.guna2Button8.Location = new System.Drawing.Point(8, 316);
            this.guna2Button8.Margin = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.guna2Button8.Name = "guna2Button8";
            this.guna2Button8.Size = new System.Drawing.Size(133, 28);
            this.guna2Button8.TabIndex = 7;
            this.guna2Button8.Text = "جنايات سايره";
            this.guna2Button8.Click += new System.EventHandler(this.guna2Button2_Click);
            // 
            // guna2Button7
            // 
            this.guna2Button7.BackColor = System.Drawing.Color.Transparent;
            this.guna2Button7.BorderRadius = 15;
            this.guna2Button7.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button7.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button7.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button7.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Button7.FillColor = System.Drawing.Color.Black;
            this.guna2Button7.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button7.ForeColor = System.Drawing.Color.White;
            this.guna2Button7.Location = new System.Drawing.Point(8, 272);
            this.guna2Button7.Margin = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.guna2Button7.Name = "guna2Button7";
            this.guna2Button7.Size = new System.Drawing.Size(133, 28);
            this.guna2Button7.TabIndex = 6;
            this.guna2Button7.Text = "جنايات أول";
            this.guna2Button7.Click += new System.EventHandler(this.guna2Button2_Click);
            // 
            // guna2Button6
            // 
            this.guna2Button6.BackColor = System.Drawing.Color.Transparent;
            this.guna2Button6.BorderRadius = 15;
            this.guna2Button6.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button6.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button6.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button6.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Button6.FillColor = System.Drawing.Color.Black;
            this.guna2Button6.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button6.ForeColor = System.Drawing.Color.White;
            this.guna2Button6.Location = new System.Drawing.Point(8, 228);
            this.guna2Button6.Margin = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.guna2Button6.Name = "guna2Button6";
            this.guna2Button6.Size = new System.Drawing.Size(133, 28);
            this.guna2Button6.TabIndex = 5;
            this.guna2Button6.Text = "غرامة مستأنف";
            this.guna2Button6.Click += new System.EventHandler(this.guna2Button2_Click);
            // 
            // guna2Button5
            // 
            this.guna2Button5.BackColor = System.Drawing.Color.Transparent;
            this.guna2Button5.BorderRadius = 15;
            this.guna2Button5.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button5.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button5.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button5.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Button5.FillColor = System.Drawing.Color.Black;
            this.guna2Button5.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button5.ForeColor = System.Drawing.Color.White;
            this.guna2Button5.Location = new System.Drawing.Point(8, 184);
            this.guna2Button5.Margin = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.guna2Button5.Name = "guna2Button5";
            this.guna2Button5.Size = new System.Drawing.Size(133, 28);
            this.guna2Button5.TabIndex = 4;
            this.guna2Button5.Text = "غرامة جزئي";
            this.guna2Button5.Click += new System.EventHandler(this.guna2Button2_Click);
            // 
            // guna2Button4
            // 
            this.guna2Button4.BackColor = System.Drawing.Color.Transparent;
            this.guna2Button4.BorderRadius = 15;
            this.guna2Button4.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button4.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button4.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button4.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Button4.FillColor = System.Drawing.Color.Black;
            this.guna2Button4.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button4.ForeColor = System.Drawing.Color.White;
            this.guna2Button4.Location = new System.Drawing.Point(8, 140);
            this.guna2Button4.Margin = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.guna2Button4.Name = "guna2Button4";
            this.guna2Button4.Size = new System.Drawing.Size(133, 28);
            this.guna2Button4.TabIndex = 3;
            this.guna2Button4.Text = "مستأنف";
            this.guna2Button4.Click += new System.EventHandler(this.guna2Button2_Click);
            // 
            // guna2Button3
            // 
            this.guna2Button3.BackColor = System.Drawing.Color.Transparent;
            this.guna2Button3.BorderRadius = 15;
            this.guna2Button3.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button3.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button3.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button3.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Button3.FillColor = System.Drawing.Color.Black;
            this.guna2Button3.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button3.ForeColor = System.Drawing.Color.White;
            this.guna2Button3.Location = new System.Drawing.Point(8, 96);
            this.guna2Button3.Margin = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.guna2Button3.Name = "guna2Button3";
            this.guna2Button3.Size = new System.Drawing.Size(133, 28);
            this.guna2Button3.TabIndex = 2;
            this.guna2Button3.Text = "أحكام جزئي";
            this.guna2Button3.Click += new System.EventHandler(this.guna2Button2_Click);
            // 
            // guna2Button2
            // 
            this.guna2Button2.BackColor = System.Drawing.Color.Transparent;
            this.guna2Button2.BorderRadius = 15;
            this.guna2Button2.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button2.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Button2.FillColor = System.Drawing.Color.Black;
            this.guna2Button2.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button2.ForeColor = System.Drawing.Color.White;
            this.guna2Button2.Location = new System.Drawing.Point(8, 52);
            this.guna2Button2.Margin = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.guna2Button2.Name = "guna2Button2";
            this.guna2Button2.Size = new System.Drawing.Size(133, 28);
            this.guna2Button2.TabIndex = 1;
            this.guna2Button2.Text = "تنفيذ";
            this.guna2Button2.Click += new System.EventHandler(this.guna2Button2_Click);
            // 
            // AddCrimeBtn
            // 
            this.AddCrimeBtn.BorderRadius = 15;
            this.AddCrimeBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.AddCrimeBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.AddCrimeBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.AddCrimeBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.AddCrimeBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AddCrimeBtn.FillColor = System.Drawing.Color.White;
            this.AddCrimeBtn.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddCrimeBtn.ForeColor = System.Drawing.Color.Black;
            this.AddCrimeBtn.Location = new System.Drawing.Point(8, 8);
            this.AddCrimeBtn.Margin = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.AddCrimeBtn.Name = "AddCrimeBtn";
            this.AddCrimeBtn.Size = new System.Drawing.Size(133, 28);
            this.AddCrimeBtn.TabIndex = 0;
            this.AddCrimeBtn.Text = "أضافة جديد";
            this.AddCrimeBtn.Click += new System.EventHandler(this.AddCrimeBtn_Click);
            // 
            // Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.guna2Panel2);
            this.Controls.Add(this.guna2Panel3);
            this.Controls.Add(this.guna2Panel1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Home";
            this.Size = new System.Drawing.Size(1123, 652);
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DeleteBtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.guna2Panel2.ResumeLayout(false);
            this.guna2Panel3.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        //private void InitializeComponent()
        //{
        //    this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
        //    this.DeleteBtn = new Guna.UI2.WinForms.Guna2CirclePictureBox();
        //    this.AdminDashBtn = new Guna.UI2.WinForms.Guna2Button();
        //    this.LogoutBtn = new Guna.UI2.WinForms.Guna2Button();
        //    this.Searchtxt = new Guna.UI2.WinForms.Guna2TextBox();
        //    this.label1 = new System.Windows.Forms.Label();
        //    this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
        //    this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
        //    this.archive1 = new Police_Station.Views.Archive();
        //    this.showData1 = new Police_Station.Views.ShowData();
        //    this.editCrime1 = new Police_Station.Views.EditCrime();
        //    this.developerDashboard1 = new Police_Station.Views.DeveloperDashboard();
        //    this.adminDashboard1 = new Police_Station.Views.AdminDashboard();
        //    this.addCrime1 = new Police_Station.Views.AddCrime();
        //    this.guna2Panel3 = new Guna.UI2.WinForms.Guna2Panel();
        //    this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
        //    this.guna2Button11 = new Guna.UI2.WinForms.Guna2Button();
        //    this.guna2Button10 = new Guna.UI2.WinForms.Guna2Button();
        //    this.guna2Button9 = new Guna.UI2.WinForms.Guna2Button();
        //    this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
        //    this.guna2Button8 = new Guna.UI2.WinForms.Guna2Button();
        //    this.guna2Button7 = new Guna.UI2.WinForms.Guna2Button();
        //    this.guna2Button6 = new Guna.UI2.WinForms.Guna2Button();
        //    this.guna2Button5 = new Guna.UI2.WinForms.Guna2Button();
        //    this.guna2Button4 = new Guna.UI2.WinForms.Guna2Button();
        //    this.guna2Button3 = new Guna.UI2.WinForms.Guna2Button();
        //    this.guna2Button2 = new Guna.UI2.WinForms.Guna2Button();
        //    this.AddCrimeBtn = new Guna.UI2.WinForms.Guna2Button();
        //    this.guna2Panel1.SuspendLayout();
        //    ((System.ComponentModel.ISupportInitialize)(this.DeleteBtn)).BeginInit();
        //    ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
        //    this.guna2Panel2.SuspendLayout();
        //    this.guna2Panel3.SuspendLayout();
        //    this.tableLayoutPanel1.SuspendLayout();
        //    this.SuspendLayout();

        //    // 
        //    // guna2Panel1 - Header Panel with Modern Gradient
        //    // 
        //    this.guna2Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
        //    this.guna2Panel1.Controls.Add(this.DeleteBtn);
        //    this.guna2Panel1.Controls.Add(this.AdminDashBtn);
        //    this.guna2Panel1.Controls.Add(this.LogoutBtn);
        //    this.guna2Panel1.Controls.Add(this.Searchtxt);
        //    this.guna2Panel1.Controls.Add(this.label1);
        //    this.guna2Panel1.Controls.Add(this.guna2PictureBox1);
        //    this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Top;
        //    this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
        //    this.guna2Panel1.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
        //    this.guna2Panel1.Name = "guna2Panel1";
        //    this.guna2Panel1.Size = new System.Drawing.Size(1400, 140);
        //    this.guna2Panel1.TabIndex = 0;
        //    //this.guna2Panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.guna2Panel1_Paint);

        //    // 
        //    // DeleteBtn - Enhanced Close Button
        //    // 
        //    this.DeleteBtn.Anchor = System.Windows.Forms.AnchorStyles.Top;
        //    this.DeleteBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
        //    this.DeleteBtn.Cursor = System.Windows.Forms.Cursors.Hand;
        //    this.DeleteBtn.Image = global::Police_Station.Properties.Resources.close;
        //    this.DeleteBtn.ImageRotate = 0F;
        //    this.DeleteBtn.Location = new System.Drawing.Point(450, 65);
        //    this.DeleteBtn.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
        //    this.DeleteBtn.Name = "DeleteBtn";
        //    this.DeleteBtn.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
        //    this.DeleteBtn.ShadowDecoration.Enabled = true;
        //    this.DeleteBtn.ShadowDecoration.Color = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
        //    this.DeleteBtn.Size = new System.Drawing.Size(35, 35);
        //    this.DeleteBtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        //    this.DeleteBtn.TabIndex = 6;
        //    this.DeleteBtn.TabStop = false;
        //    this.DeleteBtn.Visible = false;
        //    this.DeleteBtn.Click += new System.EventHandler(this.guna2CirclePictureBox1_Click);

        //    // 
        //    // AdminDashBtn - Modern Admin Button
        //    // 
        //    this.AdminDashBtn.BorderRadius = 20;
        //    this.AdminDashBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
        //    this.AdminDashBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
        //    this.AdminDashBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
        //    this.AdminDashBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
        //    this.AdminDashBtn.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
        //    this.AdminDashBtn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        //    this.AdminDashBtn.ForeColor = System.Drawing.Color.White;
        //    this.AdminDashBtn.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
        //    this.AdminDashBtn.Image = global::Police_Station.Properties.Resources.logout;
        //    this.AdminDashBtn.ImageSize = new System.Drawing.Size(24, 24);
        //    this.AdminDashBtn.Location = new System.Drawing.Point(220, 45);
        //    this.AdminDashBtn.Margin = new System.Windows.Forms.Padding(10, 10, 10, 10);
        //    this.AdminDashBtn.Name = "AdminDashBtn";
        //    this.AdminDashBtn.ShadowDecoration.Enabled = true;
        //    this.AdminDashBtn.ShadowDecoration.Color = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
        //    this.AdminDashBtn.Size = new System.Drawing.Size(180, 65);
        //    this.AdminDashBtn.TabIndex = 5;
        //    this.AdminDashBtn.Text = "لوحة التحكم";
        //    this.AdminDashBtn.Click += new System.EventHandler(this.AdminDashBtn_Click);

        //    // 
        //    // LogoutBtn - Enhanced Logout Button
        //    // 
        //    this.LogoutBtn.BorderRadius = 20;
        //    this.LogoutBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
        //    this.LogoutBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
        //    this.LogoutBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
        //    this.LogoutBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
        //    this.LogoutBtn.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
        //    this.LogoutBtn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        //    this.LogoutBtn.ForeColor = System.Drawing.Color.White;
        //    this.LogoutBtn.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
        //    this.LogoutBtn.Image = global::Police_Station.Properties.Resources.logout;
        //    this.LogoutBtn.ImageSize = new System.Drawing.Size(24, 24);
        //    this.LogoutBtn.Location = new System.Drawing.Point(15, 45);
        //    this.LogoutBtn.Margin = new System.Windows.Forms.Padding(10, 10, 10, 10);
        //    this.LogoutBtn.Name = "LogoutBtn";
        //    this.LogoutBtn.ShadowDecoration.Enabled = true;
        //    this.LogoutBtn.ShadowDecoration.Color = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
        //    this.LogoutBtn.Size = new System.Drawing.Size(190, 65);
        //    this.LogoutBtn.TabIndex = 4;
        //    this.LogoutBtn.Text = "تسجيل الخروج";
        //    this.LogoutBtn.Click += new System.EventHandler(this.LogoutBtn_Click);

        //    // 
        //    // Searchtxt - Modern Search Box
        //    // 
        //    this.Searchtxt.Anchor = System.Windows.Forms.AnchorStyles.Top;
        //    this.Searchtxt.BackColor = System.Drawing.Color.Transparent;
        //    this.Searchtxt.BorderRadius = 25;
        //    this.Searchtxt.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(195)))), ((int)(((byte)(199)))));
        //    this.Searchtxt.BorderThickness = 2;
        //    this.Searchtxt.Cursor = System.Windows.Forms.Cursors.IBeam;
        //    this.Searchtxt.DefaultText = "";
        //    this.Searchtxt.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
        //    this.Searchtxt.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
        //    this.Searchtxt.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
        //    this.Searchtxt.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
        //    this.Searchtxt.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
        //    this.Searchtxt.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        //    this.Searchtxt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
        //    this.Searchtxt.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
        //    this.Searchtxt.IconLeft = global::Police_Station.Properties.Resources.search;
        //    this.Searchtxt.IconLeftSize = new System.Drawing.Size(24, 24);
        //    this.Searchtxt.Location = new System.Drawing.Point(420, 45);
        //    this.Searchtxt.Margin = new System.Windows.Forms.Padding(4, 7, 4, 7);
        //    this.Searchtxt.Name = "Searchtxt";
        //    this.Searchtxt.PasswordChar = '\0';
        //    this.Searchtxt.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
        //    this.Searchtxt.PlaceholderText = "كلمة البحث";
        //    this.Searchtxt.SelectedText = "";
        //    this.Searchtxt.ShadowDecoration.Enabled = true;
        //    this.Searchtxt.ShadowDecoration.Color = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(195)))), ((int)(((byte)(199)))));
        //    this.Searchtxt.ShadowDecoration.Depth = 10;
        //    this.Searchtxt.Size = new System.Drawing.Size(350, 65);
        //    this.Searchtxt.TabIndex = 3;
        //    this.Searchtxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
        //    this.Searchtxt.TextChanged += new System.EventHandler(this.Searchtxt_TextChanged);
        //    this.Searchtxt.Enter += new System.EventHandler(this.Searchtxt_Enter);
        //    this.Searchtxt.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Searchtxt_KeyDown);
        //    this.Searchtxt.Leave += new System.EventHandler(this.Searchtxt_Leave);

        //    // 
        //    // label1 - Enhanced Title Label
        //    // 
        //    this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        //    this.label1.AutoSize = true;
        //    this.label1.BackColor = System.Drawing.Color.Transparent;
        //    this.label1.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        //    this.label1.ForeColor = System.Drawing.Color.White;
        //    this.label1.Location = new System.Drawing.Point(850, 55);
        //    this.label1.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
        //    this.label1.Name = "label1";
        //    this.label1.Size = new System.Drawing.Size(234, 45);
        //    this.label1.TabIndex = 2;
        //    this.label1.Text = "مركز شرطة الفتح";
        //    this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

        //    // 
        //    // guna2PictureBox1 - Enhanced Logo
        //    // 
        //    this.guna2PictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        //    this.guna2PictureBox1.Image = global::Police_Station.Properties.Resources.Egyptian_Police_Emblem_svg;
        //    this.guna2PictureBox1.ImageRotate = 0F;
        //    this.guna2PictureBox1.Location = new System.Drawing.Point(1250, 15);
        //    this.guna2PictureBox1.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
        //    this.guna2PictureBox1.Name = "guna2PictureBox1";
        //    this.guna2PictureBox1.ShadowDecoration.Enabled = true;
        //    this.guna2PictureBox1.ShadowDecoration.Color = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
        //    this.guna2PictureBox1.ShadowDecoration.Depth = 15;
        //    this.guna2PictureBox1.Size = new System.Drawing.Size(130, 110);
        //    this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        //    this.guna2PictureBox1.TabIndex = 0;
        //    this.guna2PictureBox1.TabStop = false;

        //    // 
        //    // guna2Panel2 - Main Content Panel
        //    // 
        //    this.guna2Panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
        //    this.guna2Panel2.Controls.Add(this.archive1);
        //    this.guna2Panel2.Controls.Add(this.showData1);
        //    this.guna2Panel2.Controls.Add(this.editCrime1);
        //    this.guna2Panel2.Controls.Add(this.developerDashboard1);
        //    this.guna2Panel2.Controls.Add(this.adminDashboard1);
        //    this.guna2Panel2.Controls.Add(this.addCrime1);
        //    this.guna2Panel2.Dock = System.Windows.Forms.DockStyle.Fill;
        //    this.guna2Panel2.Location = new System.Drawing.Point(0, 140);
        //    this.guna2Panel2.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
        //    this.guna2Panel2.Name = "guna2Panel2";
        //    this.guna2Panel2.Padding = new System.Windows.Forms.Padding(15);
        //    this.guna2Panel2.Size = new System.Drawing.Size(1200, 650);
        //    this.guna2Panel2.TabIndex = 1;

        //    // Archive Control
        //    this.archive1.Dock = System.Windows.Forms.DockStyle.Fill;
        //    this.archive1.Location = new System.Drawing.Point(15, 15);
        //    this.archive1.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
        //    this.archive1.Name = "archive1";
        //    this.archive1.Size = new System.Drawing.Size(1170, 620);
        //    this.archive1.TabIndex = 5;

        //    // ShowData Control
        //    this.showData1.Dock = System.Windows.Forms.DockStyle.Fill;
        //    this.showData1.Location = new System.Drawing.Point(15, 15);
        //    this.showData1.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
        //    this.showData1.Name = "showData1";
        //    this.showData1.Size = new System.Drawing.Size(1170, 620);
        //    this.showData1.TabIndex = 3;

        //    // EditCrime Control
        //    this.editCrime1.CrimeAddress = "";
        //    this.editCrime1.CrimeId = 0;
        //    this.editCrime1.CrimeName = null;
        //    this.editCrime1.CrimeSSN = null;
        //    this.editCrime1.CrimeType = "";
        //    this.editCrime1.currFile = null;
        //    this.editCrime1.Dock = System.Windows.Forms.DockStyle.Fill;
        //    this.editCrime1.Location = new System.Drawing.Point(15, 15);
        //    this.editCrime1.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
        //    this.editCrime1.Name = "editCrime1";
        //    this.editCrime1.Size = new System.Drawing.Size(1170, 620);
        //    this.editCrime1.TabIndex = 4;

        //    // DeveloperDashboard Control
        //    this.developerDashboard1.Dock = System.Windows.Forms.DockStyle.Fill;
        //    this.developerDashboard1.Location = new System.Drawing.Point(15, 15);
        //    this.developerDashboard1.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
        //    this.developerDashboard1.Name = "developerDashboard1";
        //    this.developerDashboard1.Size = new System.Drawing.Size(1170, 620);
        //    this.developerDashboard1.TabIndex = 2;

        //    // AdminDashboard Control
        //    this.adminDashboard1.Dock = System.Windows.Forms.DockStyle.Fill;
        //    this.adminDashboard1.Location = new System.Drawing.Point(15, 15);
        //    this.adminDashboard1.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
        //    this.adminDashboard1.Name = "adminDashboard1";
        //    this.adminDashboard1.Size = new System.Drawing.Size(1170, 620);
        //    this.adminDashboard1.TabIndex = 1;

        //    // AddCrime Control
        //    this.addCrime1.Dock = System.Windows.Forms.DockStyle.Fill;
        //    this.addCrime1.Location = new System.Drawing.Point(15, 15);
        //    this.addCrime1.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
        //    this.addCrime1.Name = "addCrime1";
        //    this.addCrime1.Size = new System.Drawing.Size(1170, 620);
        //    this.addCrime1.TabIndex = 0;

        //    // 
        //    // guna2Panel3 - Sidebar Panel
        //    // 
        //    this.guna2Panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
        //    this.guna2Panel3.Controls.Add(this.tableLayoutPanel1);
        //    this.guna2Panel3.Dock = System.Windows.Forms.DockStyle.Right;
        //    this.guna2Panel3.Location = new System.Drawing.Point(1200, 140);
        //    this.guna2Panel3.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
        //    this.guna2Panel3.Name = "guna2Panel3";
        //    this.guna2Panel3.Padding = new System.Windows.Forms.Padding(15);
        //    this.guna2Panel3.Size = new System.Drawing.Size(200, 650);
        //    this.guna2Panel3.TabIndex = 2;

        //    // 
        //    // tableLayoutPanel1 - Enhanced Navigation Layout
        //    // 
        //    this.tableLayoutPanel1.ColumnCount = 1;
        //    this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        //    this.tableLayoutPanel1.Controls.Add(this.guna2Button11, 0, 10);
        //    this.tableLayoutPanel1.Controls.Add(this.guna2Button10, 0, 11);
        //    this.tableLayoutPanel1.Controls.Add(this.guna2Button9, 0, 9);
        //    this.tableLayoutPanel1.Controls.Add(this.guna2Button1, 0, 8);
        //    this.tableLayoutPanel1.Controls.Add(this.guna2Button8, 0, 7);
        //    this.tableLayoutPanel1.Controls.Add(this.guna2Button7, 0, 6);
        //    this.tableLayoutPanel1.Controls.Add(this.guna2Button6, 0, 5);
        //    this.tableLayoutPanel1.Controls.Add(this.guna2Button5, 0, 4);
        //    this.tableLayoutPanel1.Controls.Add(this.guna2Button4, 0, 3);
        //    this.tableLayoutPanel1.Controls.Add(this.guna2Button3, 0, 2);
        //    this.tableLayoutPanel1.Controls.Add(this.guna2Button2, 0, 1);
        //    this.tableLayoutPanel1.Controls.Add(this.AddCrimeBtn, 0, 0);
        //    this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
        //    this.tableLayoutPanel1.Location = new System.Drawing.Point(15, 15);
        //    this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
        //    this.tableLayoutPanel1.Name = "tableLayoutPanel1";
        //    this.tableLayoutPanel1.RowCount = 12;
        //    // Enhanced row styles for better scalability
        //    this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
        //    this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
        //    this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
        //    this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
        //    this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
        //    this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
        //    this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
        //    this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
        //    this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
        //    this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
        //    this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
        //    this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
        //    this.tableLayoutPanel1.Size = new System.Drawing.Size(170, 620);
        //    this.tableLayoutPanel1.TabIndex = 0;

        //    // Enhanced Navigation Buttons with Modern Design
        //    this.SetupNavigationButton(this.AddCrimeBtn, "أضافة جديد",
        //        System.Drawing.Color.FromArgb(46, 204, 113),
        //        System.Drawing.Color.FromArgb(39, 174, 96));
        //    this.AddCrimeBtn.Dock = System.Windows.Forms.DockStyle.Fill;
        //    this.AddCrimeBtn.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
        //    this.AddCrimeBtn.Name = "AddCrimeBtn";
        //    this.AddCrimeBtn.TabIndex = 0;
        //    this.AddCrimeBtn.Click += new System.EventHandler(this.AddCrimeBtn_Click);

        //    this.SetupNavigationButton(this.guna2Button2, "تنفيذ",
        //        System.Drawing.Color.FromArgb(155, 89, 182),
        //        System.Drawing.Color.FromArgb(142, 68, 173));
        //    this.guna2Button2.Dock = System.Windows.Forms.DockStyle.Fill;
        //    this.guna2Button2.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
        //    this.guna2Button2.Name = "guna2Button2";
        //    this.guna2Button2.TabIndex = 1;
        //    this.guna2Button2.Click += new System.EventHandler(this.guna2Button2_Click);

        //}

        #endregion

        private void SetupNavigationButton(Guna.UI2.WinForms.Guna2Button button, string text, Color fillColor, Color hoverColor)
        {
            button.Text = text;
            button.FillColor = fillColor;
            button.HoverState.FillColor = hoverColor;

            // Optional: set other styling here
            button.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button.ForeColor = Color.White;
            button.BorderRadius = 10;
        }

        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel3;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2TextBox Searchtxt;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private Guna.UI2.WinForms.Guna2Button guna2Button7;
        private Guna.UI2.WinForms.Guna2Button guna2Button6;
        private Guna.UI2.WinForms.Guna2Button guna2Button5;
        private Guna.UI2.WinForms.Guna2Button guna2Button4;
        private Guna.UI2.WinForms.Guna2Button guna2Button3;
        private Guna.UI2.WinForms.Guna2Button guna2Button2;
        private Guna.UI2.WinForms.Guna2Button AddCrimeBtn;
        private Guna.UI2.WinForms.Guna2Button LogoutBtn;
        private Guna.UI2.WinForms.Guna2Button guna2Button8;
        private AdminDashboard adminDashboard1;
        private AddCrime addCrime1;
        public DeveloperDashboard developerDashboard1;
        public EditCrime editCrime1;
        public ShowData showData1;
        public Guna.UI2.WinForms.Guna2Button AdminDashBtn;
        private Guna.UI2.WinForms.Guna2Button guna2Button9;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Guna.UI2.WinForms.Guna2Button guna2Button10;
        private Guna.UI2.WinForms.Guna2Button guna2Button11;
        private Guna.UI2.WinForms.Guna2CirclePictureBox DeleteBtn;
        public Archive archive1;
        public Guna.UI2.WinForms.Guna2Panel guna2Panel1;
    }
}
