Imports System.Windows.Forms
Imports System.Drawing
Imports System.Data
Imports Microsoft.Data.SqlClient
Imports StudentManagement.Data
Imports StudentManagement.Models

Namespace Forms
    Public Class SinhVienForm
        Inherits Form

        Private isEditMode As Boolean = False
        Private currentMaSV As String = ""

        ' Controls
        Private txtMaSV As TextBox
        Private txtHoTen As TextBox
        Private dtpNgaySinh As DateTimePicker
        Private cboGioiTinh As ComboBox
        Private txtDiaChi As TextBox
        Private txtDienThoai As TextBox
        Private txtEmail As TextBox
        Private cboLop As ComboBox
        Private cboTrangThai As ComboBox
        Private btnLuu As Button
        Private btnHuy As Button
        Private dtpNgayNhapHoc As DateTimePicker ' Thêm control ngày nhập học

        Public Sub New()
            InitializeComponent()
            LoadLopData()
        End Sub

        Public Sub New(maSV As String)
            Me.New()
            ' Chuyển sang chế độ sửa sau khi form đã khởi tạo
            isEditMode = True
            currentMaSV = maSV
            ' Cập nhật lại tiêu đề và trạng thái control theo chế độ sửa
            Me.Text = "Sửa thông tin sinh viên"
            If txtMaSV IsNot Nothing Then
                txtMaSV.Enabled = False
            End If
            ' Nạp dữ liệu sinh viên cần sửa
            LoadSinhVienData(maSV)
        End Sub

        Private Sub InitializeComponent()
            ' Thiết lập form
            Me.Text = If(isEditMode, "Sửa thông tin sinh viên", "Thêm sinh viên mới")
            Me.Size = New Size(500, 520)
            Me.StartPosition = FormStartPosition.CenterParent
            Me.FormBorderStyle = FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False

            ' Tạo panel chính
            Dim mainPanel As Panel = New Panel()
            mainPanel.Dock = DockStyle.Fill
            mainPanel.Padding = New Padding(20)

            ' Tạo các controls
            CreateControls()

            ' Tạo panel buttons
            Dim buttonPanel As Panel = New Panel()
            buttonPanel.Dock = DockStyle.Bottom
            buttonPanel.Height = 60
            buttonPanel.BackColor = Color.LightGray

            btnLuu = New Button()
            btnLuu.Location = New Point(200, 15)
            btnLuu.Size = New Size(80, 30)
            btnLuu.Text = "Lưu"
            btnLuu.BackColor = Color.LightGreen
            AddHandler btnLuu.Click, AddressOf BtnLuu_Click

            btnHuy = New Button()
            btnHuy.Location = New Point(290, 15)
            btnHuy.Size = New Size(80, 30)
            btnHuy.Text = "Hủy"
            btnHuy.BackColor = Color.LightCoral
            AddHandler btnHuy.Click, AddressOf BtnHuy_Click

            buttonPanel.Controls.Add(btnLuu)
            buttonPanel.Controls.Add(btnHuy)

            ' Thêm controls vào form
            Me.Controls.Add(mainPanel)
            Me.Controls.Add(buttonPanel)
        End Sub

        Private Sub CreateControls()
            ' Mã sinh viên
            Dim lblMaSV As Label = New Label()
            lblMaSV.Location = New Point(20, 20)
            lblMaSV.Size = New Size(100, 20)
            lblMaSV.Text = "Mã sinh viên:"
            lblMaSV.Font = New Font("Arial", 10, FontStyle.Bold)

            txtMaSV = New TextBox()
            txtMaSV.Location = New Point(130, 20)
            txtMaSV.Size = New Size(200, 25)
            txtMaSV.Enabled = Not isEditMode

            ' Họ tên
            Dim lblHoTen As Label = New Label()
            lblHoTen.Location = New Point(20, 60)
            lblHoTen.Size = New Size(100, 20)
            lblHoTen.Text = "Họ tên:"
            lblHoTen.Font = New Font("Arial", 10, FontStyle.Bold)

            txtHoTen = New TextBox()
            txtHoTen.Location = New Point(130, 60)
            txtHoTen.Size = New Size(200, 25)

            ' Ngày sinh
            Dim lblNgaySinh As Label = New Label()
            lblNgaySinh.Location = New Point(20, 100)
            lblNgaySinh.Size = New Size(100, 20)
            lblNgaySinh.Text = "Ngày sinh:"
            lblNgaySinh.Font = New Font("Arial", 10, FontStyle.Bold)

            dtpNgaySinh = New DateTimePicker()
            dtpNgaySinh.Location = New Point(130, 100)
            dtpNgaySinh.Size = New Size(200, 25)
            dtpNgaySinh.Format = DateTimePickerFormat.Short

            ' Ngày nhập học (đặt ngay sau ngày sinh)
            Dim lblNgayNhapHoc As Label = New Label()
            lblNgayNhapHoc.Location = New Point(20, 140)
            lblNgayNhapHoc.Size = New Size(100, 20)
            lblNgayNhapHoc.Text = "Ngày nhập học:"
            lblNgayNhapHoc.Font = New Font("Arial", 10, FontStyle.Bold)

            dtpNgayNhapHoc = New DateTimePicker()
            dtpNgayNhapHoc.Location = New Point(130, 140)
            dtpNgayNhapHoc.Size = New Size(200, 25)
            dtpNgayNhapHoc.Format = DateTimePickerFormat.Short
            dtpNgayNhapHoc.Value = DateTime.Now

            ' Giới tính
            Dim lblGioiTinh As Label = New Label()
            lblGioiTinh.Location = New Point(20, 180)
            lblGioiTinh.Size = New Size(100, 20)
            lblGioiTinh.Text = "Giới tính:"
            lblGioiTinh.Font = New Font("Arial", 10, FontStyle.Bold)

            cboGioiTinh = New ComboBox()
            cboGioiTinh.Location = New Point(130, 180)
            cboGioiTinh.Size = New Size(200, 25)
            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList
            cboGioiTinh.Items.AddRange({"Nam", "Nữ"})

            ' Địa chỉ
            Dim lblDiaChi As Label = New Label()
            lblDiaChi.Location = New Point(20, 220)
            lblDiaChi.Size = New Size(100, 20)
            lblDiaChi.Text = "Địa chỉ:"
            lblDiaChi.Font = New Font("Arial", 10, FontStyle.Bold)

            txtDiaChi = New TextBox()
            txtDiaChi.Location = New Point(130, 220)
            txtDiaChi.Size = New Size(200, 25)

            ' Điện thoại
            Dim lblDienThoai As Label = New Label()
            lblDienThoai.Location = New Point(20, 260)
            lblDienThoai.Size = New Size(100, 20)
            lblDienThoai.Text = "Điện thoại:"
            lblDienThoai.Font = New Font("Arial", 10, FontStyle.Bold)

            txtDienThoai = New TextBox()
            txtDienThoai.Location = New Point(130, 260)
            txtDienThoai.Size = New Size(200, 25)

            ' Email
            Dim lblEmail As Label = New Label()
            lblEmail.Location = New Point(20, 300)
            lblEmail.Size = New Size(100, 20)
            lblEmail.Text = "Email:"
            lblEmail.Font = New Font("Arial", 10, FontStyle.Bold)

            txtEmail = New TextBox()
            txtEmail.Location = New Point(130, 300)
            txtEmail.Size = New Size(200, 25)

            ' Lớp
            Dim lblLop As Label = New Label()
            lblLop.Location = New Point(20, 340)
            lblLop.Size = New Size(100, 20)
            lblLop.Text = "Lớp:"
            lblLop.Font = New Font("Arial", 10, FontStyle.Bold)

            cboLop = New ComboBox()
            cboLop.Location = New Point(130, 340)
            cboLop.Size = New Size(200, 25)
            cboLop.DropDownStyle = ComboBoxStyle.DropDownList

            ' Trạng thái
            Dim lblTrangThai As Label = New Label()
            lblTrangThai.Location = New Point(20, 380)
            lblTrangThai.Size = New Size(100, 20)
            lblTrangThai.Text = "Trạng thái:"
            lblTrangThai.Font = New Font("Arial", 10, FontStyle.Bold)

            cboTrangThai = New ComboBox()
            cboTrangThai.Location = New Point(130, 380)
            cboTrangThai.Size = New Size(200, 25)
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList
            cboTrangThai.Items.AddRange({"Đang học", "Tạm nghỉ", "Đã tốt nghiệp", "Bị đình chỉ"})

            ' Thêm controls vào panel
            If Me.Controls.Count > 0 Then
                Dim mainPanel As Panel = CType(Me.Controls(0), Panel)
                mainPanel.Controls.AddRange({lblMaSV, txtMaSV, lblHoTen, txtHoTen, lblNgaySinh, dtpNgaySinh,
                                           lblNgayNhapHoc, dtpNgayNhapHoc, lblGioiTinh, cboGioiTinh, lblDiaChi, txtDiaChi, lblDienThoai, txtDienThoai,
                                           lblEmail, txtEmail, lblLop, cboLop, lblTrangThai, cboTrangThai})
            Else
                Me.Controls.AddRange({lblMaSV, txtMaSV, lblHoTen, txtHoTen, lblNgaySinh, dtpNgaySinh,
                                  lblNgayNhapHoc, dtpNgayNhapHoc, lblGioiTinh, cboGioiTinh, lblDiaChi, txtDiaChi, lblDienThoai, txtDienThoai,
                                  lblEmail, txtEmail, lblLop, cboLop, lblTrangThai, cboTrangThai})
            End If
        End Sub

        Private Sub LoadLopData()
            Try
                Dim sql As String = "SELECT MaLop, TenLop FROM Lop ORDER BY TenLop"
                Dim dt As DataTable = DatabaseHelper.ExecuteQuery(sql)
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    cboLop.DataSource = dt
                    cboLop.DisplayMember = "TenLop"
                    cboLop.ValueMember = "MaLop"
                Else
                    MessageBox.Show("Không có dữ liệu lớp nào trong cơ sở dữ liệu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi khi tải dữ liệu lớp: " & ex.Message & vbCrLf & "Stack Trace: " & ex.StackTrace, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub LoadSinhVienData(maSV As String)
            Try
                Dim dt As DataTable = DatabaseHelper.GetSinhVienByMaSV(maSV)

                If dt.Rows.Count > 0 Then
                    Dim row As DataRow = dt.Rows(0)
                    txtMaSV.Text = row("MaSV").ToString()
                    txtHoTen.Text = row("HoTen").ToString()
                    If Not IsDBNull(row("NgaySinh")) Then
                        dtpNgaySinh.Value = Convert.ToDateTime(row("NgaySinh"))
                    End If
                    cboGioiTinh.Text = If(IsDBNull(row("GioiTinh")), "", row("GioiTinh").ToString())
                    txtDiaChi.Text = If(IsDBNull(row("DiaChi")), "", row("DiaChi").ToString())
                    txtDienThoai.Text = If(IsDBNull(row("DienThoai")), "", row("DienThoai").ToString())
                    txtEmail.Text = If(IsDBNull(row("Email")), "", row("Email").ToString())

                    ' Đảm bảo combo box đã được load trước khi set giá trị
                    If cboLop.Items.Count > 0 Then
                        cboLop.SelectedValue = row("MaLop").ToString()
                    End If

                    cboTrangThai.Text = If(IsDBNull(row("TrangThai")), "Đang học", row("TrangThai").ToString())

                    If Not IsDBNull(row("NgayNhapHoc")) Then
                        dtpNgayNhapHoc.Value = Convert.ToDateTime(row("NgayNhapHoc"))
                    End If

                    ' Hiển thị thông báo
                    MessageBox.Show($"Đã tải dữ liệu sinh viên: {row("HoTen")} (Mã: {row("MaSV")})", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Không tìm thấy dữ liệu sinh viên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi khi tải dữ liệu sinh viên: " & ex.Message & vbCrLf & "Stack Trace: " & ex.StackTrace, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnLuu_Click(sender As Object, e As EventArgs)
            Try
                If ValidateInput() Then
                    Dim sinhVien As New SinhVien()
                    sinhVien.MaSV = txtMaSV.Text.Trim()
                    sinhVien.HoTen = txtHoTen.Text.Trim()
                    sinhVien.NgaySinh = dtpNgaySinh.Value
                    sinhVien.GioiTinh = cboGioiTinh.Text
                    sinhVien.DiaChi = txtDiaChi.Text.Trim()
                    sinhVien.DienThoai = txtDienThoai.Text.Trim()
                    sinhVien.Email = txtEmail.Text.Trim()
                    sinhVien.MaLop = cboLop.SelectedValue.ToString()
                    sinhVien.TrangThai = cboTrangThai.Text
                    sinhVien.NgayNhapHoc = dtpNgayNhapHoc.Value ' Gán ngày nhập học

                    Dim success As Boolean
                    If isEditMode Then
                        success = DatabaseHelper.UpdateSinhVien(sinhVien)
                        If success Then
                            MessageBox.Show("Cập nhật sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Me.DialogResult = DialogResult.OK
                            Me.Close()
                        Else
                            MessageBox.Show("Lỗi khi cập nhật dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    Else
                        success = DatabaseHelper.AddSinhVien(sinhVien)
                        If success Then
                            MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Me.DialogResult = DialogResult.OK
                            Me.Close()
                        Else
                            MessageBox.Show("Mã sinh viên đã tồn tại! Vui lòng chọn mã khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            txtMaSV.Focus()
                        End If
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi khi lưu dữ liệu: " & ex.Message & vbCrLf & "Stack Trace: " & ex.StackTrace, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnHuy_Click(sender As Object, e As EventArgs)
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
        End Sub

        Private Function ValidateInput() As Boolean
            If String.IsNullOrEmpty(txtMaSV.Text.Trim()) Then
                MessageBox.Show("Vui lòng nhập mã sinh viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtMaSV.Focus()
                Return False
            End If

            If String.IsNullOrEmpty(txtHoTen.Text.Trim()) Then
                MessageBox.Show("Vui lòng nhập họ tên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtHoTen.Focus()
                Return False
            End If

            If cboLop.SelectedValue Is Nothing Then
                MessageBox.Show("Vui lòng chọn lớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                cboLop.Focus()
                Return False
            End If

            If Not String.IsNullOrEmpty(txtEmail.Text.Trim()) Then
                Try
                    Dim email As New System.Net.Mail.MailAddress(txtEmail.Text.Trim())
                Catch ex As Exception
                    MessageBox.Show("Email không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    txtEmail.Focus()
                    Return False
                End Try
            End If

            Return True
        End Function
    End Class
End Namespace 