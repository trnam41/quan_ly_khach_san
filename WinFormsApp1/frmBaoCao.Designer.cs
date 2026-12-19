#nullable disable

namespace QuanLyKhachSan.View
{
    partial class frmBaoCao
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle alternatingStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle centerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle countStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle revenueStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle avgStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.grpKetQua = new System.Windows.Forms.GroupBox();
            this.dgvBaoCao = new System.Windows.Forms.DataGridView();
            this.colKy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLuot = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDoanhThu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrungBinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTongHop = new System.Windows.Forms.Panel();
            this.tlpTongHop = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCardSoKy = new System.Windows.Forms.Panel();
            this.lblTongSoKy = new System.Windows.Forms.Label();
            this.lblTieuDeSoKy = new System.Windows.Forms.Label();
            this.pnlCardLuotThue = new System.Windows.Forms.Panel();
            this.lblTongLuotThue = new System.Windows.Forms.Label();
            this.lblTieuDeLuotThue = new System.Windows.Forms.Label();
            this.pnlCardDoanhThu = new System.Windows.Forms.Panel();
            this.lblTongDoanhThu = new System.Windows.Forms.Label();
            this.lblTieuDeDoanhThu = new System.Windows.Forms.Label();
            this.grpBoLoc = new System.Windows.Forms.GroupBox();
            this.btnDong = new System.Windows.Forms.Button();
            this.btnXuatCsv = new System.Windows.Forms.Button();
            this.btnNamNay = new System.Windows.Forms.Button();
            this.btnThangNay = new System.Windows.Forms.Button();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.radTheoThang = new System.Windows.Forms.RadioButton();
            this.radTheoNgay = new System.Windows.Forms.RadioButton();
            this.lblNhomTheo = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.pnlMain.SuspendLayout();
            this.grpKetQua.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoCao)).BeginInit();
            this.pnlTongHop.SuspendLayout();
            this.tlpTongHop.SuspendLayout();
            this.pnlCardSoKy.SuspendLayout();
            this.pnlCardLuotThue.SuspendLayout();
            this.pnlCardDoanhThu.SuspendLayout();
            this.grpBoLoc.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(940, 48);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "BÁO CÁO & THỐNG KÊ DOANH THU";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.grpKetQua);
            this.pnlMain.Controls.Add(this.pnlTongHop);
            this.pnlMain.Controls.Add(this.grpBoLoc);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 48);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(14, 10, 14, 12);
            this.pnlMain.Size = new System.Drawing.Size(940, 552);
            this.pnlMain.TabIndex = 1;
            // 
            // grpKetQua
            // 
            this.grpKetQua.Controls.Add(this.dgvBaoCao);
            this.grpKetQua.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpKetQua.Location = new System.Drawing.Point(14, 208);
            this.grpKetQua.Name = "grpKetQua";
            this.grpKetQua.Padding = new System.Windows.Forms.Padding(8, 6, 8, 8);
            this.grpKetQua.Size = new System.Drawing.Size(912, 332);
            this.grpKetQua.TabIndex = 2;
            this.grpKetQua.TabStop = false;
            this.grpKetQua.Text = "Chi tiết doanh thu theo kỳ";
            // 
            // dgvBaoCao
            // 
            this.dgvBaoCao.AllowUserToAddRows = false;
            this.dgvBaoCao.AllowUserToDeleteRows = false;
            this.dgvBaoCao.AllowUserToResizeRows = false;
            alternatingStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.dgvBaoCao.AlternatingRowsDefaultCellStyle = alternatingStyle;
            this.dgvBaoCao.AutoGenerateColumns = false;
            this.dgvBaoCao.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBaoCao.BackgroundColor = System.Drawing.Color.White;
            this.dgvBaoCao.ColumnHeadersHeight = 34;
            this.dgvBaoCao.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colKy,
                this.colSoLuot,
                this.colDoanhThu,
                this.colTrungBinh
            });
            this.dgvBaoCao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBaoCao.Location = new System.Drawing.Point(8, 25);
            this.dgvBaoCao.MultiSelect = false;
            this.dgvBaoCao.Name = "dgvBaoCao";
            this.dgvBaoCao.ReadOnly = true;
            this.dgvBaoCao.RowHeadersVisible = false;
            this.dgvBaoCao.RowTemplate.Height = 30;
            this.dgvBaoCao.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBaoCao.Size = new System.Drawing.Size(896, 299);
            this.dgvBaoCao.TabIndex = 9;
            // 
            // colKy
            // 
            this.colKy.DataPropertyName = "Period";
            centerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colKy.DefaultCellStyle = centerStyle;
            this.colKy.FillWeight = 24F;
            this.colKy.HeaderText = "Ngày trả phòng";
            this.colKy.Name = "colKy";
            this.colKy.ReadOnly = true;
            // 
            // colSoLuot
            // 
            this.colSoLuot.DataPropertyName = "BookingCount";
            countStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            countStyle.Format = "N0";
            this.colSoLuot.DefaultCellStyle = countStyle;
            this.colSoLuot.FillWeight = 20F;
            this.colSoLuot.HeaderText = "Số lượt thuê";
            this.colSoLuot.Name = "colSoLuot";
            this.colSoLuot.ReadOnly = true;
            // 
            // colDoanhThu
            // 
            this.colDoanhThu.DataPropertyName = "TotalRevenue";
            revenueStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            revenueStyle.Format = "N0";
            this.colDoanhThu.DefaultCellStyle = revenueStyle;
            this.colDoanhThu.FillWeight = 30F;
            this.colDoanhThu.HeaderText = "Tổng doanh thu (VNĐ)";
            this.colDoanhThu.Name = "colDoanhThu";
            this.colDoanhThu.ReadOnly = true;
            // 
            // colTrungBinh
            // 
            this.colTrungBinh.DataPropertyName = "AverageRevenue";
            avgStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            avgStyle.Format = "N0";
            this.colTrungBinh.DefaultCellStyle = avgStyle;
            this.colTrungBinh.FillWeight = 26F;
            this.colTrungBinh.HeaderText = "Doanh thu TB / lượt (VNĐ)";
            this.colTrungBinh.Name = "colTrungBinh";
            this.colTrungBinh.ReadOnly = true;
            // 
            // pnlTongHop
            // 
            this.pnlTongHop.Controls.Add(this.tlpTongHop);
            this.pnlTongHop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTongHop.Location = new System.Drawing.Point(14, 118);
            this.pnlTongHop.Name = "pnlTongHop";
            this.pnlTongHop.Padding = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.pnlTongHop.Size = new System.Drawing.Size(912, 90);
            this.pnlTongHop.TabIndex = 1;
            // 
            // tlpTongHop
            // 
            this.tlpTongHop.ColumnCount = 3;
            this.tlpTongHop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpTongHop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpTongHop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tlpTongHop.Controls.Add(this.pnlCardSoKy, 0, 0);
            this.tlpTongHop.Controls.Add(this.pnlCardLuotThue, 1, 0);
            this.tlpTongHop.Controls.Add(this.pnlCardDoanhThu, 2, 0);
            this.tlpTongHop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTongHop.Location = new System.Drawing.Point(0, 8);
            this.tlpTongHop.Name = "tlpTongHop";
            this.tlpTongHop.RowCount = 1;
            this.tlpTongHop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTongHop.Size = new System.Drawing.Size(912, 74);
            this.tlpTongHop.TabIndex = 0;
            // 
            // pnlCardSoKy
            // 
            this.pnlCardSoKy.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlCardSoKy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardSoKy.Controls.Add(this.lblTongSoKy);
            this.pnlCardSoKy.Controls.Add(this.lblTieuDeSoKy);
            this.pnlCardSoKy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardSoKy.Location = new System.Drawing.Point(0, 0);
            this.pnlCardSoKy.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.pnlCardSoKy.Name = "pnlCardSoKy";
            this.pnlCardSoKy.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.pnlCardSoKy.Size = new System.Drawing.Size(297, 74);
            this.pnlCardSoKy.TabIndex = 0;
            // 
            // lblTongSoKy
            // 
            this.lblTongSoKy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTongSoKy.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTongSoKy.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTongSoKy.Location = new System.Drawing.Point(10, 28);
            this.lblTongSoKy.Name = "lblTongSoKy";
            this.lblTongSoKy.Size = new System.Drawing.Size(275, 38);
            this.lblTongSoKy.TabIndex = 1;
            this.lblTongSoKy.Text = "0 ngày";
            this.lblTongSoKy.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTieuDeSoKy
            // 
            this.lblTieuDeSoKy.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDeSoKy.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeSoKy.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblTieuDeSoKy.Location = new System.Drawing.Point(10, 6);
            this.lblTieuDeSoKy.Name = "lblTieuDeSoKy";
            this.lblTieuDeSoKy.Size = new System.Drawing.Size(275, 22);
            this.lblTieuDeSoKy.TabIndex = 0;
            this.lblTieuDeSoKy.Text = "SỐ KỲ CÓ DOANH THU";
            this.lblTieuDeSoKy.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlCardLuotThue
            // 
            this.pnlCardLuotThue.BackColor = System.Drawing.Color.FromArgb(236, 253, 245);
            this.pnlCardLuotThue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardLuotThue.Controls.Add(this.lblTongLuotThue);
            this.pnlCardLuotThue.Controls.Add(this.lblTieuDeLuotThue);
            this.pnlCardLuotThue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardLuotThue.Location = new System.Drawing.Point(309, 0);
            this.pnlCardLuotThue.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.pnlCardLuotThue.Name = "pnlCardLuotThue";
            this.pnlCardLuotThue.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.pnlCardLuotThue.Size = new System.Drawing.Size(291, 74);
            this.pnlCardLuotThue.TabIndex = 1;
            // 
            // lblTongLuotThue
            // 
            this.lblTongLuotThue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTongLuotThue.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTongLuotThue.ForeColor = System.Drawing.Color.FromArgb(4, 120, 87);
            this.lblTongLuotThue.Location = new System.Drawing.Point(10, 28);
            this.lblTongLuotThue.Name = "lblTongLuotThue";
            this.lblTongLuotThue.Size = new System.Drawing.Size(269, 38);
            this.lblTongLuotThue.TabIndex = 1;
            this.lblTongLuotThue.Text = "0 lượt";
            this.lblTongLuotThue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTieuDeLuotThue
            // 
            this.lblTieuDeLuotThue.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDeLuotThue.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeLuotThue.ForeColor = System.Drawing.Color.FromArgb(6, 95, 70);
            this.lblTieuDeLuotThue.Location = new System.Drawing.Point(10, 6);
            this.lblTieuDeLuotThue.Name = "lblTieuDeLuotThue";
            this.lblTieuDeLuotThue.Size = new System.Drawing.Size(269, 22);
            this.lblTieuDeLuotThue.TabIndex = 0;
            this.lblTieuDeLuotThue.Text = "TỔNG LƯỢT THUÊ (ĐÃ TRẢ PHÒNG)";
            this.lblTieuDeLuotThue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlCardDoanhThu
            // 
            this.pnlCardDoanhThu.BackColor = System.Drawing.Color.FromArgb(254, 243, 199);
            this.pnlCardDoanhThu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardDoanhThu.Controls.Add(this.lblTongDoanhThu);
            this.pnlCardDoanhThu.Controls.Add(this.lblTieuDeDoanhThu);
            this.pnlCardDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardDoanhThu.Location = new System.Drawing.Point(612, 0);
            this.pnlCardDoanhThu.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.pnlCardDoanhThu.Name = "pnlCardDoanhThu";
            this.pnlCardDoanhThu.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.pnlCardDoanhThu.Size = new System.Drawing.Size(300, 74);
            this.pnlCardDoanhThu.TabIndex = 2;
            // 
            // lblTongDoanhThu
            // 
            this.lblTongDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTongDoanhThu.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTongDoanhThu.ForeColor = System.Drawing.Color.FromArgb(180, 83, 9);
            this.lblTongDoanhThu.Location = new System.Drawing.Point(10, 28);
            this.lblTongDoanhThu.Name = "lblTongDoanhThu";
            this.lblTongDoanhThu.Size = new System.Drawing.Size(278, 38);
            this.lblTongDoanhThu.TabIndex = 1;
            this.lblTongDoanhThu.Text = "0 VNĐ";
            this.lblTongDoanhThu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTieuDeDoanhThu
            // 
            this.lblTieuDeDoanhThu.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDeDoanhThu.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeDoanhThu.ForeColor = System.Drawing.Color.FromArgb(146, 64, 14);
            this.lblTieuDeDoanhThu.Location = new System.Drawing.Point(10, 6);
            this.lblTieuDeDoanhThu.Name = "lblTieuDeDoanhThu";
            this.lblTieuDeDoanhThu.Size = new System.Drawing.Size(278, 22);
            this.lblTieuDeDoanhThu.TabIndex = 0;
            this.lblTieuDeDoanhThu.Text = "TỔNG DOANH THU";
            this.lblTieuDeDoanhThu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpBoLoc
            // 
            this.grpBoLoc.Controls.Add(this.btnDong);
            this.grpBoLoc.Controls.Add(this.btnXuatCsv);
            this.grpBoLoc.Controls.Add(this.btnNamNay);
            this.grpBoLoc.Controls.Add(this.btnThangNay);
            this.grpBoLoc.Controls.Add(this.btnThongKe);
            this.grpBoLoc.Controls.Add(this.radTheoThang);
            this.grpBoLoc.Controls.Add(this.radTheoNgay);
            this.grpBoLoc.Controls.Add(this.lblNhomTheo);
            this.grpBoLoc.Controls.Add(this.dtpDenNgay);
            this.grpBoLoc.Controls.Add(this.lblDenNgay);
            this.grpBoLoc.Controls.Add(this.dtpTuNgay);
            this.grpBoLoc.Controls.Add(this.lblTuNgay);
            this.grpBoLoc.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpBoLoc.Location = new System.Drawing.Point(14, 10);
            this.grpBoLoc.Name = "grpBoLoc";
            this.grpBoLoc.Size = new System.Drawing.Size(912, 108);
            this.grpBoLoc.TabIndex = 0;
            this.grpBoLoc.TabStop = false;
            this.grpBoLoc.Text = "Bộ lọc thống kê (chỉ tính các đơn đặt phòng đã Check-out)";
            // 
            // btnDong
            // 
            this.btnDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDong.Location = new System.Drawing.Point(792, 65);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(100, 32);
            this.btnDong.TabIndex = 8;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // btnXuatCsv
            // 
            this.btnXuatCsv.Location = new System.Drawing.Point(452, 65);
            this.btnXuatCsv.Name = "btnXuatCsv";
            this.btnXuatCsv.Size = new System.Drawing.Size(115, 32);
            this.btnXuatCsv.TabIndex = 7;
            this.btnXuatCsv.Text = "Xuất CSV";
            this.btnXuatCsv.UseVisualStyleBackColor = true;
            this.btnXuatCsv.Click += new System.EventHandler(this.btnXuatCsv_Click);
            // 
            // btnNamNay
            // 
            this.btnNamNay.Location = new System.Drawing.Point(337, 65);
            this.btnNamNay.Name = "btnNamNay";
            this.btnNamNay.Size = new System.Drawing.Size(105, 32);
            this.btnNamNay.TabIndex = 6;
            this.btnNamNay.Text = "Năm nay";
            this.btnNamNay.UseVisualStyleBackColor = true;
            this.btnNamNay.Click += new System.EventHandler(this.btnNamNay_Click);
            // 
            // btnThangNay
            // 
            this.btnThangNay.Location = new System.Drawing.Point(222, 65);
            this.btnThangNay.Name = "btnThangNay";
            this.btnThangNay.Size = new System.Drawing.Size(105, 32);
            this.btnThangNay.TabIndex = 5;
            this.btnThangNay.Text = "Tháng này";
            this.btnThangNay.UseVisualStyleBackColor = true;
            this.btnThangNay.Click += new System.EventHandler(this.btnThangNay_Click);
            // 
            // btnThongKe
            // 
            this.btnThongKe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnThongKe.Location = new System.Drawing.Point(92, 65);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(120, 32);
            this.btnThongKe.TabIndex = 4;
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = true;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // radTheoThang
            // 
            this.radTheoThang.AutoSize = true;
            this.radTheoThang.Location = new System.Drawing.Point(705, 30);
            this.radTheoThang.Name = "radTheoThang";
            this.radTheoThang.Size = new System.Drawing.Size(105, 24);
            this.radTheoThang.TabIndex = 3;
            this.radTheoThang.Text = "Theo Tháng";
            this.radTheoThang.UseVisualStyleBackColor = true;
            this.radTheoThang.CheckedChanged += new System.EventHandler(this.radNhomTheo_CheckedChanged);
            // 
            // radTheoNgay
            // 
            this.radTheoNgay.AutoSize = true;
            this.radTheoNgay.Checked = true;
            this.radTheoNgay.Location = new System.Drawing.Point(598, 30);
            this.radTheoNgay.Name = "radTheoNgay";
            this.radTheoNgay.Size = new System.Drawing.Size(99, 24);
            this.radTheoNgay.TabIndex = 2;
            this.radTheoNgay.TabStop = true;
            this.radTheoNgay.Text = "Theo Ngày";
            this.radTheoNgay.UseVisualStyleBackColor = true;
            this.radTheoNgay.CheckedChanged += new System.EventHandler(this.radNhomTheo_CheckedChanged);
            // 
            // lblNhomTheo
            // 
            this.lblNhomTheo.AutoSize = true;
            this.lblNhomTheo.Location = new System.Drawing.Point(505, 32);
            this.lblNhomTheo.Name = "lblNhomTheo";
            this.lblNhomTheo.Size = new System.Drawing.Size(83, 20);
            this.lblNhomTheo.TabIndex = 4;
            this.lblNhomTheo.Text = "Nhóm theo:";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(338, 28);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(140, 27);
            this.dtpDenNgay.TabIndex = 1;
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Location = new System.Drawing.Point(255, 32);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(73, 20);
            this.lblDenNgay.TabIndex = 2;
            this.lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(92, 28);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(140, 27);
            this.dtpTuNgay.TabIndex = 0;
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Location = new System.Drawing.Point(18, 32);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(64, 20);
            this.lblTuNgay.TabIndex = 0;
            this.lblTuNgay.Text = "Từ ngày:";
            // 
            // frmBaoCao
            // 
            this.AcceptButton = this.btnThongKe;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnDong;
            this.ClientSize = new System.Drawing.Size(940, 600);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.lblTieuDe);
            this.MinimumSize = new System.Drawing.Size(880, 540);
            this.Name = "frmBaoCao";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Báo cáo Doanh thu";
            this.Load += new System.EventHandler(this.frmBaoCao_Load);
            this.pnlMain.ResumeLayout(false);
            this.grpKetQua.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoCao)).EndInit();
            this.pnlTongHop.ResumeLayout(false);
            this.tlpTongHop.ResumeLayout(false);
            this.pnlCardSoKy.ResumeLayout(false);
            this.pnlCardLuotThue.ResumeLayout(false);
            this.pnlCardDoanhThu.ResumeLayout(false);
            this.grpBoLoc.ResumeLayout(false);
            this.grpBoLoc.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.GroupBox grpBoLoc;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label lblNhomTheo;
        private System.Windows.Forms.RadioButton radTheoNgay;
        private System.Windows.Forms.RadioButton radTheoThang;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Button btnThangNay;
        private System.Windows.Forms.Button btnNamNay;
        private System.Windows.Forms.Button btnXuatCsv;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.Panel pnlTongHop;
        private System.Windows.Forms.TableLayoutPanel tlpTongHop;
        private System.Windows.Forms.Panel pnlCardSoKy;
        private System.Windows.Forms.Label lblTieuDeSoKy;
        private System.Windows.Forms.Label lblTongSoKy;
        private System.Windows.Forms.Panel pnlCardLuotThue;
        private System.Windows.Forms.Label lblTieuDeLuotThue;
        private System.Windows.Forms.Label lblTongLuotThue;
        private System.Windows.Forms.Panel pnlCardDoanhThu;
        private System.Windows.Forms.Label lblTieuDeDoanhThu;
        private System.Windows.Forms.Label lblTongDoanhThu;
        private System.Windows.Forms.GroupBox grpKetQua;
        private System.Windows.Forms.DataGridView dgvBaoCao;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuot;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDoanhThu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrungBinh;
    }
}
