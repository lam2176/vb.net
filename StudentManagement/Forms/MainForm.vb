Imports System.Windows.Forms
Imports System.Drawing
Imports System.Data
Imports StudentManagement.Data
Imports StudentManagement.Models
Imports ClosedXML.Excel

Namespace Forms
    Public Class MainForm
        Inherits Form

        Private tabControl As TabControl
        Private tabSinhVien As TabPage
        Private tabMonHoc As TabPage
        Private tabDangKy As TabPage
        Private tabDiem As TabPage
        Private tabTraCuu As TabPage
        Private tabThongKe As TabPage

        ' Controls cho tab Sinh viên
        Private dgvSinhVien As DataGridView
        Private btnThemSV As Button
        Private btnSuaSV As Button
        Private btnXoaSV As Button
        Private txtTimKiemSV As TextBox
        Private btnTimKiemSV As Button
        Private btnExportExcelSV As Button

        ' Controls cho tab Môn học
        Private dgvMonHoc As DataGridView
        Private btnThemMonHoc As Button
        Private btnSuaMonHoc As Button
        Private btnXoaMonHoc As Button

        ' Controls cho tab Đăng ký môn học
        Private dgvDangKy As DataGridView
        Private btnThemDangKy As Button
        Private btnSuaDangKy As Button
        Private btnXoaDangKy As Button

        ' Controls cho tab Điểm
        Private dgvDiem As DataGridView
        Private btnThemDiem As Button
        Private btnSuaDiem As Button
        Private btnXoaDiem As Button
        Private btnNhapDiemTheoMonHoc As Button
        Private btnExportExcelDiem As Button

        ' Controls cho tab Tra cứu sinh viên
        Private txtTimKiemTraCuu As TextBox
        Private btnTimKiemTraCuu As Button
        Private dgvThongTinSV As DataGridView
        Private dgvDangKySV As DataGridView
        Private dgvDiemSV As DataGridView
        Private lblThongTinSV As Label
        Private lblDangKySV As Label
        Private lblDiemSV As Label


        ' Controls cho tab Thống kê
        Private lblTongSinhVien As Label
        Private lblTongMonHoc As Label
        Private lblTongGiaoVien As Label
        Private lblTongKhoa As Label
        Private lblTongLop As Label
        Private btnTestConnection As Button

        Public Sub New()
            InitializeComponent()
            LoadData()
        End Sub

        Private Sub InitializeComponent()
            ' Thiết lập form chính
            Me.Text = "Hệ thống Quản lý Sinh viên"
            Me.Size = New Size(1200, 800)
            Me.StartPosition = FormStartPosition.CenterScreen
            Me.FormBorderStyle = FormBorderStyle.FixedSingle
            Me.MaximizeBox = False

            ' Tạo TabControl
            tabControl = New TabControl()
            tabControl.Dock = DockStyle.Fill

            ' Tạo các tab
            CreateSinhVienTab()
            CreateMonHocTab()
            CreateDangKyTab()
            CreateDiemTab()
            CreateTraCuuTab()
            CreateThongKeTab()

            ' Thêm các tab vào TabControl
            tabControl.TabPages.Add(tabSinhVien)
            tabControl.TabPages.Add(tabMonHoc)
            tabControl.TabPages.Add(tabDangKy)
            tabControl.TabPages.Add(tabDiem)
            tabControl.TabPages.Add(tabTraCuu)
            tabControl.TabPages.Add(tabThongKe)

            ' Thêm TabControl vào form
            Me.Controls.Add(tabControl)
        End Sub

        Private Sub CreateSinhVienTab()
            tabSinhVien = New TabPage()
            tabSinhVien.Text = "Quản lý Sinh viên"

            ' Tạo panel tìm kiếm
            Dim panelSearch As Panel = New Panel()
            panelSearch.Dock = DockStyle.Top
            panelSearch.Height = 50
            panelSearch.BackColor = Color.LightGray

            txtTimKiemSV = New TextBox()
            txtTimKiemSV.Location = New Point(10, 15)
            txtTimKiemSV.Size = New Size(200, 25)
            txtTimKiemSV.PlaceholderText = "Nhập từ khóa tìm kiếm..."

            btnTimKiemSV = New Button()
            btnTimKiemSV.Location = New Point(220, 15)
            btnTimKiemSV.Size = New Size(80, 25)
            btnTimKiemSV.Text = "Tìm kiếm"
            AddHandler btnTimKiemSV.Click, AddressOf BtnTimKiemSV_Click

            panelSearch.Controls.Add(txtTimKiemSV)
            panelSearch.Controls.Add(btnTimKiemSV)

            ' Tạo panel buttons
            Dim panelButtons As Panel = New Panel()
            panelButtons.Dock = DockStyle.Bottom
            panelButtons.Height = 60
            panelButtons.BackColor = Color.LightGray

            btnThemSV = New Button()
            btnThemSV.Location = New Point(10, 15)
            btnThemSV.Size = New Size(80, 30)
            btnThemSV.Text = "Thêm"
            btnThemSV.BackColor = Color.LightGreen
            AddHandler btnThemSV.Click, AddressOf BtnThemSV_Click

            btnSuaSV = New Button()
            btnSuaSV.Location = New Point(100, 15)
            btnSuaSV.Size = New Size(80, 30)
            btnSuaSV.Text = "Sửa"
            btnSuaSV.BackColor = Color.LightBlue
            AddHandler btnSuaSV.Click, AddressOf BtnSuaSV_Click

            btnXoaSV = New Button()
            btnXoaSV.Location = New Point(190, 15)
            btnXoaSV.Size = New Size(80, 30)
            btnXoaSV.Text = "Xóa"
            btnXoaSV.BackColor = Color.LightCoral
            AddHandler btnXoaSV.Click, AddressOf BtnXoaSV_Click

            btnExportExcelSV = New Button()
            btnExportExcelSV.Location = New Point(280, 15)
            btnExportExcelSV.Size = New Size(100, 30)
            btnExportExcelSV.Text = "Xuất Excel"
            btnExportExcelSV.BackColor = Color.Gold
            AddHandler btnExportExcelSV.Click, AddressOf BtnExportExcelSV_Click

            panelButtons.Controls.Add(btnThemSV)
            panelButtons.Controls.Add(btnSuaSV)
            panelButtons.Controls.Add(btnXoaSV)
            panelButtons.Controls.Add(btnExportExcelSV)

            ' Tạo DataGridView
            dgvSinhVien = New DataGridView()
            dgvSinhVien.Dock = DockStyle.Fill
            dgvSinhVien.AllowUserToAddRows = False
            dgvSinhVien.AllowUserToDeleteRows = False
            dgvSinhVien.ReadOnly = True
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            ' Thêm controls vào tab
            tabSinhVien.Controls.Add(dgvSinhVien)
            tabSinhVien.Controls.Add(panelSearch)
            tabSinhVien.Controls.Add(panelButtons)
        End Sub

        Private Sub CreateMonHocTab()
            tabMonHoc = New TabPage()
            tabMonHoc.Text = "Quản lý Môn học"

            ' Tạo panel buttons
            Dim panelButtons As Panel = New Panel()
            panelButtons.Dock = DockStyle.Bottom
            panelButtons.Height = 60
            panelButtons.BackColor = Color.LightGray

            btnThemMonHoc = New Button()
            btnThemMonHoc.Location = New Point(10, 15)
            btnThemMonHoc.Size = New Size(80, 30)
            btnThemMonHoc.Text = "Thêm môn học"
            btnThemMonHoc.BackColor = Color.LightGreen
            AddHandler btnThemMonHoc.Click, AddressOf BtnThemMonHoc_Click

            btnSuaMonHoc = New Button()
            btnSuaMonHoc.Location = New Point(100, 15)
            btnSuaMonHoc.Size = New Size(80, 30)
            btnSuaMonHoc.Text = "Sửa môn học"
            btnSuaMonHoc.BackColor = Color.LightBlue
            AddHandler btnSuaMonHoc.Click, AddressOf BtnSuaMonHoc_Click

            btnXoaMonHoc = New Button()
            btnXoaMonHoc.Location = New Point(190, 15)
            btnXoaMonHoc.Size = New Size(80, 30)
            btnXoaMonHoc.Text = "Xóa môn học"
            btnXoaMonHoc.BackColor = Color.LightCoral
            AddHandler btnXoaMonHoc.Click, AddressOf BtnXoaMonHoc_Click

            panelButtons.Controls.Add(btnThemMonHoc)
            panelButtons.Controls.Add(btnSuaMonHoc)
            panelButtons.Controls.Add(btnXoaMonHoc)

            ' Tạo DataGridView
            dgvMonHoc = New DataGridView()
            dgvMonHoc.Dock = DockStyle.Fill
            dgvMonHoc.AllowUserToAddRows = False
            dgvMonHoc.AllowUserToDeleteRows = False
            dgvMonHoc.ReadOnly = True
            dgvMonHoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvMonHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            tabMonHoc.Controls.Add(dgvMonHoc)
            tabMonHoc.Controls.Add(panelButtons)
        End Sub

        Private Sub CreateDangKyTab()
            tabDangKy = New TabPage()
            tabDangKy.Text = "Đăng ký Môn học"

            ' Tạo panel buttons
            Dim panelButtons As Panel = New Panel()
            panelButtons.Dock = DockStyle.Bottom
            panelButtons.Height = 60
            panelButtons.BackColor = Color.LightGray

            btnThemDangKy = New Button()
            btnThemDangKy.Location = New Point(10, 15)
            btnThemDangKy.Size = New Size(80, 30)
            btnThemDangKy.Text = "Thêm đăng ký"
            btnThemDangKy.BackColor = Color.LightGreen
            AddHandler btnThemDangKy.Click, AddressOf BtnThemDangKy_Click

            btnSuaDangKy = New Button()
            btnSuaDangKy.Location = New Point(100, 15)
            btnSuaDangKy.Size = New Size(80, 30)
            btnSuaDangKy.Text = "Sửa đăng ký"
            btnSuaDangKy.BackColor = Color.LightBlue
            AddHandler btnSuaDangKy.Click, AddressOf BtnSuaDangKy_Click

            btnXoaDangKy = New Button()
            btnXoaDangKy.Location = New Point(190, 15)
            btnXoaDangKy.Size = New Size(80, 30)
            btnXoaDangKy.Text = "Xóa đăng ký"
            btnXoaDangKy.BackColor = Color.LightCoral
            AddHandler btnXoaDangKy.Click, AddressOf BtnXoaDangKy_Click

            panelButtons.Controls.Add(btnThemDangKy)
            panelButtons.Controls.Add(btnSuaDangKy)
            panelButtons.Controls.Add(btnXoaDangKy)

            ' Tạo DataGridView
            dgvDangKy = New DataGridView()
            dgvDangKy.Dock = DockStyle.Fill
            dgvDangKy.AllowUserToAddRows = False
            dgvDangKy.AllowUserToDeleteRows = False
            dgvDangKy.ReadOnly = True
            dgvDangKy.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvDangKy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            tabDangKy.Controls.Add(dgvDangKy)
            tabDangKy.Controls.Add(panelButtons)
        End Sub

        Private Sub CreateDiemTab()
            tabDiem = New TabPage()
            tabDiem.Text = "Quản lý Điểm"

            ' Tạo panel buttons
            Dim panelButtons As Panel = New Panel()
            panelButtons.Dock = DockStyle.Bottom
            panelButtons.Height = 60
            panelButtons.BackColor = Color.LightGray

            btnThemDiem = New Button()
            btnThemDiem.Location = New Point(10, 15)
            btnThemDiem.Size = New Size(80, 30)
            btnThemDiem.Text = "Thêm điểm"
            btnThemDiem.BackColor = Color.LightGreen
            AddHandler btnThemDiem.Click, AddressOf BtnThemDiem_Click

            btnSuaDiem = New Button()
            btnSuaDiem.Location = New Point(100, 15)
            btnSuaDiem.Size = New Size(80, 30)
            btnSuaDiem.Text = "Sửa điểm"
            btnSuaDiem.BackColor = Color.LightBlue
            AddHandler btnSuaDiem.Click, AddressOf BtnSuaDiem_Click

            btnXoaDiem = New Button()
            btnXoaDiem.Location = New Point(190, 15)
            btnXoaDiem.Size = New Size(80, 30)
            btnXoaDiem.Text = "Xóa điểm"
            btnXoaDiem.BackColor = Color.LightCoral
            AddHandler btnXoaDiem.Click, AddressOf BtnXoaDiem_Click

            btnNhapDiemTheoMonHoc = New Button()
            btnNhapDiemTheoMonHoc.Location = New Point(280, 15)
            btnNhapDiemTheoMonHoc.Size = New Size(120, 30)
            btnNhapDiemTheoMonHoc.Text = "Nhập điểm theo môn"
            btnNhapDiemTheoMonHoc.BackColor = Color.Orange
            AddHandler btnNhapDiemTheoMonHoc.Click, AddressOf BtnNhapDiemTheoMonHoc_Click

            btnExportExcelDiem = New Button()
            btnExportExcelDiem.Location = New Point(410, 15)
            btnExportExcelDiem.Size = New Size(100, 30)
            btnExportExcelDiem.Text = "Xuất Excel"
            btnExportExcelDiem.BackColor = Color.Gold
            AddHandler btnExportExcelDiem.Click, AddressOf BtnExportExcelDiem_Click

            panelButtons.Controls.Add(btnThemDiem)
            panelButtons.Controls.Add(btnSuaDiem)
            panelButtons.Controls.Add(btnXoaDiem)
            panelButtons.Controls.Add(btnNhapDiemTheoMonHoc)
            panelButtons.Controls.Add(btnExportExcelDiem)

            ' Tạo DataGridView
            dgvDiem = New DataGridView()
            dgvDiem.Dock = DockStyle.Fill
            dgvDiem.AllowUserToAddRows = False
            dgvDiem.AllowUserToDeleteRows = False
            dgvDiem.ReadOnly = True
            dgvDiem.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvDiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            tabDiem.Controls.Add(dgvDiem)
            tabDiem.Controls.Add(panelButtons)
        End Sub

        Private Sub CreateTraCuuTab()
            tabTraCuu = New TabPage()
            tabTraCuu.Text = "Tra cứu sinh viên"
            tabTraCuu.BackColor = Color.White

            ' Tạo panel tìm kiếm với thiết kế đẹp hơn
            Dim panelSearch As Panel = New Panel()
            panelSearch.Dock = DockStyle.Top
            panelSearch.Height = 80
            panelSearch.BackColor = Color.LightSteelBlue
            panelSearch.Padding = New Padding(15)

            Dim lblSearch As Label = New Label()
            lblSearch.Location = New Point(15, 20)
            lblSearch.Size = New Size(250, 25)
            lblSearch.Text = "Nhập tên hoặc mã sinh viên:"
            lblSearch.Font = New Font("Arial", 11, FontStyle.Bold)
            lblSearch.ForeColor = Color.DarkBlue

            txtTimKiemTraCuu = New TextBox()
            txtTimKiemTraCuu.Location = New Point(270, 20)
            txtTimKiemTraCuu.Size = New Size(300, 25)
            txtTimKiemTraCuu.Font = New Font("Arial", 10)
            txtTimKiemTraCuu.PlaceholderText = "Ví dụ: Nguyễn Văn A hoặc SV001"

            btnTimKiemTraCuu = New Button()
            btnTimKiemTraCuu.Location = New Point(580, 20)
            btnTimKiemTraCuu.Size = New Size(120, 30)
            btnTimKiemTraCuu.Text = "🔍 Tìm kiếm"
            btnTimKiemTraCuu.Font = New Font("Arial", 10, FontStyle.Bold)
            btnTimKiemTraCuu.BackColor = Color.DarkBlue
            btnTimKiemTraCuu.ForeColor = Color.White
            btnTimKiemTraCuu.FlatStyle = FlatStyle.Flat
            AddHandler btnTimKiemTraCuu.Click, AddressOf BtnTimKiemTraCuu_Click

            panelSearch.Controls.Add(lblSearch)
            panelSearch.Controls.Add(txtTimKiemTraCuu)
            panelSearch.Controls.Add(btnTimKiemTraCuu)

            ' Tạo panel thông tin sinh viên với thiết kế đẹp hơn
            Dim panelThongTin As Panel = New Panel()
            panelThongTin.Dock = DockStyle.Top
            panelThongTin.Height = 220
            panelThongTin.BackColor = Color.White
            panelThongTin.Padding = New Padding(10)

            lblThongTinSV = New Label()
            lblThongTinSV.Location = New Point(10, 10)
            lblThongTinSV.Size = New Size(300, 25)
            lblThongTinSV.Text = "📋 Thông tin sinh viên"
            lblThongTinSV.Font = New Font("Arial", 12, FontStyle.Bold)
            lblThongTinSV.ForeColor = Color.DarkGreen

            dgvThongTinSV = New DataGridView()
            dgvThongTinSV.Location = New Point(10, 40)
            dgvThongTinSV.Size = New Size(750, 170)
            dgvThongTinSV.AllowUserToAddRows = False
            dgvThongTinSV.AllowUserToDeleteRows = False
            dgvThongTinSV.ReadOnly = True
            dgvThongTinSV.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvThongTinSV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvThongTinSV.BackgroundColor = Color.White
            dgvThongTinSV.GridColor = Color.LightGray
            dgvThongTinSV.BorderStyle = BorderStyle.Fixed3D
            dgvThongTinSV.AlternatingRowsDefaultCellStyle.BackColor = Color.LightCyan
            dgvThongTinSV.DefaultCellStyle.SelectionBackColor = Color.DarkGreen
            dgvThongTinSV.DefaultCellStyle.SelectionForeColor = Color.White

            panelThongTin.Controls.Add(lblThongTinSV)
            panelThongTin.Controls.Add(dgvThongTinSV)

            ' Tạo panel đăng ký môn học với thiết kế đẹp hơn
            Dim panelDangKy As Panel = New Panel()
            panelDangKy.Dock = DockStyle.Top
            panelDangKy.Height = 220
            panelDangKy.BackColor = Color.White
            panelDangKy.Padding = New Padding(10)

            lblDangKySV = New Label()
            lblDangKySV.Location = New Point(10, 10)
            lblDangKySV.Size = New Size(300, 25)
            lblDangKySV.Text = "📚 Danh sách đăng ký môn học"
            lblDangKySV.Font = New Font("Arial", 12, FontStyle.Bold)
            lblDangKySV.ForeColor = Color.DarkOrange

            dgvDangKySV = New DataGridView()
            dgvDangKySV.Location = New Point(10, 40)
            dgvDangKySV.Size = New Size(750, 170)
            dgvDangKySV.AllowUserToAddRows = False
            dgvDangKySV.AllowUserToDeleteRows = False
            dgvDangKySV.ReadOnly = True
            dgvDangKySV.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvDangKySV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvDangKySV.BackgroundColor = Color.White
            dgvDangKySV.GridColor = Color.LightGray
            dgvDangKySV.BorderStyle = BorderStyle.Fixed3D
            dgvDangKySV.AlternatingRowsDefaultCellStyle.BackColor = Color.LightYellow
            dgvDangKySV.DefaultCellStyle.SelectionBackColor = Color.DarkOrange
            dgvDangKySV.DefaultCellStyle.SelectionForeColor = Color.White

            panelDangKy.Controls.Add(lblDangKySV)
            panelDangKy.Controls.Add(dgvDangKySV)

            ' Tạo panel điểm với thiết kế đẹp hơn
            Dim panelDiem As Panel = New Panel()
            panelDiem.Dock = DockStyle.Fill
            panelDiem.BackColor = Color.White
            panelDiem.Padding = New Padding(10)

            lblDiemSV = New Label()
            lblDiemSV.Location = New Point(10, 10)
            lblDiemSV.Size = New Size(300, 25)
            lblDiemSV.Text = "📊 Bảng điểm"
            lblDiemSV.Font = New Font("Arial", 12, FontStyle.Bold)
            lblDiemSV.ForeColor = Color.DarkRed

            dgvDiemSV = New DataGridView()
            dgvDiemSV.Location = New Point(10, 40)
            dgvDiemSV.Size = New Size(750, 250)
            dgvDiemSV.AllowUserToAddRows = False
            dgvDiemSV.AllowUserToDeleteRows = False
            dgvDiemSV.ReadOnly = True
            dgvDiemSV.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvDiemSV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvDiemSV.BackgroundColor = Color.White
            dgvDiemSV.GridColor = Color.LightGray
            dgvDiemSV.BorderStyle = BorderStyle.Fixed3D
            dgvDiemSV.AlternatingRowsDefaultCellStyle.BackColor = Color.LightPink
            dgvDiemSV.DefaultCellStyle.SelectionBackColor = Color.DarkRed
            dgvDiemSV.DefaultCellStyle.SelectionForeColor = Color.White

            panelDiem.Controls.Add(lblDiemSV)
            panelDiem.Controls.Add(dgvDiemSV)

            ' Thêm các panel vào tab theo thứ tự từ trên xuống dưới
            tabTraCuu.Controls.Add(panelDiem)
            tabTraCuu.Controls.Add(panelDangKy)
            tabTraCuu.Controls.Add(panelThongTin)
            tabTraCuu.Controls.Add(panelSearch)
        End Sub

        Private Sub CreateThongKeTab()
            tabThongKe = New TabPage()
            tabThongKe.Text = "Thống kê"
            tabThongKe.BackColor = Color.White

            ' Tạo panel thống kê
            Dim panelStats As Panel = New Panel()
            panelStats.Dock = DockStyle.Fill
            panelStats.Padding = New Padding(20)

            ' Tạo các label thống kê
            lblTongSinhVien = New Label()
            lblTongSinhVien.Location = New Point(20, 20)
            lblTongSinhVien.Size = New Size(300, 30)
            lblTongSinhVien.Font = New Font("Arial", 12, FontStyle.Bold)
            lblTongSinhVien.Text = "Tổng số sinh viên: 0"

            lblTongMonHoc = New Label()
            lblTongMonHoc.Location = New Point(20, 60)
            lblTongMonHoc.Size = New Size(300, 30)
            lblTongMonHoc.Font = New Font("Arial", 12, FontStyle.Bold)
            lblTongMonHoc.Text = "Tổng số môn học: 0"

            lblTongGiaoVien = New Label()
            lblTongGiaoVien.Location = New Point(20, 100)
            lblTongGiaoVien.Size = New Size(300, 30)
            lblTongGiaoVien.Font = New Font("Arial", 12, FontStyle.Bold)
            lblTongGiaoVien.Text = "Tổng số giáo viên: 0"

            lblTongKhoa = New Label()
            lblTongKhoa.Location = New Point(20, 140)
            lblTongKhoa.Size = New Size(300, 30)
            lblTongKhoa.Font = New Font("Arial", 12, FontStyle.Bold)
            lblTongKhoa.Text = "Tổng số khoa: 0"

            lblTongLop = New Label()
            lblTongLop.Location = New Point(20, 180)
            lblTongLop.Size = New Size(300, 30)
            lblTongLop.Font = New Font("Arial", 12, FontStyle.Bold)
            lblTongLop.Text = "Tổng số lớp: 0"

            panelStats.Controls.Add(lblTongSinhVien)
            panelStats.Controls.Add(lblTongMonHoc)
            panelStats.Controls.Add(lblTongGiaoVien)
            panelStats.Controls.Add(lblTongKhoa)
            panelStats.Controls.Add(lblTongLop)

            ' Thêm nút test connection
            btnTestConnection = New Button()
            btnTestConnection.Location = New Point(20, 200)
            btnTestConnection.Size = New Size(150, 30)
            btnTestConnection.Text = "Kiểm tra kết nối DB"
            btnTestConnection.BackColor = Color.LightYellow
            AddHandler btnTestConnection.Click, AddressOf BtnTestConnection_Click

            ' Thêm nút test dữ liệu đăng ký
            Dim btnTestDangKy As Button = New Button()
            btnTestDangKy.Location = New Point(180, 200)
            btnTestDangKy.Size = New Size(150, 30)
            btnTestDangKy.Text = "Kiểm tra dữ liệu đăng ký"
            btnTestDangKy.BackColor = Color.LightBlue
            AddHandler btnTestDangKy.Click, AddressOf BtnTestDangKy_Click

            panelStats.Controls.Add(btnTestConnection)
            panelStats.Controls.Add(btnTestDangKy)

            tabThongKe.Controls.Add(panelStats)
        End Sub

        Private Sub LoadData()
            Try
                ' Load dữ liệu sinh viên
                dgvSinhVien.DataSource = DatabaseHelper.GetAllSinhVien()

                ' Load dữ liệu môn học
                dgvMonHoc.DataSource = DatabaseHelper.GetAllMonHoc()

                ' Load dữ liệu đăng ký môn học
                dgvDangKy.DataSource = DatabaseHelper.GetAllDangKy()

                ' Load dữ liệu điểm
                dgvDiem.DataSource = DatabaseHelper.GetAllDiem()

                ' Load thống kê
                LoadStatistics()
            Catch ex As Exception
                MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub LoadStatistics()
            Try
                Dim stats As DataTable = DatabaseHelper.GetStatistics()
                If stats.Rows.Count > 0 Then
                    Dim row As DataRow = stats.Rows(0)
                    lblTongSinhVien.Text = "Tổng số sinh viên: " & row("TongSinhVien").ToString()
                    lblTongMonHoc.Text = "Tổng số môn học: " & row("TongMonHoc").ToString()
                    lblTongGiaoVien.Text = "Tổng số giáo viên: " & row("TongGiaoVien").ToString()
                    lblTongKhoa.Text = "Tổng số khoa: " & row("TongKhoa").ToString()
                    lblTongLop.Text = "Tổng số lớp: " & row("TongLop").ToString()
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi khi tải thống kê: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        ' Event handlers
        Private Sub BtnTimKiemSV_Click(sender As Object, e As EventArgs)
            Try
                Dim keyword As String = txtTimKiemSV.Text.Trim()
                If String.IsNullOrEmpty(keyword) Then
                    dgvSinhVien.DataSource = DatabaseHelper.GetAllSinhVien()
                Else
                    dgvSinhVien.DataSource = DatabaseHelper.SearchSinhVien(keyword)
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi khi tìm kiếm: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnTimKiemTraCuu_Click(sender As Object, e As EventArgs)
            Try
                Dim keyword As String = txtTimKiemTraCuu.Text.Trim()
                If String.IsNullOrEmpty(keyword) Then
                    MessageBox.Show("Vui lòng nhập tên hoặc mã sinh viên để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If

                ' Tìm kiếm sinh viên
                Dim dtSinhVien As DataTable = DatabaseHelper.SearchSinhVien(keyword)
                If dtSinhVien IsNot Nothing AndAlso dtSinhVien.Rows.Count > 0 Then
                    ' Hiển thị thông tin sinh viên
                    dgvThongTinSV.DataSource = dtSinhVien

                    ' Lấy mã sinh viên từ kết quả tìm kiếm
                    Dim maSV As String = dtSinhVien.Rows(0)("MaSV").ToString()

                    ' Tìm đăng ký môn học của sinh viên
                    Dim dtDangKy As DataTable = DatabaseHelper.GetDangKyBySinhVien(maSV)
                    If dtDangKy IsNot Nothing AndAlso dtDangKy.Rows.Count > 0 Then
                        dgvDangKySV.DataSource = dtDangKy
                    Else
                        ' Tạo DataTable rỗng nếu không có đăng ký
                        Dim dtEmpty As New DataTable()
                        dtEmpty.Columns.Add("Thông báo", GetType(String))
                        dtEmpty.Rows.Add("Sinh viên chưa đăng ký môn học nào")
                        dgvDangKySV.DataSource = dtEmpty
                    End If

                    ' Tìm điểm của sinh viên
                    Dim dtDiem As DataTable = DatabaseHelper.GetDiemBySinhVien(maSV)
                    If dtDiem IsNot Nothing AndAlso dtDiem.Rows.Count > 0 Then
                        dgvDiemSV.DataSource = dtDiem
                    Else
                        ' Tạo DataTable rỗng nếu không có điểm
                        Dim dtEmpty As New DataTable()
                        dtEmpty.Columns.Add("Thông báo", GetType(String))
                        dtEmpty.Rows.Add("Sinh viên chưa có điểm")
                        dgvDiemSV.DataSource = dtEmpty
                    End If

                    MessageBox.Show($"Đã tìm thấy thông tin sinh viên: {dtSinhVien.Rows(0)("HoTen")}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Không tìm thấy sinh viên với thông tin đã nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    
                    ' Xóa dữ liệu hiển thị
                    dgvThongTinSV.DataSource = Nothing
                    dgvDangKySV.DataSource = Nothing
                    dgvDiemSV.DataSource = Nothing
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi khi tìm kiếm sinh viên: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnThemSV_Click(sender As Object, e As EventArgs)
            Try
                MessageBox.Show("Đang mở form thêm sinh viên mới...", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Dim formSinhVien As New SinhVienForm()
                If formSinhVien.ShowDialog() = DialogResult.OK Then
                    LoadData()
                    MessageBox.Show("Đã thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi khi mở form thêm sinh viên: " & ex.Message & vbCrLf & "Stack Trace: " & ex.StackTrace, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnSuaSV_Click(sender As Object, e As EventArgs)
            Try
                If dgvSinhVien.SelectedRows.Count > 0 Then
                    Dim row As DataGridViewRow = dgvSinhVien.SelectedRows(0)
                    Dim maSV As String = row.Cells("MaSV").Value.ToString()
                    Dim hoTen As String = row.Cells("HoTen").Value.ToString()

                    MessageBox.Show($"Đang mở form sửa sinh viên: {hoTen} (Mã: {maSV})", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Dim formSinhVien As New SinhVienForm(maSV)
                    If formSinhVien.ShowDialog() = DialogResult.OK Then
                        LoadData()
                        MessageBox.Show("Đã cập nhật sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                Else
                    MessageBox.Show("Vui lòng chọn một sinh viên để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi khi sửa sinh viên: " & ex.Message & vbCrLf & "Stack Trace: " & ex.StackTrace, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnXoaSV_Click(sender As Object, e As EventArgs)
            If dgvSinhVien.SelectedRows.Count > 0 Then
                Dim row As DataGridViewRow = dgvSinhVien.SelectedRows(0)
                Dim maSV As String = row.Cells("MaSV").Value.ToString()
                Dim hoTen As String = row.Cells("HoTen").Value.ToString()

                Dim result As DialogResult = MessageBox.Show($"Bạn có chắc chắn muốn xóa sinh viên {hoTen} (Mã: {maSV})?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If result = DialogResult.Yes Then
                    If DatabaseHelper.DeleteSinhVien(maSV) Then
                        MessageBox.Show("Xóa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        LoadData()
                    Else
                        MessageBox.Show("Lỗi khi xóa sinh viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End If
            Else
                MessageBox.Show("Vui lòng chọn một sinh viên để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub BtnThemDiem_Click(sender As Object, e As EventArgs)
            Try
                MessageBox.Show("Đang mở form thêm điểm mới...", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Dim formDiem As New DiemForm()
                If formDiem.ShowDialog() = DialogResult.OK Then
                    LoadData()
                    MessageBox.Show("Đã thêm điểm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi khi mở form thêm điểm: " & ex.Message & vbCrLf & "Stack Trace: " & ex.StackTrace, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnSuaDiem_Click(sender As Object, e As EventArgs)
            Try
                If dgvDiem.SelectedRows.Count > 0 Then
                    Dim row As DataGridViewRow = dgvDiem.SelectedRows(0)
                    Dim maSV As String = row.Cells("MaSV").Value.ToString()
                    Dim maMH As String = row.Cells("MaMH").Value.ToString()
                    Dim maHK As String = row.Cells("MaHK").Value.ToString()
                    Dim tenSinhVien As String = row.Cells("TenSinhVien").Value.ToString()
                    Dim tenMonHoc As String = row.Cells("TenMH").Value.ToString()

                    MessageBox.Show($"Đang mở form sửa điểm: {tenSinhVien} - {tenMonHoc} - {maHK}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Dim formDiem As New DiemForm(maSV, maMH, maHK)
                    If formDiem.ShowDialog() = DialogResult.OK Then
                        LoadData()
                        MessageBox.Show("Đã cập nhật điểm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                Else
                    MessageBox.Show("Vui lòng chọn một bản ghi điểm để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi khi sửa điểm: " & ex.Message & vbCrLf & "Stack Trace: " & ex.StackTrace, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnXoaDiem_Click(sender As Object, e As EventArgs)
            If dgvDiem.SelectedRows.Count > 0 Then
                Dim row As DataGridViewRow = dgvDiem.SelectedRows(0)
                Dim maSV As String = row.Cells("MaSV").Value.ToString()
                Dim maMH As String = row.Cells("MaMH").Value.ToString()
                Dim maHK As String = row.Cells("MaHK").Value.ToString()

                Dim result As DialogResult = MessageBox.Show($"Bạn có chắc chắn muốn xóa điểm của sinh viên {row.Cells("TenSinhVien").Value}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If result = DialogResult.Yes Then
                    If DatabaseHelper.DeleteDiem(maSV, maMH, maHK) Then
                        MessageBox.Show("Xóa điểm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        LoadData()
                    Else
                        MessageBox.Show("Lỗi khi xóa điểm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End If
            Else
                MessageBox.Show("Vui lòng chọn một bản ghi điểm để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub BtnNhapDiemTheoMonHoc_Click(sender As Object, e As EventArgs)
            Try
                MessageBox.Show("Đang mở form nhập điểm theo môn học...", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Dim formDiemTheoMonHoc As New DiemTheoMonHocForm()
                If formDiemTheoMonHoc.ShowDialog() = DialogResult.OK Then
                    LoadData()
                    MessageBox.Show("Đã nhập điểm theo môn học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi khi mở form nhập điểm theo môn học: " & ex.Message & vbCrLf & "Stack Trace: " & ex.StackTrace, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub



        ' Event handlers cho Môn học
        Private Sub BtnThemMonHoc_Click(sender As Object, e As EventArgs)
            Try
                MessageBox.Show("Đang mở form thêm môn học mới...", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Dim formMonHoc As New MonHocForm()
                If formMonHoc.ShowDialog() = DialogResult.OK Then
                    LoadData()
                    MessageBox.Show("Đã thêm môn học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi khi mở form thêm môn học: " & ex.Message & vbCrLf & "Stack Trace: " & ex.StackTrace, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnSuaMonHoc_Click(sender As Object, e As EventArgs)
            Try
                If dgvMonHoc.SelectedRows.Count > 0 Then
                    Dim row As DataGridViewRow = dgvMonHoc.SelectedRows(0)
                    Dim maMH As String = row.Cells("MaMH").Value.ToString()
                    Dim tenMH As String = row.Cells("TenMH").Value.ToString()

                    MessageBox.Show($"Đang mở form sửa môn học: {tenMH} (Mã: {maMH})", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Dim formMonHoc As New MonHocForm(maMH)
                    If formMonHoc.ShowDialog() = DialogResult.OK Then
                        LoadData()
                        MessageBox.Show("Đã cập nhật môn học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                Else
                    MessageBox.Show("Vui lòng chọn một môn học để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi khi sửa môn học: " & ex.Message & vbCrLf & "Stack Trace: " & ex.StackTrace, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnXoaMonHoc_Click(sender As Object, e As EventArgs)
            If dgvMonHoc.SelectedRows.Count > 0 Then
                Dim row As DataGridViewRow = dgvMonHoc.SelectedRows(0)
                Dim maMH As String = row.Cells("MaMH").Value.ToString()
                Dim tenMH As String = row.Cells("TenMH").Value.ToString()

                Dim result As DialogResult = MessageBox.Show($"Bạn có chắc chắn muốn xóa môn học {tenMH} (Mã: {maMH})?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If result = DialogResult.Yes Then
                    If DatabaseHelper.DeleteMonHoc(maMH) Then
                        MessageBox.Show("Xóa môn học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        LoadData()
                    Else
                        MessageBox.Show("Lỗi khi xóa môn học!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End If
            Else
                MessageBox.Show("Vui lòng chọn một môn học để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub

        ' Event handlers cho Đăng ký môn học
        Private Sub BtnThemDangKy_Click(sender As Object, e As EventArgs)
            Try
                MessageBox.Show("Đang mở form thêm đăng ký môn học mới...", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Dim formDangKy As New DangKyForm()
                If formDangKy.ShowDialog() = DialogResult.OK Then
                    LoadData()
                    MessageBox.Show("Đã thêm đăng ký môn học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi khi mở form thêm đăng ký môn học: " & ex.Message & vbCrLf & "Stack Trace: " & ex.StackTrace, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnSuaDangKy_Click(sender As Object, e As EventArgs)
            Try
                If dgvDangKy.SelectedRows.Count > 0 Then
                    Dim row As DataGridViewRow = dgvDangKy.SelectedRows(0)
                    Dim maSV As String = row.Cells("MaSV").Value.ToString()
                    Dim maMH As String = row.Cells("MaMH").Value.ToString()
                    Dim tenSinhVien As String = row.Cells("TenSinhVien").Value.ToString()
                    Dim tenMonHoc As String = row.Cells("TenMH").Value.ToString()

                    Dim maHK As String = row.Cells("MaHK").Value.ToString()
                    MessageBox.Show($"Đang mở form sửa đăng ký: {tenSinhVien} - {tenMonHoc}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Dim formDangKy As New DangKyForm(maSV, maMH, maHK)
                    If formDangKy.ShowDialog() = DialogResult.OK Then
                        LoadData()
                        MessageBox.Show("Đã cập nhật đăng ký môn học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                Else
                    MessageBox.Show("Vui lòng chọn một bản ghi đăng ký để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi khi sửa đăng ký môn học: " & ex.Message & vbCrLf & "Stack Trace: " & ex.StackTrace, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnXoaDangKy_Click(sender As Object, e As EventArgs)
            If dgvDangKy.SelectedRows.Count > 0 Then
                Dim row As DataGridViewRow = dgvDangKy.SelectedRows(0)
                Dim maSV As String = row.Cells("MaSV").Value.ToString()
                Dim maMH As String = row.Cells("MaMH").Value.ToString()
                Dim maHK As String = row.Cells("MaHK").Value.ToString()

                Dim result As DialogResult = MessageBox.Show($"Bạn có chắc chắn muốn xóa đăng ký của sinh viên {row.Cells("TenSinhVien").Value}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If result = DialogResult.Yes Then
                    If DatabaseHelper.DeleteDangKy(maSV, maMH, maHK) Then
                        MessageBox.Show("Xóa đăng ký thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        LoadData()
                    Else
                        MessageBox.Show("Lỗi khi xóa đăng ký!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End If
            Else
                MessageBox.Show("Vui lòng chọn một bản ghi đăng ký để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub BtnTestConnection_Click(sender As Object, e As EventArgs)
            Try
                Dim result As String = DatabaseHelper.TestConnection()
                MessageBox.Show(result, "Kết quả kiểm tra kết nối", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Lỗi khi kiểm tra kết nối: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnTestDangKy_Click(sender As Object, e As EventArgs)
            Try
                Dim result As String = DatabaseHelper.TestDangKyData()
                MessageBox.Show(result, "Kết quả kiểm tra dữ liệu đăng ký", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Lỗi khi kiểm tra dữ liệu đăng ký: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnExportExcelSV_Click(sender As Object, e As EventArgs)
            Try
                ' Gọi hàm xuất Excel cho dgvSinhVien
                ExportDataGridViewToExcel(dgvSinhVien, "DanhSachSinhVien.xlsx")
            Catch ex As Exception
                MessageBox.Show("Lỗi khi xuất Excel: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnExportExcelDiem_Click(sender As Object, e As EventArgs)
            Try
                ExportDataGridViewToExcel(dgvDiem, "DanhSachDiem.xlsx")
            Catch ex As Exception
                MessageBox.Show("Lỗi khi xuất Excel: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub ExportDataGridViewToExcel(dgv As DataGridView, fileName As String)
            Try
                Using wb As New XLWorkbook()
                    Dim ws = wb.Worksheets.Add("Sheet1")
                    
                    ' Header
                    For col = 0 To dgv.Columns.Count - 1
                        ws.Cell(1, col + 1).Value = dgv.Columns(col).HeaderText.ToString()
                    Next
                    
                    ' Data
                    For row = 0 To dgv.Rows.Count - 1
                        For col = 0 To dgv.Columns.Count - 1
                            Dim cellValue As Object = dgv.Rows(row).Cells(col).Value
                            If cellValue IsNot Nothing Then
                                ws.Cell(row + 2, col + 1).Value = cellValue.ToString()
                            Else
                                ws.Cell(row + 2, col + 1).Value = ""
                            End If
                        Next
                    Next
                    
                    ' Auto-fit columns
                    ws.Columns().AdjustToContents()
                    
                    wb.SaveAs(fileName)
                End Using
                MessageBox.Show($"Đã xuất file Excel thành công: {fileName}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Lỗi khi xuất Excel: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub
    End Class
End Namespace 