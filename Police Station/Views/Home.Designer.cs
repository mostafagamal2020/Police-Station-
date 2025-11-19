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
            this.searchPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.clearSearchBtn = new Guna.UI2.WinForms.Guna2Button();
            this.executeSearchBtn = new Guna.UI2.WinForms.Guna2Button();
            this.caseNumber = new Guna.UI2.WinForms.Guna2TextBox();
            this.caseNumberLabel = new System.Windows.Forms.Label();
            this.casesCount = new Guna.UI2.WinForms.Guna2TextBox();
            this.casesCountLabel = new System.Windows.Forms.Label();
            this.searchFilter = new Guna.UI2.WinForms.Guna2TextBox();
            this.searchFilterLabel = new System.Windows.Forms.Label();
            this.Type = new Guna.UI2.WinForms.Guna2ComboBox();
            this.Searchtxt = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2Button12 = new Guna.UI2.WinForms.Guna2Button();
            this.DeleteBtn = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.AdminDashBtn = new Guna.UI2.WinForms.Guna2Button();
            this.LogoutBtn = new Guna.UI2.WinForms.Guna2Button();
            this.label1 = new System.Windows.Forms.Label();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.PrintSearchBtn = new Guna.UI2.WinForms.Guna2Button();
            this.ImportExcelBtn = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.archive1 = new Police_Station.Views.Archive();
            this.showData1 = new Police_Station.Views.ShowData();
            this.editCrime1 = new Police_Station.Views.EditCrime();
            this.developerDashboard1 = new Police_Station.Views.DeveloperDashboard();
            this.adminDashboard1 = new Police_Station.Views.AdminDashboard();
            this.addCrime1 = new Police_Station.Views.AddCrime();
            this.detection = new Police_Station.Views.Detection();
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
            this.progressBarImport = new System.Windows.Forms.ProgressBar();
            this.lblCount = new System.Windows.Forms.Label();
            this.lblProgress = new System.Windows.Forms.Label();
            this.OtherTypesComboBox = new Guna.UI2.WinForms.Guna2ComboBox();
            this.guna2Panel1.SuspendLayout();
            this.searchPanel.SuspendLayout();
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
            //this.guna2Panel1.Controls.Add(this.lblCount);           // Add this
            //this.guna2Panel1.Controls.Add(this.lblProgress);        // Add this
            //this.guna2Panel1.Controls.Add(this.progressBarImport);  // Add this
            this.guna2Panel1.Controls.Add(this.searchPanel);
            this.guna2Panel1.Controls.Add(this.ImportExcelBtn);
            this.guna2Panel1.Controls.Add(this.guna2Button12);
            this.guna2Panel1.Controls.Add(this.DeleteBtn);
            this.guna2Panel1.Controls.Add(this.AdminDashBtn);
            this.guna2Panel1.Controls.Add(this.LogoutBtn);
            this.guna2Panel1.Controls.Add(this.label1);
            this.guna2Panel1.Controls.Add(this.guna2PictureBox1);
            this.guna2Panel1.Controls.Add(this.PrintSearchBtn);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(1497, 230);
            this.guna2Panel1.TabIndex = 0;


            //
            // 
            // progressBarImport
            // 
            this.progressBarImport.Location = new System.Drawing.Point(400, 400);
            this.progressBarImport.Name = "progressBarImport";
            this.progressBarImport.Size = new System.Drawing.Size(600, 23);
            this.progressBarImport.TabIndex = 21;
            this.progressBarImport.Visible = false;
            this.progressBarImport.BackColor = System.Drawing.Color.Black;

            // 
            // lblProgress
            // 
            this.lblProgress.AutoSize = true;
            this.lblProgress.BackColor = System.Drawing.Color.Black;
            this.lblProgress.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblProgress.ForeColor = System.Drawing.Color.White;
            this.lblProgress.Location = new System.Drawing.Point(1010, 400);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Size = new System.Drawing.Size(35, 23);
            this.lblProgress.TabIndex = 22;
            this.lblProgress.Text = "0%";
            this.lblProgress.Visible = false;
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.BackColor = System.Drawing.Color.Black;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCount.ForeColor = System.Drawing.Color.White;
            this.lblCount.Location = new System.Drawing.Point(850, 135);
            this.lblCount.Name = "lblCount";
            this.lblCount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblCount.Size = new System.Drawing.Size(100, 20);
            this.lblCount.TabIndex = 23;
            this.lblCount.Text = "تم رفع 0 من 0";
            this.lblCount.Visible = false;
            // 
            // searchPanel
            // 
            this.searchPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.searchPanel.BorderRadius = 20;
            this.searchPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(210)))), ((int)(((byte)(220)))));
            this.searchPanel.BorderThickness = 2;
            this.searchPanel.Controls.Add(this.clearSearchBtn);
            this.searchPanel.Controls.Add(this.executeSearchBtn);
            this.searchPanel.Controls.Add(this.caseNumber);
            this.searchPanel.Controls.Add(this.caseNumberLabel);
            this.searchPanel.Controls.Add(this.casesCount);
            this.searchPanel.Controls.Add(this.casesCountLabel);
            this.searchPanel.Controls.Add(this.searchFilter);
            this.searchPanel.Controls.Add(this.searchFilterLabel);
            this.searchPanel.Controls.Add(this.Type);
            this.searchPanel.Controls.Add(this.Searchtxt);
            this.searchPanel.Location = new System.Drawing.Point(200, 100);
            this.searchPanel.Name = "searchPanel";
            this.searchPanel.ShadowDecoration.Enabled = true;
            this.searchPanel.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(5);
            this.searchPanel.Size = new System.Drawing.Size(1450, 120);
            this.searchPanel.TabIndex = 20;
            // 
            // clearSearchBtn
            // 
            this.clearSearchBtn.BorderRadius = 12;
            this.clearSearchBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.clearSearchBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.clearSearchBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.clearSearchBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.clearSearchBtn.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.clearSearchBtn.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.clearSearchBtn.ForeColor = System.Drawing.Color.White;
            this.clearSearchBtn.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.clearSearchBtn.Image = global::Police_Station.Properties.Resources.close;
            this.clearSearchBtn.ImageSize = new System.Drawing.Size(20, 20);
            this.clearSearchBtn.Location = new System.Drawing.Point(20, 55);
            this.clearSearchBtn.Name = "clearSearchBtn";
            this.clearSearchBtn.Size = new System.Drawing.Size(150, 45);
            this.clearSearchBtn.TabIndex = 6;
            this.clearSearchBtn.Text = "مسح";
            this.clearSearchBtn.Click += new System.EventHandler(this.clearSearchBtn_Click);
            // 
            // executeSearchBtn
            // 
            this.executeSearchBtn.BorderRadius = 12;
            this.executeSearchBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.executeSearchBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.executeSearchBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.executeSearchBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.executeSearchBtn.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.executeSearchBtn.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.executeSearchBtn.ForeColor = System.Drawing.Color.White;
            this.executeSearchBtn.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(130)))), ((int)(((byte)(116)))));
            this.executeSearchBtn.Image = global::Police_Station.Properties.Resources.search1;
            this.executeSearchBtn.ImageSize = new System.Drawing.Size(24, 24);
            this.executeSearchBtn.Location = new System.Drawing.Point(180, 55);
            this.executeSearchBtn.Name = "executeSearchBtn";
            this.executeSearchBtn.Size = new System.Drawing.Size(150, 45);
            this.executeSearchBtn.TabIndex = 5;
            this.executeSearchBtn.Text = "بحث";
            this.executeSearchBtn.Click += new System.EventHandler(this.executeSearchBtn_Click);
            // 
            // caseNumber
            // 
            this.caseNumber.BackColor = System.Drawing.Color.Transparent;
            this.caseNumber.BorderRadius = 12;
            this.caseNumber.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.caseNumber.BorderThickness = 2;
            this.caseNumber.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.caseNumber.DefaultText = "";
            this.caseNumber.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.caseNumber.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.caseNumber.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.caseNumber.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.caseNumber.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.caseNumber.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.caseNumber.ForeColor = System.Drawing.Color.Black;
            this.caseNumber.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.caseNumber.Location = new System.Drawing.Point(350, 55);
            this.caseNumber.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.caseNumber.Name = "caseNumber";
            this.caseNumber.PasswordChar = '\0';
            this.caseNumber.PlaceholderText = "رقم الحصر";
            this.caseNumber.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.caseNumber.SelectedText = "";
            this.caseNumber.Size = new System.Drawing.Size(120, 45);
            this.caseNumber.TabIndex = 4;
            this.caseNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.caseNumber.KeyDown += new System.Windows.Forms.KeyEventHandler(this.caseNumber_KeyDown);
            // 
            // caseNumberLabel
            // 
            this.caseNumberLabel.AutoSize = true;
            this.caseNumberLabel.BackColor = System.Drawing.Color.White;
            this.caseNumberLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.caseNumberLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(34)))), ((int)(((byte)(104)))));
            this.caseNumberLabel.Location = new System.Drawing.Point(390, 30);
            this.caseNumberLabel.Name = "caseNumberLabel";
            this.caseNumberLabel.Size = new System.Drawing.Size(68, 20);
            this.caseNumberLabel.TabIndex = 16;
            this.caseNumberLabel.Text = "رقم الحصر";
            // 
            // casesCount
            // 
            this.casesCount.BackColor = System.Drawing.Color.Transparent;
            this.casesCount.BorderRadius = 12;
            this.casesCount.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.casesCount.BorderThickness = 2;
            this.casesCount.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.casesCount.DefaultText = "";
            this.casesCount.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.casesCount.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.casesCount.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.casesCount.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.casesCount.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.casesCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.casesCount.ForeColor = System.Drawing.Color.Black;
            this.casesCount.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.casesCount.Location = new System.Drawing.Point(490, 55);
            this.casesCount.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.casesCount.Name = "casesCount";
            this.casesCount.PasswordChar = '\0';
            this.casesCount.PlaceholderText = "العدد";
            this.casesCount.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.casesCount.SelectedText = "";
            this.casesCount.Size = new System.Drawing.Size(110, 45);
            this.casesCount.TabIndex = 3;
            this.casesCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.casesCount.KeyDown += new System.Windows.Forms.KeyEventHandler(this.caseCount_KeyDown);
            // 
            // casesCountLabel
            // 
            this.casesCountLabel.AutoSize = true;
            this.casesCountLabel.BackColor = System.Drawing.Color.White;
            this.casesCountLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.casesCountLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(34)))), ((int)(((byte)(104)))));
            this.casesCountLabel.Location = new System.Drawing.Point(510, 30);
            this.casesCountLabel.Name = "casesCountLabel";
            this.casesCountLabel.Size = new System.Drawing.Size(78, 20);
            this.casesCountLabel.TabIndex = 2;
            this.casesCountLabel.Text = "عدد الأحكام";
            // 
            // searchFilter
            // 
            this.searchFilter.BackColor = System.Drawing.Color.Transparent;
            this.searchFilter.BorderRadius = 12;
            this.searchFilter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.searchFilter.BorderThickness = 2;
            this.searchFilter.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.searchFilter.DefaultText = "";
            this.searchFilter.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.searchFilter.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.searchFilter.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.searchFilter.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.searchFilter.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.searchFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.searchFilter.ForeColor = System.Drawing.Color.Black;
            this.searchFilter.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.searchFilter.Location = new System.Drawing.Point(620, 55);
            this.searchFilter.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.searchFilter.Name = "searchFilter";
            this.searchFilter.PasswordChar = '\0';
            this.searchFilter.PlaceholderText = "أدخل العنوان";
            this.searchFilter.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.searchFilter.SelectedText = "";
            this.searchFilter.Size = new System.Drawing.Size(150, 45);
            this.searchFilter.TabIndex = 2;
            this.searchFilter.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.searchFilter.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Searchfilter_KeyDown);
            // 
            // searchFilterLabel
            // 
            this.searchFilterLabel.AutoSize = true;
            this.searchFilterLabel.BackColor = System.Drawing.Color.White;
            this.searchFilterLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.searchFilterLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(34)))), ((int)(((byte)(104)))));
            this.searchFilterLabel.Location = new System.Drawing.Point(680, 30);
            this.searchFilterLabel.Name = "searchFilterLabel";
            this.searchFilterLabel.Size = new System.Drawing.Size(56, 20);
            this.searchFilterLabel.TabIndex = 2;
            this.searchFilterLabel.Text = "العنوان";
            this.Searchtxt.Cursor = System.Windows.Forms.Cursors.IBeam;
            // 
            // Type
            // 
            this.Type.BackColor = System.Drawing.Color.Transparent;
            this.Type.BorderRadius = 12;
            this.Type.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.Type.BorderThickness = 2;
            this.Type.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.Type.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Type.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.Type.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.Type.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.Type.ForeColor = System.Drawing.Color.Black;
            this.Type.ItemHeight = 30;
            this.Type.Items.AddRange(new object[] {
            "",
            "الجنايات الاقتصادية",
            "جزئي",
            "مستأنف",
            "الغرامات الجزئية",
            "الغرامات الاستئنافية",
            "الجنايات",
            "الجنايات السايرة",
            "احكام الاحداث",
            "أحداث مستأنف",
            "جنح أ.د.ط",
            "احكام الاسرة",
            "الضبط والاحضار",
            "جنايات عسكرية",
            "الجنود الهاربين",
            "الاحكام الاقتصادية",
            "المطالبات",
            "المخالفات",
            "النقض",
            "جنايات الاحداث",
            "غرامات ا.د.ط"});
            this.Type.Location = new System.Drawing.Point(790, 55);
            this.Type.Margin = new System.Windows.Forms.Padding(10, 10, 10, 5);
            this.Type.Name = "Type";
            this.Type.Size = new System.Drawing.Size(260, 36);
            this.Type.TabIndex = 1;
            // 
            // Searchtxt
            // 
            this.Searchtxt.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Searchtxt.BackColor = System.Drawing.Color.Transparent;
            this.Searchtxt.BorderRadius = 12;
            this.Searchtxt.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.Searchtxt.BorderThickness = 2;
            this.Searchtxt.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Searchtxt.DefaultText = "";
            this.Searchtxt.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.Searchtxt.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.Searchtxt.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.Searchtxt.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.Searchtxt.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.Searchtxt.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.Searchtxt.ForeColor = System.Drawing.Color.Black;
            this.Searchtxt.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.Searchtxt.IconLeft = global::Police_Station.Properties.Resources.search;
            this.Searchtxt.Location = new System.Drawing.Point(1070, 55);
            this.Searchtxt.Margin = new System.Windows.Forms.Padding(4, 7, 4, 7);
            this.Searchtxt.Name = "Searchtxt";
            this.Searchtxt.PasswordChar = '\0';
            this.Searchtxt.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.Searchtxt.PlaceholderText = "ابحث بالاسم...";
            this.Searchtxt.SelectedText = "";
            this.Searchtxt.Size = new System.Drawing.Size(350, 45);
            this.Searchtxt.TabIndex = 0;
            this.Searchtxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.Searchtxt.TextChanged += new System.EventHandler(this.Searchtxt_TextChanged);
            this.Searchtxt.Enter += new System.EventHandler(this.Searchtxt_Enter);
            this.Searchtxt.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Searchtxt_KeyDown);
            this.Searchtxt.Leave += new System.EventHandler(this.Searchtxt_Leave);
            // 
            // ImportExcelBtn
            // 
            this.ImportExcelBtn.BorderRadius = 15;
            this.ImportExcelBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.ImportExcelBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.ImportExcelBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.ImportExcelBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.ImportExcelBtn.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.ImportExcelBtn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.ImportExcelBtn.ForeColor = System.Drawing.Color.White;
            this.ImportExcelBtn.Image = global::Police_Station.Properties.Resources.search1;
            this.ImportExcelBtn.Location = new System.Drawing.Point(773, 12);
            this.ImportExcelBtn.Margin = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.ImportExcelBtn.Name = "ImportExcelBtn";
            this.ImportExcelBtn.Size = new System.Drawing.Size(187, 81);
            this.ImportExcelBtn.TabIndex = 14;
            this.ImportExcelBtn.Text = "استيراد Excel";
            this.ImportExcelBtn.Click += new System.EventHandler(this.ImportExcelBtn_Click);
            // 
            // guna2Button12
            // 
            this.guna2Button12.BorderRadius = 15;
            this.guna2Button12.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button12.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button12.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button12.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button12.FillColor = System.Drawing.Color.White;
            this.guna2Button12.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold);
            this.guna2Button12.ForeColor = System.Drawing.Color.Black;
            this.guna2Button12.Image = global::Police_Station.Properties.Resources.search1;
            this.guna2Button12.Location = new System.Drawing.Point(193, 12);
            this.guna2Button12.Margin = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.guna2Button12.Name = "guna2Button12";
            this.guna2Button12.Size = new System.Drawing.Size(187, 81);
            this.guna2Button12.TabIndex = 7;
            this.guna2Button12.Text = "الكشف";
            this.guna2Button12.Click += new System.EventHandler(this.guna2Button12_Click);
            // 
            // DeleteBtn
            // 
            this.DeleteBtn.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.DeleteBtn.BackColor = System.Drawing.Color.White;
            this.DeleteBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.DeleteBtn.Image = global::Police_Station.Properties.Resources.close;
            this.DeleteBtn.ImageRotate = 0F;
            this.DeleteBtn.Location = new System.Drawing.Point(1200, 50);
            this.DeleteBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.DeleteBtn.Name = "DeleteBtn";
            this.DeleteBtn.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.DeleteBtn.Size = new System.Drawing.Size(35, 34);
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
            this.AdminDashBtn.Location = new System.Drawing.Point(390, 11);
            this.AdminDashBtn.Margin = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.AdminDashBtn.Name = "AdminDashBtn";
            this.AdminDashBtn.Size = new System.Drawing.Size(173, 82);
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
            this.LogoutBtn.Location = new System.Drawing.Point(0, 12);
            this.LogoutBtn.Margin = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.LogoutBtn.Name = "LogoutBtn";
            this.LogoutBtn.Size = new System.Drawing.Size(188, 81);
            this.LogoutBtn.TabIndex = 4;
            this.LogoutBtn.Text = "تسجيل الخروج";
            this.LogoutBtn.Click += new System.EventHandler(this.LogoutBtn_Click);
            // 
            // PrintSearchBtn
            // 
            this.PrintSearchBtn.BorderRadius = 15;
            this.PrintSearchBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.PrintSearchBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.PrintSearchBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.PrintSearchBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.PrintSearchBtn.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.PrintSearchBtn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.PrintSearchBtn.ForeColor = System.Drawing.Color.White;
            this.PrintSearchBtn.Location = new System.Drawing.Point(573, 12);
            this.PrintSearchBtn.Margin = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.PrintSearchBtn.Name = "PrintSearchBtn";
            this.PrintSearchBtn.Size = new System.Drawing.Size(187, 81);
            this.PrintSearchBtn.TabIndex = 13;
            this.PrintSearchBtn.Text = "طباعة النتائج";
            this.PrintSearchBtn.Visible = false;
            this.PrintSearchBtn.Click += new System.EventHandler(this.PrintSearchBtn_Click);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(980, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(397, 67);
            this.label1.TabIndex = 2;
            this.label1.Text = "مركز شرطة ديروط";
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2PictureBox1.Image = global::Police_Station.Properties.Resources.Egyptian_Police_Emblem_svg;
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(1380, 11);
            this.guna2PictureBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(100, 80);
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
            this.guna2Panel2.Controls.Add(this.detection);
            this.guna2Panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel2.Location = new System.Drawing.Point(0, 230);
            this.guna2Panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(1298, 572);
            this.guna2Panel2.TabIndex = 1;
            // 
            // archive1
            // 
            this.archive1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.archive1.Location = new System.Drawing.Point(0, 0);
            this.archive1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.archive1.Name = "archive1";
            this.archive1.Size = new System.Drawing.Size(1298, 572);
            this.archive1.TabIndex = 5;
            // 
            // showData1
            // 
            this.showData1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.showData1.Location = new System.Drawing.Point(0, 0);
            this.showData1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.showData1.Name = "showData1";
            this.showData1.Size = new System.Drawing.Size(1298, 572);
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
            this.editCrime1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.editCrime1.Name = "editCrime1";
            this.editCrime1.Size = new System.Drawing.Size(1298, 572);
            this.editCrime1.TabIndex = 4;
            // 
            // developerDashboard1
            // 
            this.developerDashboard1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.developerDashboard1.Location = new System.Drawing.Point(0, 0);
            this.developerDashboard1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.developerDashboard1.Name = "developerDashboard1";
            this.developerDashboard1.Size = new System.Drawing.Size(1298, 572);
            this.developerDashboard1.TabIndex = 2;
            // 
            // adminDashboard1
            // 
            this.adminDashboard1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.adminDashboard1.Location = new System.Drawing.Point(0, 0);
            this.adminDashboard1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.adminDashboard1.Name = "adminDashboard1";
            this.adminDashboard1.Size = new System.Drawing.Size(1298, 572);
            this.adminDashboard1.TabIndex = 1;
            // 
            // addCrime1
            // 
            this.addCrime1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.addCrime1.Location = new System.Drawing.Point(0, 0);
            this.addCrime1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.addCrime1.Name = "addCrime1";
            this.addCrime1.Size = new System.Drawing.Size(1298, 572);
            this.addCrime1.TabIndex = 0;
            // 
            // detection
            // 
            this.detection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.detection.Location = new System.Drawing.Point(0, 0);
            this.detection.Name = "detection";
            this.detection.Size = new System.Drawing.Size(1298, 572);
            this.detection.TabIndex = 6;
            // 
            // guna2Panel3
            // 
            this.guna2Panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(34)))), ((int)(((byte)(104)))));
            this.guna2Panel3.Controls.Add(this.tableLayoutPanel1);
            this.guna2Panel3.Dock = System.Windows.Forms.DockStyle.Right;
            this.guna2Panel3.Location = new System.Drawing.Point(1298, 230);
            this.guna2Panel3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.Size = new System.Drawing.Size(199, 572);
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
            this.tableLayoutPanel1.Controls.Add(this.OtherTypesComboBox, 0, 11);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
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
            this.tableLayoutPanel1.Size = new System.Drawing.Size(199, 572);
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
            this.guna2Button11.Location = new System.Drawing.Point(11, 476);
            this.guna2Button11.Margin = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.guna2Button11.Name = "guna2Button11";
            this.guna2Button11.Size = new System.Drawing.Size(177, 27);
            this.guna2Button11.TabIndex = 11;
            this.guna2Button11.Text = "جنح أ.د.ط";
            this.guna2Button11.Click += new System.EventHandler(this.guna2Button2_Click);
            // 
            // guna2Button10
            // 
            this.guna2Button10.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.guna2Button10.ForeColor = System.Drawing.Color.White;
            this.guna2Button10.Location = new System.Drawing.Point(3, 550);
            this.guna2Button10.Name = "guna2Button10";
            this.guna2Button10.Size = new System.Drawing.Size(180, 19);
            this.guna2Button10.TabIndex = 12;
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
            this.guna2Button9.Location = new System.Drawing.Point(11, 429);
            this.guna2Button9.Margin = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.guna2Button9.Name = "guna2Button9";
            this.guna2Button9.Size = new System.Drawing.Size(177, 27);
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
            this.guna2Button1.Location = new System.Drawing.Point(11, 382);
            this.guna2Button1.Margin = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.Size = new System.Drawing.Size(177, 27);
            this.guna2Button1.TabIndex = 8;
            this.guna2Button1.Text = "احكام الاحداث";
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
            this.guna2Button8.Location = new System.Drawing.Point(11, 335);
            this.guna2Button8.Margin = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.guna2Button8.Name = "guna2Button8";
            this.guna2Button8.Size = new System.Drawing.Size(177, 27);
            this.guna2Button8.TabIndex = 7;
            this.guna2Button8.Text = "الجنايات السايرة";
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
            this.guna2Button7.Location = new System.Drawing.Point(11, 288);
            this.guna2Button7.Margin = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.guna2Button7.Name = "guna2Button7";
            this.guna2Button7.Size = new System.Drawing.Size(177, 27);
            this.guna2Button7.TabIndex = 6;
            this.guna2Button7.Text = "الجنايات";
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
            this.guna2Button6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button6.ForeColor = System.Drawing.Color.White;
            this.guna2Button6.Location = new System.Drawing.Point(11, 241);
            this.guna2Button6.Margin = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.guna2Button6.Name = "guna2Button6";
            this.guna2Button6.Size = new System.Drawing.Size(177, 27);
            this.guna2Button6.TabIndex = 5;
            this.guna2Button6.Text = "الغرامات الاستئنافية";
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
            this.guna2Button5.Location = new System.Drawing.Point(11, 194);
            this.guna2Button5.Margin = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.guna2Button5.Name = "guna2Button5";
            this.guna2Button5.Size = new System.Drawing.Size(177, 27);
            this.guna2Button5.TabIndex = 4;
            this.guna2Button5.Text = "الغرامات الجزئية";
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
            this.guna2Button4.Location = new System.Drawing.Point(11, 147);
            this.guna2Button4.Margin = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.guna2Button4.Name = "guna2Button4";
            this.guna2Button4.Size = new System.Drawing.Size(177, 27);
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
            this.guna2Button3.Location = new System.Drawing.Point(11, 100);
            this.guna2Button3.Margin = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.guna2Button3.Name = "guna2Button3";
            this.guna2Button3.Size = new System.Drawing.Size(177, 27);
            this.guna2Button3.TabIndex = 2;
            this.guna2Button3.Text = "جزئي";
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
            this.guna2Button2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button2.ForeColor = System.Drawing.Color.White;
            this.guna2Button2.Location = new System.Drawing.Point(11, 53);
            this.guna2Button2.Margin = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.guna2Button2.Name = "guna2Button2";
            this.guna2Button2.Size = new System.Drawing.Size(177, 27);
            this.guna2Button2.TabIndex = 1;
            this.guna2Button2.Text = "الجنايات الاقتصادية";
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
            this.AddCrimeBtn.Location = new System.Drawing.Point(11, 10);
            this.AddCrimeBtn.Margin = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.AddCrimeBtn.Name = "AddCrimeBtn";
            this.AddCrimeBtn.Size = new System.Drawing.Size(177, 23);
            this.AddCrimeBtn.TabIndex = 0;
            this.AddCrimeBtn.Text = "أضافة جديد";
            this.AddCrimeBtn.Click += new System.EventHandler(this.AddCrimeBtn_Click);
            // 
            // OtherTypesComboBox
            // 
            this.OtherTypesComboBox.BackColor = System.Drawing.Color.Transparent;
            this.OtherTypesComboBox.BorderRadius = 15;
            this.OtherTypesComboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.OtherTypesComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.OtherTypesComboBox.DropDownHeight = 300;
            this.OtherTypesComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.OtherTypesComboBox.FillColor = System.Drawing.Color.Black;
            this.OtherTypesComboBox.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.OtherTypesComboBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.OtherTypesComboBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.OtherTypesComboBox.ForeColor = System.Drawing.Color.White;
            this.OtherTypesComboBox.IntegralHeight = false;
            this.OtherTypesComboBox.ItemHeight = 25;
            this.OtherTypesComboBox.Items.AddRange(new object[] {
            "احكام الاسرة",
            "الضبط والاحضار",
            "جنايات عسكرية",
            "الجنود الهاربين",
            "الاحكام الاقتصادية",
            "المطالبات",
            "المخالفات",
            "النقض",
            "جنايات الاحداث",
            "غرامات ا.د.ط"});
            this.OtherTypesComboBox.Location = new System.Drawing.Point(11, 523);
            this.OtherTypesComboBox.Margin = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.OtherTypesComboBox.Name = "OtherTypesComboBox";
            this.OtherTypesComboBox.Size = new System.Drawing.Size(177, 31);
            this.OtherTypesComboBox.TabIndex = 10;
            this.OtherTypesComboBox.SelectedIndexChanged += new System.EventHandler(this.OtherTypesComboBox_SelectedIndexChanged);
            // 
            // Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.guna2Panel2);
            this.Controls.Add(this.guna2Panel3);
            this.Controls.Add(this.guna2Panel1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Home";
            this.Size = new System.Drawing.Size(1497, 802);
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            this.searchPanel.ResumeLayout(false);
            this.searchPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DeleteBtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.guna2Panel2.ResumeLayout(false);
            this.guna2Panel3.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        #endregion

        private void SetupNavigationButton(Guna.UI2.WinForms.Guna2Button button, string text, Color fillColor, Color hoverColor)
        {
            button.Text = text;
            button.FillColor = fillColor;
            button.HoverState.FillColor = hoverColor;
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
        public Detection detection;
        public Guna.UI2.WinForms.Guna2Button AdminDashBtn;
        private Guna.UI2.WinForms.Guna2Button guna2Button9;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Guna.UI2.WinForms.Guna2Button guna2Button10;
        private Guna.UI2.WinForms.Guna2Button guna2Button11;
        private Guna.UI2.WinForms.Guna2CirclePictureBox DeleteBtn;
        public Archive archive1;
        public Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        public Guna.UI2.WinForms.Guna2Button guna2Button12;
        public Guna.UI2.WinForms.Guna2TextBox searchFilter;
        public Guna.UI2.WinForms.Guna2TextBox casesCount;
        private System.Windows.Forms.Label casesCountLabel;
        private System.Windows.Forms.Label searchFilterLabel;
        private Guna.UI2.WinForms.Guna2ComboBox Type;
        private Guna.UI2.WinForms.Guna2ComboBox OtherTypesComboBox;
        public Guna.UI2.WinForms.Guna2Button PrintSearchBtn;
        public Guna.UI2.WinForms.Guna2Button ImportExcelBtn;
        private Guna.UI2.WinForms.Guna2Panel searchPanel;
        private Guna.UI2.WinForms.Guna2TextBox caseNumber;
        private System.Windows.Forms.Label caseNumberLabel;
        private Guna.UI2.WinForms.Guna2Button clearSearchBtn;
        private Guna.UI2.WinForms.Guna2Button executeSearchBtn;
        private System.Windows.Forms.ProgressBar progressBarImport;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.Label lblCount;
    }
}