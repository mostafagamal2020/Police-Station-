using Guna.UI2.WinForms;
using System.Windows.Forms;
using System;
using System.Drawing;
using System.Drawing.Text;

namespace Police_Station.Views
{
    partial class Login
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private Guna.UI2.WinForms.Guna2MessageDialog messageDialog;
        private Guna.UI2.WinForms.Guna2MessageDialog messageDialogSuccess;

        private PrivateFontCollection pfc = new PrivateFontCollection();
        private Font customFont;
        private Font titleFont;
        private Font subtitleFont;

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

        private void LoadCustomFont()
        {
            try
            {
                string fontPath = System.IO.Path.Combine(Application.StartupPath, "Fonts", "DroidArabicKufi-Regular.ttf");
                pfc.AddFontFile(fontPath);

                customFont = new Font(pfc.Families[0], 12F, FontStyle.Regular);
                titleFont = new Font(pfc.Families[0], 28F, FontStyle.Bold);
                subtitleFont = new Font(pfc.Families[0], 18F, FontStyle.Regular);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to load custom font: " + ex.Message);
                customFont = new Font("Tahoma", 12F, FontStyle.Regular);
                titleFont = new Font("Tahoma", 28F, FontStyle.Bold);
                subtitleFont = new Font("Tahoma", 18F, FontStyle.Regular);
            }
        }

        //private void ApplyCustomFont()
        //{
        //    // Apply fonts with scaling based on form size
        //    float scaleFactor = Math.Min(this.Width / 1557f, this.Height / 822f);

        //    label1.Font = new Font(titleFont.FontFamily, titleFont.Size * scaleFactor, titleFont.Style);
        //    label2.Font = new Font(customFont.FontFamily, 18F * scaleFactor, FontStyle.Bold);
        //    label3.Font = new Font(customFont.FontFamily, customFont.Size * scaleFactor, customFont.Style);
        //    label4.Font = new Font(customFont.FontFamily, customFont.Size * scaleFactor, customFont.Style);
        //    label5.Font = new Font("Segoe UI", 10F * scaleFactor, FontStyle.Regular);
        //    label6.Font = new Font(subtitleFont.FontFamily, subtitleFont.Size * scaleFactor, subtitleFont.Style);
        //    UserNameTxt.Font = new Font(customFont.FontFamily, customFont.Size * scaleFactor, customFont.Style);
        //    PasswordTxt.Font = new Font(customFont.FontFamily, customFont.Size * scaleFactor, customFont.Style);
        //    LoginBtn.Font = new Font(customFont.FontFamily, 14F * scaleFactor, FontStyle.Bold);
        //}

        // Method to handle form resizing and scaling
        private void ScaleControls()
        {
            if (this.Width == 0 || this.Height == 0) return;

            // Calculate scale factors
            float scaleX = this.Width / 1557f;
            float scaleY = this.Height / 822f;
            float uniformScale = Math.Min(scaleX, scaleY);

            // Left panel - takes 40% of width
            int leftPanelWidth = (int)(this.Width * 0.4f);
            guna2Panel2.Size = new Size(leftPanelWidth, this.Height);
            guna2Panel2.Location = new Point(0, 0);

            // Scale logo
            int logoSize = (int)(180 * uniformScale);
            guna2PictureBox1.Size = new Size(logoSize, logoSize);
            guna2PictureBox1.Location = new Point(30, (int)(40 * scaleY));

            // Scale title position
            label1.Location = new Point(guna2PictureBox1.Right + 20, guna2PictureBox1.Top + (int)(40 * uniformScale));
            label6.Location = new Point(label1.Left + 60, label1.Bottom + 10);

            // Separator
            guna2Separator1.Location = new Point(50, guna2PictureBox1.Bottom + 40);
            guna2Separator1.Size = new Size(leftPanelWidth - 100, 12);

            // Right panel - login form
            int rightPanelWidth = (int)(550 * scaleX);
            int rightPanelHeight = (int)(520 * scaleY);
            int rightPanelX = leftPanelWidth + (this.Width - leftPanelWidth - rightPanelWidth) / 2;
            int rightPanelY = (this.Height - rightPanelHeight) / 2;

            guna2Panel1.Size = new Size(rightPanelWidth, rightPanelHeight);
            guna2Panel1.Location = new Point(rightPanelX, rightPanelY);

            // Scale controls inside login panel
            ScaleLoginPanelControls(rightPanelWidth, rightPanelHeight, uniformScale);

            // Footer label
            label5.Location = new Point(20, this.Height - 50);

            // Apply scaled fonts
            //ApplyCustomFont();
        }

