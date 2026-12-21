namespace Task_4
{
    partial class RapChieuPhim_Server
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RapChieuPhim_Server));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            btnAddFilm = new Button();
            btnAddFilmInfo = new Button();
            btnConfigureFilm = new Button();
            label7 = new Label();
            txtNewFilmName = new TextBox();
            label8 = new Label();
            label9 = new Label();
            numTicketPrice = new NumericUpDown();
            clbFilmRooms = new CheckedListBox();
            btnSaveFilms = new Button();
            btnExportRevenue = new Button();
            pbExport = new ProgressBar();
            pbImportMoveek = new ProgressBar();
            lblPort = new Label();
            txtPort = new TextBox();
            btnListen = new Button();
            label6 = new Label();
            txtKetQua = new TextBox();
            btnStaffBooking = new Button();
            cboCatalogFilm = new ComboBox();
            lblCatalogFilm = new Label();
            label2 = new Label();
            btnLoadCatalog = new Button();
            btnImportMoveek = new Button();
            btnBackToCatalog = new Button();
            webMovieCatalog = new Microsoft.Web.WebView2.WinForms.WebView2();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTicketPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)webMovieCatalog).BeginInit();
            SuspendLayout();
            //
            // pictureBox1
            //
            pictureBox1.BackColor = Color.FromArgb(7, 12, 70);
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(8, 4);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(82, 60);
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
            label1.Location = new Point(209, -7);
            label1.Name = "label1";
            label1.Size = new Size(630, 80);
            label1.TabIndex = 4;
            label1.Text = "OEC Movie Theatre";
            //
            // btnAddFilm
            //
            btnAddFilm.Location = new Point(8, 513);
            btnAddFilm.Margin = new Padding(3, 4, 3, 4);
            btnAddFilm.Name = "btnAddFilm";
            btnAddFilm.Size = new Size(121, 31);
            btnAddFilm.TabIndex = 17;
            btnAddFilm.Text = "Read List";
            btnAddFilm.UseVisualStyleBackColor = true;
            btnAddFilm.Click += btnAddFilm_Click;
            //
            // btnAddFilmInfo
            //
            btnAddFilmInfo.Location = new Point(8, 475);
            btnAddFilmInfo.Margin = new Padding(3, 4, 3, 4);
            btnAddFilmInfo.Name = "btnAddFilmInfo";
            btnAddFilmInfo.Size = new Size(121, 31);
            btnAddFilmInfo.TabIndex = 18;
            btnAddFilmInfo.Text = "Add Film Info";
            btnAddFilmInfo.UseVisualStyleBackColor = true;
            btnAddFilmInfo.Click += btnAddFilmInfo_Click;
            //
            // btnConfigureFilm
            //
            btnConfigureFilm.Location = new Point(462, 551);
            btnConfigureFilm.Name = "btnConfigureFilm";
            btnConfigureFilm.Size = new Size(178, 33);
            btnConfigureFilm.TabIndex = 42;
            btnConfigureFilm.Text = "Lưu giá và phòng";
            btnConfigureFilm.UseVisualStyleBackColor = true;
            btnConfigureFilm.Click += btnConfigureFilm_Click;
            //
            // label7
            //
            label7.AutoSize = true;
            label7.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ControlLightLight;
            label7.Location = new Point(92, 23);
            label7.Name = "label7";
            label7.Size = new Size(122, 24);
            label7.TabIndex = 19;
            label7.Text = "Film name";
            filmPrices = new ListView
            {
                Name = "filmPrices", AccessibleName = "Film ticket prices",
                Bounds = new Rectangle(8, 68, 248, 162), View = View.Details,
                HeaderStyle = ColumnHeaderStyle.Nonclickable, FullRowSelect = true,
                MultiSelect = true, HideSelection = false, ShowItemToolTips = true,
                TabIndex = 19
            };
            filmPrices.Columns.Add("Film", 131);
            filmPrices.Columns.Add("Price (đ)", 92, HorizontalAlignment.Right);
            filmPrices.SelectedIndexChanged += FilmPriceSelected;
            filmPrices.KeyDown += (_, e) =>
            {
                if (e.Control && e.KeyCode == Keys.A)
                {
                    foreach (ListViewItem row in filmPrices.Items) row.Selected = true;
                    e.SuppressKeyPress = true;
                }
            };
            filmPrices.ItemActivate += (_, _) => FocusTicketPrice();
            Controls.Add(filmPrices);
            txtNewFilmName.PlaceholderText = "Select above or type a new film";
            //
            // txtNewFilmName
            //
            txtNewFilmName.Location = new Point(8, 237);
            txtNewFilmName.Margin = new Padding(3, 4, 3, 4);
            txtNewFilmName.Name = "txtNewFilmName";
            txtNewFilmName.Size = new Size(247, 27);
            txtNewFilmName.TabIndex = 20;
            btnApplyPrices = new Button
            {
                Name = "btnApplyPrices", Bounds = txtNewFilmName.Bounds, TabIndex = 20,
                Visible = false, UseVisualStyleBackColor = true
            };
            btnApplyPrices.Click += ApplySelectedPrices;
            Controls.Add(btnApplyPrices);
            //
            // label8
            //
            label8.AutoSize = true;
            label8.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ControlLightLight;
            label8.Location = new Point(8, 284);
            label8.Name = "label8";
            label8.Size = new Size(180, 24);
            label8.TabIndex = 21;
            label8.Text = "Film ticket price:";
            //
            // label9
            //
            label9.AutoSize = true;
            label9.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.ControlLightLight;
            label9.Location = new Point(8, 356);
            label9.Name = "label9";
            label9.Size = new Size(128, 24);
            label9.TabIndex = 23;
            label9.Text = "Film rooms:";
            //
            // numTicketPrice
            //
            numTicketPrice.Location = new Point(8, 321);
            numTicketPrice.Margin = new Padding(3, 4, 3, 4);
            numTicketPrice.Maximum = 10_000_000m;
            numTicketPrice.Increment = 10000;
            numTicketPrice.ThousandsSeparator = true;
            numTicketPrice.Minimum = 10000;
            numTicketPrice.Name = "numTicketPrice";
            numTicketPrice.Size = new Size(248, 27);
            numTicketPrice.TabIndex = 25;
            numTicketPrice.Value = new decimal(new int[] { 10000, 0, 0, 0 });
            //
            // clbFilmRooms
            //
            clbFilmRooms.CheckOnClick = true;
            clbFilmRooms.FormattingEnabled = true;
            clbFilmRooms.Items.AddRange(new object[] { "1", "2", "3" });
            clbFilmRooms.Location = new Point(8, 385);
            clbFilmRooms.Margin = new Padding(3, 4, 3, 4);
            clbFilmRooms.Name = "clbFilmRooms";
            clbFilmRooms.Size = new Size(247, 70);
            clbFilmRooms.TabIndex = 27;
            //
            // btnSaveFilms
            //
            btnSaveFilms.Location = new Point(136, 475);
            btnSaveFilms.Margin = new Padding(3, 4, 3, 4);
            btnSaveFilms.Name = "btnSaveFilms";
            btnSaveFilms.Size = new Size(120, 31);
            btnSaveFilms.TabIndex = 28;
            btnSaveFilms.Text = "Save Film List";
            btnSaveFilms.UseVisualStyleBackColor = true;
            btnSaveFilms.Click += btnSaveFilms_Click;
            //
            // btnExportRevenue
            //
            btnExportRevenue.Location = new Point(135, 513);
            btnExportRevenue.Margin = new Padding(3, 4, 3, 4);
            btnExportRevenue.Name = "btnExportRevenue";
            btnExportRevenue.Size = new Size(121, 31);
            btnExportRevenue.TabIndex = 29;
            btnExportRevenue.Text = "Output List";
            btnExportRevenue.UseVisualStyleBackColor = true;
            btnExportRevenue.Click += btnExportRevenue_Click;
            //
            // pbImportMoveek
            //
            pbImportMoveek.Location = new Point(656, 559);
            pbImportMoveek.Name = "pbImportMoveek";
            pbImportMoveek.Size = new Size(360, 25);
            pbImportMoveek.TabIndex = 30;
            pbImportMoveek.Visible = false;
            //
            // pbExport
            //
            pbExport.Location = new Point(8, 553);
            pbExport.Name = "pbExport";
            pbExport.Size = new Size(248, 31);
            pbExport.TabIndex = 31;
            //
            // lblPort
            //
            lblPort.AutoSize = true;
            lblPort.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPort.ForeColor = SystemColors.ControlLightLight;
            lblPort.Location = new Point(273, 136);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(59, 24);
            lblPort.TabIndex = 31;
            lblPort.Text = "Port:";
            //
            // txtPort
            //
            txtPort.Location = new Point(336, 136);
            txtPort.Margin = new Padding(3, 4, 3, 4);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(125, 27);
            txtPort.TabIndex = 32;
            txtPort.Text = "9000";
            //
            // btnListen
            //
            btnListen.Font = new Font("SVN-Megante", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnListen.Location = new Point(464, 128);
            btnListen.Margin = new Padding(3, 4, 3, 4);
            btnListen.Name = "btnListen";
            btnListen.Size = new Size(179, 43);
            btnListen.TabIndex = 33;
            btnListen.Text = "Start Server";
            btnListen.UseVisualStyleBackColor = true;
            btnListen.Click += btnListen_Click;
            //
            // label6
            //
            label6.AutoSize = true;
            label6.Font = new Font("SVN-Megante", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ButtonHighlight;
            label6.Location = new Point(272, 96);
            label6.Name = "label6";
            label6.Size = new Size(175, 37);
            label6.TabIndex = 15;
            label6.Text = "Server Log:";
            //
            // txtKetQua
            //
            txtKetQua.Font = new Font("SVN-Megante", 11.9999981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtKetQua.Location = new Point(270, 176);
            txtKetQua.Margin = new Padding(3, 4, 3, 4);
            txtKetQua.Multiline = true;
            txtKetQua.Name = "txtKetQua";
            txtKetQua.ReadOnly = true;
            txtKetQua.ScrollBars = ScrollBars.Vertical;
            txtKetQua.Size = new Size(370, 365);
            txtKetQua.TabIndex = 14;
            //
            // btnStaffBooking
            //
            btnStaffBooking.Location = new Point(270, 551);
            btnStaffBooking.Name = "btnStaffBooking";
            btnStaffBooking.Size = new Size(180, 33);
            btnStaffBooking.TabIndex = 41;
            btnStaffBooking.Text = "Đặt vé cho khách";
            btnStaffBooking.UseVisualStyleBackColor = true;
            btnStaffBooking.Click += btnStaffBooking_Click;
            //
            // cboCatalogFilm
            //
            cboCatalogFilm.AccessibleName = "Choose a catalog film to configure for booking";
            cboCatalogFilm.DisplayMember = "Title";
            cboCatalogFilm.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCatalogFilm.Location = new Point(656, 204);
            cboCatalogFilm.Name = "cboCatalogFilm";
            cboCatalogFilm.Size = new Size(360, 28);
            cboCatalogFilm.TabIndex = 39;
            cboCatalogFilm.SelectionChangeCommitted += cboCatalogFilm_SelectionChangeCommitted;
            //
            // lblCatalogFilm
            //
            lblCatalogFilm.ForeColor = SystemColors.ButtonHighlight;
            lblCatalogFilm.Location = new Point(656, 179);
            lblCatalogFilm.Name = "lblCatalogFilm";
            lblCatalogFilm.Size = new Size(360, 23);
            lblCatalogFilm.Text = "Choose a film to configure for booking";
            //
            // label2
            //
            label2.AutoSize = true;
            label2.Font = new Font("SVN-Megante", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(656, 96);
            label2.Name = "label2";
            label2.Size = new Size(193, 37);
            label2.TabIndex = 35;
            label2.Text = "Film Catalog:";
            //
            // btnLoadCatalog
            //
            btnLoadCatalog.Location = new Point(848, 96);
            btnLoadCatalog.Name = "btnLoadCatalog";
            btnLoadCatalog.Size = new Size(168, 32);
            btnLoadCatalog.TabIndex = 36;
            btnLoadCatalog.Text = "Load Catalog";
            btnLoadCatalog.UseVisualStyleBackColor = true;
            btnLoadCatalog.Click += btnLoadCatalog_Click;
            //
            // btnImportMoveek
            //
            btnImportMoveek.Location = new Point(656, 136);
            btnImportMoveek.Name = "btnImportMoveek";
            btnImportMoveek.Size = new Size(176, 32);
            btnImportMoveek.TabIndex = 37;
            btnImportMoveek.Text = "Import Moveek Films";
            btnImportMoveek.UseVisualStyleBackColor = true;
            btnImportMoveek.Click += btnImportMoveek_Click;
            //
            // btnBackToCatalog
            //
            btnBackToCatalog.Enabled = false;
            btnBackToCatalog.Location = new Point(848, 136);
            btnBackToCatalog.Name = "btnBackToCatalog";
            btnBackToCatalog.Size = new Size(168, 32);
            btnBackToCatalog.TabIndex = 38;
            btnBackToCatalog.Text = "Back to catalog";
            btnBackToCatalog.UseVisualStyleBackColor = true;
            btnBackToCatalog.Click += btnBackToCatalog_Click;
            //
            // webMovieCatalog
            //
            webMovieCatalog.AllowExternalDrop = false;
            webMovieCatalog.CreationProperties = null;
            webMovieCatalog.DefaultBackgroundColor = Color.White;
            webMovieCatalog.Location = new Point(656, 240);
            webMovieCatalog.Name = "webMovieCatalog";
            webMovieCatalog.Size = new Size(360, 310);
            webMovieCatalog.TabIndex = 40;
            webMovieCatalog.ZoomFactor = 1D;
            //
            // RapChieuPhim_Server
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(7, 12, 70);
            ClientSize = new Size(1038, 635);
            txtPoster = new TextBox { Name = "txtPoster", Location = new Point(136, 594),
                Size = new Size(504, 27), PlaceholderText = "https://...", AccessibleName = "URL poster" };
            Controls.Add(new Label { Text = "URL poster", ForeColor = Color.White,
                AutoSize = true, Location = new Point(8, 597) });
            Controls.Add(txtPoster);
            btnMail = new Button { Name = "btnMail", Text = "Tài khoản gửi mail",
                Bounds = new Rectangle(464, 90, 179, 34), UseVisualStyleBackColor = true };
            btnMail.Click += ConfigureMail;
            Controls.Add(btnMail);
            var openDesk = new Button { Name = "btnBookTicket", Text = "Book ticket",
                Bounds = new Rectangle(656, 592, 360, 34), BackColor = Color.PaleTurquoise,
                ForeColor = Color.MidnightBlue, FlatStyle = FlatStyle.Flat };
            openDesk.Click += OpenBookingDesk;
            Controls.Add(openDesk);
            Controls.Add(webMovieCatalog);
            Controls.Add(btnBackToCatalog);
            Controls.Add(btnImportMoveek);
            Controls.Add(btnLoadCatalog);
            Controls.Add(label2);
            Controls.Add(cboCatalogFilm);
            Controls.Add(lblCatalogFilm);
            Controls.Add(txtKetQua);
            Controls.Add(btnStaffBooking);
            Controls.Add(label6);
            Controls.Add(btnListen);
            Controls.Add(txtPort);
            Controls.Add(lblPort);
            Controls.Add(pbImportMoveek);
            Controls.Add(pbExport);
            Controls.Add(btnExportRevenue);
            Controls.Add(btnSaveFilms);
            Controls.Add(clbFilmRooms);
            Controls.Add(numTicketPrice);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(txtNewFilmName);
            Controls.Add(label7);
            Controls.Add(btnAddFilmInfo);
            Controls.Add(btnConfigureFilm);
            Controls.Add(btnAddFilm);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "RapChieuPhim_Server";
            Text = "Rạp Chiếu Phim - Server";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTicketPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)webMovieCatalog).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Button btnAddFilm;
        private Button btnAddFilmInfo;
        private Button btnConfigureFilm;
        private Label label7;
        private ListView filmPrices;
        private Button btnApplyPrices;
        private TextBox txtNewFilmName;
        private TextBox txtPoster;
        private Button btnMail;
        private Label label8;
        private Label label9;
        private NumericUpDown numTicketPrice;
        private CheckedListBox clbFilmRooms;
        private Button btnSaveFilms;
        private Button btnExportRevenue;
        private ProgressBar pbImportMoveek;
        private ProgressBar pbExport;
        private Label lblPort;
        private TextBox txtPort;
        private Button btnListen;
        private Label label6;
        private TextBox txtKetQua;
        private Button btnStaffBooking;
        private ComboBox cboCatalogFilm;
        private Label lblCatalogFilm;
        private Label label2;
        private Button btnLoadCatalog;
        private Button btnImportMoveek;
        private Button btnBackToCatalog;
        private Microsoft.Web.WebView2.WinForms.WebView2 webMovieCatalog;
    }
}
