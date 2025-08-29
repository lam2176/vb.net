Imports System.Windows.Forms
Imports System.Drawing
Imports System.Data
Imports Microsoft.Data.SqlClient
Imports StudentManagement.Data
Imports StudentManagement.Models

Namespace Forms
    Public Class DiemForm
        Inherits Form

        Private isEditMode As Boolean = False
        Private currentMaSV As String = ""
        Private currentMaMH As String = ""
        Private currentMaHK As String = ""

        ' Controls
        Private cboSinhVien As ComboBox
        Private cboMonHoc As ComboBox
        Private cboHocKy As ComboBox
        Private numDiemChuyenCan As NumericUpDown
        Private numDiemGiuaKy As NumericUpDown
        Private numDiemCuoiKy As NumericUpDown
        Private numDiemTB As NumericUpDown
        Private txtGhiChu As TextBox
        Private btnLuu As Button
        Private btnHuy As Button

        Public Sub New()
            InitializeComponent()
            LoadComboData()
        End Sub

        Public Sub New(maSV As String, maMH As String, maHK As String)
            isEditMode = True
            currentMaSV = maSV
            currentMaMH = maMH
            currentMaHK = maHK
            InitializeComponent()
            LoadComboData()
            LoadDiemData(maSV, maMH, maHK)
        End Sub

        Private Sub InitializeComponent()
            ' Thiết lập form
            Me.Text = If(isEditMode, "Sửa điểm sinh viên", "Thêm điểm sinh viên")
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
            ' Sinh viên
            Dim lblSinhVien As Label = New Label()
            lblSinhVien.Location = New Point(20, 20)
            lblSinhVien.Size = New Size(100, 20)
            lblSinhVien.Text = "Sinh viên:"
            lblSinhVien.Font = New Font("Arial", 10, FontStyle.Bold)

            cboSinhVien = New ComboBox()
            cboSinhVien.Location = New Point(130, 20)
            cboSinhVien.Size = New Size(200, 25)
            cboSinhVien.DropDownStyle = ComboBoxStyle.DropDownList
            cboSinhVien.Enabled = Not isEditMode

            ' Môn học
            Dim lblMonHoc As Label = New Label()
            lblMonHoc.Location = New Point(20, 60)
            lblMonHoc.Size = New Size(100, 20)
            lblMonHoc.Text = "Môn học:"
            lblMonHoc.Font = New Font("Arial", 10, FontStyle.Bold)

            cboMonHoc = New ComboBox()
            cboMonHoc.Location = New Point(130, 60)
            cboMonHoc.Size = New Size(200, 25)
            cboMonHoc.DropDownStyle = ComboBoxStyle.DropDownList
            cboMonHoc.Enabled = Not isEditMode

            ' Học kỳ
            Dim lblHocKy As Label = New Label()
            lblHocKy.Location = New Point(20, 100)
            lblHocKy.Size = New Size(100, 20)
            lblHocKy.Text = "Học kỳ:"
            lblHocKy.Font = New Font("Arial", 10, FontStyle.Bold)

            cboHocKy = New ComboBox()
            cboHocKy.Location = New Point(130, 100)
            cboHocKy.Size = New Size(200, 25)
            cboHocKy.DropDownStyle = ComboBoxStyle.DropDownList
            cboHocKy.Enabled = Not isEditMode

            ' Điểm chuyên cần
            Dim lblDiemChuyenCan As Label = New Label()
            lblDiemChuyenCan.Location = New Point(20, 140)
            lblDiemChuyenCan.Size = New Size(100, 20)
            lblDiemChuyenCan.Text = "Điểm chuyên cần:"
            lblDiemChuyenCan.Font = New Font("Arial", 10, FontStyle.Bold)

            numDiemChuyenCan = New NumericUpDown()
            numDiemChuyenCan.Location = New Point(130, 140)
            numDiemChuyenCan.Size = New Size(200, 25)
            numDiemChuyenCan.Minimum = 0
            numDiemChuyenCan.Maximum = 10
            numDiemChuyenCan.DecimalPlaces = 2
            numDiemChuyenCan.Increment = 0.1
            AddHandler numDiemChuyenCan.ValueChanged, AddressOf CalculateDiemTB

            ' Điểm giữa kỳ
            Dim lblDiemGiuaKy As Label = New Label()
            lblDiemGiuaKy.Location = New Point(20, 180)
            lblDiemGiuaKy.Size = New Size(100, 20)
            lblDiemGiuaKy.Text = "Điểm giữa kỳ:"
            lblDiemGiuaKy.Font = New Font("Arial", 10, FontStyle.Bold)

            numDiemGiuaKy = New NumericUpDown()
            numDiemGiuaKy.Location = New Point(130, 180)
            numDiemGiuaKy.Size = New Size(200, 25)
            numDiemGiuaKy.Minimum = 0
            numDiemGiuaKy.Maximum = 10
            numDiemGiuaKy.DecimalPlaces = 2
            numDiemGiuaKy.Increment = 0.1
            AddHandler numDiemGiuaKy.ValueChanged, AddressOf CalculateDiemTB

            ' Điểm cuối kỳ
            Dim lblDiemCuoiKy As Label = New Label()
            lblDiemCuoiKy.Location = New Point(20, 220)
            lblDiemCuoiKy.Size = New Size(100, 20)
            lblDiemCuoiKy.Text = "Điểm cuối kỳ:"
            lblDiemCuoiKy.Font = New Font("Arial", 10, FontStyle.Bold)

            numDiemCuoiKy = New NumericUpDown()
            numDiemCuoiKy.Location = New Point(130, 220)
            numDiemCuoiKy.Size = New Size(200, 25)
            numDiemCuoiKy.Minimum = 0
            numDiemCuoiKy.Maximum = 10
            numDiemCuoiKy.DecimalPlaces = 2
            numDiemCuoiKy.Increment = 0.1
            AddHandler numDiemCuoiKy.ValueChanged, AddressOf CalculateDiemTB

            ' Điểm trung bình
            Dim lblDiemTB As Label = New Label()
            lblDiemTB.Location = New Point(20, 260)
            lblDiemTB.Size = New Size(100, 20)
            lblDiemTB.Text = "Điểm trung bình:"
            lblDiemTB.Font = New Font("Arial", 10, FontStyle.Bold)

            numDiemTB = New NumericUpDown()
            numDiemTB.Location = New Point(130, 260)
            numDiemTB.Size = New Size(200, 25)
            numDiemTB.Minimum = 0
            numDiemTB.Maximum = 10
            numDiemTB.DecimalPlaces = 2
            numDiemTB.Increment = 0.1
            numDiemTB.ReadOnly = True
            numDiemTB.BackColor = Color.LightGray

            ' Ghi chú
            Dim lblGhiChu As Label = New Label()
            lblGhiChu.Location = New Point(20, 300)
            lblGhiChu.Size = New Size(100, 20)
            lblGhiChu.Text = "Ghi chú:"
            lblGhiChu.Font = New Font("Arial", 10, FontStyle.Bold)

            txtGhiChu = New TextBox()
            txtGhiChu.Location = New Point(130, 300)
            txtGhiChu.Size = New Size(200, 25)

            ' Label thông tin về cách tính điểm
            Dim lblThongTin As Label = New Label()
            lblThongTin.Location = New Point(20, 340)
            lblThongTin.Size = New Size(450, 60)
            lblThongTin.Text = "Thông tin: Điểm TB = (Chuyên cần × 0.1) + (Giữa kỳ × 0.3) + (Cuối kỳ × 0.6)" & vbCrLf & 
                               "Ghi chú tự động: ≥9.0(Xuất sắc), ≥8.0(Giỏi), ≥6.5(Khá), ≥5.5(Trung bình), ≥4.0(Yếu), <4.0(Kém)"
            lblThongTin.Font = New Font("Arial", 8, FontStyle.Italic)
            lblThongTin.ForeColor = Color.DarkBlue

            ' Thêm controls vào panel
            If Me.Controls.Count > 0 Then
                Dim mainPanel As Panel = CType(Me.Controls(0), Panel)
                mainPanel.Controls.AddRange({lblSinhVien, cboSinhVien, lblMonHoc, cboMonHoc, lblHocKy, cboHocKy,
                                           lblDiemChuyenCan, numDiemChuyenCan, lblDiemGiuaKy, numDiemGiuaKy,
                                           lblDiemCuoiKy, numDiemCuoiKy, lblDiemTB, numDiemTB, lblGhiChu, txtGhiChu, lblThongTin})
            Else
                ' Thêm controls trực tiếp vào form nếu không có panel
                Me.Controls.AddRange({lblSinhVien, cboSinhVien, lblMonHoc, cboMonHoc, lblHocKy, cboHocKy,
                                     lblDiemChuyenCan, numDiemChuyenCan, lblDiemGiuaKy, numDiemGiuaKy,
                                     lblDiemCuoiKy, numDiemCuoiKy, lblDiemTB, numDiemTB, lblGhiChu, txtGhiChu, lblThongTin})
            End If
        End Sub

        Private Sub LoadComboData()
            Try
                ' Load danh sách sinh viên đã đăng ký môn học
                Dim dtSV As DataTable = DatabaseHelper.GetSinhVienDangKy()
                
                If dtSV IsNot Nothing AndAlso dtSV.Rows.Count > 0 Then
                    cboSinhVien.DataSource = dtSV
                    cboSinhVien.DisplayMember = "HoTen"
                    cboSinhVien.ValueMember = "MaSV"
                    ' Thêm event handler cho việc thay đổi sinh viên
                    AddHandler cboSinhVien.SelectedIndexChanged, AddressOf CboSinhVien_SelectedIndexChanged
                    
                    ' Debug: Hiển thị thông tin sinh viên (tạm thời)
                    ' MessageBox.Show($"Đã tải {dtSV.Rows.Count} sinh viên đã đăng ký môn học", "Debug", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Không có sinh viên nào đã đăng ký môn học!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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
                
                ' Đợi một chút để đảm bảo combo boxes đã được load
                Application.DoEvents()
                System.Threading.Thread.Sleep(100)
            Catch ex As Exception
                MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message & vbCrLf & "Stack Trace: " & ex.StackTrace, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub CboSinhVien_SelectedIndexChanged(sender As Object, e As EventArgs)
            Try
                If cboSinhVien.SelectedValue IsNot Nothing Then
                    Dim maSV As String = cboSinhVien.SelectedValue.ToString()
                    
                    ' Tạm thời tắt event handler để tránh trigger cascading
                    RemoveHandler cboMonHoc.SelectedIndexChanged, AddressOf CboMonHoc_SelectedIndexChanged
                    
                    ' Load danh sách môn học đã đăng ký của sinh viên này
                    Dim dtMH As DataTable = DatabaseHelper.GetMonHocDangKyBySinhVien(maSV)
                    
                    If dtMH IsNot Nothing AndAlso dtMH.Rows.Count > 0 Then
                        cboMonHoc.DataSource = dtMH
                        cboMonHoc.DisplayMember = "TenMH"
                        cboMonHoc.ValueMember = "MaMH"
                        
                        ' Bật lại event handler cho việc thay đổi môn học
                        AddHandler cboMonHoc.SelectedIndexChanged, AddressOf CboMonHoc_SelectedIndexChanged
                        
                        ' Debug: Hiển thị thông tin (tạm thời)
                        ' MessageBox.Show($"Đã tải {dtMH.Rows.Count} môn học cho sinh viên {cboSinhVien.Text}", "Debug", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Else
                        ' Xóa dữ liệu môn học nếu sinh viên không đăng ký môn nào
                        cboMonHoc.DataSource = Nothing
                        cboMonHoc.Items.Clear()
                        MessageBox.Show($"Sinh viên {cboSinhVien.Text} chưa đăng ký môn học nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi khi tải danh sách môn học: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub CboMonHoc_SelectedIndexChanged(sender As Object, e As EventArgs)
            Try
                If cboSinhVien.SelectedValue IsNot Nothing AndAlso cboMonHoc.SelectedValue IsNot Nothing Then
                    Dim maSV As String = cboSinhVien.SelectedValue.ToString()
                    Dim maMH As String = cboMonHoc.SelectedValue.ToString()
                    
                    ' Tìm học kỳ tương ứng với môn học đã chọn
                    Dim dtMH As DataTable = DatabaseHelper.GetMonHocDangKyBySinhVien(maSV)
                    If dtMH IsNot Nothing AndAlso dtMH.Rows.Count > 0 Then
                        For Each row As DataRow In dtMH.Rows
                            If row("MaMH").ToString() = maMH Then
                                ' Set học kỳ tương ứng
                                cboHocKy.SelectedValue = row("MaHK")
                                Exit For
                            End If
                        Next
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi khi cập nhật học kỳ: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub LoadDiemData(maSV As String, maMH As String, maHK As String)
            Try
                ' Đợi một chút để đảm bảo combo boxes đã được load
                Application.DoEvents()
                System.Threading.Thread.Sleep(200)
                
                Dim dt As DataTable = DatabaseHelper.GetDiemByKey(maSV, maMH, maHK)

                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    Dim row As DataRow = dt.Rows(0)
                    
                    ' Tạm thời tắt event handlers để tránh trigger cascading
                    RemoveHandler cboSinhVien.SelectedIndexChanged, AddressOf CboSinhVien_SelectedIndexChanged
                    RemoveHandler cboMonHoc.SelectedIndexChanged, AddressOf CboMonHoc_SelectedIndexChanged
                    
                    ' Set giá trị cho combo boxes với kiểm tra
                    If cboSinhVien.Items.Count > 0 Then
                        Try
                            cboSinhVien.SelectedValue = maSV
                        Catch ex As Exception
                            ' Thử tìm theo index nếu không tìm được theo value
                            For i As Integer = 0 To cboSinhVien.Items.Count - 1
                                Dim item As DataRowView = CType(cboSinhVien.Items(i), DataRowView)
                                If item("MaSV").ToString() = maSV Then
                                    cboSinhVien.SelectedIndex = i
                                    Exit For
                                End If
                            Next
                        End Try
                    End If
                    
                    ' Load môn học đã đăng ký của sinh viên này
                    Dim dtMH As DataTable = DatabaseHelper.GetMonHocDangKyBySinhVien(maSV)
                    If dtMH IsNot Nothing AndAlso dtMH.Rows.Count > 0 Then
                        cboMonHoc.DataSource = dtMH
                        cboMonHoc.DisplayMember = "TenMH"
                        cboMonHoc.ValueMember = "MaMH"
                        
                        ' Set môn học
                        If cboMonHoc.Items.Count > 0 Then
                            Try
                                cboMonHoc.SelectedValue = maMH
                            Catch ex As Exception
                                ' Thử tìm theo index nếu không tìm được theo value
                                For i As Integer = 0 To cboMonHoc.Items.Count - 1
                                    Dim item As DataRowView = CType(cboMonHoc.Items(i), DataRowView)
                                    If item("MaMH").ToString() = maMH Then
                                        cboMonHoc.SelectedIndex = i
                                        Exit For
                                    End If
                                Next
                            End Try
                        End If
                    End If
                    
                    If cboHocKy.Items.Count > 0 Then
                        Try
                            cboHocKy.SelectedValue = maHK
                        Catch ex As Exception
                            ' Thử tìm theo index nếu không tìm được theo value
                            For i As Integer = 0 To cboHocKy.Items.Count - 1
                                Dim item As DataRowView = CType(cboHocKy.Items(i), DataRowView)
                                If item("MaHK").ToString() = maHK Then
                                    cboHocKy.SelectedIndex = i
                                    Exit For
                                End If
                            Next
                        End Try
                    End If
                    
                    ' Bật lại event handlers
                    AddHandler cboSinhVien.SelectedIndexChanged, AddressOf CboSinhVien_SelectedIndexChanged
                    AddHandler cboMonHoc.SelectedIndexChanged, AddressOf CboMonHoc_SelectedIndexChanged
                    
                    ' Set giá trị cho các điểm
                    numDiemChuyenCan.Value = If(IsDBNull(row("DiemChuyenCan")), 0, Convert.ToDecimal(row("DiemChuyenCan")))
                    numDiemGiuaKy.Value = If(IsDBNull(row("DiemGiuaKy")), 0, Convert.ToDecimal(row("DiemGiuaKy")))
                    numDiemCuoiKy.Value = If(IsDBNull(row("DiemCuoiKy")), 0, Convert.ToDecimal(row("DiemCuoiKy")))
                    txtGhiChu.Text = If(IsDBNull(row("GhiChu")), "", row("GhiChu").ToString())
                    
                    ' Tính điểm trung bình tự động
                    CalculateDiemTB(Nothing, Nothing)
                    
                    ' Hiển thị thông báo
                    MessageBox.Show($"Đã tải dữ liệu điểm cho sinh viên {maSV} - môn học {maMH} - học kỳ {maHK}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Không tìm thấy dữ liệu điểm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi khi tải dữ liệu điểm: " & ex.Message & vbCrLf & "Stack Trace: " & ex.StackTrace, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnLuu_Click(sender As Object, e As EventArgs)
            Try
                If ValidateInput() Then
                    Dim diem As New Diem()
                    diem.MaSV = cboSinhVien.SelectedValue.ToString()
                    diem.MaMH = cboMonHoc.SelectedValue.ToString()
                    diem.MaHK = cboHocKy.SelectedValue.ToString()
                    diem.DiemChuyenCan = If(numDiemChuyenCan.Value > 0, numDiemChuyenCan.Value, Nothing)
                    diem.DiemGiuaKy = If(numDiemGiuaKy.Value > 0, numDiemGiuaKy.Value, Nothing)
                    diem.DiemCuoiKy = If(numDiemCuoiKy.Value > 0, numDiemCuoiKy.Value, Nothing)
                    diem.DiemTB = If(numDiemTB.Value > 0, numDiemTB.Value, Nothing)
                    diem.GhiChu = txtGhiChu.Text.Trim()

                    Dim success As Boolean
                    If isEditMode Then
                        success = DatabaseHelper.UpdateDiem(diem)
                        If success Then
                            MessageBox.Show("Cập nhật điểm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Me.DialogResult = DialogResult.OK
                            Me.Close()
                        Else
                            MessageBox.Show("Lỗi khi cập nhật dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    Else
                        success = DatabaseHelper.AddDiem(diem)
                        If success Then
                            MessageBox.Show("Thêm điểm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Me.DialogResult = DialogResult.OK
                            Me.Close()
                        Else
                            MessageBox.Show("Đã tồn tại điểm cho sinh viên này trong môn học và học kỳ này!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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

        Private Sub CalculateDiemTB(sender As Object, e As EventArgs)
            Try
                Dim diemChuyenCan As Decimal = numDiemChuyenCan.Value
                Dim diemGiuaKy As Decimal = numDiemGiuaKy.Value
                Dim diemCuoiKy As Decimal = numDiemCuoiKy.Value
                
                ' Tính điểm trung bình theo công thức: (Chuyên cần * 0.1 + Giữa kỳ * 0.3 + Cuối kỳ * 0.6)
                Dim diemTB As Decimal = 0
                Dim coDiem As Boolean = False
                
                ' Kiểm tra xem có điểm nào được nhập không
                If diemChuyenCan > 0 OrElse diemGiuaKy > 0 OrElse diemCuoiKy > 0 Then
                    coDiem = True
                    
                    ' Tính tổng trọng số
                    Dim tongTrongSo As Decimal = 0
                    Dim tongDiem As Decimal = 0
                    
                    If diemChuyenCan > 0 Then
                        tongDiem += diemChuyenCan * 0.1
                        tongTrongSo += 0.1
                    End If
                    
                    If diemGiuaKy > 0 Then
                        tongDiem += diemGiuaKy * 0.3
                        tongTrongSo += 0.3
                    End If
                    
                    If diemCuoiKy > 0 Then
                        tongDiem += diemCuoiKy * 0.6
                        tongTrongSo += 0.6
                    End If
                    
                    ' Tính điểm trung bình
                    If tongTrongSo > 0 Then
                        diemTB = Math.Round(tongDiem / tongTrongSo, 2)
                    End If
                End If
                
                ' Cập nhật điểm trung bình
                numDiemTB.Value = diemTB
                
                ' Thay đổi màu nền và tự động điền ghi chú dựa trên điểm
                If coDiem Then
                    Dim ghiChu As String = ""
                    
                    If diemTB >= 9.0 Then
                        numDiemTB.BackColor = Color.LightGreen
                        ghiChu = "Xuất sắc"
                    ElseIf diemTB >= 8.0 Then
                        numDiemTB.BackColor = Color.LightGreen
                        ghiChu = "Giỏi"
                    ElseIf diemTB >= 6.5 Then
                        numDiemTB.BackColor = Color.LightYellow
                        ghiChu = "Khá"
                    ElseIf diemTB >= 5.5 Then
                        numDiemTB.BackColor = Color.Orange
                        ghiChu = "Trung bình"
                    ElseIf diemTB >= 4.0 Then
                        numDiemTB.BackColor = Color.LightCoral
                        ghiChu = "Yếu"
                    Else
                        numDiemTB.BackColor = Color.Red
                        ghiChu = "Kém"
                    End If
                    
                    ' Tự động điền ghi chú nếu ô ghi chú trống hoặc chỉ chứa ghi chú tự động
                    If String.IsNullOrEmpty(txtGhiChu.Text.Trim()) OrElse 
                       txtGhiChu.Text.Trim() = "Xuất sắc" OrElse 
                       txtGhiChu.Text.Trim() = "Giỏi" OrElse 
                       txtGhiChu.Text.Trim() = "Khá" OrElse 
                       txtGhiChu.Text.Trim() = "Trung bình" OrElse 
                       txtGhiChu.Text.Trim() = "Yếu" OrElse 
                       txtGhiChu.Text.Trim() = "Kém" Then
                        txtGhiChu.Text = ghiChu
                    End If
                Else
                    numDiemTB.BackColor = Color.LightGray
                    ' Xóa ghi chú tự động nếu không có điểm
                    If txtGhiChu.Text.Trim() = "Xuất sắc" OrElse 
                       txtGhiChu.Text.Trim() = "Giỏi" OrElse 
                       txtGhiChu.Text.Trim() = "Khá" OrElse 
                       txtGhiChu.Text.Trim() = "Trung bình" OrElse 
                       txtGhiChu.Text.Trim() = "Yếu" OrElse 
                       txtGhiChu.Text.Trim() = "Kém" Then
                        txtGhiChu.Text = ""
                    End If
                End If
                
            Catch ex As Exception
                ' Không hiển thị lỗi nếu có vấn đề khi tính toán
                numDiemTB.Value = 0
                numDiemTB.BackColor = Color.LightGray
            End Try
        End Sub

        Private Function ValidateInput() As Boolean
            If cboSinhVien.SelectedValue Is Nothing Then
                MessageBox.Show("Vui lòng chọn sinh viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                cboSinhVien.Focus()
                Return False
            End If

            If cboMonHoc.SelectedValue Is Nothing Then
                MessageBox.Show("Vui lòng chọn môn học!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                cboMonHoc.Focus()
                Return False
            End If

            If cboHocKy.SelectedValue Is Nothing Then
                MessageBox.Show("Vui lòng chọn học kỳ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                cboHocKy.Focus()
                Return False
            End If

            ' Kiểm tra xem đã có điểm cho sinh viên này chưa (chỉ khi thêm mới)
            If Not isEditMode Then
                Try
                    Dim sql As String = "SELECT COUNT(*) FROM Diem WHERE MaSV = @MaSV AND MaMH = @MaMH AND MaHK = @MaHK"
                    Dim parameters As SqlParameter() = {
                        New SqlParameter("@MaSV", cboSinhVien.SelectedValue.ToString()),
                        New SqlParameter("@MaMH", cboMonHoc.SelectedValue.ToString()),
                        New SqlParameter("@MaHK", cboHocKy.SelectedValue.ToString())
                    }
                    Dim count As Integer = Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, parameters))
                    If count > 0 Then
                        MessageBox.Show("Đã tồn tại điểm cho sinh viên này trong môn học và học kỳ này!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return False
                    End If
                Catch ex As Exception
                    MessageBox.Show("Lỗi khi kiểm tra dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return False
                End Try
            End If

            Return True
        End Function
    End Class
End Namespace 