        private void ScaleLoginPanelControls(int panelWidth, int panelHeight, float scale)
        {
            // Calculate proportional margins and sizes
            int margin = (int)(60 * scale);
            int controlWidth = panelWidth - (2 * margin);
            int controlHeight = (int)(50 * scale);

            // Title
            label2.Location = new Point((panelWidth - label2.Width) / 2, (int)(40 * scale));

            // Username label and textbox
            label3.Location = new Point(panelWidth - margin - label3.Width, (int)(145 * scale));
            UserNameTxt.Size = new Size(controlWidth - 50, controlHeight);
            UserNameTxt.Location = new Point(margin + 40, (int)(180 * scale));

            // User icon
            guna2PictureBox2.Size = new Size((int)(30 * scale), (int)(30 * scale));
            guna2PictureBox2.Location = new Point(margin, UserNameTxt.Top + (UserNameTxt.Height - guna2PictureBox2.Height) / 2);

            // Password label and textbox
            label4.Location = new Point(panelWidth - margin - label4.Width, (int)(265 * scale));
            PasswordTxt.Size = new Size(controlWidth - 50, controlHeight);
            PasswordTxt.Location = new Point(margin + 40, (int)(300 * scale));

            // Password icon
            guna2PictureBox3.Size = new Size((int)(30 * scale), (int)(30 * scale));
            guna2PictureBox3.Location = new Point(margin, PasswordTxt.Top + (PasswordTxt.Height - guna2PictureBox3.Height) / 2);

            RememberMeCheckBox.Size = new Size((int)(25 * scale), (int)(25 * scale));
            RememberMeCheckBox.Location = new Point(panelWidth - margin - RememberMeCheckBox.Width, (int)(375 * scale));

            RememberMeLabel.Location = new Point(RememberMeCheckBox.Left - RememberMeLabel.Width - 10, RememberMeCheckBox.Top + 2);


            // Login button
            LoginBtn.Size = new Size(controlWidth, (int)(55 * scale));
            LoginBtn.Location = new Point(margin, (int)(420 * scale));
        }

