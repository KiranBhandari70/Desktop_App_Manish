namespace Desktop_App_Manish
{
    partial class PD_Window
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblName = new Label();
            lblCountry = new Label();
            lblContact = new Label();
            lblEmail = new Label();
            lblGender = new Label();
            TxtName = new TextBox();
            TxtContact = new TextBox();
            TxtEmail = new TextBox();
            cmbCountry = new ComboBox();
            rbtnMale = new RadioButton();
            rbtnFemale = new RadioButton();
            BtnSave = new Button();
            BtnClear = new Button();
            BtnExit = new Button();
            menuStrip1 = new MenuStrip();
            rEPORTSToolStripMenuItem = new ToolStripMenuItem();
            menuStrip2 = new MenuStrip();
            menuStrip3 = new MenuStrip();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.BackColor = SystemColors.ActiveBorder;
            lblName.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.Location = new Point(216, 69);
            lblName.Name = "lblName";
            lblName.Size = new Size(53, 21);
            lblName.TabIndex = 0;
            lblName.Text = "Name\r\n";
            lblName.UseWaitCursor = true;
            // 
            // lblCountry
            // 
            lblCountry.AutoSize = true;
            lblCountry.BackColor = SystemColors.ActiveBorder;
            lblCountry.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCountry.Location = new Point(433, 69);
            lblCountry.Name = "lblCountry";
            lblCountry.Size = new Size(69, 21);
            lblCountry.TabIndex = 1;
            lblCountry.Text = "Country";
            lblCountry.UseWaitCursor = true;
            // 
            // lblContact
            // 
            lblContact.AutoSize = true;
            lblContact.BackColor = SystemColors.ActiveBorder;
            lblContact.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContact.Location = new Point(216, 163);
            lblContact.Name = "lblContact";
            lblContact.Size = new Size(67, 21);
            lblContact.TabIndex = 2;
            lblContact.Text = "Contact";
            lblContact.UseWaitCursor = true;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.BackColor = SystemColors.ActiveBorder;
            lblEmail.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(433, 163);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(48, 21);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email";
            lblEmail.UseWaitCursor = true;
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.BackColor = SystemColors.ActiveBorder;
            lblGender.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGender.Location = new Point(219, 254);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(64, 21);
            lblGender.TabIndex = 4;
            lblGender.Text = "Gender";
            lblGender.UseWaitCursor = true;
            // 
            // TxtName
            // 
            TxtName.Location = new Point(216, 110);
            TxtName.Name = "TxtName";
            TxtName.Size = new Size(127, 23);
            TxtName.TabIndex = 5;
            TxtName.UseWaitCursor = true;
            // 
            // TxtContact
            // 
            TxtContact.Location = new Point(216, 206);
            TxtContact.Name = "TxtContact";
            TxtContact.Size = new Size(127, 23);
            TxtContact.TabIndex = 6;
            TxtContact.UseWaitCursor = true;
            // 
            // TxtEmail
            // 
            TxtEmail.Location = new Point(433, 206);
            TxtEmail.Name = "TxtEmail";
            TxtEmail.Size = new Size(127, 23);
            TxtEmail.TabIndex = 7;
            TxtEmail.UseWaitCursor = true;
            // 
            // cmbCountry
            // 
            cmbCountry.FormattingEnabled = true;
            cmbCountry.Location = new Point(433, 110);
            cmbCountry.Name = "cmbCountry";
            cmbCountry.Size = new Size(121, 23);
            cmbCountry.TabIndex = 8;
            cmbCountry.UseWaitCursor = true;
            cmbCountry.SelectedIndexChanged += cmbCountry_SelectedIndexChanged;
            // 
            // rbtnMale
            // 
            rbtnMale.AutoSize = true;
            rbtnMale.Location = new Point(319, 257);
            rbtnMale.Name = "rbtnMale";
            rbtnMale.Size = new Size(51, 19);
            rbtnMale.TabIndex = 9;
            rbtnMale.TabStop = true;
            rbtnMale.Text = "Male";
            rbtnMale.UseVisualStyleBackColor = true;
            rbtnMale.UseWaitCursor = true;
            // 
            // rbtnFemale
            // 
            rbtnFemale.AutoSize = true;
            rbtnFemale.Location = new Point(433, 257);
            rbtnFemale.Name = "rbtnFemale";
            rbtnFemale.Size = new Size(63, 19);
            rbtnFemale.TabIndex = 10;
            rbtnFemale.TabStop = true;
            rbtnFemale.Text = "Female";
            rbtnFemale.UseVisualStyleBackColor = true;
            rbtnFemale.UseWaitCursor = true;
            // 
            // BtnSave
            // 
            BtnSave.BackColor = SystemColors.HotTrack;
            BtnSave.Location = new Point(208, 331);
            BtnSave.Name = "BtnSave";
            BtnSave.Size = new Size(75, 23);
            BtnSave.TabIndex = 11;
            BtnSave.Text = "Save";
            BtnSave.UseVisualStyleBackColor = false;
            BtnSave.UseWaitCursor = true;
            BtnSave.Click += BtnSave_Click;
            // 
            // BtnClear
            // 
            BtnClear.Location = new Point(335, 331);
            BtnClear.Name = "BtnClear";
            BtnClear.Size = new Size(75, 23);
            BtnClear.TabIndex = 12;
            BtnClear.Text = "Clear";
            BtnClear.UseVisualStyleBackColor = true;
            BtnClear.UseWaitCursor = true;
            BtnClear.Click += BtnClear_Click;
            // 
            // BtnExit
            // 
            BtnExit.Location = new Point(465, 331);
            BtnExit.Name = "BtnExit";
            BtnExit.Size = new Size(75, 23);
            BtnExit.TabIndex = 13;
            BtnExit.Text = "Exit";
            BtnExit.UseVisualStyleBackColor = true;
            BtnExit.UseWaitCursor = true;
            BtnExit.Click += BtnExit_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { rEPORTSToolStripMenuItem });
            menuStrip1.Location = new Point(0, 48);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(723, 24);
            menuStrip1.TabIndex = 14;
            menuStrip1.Text = "menuStrip1";
            // 
            // rEPORTSToolStripMenuItem
            // 
            rEPORTSToolStripMenuItem.Name = "rEPORTSToolStripMenuItem";
            rEPORTSToolStripMenuItem.Size = new Size(67, 20);
            rEPORTSToolStripMenuItem.Text = "REPORTS";
            rEPORTSToolStripMenuItem.Click += rEPORTSToolStripMenuItem_Click;
            // 
            // menuStrip2
            // 
            menuStrip2.Location = new Point(0, 24);
            menuStrip2.Name = "menuStrip2";
            menuStrip2.Size = new Size(723, 24);
            menuStrip2.TabIndex = 15;
            menuStrip2.Text = "menuStrip2";
            // 
            // menuStrip3
            // 
            menuStrip3.Location = new Point(0, 0);
            menuStrip3.Name = "menuStrip3";
            menuStrip3.Size = new Size(723, 24);
            menuStrip3.TabIndex = 16;
            menuStrip3.Text = "menuStrip3";
            // 
            // PD_Window
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(723, 384);
            Controls.Add(BtnExit);
            Controls.Add(BtnClear);
            Controls.Add(BtnSave);
            Controls.Add(rbtnFemale);
            Controls.Add(rbtnMale);
            Controls.Add(cmbCountry);
            Controls.Add(TxtEmail);
            Controls.Add(TxtContact);
            Controls.Add(TxtName);
            Controls.Add(lblGender);
            Controls.Add(lblEmail);
            Controls.Add(lblContact);
            Controls.Add(lblCountry);
            Controls.Add(lblName);
            Controls.Add(menuStrip1);
            Controls.Add(menuStrip2);
            Controls.Add(menuStrip3);
            MainMenuStrip = menuStrip1;
            Name = "PD_Window";
            Text = "PD_Window";
            UseWaitCursor = true;
            Load += PD_Window_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private Label lblCountry;
        private Label lblContact;
        private Label lblEmail;
        private Label lblGender;
        private TextBox TxtName;
        private TextBox TxtContact;
        private TextBox TxtEmail;
        private ComboBox cmbCountry;
        private RadioButton rbtnMale;
        private RadioButton rbtnFemale;
        private Button BtnSave;
        private Button BtnClear;
        private Button BtnExit;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem rEPORTSToolStripMenuItem;
        private MenuStrip menuStrip2;
        private MenuStrip menuStrip3;
    }
}