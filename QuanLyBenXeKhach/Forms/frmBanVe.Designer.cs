namespace QuanLyBenXeKhach.Forms
{
    partial class frmBanVe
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
            this.lblTuyen = new System.Windows.Forms.Label();
            this.cboTuyen = new System.Windows.Forms.ComboBox();
            this.lblNgay = new System.Windows.Forms.Label();
            this.dtpNgay = new System.Windows.Forms.DateTimePicker();
            this.lblChuyen = new System.Windows.Forms.Label();
            this.cboChuyen = new System.Windows.Forms.ComboBox();
            this.btnLocChuyen = new System.Windows.Forms.Button();
            this.lblKetQua = new System.Windows.Forms.Label();
            this.panelTopLine = new System.Windows.Forms.Panel();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.lblSoDoGhe = new System.Windows.Forms.Label();
            this.panelMauTrong = new System.Windows.Forms.Panel();
            this.lblChuThichTrong = new System.Windows.Forms.Label();
            this.panelMauDaBan = new System.Windows.Forms.Panel();
            this.lblChuThichDaBan = new System.Windows.Forms.Label();
            this.panelMauDangChon = new System.Windows.Forms.Panel();
            this.lblChuThichDangChon = new System.Windows.Forms.Label();
            this.panelSeats = new System.Windows.Forms.Panel();
            this.lblChuThichChan = new System.Windows.Forms.Label();
            this.panelRight = new System.Windows.Forms.Panel();
            this.groupKhach = new System.Windows.Forms.Panel();
            this.lblTieuDeKhach = new System.Windows.Forms.Label();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.chkKhachVIP = new System.Windows.Forms.CheckBox();
            this.groupVe = new System.Windows.Forms.Panel();
            this.lblTieuDeVe = new System.Windows.Forms.Label();
            this.dgvVe = new System.Windows.Forms.DataGridView();
            this.colGhe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colChuyen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblSoVe = new System.Windows.Forms.Label();
            this.groupThanhToan = new System.Windows.Forms.Panel();
            this.lblTongCaption = new System.Windows.Forms.Label();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.lblHTTT = new System.Windows.Forms.Label();
            this.cboHinhThuc = new System.Windows.Forms.ComboBox();
            this.btnThanhToan = new System.Windows.Forms.Button();
            this.btnXoaVe = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnInVe = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.groupKhach.SuspendLayout();
            this.groupVe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVe)).BeginInit();
            this.groupThanhToan.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.lblTieuDe);
            this.panelTop.Controls.Add(this.lblTuyen);
            this.panelTop.Controls.Add(this.cboTuyen);
            this.panelTop.Controls.Add(this.lblNgay);
            this.panelTop.Controls.Add(this.dtpNgay);
            this.panelTop.Controls.Add(this.lblChuyen);
            this.panelTop.Controls.Add(this.cboChuyen);
            this.panelTop.Controls.Add(this.btnLocChuyen);
            this.panelTop.Controls.Add(this.lblKetQua);
            this.panelTop.Controls.Add(this.panelTopLine);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1200, 96);
            this.panelTop.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.lblTieuDe.Location = new System.Drawing.Point(22, 12);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(172, 25);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "BÁN VÉ / ĐẶT VÉ";
            // 
            // lblTuyen
            // 
            this.lblTuyen.AutoSize = true;
            this.lblTuyen.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTuyen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblTuyen.Location = new System.Drawing.Point(24, 45);
            this.lblTuyen.Name = "lblTuyen";
            this.lblTuyen.Size = new System.Drawing.Size(52, 15);
            this.lblTuyen.TabIndex = 1;
            this.lblTuyen.Text = "Tuyến xe";
            // 
            // cboTuyen
            // 
            this.cboTuyen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTuyen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboTuyen.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboTuyen.FormattingEnabled = true;
            this.cboTuyen.Location = new System.Drawing.Point(24, 63);
            this.cboTuyen.Name = "cboTuyen";
            this.cboTuyen.Size = new System.Drawing.Size(300, 25);
            this.cboTuyen.TabIndex = 2;
            // 
            // lblNgay
            // 
            this.lblNgay.AutoSize = true;
            this.lblNgay.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNgay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblNgay.Location = new System.Drawing.Point(340, 45);
            this.lblNgay.Name = "lblNgay";
            this.lblNgay.Size = new System.Drawing.Size(44, 15);
            this.lblNgay.TabIndex = 3;
            this.lblNgay.Text = "Ngày đi";
            // 
            // dtpNgay
            // 
            this.dtpNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpNgay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgay.Location = new System.Drawing.Point(340, 63);
            this.dtpNgay.Name = "dtpNgay";
            this.dtpNgay.Size = new System.Drawing.Size(152, 24);
            this.dtpNgay.TabIndex = 4;
            // 
            // lblChuyen
            // 
            this.lblChuyen.AutoSize = true;
            this.lblChuyen.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblChuyen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblChuyen.Location = new System.Drawing.Point(508, 45);
            this.lblChuyen.Name = "lblChuyen";
            this.lblChuyen.Size = new System.Drawing.Size(60, 15);
            this.lblChuyen.TabIndex = 5;
            this.lblChuyen.Text = "Chuyến xe";
            // 
            // cboChuyen
            // 
            this.cboChuyen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboChuyen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboChuyen.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboChuyen.FormattingEnabled = true;
            this.cboChuyen.Location = new System.Drawing.Point(508, 63);
            this.cboChuyen.Name = "cboChuyen";
            this.cboChuyen.Size = new System.Drawing.Size(372, 25);
            this.cboChuyen.TabIndex = 6;
            this.cboChuyen.SelectedIndexChanged += new System.EventHandler(this.cboChuyen_SelectedIndexChanged);
            // 
            // btnLocChuyen
            // 
            this.btnLocChuyen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnLocChuyen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLocChuyen.FlatAppearance.BorderSize = 0;
            this.btnLocChuyen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLocChuyen.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLocChuyen.ForeColor = System.Drawing.Color.White;
            this.btnLocChuyen.Location = new System.Drawing.Point(896, 62);
            this.btnLocChuyen.Name = "btnLocChuyen";
            this.btnLocChuyen.Size = new System.Drawing.Size(110, 28);
            this.btnLocChuyen.TabIndex = 7;
            this.btnLocChuyen.Text = "Lọc chuyến";
            this.btnLocChuyen.UseVisualStyleBackColor = false;
            this.btnLocChuyen.Click += new System.EventHandler(this.btnLocChuyen_Click);
            // 
            // lblKetQua
            // 
            this.lblKetQua.AutoSize = true;
            this.lblKetQua.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKetQua.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblKetQua.Location = new System.Drawing.Point(1018, 68);
            this.lblKetQua.Name = "lblKetQua";
            this.lblKetQua.Size = new System.Drawing.Size(16, 15);
            this.lblKetQua.TabIndex = 8;
            this.lblKetQua.Text = "...";
            // 
            // panelTopLine
            // 
            this.panelTopLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.panelTopLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelTopLine.Location = new System.Drawing.Point(0, 95);
            this.panelTopLine.Name = "panelTopLine";
            this.panelTopLine.Size = new System.Drawing.Size(1200, 1);
            this.panelTopLine.TabIndex = 9;
            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.White;
            this.panelLeft.Controls.Add(this.lblSoDoGhe);
            this.panelLeft.Controls.Add(this.panelMauTrong);
            this.panelLeft.Controls.Add(this.lblChuThichTrong);
            this.panelLeft.Controls.Add(this.panelMauDaBan);
            this.panelLeft.Controls.Add(this.lblChuThichDaBan);
            this.panelLeft.Controls.Add(this.panelMauDangChon);
            this.panelLeft.Controls.Add(this.lblChuThichDangChon);
            this.panelLeft.Controls.Add(this.panelSeats);
            this.panelLeft.Controls.Add(this.lblChuThichChan);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 96);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(430, 644);
            this.panelLeft.TabIndex = 1;
            // 
            // lblSoDoGhe
            // 
            this.lblSoDoGhe.AutoSize = true;
            this.lblSoDoGhe.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSoDoGhe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblSoDoGhe.Location = new System.Drawing.Point(20, 14);
            this.lblSoDoGhe.Name = "lblSoDoGhe";
            this.lblSoDoGhe.Size = new System.Drawing.Size(86, 19);
            this.lblSoDoGhe.TabIndex = 0;
            this.lblSoDoGhe.Text = "SƠ ĐỒ GHẾ";
            // 
            // panelMauTrong
            // 
            this.panelMauTrong.BackColor = System.Drawing.Color.White;
            this.panelMauTrong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelMauTrong.Location = new System.Drawing.Point(22, 44);
            this.panelMauTrong.Name = "panelMauTrong";
            this.panelMauTrong.Size = new System.Drawing.Size(14, 14);
            this.panelMauTrong.TabIndex = 1;
            // 
            // lblChuThichTrong
            // 
            this.lblChuThichTrong.AutoSize = true;
            this.lblChuThichTrong.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblChuThichTrong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblChuThichTrong.Location = new System.Drawing.Point(42, 43);
            this.lblChuThichTrong.Name = "lblChuThichTrong";
            this.lblChuThichTrong.Size = new System.Drawing.Size(37, 15);
            this.lblChuThichTrong.TabIndex = 2;
            this.lblChuThichTrong.Text = "Trống";
            // 
            // panelMauDaBan
            // 
            this.panelMauDaBan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.panelMauDaBan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelMauDaBan.Location = new System.Drawing.Point(112, 44);
            this.panelMauDaBan.Name = "panelMauDaBan";
            this.panelMauDaBan.Size = new System.Drawing.Size(14, 14);
            this.panelMauDaBan.TabIndex = 3;
            // 
            // lblChuThichDaBan
            // 
            this.lblChuThichDaBan.AutoSize = true;
            this.lblChuThichDaBan.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblChuThichDaBan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblChuThichDaBan.Location = new System.Drawing.Point(132, 43);
            this.lblChuThichDaBan.Name = "lblChuThichDaBan";
            this.lblChuThichDaBan.Size = new System.Drawing.Size(47, 15);
            this.lblChuThichDaBan.TabIndex = 4;
            this.lblChuThichDaBan.Text = "Đã bán";
            // 
            // panelMauDangChon
            // 
            this.panelMauDangChon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.panelMauDangChon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelMauDangChon.Location = new System.Drawing.Point(212, 44);
            this.panelMauDangChon.Name = "panelMauDangChon";
            this.panelMauDangChon.Size = new System.Drawing.Size(14, 14);
            this.panelMauDangChon.TabIndex = 5;
            // 
            // lblChuThichDangChon
            // 
            this.lblChuThichDangChon.AutoSize = true;
            this.lblChuThichDangChon.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblChuThichDangChon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblChuThichDangChon.Location = new System.Drawing.Point(232, 43);
            this.lblChuThichDangChon.Name = "lblChuThichDangChon";
            this.lblChuThichDangChon.Size = new System.Drawing.Size(70, 15);
            this.lblChuThichDangChon.TabIndex = 6;
            this.lblChuThichDangChon.Text = "Đang chọn";
            // 
            // panelSeats
            // 
            this.panelSeats.AutoScroll = true;
            this.panelSeats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.panelSeats.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelSeats.Location = new System.Drawing.Point(20, 72);
            this.panelSeats.Name = "panelSeats";
            this.panelSeats.Size = new System.Drawing.Size(390, 530);
            this.panelSeats.TabIndex = 7;
            // 
            // lblChuThichChan
            // 
            this.lblChuThichChan.AutoSize = true;
            this.lblChuThichChan.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblChuThichChan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblChuThichChan.Location = new System.Drawing.Point(20, 612);
            this.lblChuThichChan.Name = "lblChuThichChan";
            this.lblChuThichChan.Size = new System.Drawing.Size(262, 15);
            this.lblChuThichChan.TabIndex = 8;
            this.lblChuThichChan.Text = "Nhấn vào ghế trống để thêm vé vào danh sách.";
            // 
            // panelRight
            // 
            this.panelRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelRight.Controls.Add(this.groupKhach);
            this.panelRight.Controls.Add(this.groupVe);
            this.panelRight.Controls.Add(this.groupThanhToan);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Location = new System.Drawing.Point(430, 96);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(770, 644);
            this.panelRight.TabIndex = 2;
            // 
            // groupKhach
            // 
            this.groupKhach.BackColor = System.Drawing.Color.White;
            this.groupKhach.Controls.Add(this.lblTieuDeKhach);
            this.groupKhach.Controls.Add(this.lblHoTen);
            this.groupKhach.Controls.Add(this.txtHoTen);
            this.groupKhach.Controls.Add(this.lblSDT);
            this.groupKhach.Controls.Add(this.txtSDT);
            this.groupKhach.Controls.Add(this.lblEmail);
            this.groupKhach.Controls.Add(this.txtEmail);
            this.groupKhach.Controls.Add(this.chkKhachVIP);
            this.groupKhach.Location = new System.Drawing.Point(16, 12);
            this.groupKhach.Name = "groupKhach";
            this.groupKhach.Size = new System.Drawing.Size(738, 164);
            this.groupKhach.TabIndex = 0;
            // 
            // lblTieuDeKhach
            // 
            this.lblTieuDeKhach.AutoSize = true;
            this.lblTieuDeKhach.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeKhach.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTieuDeKhach.Location = new System.Drawing.Point(16, 12);
            this.lblTieuDeKhach.Name = "lblTieuDeKhach";
            this.lblTieuDeKhach.Size = new System.Drawing.Size(175, 19);
            this.lblTieuDeKhach.TabIndex = 0;
            this.lblTieuDeKhach.Text = "THÔNG TIN KHÁCH HÀNG";
            // 
            // lblHoTen
            // 
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblHoTen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblHoTen.Location = new System.Drawing.Point(16, 42);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(70, 15);
            this.lblHoTen.TabIndex = 1;
            this.lblHoTen.Text = "Họ và tên *";
            // 
            // txtHoTen
            // 
            this.txtHoTen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHoTen.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtHoTen.Location = new System.Drawing.Point(16, 62);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(330, 24);
            this.txtHoTen.TabIndex = 2;
            // 
            // lblSDT
            // 
            this.lblSDT.AutoSize = true;
            this.lblSDT.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSDT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblSDT.Location = new System.Drawing.Point(364, 42);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(78, 15);
            this.lblSDT.TabIndex = 3;
            this.lblSDT.Text = "Số điện thoại";
            // 
            // txtSDT
            // 
            this.txtSDT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSDT.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSDT.Location = new System.Drawing.Point(364, 62);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(200, 24);
            this.txtSDT.TabIndex = 4;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblEmail.Location = new System.Drawing.Point(16, 100);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(36, 15);
            this.lblEmail.TabIndex = 5;
            this.lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtEmail.Location = new System.Drawing.Point(16, 120);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(330, 24);
            this.txtEmail.TabIndex = 6;
            // 
            // chkKhachVIP
            // 
            this.chkKhachVIP.AutoSize = true;
            this.chkKhachVIP.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkKhachVIP.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.chkKhachVIP.Location = new System.Drawing.Point(364, 118);
            this.chkKhachVIP.Name = "chkKhachVIP";
            this.chkKhachVIP.Size = new System.Drawing.Size(148, 19);
            this.chkKhachVIP.TabIndex = 7;
            this.chkKhachVIP.Text = "Khách VIP (giảm 10%)";
            this.chkKhachVIP.UseVisualStyleBackColor = true;
            this.chkKhachVIP.CheckedChanged += new System.EventHandler(this.chkKhachVIP_CheckedChanged);
            // 
            // groupVe
            // 
            this.groupVe.BackColor = System.Drawing.Color.White;
            this.groupVe.Controls.Add(this.lblTieuDeVe);
            this.groupVe.Controls.Add(this.dgvVe);
            this.groupVe.Controls.Add(this.lblSoVe);
            this.groupVe.Location = new System.Drawing.Point(16, 186);
            this.groupVe.Name = "groupVe";
            this.groupVe.Size = new System.Drawing.Size(738, 250);
            this.groupVe.TabIndex = 1;
            // 
            // lblTieuDeVe
            // 
            this.lblTieuDeVe.AutoSize = true;
            this.lblTieuDeVe.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeVe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTieuDeVe.Location = new System.Drawing.Point(16, 12);
            this.lblTieuDeVe.Name = "lblTieuDeVe";
            this.lblTieuDeVe.Size = new System.Drawing.Size(104, 19);
            this.lblTieuDeVe.TabIndex = 0;
            this.lblTieuDeVe.Text = "VÉ ĐÃ CHỌN";
            // 
            // dgvVe
            // 
            this.dgvVe.AllowUserToAddRows = false;
            this.dgvVe.AllowUserToDeleteRows = false;
            this.dgvVe.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVe.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.dgvVe.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvVe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVe.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colGhe,
            this.colChuyen,
            this.colGia});
            this.dgvVe.Location = new System.Drawing.Point(16, 38);
            this.dgvVe.Name = "dgvVe";
            this.dgvVe.ReadOnly = true;
            this.dgvVe.RowHeadersVisible = false;
            this.dgvVe.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVe.Size = new System.Drawing.Size(706, 160);
            this.dgvVe.TabIndex = 1;
            // 
            // colGhe
            // 
            this.colGhe.HeaderText = "Vị trí ghế";
            this.colGhe.Name = "colGhe";
            // 
            // colChuyen
            // 
            this.colChuyen.HeaderText = "Chuyến xe";
            this.colChuyen.Name = "colChuyen";
            // 
            // colGia
            // 
            this.colGia.HeaderText = "Giá vé (VNĐ)";
            this.colGia.Name = "colGia";
            // 
            // lblSoVe
            // 
            this.lblSoVe.AutoSize = true;
            this.lblSoVe.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSoVe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSoVe.Location = new System.Drawing.Point(16, 208);
            this.lblSoVe.Name = "lblSoVe";
            this.lblSoVe.Size = new System.Drawing.Size(130, 15);
            this.lblSoVe.TabIndex = 2;
            this.lblSoVe.Text = "Chưa chọn vé nào.";
            // 
            // groupThanhToan
            // 
            this.groupThanhToan.BackColor = System.Drawing.Color.White;
            this.groupThanhToan.Controls.Add(this.lblTongCaption);
            this.groupThanhToan.Controls.Add(this.lblTongTien);
            this.groupThanhToan.Controls.Add(this.lblHTTT);
            this.groupThanhToan.Controls.Add(this.cboHinhThuc);
            this.groupThanhToan.Controls.Add(this.btnThanhToan);
            this.groupThanhToan.Controls.Add(this.btnXoaVe);
            this.groupThanhToan.Controls.Add(this.btnLamMoi);
            this.groupThanhToan.Controls.Add(this.btnInVe);
            this.groupThanhToan.Location = new System.Drawing.Point(16, 448);
            this.groupThanhToan.Name = "groupThanhToan";
            this.groupThanhToan.Size = new System.Drawing.Size(738, 182);
            this.groupThanhToan.TabIndex = 2;
            // 
            // lblTongCaption
            // 
            this.lblTongCaption.AutoSize = true;
            this.lblTongCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTongCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTongCaption.Location = new System.Drawing.Point(16, 14);
            this.lblTongCaption.Name = "lblTongCaption";
            this.lblTongCaption.Size = new System.Drawing.Size(156, 15);
            this.lblTongCaption.TabIndex = 0;
            this.lblTongCaption.Text = "TỔNG TIỀN THANH TOÁN";
            // 
            // lblTongTien
            // 
            this.lblTongTien.AutoSize = true;
            this.lblTongTien.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTongTien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblTongTien.Location = new System.Drawing.Point(12, 32);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(62, 45);
            this.lblTongTien.TabIndex = 1;
            this.lblTongTien.Text = "0 đ";
            // 
            // lblHTTT
            // 
            this.lblHTTT.AutoSize = true;
            this.lblHTTT.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblHTTT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblHTTT.Location = new System.Drawing.Point(330, 16);
            this.lblHTTT.Name = "lblHTTT";
            this.lblHTTT.Size = new System.Drawing.Size(122, 15);
            this.lblHTTT.TabIndex = 2;
            this.lblHTTT.Text = "Hình thức thanh toán";
            // 
            // cboHinhThuc
            // 
            this.cboHinhThuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHinhThuc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboHinhThuc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboHinhThuc.FormattingEnabled = true;
            this.cboHinhThuc.Location = new System.Drawing.Point(330, 36);
            this.cboHinhThuc.Name = "cboHinhThuc";
            this.cboHinhThuc.Size = new System.Drawing.Size(200, 25);
            this.cboHinhThuc.TabIndex = 3;
            // 
            // btnThanhToan
            // 
            this.btnThanhToan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnThanhToan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThanhToan.FlatAppearance.BorderSize = 0;
            this.btnThanhToan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThanhToan.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnThanhToan.ForeColor = System.Drawing.Color.White;
            this.btnThanhToan.Location = new System.Drawing.Point(546, 26);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new System.Drawing.Size(176, 46);
            this.btnThanhToan.TabIndex = 4;
            this.btnThanhToan.Text = "THANH TOÁN";
            this.btnThanhToan.UseVisualStyleBackColor = false;
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);
            // 
            // btnXoaVe
            // 
            this.btnXoaVe.BackColor = System.Drawing.Color.White;
            this.btnXoaVe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoaVe.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnXoaVe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaVe.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnXoaVe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnXoaVe.Location = new System.Drawing.Point(430, 96);
            this.btnXoaVe.Name = "btnXoaVe";
            this.btnXoaVe.Size = new System.Drawing.Size(96, 34);
            this.btnXoaVe.TabIndex = 5;
            this.btnXoaVe.Text = "Bỏ vé";
            this.btnXoaVe.UseVisualStyleBackColor = false;
            this.btnXoaVe.Click += new System.EventHandler(this.btnXoaVe_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.White;
            this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnLamMoi.Location = new System.Drawing.Point(534, 96);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(96, 34);
            this.btnLamMoi.TabIndex = 6;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnInVe
            // 
            this.btnInVe.BackColor = System.Drawing.Color.White;
            this.btnInVe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInVe.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnInVe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInVe.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnInVe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnInVe.Location = new System.Drawing.Point(638, 96);
            this.btnInVe.Name = "btnInVe";
            this.btnInVe.Size = new System.Drawing.Size(86, 34);
            this.btnInVe.TabIndex = 7;
            this.btnInVe.Text = "In vé";
            this.btnInVe.UseVisualStyleBackColor = false;
            this.btnInVe.Click += new System.EventHandler(this.btnInVe_Click);
            // 
            // frmBanVe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1200, 740);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmBanVe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Bán vé - đặt vé";
            this.Load += new System.EventHandler(this.frmBanVe_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            this.panelRight.ResumeLayout(false);
            this.groupKhach.ResumeLayout(false);
            this.groupKhach.PerformLayout();
            this.groupVe.ResumeLayout(false);
            this.groupVe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVe)).EndInit();
            this.groupThanhToan.ResumeLayout(false);
            this.groupThanhToan.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTuyen;
        private System.Windows.Forms.ComboBox cboTuyen;
        private System.Windows.Forms.Label lblNgay;
        private System.Windows.Forms.DateTimePicker dtpNgay;
        private System.Windows.Forms.Label lblChuyen;
        private System.Windows.Forms.ComboBox cboChuyen;
        private System.Windows.Forms.Button btnLocChuyen;
        private System.Windows.Forms.Label lblKetQua;
        private System.Windows.Forms.Panel panelTopLine;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Label lblSoDoGhe;
        private System.Windows.Forms.Panel panelMauTrong;
        private System.Windows.Forms.Label lblChuThichTrong;
        private System.Windows.Forms.Panel panelMauDaBan;
        private System.Windows.Forms.Label lblChuThichDaBan;
        private System.Windows.Forms.Panel panelMauDangChon;
        private System.Windows.Forms.Label lblChuThichDangChon;
        private System.Windows.Forms.Panel panelSeats;
        private System.Windows.Forms.Label lblChuThichChan;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Panel groupKhach;
        private System.Windows.Forms.Label lblTieuDeKhach;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.CheckBox chkKhachVIP;
        private System.Windows.Forms.Panel groupVe;
        private System.Windows.Forms.Label lblTieuDeVe;
        private System.Windows.Forms.DataGridView dgvVe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGhe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChuyen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGia;
        private System.Windows.Forms.Label lblSoVe;
        private System.Windows.Forms.Panel groupThanhToan;
        private System.Windows.Forms.Label lblTongCaption;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Label lblHTTT;
        private System.Windows.Forms.ComboBox cboHinhThuc;
        private System.Windows.Forms.Button btnThanhToan;
        private System.Windows.Forms.Button btnXoaVe;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnInVe;
    }
}
