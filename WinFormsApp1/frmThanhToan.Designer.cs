#nullable disable

namespace QuanLyKhachSan.View;

partial class frmThanhToan
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlHeader;
    private Label lblTieuDe;
    private Panel pnlLeft;
    private GroupBox grpLoc;
    private Label lblLocTrangThai;
    private ComboBox cboLocTrangThai;
    private Label lblTimKiem;
    private TextBox txtTimKiem;
    private Button btnTimKiem;
    private Button btnTaiLai;
    private Panel pnlKpi;
    private Panel pnlCardSoDon;
    private Label lblCapSoDon;
    private Label lblValSoDon;
    private Panel pnlCardTongTien;
    private Label lblCapTongTien;
    private Label lblValTongTien;
    private Panel pnlLeftSpacer;
    private DataGridView dgvPhieuThue;
    private DataGridViewTextBoxColumn colBookingId;
    private DataGridViewTextBoxColumn colKhachHang;
    private DataGridViewTextBoxColumn colSoPhong;
    private DataGridViewTextBoxColumn colNgayNhan;
    private DataGridViewTextBoxColumn colNgayTra;
    private DataGridViewTextBoxColumn colSoDem;
    private DataGridViewTextBoxColumn colTrangThai;
    private DataGridViewTextBoxColumn colTongTien;
    private Panel pnlRight;
    private GroupBox grpChiTietDon;
    private Label lblInfoMaDon;
    private Label lblInfoKhachHang;
    private Label lblInfoLienHe;
    private Label lblInfoPhong;
    private Label lblInfoThoiGian;
    private Label lblInfoNhanVien;
    private Label lblInfoTrangThai;
    private Panel pnlRightSpacer;
    private GroupBox grpDichVu;
    private DataGridView dgvChiTietDichVu;
    private DataGridViewTextBoxColumn colDvTen;
    private DataGridViewTextBoxColumn colDvDonVi;
    private DataGridViewTextBoxColumn colDvSoLuong;
    private DataGridViewTextBoxColumn colDvDonGia;
    private DataGridViewTextBoxColumn colDvThanhTien;
    private Panel pnlTongKet;
    private Panel pnlHoaDon;
    private Label lblCapTienPhong;
    private Label lblValTienPhong;
    private Label lblCapTienDichVu;
    private Label lblValTienDichVu;
    private Label lblSeparator;
    private Label lblCapTongThanhToan;
    private Label lblValTongThanhToan;
    private Button btnCheckOut;
    private Button btnXuatHoaDon;
    private Button btnDong;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        DataGridViewCellStyle altRowStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle altRowStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle centerStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle centerStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle centerStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle centerStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle rightStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle rightStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle rightStyle3 = new DataGridViewCellStyle();

        pnlHeader = new Panel();
        lblTieuDe = new Label();
        pnlRight = new Panel();
        grpDichVu = new GroupBox();
        dgvChiTietDichVu = new DataGridView();
        colDvTen = new DataGridViewTextBoxColumn();
        colDvDonVi = new DataGridViewTextBoxColumn();
        colDvSoLuong = new DataGridViewTextBoxColumn();
        colDvDonGia = new DataGridViewTextBoxColumn();
        colDvThanhTien = new DataGridViewTextBoxColumn();
        pnlRightSpacer = new Panel();
        grpChiTietDon = new GroupBox();
        lblInfoTrangThai = new Label();
        lblInfoNhanVien = new Label();
        lblInfoThoiGian = new Label();
        lblInfoPhong = new Label();
        lblInfoLienHe = new Label();
        lblInfoKhachHang = new Label();
        lblInfoMaDon = new Label();
        pnlTongKet = new Panel();
        btnDong = new Button();
        btnXuatHoaDon = new Button();
        btnCheckOut = new Button();
        pnlHoaDon = new Panel();
        lblValTongThanhToan = new Label();
        lblCapTongThanhToan = new Label();
        lblSeparator = new Label();
        lblValTienDichVu = new Label();
        lblCapTienDichVu = new Label();
        lblValTienPhong = new Label();
        lblCapTienPhong = new Label();
        pnlLeft = new Panel();
        dgvPhieuThue = new DataGridView();
        colBookingId = new DataGridViewTextBoxColumn();
        colKhachHang = new DataGridViewTextBoxColumn();
        colSoPhong = new DataGridViewTextBoxColumn();
        colNgayNhan = new DataGridViewTextBoxColumn();
        colNgayTra = new DataGridViewTextBoxColumn();
        colSoDem = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewTextBoxColumn();
        colTongTien = new DataGridViewTextBoxColumn();
        pnlLeftSpacer = new Panel();
        pnlKpi = new Panel();
        pnlCardTongTien = new Panel();
        lblValTongTien = new Label();
        lblCapTongTien = new Label();
        pnlCardSoDon = new Panel();
        lblValSoDon = new Label();
        lblCapSoDon = new Label();
        grpLoc = new GroupBox();
        btnTaiLai = new Button();
        btnTimKiem = new Button();
        txtTimKiem = new TextBox();
        lblTimKiem = new Label();
        cboLocTrangThai = new ComboBox();
        lblLocTrangThai = new Label();

        pnlHeader.SuspendLayout();
        pnlRight.SuspendLayout();
        grpDichVu.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvChiTietDichVu).BeginInit();
        grpChiTietDon.SuspendLayout();
        pnlTongKet.SuspendLayout();
        pnlHoaDon.SuspendLayout();
        pnlLeft.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPhieuThue).BeginInit();
        pnlKpi.SuspendLayout();
        pnlCardTongTien.SuspendLayout();
        pnlCardSoDon.SuspendLayout();
        grpLoc.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.BackColor = Color.FromArgb(240, 244, 248);
        pnlHeader.Controls.Add(lblTieuDe);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(16, 0, 16, 0);
        pnlHeader.Size = new Size(1220, 56);
        pnlHeader.TabIndex = 0;

        // lblTieuDe
        lblTieuDe.AutoSize = true;
        lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(30, 41, 59);
        lblTieuDe.Location = new Point(16, 13);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(340, 32);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "CHECK-OUT & THANH TOÁN HÓA ĐƠN";

        // pnlRight
        pnlRight.Controls.Add(grpDichVu);
        pnlRight.Controls.Add(pnlRightSpacer);
        pnlRight.Controls.Add(grpChiTietDon);
        pnlRight.Controls.Add(pnlTongKet);
        pnlRight.Dock = DockStyle.Right;
        pnlRight.Location = new Point(780, 56);
        pnlRight.Name = "pnlRight";
        pnlRight.Padding = new Padding(6, 10, 12, 12);
        pnlRight.Size = new Size(440, 664);
        pnlRight.TabIndex = 1;

        // grpChiTietDon
        grpChiTietDon.Controls.Add(lblInfoTrangThai);
        grpChiTietDon.Controls.Add(lblInfoNhanVien);
        grpChiTietDon.Controls.Add(lblInfoThoiGian);
        grpChiTietDon.Controls.Add(lblInfoPhong);
        grpChiTietDon.Controls.Add(lblInfoLienHe);
        grpChiTietDon.Controls.Add(lblInfoKhachHang);
        grpChiTietDon.Controls.Add(lblInfoMaDon);
        grpChiTietDon.Dock = DockStyle.Top;
        grpChiTietDon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpChiTietDon.ForeColor = Color.FromArgb(30, 41, 59);
        grpChiTietDon.Location = new Point(6, 10);
        grpChiTietDon.Name = "grpChiTietDon";
        grpChiTietDon.Size = new Size(422, 224);
        grpChiTietDon.TabIndex = 0;
        grpChiTietDon.TabStop = false;
        grpChiTietDon.Text = "Thông tin phiếu thuê đang chọn";

        // lblInfoMaDon
        lblInfoMaDon.AutoSize = true;
        lblInfoMaDon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblInfoMaDon.ForeColor = Color.FromArgb(30, 64, 175);
        lblInfoMaDon.Location = new Point(14, 30);
        lblInfoMaDon.Name = "lblInfoMaDon";
        lblInfoMaDon.Size = new Size(100, 21);
        lblInfoMaDon.TabIndex = 0;
        lblInfoMaDon.Text = "Mã đơn: ---";

        // lblInfoTrangThai
        lblInfoTrangThai.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblInfoTrangThai.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblInfoTrangThai.ForeColor = Color.FromArgb(71, 85, 105);
        lblInfoTrangThai.Location = new Point(220, 28);
        lblInfoTrangThai.Name = "lblInfoTrangThai";
        lblInfoTrangThai.Size = new Size(188, 24);
        lblInfoTrangThai.TabIndex = 1;
        lblInfoTrangThai.Text = "Trạng thái: ---";
        lblInfoTrangThai.TextAlign = ContentAlignment.MiddleRight;

        // lblInfoKhachHang
        lblInfoKhachHang.AutoSize = true;
        lblInfoKhachHang.Font = new Font("Segoe UI", 9.5F);
        lblInfoKhachHang.Location = new Point(14, 62);
        lblInfoKhachHang.Name = "lblInfoKhachHang";
        lblInfoKhachHang.Size = new Size(110, 21);
        lblInfoKhachHang.TabIndex = 2;
        lblInfoKhachHang.Text = "Khách hàng: ---";

        // lblInfoLienHe
        lblInfoLienHe.AutoSize = true;
        lblInfoLienHe.Font = new Font("Segoe UI", 9.5F);
        lblInfoLienHe.Location = new Point(14, 90);
        lblInfoLienHe.Name = "lblInfoLienHe";
        lblInfoLienHe.Size = new Size(130, 21);
        lblInfoLienHe.TabIndex = 3;
        lblInfoLienHe.Text = "CCCD / SĐT: ---";

        // lblInfoPhong
        lblInfoPhong.AutoSize = true;
        lblInfoPhong.Font = new Font("Segoe UI", 9.5F);
        lblInfoPhong.Location = new Point(14, 120);
        lblInfoPhong.Name = "lblInfoPhong";
        lblInfoPhong.Size = new Size(110, 21);
        lblInfoPhong.TabIndex = 4;
        lblInfoPhong.Text = "Phòng: ---";

        // lblInfoThoiGian
        lblInfoThoiGian.AutoSize = true;
        lblInfoThoiGian.Font = new Font("Segoe UI", 9.5F);
        lblInfoThoiGian.Location = new Point(14, 150);
        lblInfoThoiGian.Name = "lblInfoThoiGian";
        lblInfoThoiGian.Size = new Size(150, 21);
        lblInfoThoiGian.TabIndex = 5;
        lblInfoThoiGian.Text = "Thời gian lưu trú: ---";

        // lblInfoNhanVien
        lblInfoNhanVien.AutoSize = true;
        lblInfoNhanVien.Font = new Font("Segoe UI", 9.5F);
        lblInfoNhanVien.Location = new Point(14, 180);
        lblInfoNhanVien.Name = "lblInfoNhanVien";
        lblInfoNhanVien.Size = new Size(130, 21);
        lblInfoNhanVien.TabIndex = 6;
        lblInfoNhanVien.Text = "Nhân viên lập: ---";

        // pnlRightSpacer
        pnlRightSpacer.Dock = DockStyle.Top;
        pnlRightSpacer.Location = new Point(6, 234);
        pnlRightSpacer.Name = "pnlRightSpacer";
        pnlRightSpacer.Size = new Size(422, 10);
        pnlRightSpacer.TabIndex = 1;

        // grpDichVu
        grpDichVu.Controls.Add(dgvChiTietDichVu);
        grpDichVu.Dock = DockStyle.Fill;
        grpDichVu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpDichVu.ForeColor = Color.FromArgb(30, 41, 59);
        grpDichVu.Location = new Point(6, 244);
        grpDichVu.Name = "grpDichVu";
        grpDichVu.Padding = new Padding(8, 6, 8, 8);
        grpDichVu.Size = new Size(422, 200);
        grpDichVu.TabIndex = 2;
        grpDichVu.TabStop = false;
        grpDichVu.Text = "Chi tiết dịch vụ đã sử dụng";

        // dgvChiTietDichVu
        dgvChiTietDichVu.AllowUserToAddRows = false;
        dgvChiTietDichVu.AllowUserToDeleteRows = false;
        altRowStyle2.BackColor = Color.FromArgb(248, 250, 252);
        dgvChiTietDichVu.AlternatingRowsDefaultCellStyle = altRowStyle2;
        dgvChiTietDichVu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvChiTietDichVu.BackgroundColor = Color.White;
        dgvChiTietDichVu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvChiTietDichVu.Columns.AddRange(new DataGridViewColumn[] { colDvTen, colDvDonVi, colDvSoLuong, colDvDonGia, colDvThanhTien });
        dgvChiTietDichVu.Dock = DockStyle.Fill;
        dgvChiTietDichVu.Font = new Font("Segoe UI", 9F);
        dgvChiTietDichVu.Location = new Point(8, 26);
        dgvChiTietDichVu.MultiSelect = false;
        dgvChiTietDichVu.Name = "dgvChiTietDichVu";
        dgvChiTietDichVu.ReadOnly = true;
        dgvChiTietDichVu.RowHeadersVisible = false;
        dgvChiTietDichVu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvChiTietDichVu.Size = new Size(406, 166);
        dgvChiTietDichVu.TabIndex = 0;

        colDvTen.DataPropertyName = "ServiceName";
        colDvTen.FillWeight = 135F;
        colDvTen.HeaderText = "Dịch vụ";
        colDvTen.Name = "colDvTen";
        colDvTen.ReadOnly = true;

        colDvDonVi.DataPropertyName = "Unit";
        colDvDonVi.FillWeight = 55F;
        colDvDonVi.HeaderText = "ĐVT";
        colDvDonVi.Name = "colDvDonVi";
        colDvDonVi.ReadOnly = true;

        centerStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colDvSoLuong.DataPropertyName = "Quantity";
        colDvSoLuong.DefaultCellStyle = centerStyle4;
        colDvSoLuong.FillWeight = 42F;
        colDvSoLuong.HeaderText = "SL";
        colDvSoLuong.Name = "colDvSoLuong";
        colDvSoLuong.ReadOnly = true;

        rightStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
        rightStyle2.Format = "N0";
        colDvDonGia.DataPropertyName = "UnitPrice";
        colDvDonGia.DefaultCellStyle = rightStyle2;
        colDvDonGia.FillWeight = 80F;
        colDvDonGia.HeaderText = "Đơn giá";
        colDvDonGia.Name = "colDvDonGia";
        colDvDonGia.ReadOnly = true;

        rightStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
        rightStyle3.Format = "N0";
        colDvThanhTien.DataPropertyName = "SubTotal";
        colDvThanhTien.DefaultCellStyle = rightStyle3;
        colDvThanhTien.FillWeight = 88F;
        colDvThanhTien.HeaderText = "Thành tiền";
        colDvThanhTien.Name = "colDvThanhTien";
        colDvThanhTien.ReadOnly = true;

        // pnlTongKet
        pnlTongKet.Controls.Add(btnDong);
        pnlTongKet.Controls.Add(btnXuatHoaDon);
        pnlTongKet.Controls.Add(btnCheckOut);
        pnlTongKet.Controls.Add(pnlHoaDon);
        pnlTongKet.Dock = DockStyle.Bottom;
        pnlTongKet.Location = new Point(6, 444);
        pnlTongKet.Name = "pnlTongKet";
        pnlTongKet.Padding = new Padding(0, 10, 0, 0);
        pnlTongKet.Size = new Size(422, 208);
        pnlTongKet.TabIndex = 3;

        // pnlHoaDon
        pnlHoaDon.BackColor = Color.FromArgb(248, 250, 252);
        pnlHoaDon.BorderStyle = BorderStyle.FixedSingle;
        pnlHoaDon.Controls.Add(lblValTongThanhToan);
        pnlHoaDon.Controls.Add(lblCapTongThanhToan);
        pnlHoaDon.Controls.Add(lblSeparator);
        pnlHoaDon.Controls.Add(lblValTienDichVu);
        pnlHoaDon.Controls.Add(lblCapTienDichVu);
        pnlHoaDon.Controls.Add(lblValTienPhong);
        pnlHoaDon.Controls.Add(lblCapTienPhong);
        pnlHoaDon.Location = new Point(0, 10);
        pnlHoaDon.Name = "pnlHoaDon";
        pnlHoaDon.Size = new Size(422, 106);
        pnlHoaDon.TabIndex = 0;

        // lblCapTienPhong
        lblCapTienPhong.AutoSize = true;
        lblCapTienPhong.Font = new Font("Segoe UI", 9.5F);
        lblCapTienPhong.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapTienPhong.Location = new Point(14, 12);
        lblCapTienPhong.Name = "lblCapTienPhong";
        lblCapTienPhong.Size = new Size(88, 21);
        lblCapTienPhong.TabIndex = 0;
        lblCapTienPhong.Text = "Tiền phòng:";

        // lblValTienPhong
        lblValTienPhong.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblValTienPhong.ForeColor = Color.FromArgb(15, 23, 42);
        lblValTienPhong.Location = new Point(180, 12);
        lblValTienPhong.Name = "lblValTienPhong";
        lblValTienPhong.Size = new Size(226, 21);
        lblValTienPhong.TabIndex = 1;
        lblValTienPhong.Text = "0 đ";
        lblValTienPhong.TextAlign = ContentAlignment.MiddleRight;

        // lblCapTienDichVu
        lblCapTienDichVu.AutoSize = true;
        lblCapTienDichVu.Font = new Font("Segoe UI", 9.5F);
        lblCapTienDichVu.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapTienDichVu.Location = new Point(14, 38);
        lblCapTienDichVu.Name = "lblCapTienDichVu";
        lblCapTienDichVu.Size = new Size(96, 21);
        lblCapTienDichVu.TabIndex = 2;
        lblCapTienDichVu.Text = "Tiền dịch vụ:";

        // lblValTienDichVu
        lblValTienDichVu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblValTienDichVu.ForeColor = Color.FromArgb(15, 23, 42);
        lblValTienDichVu.Location = new Point(180, 38);
        lblValTienDichVu.Name = "lblValTienDichVu";
        lblValTienDichVu.Size = new Size(226, 21);
        lblValTienDichVu.TabIndex = 3;
        lblValTienDichVu.Text = "0 đ";
        lblValTienDichVu.TextAlign = ContentAlignment.MiddleRight;

        // lblSeparator
        lblSeparator.BackColor = Color.FromArgb(203, 213, 225);
        lblSeparator.Location = new Point(14, 65);
        lblSeparator.Name = "lblSeparator";
        lblSeparator.Size = new Size(392, 1);
        lblSeparator.TabIndex = 4;

        // lblCapTongThanhToan
        lblCapTongThanhToan.AutoSize = true;
        lblCapTongThanhToan.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblCapTongThanhToan.ForeColor = Color.FromArgb(30, 64, 175);
        lblCapTongThanhToan.Location = new Point(14, 74);
        lblCapTongThanhToan.Name = "lblCapTongThanhToan";
        lblCapTongThanhToan.Size = new Size(164, 24);
        lblCapTongThanhToan.TabIndex = 5;
        lblCapTongThanhToan.Text = "TỔNG THANH TOÁN:";

        // lblValTongThanhToan
        lblValTongThanhToan.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblValTongThanhToan.ForeColor = Color.FromArgb(220, 38, 38);
        lblValTongThanhToan.Location = new Point(190, 71);
        lblValTongThanhToan.Name = "lblValTongThanhToan";
        lblValTongThanhToan.Size = new Size(216, 28);
        lblValTongThanhToan.TabIndex = 6;
        lblValTongThanhToan.Text = "0 đ";
        lblValTongThanhToan.TextAlign = ContentAlignment.MiddleRight;

        // btnCheckOut
        btnCheckOut.BackColor = Color.FromArgb(22, 163, 74);
        btnCheckOut.Enabled = false;
        btnCheckOut.FlatStyle = FlatStyle.Flat;
        btnCheckOut.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnCheckOut.ForeColor = Color.White;
        btnCheckOut.Location = new Point(0, 126);
        btnCheckOut.Name = "btnCheckOut";
        btnCheckOut.Size = new Size(422, 40);
        btnCheckOut.TabIndex = 1;
        btnCheckOut.Text = "Xác nhận Check-out && Thanh toán";
        btnCheckOut.UseVisualStyleBackColor = false;
        btnCheckOut.Click += btnCheckOut_Click;

        // btnXuatHoaDon
        btnXuatHoaDon.Enabled = false;
        btnXuatHoaDon.Font = new Font("Segoe UI", 9.5F);
        btnXuatHoaDon.Location = new Point(0, 174);
        btnXuatHoaDon.Name = "btnXuatHoaDon";
        btnXuatHoaDon.Size = new Size(290, 34);
        btnXuatHoaDon.TabIndex = 2;
        btnXuatHoaDon.Text = "Xuất hóa đơn (CSV)";
        btnXuatHoaDon.UseVisualStyleBackColor = true;
        btnXuatHoaDon.Click += btnXuatHoaDon_Click;

        // btnDong
        btnDong.Font = new Font("Segoe UI", 9.5F);
        btnDong.Location = new Point(300, 174);
        btnDong.Name = "btnDong";
        btnDong.Size = new Size(122, 34);
        btnDong.TabIndex = 3;
        btnDong.Text = "Đóng";
        btnDong.UseVisualStyleBackColor = true;
        btnDong.Click += btnDong_Click;

        // pnlLeft
        pnlLeft.Controls.Add(dgvPhieuThue);
        pnlLeft.Controls.Add(pnlLeftSpacer);
        pnlLeft.Controls.Add(pnlKpi);
        pnlLeft.Controls.Add(grpLoc);
        pnlLeft.Dock = DockStyle.Fill;
        pnlLeft.Location = new Point(0, 56);
        pnlLeft.Name = "pnlLeft";
        pnlLeft.Padding = new Padding(12, 10, 6, 12);
        pnlLeft.Size = new Size(780, 664);
        pnlLeft.TabIndex = 2;

        // grpLoc
        grpLoc.Controls.Add(btnTaiLai);
        grpLoc.Controls.Add(btnTimKiem);
        grpLoc.Controls.Add(txtTimKiem);
        grpLoc.Controls.Add(lblTimKiem);
        grpLoc.Controls.Add(cboLocTrangThai);
        grpLoc.Controls.Add(lblLocTrangThai);
        grpLoc.Dock = DockStyle.Top;
        grpLoc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpLoc.ForeColor = Color.FromArgb(30, 41, 59);
        grpLoc.Location = new Point(12, 10);
        grpLoc.Name = "grpLoc";
        grpLoc.Size = new Size(762, 68);
        grpLoc.TabIndex = 0;
        grpLoc.TabStop = false;
        grpLoc.Text = "Lọc danh sách phiếu thuê";

        // lblLocTrangThai
        lblLocTrangThai.AutoSize = true;
        lblLocTrangThai.Font = new Font("Segoe UI", 9.5F);
        lblLocTrangThai.Location = new Point(12, 30);
        lblLocTrangThai.Name = "lblLocTrangThai";
        lblLocTrangThai.Size = new Size(74, 21);
        lblLocTrangThai.TabIndex = 0;
        lblLocTrangThai.Text = "Trạng thái:";

        // cboLocTrangThai
        cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTrangThai.Font = new Font("Segoe UI", 9.5F);
        cboLocTrangThai.FormattingEnabled = true;
        cboLocTrangThai.Location = new Point(92, 26);
        cboLocTrangThai.Name = "cboLocTrangThai";
        cboLocTrangThai.Size = new Size(192, 29);
        cboLocTrangThai.TabIndex = 1;
        cboLocTrangThai.SelectedIndexChanged += cboLocTrangThai_SelectedIndexChanged;

        // lblTimKiem
        lblTimKiem.AutoSize = true;
        lblTimKiem.Font = new Font("Segoe UI", 9.5F);
        lblTimKiem.Location = new Point(296, 30);
        lblTimKiem.Name = "lblTimKiem";
        lblTimKiem.Size = new Size(64, 21);
        lblTimKiem.TabIndex = 2;
        lblTimKiem.Text = "Từ khóa:";

        // txtTimKiem
        txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtTimKiem.Font = new Font("Segoe UI", 9.5F);
        txtTimKiem.Location = new Point(366, 26);
        txtTimKiem.Name = "txtTimKiem";
        txtTimKiem.PlaceholderText = "Mã đơn, khách hàng, CCCD, phòng...";
        txtTimKiem.Size = new Size(198, 29);
        txtTimKiem.TabIndex = 3;

        // btnTimKiem
        btnTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnTimKiem.Font = new Font("Segoe UI", 9.5F);
        btnTimKiem.Location = new Point(574, 25);
        btnTimKiem.Name = "btnTimKiem";
        btnTimKiem.Size = new Size(84, 31);
        btnTimKiem.TabIndex = 4;
        btnTimKiem.Text = "Tìm";
        btnTimKiem.UseVisualStyleBackColor = true;
        btnTimKiem.Click += btnTimKiem_Click;

        // btnTaiLai
        btnTaiLai.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnTaiLai.Font = new Font("Segoe UI", 9.5F);
        btnTaiLai.Location = new Point(666, 25);
        btnTaiLai.Name = "btnTaiLai";
        btnTaiLai.Size = new Size(84, 31);
        btnTaiLai.TabIndex = 5;
        btnTaiLai.Text = "Tải lại";
        btnTaiLai.UseVisualStyleBackColor = true;
        btnTaiLai.Click += btnTaiLai_Click;

        // pnlKpi
        pnlKpi.Controls.Add(pnlCardTongTien);
        pnlKpi.Controls.Add(pnlCardSoDon);
        pnlKpi.Dock = DockStyle.Top;
        pnlKpi.Location = new Point(12, 78);
        pnlKpi.Name = "pnlKpi";
        pnlKpi.Padding = new Padding(0, 8, 0, 0);
        pnlKpi.Size = new Size(762, 68);
        pnlKpi.TabIndex = 1;

        // pnlCardSoDon
        pnlCardSoDon.BackColor = Color.FromArgb(240, 253, 244);
        pnlCardSoDon.BorderStyle = BorderStyle.FixedSingle;
        pnlCardSoDon.Controls.Add(lblValSoDon);
        pnlCardSoDon.Controls.Add(lblCapSoDon);
        pnlCardSoDon.Location = new Point(0, 8);
        pnlCardSoDon.Name = "pnlCardSoDon";
        pnlCardSoDon.Size = new Size(240, 58);
        pnlCardSoDon.TabIndex = 0;

        lblCapSoDon.AutoSize = true;
        lblCapSoDon.Font = new Font("Segoe UI", 8.5F);
        lblCapSoDon.ForeColor = Color.FromArgb(22, 101, 52);
        lblCapSoDon.Location = new Point(12, 7);
        lblCapSoDon.Name = "lblCapSoDon";
        lblCapSoDon.Size = new Size(124, 19);
        lblCapSoDon.TabIndex = 0;
        lblCapSoDon.Text = "Số phiếu đang hiển thị";

        lblValSoDon.AutoSize = true;
        lblValSoDon.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblValSoDon.ForeColor = Color.FromArgb(20, 83, 45);
        lblValSoDon.Location = new Point(10, 25);
        lblValSoDon.Name = "lblValSoDon";
        lblValSoDon.Size = new Size(24, 32);
        lblValSoDon.TabIndex = 1;
        lblValSoDon.Text = "0";

        // pnlCardTongTien
        pnlCardTongTien.BackColor = Color.FromArgb(239, 246, 255);
        pnlCardTongTien.BorderStyle = BorderStyle.FixedSingle;
        pnlCardTongTien.Controls.Add(lblValTongTien);
        pnlCardTongTien.Controls.Add(lblCapTongTien);
        pnlCardTongTien.Location = new Point(252, 8);
        pnlCardTongTien.Name = "pnlCardTongTien";
        pnlCardTongTien.Size = new Size(300, 58);
        pnlCardTongTien.TabIndex = 1;

        lblCapTongTien.AutoSize = true;
        lblCapTongTien.Font = new Font("Segoe UI", 8.5F);
        lblCapTongTien.ForeColor = Color.FromArgb(30, 64, 175);
        lblCapTongTien.Location = new Point(12, 7);
        lblCapTongTien.Name = "lblCapTongTien";
        lblCapTongTien.Size = new Size(176, 19);
        lblCapTongTien.TabIndex = 0;
        lblCapTongTien.Text = "Tổng giá trị các phiếu hiển thị";

        lblValTongTien.AutoSize = true;
        lblValTongTien.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblValTongTien.ForeColor = Color.FromArgb(30, 58, 138);
        lblValTongTien.Location = new Point(10, 25);
        lblValTongTien.Name = "lblValTongTien";
        lblValTongTien.Size = new Size(50, 32);
        lblValTongTien.TabIndex = 1;
        lblValTongTien.Text = "0 đ";

        // pnlLeftSpacer
        pnlLeftSpacer.Dock = DockStyle.Top;
        pnlLeftSpacer.Location = new Point(12, 146);
        pnlLeftSpacer.Name = "pnlLeftSpacer";
        pnlLeftSpacer.Size = new Size(762, 10);
        pnlLeftSpacer.TabIndex = 2;

        // dgvPhieuThue
        dgvPhieuThue.AllowUserToAddRows = false;
        dgvPhieuThue.AllowUserToDeleteRows = false;
        altRowStyle1.BackColor = Color.FromArgb(248, 250, 252);
        dgvPhieuThue.AlternatingRowsDefaultCellStyle = altRowStyle1;
        dgvPhieuThue.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvPhieuThue.BackgroundColor = Color.White;
        dgvPhieuThue.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvPhieuThue.Columns.AddRange(new DataGridViewColumn[] { colBookingId, colKhachHang, colSoPhong, colNgayNhan, colNgayTra, colSoDem, colTrangThai, colTongTien });
        dgvPhieuThue.Dock = DockStyle.Fill;
        dgvPhieuThue.Font = new Font("Segoe UI", 9F);
        dgvPhieuThue.Location = new Point(12, 156);
        dgvPhieuThue.MultiSelect = false;
        dgvPhieuThue.Name = "dgvPhieuThue";
        dgvPhieuThue.ReadOnly = true;
        dgvPhieuThue.RowHeadersVisible = false;
        dgvPhieuThue.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPhieuThue.Size = new Size(762, 496);
        dgvPhieuThue.TabIndex = 3;
        dgvPhieuThue.CellFormatting += dgvPhieuThue_CellFormatting;
        dgvPhieuThue.SelectionChanged += dgvPhieuThue_SelectionChanged;

        centerStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colBookingId.DataPropertyName = "BookingId";
        colBookingId.DefaultCellStyle = centerStyle1;
        colBookingId.FillWeight = 55F;
        colBookingId.HeaderText = "Mã đơn";
        colBookingId.Name = "colBookingId";
        colBookingId.ReadOnly = true;

        colKhachHang.DataPropertyName = "CustomerName";
        colKhachHang.FillWeight = 140F;
        colKhachHang.HeaderText = "Khách hàng";
        colKhachHang.Name = "colKhachHang";
        colKhachHang.ReadOnly = true;

        centerStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colSoPhong.DataPropertyName = "RoomNumber";
        colSoPhong.DefaultCellStyle = centerStyle2;
        colSoPhong.FillWeight = 60F;
        colSoPhong.HeaderText = "Phòng";
        colSoPhong.Name = "colSoPhong";
        colSoPhong.ReadOnly = true;

        colNgayNhan.DataPropertyName = "CheckInDate";
        colNgayNhan.DefaultCellStyle.Format = "dd/MM/yyyy";
        colNgayNhan.FillWeight = 82F;
        colNgayNhan.HeaderText = "Ngày nhận";
        colNgayNhan.Name = "colNgayNhan";
        colNgayNhan.ReadOnly = true;

        colNgayTra.DataPropertyName = "CheckOutDate";
        colNgayTra.DefaultCellStyle.Format = "dd/MM/yyyy";
        colNgayTra.FillWeight = 82F;
        colNgayTra.HeaderText = "Ngày trả";
        colNgayTra.Name = "colNgayTra";
        colNgayTra.ReadOnly = true;

        centerStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colSoDem.DataPropertyName = "Nights";
        colSoDem.DefaultCellStyle = centerStyle3;
        colSoDem.FillWeight = 52F;
        colSoDem.HeaderText = "Số đêm";
        colSoDem.Name = "colSoDem";
        colSoDem.ReadOnly = true;

        colTrangThai.DataPropertyName = "StatusText";
        colTrangThai.FillWeight = 96F;
        colTrangThai.HeaderText = "Trạng thái";
        colTrangThai.Name = "colTrangThai";
        colTrangThai.ReadOnly = true;

        rightStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
        rightStyle1.Format = "N0";
        colTongTien.DataPropertyName = "DisplayTotal";
        colTongTien.DefaultCellStyle = rightStyle1;
        colTongTien.FillWeight = 95F;
        colTongTien.HeaderText = "Tổng tiền";
        colTongTien.Name = "colTongTien";
        colTongTien.ReadOnly = true;

        // frmThanhToan
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1220, 720);
        Controls.Add(pnlLeft);
        Controls.Add(pnlRight);
        Controls.Add(pnlHeader);
        MinimumSize = new Size(1080, 640);
        Name = "frmThanhToan";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Check-out & Thanh toán";
        Load += frmThanhToan_Load;

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlRight.ResumeLayout(false);
        grpDichVu.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvChiTietDichVu).EndInit();
        grpChiTietDon.ResumeLayout(false);
        grpChiTietDon.PerformLayout();
        pnlTongKet.ResumeLayout(false);
        pnlHoaDon.ResumeLayout(false);
        pnlHoaDon.PerformLayout();
        pnlLeft.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvPhieuThue).EndInit();
        pnlKpi.ResumeLayout(false);
        pnlCardTongTien.ResumeLayout(false);
        pnlCardTongTien.PerformLayout();
        pnlCardSoDon.ResumeLayout(false);
        pnlCardSoDon.PerformLayout();
        grpLoc.ResumeLayout(false);
        grpLoc.PerformLayout();
        ResumeLayout(false);
    }
}
