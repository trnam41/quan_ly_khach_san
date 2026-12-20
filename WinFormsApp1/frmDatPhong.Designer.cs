#nullable disable

namespace QuanLyKhachSan.View;

partial class frmDatPhong
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlHeader;
    private Label lblTieuDe;
    private Label lblThongBao;
    private Panel pnlLeft;
    private GroupBox grpThongTinDat;
    private Label lblNgayNhan;
    private DateTimePicker dtpNgayNhan;
    private Label lblNgayTra;
    private DateTimePicker dtpNgayTra;
    private Button btnTimPhongTrong;
    private Label lblKhachHang;
    private ComboBox cboKhachHang;
    private Label lblPhong;
    private ComboBox cboPhong;
    private Label lblTamTinhPhong;
    private Panel pnlSpacerLeft;
    private GroupBox grpDichVu;
    private Panel pnlDvTop;
    private Label lblDichVu;
    private ComboBox cboDichVu;
    private Label lblSoLuong;
    private NumericUpDown nudSoLuong;
    private Button btnThemDichVu;
    private Button btnXoaDichVu;
    private DataGridView dgvDichVuChon;
    private DataGridViewTextBoxColumn colChonTenDV;
    private DataGridViewTextBoxColumn colChonSoLuong;
    private DataGridViewTextBoxColumn colChonDonGia;
    private DataGridViewTextBoxColumn colChonThanhTien;
    private Label lblTamTinhTong;
    private Panel pnlTaoDon;
    private Button btnTaoDatPhong;
    private Button btnLamMoi;
    private Panel pnlRight;
    private GroupBox grpLoc;
    private Label lblLocTrangThai;
    private ComboBox cboLocTrangThai;
    private Label lblTimKiem;
    private TextBox txtTimKiem;
    private Button btnTimKiem;
    private Button btnTaiLai;
    private Panel pnlRightSpacerTop;
    private DataGridView dgvDatPhong;
    private DataGridViewTextBoxColumn colBookingId;
    private DataGridViewTextBoxColumn colKhachHang;
    private DataGridViewTextBoxColumn colSoPhong;
    private DataGridViewTextBoxColumn colNgayNhan;
    private DataGridViewTextBoxColumn colNgayTra;
    private DataGridViewTextBoxColumn colTrangThai;
    private DataGridViewTextBoxColumn colTongTien;
    private DataGridViewTextBoxColumn colNguoiLap;
    private Panel pnlRightBottom;
    private Panel pnlThaoTac;
    private Button btnCheckIn;
    private Button btnHuyDon;
    private Button btnDong;
    private Label lblTrangThaiDon;
    private GroupBox grpDichVuDon;
    private DataGridView dgvDichVuDon;
    private DataGridViewTextBoxColumn colDonTenDV;
    private DataGridViewTextBoxColumn colDonDonVi;
    private DataGridViewTextBoxColumn colDonSoLuong;
    private DataGridViewTextBoxColumn colDonDonGia;
    private DataGridViewTextBoxColumn colDonThanhTien;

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
        DataGridViewCellStyle altRowStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle rightCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle rightCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle rightCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle rightCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle rightCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle centerCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle centerCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle centerCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle centerCellStyle4 = new DataGridViewCellStyle();

        pnlHeader = new Panel();
        lblTieuDe = new Label();
        lblThongBao = new Label();
        pnlLeft = new Panel();
        grpDichVu = new GroupBox();
        dgvDichVuChon = new DataGridView();
        colChonTenDV = new DataGridViewTextBoxColumn();
        colChonSoLuong = new DataGridViewTextBoxColumn();
        colChonDonGia = new DataGridViewTextBoxColumn();
        colChonThanhTien = new DataGridViewTextBoxColumn();
        lblTamTinhTong = new Label();
        pnlDvTop = new Panel();
        btnXoaDichVu = new Button();
        btnThemDichVu = new Button();
        nudSoLuong = new NumericUpDown();
        lblSoLuong = new Label();
        cboDichVu = new ComboBox();
        lblDichVu = new Label();
        pnlSpacerLeft = new Panel();
        grpThongTinDat = new GroupBox();
        lblTamTinhPhong = new Label();
        cboPhong = new ComboBox();
        lblPhong = new Label();
        cboKhachHang = new ComboBox();
        lblKhachHang = new Label();
        btnTimPhongTrong = new Button();
        dtpNgayTra = new DateTimePicker();
        lblNgayTra = new Label();
        dtpNgayNhan = new DateTimePicker();
        lblNgayNhan = new Label();
        pnlTaoDon = new Panel();
        btnLamMoi = new Button();
        btnTaoDatPhong = new Button();
        pnlRight = new Panel();
        dgvDatPhong = new DataGridView();
        colBookingId = new DataGridViewTextBoxColumn();
        colKhachHang = new DataGridViewTextBoxColumn();
        colSoPhong = new DataGridViewTextBoxColumn();
        colNgayNhan = new DataGridViewTextBoxColumn();
        colNgayTra = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewTextBoxColumn();
        colTongTien = new DataGridViewTextBoxColumn();
        colNguoiLap = new DataGridViewTextBoxColumn();
        pnlRightSpacerTop = new Panel();
        grpLoc = new GroupBox();
        btnTaiLai = new Button();
        btnTimKiem = new Button();
        txtTimKiem = new TextBox();
        lblTimKiem = new Label();
        cboLocTrangThai = new ComboBox();
        lblLocTrangThai = new Label();
        pnlRightBottom = new Panel();
        grpDichVuDon = new GroupBox();
        dgvDichVuDon = new DataGridView();
        colDonTenDV = new DataGridViewTextBoxColumn();
        colDonDonVi = new DataGridViewTextBoxColumn();
        colDonSoLuong = new DataGridViewTextBoxColumn();
        colDonDonGia = new DataGridViewTextBoxColumn();
        colDonThanhTien = new DataGridViewTextBoxColumn();
        pnlThaoTac = new Panel();
        lblTrangThaiDon = new Label();
        btnDong = new Button();
        btnHuyDon = new Button();
        btnCheckIn = new Button();

        pnlHeader.SuspendLayout();
        pnlLeft.SuspendLayout();
        grpDichVu.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvDichVuChon).BeginInit();
        pnlDvTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
        grpThongTinDat.SuspendLayout();
        pnlTaoDon.SuspendLayout();
        pnlRight.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvDatPhong).BeginInit();
        grpLoc.SuspendLayout();
        pnlRightBottom.SuspendLayout();
        grpDichVuDon.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvDichVuDon).BeginInit();
        pnlThaoTac.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.BackColor = Color.FromArgb(240, 244, 248);
        pnlHeader.Controls.Add(lblThongBao);
        pnlHeader.Controls.Add(lblTieuDe);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(16, 0, 16, 0);
        pnlHeader.Size = new Size(1240, 56);
        pnlHeader.TabIndex = 0;

        // lblTieuDe
        lblTieuDe.AutoSize = true;
        lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(30, 41, 59);
        lblTieuDe.Location = new Point(16, 13);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(340, 32);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "ĐẶT PHÒNG, CHECK-IN & HỦY ĐƠN";

        // lblThongBao
        lblThongBao.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblThongBao.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        lblThongBao.ForeColor = Color.FromArgb(180, 83, 9);
        lblThongBao.Location = new Point(620, 16);
        lblThongBao.Name = "lblThongBao";
        lblThongBao.Size = new Size(600, 24);
        lblThongBao.TabIndex = 1;
        lblThongBao.Text = "";
        lblThongBao.TextAlign = ContentAlignment.MiddleRight;

        // pnlLeft
        pnlLeft.Controls.Add(grpDichVu);
        pnlLeft.Controls.Add(pnlSpacerLeft);
        pnlLeft.Controls.Add(grpThongTinDat);
        pnlLeft.Controls.Add(pnlTaoDon);
        pnlLeft.Dock = DockStyle.Left;
        pnlLeft.Location = new Point(0, 56);
        pnlLeft.Name = "pnlLeft";
        pnlLeft.Padding = new Padding(12, 10, 6, 12);
        pnlLeft.Size = new Size(460, 684);
        pnlLeft.TabIndex = 1;

        // grpThongTinDat
        grpThongTinDat.Controls.Add(lblTamTinhPhong);
        grpThongTinDat.Controls.Add(cboPhong);
        grpThongTinDat.Controls.Add(lblPhong);
        grpThongTinDat.Controls.Add(cboKhachHang);
        grpThongTinDat.Controls.Add(lblKhachHang);
        grpThongTinDat.Controls.Add(btnTimPhongTrong);
        grpThongTinDat.Controls.Add(dtpNgayTra);
        grpThongTinDat.Controls.Add(lblNgayTra);
        grpThongTinDat.Controls.Add(dtpNgayNhan);
        grpThongTinDat.Controls.Add(lblNgayNhan);
        grpThongTinDat.Dock = DockStyle.Top;
        grpThongTinDat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpThongTinDat.ForeColor = Color.FromArgb(30, 41, 59);
        grpThongTinDat.Location = new Point(12, 10);
        grpThongTinDat.Name = "grpThongTinDat";
        grpThongTinDat.Size = new Size(442, 234);
        grpThongTinDat.TabIndex = 0;
        grpThongTinDat.TabStop = false;
        grpThongTinDat.Text = "Tạo phiếu đặt phòng mới";

        // lblNgayNhan
        lblNgayNhan.AutoSize = true;
        lblNgayNhan.Font = new Font("Segoe UI", 9.5F);
        lblNgayNhan.Location = new Point(14, 32);
        lblNgayNhan.Name = "lblNgayNhan";
        lblNgayNhan.Size = new Size(76, 21);
        lblNgayNhan.TabIndex = 0;
        lblNgayNhan.Text = "Ngày nhận:";

        // dtpNgayNhan
        dtpNgayNhan.CustomFormat = "dd/MM/yyyy";
        dtpNgayNhan.Font = new Font("Segoe UI", 9.5F);
        dtpNgayNhan.Format = DateTimePickerFormat.Custom;
        dtpNgayNhan.Location = new Point(108, 28);
        dtpNgayNhan.Name = "dtpNgayNhan";
        dtpNgayNhan.Size = new Size(118, 29);
        dtpNgayNhan.TabIndex = 1;
        dtpNgayNhan.ValueChanged += dtpNgay_ValueChanged;

        // lblNgayTra
        lblNgayTra.AutoSize = true;
        lblNgayTra.Font = new Font("Segoe UI", 9.5F);
        lblNgayTra.Location = new Point(236, 32);
        lblNgayTra.Name = "lblNgayTra";
        lblNgayTra.Size = new Size(64, 21);
        lblNgayTra.TabIndex = 2;
        lblNgayTra.Text = "Ngày trả:";

        // dtpNgayTra
        dtpNgayTra.CustomFormat = "dd/MM/yyyy";
        dtpNgayTra.Font = new Font("Segoe UI", 9.5F);
        dtpNgayTra.Format = DateTimePickerFormat.Custom;
        dtpNgayTra.Location = new Point(308, 28);
        dtpNgayTra.Name = "dtpNgayTra";
        dtpNgayTra.Size = new Size(118, 29);
        dtpNgayTra.TabIndex = 3;
        dtpNgayTra.ValueChanged += dtpNgay_ValueChanged;

        // btnTimPhongTrong
        btnTimPhongTrong.BackColor = Color.FromArgb(224, 242, 254);
        btnTimPhongTrong.FlatStyle = FlatStyle.Flat;
        btnTimPhongTrong.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnTimPhongTrong.ForeColor = Color.FromArgb(3, 105, 161);
        btnTimPhongTrong.Location = new Point(108, 66);
        btnTimPhongTrong.Name = "btnTimPhongTrong";
        btnTimPhongTrong.Size = new Size(318, 32);
        btnTimPhongTrong.TabIndex = 4;
        btnTimPhongTrong.Text = "Tìm phòng trống theo khoảng ngày";
        btnTimPhongTrong.UseVisualStyleBackColor = false;
        btnTimPhongTrong.Click += btnTimPhongTrong_Click;

        // lblKhachHang
        lblKhachHang.AutoSize = true;
        lblKhachHang.Font = new Font("Segoe UI", 9.5F);
        lblKhachHang.Location = new Point(14, 111);
        lblKhachHang.Name = "lblKhachHang";
        lblKhachHang.Size = new Size(84, 21);
        lblKhachHang.TabIndex = 5;
        lblKhachHang.Text = "Khách hàng:";

        // cboKhachHang
        cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
        cboKhachHang.Font = new Font("Segoe UI", 9.5F);
        cboKhachHang.FormattingEnabled = true;
        cboKhachHang.Location = new Point(108, 107);
        cboKhachHang.Name = "cboKhachHang";
        cboKhachHang.Size = new Size(318, 29);
        cboKhachHang.TabIndex = 6;

        // lblPhong
        lblPhong.AutoSize = true;
        lblPhong.Font = new Font("Segoe UI", 9.5F);
        lblPhong.Location = new Point(14, 148);
        lblPhong.Name = "lblPhong";
        lblPhong.Size = new Size(88, 21);
        lblPhong.TabIndex = 7;
        lblPhong.Text = "Phòng trống:";

        // cboPhong
        cboPhong.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPhong.Font = new Font("Segoe UI", 9.5F);
        cboPhong.FormattingEnabled = true;
        cboPhong.Location = new Point(108, 144);
        cboPhong.Name = "cboPhong";
        cboPhong.Size = new Size(318, 29);
        cboPhong.TabIndex = 8;
        cboPhong.SelectedIndexChanged += cboPhong_SelectedIndexChanged;

        // lblTamTinhPhong
        lblTamTinhPhong.BackColor = Color.FromArgb(248, 250, 252);
        lblTamTinhPhong.BorderStyle = BorderStyle.FixedSingle;
        lblTamTinhPhong.Font = new Font("Segoe UI", 9.5F);
        lblTamTinhPhong.ForeColor = Color.FromArgb(15, 23, 42);
        lblTamTinhPhong.Location = new Point(14, 184);
        lblTamTinhPhong.Name = "lblTamTinhPhong";
        lblTamTinhPhong.Padding = new Padding(8, 0, 8, 0);
        lblTamTinhPhong.Size = new Size(412, 36);
        lblTamTinhPhong.TabIndex = 9;
        lblTamTinhPhong.Text = "Số đêm: 1  |  Tiền phòng tạm tính: 0 đ";
        lblTamTinhPhong.TextAlign = ContentAlignment.MiddleLeft;

        // pnlSpacerLeft
        pnlSpacerLeft.Dock = DockStyle.Top;
        pnlSpacerLeft.Location = new Point(12, 244);
        pnlSpacerLeft.Name = "pnlSpacerLeft";
        pnlSpacerLeft.Size = new Size(442, 10);
        pnlSpacerLeft.TabIndex = 1;

        // grpDichVu
        grpDichVu.Controls.Add(dgvDichVuChon);
        grpDichVu.Controls.Add(lblTamTinhTong);
        grpDichVu.Controls.Add(pnlDvTop);
        grpDichVu.Dock = DockStyle.Fill;
        grpDichVu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpDichVu.ForeColor = Color.FromArgb(30, 41, 59);
        grpDichVu.Location = new Point(12, 254);
        grpDichVu.Name = "grpDichVu";
        grpDichVu.Padding = new Padding(10, 6, 10, 8);
        grpDichVu.Size = new Size(442, 364);
        grpDichVu.TabIndex = 2;
        grpDichVu.TabStop = false;
        grpDichVu.Text = "Dịch vụ đi kèm (tùy chọn)";

        // pnlDvTop
        pnlDvTop.Controls.Add(btnXoaDichVu);
        pnlDvTop.Controls.Add(btnThemDichVu);
        pnlDvTop.Controls.Add(nudSoLuong);
        pnlDvTop.Controls.Add(lblSoLuong);
        pnlDvTop.Controls.Add(cboDichVu);
        pnlDvTop.Controls.Add(lblDichVu);
        pnlDvTop.Dock = DockStyle.Top;
        pnlDvTop.Location = new Point(10, 26);
        pnlDvTop.Name = "pnlDvTop";
        pnlDvTop.Size = new Size(422, 82);
        pnlDvTop.TabIndex = 0;

        // lblDichVu
        lblDichVu.AutoSize = true;
        lblDichVu.Font = new Font("Segoe UI", 9.5F);
        lblDichVu.Location = new Point(4, 10);
        lblDichVu.Name = "lblDichVu";
        lblDichVu.Size = new Size(60, 21);
        lblDichVu.TabIndex = 0;
        lblDichVu.Text = "Dịch vụ:";

        // cboDichVu
        cboDichVu.DropDownStyle = ComboBoxStyle.DropDownList;
        cboDichVu.Font = new Font("Segoe UI", 9.5F);
        cboDichVu.FormattingEnabled = true;
        cboDichVu.Location = new Point(70, 6);
        cboDichVu.Name = "cboDichVu";
        cboDichVu.Size = new Size(236, 29);
        cboDichVu.TabIndex = 1;

        // lblSoLuong
        lblSoLuong.AutoSize = true;
        lblSoLuong.Font = new Font("Segoe UI", 9.5F);
        lblSoLuong.Location = new Point(316, 10);
        lblSoLuong.Name = "lblSoLuong";
        lblSoLuong.Size = new Size(28, 21);
        lblSoLuong.TabIndex = 2;
        lblSoLuong.Text = "SL:";

        // nudSoLuong
        nudSoLuong.Font = new Font("Segoe UI", 9.5F);
        nudSoLuong.Location = new Point(348, 6);
        nudSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudSoLuong.Name = "nudSoLuong";
        nudSoLuong.Size = new Size(68, 29);
        nudSoLuong.TabIndex = 3;
        nudSoLuong.TextAlign = HorizontalAlignment.Right;
        nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });

        // btnThemDichVu
        btnThemDichVu.Font = new Font("Segoe UI", 9.5F);
        btnThemDichVu.Location = new Point(70, 42);
        btnThemDichVu.Name = "btnThemDichVu";
        btnThemDichVu.Size = new Size(168, 32);
        btnThemDichVu.TabIndex = 4;
        btnThemDichVu.Text = "+ Thêm dịch vụ";
        btnThemDichVu.UseVisualStyleBackColor = true;
        btnThemDichVu.Click += btnThemDichVu_Click;

        // btnXoaDichVu
        btnXoaDichVu.Font = new Font("Segoe UI", 9.5F);
        btnXoaDichVu.Location = new Point(248, 42);
        btnXoaDichVu.Name = "btnXoaDichVu";
        btnXoaDichVu.Size = new Size(168, 32);
        btnXoaDichVu.TabIndex = 5;
        btnXoaDichVu.Text = "Bỏ dịch vụ chọn";
        btnXoaDichVu.UseVisualStyleBackColor = true;
        btnXoaDichVu.Click += btnXoaDichVu_Click;

        // dgvDichVuChon
        dgvDichVuChon.AllowUserToAddRows = false;
        dgvDichVuChon.AllowUserToDeleteRows = false;
        altRowStyle1.BackColor = Color.FromArgb(248, 250, 252);
        dgvDichVuChon.AlternatingRowsDefaultCellStyle = altRowStyle1;
        dgvDichVuChon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDichVuChon.BackgroundColor = Color.White;
        dgvDichVuChon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvDichVuChon.Columns.AddRange(new DataGridViewColumn[] { colChonTenDV, colChonSoLuong, colChonDonGia, colChonThanhTien });
        dgvDichVuChon.Dock = DockStyle.Fill;
        dgvDichVuChon.Font = new Font("Segoe UI", 9F);
        dgvDichVuChon.Location = new Point(10, 108);
        dgvDichVuChon.MultiSelect = false;
        dgvDichVuChon.Name = "dgvDichVuChon";
        dgvDichVuChon.ReadOnly = true;
        dgvDichVuChon.RowHeadersVisible = false;
        dgvDichVuChon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDichVuChon.Size = new Size(422, 208);
        dgvDichVuChon.TabIndex = 1;

        colChonTenDV.DataPropertyName = "ServiceName";
        colChonTenDV.FillWeight = 135F;
        colChonTenDV.HeaderText = "Tên dịch vụ";
        colChonTenDV.Name = "colChonTenDV";
        colChonTenDV.ReadOnly = true;

        centerCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colChonSoLuong.DataPropertyName = "Quantity";
        colChonSoLuong.DefaultCellStyle = centerCellStyle1;
        colChonSoLuong.FillWeight = 45F;
        colChonSoLuong.HeaderText = "SL";
        colChonSoLuong.Name = "colChonSoLuong";
        colChonSoLuong.ReadOnly = true;

        rightCellStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
        rightCellStyle1.Format = "N0";
        colChonDonGia.DataPropertyName = "UnitPrice";
        colChonDonGia.DefaultCellStyle = rightCellStyle1;
        colChonDonGia.FillWeight = 80F;
        colChonDonGia.HeaderText = "Đơn giá";
        colChonDonGia.Name = "colChonDonGia";
        colChonDonGia.ReadOnly = true;

        rightCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
        rightCellStyle2.Format = "N0";
        colChonThanhTien.DataPropertyName = "SubTotal";
        colChonThanhTien.DefaultCellStyle = rightCellStyle2;
        colChonThanhTien.FillWeight = 90F;
        colChonThanhTien.HeaderText = "Thành tiền";
        colChonThanhTien.Name = "colChonThanhTien";
        colChonThanhTien.ReadOnly = true;

        // lblTamTinhTong
        lblTamTinhTong.BackColor = Color.FromArgb(239, 246, 255);
        lblTamTinhTong.BorderStyle = BorderStyle.FixedSingle;
        lblTamTinhTong.Dock = DockStyle.Bottom;
        lblTamTinhTong.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTamTinhTong.ForeColor = Color.FromArgb(30, 64, 175);
        lblTamTinhTong.Location = new Point(10, 316);
        lblTamTinhTong.Name = "lblTamTinhTong";
        lblTamTinhTong.Padding = new Padding(8, 0, 8, 0);
        lblTamTinhTong.Size = new Size(422, 40);
        lblTamTinhTong.TabIndex = 2;
        lblTamTinhTong.Text = "Dịch vụ: 0 đ  |  Tổng tạm tính: 0 đ";
        lblTamTinhTong.TextAlign = ContentAlignment.MiddleRight;

        // pnlTaoDon
        pnlTaoDon.Controls.Add(btnLamMoi);
        pnlTaoDon.Controls.Add(btnTaoDatPhong);
        pnlTaoDon.Dock = DockStyle.Bottom;
        pnlTaoDon.Location = new Point(12, 618);
        pnlTaoDon.Name = "pnlTaoDon";
        pnlTaoDon.Size = new Size(442, 54);
        pnlTaoDon.TabIndex = 3;

        // btnTaoDatPhong
        btnTaoDatPhong.BackColor = Color.FromArgb(37, 99, 235);
        btnTaoDatPhong.FlatStyle = FlatStyle.Flat;
        btnTaoDatPhong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnTaoDatPhong.ForeColor = Color.White;
        btnTaoDatPhong.Location = new Point(0, 10);
        btnTaoDatPhong.Name = "btnTaoDatPhong";
        btnTaoDatPhong.Size = new Size(286, 40);
        btnTaoDatPhong.TabIndex = 0;
        btnTaoDatPhong.Text = "Tạo phiếu đặt phòng";
        btnTaoDatPhong.UseVisualStyleBackColor = false;
        btnTaoDatPhong.Click += btnTaoDatPhong_Click;

        // btnLamMoi
        btnLamMoi.Font = new Font("Segoe UI", 9.5F);
        btnLamMoi.Location = new Point(296, 10);
        btnLamMoi.Name = "btnLamMoi";
        btnLamMoi.Size = new Size(146, 40);
        btnLamMoi.TabIndex = 1;
        btnLamMoi.Text = "Làm mới form";
        btnLamMoi.UseVisualStyleBackColor = true;
        btnLamMoi.Click += btnLamMoi_Click;

        // pnlRight
        pnlRight.Controls.Add(dgvDatPhong);
        pnlRight.Controls.Add(pnlRightSpacerTop);
        pnlRight.Controls.Add(grpLoc);
        pnlRight.Controls.Add(pnlRightBottom);
        pnlRight.Dock = DockStyle.Fill;
        pnlRight.Location = new Point(460, 56);
        pnlRight.Name = "pnlRight";
        pnlRight.Padding = new Padding(6, 10, 12, 12);
        pnlRight.Size = new Size(780, 684);
        pnlRight.TabIndex = 2;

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
        grpLoc.Location = new Point(6, 10);
        grpLoc.Name = "grpLoc";
        grpLoc.Size = new Size(762, 68);
        grpLoc.TabIndex = 0;
        grpLoc.TabStop = false;
        grpLoc.Text = "Danh sách phiếu đặt phòng";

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
        cboLocTrangThai.Size = new Size(158, 29);
        cboLocTrangThai.TabIndex = 1;
        cboLocTrangThai.SelectedIndexChanged += cboLocTrangThai_SelectedIndexChanged;

        // lblTimKiem
        lblTimKiem.AutoSize = true;
        lblTimKiem.Font = new Font("Segoe UI", 9.5F);
        lblTimKiem.Location = new Point(264, 30);
        lblTimKiem.Name = "lblTimKiem";
        lblTimKiem.Size = new Size(64, 21);
        lblTimKiem.TabIndex = 2;
        lblTimKiem.Text = "Từ khóa:";

        // txtTimKiem
        txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtTimKiem.Font = new Font("Segoe UI", 9.5F);
        txtTimKiem.Location = new Point(332, 26);
        txtTimKiem.Name = "txtTimKiem";
        txtTimKiem.PlaceholderText = "Mã đơn, khách hàng, số phòng...";
        txtTimKiem.Size = new Size(232, 29);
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

        // pnlRightSpacerTop
        pnlRightSpacerTop.Dock = DockStyle.Top;
        pnlRightSpacerTop.Location = new Point(6, 78);
        pnlRightSpacerTop.Name = "pnlRightSpacerTop";
        pnlRightSpacerTop.Size = new Size(762, 8);
        pnlRightSpacerTop.TabIndex = 1;

        // dgvDatPhong
        dgvDatPhong.AllowUserToAddRows = false;
        dgvDatPhong.AllowUserToDeleteRows = false;
        altRowStyle2.BackColor = Color.FromArgb(248, 250, 252);
        dgvDatPhong.AlternatingRowsDefaultCellStyle = altRowStyle2;
        dgvDatPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDatPhong.BackgroundColor = Color.White;
        dgvDatPhong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvDatPhong.Columns.AddRange(new DataGridViewColumn[] { colBookingId, colKhachHang, colSoPhong, colNgayNhan, colNgayTra, colTrangThai, colTongTien, colNguoiLap });
        dgvDatPhong.Dock = DockStyle.Fill;
        dgvDatPhong.Font = new Font("Segoe UI", 9F);
        dgvDatPhong.Location = new Point(6, 86);
        dgvDatPhong.MultiSelect = false;
        dgvDatPhong.Name = "dgvDatPhong";
        dgvDatPhong.ReadOnly = true;
        dgvDatPhong.RowHeadersVisible = false;
        dgvDatPhong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDatPhong.Size = new Size(762, 376);
        dgvDatPhong.TabIndex = 2;
        dgvDatPhong.CellFormatting += dgvDatPhong_CellFormatting;
        dgvDatPhong.SelectionChanged += dgvDatPhong_SelectionChanged;

        centerCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colBookingId.DataPropertyName = "BookingId";
        colBookingId.DefaultCellStyle = centerCellStyle2;
        colBookingId.FillWeight = 55F;
        colBookingId.HeaderText = "Mã đơn";
        colBookingId.Name = "colBookingId";
        colBookingId.ReadOnly = true;

        colKhachHang.DataPropertyName = "CustomerName";
        colKhachHang.FillWeight = 135F;
        colKhachHang.HeaderText = "Khách hàng";
        colKhachHang.Name = "colKhachHang";
        colKhachHang.ReadOnly = true;

        centerCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colSoPhong.DataPropertyName = "RoomNumber";
        colSoPhong.DefaultCellStyle = centerCellStyle3;
        colSoPhong.FillWeight = 62F;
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

        colTrangThai.DataPropertyName = "StatusText";
        colTrangThai.FillWeight = 96F;
        colTrangThai.HeaderText = "Trạng thái";
        colTrangThai.Name = "colTrangThai";
        colTrangThai.ReadOnly = true;

        rightCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
        rightCellStyle3.Format = "N0";
        colTongTien.DataPropertyName = "TotalAmount";
        colTongTien.DefaultCellStyle = rightCellStyle3;
        colTongTien.FillWeight = 88F;
        colTongTien.HeaderText = "Tổng tiền";
        colTongTien.Name = "colTongTien";
        colTongTien.ReadOnly = true;

        colNguoiLap.DataPropertyName = "StaffName";
        colNguoiLap.FillWeight = 105F;
        colNguoiLap.HeaderText = "Người lập";
        colNguoiLap.Name = "colNguoiLap";
        colNguoiLap.ReadOnly = true;

        // pnlRightBottom
        pnlRightBottom.Controls.Add(grpDichVuDon);
        pnlRightBottom.Controls.Add(pnlThaoTac);
        pnlRightBottom.Dock = DockStyle.Bottom;
        pnlRightBottom.Location = new Point(6, 462);
        pnlRightBottom.Name = "pnlRightBottom";
        pnlRightBottom.Size = new Size(762, 210);
        pnlRightBottom.TabIndex = 3;

        // pnlThaoTac
        pnlThaoTac.Controls.Add(lblTrangThaiDon);
        pnlThaoTac.Controls.Add(btnDong);
        pnlThaoTac.Controls.Add(btnHuyDon);
        pnlThaoTac.Controls.Add(btnCheckIn);
        pnlThaoTac.Dock = DockStyle.Top;
        pnlThaoTac.Location = new Point(0, 0);
        pnlThaoTac.Name = "pnlThaoTac";
        pnlThaoTac.Size = new Size(762, 52);
        pnlThaoTac.TabIndex = 0;

        // btnCheckIn
        btnCheckIn.BackColor = Color.FromArgb(22, 163, 74);
        btnCheckIn.Enabled = false;
        btnCheckIn.FlatStyle = FlatStyle.Flat;
        btnCheckIn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnCheckIn.ForeColor = Color.White;
        btnCheckIn.Location = new Point(0, 10);
        btnCheckIn.Name = "btnCheckIn";
        btnCheckIn.Size = new Size(190, 34);
        btnCheckIn.TabIndex = 0;
        btnCheckIn.Text = "Nhận phòng (Check-in)";
        btnCheckIn.UseVisualStyleBackColor = false;
        btnCheckIn.Click += btnCheckIn_Click;

        // btnHuyDon
        btnHuyDon.BackColor = Color.FromArgb(220, 38, 38);
        btnHuyDon.Enabled = false;
        btnHuyDon.FlatStyle = FlatStyle.Flat;
        btnHuyDon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnHuyDon.ForeColor = Color.White;
        btnHuyDon.Location = new Point(200, 10);
        btnHuyDon.Name = "btnHuyDon";
        btnHuyDon.Size = new Size(146, 34);
        btnHuyDon.TabIndex = 1;
        btnHuyDon.Text = "Hủy đặt phòng";
        btnHuyDon.UseVisualStyleBackColor = false;
        btnHuyDon.Click += btnHuyDon_Click;

        // lblTrangThaiDon
        lblTrangThaiDon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTrangThaiDon.Font = new Font("Segoe UI", 9F);
        lblTrangThaiDon.ForeColor = Color.FromArgb(71, 85, 105);
        lblTrangThaiDon.Location = new Point(358, 10);
        lblTrangThaiDon.Name = "lblTrangThaiDon";
        lblTrangThaiDon.Size = new Size(300, 34);
        lblTrangThaiDon.TabIndex = 2;
        lblTrangThaiDon.Text = "Chọn một phiếu đặt để xem chi tiết hoặc thao tác.";
        lblTrangThaiDon.TextAlign = ContentAlignment.MiddleLeft;

        // btnDong
        btnDong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDong.Font = new Font("Segoe UI", 9.5F);
        btnDong.Location = new Point(668, 10);
        btnDong.Name = "btnDong";
        btnDong.Size = new Size(94, 34);
        btnDong.TabIndex = 3;
        btnDong.Text = "Đóng";
        btnDong.UseVisualStyleBackColor = true;
        btnDong.Click += btnDong_Click;

        // grpDichVuDon
        grpDichVuDon.Controls.Add(dgvDichVuDon);
        grpDichVuDon.Dock = DockStyle.Fill;
        grpDichVuDon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpDichVuDon.ForeColor = Color.FromArgb(30, 41, 59);
        grpDichVuDon.Location = new Point(0, 52);
        grpDichVuDon.Name = "grpDichVuDon";
        grpDichVuDon.Padding = new Padding(8, 6, 8, 8);
        grpDichVuDon.Size = new Size(762, 158);
        grpDichVuDon.TabIndex = 1;
        grpDichVuDon.TabStop = false;
        grpDichVuDon.Text = "Dịch vụ của phiếu đặt đang chọn";

        // dgvDichVuDon
        dgvDichVuDon.AllowUserToAddRows = false;
        dgvDichVuDon.AllowUserToDeleteRows = false;
        altRowStyle3.BackColor = Color.FromArgb(248, 250, 252);
        dgvDichVuDon.AlternatingRowsDefaultCellStyle = altRowStyle3;
        dgvDichVuDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDichVuDon.BackgroundColor = Color.White;
        dgvDichVuDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvDichVuDon.Columns.AddRange(new DataGridViewColumn[] { colDonTenDV, colDonDonVi, colDonSoLuong, colDonDonGia, colDonThanhTien });
        dgvDichVuDon.Dock = DockStyle.Fill;
        dgvDichVuDon.Font = new Font("Segoe UI", 9F);
        dgvDichVuDon.Location = new Point(8, 26);
        dgvDichVuDon.MultiSelect = false;
        dgvDichVuDon.Name = "dgvDichVuDon";
        dgvDichVuDon.ReadOnly = true;
        dgvDichVuDon.RowHeadersVisible = false;
        dgvDichVuDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDichVuDon.Size = new Size(746, 124);
        dgvDichVuDon.TabIndex = 0;

        colDonTenDV.DataPropertyName = "ServiceName";
        colDonTenDV.FillWeight = 160F;
        colDonTenDV.HeaderText = "Tên dịch vụ";
        colDonTenDV.Name = "colDonTenDV";
        colDonTenDV.ReadOnly = true;

        colDonDonVi.DataPropertyName = "Unit";
        colDonDonVi.FillWeight = 65F;
        colDonDonVi.HeaderText = "Đơn vị";
        colDonDonVi.Name = "colDonDonVi";
        colDonDonVi.ReadOnly = true;

        centerCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colDonSoLuong.DataPropertyName = "Quantity";
        colDonSoLuong.DefaultCellStyle = centerCellStyle4;
        colDonSoLuong.FillWeight = 55F;
        colDonSoLuong.HeaderText = "Số lượng";
        colDonSoLuong.Name = "colDonSoLuong";
        colDonSoLuong.ReadOnly = true;

        rightCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
        rightCellStyle4.Format = "N0";
        colDonDonGia.DataPropertyName = "UnitPrice";
        colDonDonGia.DefaultCellStyle = rightCellStyle4;
        colDonDonGia.FillWeight = 90F;
        colDonDonGia.HeaderText = "Đơn giá";
        colDonDonGia.Name = "colDonDonGia";
        colDonDonGia.ReadOnly = true;

        rightCellStyle5.Alignment = DataGridViewContentAlignment.MiddleRight;
        rightCellStyle5.Format = "N0";
        colDonThanhTien.DataPropertyName = "SubTotal";
        colDonThanhTien.DefaultCellStyle = rightCellStyle5;
        colDonThanhTien.FillWeight = 100F;
        colDonThanhTien.HeaderText = "Thành tiền";
        colDonThanhTien.Name = "colDonThanhTien";
        colDonThanhTien.ReadOnly = true;

        // frmDatPhong
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1240, 740);
        Controls.Add(pnlRight);
        Controls.Add(pnlLeft);
        Controls.Add(pnlHeader);
        MinimumSize = new Size(1120, 680);
        Name = "frmDatPhong";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Đặt phòng & Check-in";
        Load += frmDatPhong_Load;

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlLeft.ResumeLayout(false);
        grpDichVu.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvDichVuChon).EndInit();
        pnlDvTop.ResumeLayout(false);
        pnlDvTop.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
        grpThongTinDat.ResumeLayout(false);
        grpThongTinDat.PerformLayout();
        pnlTaoDon.ResumeLayout(false);
        pnlRight.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvDatPhong).EndInit();
        grpLoc.ResumeLayout(false);
        grpLoc.PerformLayout();
        pnlRightBottom.ResumeLayout(false);
        grpDichVuDon.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvDichVuDon).EndInit();
        pnlThaoTac.ResumeLayout(false);
        ResumeLayout(false);
    }
}
