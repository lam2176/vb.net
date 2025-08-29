Imports System.Windows.Forms
Imports System.Drawing

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class DangKyFormDesign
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
            Me.lblSinhVien = New System.Windows.Forms.Label()
            Me.cboSinhVien = New System.Windows.Forms.ComboBox()
            Me.lblMonHoc = New System.Windows.Forms.Label()
            Me.cboMonHoc = New System.Windows.Forms.ComboBox()
            Me.lblHocKy = New System.Windows.Forms.Label()
            Me.cboHocKy = New System.Windows.Forms.ComboBox()
            Me.lblNgayDK = New System.Windows.Forms.Label()
            Me.dtpNgayDK = New System.Windows.Forms.DateTimePicker()
            Me.lblTrangThai = New System.Windows.Forms.Label()
            Me.cboTrangThai = New System.Windows.Forms.ComboBox()
            Me.btnLuu = New System.Windows.Forms.Button()
            Me.btnHuy = New System.Windows.Forms.Button()

            Me.SuspendLayout()

            Me.ClientSize = New System.Drawing.Size(460, 380)
            Me.StartPosition = FormStartPosition.CenterParent
            Me.Text = "Thiết kế - Đăng ký môn học"
            Me.FormBorderStyle = FormBorderStyle.FixedDialog
            Me.MaximizeBox = False

            Me.lblSinhVien.Text = "Sinh viên"
            Me.lblSinhVien.Location = New Point(20, 20)
            Me.cboSinhVien.Location = New Point(140, 18)
            Me.cboSinhVien.Size = New Size(250, 25)

            Me.lblMonHoc.Text = "Môn học"
            Me.lblMonHoc.Location = New Point(20, 60)
            Me.cboMonHoc.Location = New Point(140, 58)
            Me.cboMonHoc.Size = New Size(250, 25)

            Me.lblHocKy.Text = "Học kỳ"
            Me.lblHocKy.Location = New Point(20, 100)
            Me.cboHocKy.Location = New Point(140, 98)
            Me.cboHocKy.Size = New Size(250, 25)

            Me.lblNgayDK.Text = "Ngày đăng ký"
            Me.lblNgayDK.Location = New Point(20, 140)
            Me.dtpNgayDK.Location = New Point(140, 138)
            Me.dtpNgayDK.Format = DateTimePickerFormat.Short

            Me.lblTrangThai.Text = "Trạng thái"
            Me.lblTrangThai.Location = New Point(20, 180)
            Me.cboTrangThai.Location = New Point(140, 178)
            Me.cboTrangThai.Size = New Size(250, 25)
            Me.cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList

            Me.btnLuu.Text = "Lưu"
            Me.btnLuu.Location = New Point(140, 230)
            Me.btnHuy.Text = "Hủy"
            Me.btnHuy.Location = New Point(220, 230)

            Me.Controls.AddRange(New Control() {
                Me.lblSinhVien, Me.cboSinhVien,
                Me.lblMonHoc, Me.cboMonHoc,
                Me.lblHocKy, Me.cboHocKy,
                Me.lblNgayDK, Me.dtpNgayDK,
                Me.lblTrangThai, Me.cboTrangThai,
                Me.btnLuu, Me.btnHuy
            })

            Me.ResumeLayout(False)
        End Sub

        Friend WithEvents lblSinhVien As Label
        Friend WithEvents cboSinhVien As ComboBox
        Friend WithEvents lblMonHoc As Label
        Friend WithEvents cboMonHoc As ComboBox
        Friend WithEvents lblHocKy As Label
        Friend WithEvents cboHocKy As ComboBox
        Friend WithEvents lblNgayDK As Label
        Friend WithEvents dtpNgayDK As DateTimePicker
        Friend WithEvents lblTrangThai As Label
        Friend WithEvents cboTrangThai As ComboBox
        Friend WithEvents btnLuu As Button
        Friend WithEvents btnHuy As Button

    End Class
End Namespace



