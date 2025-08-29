Imports System.Windows.Forms
Imports System.Drawing
Imports System.Data
Imports Microsoft.Data.SqlClient
Imports StudentManagement.Data
Imports StudentManagement.Models

Namespace Forms
    Public Class DiemTheoMonHocForm
        Inherits Form

        ' Controls
        Private cboMonHoc As ComboBox
        Private cboHocKy As ComboBox
        Private dgvSinhVien As DataGridView
        Private btnLuu As Button
        Private btnHuy As Button
        Private btnRefresh As Button

        Public Sub New()
            InitializeComponent()
            LoadComboData()
        End Sub

        Private Sub InitializeComponent()
            ' Thiết lập form
            Me.Text = "Nhập điểm theo môn học"
            Me.Size = New Size(800, 600)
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

            btnRefresh = New Button()
            btnRefresh.Location = New Point(380, 15)
            btnRefresh.Size = New Size(80, 30)
            btnRefresh.Text = "Làm mới"
            btnRefresh.BackColor = Color.LightBlue
            AddHandler btnRefresh.Click, AddressOf BtnRefresh_Click

            buttonPanel.Controls.Add(btnLuu)
            buttonPanel.Controls.Add(btnHuy)
            buttonPanel.Controls.Add(btnRefresh)

            ' Thêm controls vào form
            Me.Controls.Add(mainPanel)
            Me.Controls.Add(buttonPanel)
        End Sub

        Private Sub CreateControls()
            ' Môn học
            Dim lblMonHoc As Label = New Label()
            lblMonHoc.Location = New Point(20, 20)
            lblMonHoc.Size = New Size(100, 20)
            lblMonHoc.Text = "Môn học:"
            lblMonHoc.Font = New Font("Arial", 10, FontStyle.Bold)

            cboMonHoc = New ComboBox()
            cboMonHoc.Location = New Point(130, 20)
            cboMonHoc.Size = New Size(200, 25)
            cboMonHoc.DropDownStyle = ComboBoxStyle.DropDownList
            AddHandler cboMonHoc.SelectedIndexChanged, AddressOf CboMonHoc_SelectedIndexChanged

            ' Học kỳ
            Dim lblHocKy As Label = New Label()
            lblHocKy.Location = New Point(350, 20)
            lblHocKy.Size = New Size(100, 20)
            lblHocKy.Text = "Học kỳ:"
            lblHocKy.Font = New Font("Arial", 10, FontStyle.Bold)

            cboHocKy = New ComboBox()
            cboHocKy.Location = New Point(460, 20)
            cboHocKy.Size = New Size(150, 25)
            cboHocKy.DropDownStyle = ComboBoxStyle.DropDownList
            AddHandler cboHocKy.SelectedIndexChanged, AddressOf CboHocKy_SelectedIndexChanged

            ' DataGridView cho sinh viên
            Dim lblSinhVien As Label = New Label()
            lblSinhVien.Location = New Point(20, 60)
            lblSinhVien.Size = New Size(200, 20)
            lblSinhVien.Text = "Danh sách sinh viên đã đăng ký:"
            lblSinhVien.Font = New Font("Arial", 10, FontStyle.Bold)

            dgvSinhVien = New DataGridView()
            dgvSinhVien.Location = New Point(20, 90)
            dgvSinhVien.Size = New Size(740, 400)
            dgvSinhVien.AllowUserToAddRows = False
            dgvSinhVien.AllowUserToDeleteRows = False
            dgvSinhVien.ReadOnly = False
            dgvSinhVien.MultiSelect = False
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            ' Thêm controls vào panel
            If Me.Controls.Count > 0 Then
                Dim mainPanel As Panel = CType(Me.Controls(0), Panel)
                mainPanel.Controls.AddRange({lblMonHoc, cboMonHoc, lblHocKy, cboHocKy, lblSinhVien, dgvSinhVien})
            Else
                Me.Controls.AddRange({lblMonHoc, cboMonHoc, lblHocKy, cboHocKy, lblSinhVien, dgvSinhVien})
            End If
        End Sub

        Private Sub LoadComboData()
            Try
                ' Load danh sách môn học có sinh viên đăng ký
                Dim sql As String = "SELECT DISTINCT mh.MaMH, mh.TenMH " &
                                   "FROM MonHoc mh " &
                                   "INNER JOIN DangKy dk ON mh.MaMH = dk.MaMH " &
                                   "ORDER BY mh.TenMH"
                Dim dtMH As DataTable = DatabaseHelper.ExecuteQuery(sql)
                
                If dtMH IsNot Nothing AndAlso dtMH.Rows.Count > 0 Then
                    cboMonHoc.DataSource = dtMH
                    cboMonHoc.DisplayMember = "TenMH"
                    cboMonHoc.ValueMember = "MaMH"
                Else
                    MessageBox.Show("Không có môn học nào có sinh viên đăng ký!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

                ' Load danh sách học kỳ
                Dim sqlHK As String = "SELECT MaHK, TenHK FROM HocKy ORDER BY TenHK"
                Dim dtHK As DataTable = DatabaseHelper.ExecuteQuery(sqlHK)
                If dtHK IsNot Nothing AndAlso dtHK.Rows.Count > 0 Then
                    cboHocKy.DataSource = dtHK
                    cboHocKy.DisplayMember = "TenHK"
                    cboHocKy.ValueMember = "MaHK"
                Else
                    MessageBox.Show("Không có dữ liệu học kỳ nào trong cơ sở dữ liệu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

                ' Tự động chọn item đầu tiên và load danh sách sinh viên
                If cboMonHoc IsNot Nothing AndAlso cboHocKy IsNot Nothing AndAlso 
                   cboMonHoc.Items.Count > 0 AndAlso cboHocKy.Items.Count > 0 Then
                    
                    ' Đợi một chút để đảm bảo combobox đã được khởi tạo
                    Application.DoEvents()
                    System.Threading.Thread.Sleep(100)
                    
                    cboMonHoc.SelectedIndex = 0
                    cboHocKy.SelectedIndex = 0
                    
                    ' Đợi thêm một chút trước khi load danh sách sinh viên
                    Application.DoEvents()
                    System.Threading.Thread.Sleep(50)
                    
                    LoadSinhVienData()
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub CboMonHoc_SelectedIndexChanged(sender As Object, e As EventArgs)
            LoadSinhVienData()
        End Sub

        Private Sub CboHocKy_SelectedIndexChanged(sender As Object, e As EventArgs)
            LoadSinhVienData()
        End Sub

        Private Sub LoadSinhVienData()
            Try
                ' Kiểm tra null trước khi truy cập SelectedValue
                If cboMonHoc Is Nothing OrElse cboHocKy Is Nothing Then
                    Return
                End If
                
                If cboMonHoc.SelectedValue IsNot Nothing AndAlso cboHocKy.SelectedValue IsNot Nothing Then
                    Dim maMH As String = cboMonHoc.SelectedValue.ToString()
                    Dim maHK As String = cboHocKy.SelectedValue.ToString()

                    ' Load danh sách sinh viên đã đăng ký môn học này trong học kỳ này
                    Dim sql As String = "SELECT sv.MaSV, sv.HoTen, sv.MaLop, " &
                                       "ISNULL(d.DiemChuyenCan, 0) AS DiemChuyenCan, " &
                                       "ISNULL(d.DiemGiuaKy, 0) AS DiemGiuaKy, " &
                                       "ISNULL(d.DiemCuoiKy, 0) AS DiemCuoiKy, " &
                                       "ISNULL(d.DiemTB, 0) AS DiemTB, " &
                                       "ISNULL(d.GhiChu, '') AS GhiChu " &
                                       "FROM SinhVien sv " &
                                       "INNER JOIN DangKy dk ON sv.MaSV = dk.MaSV " &
                                       "LEFT JOIN Diem d ON sv.MaSV = d.MaSV AND d.MaMH = dk.MaMH AND d.MaHK = dk.MaHK " &
                                       "WHERE dk.MaMH = @MaMH AND dk.MaHK = @MaHK " &
                                       "ORDER BY sv.HoTen"
                    
                    Dim parameters As SqlParameter() = {
                        New SqlParameter("@MaMH", maMH),
                        New SqlParameter("@MaHK", maHK)
                    }
                    
                    Dim dt As DataTable = DatabaseHelper.ExecuteQuery(sql, parameters)
                    
                    If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                        ' Tạo DataTable với các cột phù hợp cho nhập điểm
                        Dim dtScore As New DataTable()
                        dtScore.Columns.Add("MaSV", GetType(String))
                        dtScore.Columns.Add("HoTen", GetType(String))
                        dtScore.Columns.Add("MaLop", GetType(String))
                        dtScore.Columns.Add("DiemChuyenCan", GetType(Decimal))
                        dtScore.Columns.Add("DiemGiuaKy", GetType(Decimal))
                        dtScore.Columns.Add("DiemCuoiKy", GetType(Decimal))
                        dtScore.Columns.Add("DiemTB", GetType(Decimal))
                        dtScore.Columns.Add("GhiChu", GetType(String))

                        For Each row As DataRow In dt.Rows
                            Dim newRow As DataRow = dtScore.NewRow()
                            newRow("MaSV") = row("MaSV")
                            newRow("HoTen") = row("HoTen")
                            newRow("MaLop") = row("MaLop")
                            newRow("DiemChuyenCan") = row("DiemChuyenCan")
                            newRow("DiemGiuaKy") = row("DiemGiuaKy")
                            newRow("DiemCuoiKy") = row("DiemCuoiKy")
                            newRow("DiemTB") = row("DiemTB")
                            newRow("GhiChu") = row("GhiChu")
                            dtScore.Rows.Add(newRow)
                        Next

                        dgvSinhVien.DataSource = dtScore

                        ' Cấu hình các cột
                        dgvSinhVien.Columns("MaSV").HeaderText = "Mã SV"
                        dgvSinhVien.Columns("MaSV").ReadOnly = True
                        dgvSinhVien.Columns("MaSV").Width = 80

                        dgvSinhVien.Columns("HoTen").HeaderText = "Họ tên"
                        dgvSinhVien.Columns("HoTen").ReadOnly = True
                        dgvSinhVien.Columns("HoTen").Width = 150

                        dgvSinhVien.Columns("MaLop").HeaderText = "Lớp"
                        dgvSinhVien.Columns("MaLop").ReadOnly = True
                        dgvSinhVien.Columns("MaLop").Width = 80

                        dgvSinhVien.Columns("DiemChuyenCan").HeaderText = "Chuyên cần"
                        dgvSinhVien.Columns("DiemChuyenCan").Width = 80

                        dgvSinhVien.Columns("DiemGiuaKy").HeaderText = "Giữa kỳ"
                        dgvSinhVien.Columns("DiemGiuaKy").Width = 80

                        dgvSinhVien.Columns("DiemCuoiKy").HeaderText = "Cuối kỳ"
                        dgvSinhVien.Columns("DiemCuoiKy").Width = 80

                        dgvSinhVien.Columns("DiemTB").HeaderText = "Trung bình"
                        dgvSinhVien.Columns("DiemTB").ReadOnly = True
                        dgvSinhVien.Columns("DiemTB").Width = 80

                        dgvSinhVien.Columns("GhiChu").HeaderText = "Ghi chú"
                        dgvSinhVien.Columns("GhiChu").Width = 120

                        ' Thêm event handler cho việc thay đổi điểm với nhiều event để đảm bảo cập nhật real-time
                        AddHandler dgvSinhVien.CellValueChanged, AddressOf DgvSinhVien_CellValueChanged
                        AddHandler dgvSinhVien.CellEndEdit, AddressOf DgvSinhVien_CellEndEdit
                        AddHandler dgvSinhVien.CellValidated, AddressOf DgvSinhVien_CellValidated
                        AddHandler dgvSinhVien.CellLeave, AddressOf DgvSinhVien_CellLeave
                    Else
                        dgvSinhVien.DataSource = Nothing
                        ' Chỉ hiển thị message khi có chọn môn học và học kỳ
                        If Not String.IsNullOrEmpty(cboMonHoc.Text) AndAlso Not String.IsNullOrEmpty(cboHocKy.Text) Then
                            MessageBox.Show($"Không có sinh viên nào đăng ký môn học {cboMonHoc.Text} trong học kỳ {cboHocKy.Text}!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi khi tải danh sách sinh viên: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub DgvSinhVien_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs)
            Try
                If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
                    Dim row As DataGridViewRow = dgvSinhVien.Rows(e.RowIndex)
                    
                    ' Tính điểm trung bình
                    Dim diemChuyenCan As Decimal = If(IsDBNull(row.Cells("DiemChuyenCan").Value), 0, Convert.ToDecimal(row.Cells("DiemChuyenCan").Value))
                    Dim diemGiuaKy As Decimal = If(IsDBNull(row.Cells("DiemGiuaKy").Value), 0, Convert.ToDecimal(row.Cells("DiemGiuaKy").Value))
                    Dim diemCuoiKy As Decimal = If(IsDBNull(row.Cells("DiemCuoiKy").Value), 0, Convert.ToDecimal(row.Cells("DiemCuoiKy").Value))

                    Dim diemTB As Decimal = (diemChuyenCan * 0.1) + (diemGiuaKy * 0.3) + (diemCuoiKy * 0.6)
                    row.Cells("DiemTB").Value = Math.Round(diemTB, 2)

                    ' Tự động ghi chú dựa trên điểm trung bình
                    Dim ghiChu As String = ""
                    If diemTB >= 9.0 Then
                        ghiChu = "Xuất sắc"
                    ElseIf diemTB >= 8.0 Then
                        ghiChu = "Giỏi"
                    ElseIf diemTB >= 6.5 Then
                        ghiChu = "Khá"
                    ElseIf diemTB >= 5.5 Then
                        ghiChu = "Trung bình"
                    ElseIf diemTB >= 4.0 Then
                        ghiChu = "Yếu"
                    Else
                        ghiChu = "Kém"
                    End If

                    ' Cập nhật ghi chú ngay lập tức
                    row.Cells("GhiChu").Value = ghiChu
                End If
            Catch ex As Exception
                ' Bỏ qua lỗi khi tính toán
            End Try
        End Sub

        Private Sub DgvSinhVien_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs)
            Try
                If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
                    ' Kiểm tra nếu đây là cột điểm (Chuyên cần, Giữa kỳ, Cuối kỳ)
                    Dim columnName As String = dgvSinhVien.Columns(e.ColumnIndex).Name
                    If columnName = "DiemChuyenCan" OrElse columnName = "DiemGiuaKy" OrElse columnName = "DiemCuoiKy" Then
                        Dim row As DataGridViewRow = dgvSinhVien.Rows(e.RowIndex)
                        
                        ' Tính điểm trung bình
                        Dim diemChuyenCan As Decimal = If(IsDBNull(row.Cells("DiemChuyenCan").Value), 0, Convert.ToDecimal(row.Cells("DiemChuyenCan").Value))
                        Dim diemGiuaKy As Decimal = If(IsDBNull(row.Cells("DiemGiuaKy").Value), 0, Convert.ToDecimal(row.Cells("DiemGiuaKy").Value))
                        Dim diemCuoiKy As Decimal = If(IsDBNull(row.Cells("DiemCuoiKy").Value), 0, Convert.ToDecimal(row.Cells("DiemCuoiKy").Value))

                        Dim diemTB As Decimal = (diemChuyenCan * 0.1) + (diemGiuaKy * 0.3) + (diemCuoiKy * 0.6)
                        row.Cells("DiemTB").Value = Math.Round(diemTB, 2)

                        ' Tự động ghi chú dựa trên điểm trung bình
                        Dim ghiChu As String = ""
                        If diemTB >= 9.0 Then
                            ghiChu = "Xuất sắc"
                        ElseIf diemTB >= 8.0 Then
                            ghiChu = "Giỏi"
                        ElseIf diemTB >= 6.5 Then
                            ghiChu = "Khá"
                        ElseIf diemTB >= 5.5 Then
                            ghiChu = "Trung bình"
                        ElseIf diemTB >= 4.0 Then
                            ghiChu = "Yếu"
                        Else
                            ghiChu = "Kém"
                        End If

                        ' Cập nhật ghi chú ngay lập tức
                        row.Cells("GhiChu").Value = ghiChu
                    End If
                End If
            Catch ex As Exception
                ' Bỏ qua lỗi khi tính toán
            End Try
        End Sub

        Private Sub DgvSinhVien_CellValidated(sender As Object, e As DataGridViewCellEventArgs)
            Try
                If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
                    ' Kiểm tra nếu đây là cột điểm (Chuyên cần, Giữa kỳ, Cuối kỳ)
                    Dim columnName As String = dgvSinhVien.Columns(e.ColumnIndex).Name
                    If columnName = "DiemChuyenCan" OrElse columnName = "DiemGiuaKy" OrElse columnName = "DiemCuoiKy" Then
                        Dim row As DataGridViewRow = dgvSinhVien.Rows(e.RowIndex)
                        
                        ' Tính điểm trung bình
                        Dim diemChuyenCan As Decimal = If(IsDBNull(row.Cells("DiemChuyenCan").Value), 0, Convert.ToDecimal(row.Cells("DiemChuyenCan").Value))
                        Dim diemGiuaKy As Decimal = If(IsDBNull(row.Cells("DiemGiuaKy").Value), 0, Convert.ToDecimal(row.Cells("DiemGiuaKy").Value))
                        Dim diemCuoiKy As Decimal = If(IsDBNull(row.Cells("DiemCuoiKy").Value), 0, Convert.ToDecimal(row.Cells("DiemCuoiKy").Value))

                        Dim diemTB As Decimal = (diemChuyenCan * 0.1) + (diemGiuaKy * 0.3) + (diemCuoiKy * 0.6)
                        row.Cells("DiemTB").Value = Math.Round(diemTB, 2)

                        ' Tự động ghi chú dựa trên điểm trung bình
                        Dim ghiChu As String = ""
                        If diemTB >= 9.0 Then
                            ghiChu = "Xuất sắc"
                        ElseIf diemTB >= 8.0 Then
                            ghiChu = "Giỏi"
                        ElseIf diemTB >= 6.5 Then
                            ghiChu = "Khá"
                        ElseIf diemTB >= 5.5 Then
                            ghiChu = "Trung bình"
                        ElseIf diemTB >= 4.0 Then
                            ghiChu = "Yếu"
                        Else
                            ghiChu = "Kém"
                        End If

                        ' Cập nhật ghi chú ngay lập tức
                        row.Cells("GhiChu").Value = ghiChu
                    End If
                End If
            Catch ex As Exception
                ' Bỏ qua lỗi khi tính toán
            End Try
        End Sub

        Private Sub DgvSinhVien_CellLeave(sender As Object, e As DataGridViewCellEventArgs)
            Try
                If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
                    ' Kiểm tra nếu đây là cột điểm (Chuyên cần, Giữa kỳ, Cuối kỳ)
                    Dim columnName As String = dgvSinhVien.Columns(e.ColumnIndex).Name
                    If columnName = "DiemChuyenCan" OrElse columnName = "DiemGiuaKy" OrElse columnName = "DiemCuoiKy" Then
                        Dim row As DataGridViewRow = dgvSinhVien.Rows(e.RowIndex)
                        
                        ' Tính điểm trung bình
                        Dim diemChuyenCan As Decimal = If(IsDBNull(row.Cells("DiemChuyenCan").Value), 0, Convert.ToDecimal(row.Cells("DiemChuyenCan").Value))
                        Dim diemGiuaKy As Decimal = If(IsDBNull(row.Cells("DiemGiuaKy").Value), 0, Convert.ToDecimal(row.Cells("DiemGiuaKy").Value))
                        Dim diemCuoiKy As Decimal = If(IsDBNull(row.Cells("DiemCuoiKy").Value), 0, Convert.ToDecimal(row.Cells("DiemCuoiKy").Value))

                        Dim diemTB As Decimal = (diemChuyenCan * 0.1) + (diemGiuaKy * 0.3) + (diemCuoiKy * 0.6)
                        row.Cells("DiemTB").Value = Math.Round(diemTB, 2)

                        ' Tự động ghi chú dựa trên điểm trung bình
                        Dim ghiChu As String = ""
                        If diemTB >= 9.0 Then
                            ghiChu = "Xuất sắc"
                        ElseIf diemTB >= 8.0 Then
                            ghiChu = "Giỏi"
                        ElseIf diemTB >= 6.5 Then
                            ghiChu = "Khá"
                        ElseIf diemTB >= 5.5 Then
                            ghiChu = "Trung bình"
                        ElseIf diemTB >= 4.0 Then
                            ghiChu = "Yếu"
                        Else
                            ghiChu = "Kém"
                        End If

                        ' Cập nhật ghi chú ngay lập tức
                        row.Cells("GhiChu").Value = ghiChu
                    End If
                End If
            Catch ex As Exception
                ' Bỏ qua lỗi khi tính toán
            End Try
        End Sub

        Private Sub BtnLuu_Click(sender As Object, e As EventArgs)
            Try
                If cboMonHoc.SelectedValue Is Nothing OrElse cboHocKy.SelectedValue Is Nothing Then
                    MessageBox.Show("Vui lòng chọn môn học và học kỳ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                Dim maMH As String = cboMonHoc.SelectedValue.ToString()
                Dim maHK As String = cboHocKy.SelectedValue.ToString()
                Dim successCount As Integer = 0
                Dim errorCount As Integer = 0

                For Each row As DataGridViewRow In dgvSinhVien.Rows
                    Try
                        Dim maSV As String = row.Cells("MaSV").Value?.ToString()
                        If Not String.IsNullOrEmpty(maSV) Then
                            Dim diem As New Diem()
                            diem.MaSV = maSV
                            diem.MaMH = maMH
                            diem.MaHK = maHK
                            diem.DiemChuyenCan = If(IsDBNull(row.Cells("DiemChuyenCan").Value) OrElse Convert.ToDecimal(row.Cells("DiemChuyenCan").Value) = 0, Nothing, Convert.ToDecimal(row.Cells("DiemChuyenCan").Value))
                            diem.DiemGiuaKy = If(IsDBNull(row.Cells("DiemGiuaKy").Value) OrElse Convert.ToDecimal(row.Cells("DiemGiuaKy").Value) = 0, Nothing, Convert.ToDecimal(row.Cells("DiemGiuaKy").Value))
                            diem.DiemCuoiKy = If(IsDBNull(row.Cells("DiemCuoiKy").Value) OrElse Convert.ToDecimal(row.Cells("DiemCuoiKy").Value) = 0, Nothing, Convert.ToDecimal(row.Cells("DiemCuoiKy").Value))
                            diem.DiemTB = If(IsDBNull(row.Cells("DiemTB").Value) OrElse Convert.ToDecimal(row.Cells("DiemTB").Value) = 0, Nothing, Convert.ToDecimal(row.Cells("DiemTB").Value))
                            diem.GhiChu = row.Cells("GhiChu").Value?.ToString()?.Trim()

                            ' Kiểm tra xem điểm đã tồn tại chưa
                            Dim existingDiem As DataTable = DatabaseHelper.GetDiemByKey(maSV, maMH, maHK)
                            Dim success As Boolean

                            If existingDiem IsNot Nothing AndAlso existingDiem.Rows.Count > 0 Then
                                ' Cập nhật điểm
                                success = DatabaseHelper.UpdateDiem(diem)
                            Else
                                ' Thêm điểm mới
                                success = DatabaseHelper.AddDiem(diem)
                            End If

                            If success Then
                                successCount += 1
                            Else
                                errorCount += 1
                            End If
                        End If
                    Catch ex As Exception
                        errorCount += 1
                    End Try
                Next

                Dim message As String = $"Đã lưu điểm cho {successCount} sinh viên."
                If errorCount > 0 Then
                    message &= $" Có {errorCount} sinh viên lưu không thành công."
                End If

                MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                
                If successCount > 0 Then
                    Me.DialogResult = DialogResult.OK
                    Me.Close()
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi khi lưu điểm: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnHuy_Click(sender As Object, e As EventArgs)
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
        End Sub

        Private Sub BtnRefresh_Click(sender As Object, e As EventArgs)
            LoadSinhVienData()
        End Sub
    End Class
End Namespace 