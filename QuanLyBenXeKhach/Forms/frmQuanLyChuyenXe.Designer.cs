namespace QuanLyBenXeKhach.Forms
{
    partial class frmQuanLyChuyenXe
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
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblTim = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.lblLocTrangThai = new System.Windows.Forms.Label();
            this.cboLocTrangThai = new System.Windows.Forms.ComboBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.btnLamMoiLoc = new System.Windows.Forms.Button();
            this.lblKetQua = new System.Windows.Forms.Label();
            this.panelTopLine = new System.Windows.Forms.Panel();
            this.panelGrid = new System.Windows.Forms.Panel();
            this.dgvChuyen = new System.Windows.Forms.DataGridView();
            this.colMaChuyen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenTuyen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBienSo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTaiXe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKhoiHanh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGiaVe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoGhe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelDetail = new System.Windows.Forms.Panel();
            this.lblTieuDeChiTiet = new System.Windows.Forms.Label();
            this.lblMaChuyen = new System.Windows.Forms.Label();
            this.txtMaChuyen = new System.Windows.Forms.TextBox();
            this.lblTuyen = new System.Windows.Forms.Label();
            this.cboTuyen = new System.Windows.Forms.ComboBox();
            this.lblXe = new System.Windows.Forms.Label();
            this.cboXe = new System.Windows.Forms.ComboBox();
            this.lblTaiXe = new System.Windows.Forms.Label();
            this.cboTaiXe = new System.Windows.Forms.ComboBox();
            this.lblKhoiHanh = new System.Windows.Forms.Label();
            this.dtpKhoiHanh = new System.Windows.Forms.DateTimePicker();
            this.lblGiaVe = new System.Windows.Forms.Label();
            this.txtGiaVe = new System.Windows.Forms.TextBox();
            this.lblSoGhe = new System.Windows.Forms.Label();
            this.numSoGhe = new System.Windows.Forms.NumericUpDown();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChuyen)).BeginInit();
            this.panelDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoGhe)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.lblTieuDe);
            this.panelTop.Controls.Add(this.lblTim);
            this.panelTop.Controls.Add(this.txtTimKiem);
            this.panelTop.Controls.Add(this.lblLocTrangThai);
            this.panelTop.Controls.Add(this.cboLocTrangThai);
            this.panelTop.Controls.Add(this.btnTim);
            this.panelTop.Controls.Add(this.btnLamMoiLoc);
            this.panelTop.Controls.Add(this.lblKetQua);
            this.panelTop.Controls.Add(this.panelTopLine);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1200, 92);
            this.panelTop.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.lblTieuDe.Location = new System.Drawing.Point(22, 12);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(238, 25);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "QUẢN LÝ CHUYẾN XE";
            // 
            // lblTim
            // 
            this.lblTim.AutoSize = true;
            this.lblTim.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblTim.Location = new System.Drawing.Point(24, 45);
            this.lblTim.Name = "lblTim";
            this.lblTim.Size = new System.Drawing.Size(105, 15);
            this.lblTim.TabIndex = 1;
            this.lblTim.Text = "Tìm theo mã / tuyến";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTimKiem.Location = new System.Drawing.Point(24, 63);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(260, 24);
            this.txtTimKiem.TabIndex = 2;
            // 
            // lblLocTrangThai
            // 
            this.lblLocTrangThai.AutoSize = true;
            this.lblLocTrangThai.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblLocTrangThai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblLocTrangThai.Location = new System.Drawing.Point(300, 45);
            this.lblLocTrangThai.Name = "lblLocTrangThai";
            this.lblLocTrangThai.Size = new System.Drawing.Size(59, 15);
            this.lblLocTrangThai.TabIndex = 3;
            this.lblLocTrangThai.Text = "Trạng thái";
            // 
            // cboLocTrangThai
            // 
            this.cboLocTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocTrangThai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboLocTrangThai.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboLocTrangThai.FormattingEnabled = true;
            this.cboLocTrangThai.Location = new System.Drawing.Point(300, 63);
            this.cboLocTrangThai.Name = "cboLocTrangThai";
            this.cboLocTrangThai.Size = new System.Drawing.Size(180, 25);
            this.cboLocTrangThai.TabIndex = 4;
            // 
            // btnTim
            // 
            this.btnTim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnTim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTim.FlatAppearance.BorderSize = 0;
            this.btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTim.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTim.ForeColor = System.Drawing.Color.White;
            this.btnTim.Location = new System.Drawing.Point(496, 62);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(90, 28);
            this.btnTim.TabIndex = 5;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = false;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // btnLamMoiLoc
            // 
            this.btnLamMoiLoc.BackColor = System.Drawing.Color.White;
            this.btnLamMoiLoc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoiLoc.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnLamMoiLoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoiLoc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLamMoiLoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnLamMoiLoc.Location = new System.Drawing.Point(594, 62);
            this.btnLamMoiLoc.Name = "btnLamMoiLoc";
            this.btnLamMoiLoc.Size = new System.Drawing.Size(100, 28);
            this.btnLamMoiLoc.TabIndex = 6;
            this.btnLamMoiLoc.Text = "Làm mới";
            this.btnLamMoiLoc.UseVisualStyleBackColor = false;
            this.btnLamMoiLoc.Click += new System.EventHandler(this.btnLamMoiLoc_Click);
            // 
            // lblKetQua
            // 
            this.lblKetQua.AutoSize = true;
            this.lblKetQua.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKetQua.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblKetQua.Location = new System.Drawing.Point(716, 68);
            this.lblKetQua.Name = "lblKetQua";
            this.lblKetQua.Size = new System.Drawing.Size(16, 15);
            this.lblKetQua.TabIndex = 7;
            this.lblKetQua.Text = "...";
            // 
            // panelTopLine
            // 
            this.panelTopLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.panelTopLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelTopLine.Location = new System.Drawing.Point(0, 91);
            this.panelTopLine.Name = "panelTopLine";
            this.panelTopLine.Size = new System.Drawing.Size(1200, 1);
            this.panelTopLine.TabIndex = 8;
            // 
            // panelGrid
            // 
            this.panelGrid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelGrid.Controls.Add(this.dgvChuyen);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Location = new System.Drawing.Point(0, 92);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(16, 16, 8, 16);
            this.panelGrid.Size = new System.Drawing.Size(840, 648);
            this.panelGrid.TabIndex = 1;
            // 
            // dgvChuyen
            // 
            this.dgvChuyen.AllowUserToAddRows = false;
            this.dgvChuyen.AllowUserToDeleteRows = false;
            this.dgvChuyen.AutoGenerateColumns = false;
            this.dgvChuyen.BackgroundColor = System.Drawing.Color.White;
            this.dgvChuyen.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvChuyen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChuyen.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaChuyen,
            this.colTenTuyen,
            this.colBienSo,
            this.colTaiXe,
            this.colKhoiHanh,
            this.colGiaVe,
            this.colSoGhe,
            this.colTrangThai});
            this.dgvChuyen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChuyen.Location = new System.Drawing.Point(16, 16);
            this.dgvChuyen.MultiSelect = false;
            this.dgvChuyen.Name = "dgvChuyen";
            this.dgvChuyen.ReadOnly = true;
            this.dgvChuyen.RowHeadersVisible = false;
            this.dgvChuyen.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChuyen.Size = new System.Drawing.Size(816, 616);
            this.dgvChuyen.TabIndex = 0;
            this.dgvChuyen.SelectionChanged += new System.EventHandler(this.dgvChuyen_SelectionChanged);
            // 
            // colMaChuyen
            // 
            this.colMaChuyen.DataPropertyName = "MaChuyen";
            this.colMaChuyen.HeaderText = "Mã chuyến";
            this.colMaChuyen.Name = "colMaChuyen";
            this.colMaChuyen.ReadOnly = true;
            this.colMaChuyen.Width = 95;
            // 
            // colTenTuyen
            // 
            this.colTenTuyen.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colTenTuyen.DataPropertyName = "TenTuyen";
            this.colTenTuyen.HeaderText = "Tuyến xe";
            this.colTenTuyen.Name = "colTenTuyen";
            this.colTenTuyen.ReadOnly = true;
            // 
            // colBienSo
            // 
            this.colBienSo.DataPropertyName = "BienSoXe";
            this.colBienSo.HeaderText = "Biển số";
            this.colBienSo.Name = "colBienSo";
            this.colBienSo.ReadOnly = true;
            this.colBienSo.Width = 80;
            // 
            // colTaiXe
            // 
            this.colTaiXe.DataPropertyName = "TenTaiXe";
            this.colTaiXe.HeaderText = "Tài xế";
            this.colTaiXe.Name = "colTaiXe";
            this.colTaiXe.ReadOnly = true;
            this.colTaiXe.Width = 112;
            // 
            // colKhoiHanh
            // 
            this.colKhoiHanh.DataPropertyName = "KhoiHanh";
            this.colKhoiHanh.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            this.colKhoiHanh.HeaderText = "Khởi hành";
            this.colKhoiHanh.Name = "colKhoiHanh";
            this.colKhoiHanh.ReadOnly = true;
            this.colKhoiHanh.Width = 114;
            // 
            // colGiaVe
            // 
            this.colGiaVe.DataPropertyName = "GiaVe";
            this.colGiaVe.DefaultCellStyle.Format = "N0";
            this.colGiaVe.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colGiaVe.HeaderText = "Giá vé";
            this.colGiaVe.Name = "colGiaVe";
            this.colGiaVe.ReadOnly = true;
            this.colGiaVe.Width = 76;
            // 
            // colSoGhe
            // 
            this.colSoGhe.DataPropertyName = "SoGhe";
            this.colSoGhe.HeaderText = "Ghế";
            this.colSoGhe.Name = "colSoGhe";
            this.colSoGhe.ReadOnly = true;
            this.colSoGhe.Width = 56;
            // 
            // colTrangThai
            // 
            this.colTrangThai.DataPropertyName = "TrangThai";
            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.ReadOnly = true;
            this.colTrangThai.Width = 92;
            // 
            // panelDetail
            // 
            this.panelDetail.BackColor = System.Drawing.Color.White;
            this.panelDetail.Controls.Add(this.lblTieuDeChiTiet);
            this.panelDetail.Controls.Add(this.lblMaChuyen);
            this.panelDetail.Controls.Add(this.txtMaChuyen);
            this.panelDetail.Controls.Add(this.lblTuyen);
            this.panelDetail.Controls.Add(this.cboTuyen);
            this.panelDetail.Controls.Add(this.lblXe);
            this.panelDetail.Controls.Add(this.cboXe);
            this.panelDetail.Controls.Add(this.lblTaiXe);
            this.panelDetail.Controls.Add(this.cboTaiXe);
            this.panelDetail.Controls.Add(this.lblKhoiHanh);
            this.panelDetail.Controls.Add(this.dtpKhoiHanh);
            this.panelDetail.Controls.Add(this.lblGiaVe);
            this.panelDetail.Controls.Add(this.txtGiaVe);
            this.panelDetail.Controls.Add(this.lblSoGhe);
            this.panelDetail.Controls.Add(this.numSoGhe);
            this.panelDetail.Controls.Add(this.lblTrangThai);
            this.panelDetail.Controls.Add(this.cboTrangThai);
            this.panelDetail.Controls.Add(this.btnThem);
            this.panelDetail.Controls.Add(this.btnSua);
            this.panelDetail.Controls.Add(this.btnXoa);
            this.panelDetail.Controls.Add(this.btnLuu);
            this.panelDetail.Controls.Add(this.btnHuy);
            this.panelDetail.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelDetail.Location = new System.Drawing.Point(840, 92);
            this.panelDetail.Name = "panelDetail";
            this.panelDetail.Size = new System.Drawing.Size(360, 648);
            this.panelDetail.TabIndex = 2;
            // 
            // lblTieuDeChiTiet
            // 
            this.lblTieuDeChiTiet.AutoSize = true;
            this.lblTieuDeChiTiet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeChiTiet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTieuDeChiTiet.Location = new System.Drawing.Point(18, 14);
            this.lblTieuDeChiTiet.Name = "lblTieuDeChiTiet";
            this.lblTieuDeChiTiet.Size = new System.Drawing.Size(163, 19);
            this.lblTieuDeChiTiet.TabIndex = 0;
            this.lblTieuDeChiTiet.Text = "THÔNG TIN CHUYẾN XE";
            // 
            // lblMaChuyen
            // 
            this.lblMaChuyen.AutoSize = true;
            this.lblMaChuyen.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMaChuyen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblMaChuyen.Location = new System.Drawing.Point(18, 48);
            this.lblMaChuyen.Name = "lblMaChuyen";
            this.lblMaChuyen.Size = new System.Drawing.Size(63, 15);
            this.lblMaChuyen.TabIndex = 1;
            this.lblMaChuyen.Text = "Mã chuyến";
            // 
            // txtMaChuyen
            // 
            this.txtMaChuyen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaChuyen.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMaChuyen.Location = new System.Drawing.Point(18, 66);
            this.txtMaChuyen.Name = "txtMaChuyen";
            this.txtMaChuyen.ReadOnly = true;
            this.txtMaChuyen.Size = new System.Drawing.Size(320, 24);
            this.txtMaChuyen.TabIndex = 2;
            // 
            // lblTuyen
            // 
            this.lblTuyen.AutoSize = true;
            this.lblTuyen.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTuyen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblTuyen.Location = new System.Drawing.Point(18, 102);
            this.lblTuyen.Name = "lblTuyen";
            this.lblTuyen.Size = new System.Drawing.Size(52, 15);
            this.lblTuyen.TabIndex = 3;
            this.lblTuyen.Text = "Tuyến xe";
            // 
            // cboTuyen
            // 
            this.cboTuyen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTuyen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboTuyen.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboTuyen.FormattingEnabled = true;
            this.cboTuyen.Location = new System.Drawing.Point(18, 120);
            this.cboTuyen.Name = "cboTuyen";
            this.cboTuyen.Size = new System.Drawing.Size(320, 25);
            this.cboTuyen.TabIndex = 4;
            // 
            // lblXe
            // 
            this.lblXe.AutoSize = true;
            this.lblXe.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblXe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblXe.Location = new System.Drawing.Point(18, 156);
            this.lblXe.Name = "lblXe";
            this.lblXe.Size = new System.Drawing.Size(60, 15);
            this.lblXe.TabIndex = 5;
            this.lblXe.Text = "Biển số xe";
            // 
            // cboXe
            // 
            this.cboXe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboXe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboXe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboXe.FormattingEnabled = true;
            this.cboXe.Location = new System.Drawing.Point(18, 174);
            this.cboXe.Name = "cboXe";
            this.cboXe.Size = new System.Drawing.Size(320, 25);
            this.cboXe.TabIndex = 6;
            // 
            // lblTaiXe
            // 
            this.lblTaiXe.AutoSize = true;
            this.lblTaiXe.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTaiXe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblTaiXe.Location = new System.Drawing.Point(18, 210);
            this.lblTaiXe.Name = "lblTaiXe";
            this.lblTaiXe.Size = new System.Drawing.Size(38, 15);
            this.lblTaiXe.TabIndex = 7;
            this.lblTaiXe.Text = "Tài xế";
            // 
            // cboTaiXe
            // 
            this.cboTaiXe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTaiXe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboTaiXe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboTaiXe.FormattingEnabled = true;
            this.cboTaiXe.Location = new System.Drawing.Point(18, 228);
            this.cboTaiXe.Name = "cboTaiXe";
            this.cboTaiXe.Size = new System.Drawing.Size(320, 25);
            this.cboTaiXe.TabIndex = 8;
            // 
            // lblKhoiHanh
            // 
            this.lblKhoiHanh.AutoSize = true;
            this.lblKhoiHanh.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblKhoiHanh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblKhoiHanh.Location = new System.Drawing.Point(18, 264);
            this.lblKhoiHanh.Name = "lblKhoiHanh";
            this.lblKhoiHanh.Size = new System.Drawing.Size(88, 15);
            this.lblKhoiHanh.TabIndex = 9;
            this.lblKhoiHanh.Text = "Giờ khởi hành";
            // 
            // dtpKhoiHanh
            // 
            this.dtpKhoiHanh.CustomFormat = "dd/MM/yyyy  HH:mm";
            this.dtpKhoiHanh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpKhoiHanh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpKhoiHanh.Location = new System.Drawing.Point(18, 282);
            this.dtpKhoiHanh.Name = "dtpKhoiHanh";
            this.dtpKhoiHanh.ShowUpDown = true;
            this.dtpKhoiHanh.Size = new System.Drawing.Size(228, 24);
            this.dtpKhoiHanh.TabIndex = 10;
            // 
            // lblGiaVe
            // 
            this.lblGiaVe.AutoSize = true;
            this.lblGiaVe.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblGiaVe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblGiaVe.Location = new System.Drawing.Point(18, 318);
            this.lblGiaVe.Name = "lblGiaVe";
            this.lblGiaVe.Size = new System.Drawing.Size(62, 15);
            this.lblGiaVe.TabIndex = 11;
            this.lblGiaVe.Text = "Giá vé (đ)";
            // 
            // txtGiaVe
            // 
            this.txtGiaVe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGiaVe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtGiaVe.Location = new System.Drawing.Point(18, 336);
            this.txtGiaVe.Name = "txtGiaVe";
            this.txtGiaVe.Size = new System.Drawing.Size(150, 24);
            this.txtGiaVe.TabIndex = 12;
            this.txtGiaVe.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblSoGhe
            // 
            this.lblSoGhe.AutoSize = true;
            this.lblSoGhe.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSoGhe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblSoGhe.Location = new System.Drawing.Point(188, 318);
            this.lblSoGhe.Name = "lblSoGhe";
            this.lblSoGhe.Size = new System.Drawing.Size(44, 15);
            this.lblSoGhe.TabIndex = 13;
            this.lblSoGhe.Text = "Số ghế";
            // 
            // numSoGhe
            // 
            this.numSoGhe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numSoGhe.Location = new System.Drawing.Point(188, 336);
            this.numSoGhe.Maximum = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.numSoGhe.Minimum = new decimal(new int[] {
            4,
            0,
            0,
            0});
            this.numSoGhe.Name = "numSoGhe";
            this.numSoGhe.Size = new System.Drawing.Size(150, 24);
            this.numSoGhe.TabIndex = 14;
            this.numSoGhe.Value = new decimal(new int[] {
            34,
            0,
            0,
            0});
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblTrangThai.Location = new System.Drawing.Point(18, 372);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(59, 15);
            this.lblTrangThai.TabIndex = 15;
            this.lblTrangThai.Text = "Trạng thái";
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboTrangThai.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboTrangThai.FormattingEnabled = true;
            this.cboTrangThai.Location = new System.Drawing.Point(18, 390);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(320, 25);
            this.cboTrangThai.TabIndex = 16;
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.FlatAppearance.BorderSize = 0;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(18, 448);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(100, 36);
            this.btnThem.TabIndex = 17;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.White;
            this.btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSua.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSua.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnSua.Location = new System.Drawing.Point(124, 448);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(100, 36);
            this.btnSua.TabIndex = 18;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.White;
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnXoa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnXoa.Location = new System.Drawing.Point(230, 448);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(108, 36);
            this.btnXoa.TabIndex = 19;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuu.FlatAppearance.BorderSize = 0;
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(18, 496);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(152, 40);
            this.btnLuu.TabIndex = 20;
            this.btnLuu.Text = "LƯU";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.BackColor = System.Drawing.Color.White;
            this.btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuy.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnHuy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnHuy.Location = new System.Drawing.Point(186, 496);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(152, 40);
            this.btnHuy.TabIndex = 21;
            this.btnHuy.Text = "Hủy thay đổi";
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // frmQuanLyChuyenXe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1200, 740);
            this.Controls.Add(this.panelGrid);
            this.Controls.Add(this.panelDetail);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmQuanLyChuyenXe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quản lý chuyến xe";
            this.Load += new System.EventHandler(this.frmQuanLyChuyenXe_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChuyen)).EndInit();
            this.panelDetail.ResumeLayout(false);
            this.panelDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoGhe)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTim;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblLocTrangThai;
        private System.Windows.Forms.ComboBox cboLocTrangThai;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Button btnLamMoiLoc;
        private System.Windows.Forms.Label lblKetQua;
        private System.Windows.Forms.Panel panelTopLine;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.DataGridView dgvChuyen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaChuyen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenTuyen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBienSo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTaiXe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKhoiHanh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGiaVe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoGhe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.Panel panelDetail;
        private System.Windows.Forms.Label lblTieuDeChiTiet;
        private System.Windows.Forms.Label lblMaChuyen;
        private System.Windows.Forms.TextBox txtMaChuyen;
        private System.Windows.Forms.Label lblTuyen;
        private System.Windows.Forms.ComboBox cboTuyen;
        private System.Windows.Forms.Label lblXe;
        private System.Windows.Forms.ComboBox cboXe;
        private System.Windows.Forms.Label lblTaiXe;
        private System.Windows.Forms.ComboBox cboTaiXe;
        private System.Windows.Forms.Label lblKhoiHanh;
        private System.Windows.Forms.DateTimePicker dtpKhoiHanh;
        private System.Windows.Forms.Label lblGiaVe;
        private System.Windows.Forms.TextBox txtGiaVe;
        private System.Windows.Forms.Label lblSoGhe;
        private System.Windows.Forms.NumericUpDown numSoGhe;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
    }
}
