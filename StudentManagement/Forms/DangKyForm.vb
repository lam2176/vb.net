Imports System.Windows.Forms
Imports System.Drawing
Imports System.Data
Imports Microsoft.Data.SqlClient
Imports StudentManagement.Data
Imports StudentManagement.Models

Namespace Forms
    Public Class DangKyForm
        Inherits Form

        Private isEditMode As Boolean = False
        Private currentMaSV As String = ""
        Private currentMaMH As String = ""

        ' Controls
        Private cboSinhVien As ComboBox
        Private cboMonHoc As ComboBox
        Private cboHocKy As ComboBox
        Private dtpNgayDangKy As DateTimePicker
        Private cboTrangThai As ComboBox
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
            InitializeComponent()
            LoadComboData()
            LoadDangKyData(maSV, maMH, maHK)
        End Sub

        Private Sub InitializeComponent()
            ' Thiết lập form
            Me.Text = If(isEditMode, "Sửa đăng ký môn học", "Thêm đăng ký môn học")
            Me.Size = New Size(450, 420)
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

            ' Ngày đăng ký
            Dim lblNgayDangKy As Label = New Label()
            lblNgayDangKy.Location = New Point(20, 140)
            lblNgayDangKy.Size = New Size(100, 20)
            lblNgayDangKy.Text = "Ngày đăng ký:"
            lblNgayDangKy.Font = New Font("Arial", 10, FontStyle.Bold)

            dtpNgayDangKy = New DateTimePicker()
            dtpNgayDangKy.Location = New Point(130, 140)
            dtpNgayDangKy.Size = New Size(200, 25)
            dtpNgayDangKy.Format = DateTimePickerFormat.Short
            dtpNgayDangKy.Value = DateTime.Now

            ' Trạng thái
            Dim lblTrangThai As Label = New Label()
            lblTrangThai.Location = New Point(20, 180)
            lblTrangThai.Size = New Size(100, 20)
            lblTrangThai.Text = "Trạng thái:"
            lblTrangThai.Font = New Font("Arial", 10, FontStyle.Bold)

            cboTrangThai = New ComboBox()
            cboTrangThai.Location = New Point(130, 180)
            cboTrangThai.Size = New Size(200, 25)
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList
            cboTrangThai.Items.AddRange({"Đã đăng ký", "Đã hủy", "Đã hoàn thành"})
            cboTrangThai.SelectedIndex = 0

            ' Thêm controls vào panel
            If Me.Controls.Count > 0 Then
                Dim mainPanel As Panel = CType(Me.Controls(0), Panel)
                mainPanel.Controls.AddRange({lblSinhVien, cboSinhVien, lblMonHoc, cboMonHoc, lblHocKy, cboHocKy, lblNgayDangKy, dtpNgayDangKy, lblTrangThai, cboTrangThai})
            Else
                ' Thêm controls trực tiếp vào form nếu không có panel
                Me.Controls.AddRange({lblSinhVien, cboSinhVien, lblMonHoc, cboMonHoc, lblHocKy, cboHocKy, lblNgayDangKy, dtpNgayDangKy, lblTrangThai, cboTrangThai})
            End If
        End Sub

        Private Sub LoadComboData()
            Try
                ' Load danh sách sinh viên
                Dim sqlSV As String = "SELECT MaSV, HoTen FROM SinhVien ORDER BY HoTen"
                Dim dtSV As DataTable = DatabaseHelper.ExecuteQuery(sqlSV)
                If dtSV IsNot Nothing AndAlso dtSV.Rows.Count > 0 Then
                    cboSinhVien.DataSource = dtSV
                    cboSinhVien.DisplayMember = "HoTen"
                    cboSinhVien.ValueMember = "MaSV"
                Else
                    MessageBox.Show("Không có dữ liệu sinh viên nào trong cơ sở dữ liệu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

                ' Load danh sách môn học
                Dim sqlMH As String = "SELECT MaMH, TenMH FROM MonHoc ORDER BY TenMH"
                Dim dtMH As DataTable = DatabaseHelper.ExecuteQuery(sqlMH)
                If dtMH IsNot Nothing AndAlso dtMH.Rows.Count > 0 Then
                    cboMonHoc.DataSource = dtMH
                    cboMonHoc.DisplayMember = "TenMH"
                    cboMonHoc.ValueMember = "MaMH"
                Else
                    MessageBox.Show("Không có dữ liệu môn học nào trong cơ sở dữ liệu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

                ' Load danh sách học kỳ
                Dim sqlHK As String = "SELECT MaHK, TenHK FROM HocKy ORDER BY MaHK"
                Dim dtHK As DataTable = DatabaseHelper.ExecuteQuery(sqlHK)
                If dtHK IsNot Nothing AndAlso dtHK.Rows.Count > 0 Then
                    cboHocKy.DataSource = dtHK
                    cboHocKy.DisplayMember = "TenHK"
                    cboHocKy.ValueMember = "MaHK"
                Else
                    MessageBox.Show("Không có dữ liệu học kỳ nào trong cơ sở dữ liệu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message & vbCrLf & "Stack Trace: " & ex.StackTrace, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub LoadDangKyData(maSV As String, maMH As String, maHK As String)
            Try
                Dim dt As DataTable = DatabaseHelper.GetDangKyByKey(maSV, maMH, maHK)

                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    Dim row As DataRow = dt.Rows(0)
                    
                    ' Set giá trị cho combo boxes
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
                    
                    ' Set giá trị cho học kỳ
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
                    
                    ' Set giá trị cho các controls khác
                    dtpNgayDangKy.Value = If(IsDBNull(row("NgayDangKy")), DateTime.Now, Convert.ToDateTime(row("NgayDangKy")))
                    
                    Dim trangThai As String = If(IsDBNull(row("TrangThai")), "Đã đăng ký", row("TrangThai").ToString())
                    Select Case trangThai
                        Case "Đã đăng ký"
                            cboTrangThai.SelectedIndex = 0
                        Case "Đã hủy"
                            cboTrangThai.SelectedIndex = 1
                        Case "Đã hoàn thành"
                            cboTrangThai.SelectedIndex = 2
                        Case Else
                            cboTrangThai.SelectedIndex = 0
                    End Select
                    
                    ' Hiển thị thông báo
                    MessageBox.Show($"Đã tải dữ liệu đăng ký: {maSV} - {maMH}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Không tìm thấy dữ liệu đăng ký!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi khi tải dữ liệu đăng ký: " & ex.Message & vbCrLf & "Stack Trace: " & ex.StackTrace, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnLuu_Click(sender As Object, e As EventArgs)
            Try
                If ValidateInput() Then
                    Dim dangKy As New DangKy()
                    dangKy.MaSV = cboSinhVien.SelectedValue.ToString()
                    dangKy.MaMH = cboMonHoc.SelectedValue.ToString()
                    dangKy.MaHK = cboHocKy.SelectedValue.ToString()
                    dangKy.NgayDangKy = dtpNgayDangKy.Value
                    dangKy.TrangThai = cboTrangThai.SelectedItem.ToString()

                    Dim success As Boolean
                    If isEditMode Then
                        success = DatabaseHelper.UpdateDangKy(dangKy)
                        If success Then
                            MessageBox.Show("Cập nhật đăng ký thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Me.DialogResult = DialogResult.OK
                            Me.Close()
                        Else
                            MessageBox.Show("Lỗi khi cập nhật dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    Else
                        success = DatabaseHelper.AddDangKy(dangKy)
                        If success Then
                            MessageBox.Show("Thêm đăng ký thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Me.DialogResult = DialogResult.OK
                            Me.Close()
                        Else
                            MessageBox.Show("Đã tồn tại đăng ký cho sinh viên này với môn học này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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

            If cboTrangThai.SelectedIndex = -1 Then
                MessageBox.Show("Vui lòng chọn trạng thái!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                cboTrangThai.Focus()
                Return False
            End If

            Return True
        End Function
    End Class
End Namespace 