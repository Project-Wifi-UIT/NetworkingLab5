namespace Bai23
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
            btnLoginIMAP = new Button();
            btnLoginPOP = new Button();
            lvEmails = new ListView();
            lblTotal = new Label();
            lblRecent = new Label();
            txtEmail = new TextBox();
            txtPassword = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // btnLoginIMAP
            // 
            btnLoginIMAP.Location = new Point(1346, 35);
            btnLoginIMAP.Name = "btnLoginIMAP";
            btnLoginIMAP.Size = new Size(226, 78);
            btnLoginIMAP.TabIndex = 0;
            btnLoginIMAP.Text = "Đọc bằng IMAP";
            btnLoginIMAP.UseVisualStyleBackColor = true;
            btnLoginIMAP.Click += btnLoginIMAP_Click;
            // 
            // btnLoginPOP
            // 
            btnLoginPOP.Location = new Point(1346, 173);
            btnLoginPOP.Name = "btnLoginPOP";
            btnLoginPOP.Size = new Size(226, 78);
            btnLoginPOP.TabIndex = 1;
            btnLoginPOP.Text = "Đọc bằng POP3";
            btnLoginPOP.UseVisualStyleBackColor = true;
            btnLoginPOP.Click += btnLoginPOP_Click;
            // 
            // lvEmails
            // 
            lvEmails.FullRowSelect = true;
            lvEmails.GridLines = true;
            lvEmails.Location = new Point(134, 345);
            lvEmails.Name = "lvEmails";
            lvEmails.Size = new Size(1490, 332);
            lvEmails.TabIndex = 2;
            lvEmails.UseCompatibleStateImageBehavior = false;
            lvEmails.View = View.Details;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(322, 209);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(0, 32);
            lblTotal.TabIndex = 3;
            // 
            // lblRecent
            // 
            lblRecent.AutoSize = true;
            lblRecent.Location = new Point(807, 219);
            lblRecent.Name = "lblRecent";
            lblRecent.Size = new Size(0, 32);
            lblRecent.TabIndex = 4;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(268, 35);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(480, 39);
            txtEmail.TabIndex = 5;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(268, 113);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(480, 39);
            txtPassword.TabIndex = 6;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(82, 38);
            label1.Name = "label1";
            label1.Size = new Size(76, 32);
            label1.TabIndex = 7;
            label1.Text = "Email:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(82, 120);
            label2.Name = "label2";
            label2.Size = new Size(166, 32);
            label2.TabIndex = 8;
            label2.Text = "App Password:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(164, 219);
            label3.Name = "label3";
            label3.Size = new Size(70, 32);
            label3.TabIndex = 9;
            label3.Text = "Total:";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(659, 219);
            label4.Name = "label4";
            label4.Size = new Size(91, 32);
            label4.TabIndex = 10;
            label4.Text = "Recent:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1664, 696);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtPassword);
            Controls.Add(txtEmail);
            Controls.Add(lblRecent);
            Controls.Add(lblTotal);
            Controls.Add(lvEmails);
            Controls.Add(btnLoginPOP);
            Controls.Add(btnLoginIMAP);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLoginIMAP;
        private Button btnLoginPOP;
        private ListView lvEmails;
        private Label lblTotal;
        private Label lblRecent;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}
