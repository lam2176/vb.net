Imports System.Windows.Forms
Imports System.Drawing

Namespace Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class MainFormDesign
        Inherits System.Windows.Forms.Form

        'Form overrides dispose to clean up the component list.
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

        'Required by the Windows Form Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        <System.Diagnostics.DebuggerStepThrough()> _
        Private Sub InitializeComponent()
            Me.tabControl = New System.Windows.Forms.TabControl()
            Me.tabSinhVien = New System.Windows.Forms.TabPage()
            Me.panelSinhVienButtons = New System.Windows.Forms.Panel()
            Me.btnSV_Them = New System.Windows.Forms.Button()
            Me.btnSV_Sua = New System.Windows.Forms.Button()
            Me.btnSV_Xoa = New System.Windows.Forms.Button()
            Me.btnSV_Excel = New System.Windows.Forms.Button()
            Me.dgvSinhVien = New System.Windows.Forms.DataGridView()
            Me.tabMonHoc = New System.Windows.Forms.TabPage()
            Me.panelMonHocButtons = New System.Windows.Forms.Panel()
            Me.btnMH_Them = New System.Windows.Forms.Button()
            Me.btnMH_Sua = New System.Windows.Forms.Button()
            Me.btnMH_Xoa = New System.Windows.Forms.Button()
            Me.dgvMonHoc = New System.Windows.Forms.DataGridView()
            Me.tabDangKy = New System.Windows.Forms.TabPage()
            Me.panelDangKyButtons = New System.Windows.Forms.Panel()
            Me.btnDK_Them = New System.Windows.Forms.Button()
            Me.btnDK_Sua = New System.Windows.Forms.Button()
            Me.btnDK_Xoa = New System.Windows.Forms.Button()
            Me.dgvDangKy = New System.Windows.Forms.DataGridView()
            Me.tabDiem = New System.Windows.Forms.TabPage()
            Me.panelDiemButtons = New System.Windows.Forms.Panel()
            Me.btnDiem_Them = New System.Windows.Forms.Button()
            Me.btnDiem_Sua = New System.Windows.Forms.Button()
            Me.btnDiem_Xoa = New System.Windows.Forms.Button()
            Me.btnDiem_TheoMon = New System.Windows.Forms.Button()
            Me.btnDiem_Excel = New System.Windows.Forms.Button()
            Me.dgvDiem = New System.Windows.Forms.DataGridView()
            Me.tabTraCuu = New System.Windows.Forms.TabPage()
            Me.panelTraCuuSearch = New System.Windows.Forms.Panel()
            Me.txtTraCuu = New System.Windows.Forms.TextBox()
            Me.btnTraCuu = New System.Windows.Forms.Button()
            Me.splitTraCuu = New System.Windows.Forms.TableLayoutPanel()
            Me.lblThongTin = New System.Windows.Forms.Label()
            Me.dgvThongTin = New System.Windows.Forms.DataGridView()
            Me.lblDangKy = New System.Windows.Forms.Label()
            Me.dgvDangKySV = New System.Windows.Forms.DataGridView()
            Me.lblDiem = New System.Windows.Forms.Label()
            Me.dgvDiemSV = New System.Windows.Forms.DataGridView()
            Me.tabThongKe = New System.Windows.Forms.TabPage()
            Me.lblTK_TongSV = New System.Windows.Forms.Label()
            Me.lblTK_TongMH = New System.Windows.Forms.Label()
            Me.lblTK_TongLop = New System.Windows.Forms.Label()

            Me.tabControl.SuspendLayout()
            Me.tabSinhVien.SuspendLayout()
            Me.panelSinhVienButtons.SuspendLayout()
            CType(Me.dgvSinhVien, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabMonHoc.SuspendLayout()
            Me.panelMonHocButtons.SuspendLayout()
            CType(Me.dgvMonHoc, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabDangKy.SuspendLayout()
            Me.panelDangKyButtons.SuspendLayout()
            CType(Me.dgvDangKy, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabDiem.SuspendLayout()
            Me.panelDiemButtons.SuspendLayout()
            CType(Me.dgvDiem, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabTraCuu.SuspendLayout()
            Me.panelTraCuuSearch.SuspendLayout()
            Me.splitTraCuu.SuspendLayout()
            CType(Me.dgvThongTin, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dgvDangKySV, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dgvDiemSV, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabThongKe.SuspendLayout()
            Me.SuspendLayout()

            ' MainFormDesign
            Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.ClientSize = New System.Drawing.Size(1200, 800)
            Me.StartPosition = FormStartPosition.CenterScreen
            Me.Text = "Hệ thống Quản lý Sinh viên (Designer)"

            ' tabControl
            Me.tabControl.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabControl.Controls.Add(Me.tabSinhVien)
            Me.tabControl.Controls.Add(Me.tabMonHoc)
            Me.tabControl.Controls.Add(Me.tabDangKy)
            Me.tabControl.Controls.Add(Me.tabDiem)
            Me.tabControl.Controls.Add(Me.tabTraCuu)
            Me.tabControl.Controls.Add(Me.tabThongKe)

            ' tabSinhVien
            Me.tabSinhVien.Text = "Quản lý Sinh viên (UI)"
            Me.tabSinhVien.Controls.Add(Me.dgvSinhVien)
            Me.tabSinhVien.Controls.Add(Me.panelSinhVienButtons)

            ' panelSinhVienButtons
            Me.panelSinhVienButtons.Dock = DockStyle.Bottom
            Me.panelSinhVienButtons.Height = 60
            Me.panelSinhVienButtons.BackColor = Color.Gainsboro
            Me.panelSinhVienButtons.Controls.Add(Me.btnSV_Them)
            Me.panelSinhVienButtons.Controls.Add(Me.btnSV_Sua)
            Me.panelSinhVienButtons.Controls.Add(Me.btnSV_Xoa)
            Me.panelSinhVienButtons.Controls.Add(Me.btnSV_Excel)

            ' btnSV_Them
            Me.btnSV_Them.Text = "Thêm"
            Me.btnSV_Them.Size = New Size(90, 32)
            Me.btnSV_Them.Location = New Point(10, 14)
            Me.btnSV_Them.BackColor = Color.LightGreen

            ' btnSV_Sua
            Me.btnSV_Sua.Text = "Sửa"
            Me.btnSV_Sua.Size = New Size(90, 32)
            Me.btnSV_Sua.Location = New Point(110, 14)
            Me.btnSV_Sua.BackColor = Color.LightBlue

            ' btnSV_Xoa
            Me.btnSV_Xoa.Text = "Xóa"
            Me.btnSV_Xoa.Size = New Size(90, 32)
            Me.btnSV_Xoa.Location = New Point(210, 14)
            Me.btnSV_Xoa.BackColor = Color.LightCoral

            ' btnSV_Excel
            Me.btnSV_Excel.Text = "Xuất Excel"
            Me.btnSV_Excel.Size = New Size(110, 32)
            Me.btnSV_Excel.Location = New Point(310, 14)
            Me.btnSV_Excel.BackColor = Color.Gold

            ' dgvSinhVien
            Me.dgvSinhVien.Dock = DockStyle.Fill
            Me.dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            Me.dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            Me.dgvSinhVien.AllowUserToAddRows = False
            Me.dgvSinhVien.AllowUserToDeleteRows = False

            ' tabMonHoc
            Me.tabMonHoc.Text = "Quản lý Môn học (UI)"
            Me.tabMonHoc.Controls.Add(Me.dgvMonHoc)
            Me.tabMonHoc.Controls.Add(Me.panelMonHocButtons)

            ' panelMonHocButtons
            Me.panelMonHocButtons.Dock = DockStyle.Bottom
            Me.panelMonHocButtons.Height = 60
            Me.panelMonHocButtons.BackColor = Color.Gainsboro
            Me.panelMonHocButtons.Controls.Add(Me.btnMH_Them)
            Me.panelMonHocButtons.Controls.Add(Me.btnMH_Sua)
            Me.panelMonHocButtons.Controls.Add(Me.btnMH_Xoa)

            ' btnMH_Them
            Me.btnMH_Them.Text = "Thêm môn học"
            Me.btnMH_Them.Size = New Size(120, 32)
            Me.btnMH_Them.Location = New Point(10, 14)
            Me.btnMH_Them.BackColor = Color.LightGreen

            ' btnMH_Sua
            Me.btnMH_Sua.Text = "Sửa môn học"
            Me.btnMH_Sua.Size = New Size(120, 32)
            Me.btnMH_Sua.Location = New Point(140, 14)
            Me.btnMH_Sua.BackColor = Color.LightBlue

            ' btnMH_Xoa
            Me.btnMH_Xoa.Text = "Xóa môn học"
            Me.btnMH_Xoa.Size = New Size(120, 32)
            Me.btnMH_Xoa.Location = New Point(270, 14)
            Me.btnMH_Xoa.BackColor = Color.LightCoral

            ' dgvMonHoc
            Me.dgvMonHoc.Dock = DockStyle.Fill
            Me.dgvMonHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            Me.dgvMonHoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            Me.dgvMonHoc.AllowUserToAddRows = False
            Me.dgvMonHoc.AllowUserToDeleteRows = False

            ' tabDangKy
            Me.tabDangKy.Text = "Đăng ký Môn học (UI)"
            Me.tabDangKy.Controls.Add(Me.dgvDangKy)
            Me.tabDangKy.Controls.Add(Me.panelDangKyButtons)

            ' panelDangKyButtons
            Me.panelDangKyButtons.Dock = DockStyle.Bottom
            Me.panelDangKyButtons.Height = 60
            Me.panelDangKyButtons.BackColor = Color.Gainsboro
            Me.panelDangKyButtons.Controls.Add(Me.btnDK_Them)
            Me.panelDangKyButtons.Controls.Add(Me.btnDK_Sua)
            Me.panelDangKyButtons.Controls.Add(Me.btnDK_Xoa)

            ' btnDK_Them
            Me.btnDK_Them.Text = "Thêm đăng ký"
            Me.btnDK_Them.Size = New Size(120, 32)
            Me.btnDK_Them.Location = New Point(10, 14)
            Me.btnDK_Them.BackColor = Color.LightGreen

            ' btnDK_Sua
            Me.btnDK_Sua.Text = "Sửa đăng ký"
            Me.btnDK_Sua.Size = New Size(120, 32)
            Me.btnDK_Sua.Location = New Point(140, 14)
            Me.btnDK_Sua.BackColor = Color.LightBlue

            ' btnDK_Xoa
            Me.btnDK_Xoa.Text = "Xóa đăng ký"
            Me.btnDK_Xoa.Size = New Size(120, 32)
            Me.btnDK_Xoa.Location = New Point(270, 14)
            Me.btnDK_Xoa.BackColor = Color.LightCoral

            ' dgvDangKy
            Me.dgvDangKy.Dock = DockStyle.Fill
            Me.dgvDangKy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            Me.dgvDangKy.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            Me.dgvDangKy.AllowUserToAddRows = False
            Me.dgvDangKy.AllowUserToDeleteRows = False

            ' tabDiem
            Me.tabDiem.Text = "Quản lý Điểm (UI)"
            Me.tabDiem.Controls.Add(Me.dgvDiem)
            Me.tabDiem.Controls.Add(Me.panelDiemButtons)

            ' panelDiemButtons
            Me.panelDiemButtons.Dock = DockStyle.Bottom
            Me.panelDiemButtons.Height = 60
            Me.panelDiemButtons.BackColor = Color.Gainsboro
            Me.panelDiemButtons.Controls.Add(Me.btnDiem_Them)
            Me.panelDiemButtons.Controls.Add(Me.btnDiem_Sua)
            Me.panelDiemButtons.Controls.Add(Me.btnDiem_Xoa)
            Me.panelDiemButtons.Controls.Add(Me.btnDiem_TheoMon)
            Me.panelDiemButtons.Controls.Add(Me.btnDiem_Excel)

            ' btnDiem_Them
            Me.btnDiem_Them.Text = "Thêm điểm"
            Me.btnDiem_Them.Size = New Size(110, 32)
            Me.btnDiem_Them.Location = New Point(10, 14)
            Me.btnDiem_Them.BackColor = Color.LightGreen

            ' btnDiem_Sua
            Me.btnDiem_Sua.Text = "Sửa điểm"
            Me.btnDiem_Sua.Size = New Size(110, 32)
            Me.btnDiem_Sua.Location = New Point(130, 14)
            Me.btnDiem_Sua.BackColor = Color.LightBlue

            ' btnDiem_Xoa
            Me.btnDiem_Xoa.Text = "Xóa điểm"
            Me.btnDiem_Xoa.Size = New Size(110, 32)
            Me.btnDiem_Xoa.Location = New Point(250, 14)
            Me.btnDiem_Xoa.BackColor = Color.LightCoral

            ' btnDiem_TheoMon
            Me.btnDiem_TheoMon.Text = "Nhập theo môn"
            Me.btnDiem_TheoMon.Size = New Size(120, 32)
            Me.btnDiem_TheoMon.Location = New Point(370, 14)
            Me.btnDiem_TheoMon.BackColor = Color.Orange

            ' btnDiem_Excel
            Me.btnDiem_Excel.Text = "Xuất Excel"
            Me.btnDiem_Excel.Size = New Size(110, 32)
            Me.btnDiem_Excel.Location = New Point(500, 14)
            Me.btnDiem_Excel.BackColor = Color.Gold

            ' dgvDiem
            Me.dgvDiem.Dock = DockStyle.Fill
            Me.dgvDiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            Me.dgvDiem.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            Me.dgvDiem.AllowUserToAddRows = False
            Me.dgvDiem.AllowUserToDeleteRows = False

            ' tabTraCuu
            Me.tabTraCuu.Text = "Tra cứu sinh viên (UI)"
            Me.tabTraCuu.Controls.Add(Me.splitTraCuu)
            Me.tabTraCuu.Controls.Add(Me.panelTraCuuSearch)

            ' panelTraCuuSearch
            Me.panelTraCuuSearch.Dock = DockStyle.Top
            Me.panelTraCuuSearch.Height = 70
            Me.panelTraCuuSearch.BackColor = Color.LightSteelBlue
            Me.txtTraCuu.PlaceholderText = "Nhập tên hoặc mã sinh viên"
            Me.txtTraCuu.Location = New Point(12, 22)
            Me.txtTraCuu.Size = New Size(300, 25)
            Me.btnTraCuu.Text = "🔍 Tìm"
            Me.btnTraCuu.Location = New Point(320, 21)
            Me.btnTraCuu.Size = New Size(80, 28)
            Me.btnTraCuu.BackColor = Color.DarkBlue
            Me.btnTraCuu.ForeColor = Color.White
            Me.panelTraCuuSearch.Controls.Add(Me.txtTraCuu)
            Me.panelTraCuuSearch.Controls.Add(Me.btnTraCuu)

            ' splitTraCuu (3 hàng: thông tin, đăng ký, điểm)
            Me.splitTraCuu.Dock = DockStyle.Fill
            Me.splitTraCuu.ColumnCount = 1
            Me.splitTraCuu.RowCount = 6
            Me.splitTraCuu.RowStyles.Add(New RowStyle(SizeType.Absolute, 24))
            Me.splitTraCuu.RowStyles.Add(New RowStyle(SizeType.Percent, 33))
            Me.splitTraCuu.RowStyles.Add(New RowStyle(SizeType.Absolute, 24))
            Me.splitTraCuu.RowStyles.Add(New RowStyle(SizeType.Percent, 33))
            Me.splitTraCuu.RowStyles.Add(New RowStyle(SizeType.Absolute, 24))
            Me.splitTraCuu.RowStyles.Add(New RowStyle(SizeType.Percent, 34))

            Me.lblThongTin.Text = "📋 Thông tin sinh viên"
            Me.lblDangKy.Text = "📚 Danh sách đăng ký"
            Me.lblDiem.Text = "📊 Bảng điểm"

            Me.dgvThongTin.Dock = DockStyle.Fill
            Me.dgvDangKySV.Dock = DockStyle.Fill
            Me.dgvDiemSV.Dock = DockStyle.Fill

            Me.splitTraCuu.Controls.Add(Me.lblThongTin, 0, 0)
            Me.splitTraCuu.Controls.Add(Me.dgvThongTin, 0, 1)
            Me.splitTraCuu.Controls.Add(Me.lblDangKy, 0, 2)
            Me.splitTraCuu.Controls.Add(Me.dgvDangKySV, 0, 3)
            Me.splitTraCuu.Controls.Add(Me.lblDiem, 0, 4)
            Me.splitTraCuu.Controls.Add(Me.dgvDiemSV, 0, 5)

            ' tabThongKe
            Me.tabThongKe.Text = "Thống kê (UI)"
            Me.lblTK_TongSV.Text = "Tổng số sinh viên: 0"
            Me.lblTK_TongSV.Location = New Point(20, 20)
            Me.lblTK_TongSV.Size = New Size(250, 24)
            Me.lblTK_TongMH.Text = "Tổng số môn học: 0"
            Me.lblTK_TongMH.Location = New Point(20, 54)
            Me.lblTK_TongMH.Size = New Size(250, 24)
            Me.lblTK_TongLop.Text = "Tổng số lớp: 0"
            Me.lblTK_TongLop.Location = New Point(20, 88)
            Me.lblTK_TongLop.Size = New Size(250, 24)
            Me.tabThongKe.Controls.Add(Me.lblTK_TongSV)
            Me.tabThongKe.Controls.Add(Me.lblTK_TongMH)
            Me.tabThongKe.Controls.Add(Me.lblTK_TongLop)

            ' Add root control
            Me.Controls.Add(Me.tabControl)

            Me.tabControl.ResumeLayout(False)
            Me.tabSinhVien.ResumeLayout(False)
            Me.panelSinhVienButtons.ResumeLayout(False)
            CType(Me.dgvSinhVien, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabMonHoc.ResumeLayout(False)
            Me.panelMonHocButtons.ResumeLayout(False)
            CType(Me.dgvMonHoc, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabDangKy.ResumeLayout(False)
            Me.panelDangKyButtons.ResumeLayout(False)
            CType(Me.dgvDangKy, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabDiem.ResumeLayout(False)
            Me.panelDiemButtons.ResumeLayout(False)
            CType(Me.dgvDiem, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabTraCuu.ResumeLayout(False)
            Me.panelTraCuuSearch.ResumeLayout(False)
            Me.panelTraCuuSearch.PerformLayout()
            Me.splitTraCuu.ResumeLayout(False)
            CType(Me.dgvThongTin, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dgvDangKySV, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dgvDiemSV, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabThongKe.ResumeLayout(False)
            Me.ResumeLayout(False)
        End Sub

        Friend WithEvents tabControl As TabControl
        Friend WithEvents tabSinhVien As TabPage
        Friend WithEvents tabMonHoc As TabPage
        Friend WithEvents tabDangKy As TabPage
        Friend WithEvents tabDiem As TabPage
        Friend WithEvents tabTraCuu As TabPage
        Friend WithEvents tabThongKe As TabPage

        Friend WithEvents dgvSinhVien As DataGridView
        Friend WithEvents panelSinhVienButtons As Panel
        Friend WithEvents btnSV_Them As Button
        Friend WithEvents btnSV_Sua As Button
        Friend WithEvents btnSV_Xoa As Button
        Friend WithEvents btnSV_Excel As Button

        Friend WithEvents dgvMonHoc As DataGridView
        Friend WithEvents panelMonHocButtons As Panel
        Friend WithEvents btnMH_Them As Button
        Friend WithEvents btnMH_Sua As Button
        Friend WithEvents btnMH_Xoa As Button

        Friend WithEvents dgvDangKy As DataGridView
        Friend WithEvents panelDangKyButtons As Panel
        Friend WithEvents btnDK_Them As Button
        Friend WithEvents btnDK_Sua As Button
        Friend WithEvents btnDK_Xoa As Button

        Friend WithEvents dgvDiem As DataGridView
        Friend WithEvents panelDiemButtons As Panel
        Friend WithEvents btnDiem_Them As Button
        Friend WithEvents btnDiem_Sua As Button
        Friend WithEvents btnDiem_Xoa As Button
        Friend WithEvents btnDiem_TheoMon As Button
        Friend WithEvents btnDiem_Excel As Button

        Friend WithEvents panelTraCuuSearch As Panel
        Friend WithEvents txtTraCuu As TextBox
        Friend WithEvents btnTraCuu As Button
        Friend WithEvents splitTraCuu As TableLayoutPanel
        Friend WithEvents lblThongTin As Label
        Friend WithEvents dgvThongTin As DataGridView
        Friend WithEvents lblDangKy As Label
        Friend WithEvents dgvDangKySV As DataGridView
        Friend WithEvents lblDiem As Label
        Friend WithEvents dgvDiemSV As DataGridView

        Friend WithEvents lblTK_TongSV As Label
        Friend WithEvents lblTK_TongMH As Label
        Friend WithEvents lblTK_TongLop As Label

    End Class
End Namespace



