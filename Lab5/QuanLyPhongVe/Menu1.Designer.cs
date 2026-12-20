namespace Task_4
{
    partial class Menu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            btnOpenServer = new Button();
            btnOpenClient = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            //
            // pictureBox1
            //
            pictureBox1.BackColor = Color.FromArgb(7, 12, 70);
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-1, 8);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(178, 146);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            //
            // label1
            //
            label1.AutoSize = true;
            label1.Font = new Font("SVN-Megante", 35.9999962F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.ImageAlign = ContentAlignment.MiddleRight;
            label1.Location = new Point(183, 35);
            label1.Name = "label1";
            label1.Size = new Size(501, 64);
            label1.TabIndex = 1;
            label1.Text = "OEC Movie Theatre";
            //
            // btnOpenServer
            //
            btnOpenServer.Font = new Font("SVN-Megante", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOpenServer.Location = new Point(250, 180);
            btnOpenServer.Name = "btnOpenServer";
            btnOpenServer.Size = new Size(300, 55);
            btnOpenServer.TabIndex = 2;
            btnOpenServer.Text = "Open Server";
            btnOpenServer.UseVisualStyleBackColor = true;
            btnOpenServer.Click += btnOpenServer_Click;
            //
            // btnOpenClient
            //
            btnOpenClient.Font = new Font("SVN-Megante", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOpenClient.Location = new Point(250, 260);
            btnOpenClient.Name = "btnOpenClient";
            btnOpenClient.Size = new Size(300, 55);
            btnOpenClient.TabIndex = 3;
            btnOpenClient.Text = "Open Client";
            btnOpenClient.UseVisualStyleBackColor = true;
            btnOpenClient.Click += btnOpenClient_Click;
            //
            // Menu
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(7, 12, 70);
            ClientSize = new Size(800, 450);
            Controls.Add(btnOpenClient);
            Controls.Add(btnOpenServer);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "Menu";
            Text = "Lab 5 - OEC Movie Theatre";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Button btnOpenServer;
        private Button btnOpenClient;
    }
}
