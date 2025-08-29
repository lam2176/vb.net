Imports System.Windows.Forms
Imports System.Drawing

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class DiemTheoMonHocFormDesign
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
            Me.lblMonHoc = New System.Windows.Forms.Label()
            Me.cboMonHoc = New System.Windows.Forms.ComboBox()
            Me.lblHocKy = New System.Windows.Forms.Label()
            Me.cboHocKy = New System.Windows.Forms.ComboBox()
            Me.dgvSinhVien = New System.Windows.Forms.DataGridView()
            Me.btnLuu = New System.Windows.Forms.Button()
            Me.btnHuy = New System.Windows.Forms.Button()
            Me.btnRefresh = New System.Windows.Forms.Button()

            CType(Me.dgvSinhVien, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()

            Me.ClientSize = New System.Drawing.Size(820, 620)
            Me.StartPosition = FormStartPosition.CenterParent
            Me.Text = "Thiết kế - Nhập điểm theo môn học"
            Me.FormBorderStyle = FormBorderStyle.FixedDialog
            Me.MaximizeBox = False

            Me.lblMonHoc.Text = "Môn học"
            Me.lblMonHoc.Location = New Point(20, 20)
            Me.cboMonHoc.Location = New Point(90, 18)
            Me.cboMonHoc.Size = New Size(220, 25)
            Me.cboMonHoc.DropDownStyle = ComboBoxStyle.DropDownList

            Me.lblHocKy.Text = "Học kỳ"
            Me.lblHocKy.Location = New Point(330, 20)
            Me.cboHocKy.Location = New Point(390, 18)
            Me.cboHocKy.Size = New Size(160, 25)
            Me.cboHocKy.DropDownStyle = ComboBoxStyle.DropDownList

            Me.dgvSinhVien.Location = New Point(20, 60)
            Me.dgvSinhVien.Size = New Size(780, 460)
            Me.dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            Me.dgvSinhVien.AllowUserToAddRows = False
            Me.dgvSinhVien.AllowUserToDeleteRows = False

            Me.btnLuu.Text = "Lưu"
            Me.btnLuu.Location = New Point(20, 540)
            Me.btnHuy.Text = "Hủy"
            Me.btnHuy.Location = New Point(100, 540)
            Me.btnRefresh.Text = "Làm mới"
            Me.btnRefresh.Location = New Point(180, 540)

            Me.Controls.AddRange(New Control() {
                Me.lblMonHoc, Me.cboMonHoc,
                Me.lblHocKy, Me.cboHocKy,
                Me.dgvSinhVien,
                Me.btnLuu, Me.btnHuy, Me.btnRefresh
            })

            CType(Me.dgvSinhVien, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
        End Sub

        Friend WithEvents lblMonHoc As Label
        Friend WithEvents cboMonHoc As ComboBox
        Friend WithEvents lblHocKy As Label
        Friend WithEvents cboHocKy As ComboBox
        Friend WithEvents dgvSinhVien As DataGridView
        Friend WithEvents btnLuu As Button
        Friend WithEvents btnHuy As Button
        Friend WithEvents btnRefresh As Button

    End Class
End Namespace



