Imports System.Windows.Forms
Imports System.Drawing

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class SinhVienFormDesign
        Inherits System.Windows.Forms.Form

        <System.Diagnostics.DebuggerNonUserCode()> _
        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            Try
                If disposing AndAlso components IsNot Nothing Then
                    components.Dispose()
                End If
            Finally
                MyBase.Dispose(disposing)
            End Try
        End Sub

        Private components As System.ComponentModel.IContainer

        <System.Diagnostics.DebuggerStepThrough()> _
        Private Sub InitializeComponent()
            Me.lblMaSV = New System.Windows.Forms.Label()
            Me.txtMaSV = New System.Windows.Forms.TextBox()
            Me.lblHoTen = New System.Windows.Forms.Label()
            Me.txtHoTen = New System.Windows.Forms.TextBox()
            Me.lblNgaySinh = New System.Windows.Forms.Label()
            Me.dtpNgaySinh = New System.Windows.Forms.DateTimePicker()
            Me.lblNgayNhapHoc = New System.Windows.Forms.Label()
            Me.dtpNgayNhapHoc = New System.Windows.Forms.DateTimePicker()
            Me.lblGioiTinh = New System.Windows.Forms.Label()
            Me.cboGioiTinh = New System.Windows.Forms.ComboBox()
            Me.lblDiaChi = New System.Windows.Forms.Label()
            Me.txtDiaChi = New System.Windows.Forms.TextBox()
            Me.lblDienThoai = New System.Windows.Forms.Label()
            Me.txtDienThoai = New System.Windows.Forms.TextBox()
            Me.lblEmail = New System.Windows.Forms.Label()
            Me.txtEmail = New System.Windows.Forms.TextBox()
            Me.lblLop = New System.Windows.Forms.Label()
            Me.cboLop = New System.Windows.Forms.ComboBox()
            Me.lblTrangThai = New System.Windows.Forms.Label()
            Me.cboTrangThai = New System.Windows.Forms.ComboBox()
            Me.btnLuu = New System.Windows.Forms.Button()
            Me.btnHuy = New System.Windows.Forms.Button()

            Me.SuspendLayout()

            Me.ClientSize = New System.Drawing.Size(520, 560)
            Me.StartPosition = FormStartPosition.CenterParent
            Me.Text = "Thiết kế - Sinh viên"
            Me.FormBorderStyle = FormBorderStyle.FixedDialog
            Me.MaximizeBox = False

            Me.lblMaSV.Text = "Mã SV"
            Me.lblMaSV.Location = New Point(20, 20)
            Me.txtMaSV.Location = New Point(140, 18)
            Me.txtMaSV.Size = New Size(250, 25)

            Me.lblHoTen.Text = "Họ tên"
            Me.lblHoTen.Location = New Point(20, 60)
            Me.txtHoTen.Location = New Point(140, 58)
            Me.txtHoTen.Size = New Size(250, 25)

            Me.lblNgaySinh.Text = "Ngày sinh"
            Me.lblNgaySinh.Location = New Point(20, 100)
            Me.dtpNgaySinh.Location = New Point(140, 98)
            Me.dtpNgaySinh.Format = DateTimePickerFormat.[Short]

            Me.lblNgayNhapHoc.Text = "Ngày nhập học"
            Me.lblNgayNhapHoc.Location = New Point(20, 140)
            Me.dtpNgayNhapHoc.Location = New Point(140, 138)
            Me.dtpNgayNhapHoc.Format = DateTimePickerFormat.[Short]

            Me.lblGioiTinh.Text = "Giới tính"
            Me.lblGioiTinh.Location = New Point(20, 180)
            Me.cboGioiTinh.Location = New Point(140, 178)
            Me.cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList
            Me.cboGioiTinh.Items.AddRange(New Object() {"Nam", "Nữ"})

            Me.lblDiaChi.Text = "Địa chỉ"
            Me.lblDiaChi.Location = New Point(20, 220)
            Me.txtDiaChi.Location = New Point(140, 218)
            Me.txtDiaChi.Size = New Size(250, 25)

            Me.lblDienThoai.Text = "Điện thoại"
            Me.lblDienThoai.Location = New Point(20, 260)
            Me.txtDienThoai.Location = New Point(140, 258)
            Me.txtDienThoai.Size = New Size(250, 25)

            Me.lblEmail.Text = "Email"
            Me.lblEmail.Location = New Point(20, 300)
            Me.txtEmail.Location = New Point(140, 298)
            Me.txtEmail.Size = New Size(250, 25)

            Me.lblLop.Text = "Lớp"
            Me.lblLop.Location = New Point(20, 340)
            Me.cboLop.Location = New Point(140, 338)
            Me.cboLop.Size = New Size(250, 25)
            Me.cboLop.DropDownStyle = ComboBoxStyle.DropDownList

            Me.lblTrangThai.Text = "Trạng thái"
            Me.lblTrangThai.Location = New Point(20, 380)
            Me.cboTrangThai.Location = New Point(140, 378)
            Me.cboTrangThai.Size = New Size(250, 25)
            Me.cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList
            Me.cboTrangThai.Items.AddRange(New Object() {"Đang học", "Tạm nghỉ", "Đã tốt nghiệp", "Bị đình chỉ"})

            Me.btnLuu.Text = "Lưu"
            Me.btnLuu.Location = New Point(140, 430)
            Me.btnHuy.Text = "Hủy"
            Me.btnHuy.Location = New Point(220, 430)

            Me.Controls.AddRange(New Control() {
                Me.lblMaSV, Me.txtMaSV,
                Me.lblHoTen, Me.txtHoTen,
                Me.lblNgaySinh, Me.dtpNgaySinh,
                Me.lblNgayNhapHoc, Me.dtpNgayNhapHoc,
                Me.lblGioiTinh, Me.cboGioiTinh,
                Me.lblDiaChi, Me.txtDiaChi,
                Me.lblDienThoai, Me.txtDienThoai,
                Me.lblEmail, Me.txtEmail,
                Me.lblLop, Me.cboLop,
                Me.lblTrangThai, Me.cboTrangThai,
                Me.btnLuu, Me.btnHuy
            })

            Me.ResumeLayout(False)
        End Sub

        Friend WithEvents lblMaSV As Label
        Friend WithEvents txtMaSV As TextBox
        Friend WithEvents lblHoTen As Label
        Friend WithEvents txtHoTen As TextBox
        Friend WithEvents lblNgaySinh As Label
        Friend WithEvents dtpNgaySinh As DateTimePicker
        Friend WithEvents lblNgayNhapHoc As Label
        Friend WithEvents dtpNgayNhapHoc As DateTimePicker
        Friend WithEvents lblGioiTinh As Label
        Friend WithEvents cboGioiTinh As ComboBox
        Friend WithEvents lblDiaChi As Label
        Friend WithEvents txtDiaChi As TextBox
        Friend WithEvents lblDienThoai As Label
        Friend WithEvents txtDienThoai As TextBox
        Friend WithEvents lblEmail As Label
        Friend WithEvents txtEmail As TextBox
        Friend WithEvents lblLop As Label
        Friend WithEvents cboLop As ComboBox
        Friend WithEvents lblTrangThai As Label
        Friend WithEvents cboTrangThai As ComboBox
        Friend WithEvents btnLuu As Button
        Friend WithEvents btnHuy As Button

    End Class
End Namespace