        private void InitializeComponent()
        {
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2PictureBox2 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2PictureBox3 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.LoginBtn = new Guna.UI2.WinForms.Guna2Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.PasswordTxt = new Guna.UI2.WinForms.Guna2TextBox();
            this.UserNameTxt = new Guna.UI2.WinForms.Guna2TextBox();
            this.RememberMeCheckBox = new Guna.UI2.WinForms.Guna2CheckBox();
            this.RememberMeLabel = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.messageDialog = new Guna.UI2.WinForms.Guna2MessageDialog();
            this.messageDialogSuccess = new Guna.UI2.WinForms.Guna2MessageDialog();
            this.label6 = new System.Windows.Forms.Label();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Separator1 = new Guna.UI2.WinForms.Guna2Separator();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.guna2Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox3)).BeginInit();
            this.guna2Panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.guna2PictureBox1.FillColor = System.Drawing.Color.Transparent;
            this.guna2PictureBox1.Image = global::Police_Station.Properties.Resources.Egyptian_Police_Emblem_svg;
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(0, 0);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(300, 200);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox1.TabIndex = 0;
            this.guna2PictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(334, 60);
            //this.label1.TabIndex = 2;
            this.label1.Text = "مركز شرطة ديروط";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel1.BorderRadius = 25;
            this.guna2Panel1.Controls.Add(this.guna2PictureBox2);
            this.guna2Panel1.Controls.Add(this.guna2PictureBox3);
            this.guna2Panel1.Controls.Add(this.LoginBtn);
            this.guna2Panel1.Controls.Add(this.label4);
            this.guna2Panel1.Controls.Add(this.label3);
            this.guna2Panel1.Controls.Add(this.label2);
            this.guna2Panel1.Controls.Add(this.PasswordTxt);
            this.guna2Panel1.Controls.Add(this.UserNameTxt);
            this.guna2Panel1.Controls.Add(this.RememberMeCheckBox);
            this.guna2Panel1.Controls.Add(this.RememberMeLabel);
            this.guna2Panel1.FillColor = System.Drawing.Color.White;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.ShadowDecoration.BorderRadius = 25;
            this.guna2Panel1.ShadowDecoration.Color = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(50)))));
            this.guna2Panel1.ShadowDecoration.Depth = 20;
            this.guna2Panel1.ShadowDecoration.Enabled = true;
            this.guna2Panel1.Size = new System.Drawing.Size(200, 100);
            //this.guna2Panel1.TabIndex = 1;
            // 
            // guna2PictureBox2
            // 
            this.guna2PictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.guna2PictureBox2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(42)))), ((int)(((byte)(86)))));
            this.guna2PictureBox2.ImageRotate = 0F;
            this.guna2PictureBox2.Location = new System.Drawing.Point(0, 0);
            this.guna2PictureBox2.Name = "guna2PictureBox2";
            this.guna2PictureBox2.Size = new System.Drawing.Size(300, 200);
            this.guna2PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            //this.guna2PictureBox2.TabIndex = 12;
            this.guna2PictureBox2.TabStop = false;
            this.guna2PictureBox2.Click += new System.EventHandler(this.guna2PictureBox2_Click);
            // 
            // guna2PictureBox3
            // 
            this.guna2PictureBox3.BackColor = System.Drawing.Color.Transparent;
            this.guna2PictureBox3.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(42)))), ((int)(((byte)(86)))));
            this.guna2PictureBox3.ImageRotate = 0F;
            this.guna2PictureBox3.Location = new System.Drawing.Point(0, 0);
            this.guna2PictureBox3.Name = "guna2PictureBox3";
            this.guna2PictureBox3.Size = new System.Drawing.Size(300, 200);
            this.guna2PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.guna2PictureBox3.TabIndex = 13;
            this.guna2PictureBox3.TabStop = false;
            // 
            // LoginBtn
            // 
            this.LoginBtn.Animated = true;
            this.LoginBtn.BackColor = System.Drawing.Color.Transparent;
            this.LoginBtn.BorderRadius = 15;
            this.LoginBtn.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(42)))), ((int)(((byte)(86)))));
            this.LoginBtn.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.LoginBtn.ForeColor = System.Drawing.Color.White;
            this.LoginBtn.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(55)))), ((int)(((byte)(100)))));
            this.LoginBtn.Location = new System.Drawing.Point(0, 0);
            this.LoginBtn.Name = "LoginBtn";
            this.LoginBtn.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(32)))), ((int)(((byte)(76)))));
            this.LoginBtn.ShadowDecoration.BorderRadius = 15;
            this.LoginBtn.ShadowDecoration.Color = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(25)))), ((int)(((byte)(42)))), ((int)(((byte)(86)))));
            this.LoginBtn.ShadowDecoration.Depth = 8;
            this.LoginBtn.ShadowDecoration.Enabled = true;
            this.LoginBtn.Size = new System.Drawing.Size(180, 45);
            this.LoginBtn.TabIndex = 6;
            this.LoginBtn.Text = "تسجيل الدخول";
            this.LoginBtn.Click += new System.EventHandler(this.LoginBtn_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label4.Location = new System.Drawing.Point(0, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(125, 32);
            this.label4.TabIndex = 7;
            this.label4.Text = "كلمة المرور";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(157, 32);
            this.label3.TabIndex = 8;
            this.label3.Text = "اسم المستخدم";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(42)))), ((int)(((byte)(86)))));
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(256, 54);
            this.label2.TabIndex = 9;
            this.label2.Text = "تسجيل الدخول";
            // 
            // PasswordTxt
            // 
            this.PasswordTxt.Animated = true;
            this.PasswordTxt.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.PasswordTxt.BorderRadius = 12;
            this.PasswordTxt.BorderThickness = 2;
            this.PasswordTxt.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.PasswordTxt.DefaultText = "";
            this.PasswordTxt.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.PasswordTxt.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(42)))), ((int)(((byte)(86)))));
            this.PasswordTxt.FocusedState.FillColor = System.Drawing.Color.White;
            this.PasswordTxt.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.PasswordTxt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.PasswordTxt.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(42)))), ((int)(((byte)(86)))));
            this.PasswordTxt.Location = new System.Drawing.Point(0, 0);
            this.PasswordTxt.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.PasswordTxt.Name = "PasswordTxt";
            this.PasswordTxt.PasswordChar = '●';
            this.PasswordTxt.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.PasswordTxt.PlaceholderText = "ادخل كلمة المرور";
            this.PasswordTxt.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.PasswordTxt.SelectedText = "";
            this.PasswordTxt.Size = new System.Drawing.Size(315, 67);
            this.PasswordTxt.TabIndex = 2;
            this.PasswordTxt.UseSystemPasswordChar = true;
            this.PasswordTxt.KeyDown += new System.Windows.Forms.KeyEventHandler(this.PasswordTxt_KeyDown);
            // 
            // UserNameTxt
            // 
            this.UserNameTxt.Animated = true;
            this.UserNameTxt.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.UserNameTxt.BorderRadius = 12;
            this.UserNameTxt.BorderThickness = 2;
            this.UserNameTxt.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.UserNameTxt.DefaultText = "";
            this.UserNameTxt.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.UserNameTxt.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(42)))), ((int)(((byte)(86)))));
            this.UserNameTxt.FocusedState.FillColor = System.Drawing.Color.White;
            this.UserNameTxt.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.UserNameTxt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.UserNameTxt.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(42)))), ((int)(((byte)(86)))));
            this.UserNameTxt.Location = new System.Drawing.Point(0, 0);
            this.UserNameTxt.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.UserNameTxt.Name = "UserNameTxt";
            this.UserNameTxt.PasswordChar = '\0';
            this.UserNameTxt.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.UserNameTxt.PlaceholderText = "ادخل اسم المستخدم";
            this.UserNameTxt.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.UserNameTxt.SelectedText = "";
            this.UserNameTxt.Size = new System.Drawing.Size(315, 67);
            this.UserNameTxt.TabIndex = 1;
            this.UserNameTxt.KeyDown += new System.Windows.Forms.KeyEventHandler(this.UserNameTxt_KeyDown);

            // 
            // RememberMeCheckBox
            // 
            this.RememberMeCheckBox.Animated = true;
            this.RememberMeCheckBox.BackColor = System.Drawing.Color.Transparent;
            this.RememberMeCheckBox.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(42)))), ((int)(((byte)(86)))));
            this.RememberMeCheckBox.CheckedState.BorderRadius = 4;
            this.RememberMeCheckBox.CheckedState.BorderThickness = 2;
            this.RememberMeCheckBox.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(42)))), ((int)(((byte)(86)))));
            this.RememberMeCheckBox.CheckMarkColor = System.Drawing.Color.White;
            this.RememberMeCheckBox.Location = new System.Drawing.Point(50, 400);
            this.RememberMeCheckBox.Name = "RememberMeCheckBox";
            this.RememberMeCheckBox.Size = new System.Drawing.Size(25, 25);
            this.RememberMeCheckBox.TabIndex = 3;
            this.RememberMeCheckBox.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.RememberMeCheckBox.UncheckedState.BorderRadius = 4;
            this.RememberMeCheckBox.UncheckedState.BorderThickness = 2;
            this.RememberMeCheckBox.UncheckedState.FillColor = System.Drawing.Color.White;
            this.RememberMeCheckBox.UseVisualStyleBackColor = false;
            // 
            // RememberMeLabel
            // 
            this.RememberMeLabel.AutoSize = true;
            this.RememberMeLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.RememberMeLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.RememberMeLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.RememberMeLabel.Location = new System.Drawing.Point(80, 402);
            this.RememberMeLabel.Name = "RememberMeLabel";
            this.RememberMeLabel.Size = new System.Drawing.Size(84, 25);
            this.RememberMeLabel.TabIndex = 14;
            this.RememberMeLabel.Text = "تذكرني";
            this.RememberMeLabel.Click += new System.EventHandler(this.RememberMeLabel_Click);
            // 
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(42)))), ((int)(((byte)(86)))));
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(210)))), ((int)(((byte)(230)))));
            this.label5.Location = new System.Drawing.Point(0, 0);
            this.label5.Name = "label5";
            this.label5.Padding = new System.Windows.Forms.Padding(5);
            this.label5.Size = new System.Drawing.Size(338, 30);
            //this.label5.TabIndex = 0;
            this.label5.Text = "Powered By Eng\\ Mena Mohareb - 01005062620";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // messageDialog
            // 
            //this.messageDialog.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
            //this.messageDialog.Caption = "تنبيه";
            //this.messageDialog.Icon = Guna.UI2.WinForms.MessageDialogIcon.Warning;
            //this.messageDialog.Parent = this.ParentForm;
            //this.messageDialog.Style = Guna.UI2.WinForms.MessageDialogStyle.Light;
            //this.messageDialog.Text = null;

            //// 
            //// messageDialog
            //// 
            //this.messageDialogSuccess.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
            //this.messageDialogSuccess.Caption = "تم";
            //this.messageDialogSuccess.Icon = Guna.UI2.WinForms.MessageDialogIcon.Information;
            //this.messageDialogSuccess.Parent = this.ParentForm;
            //this.messageDialogSuccess.Style = Guna.UI2.WinForms.MessageDialogStyle.Light;
            //this.messageDialogSuccess.Text = null;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(210)))), ((int)(((byte)(230)))));
            this.label6.Location = new System.Drawing.Point(0, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(162, 37);
            //this.label6.TabIndex = 3;
            this.label6.Text = "";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel2.Controls.Add(this.guna2PictureBox1);
            this.guna2Panel2.Controls.Add(this.label1);
            this.guna2Panel2.Controls.Add(this.label6);
            this.guna2Panel2.Controls.Add(this.guna2Separator1);
            this.guna2Panel2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(42)))), ((int)(((byte)(86)))));
            this.guna2Panel2.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(200, 100);
            //this.guna2Panel2.TabIndex = 4;
            // 
            // guna2Separator1
            // 
            this.guna2Separator1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(120)))), ((int)(((byte)(150)))));
            this.guna2Separator1.Location = new System.Drawing.Point(0, 0);
            this.guna2Separator1.Name = "guna2Separator1";
            this.guna2Separator1.Size = new System.Drawing.Size(200, 10);
            //this.guna2Separator1.TabIndex = 5;
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.Controls.Add(this.label5);
            this.Controls.Add(this.guna2Panel1);
            this.Controls.Add(this.guna2Panel2);
            this.Name = "Login";
            this.Size = new System.Drawing.Size(1557, 822);
            this.Load += new System.EventHandler(this.Login_Load);
            this.Resize += new System.EventHandler(this.Login_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox3)).EndInit();
            this.guna2Panel2.ResumeLayout(false);
            this.guna2Panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void Login_Load(object sender, EventArgs e)
        {
            // Apply custom fonts and scale controls when form loads
            //ApplyCustomFont();
            ScaleControls();
        }

        private void Login_Resize(object sender, EventArgs e)
        {
            // Handle resize events to maintain scalability
            ScaleControls();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox2;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox3;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator1;
        private Guna.UI2.WinForms.Guna2TextBox UserNameTxt;
        private Guna.UI2.WinForms.Guna2CheckBox RememberMeCheckBox;
        private System.Windows.Forms.Label RememberMeLabel;
        private Guna.UI2.WinForms.Guna2Button LoginBtn;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2TextBox PasswordTxt;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
    }
}