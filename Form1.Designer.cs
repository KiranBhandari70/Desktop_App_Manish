namespace Desktop_App_Manish
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Label opt;
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnSum = new Button();
            label4 = new Label();
            txtnum1 = new TextBox();
            txtnum2 = new TextBox();
            txtnum3 = new TextBox();
            btnsub = new Button();
            btnMul = new Button();
            btnDiv = new Button();
            label5 = new Label();
            btnClear = new Button();
            btnExit = new Button();
            opt = new Label();
            SuspendLayout();
            // 
            // opt
            // 
            opt.AutoSize = true;
            opt.Location = new Point(607, 124);
            opt.Name = "opt";
            opt.Size = new Size(58, 15);
            opt.TabIndex = 14;
            opt.Text = "operation";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Snap ITC", 20.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.InactiveCaptionText;
            label1.Location = new Point(272, 26);
            label1.Name = "label1";
            label1.Size = new Size(202, 35);
            label1.TabIndex = 0;
            label1.Text = "Hello World";
            label1.TextAlign = ContentAlignment.TopCenter;
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(79, 83);
            label2.Name = "label2";
            label2.Size = new Size(207, 32);
            label2.TabIndex = 1;
            label2.Text = "Enter 1st Number:";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(79, 145);
            label3.Name = "label3";
            label3.Size = new Size(224, 32);
            label3.TabIndex = 2;
            label3.Text = "Enter 2nd Number: \r\n";
            // 
            // btnSum
            // 
            btnSum.Location = new Point(79, 246);
            btnSum.Name = "btnSum";
            btnSum.Size = new Size(75, 23);
            btnSum.TabIndex = 3;
            btnSum.Text = "Sum (+)";
            btnSum.UseVisualStyleBackColor = true;
            btnSum.Click += sumbtn_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(486, 335);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 4;
            label4.Text = "Result: ";
            // 
            // txtnum1
            // 
            txtnum1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtnum1.Location = new Point(309, 89);
            txtnum1.Name = "txtnum1";
            txtnum1.Size = new Size(100, 29);
            txtnum1.TabIndex = 5;
            txtnum1.TextChanged += txtnum1_TextChanged;
            // 
            // txtnum2
            // 
            txtnum2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtnum2.Location = new Point(309, 151);
            txtnum2.Name = "txtnum2";
            txtnum2.Size = new Size(100, 29);
            txtnum2.TabIndex = 6;
            // 
            // txtnum3
            // 
            txtnum3.Location = new Point(554, 327);
            txtnum3.Name = "txtnum3";
            txtnum3.Size = new Size(100, 23);
            txtnum3.TabIndex = 7;
            txtnum3.TextChanged += txtnum3_TextChanged;
            // 
            // btnsub
            // 
            btnsub.Location = new Point(272, 246);
            btnsub.Name = "btnsub";
            btnsub.Size = new Size(75, 23);
            btnsub.TabIndex = 8;
            btnsub.Text = "Sub (-)";
            btnsub.UseVisualStyleBackColor = true;
            btnsub.Click += btnsub_Click;
            // 
            // btnMul
            // 
            btnMul.Location = new Point(439, 246);
            btnMul.Name = "btnMul";
            btnMul.Size = new Size(75, 23);
            btnMul.TabIndex = 9;
            btnMul.Text = "Multiply (x)";
            btnMul.UseVisualStyleBackColor = true;
            btnMul.Click += btnMul_Click;
            // 
            // btnDiv
            // 
            btnDiv.Location = new Point(590, 246);
            btnDiv.Name = "btnDiv";
            btnDiv.Size = new Size(75, 23);
            btnDiv.TabIndex = 10;
            btnDiv.Text = "Divide (/)";
            btnDiv.UseVisualStyleBackColor = true;
            btnDiv.Click += btnDiv_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Viner Hand ITC", 24F, FontStyle.Bold | FontStyle.Italic | FontStyle.Underline, GraphicsUnit.Point, 0);
            label5.Location = new Point(132, 191);
            label5.Name = "label5";
            label5.Size = new Size(495, 52);
            label5.TabIndex = 11;
            label5.Text = "Pick your Operation baby gurl";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(79, 327);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 12;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(211, 327);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 23);
            btnExit.TabIndex = 13;
            btnExit.Text = "EXIT !!!";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(737, 385);
            Controls.Add(opt);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(label5);
            Controls.Add(btnDiv);
            Controls.Add(btnMul);
            Controls.Add(btnsub);
            Controls.Add(txtnum3);
            Controls.Add(txtnum2);
            Controls.Add(txtnum1);
            Controls.Add(label4);
            Controls.Add(btnSum);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnSum;
        private Label label4;
        private TextBox txtnum1;
        private TextBox txtnum2;
        private TextBox txtnum3;
        private Button btnsub;
        private Button btnMul;
        private Button btnDiv;
        private Label label5;
        private Button btnClear;
        private Button btnExit;
    }
}
