namespace Bai01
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
            btnSend = new Button();
            rtbBody = new RichTextBox();
            txtFrom = new TextBox();
            txtTo = new TextBox();
            txtSubject = new TextBox();
            txtPassword = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // btnSend
            // 
            btnSend.Location = new Point(12, 64);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(132, 84);
            btnSend.TabIndex = 0;
            btnSend.Text = "SEND";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // rtbBody
            // 
            rtbBody.Location = new Point(265, 290);
            rtbBody.Name = "rtbBody";
            rtbBody.Size = new Size(1338, 402);
            rtbBody.TabIndex = 1;
            rtbBody.Text = "";
            // 
            // txtFrom
            // 
            txtFrom.Location = new Point(356, 31);
            txtFrom.Name = "txtFrom";
            txtFrom.Size = new Size(542, 39);
            txtFrom.TabIndex = 2;
            // 
            // txtTo
            // 
            txtTo.Location = new Point(356, 159);
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(542, 39);
            txtTo.TabIndex = 3;
            // 
            // txtSubject
            // 
            txtSubject.Location = new Point(265, 230);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(1338, 39);
            txtSubject.TabIndex = 4;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(356, 87);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(542, 39);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(150, 31);
            label1.Name = "label1";
            label1.Size = new Size(69, 32);
            label1.TabIndex = 6;
            label1.Text = "From";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(150, 94);
            label2.Name = "label2";
            label2.Size = new Size(166, 32);
            label2.TabIndex = 7;
            label2.Text = "App Password:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(150, 159);
            label3.Name = "label3";
            label3.Size = new Size(44, 32);
            label3.TabIndex = 8;
            label3.Text = "To:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(138, 237);
            label4.Name = "label4";
            label4.Size = new Size(98, 32);
            label4.TabIndex = 9;
            label4.Text = "Subject:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(138, 318);
            label5.Name = "label5";
            label5.Size = new Size(73, 32);
            label5.TabIndex = 10;
            label5.Text = "Body:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1638, 704);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtPassword);
            Controls.Add(txtSubject);
            Controls.Add(txtTo);
            Controls.Add(txtFrom);
            Controls.Add(rtbBody);
            Controls.Add(btnSend);
            Name = "Form1";
            Text = "Bài 1 · SMTP";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSend;
        private RichTextBox rtbBody;
        private TextBox txtFrom;
        private TextBox txtTo;
        private TextBox txtSubject;
        private TextBox txtPassword;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}
