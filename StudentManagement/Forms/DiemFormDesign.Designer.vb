Imports System.Windows.Forms
Imports System.Drawing

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class DiemFormDesign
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
            Me.lblDiemCC = New System.Windows.Forms.Label()
            Me.numDiemCC = New System.Windows.Forms.NumericUpDown()
            Me.lblDiemGK = New System.Windows.Forms.Label()
            Me.numDiemGK = New System.Windows.Forms.NumericUpDown()
            Me.lblDiemCK = New System.Windows.Forms.Label()
            Me.numDiemCK = New System.Windows.Forms.NumericUpDown()
            Me.lblDiemTB = New System.Windows.Forms.Label()
            Me.numDiemTB = New System.Windows.Forms.NumericUpDown()
            Me.lblGhiChu = New System.Windows.Forms.Label()
            Me.txtGhiChu = New System.Windows.Forms.TextBox()
            Me.btnLuu = New System.Windows.Forms.Button()
            Me.btnHuy = New System.Windows.Forms.Button()

            CType(Me.numDiemCC, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.numDiemGK, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.numDiemCK, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.numDiemTB, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()

            Me.ClientSize = New System.Drawing.Size(480, 500)
            Me.StartPosition = FormStartPosition.CenterParent
            Me.Text = "Thiết kế - Nhập/Sửa điểm"
            Me.FormBorderStyle = FormBorderStyle.FixedDialog
            Me.MaximizeBox = False

            ' Labels & Inputs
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

            Me.lblDiemCC.Text = "Chuyên cần"
            Me.lblDiemCC.Location = New Point(20, 140)
            Me.numDiemCC.Location = New Point(140, 138)
            Me.numDiemCC.Maximum = 10
            Me.numDiemCC.DecimalPlaces = 2

            Me.lblDiemGK.Text = "Giữa kỳ"
            Me.lblDiemGK.Location = New Point(20, 180)
            Me.numDiemGK.Location = New Point(140, 178)
            Me.numDiemGK.Maximum = 10
            Me.numDiemGK.DecimalPlaces = 2

            Me.lblDiemCK.Text = "Cuối kỳ"
            Me.lblDiemCK.Location = New Point(20, 220)
            Me.numDiemCK.Location = New Point(140, 218)
            Me.numDiemCK.Maximum = 10
            Me.numDiemCK.DecimalPlaces = 2

            Me.lblDiemTB.Text = "Điểm TB"
            Me.lblDiemTB.Location = New Point(20, 260)
            Me.numDiemTB.Location = New Point(140, 258)
            Me.numDiemTB.Maximum = 10
            Me.numDiemTB.DecimalPlaces = 2
            Me.numDiemTB.ReadOnly = True

            Me.lblGhiChu.Text = "Ghi chú"
            Me.lblGhiChu.Location = New Point(20, 300)
            Me.txtGhiChu.Location = New Point(140, 298)
            Me.txtGhiChu.Size = New Size(250, 25)

            Me.btnLuu.Text = "Lưu"
            Me.btnLuu.Location = New Point(140, 350)
            Me.btnHuy.Text = "Hủy"
            Me.btnHuy.Location = New Point(230, 350)

            ' Add controls
            Me.Controls.AddRange(New Control() {
                Me.lblSinhVien, Me.cboSinhVien,
                Me.lblMonHoc, Me.cboMonHoc,
                Me.lblHocKy, Me.cboHocKy,
                Me.lblDiemCC, Me.numDiemCC,
                Me.lblDiemGK, Me.numDiemGK,
                Me.lblDiemCK, Me.numDiemCK,
                Me.lblDiemTB, Me.numDiemTB,
                Me.lblGhiChu, Me.txtGhiChu,
                Me.btnLuu, Me.btnHuy
            })

            CType(Me.numDiemCC, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.numDiemGK, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.numDiemCK, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.numDiemTB, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
        End Sub

        Friend WithEvents lblSinhVien As Label
        Friend WithEvents cboSinhVien As ComboBox
        Friend WithEvents lblMonHoc As Label
        Friend WithEvents cboMonHoc As ComboBox
        Friend WithEvents lblHocKy As Label
        Friend WithEvents cboHocKy As ComboBox
        Friend WithEvents lblDiemCC As Label
        Friend WithEvents numDiemCC As NumericUpDown
        Friend WithEvents lblDiemGK As Label
        Friend WithEvents numDiemGK As NumericUpDown
        Friend WithEvents lblDiemCK As Label
        Friend WithEvents numDiemCK As NumericUpDown
        Friend WithEvents lblDiemTB As Label
        Friend WithEvents numDiemTB As NumericUpDown
        Friend WithEvents lblGhiChu As Label
        Friend WithEvents txtGhiChu As TextBox
        Friend WithEvents btnLuu As Button
        Friend WithEvents btnHuy As Button

    End Class
End Namespace



