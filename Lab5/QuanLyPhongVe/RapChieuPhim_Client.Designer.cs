namespace Task_4
{
    partial class RapChieuPhim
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RapChieuPhim));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            txtHoTen = new TextBox();
            label2 = new Label();
            cboPhim = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            cboPhong = new ComboBox();
            label5 = new Label();
            btnMuaVe = new Button();
            txtKetQua = new TextBox();
            label6 = new Label();
            tlbGhe = new TableLayoutPanel();
            C5 = new CheckBox();
            C4 = new CheckBox();
            C3 = new CheckBox();
            C2 = new CheckBox();
            C1 = new CheckBox();
            B5 = new CheckBox();
            B4 = new CheckBox();
            B3 = new CheckBox();
            B2 = new CheckBox();
            B1 = new CheckBox();
            A5 = new CheckBox();
            A4 = new CheckBox();
            A3 = new CheckBox();
            A2 = new CheckBox();
            A1 = new CheckBox();
            lblServerIp = new Label();
            txtIp = new TextBox();
            lblPort = new Label();
            txtPort = new TextBox();
            btnKetNoi = new Button();
            lblTrangThai = new Label();
            lblBookingNotice = new Label();
            btnHelp = new Button();
            lblStaffSeatCount = new Label();
            staffSeatCount = new NumericUpDown();
            btnOpenSeatPicker = new Button();
            lblStaffSeats = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tlbGhe.SuspendLayout();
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
            label1.Location = new Point(183, -5);
            label1.Name = "label1";
            label1.Size = new Size(501, 64);
            label1.TabIndex = 4;
            label1.Text = "OEC Movie Theatre";
            //
            // txtHoTen
            //
            txtHoTen.Location = new Point(230, 84);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(353, 23);
            txtHoTen.TabIndex = 5;
            //
            // label2
            //
            label2.AutoSize = true;
            label2.Font = new Font("SVN-Megante", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(312, 45);
            label2.Name = "label2";
            label2.Size = new Size(163, 36);
            label2.TabIndex = 6;
            label2.Text = "Your name:";
            //
            // cboPhim
            //
            cboPhim.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhim.FormattingEnabled = true;
            cboPhim.Location = new Point(230, 151);
            cboPhim.Name = "cboPhim";
            cboPhim.Size = new Size(353, 23);
            cboPhim.TabIndex = 7;
            cboPhim.SelectedIndexChanged += cboPhim_SelectedIndexChanged;
            //
            // label3
            //
            label3.AutoSize = true;
            label3.Font = new Font("SVN-Megante", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(355, 112);
            label3.Name = "label3";
            label3.Size = new Size(68, 36);
            label3.TabIndex = 8;
            label3.Text = "Film";
            //
            // label4
            //
            label4.AutoSize = true;
            label4.Font = new Font("SVN-Megante", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(312, 178);
            label4.Name = "label4";
            label4.Size = new Size(152, 36);
            label4.TabIndex = 10;
            label4.Text = "Film Room";
            //
            // cboPhong
            //
            cboPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhong.FormattingEnabled = true;
            cboPhong.Location = new Point(230, 217);
            cboPhong.Name = "cboPhong";
            cboPhong.Size = new Size(353, 23);
            cboPhong.TabIndex = 9;
            cboPhong.SelectedIndexChanged += cboPhong_SelectedIndexChanged;
            //
            // label5
            //
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(230, 253);
            label5.Name = "label5";
            label5.Size = new Size(86, 36);
            label5.TabIndex = 12;
            label5.Text = "Chọn ghế";
            //
            // btnMuaVe
            //
            btnMuaVe.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnMuaVe.Location = new Point(410, 435);
            btnMuaVe.Name = "btnMuaVe";
            btnMuaVe.Size = new Size(173, 34);
            btnMuaVe.TabIndex = 14;
            btnMuaVe.Text = "Confirm Payment";
            btnMuaVe.UseVisualStyleBackColor = true;
            btnMuaVe.Click += this.btnMuaVe_Click;
            //
            // txtKetQua
            //
            txtKetQua.Font = new Font("SVN-Megante", 11.9999981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtKetQua.Location = new Point(600, 84);
            txtKetQua.Multiline = true;
            txtKetQua.Name = "txtKetQua";
            txtKetQua.ReadOnly = true;
            txtKetQua.ScrollBars = ScrollBars.Vertical;
            txtKetQua.Size = new Size(188, 385);
            txtKetQua.TabIndex = 14;
            //
            // label6
            //
            label6.AutoSize = true;
            label6.Font = new Font("SVN-Megante", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ButtonHighlight;
            label6.Location = new Point(606, 45);
            label6.Name = "label6";
            label6.Size = new Size(182, 36);
            label6.TabIndex = 15;
            label6.Text = "Your Tickets:";
            //
            // tlbGhe
            //
            tlbGhe.BackColor = SystemColors.Window;
            tlbGhe.CellBorderStyle = TableLayoutPanelCellBorderStyle.OutsetPartial;
            tlbGhe.ColumnCount = 5;
            tlbGhe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.66666651F));
            tlbGhe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.66666651F));
            tlbGhe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.66666651F));
            tlbGhe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.66666651F));
            tlbGhe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.66666651F));
            tlbGhe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.66666651F));
            tlbGhe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.66666651F));
            tlbGhe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.66666651F));
            tlbGhe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.66666651F));
            tlbGhe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.66666651F));
            tlbGhe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.66666651F));
            tlbGhe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.66666651F));
            tlbGhe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.66666651F));
            tlbGhe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.66666651F));
            tlbGhe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.66666651F));
            tlbGhe.Controls.Add(C5, 4, 2);
            tlbGhe.Controls.Add(C4, 3, 2);
            tlbGhe.Controls.Add(C3, 2, 2);
            tlbGhe.Controls.Add(C2, 1, 2);
            tlbGhe.Controls.Add(C1, 0, 2);
            tlbGhe.Controls.Add(B5, 4, 1);
            tlbGhe.Controls.Add(B4, 3, 1);
            tlbGhe.Controls.Add(B3, 2, 1);
            tlbGhe.Controls.Add(B2, 1, 1);
            tlbGhe.Controls.Add(B1, 0, 1);
            tlbGhe.Controls.Add(A5, 4, 0);
            tlbGhe.Controls.Add(A4, 3, 0);
            tlbGhe.Controls.Add(A3, 2, 0);
            tlbGhe.Controls.Add(A2, 1, 0);
            tlbGhe.Controls.Add(A1, 0, 0);
            tlbGhe.Location = new Point(230, 282);
            tlbGhe.Name = "tlbGhe";
            tlbGhe.RowCount = 3;
            tlbGhe.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tlbGhe.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tlbGhe.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tlbGhe.Size = new Size(353, 116);
            tlbGhe.TabIndex = 16;
            //
            // C5
            //
            C5.Appearance = Appearance.Button;
            C5.Dock = DockStyle.Fill;
            C5.Font = new Font("SVN-Megante", 11.9999981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            C5.Location = new Point(286, 80);
            C5.Name = "C5";
            C5.Size = new Size(61, 30);
            C5.TabIndex = 14;
            C5.Text = "C5";
            C5.TextAlign = ContentAlignment.TopCenter;
            C5.UseVisualStyleBackColor = true;
            //
            // C4
            //
            C4.Appearance = Appearance.Button;
            C4.Dock = DockStyle.Fill;
            C4.Font = new Font("SVN-Megante", 11.9999981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            C4.Location = new Point(216, 80);
            C4.Name = "C4";
            C4.Size = new Size(61, 30);
            C4.TabIndex = 13;
            C4.Text = "C4";
            C4.TextAlign = ContentAlignment.TopCenter;
            C4.UseVisualStyleBackColor = true;
            //
            // C3
            //
            C3.Appearance = Appearance.Button;
            C3.Dock = DockStyle.Fill;
            C3.Font = new Font("SVN-Megante", 11.9999981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            C3.Location = new Point(146, 80);
            C3.Name = "C3";
            C3.Size = new Size(61, 30);
            C3.TabIndex = 12;
            C3.Text = "C3";
            C3.TextAlign = ContentAlignment.TopCenter;
            C3.UseVisualStyleBackColor = true;
            //
            // C2
            //
            C2.Appearance = Appearance.Button;
            C2.Dock = DockStyle.Fill;
            C2.Font = new Font("SVN-Megante", 11.9999981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            C2.Location = new Point(76, 80);
            C2.Name = "C2";
            C2.Size = new Size(61, 30);
            C2.TabIndex = 11;
            C2.Text = "C2";
            C2.TextAlign = ContentAlignment.TopCenter;
            C2.UseVisualStyleBackColor = true;
            //
            // C1
            //
            C1.Appearance = Appearance.Button;
            C1.Dock = DockStyle.Fill;
            C1.Font = new Font("SVN-Megante", 11.9999981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            C1.Location = new Point(6, 80);
            C1.Name = "C1";
            C1.Size = new Size(61, 30);
            C1.TabIndex = 10;
            C1.Text = "C1";
            C1.TextAlign = ContentAlignment.TopCenter;
            C1.UseVisualStyleBackColor = true;
            //
            // B5
            //
            B5.Appearance = Appearance.Button;
            B5.Dock = DockStyle.Fill;
            B5.Font = new Font("SVN-Megante", 11.9999981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            B5.Location = new Point(286, 43);
            B5.Name = "B5";
            B5.Size = new Size(61, 28);
            B5.TabIndex = 9;
            B5.Text = "B5";
            B5.TextAlign = ContentAlignment.TopCenter;
            B5.UseVisualStyleBackColor = true;
            //
            // B4
            //
            B4.Appearance = Appearance.Button;
            B4.Dock = DockStyle.Fill;
            B4.Font = new Font("SVN-Megante", 11.9999981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            B4.Location = new Point(216, 43);
            B4.Name = "B4";
            B4.Size = new Size(61, 28);
            B4.TabIndex = 8;
            B4.Text = "B4";
            B4.TextAlign = ContentAlignment.TopCenter;
            B4.UseVisualStyleBackColor = true;
            //
            // B3
            //
            B3.Appearance = Appearance.Button;
            B3.Dock = DockStyle.Fill;
            B3.Font = new Font("SVN-Megante", 11.9999981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            B3.Location = new Point(146, 43);
            B3.Name = "B3";
            B3.Size = new Size(61, 28);
            B3.TabIndex = 7;
            B3.Text = "B3";
            B3.TextAlign = ContentAlignment.TopCenter;
            B3.UseVisualStyleBackColor = true;
            //
            // B2
            //
            B2.Appearance = Appearance.Button;
            B2.Dock = DockStyle.Fill;
            B2.Font = new Font("SVN-Megante", 11.9999981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            B2.Location = new Point(76, 43);
            B2.Name = "B2";
            B2.Size = new Size(61, 28);
            B2.TabIndex = 6;
            B2.Text = "B2";
            B2.TextAlign = ContentAlignment.TopCenter;
            B2.UseVisualStyleBackColor = true;
            //
            // B1
            //
            B1.Appearance = Appearance.Button;
            B1.Dock = DockStyle.Fill;
            B1.Font = new Font("SVN-Megante", 11.9999981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            B1.Location = new Point(6, 43);
            B1.Name = "B1";
            B1.Size = new Size(61, 28);
            B1.TabIndex = 5;
            B1.Text = "B1";
            B1.TextAlign = ContentAlignment.TopCenter;
            B1.UseVisualStyleBackColor = true;
            //
            // A5
            //
            A5.Appearance = Appearance.Button;
            A5.Dock = DockStyle.Fill;
            A5.Font = new Font("SVN-Megante", 11.9999981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            A5.Location = new Point(286, 6);
            A5.Name = "A5";
            A5.Size = new Size(61, 28);
            A5.TabIndex = 4;
            A5.Text = "A5";
            A5.TextAlign = ContentAlignment.TopCenter;
            A5.UseVisualStyleBackColor = true;
            //
            // A4
            //
            A4.Appearance = Appearance.Button;
            A4.Dock = DockStyle.Fill;
            A4.Font = new Font("SVN-Megante", 11.9999981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            A4.Location = new Point(216, 6);
            A4.Name = "A4";
            A4.Size = new Size(61, 28);
            A4.TabIndex = 3;
            A4.Text = "A4";
            A4.TextAlign = ContentAlignment.TopCenter;
            A4.UseVisualStyleBackColor = true;
            //
            // A3
            //
            A3.Appearance = Appearance.Button;
            A3.Dock = DockStyle.Fill;
            A3.Font = new Font("SVN-Megante", 11.9999981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            A3.Location = new Point(146, 6);
            A3.Name = "A3";
            A3.Size = new Size(61, 28);
            A3.TabIndex = 2;
            A3.Text = "A3";
            A3.TextAlign = ContentAlignment.TopCenter;
            A3.UseVisualStyleBackColor = true;
            //
            // A2
            //
            A2.Appearance = Appearance.Button;
            A2.Dock = DockStyle.Fill;
            A2.Font = new Font("SVN-Megante", 11.9999981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            A2.Location = new Point(76, 6);
            A2.Name = "A2";
            A2.Size = new Size(61, 28);
            A2.TabIndex = 1;
            A2.Text = "A2";
            A2.TextAlign = ContentAlignment.TopCenter;
            A2.UseCompatibleTextRendering = true;
            A2.UseVisualStyleBackColor = true;
            //
            // A1
            //
            A1.Appearance = Appearance.Button;
            A1.Dock = DockStyle.Fill;
            A1.Font = new Font("SVN-Megante", 11.9999981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            A1.Location = new Point(6, 6);
            A1.Name = "A1";
            A1.Size = new Size(61, 28);
            A1.TabIndex = 0;
            A1.Text = "A1";
            A1.TextAlign = ContentAlignment.TopCenter;
            A1.UseVisualStyleBackColor = true;
            //
            // lblServerIp
            //
            lblServerIp.AutoSize = true;
            lblServerIp.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblServerIp.ForeColor = SystemColors.ControlLightLight;
            lblServerIp.Location = new Point(7, 157);
            lblServerIp.Name = "lblServerIp";
            lblServerIp.Size = new Size(91, 19);
            lblServerIp.TabIndex = 19;
            lblServerIp.Text = "Server IP:";
            //
            // txtIp
            //
            txtIp.Location = new Point(7, 180);
            txtIp.Name = "txtIp";
            txtIp.Size = new Size(210, 23);
            txtIp.TabIndex = 20;
            txtIp.Text = "127.0.0.1";
            //
            // lblPort
            //
            lblPort.AutoSize = true;
            lblPort.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPort.ForeColor = SystemColors.ControlLightLight;
            lblPort.Location = new Point(7, 217);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(50, 19);
            lblPort.TabIndex = 21;
            lblPort.Text = "Port:";
            //
            // txtPort
            //
            txtPort.Location = new Point(7, 240);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(210, 23);
            txtPort.TabIndex = 22;
            txtPort.Text = "9000";
            //
            // btnKetNoi
            //
            btnKetNoi.Font = new Font("SVN-Megante", 14.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKetNoi.Location = new Point(7, 282);
            btnKetNoi.Name = "btnKetNoi";
            btnKetNoi.Size = new Size(210, 34);
            btnKetNoi.TabIndex = 23;
            btnKetNoi.Text = "Connect";
            btnKetNoi.UseVisualStyleBackColor = true;
            btnKetNoi.Click += btnKetNoi_Click;
            //
            // lblTrangThai
            //
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTrangThai.ForeColor = SystemColors.ControlLightLight;
            lblTrangThai.Location = new Point(7, 330);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(154, 17);
            lblTrangThai.TabIndex = 24;
            lblTrangThai.Text = "Status: Disconnected";
            //
            // lblBookingNotice
            //
            lblBookingNotice.ForeColor = SystemColors.ControlLightLight;
            lblBookingNotice.Location = new Point(7, 372);
            lblBookingNotice.Name = "lblBookingNotice";
            lblBookingNotice.Size = new Size(210, 67);
            //
            // btnHelp
            //
            btnHelp.Font = btnMuaVe.Font;
            btnHelp.Location = new Point(230, 435);
            btnHelp.Name = "btnHelp";
            btnHelp.Size = new Size(173, 34);
            btnHelp.TabIndex = 13;
            btnHelp.Text = "Help with booking";
            btnHelp.UseVisualStyleBackColor = true;
            btnHelp.Click += btnHelp_Click;
            //
            // lblStaffSeatCount
            //
            lblStaffSeatCount.ForeColor = SystemColors.ControlLightLight;
            lblStaffSeatCount.Location = new Point(230, 289);
            lblStaffSeatCount.Name = "lblStaffSeatCount";
            lblStaffSeatCount.Size = new Size(58, 24);
            lblStaffSeatCount.Text = "Số vé";
            lblStaffSeatCount.TextAlign = ContentAlignment.MiddleLeft;
            lblStaffSeatCount.Visible = false;
            //
            // staffSeatCount
            //
            staffSeatCount.AccessibleName = "Số vé";
            staffSeatCount.Location = new Point(290, 289);
            staffSeatCount.Minimum = 1;
            staffSeatCount.Name = "staffSeatCount";
            staffSeatCount.Size = new Size(66, 23);
            staffSeatCount.TabIndex = 26;
            staffSeatCount.Value = 1;
            staffSeatCount.Visible = false;
            staffSeatCount.ValueChanged += staffSeatCount_ValueChanged;
            //
            // btnOpenSeatPicker
            //
            btnOpenSeatPicker.Location = new Point(367, 283);
            btnOpenSeatPicker.Name = "btnOpenSeatPicker";
            btnOpenSeatPicker.Size = new Size(216, 34);
            btnOpenSeatPicker.TabIndex = 27;
            btnOpenSeatPicker.Text = "Chọn ghế";
            btnOpenSeatPicker.UseVisualStyleBackColor = true;
            btnOpenSeatPicker.Visible = false;
            btnOpenSeatPicker.Click += btnOpenSeatPicker_Click;
            //
            // lblStaffSeats
            //
            lblStaffSeats.ForeColor = SystemColors.ControlLightLight;
            lblStaffSeats.Location = new Point(230, 329);
            lblStaffSeats.Name = "lblStaffSeats";
            lblStaffSeats.Size = new Size(353, 55);
            lblStaffSeats.Visible = false;
            //
            // RapChieuPhim
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(7, 12, 70);
            ClientSize = new Size(800, 480);
            txtEmail = new TextBox { Name = "txtEmail", Location = new Point(230, 404),
                Size = new Size(353, 23), TabIndex = 6, AccessibleName = "Email khách hàng",
                PlaceholderText = "Email nhận vé (ví dụ ten@example.com)" };
            Controls.Add(txtEmail);
            Controls.Add(lblStaffSeats);
            Controls.Add(btnOpenSeatPicker);
            Controls.Add(staffSeatCount);
            Controls.Add(lblStaffSeatCount);
            Controls.Add(lblBookingNotice);
            Controls.Add(btnHelp);
            Controls.Add(lblTrangThai);
            Controls.Add(btnKetNoi);
            Controls.Add(txtPort);
            Controls.Add(lblPort);
            Controls.Add(txtIp);
            Controls.Add(lblServerIp);
            Controls.Add(tlbGhe);
            Controls.Add(label6);
            Controls.Add(txtKetQua);
            Controls.Add(btnMuaVe);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(cboPhong);
            Controls.Add(label3);
            Controls.Add(cboPhim);
            Controls.Add(label2);
            Controls.Add(txtHoTen);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "RapChieuPhim";
            Text = "Rạp Chiếu Phim - Client";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tlbGhe.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private TextBox txtHoTen;
        private TextBox txtEmail;
        private Label label2;
        private ComboBox cboPhim;
        private Label label3;
        private Label label4;
        private ComboBox cboPhong;
        private Label label5;
        private Button btnMuaVe;
        private TextBox txtKetQua;
        private Label label6;
        private TableLayoutPanel tlbGhe;
        private CheckBox A1;
        private CheckBox A3;
        private CheckBox A2;
        private CheckBox C5;
        private CheckBox C4;
        private CheckBox C3;
        private CheckBox C2;
        private CheckBox C1;
        private CheckBox B5;
        private CheckBox B4;
        private CheckBox B3;
        private CheckBox B2;
        private CheckBox B1;
        private CheckBox A5;
        private CheckBox A4;
        private Label lblServerIp;
        private TextBox txtIp;
        private Label lblPort;
        private TextBox txtPort;
        private Button btnKetNoi;
        private Label lblTrangThai;
        private Label lblBookingNotice;
        private Button btnHelp;
        private Label lblStaffSeatCount;
        private NumericUpDown staffSeatCount;
        private Button btnOpenSeatPicker;
        private Label lblStaffSeats;
    }
}
