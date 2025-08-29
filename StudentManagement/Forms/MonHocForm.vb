Imports System.Windows.Forms
Imports System.Drawing
Imports System.Data
Imports Microsoft.Data.SqlClient
Imports StudentManagement.Data
Imports StudentManagement.Models

Namespace Forms
    Public Class MonHocForm
        Inherits Form

        Private isEditMode As Boolean = False
        Private currentMaMH As String = ""

        ' Controls
        Private txtMaMH As TextBox
        Private txtTenMH As TextBox
        Private numSoTC As NumericUpDown
        Private cboKhoa As ComboBox
        Private btnLuu As Button
        Private btnHuy As Button

        Public Sub New()
            InitializeComponent()
            LoadComboData()
        End Sub

        Public Sub New(maMH As String)
            isEditMode = True
            currentMaMH = maMH
            InitializeComponent()
            LoadComboData()
            LoadMonHocData(maMH)
        End Sub

        Private Sub InitializeComponent()
            ' Thiết lập form
            Me.Text = If(isEditMode, "Sửa môn học", "Thêm môn học")
            Me.Size = New Size(400, 300)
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
            btnLuu.Location = New Point(150, 15)
            btnLuu.Size = New Size(80, 30)
            btnLuu.Text = "Lưu"
            btnLuu.BackColor = Color.LightGreen
            AddHandler btnLuu.Click, AddressOf BtnLuu_Click

            btnHuy = New Button()
            btnHuy.Location = New Point(240, 15)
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
            ' Mã môn học
            Dim lblMaMH As Label = New Label()
            lblMaMH.Location = New Point(20, 20)
            lblMaMH.Size = New Size(100, 20)
            lblMaMH.Text = "Mã môn học:"
            lblMaMH.Font = New Font("Arial", 10, FontStyle.Bold)

            txtMaMH = New TextBox()
            txtMaMH.Location = New Point(130, 20)
            txtMaMH.Size = New Size(200, 25)
            txtMaMH.Enabled = Not isEditMode

            ' Tên môn học
            Dim lblTenMH As Label = New Label()
            lblTenMH.Location = New Point(20, 60)
            lblTenMH.Size = New Size(100, 20)
            lblTenMH.Text = "Tên môn học:"
            lblTenMH.Font = New Font("Arial", 10, FontStyle.Bold)

            txtTenMH = New TextBox()
            txtTenMH.Location = New Point(130, 60)
            txtTenMH.Size = New Size(200, 25)

            ' Số tín chỉ
            Dim lblSoTC As Label = New Label()
            lblSoTC.Location = New Point(20, 100)
            lblSoTC.Size = New Size(100, 20)
            lblSoTC.Text = "Số tín chỉ:"
            lblSoTC.Font = New Font("Arial", 10, FontStyle.Bold)

            numSoTC = New NumericUpDown()
            numSoTC.Location = New Point(130, 100)
            numSoTC.Size = New Size(200, 25)
            numSoTC.Minimum = 1
            numSoTC.Maximum = 10
            numSoTC.Value = 3

            ' Khoa
            Dim lblKhoa As Label = New Label()
            lblKhoa.Location = New Point(20, 140)
            lblKhoa.Size = New Size(100, 20)
            lblKhoa.Text = "Khoa:"
            lblKhoa.Font = New Font("Arial", 10, FontStyle.Bold)

            cboKhoa = New ComboBox()
            cboKhoa.Location = New Point(130, 140)
            cboKhoa.Size = New Size(200, 25)
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList

            ' Thêm controls vào panel
            If Me.Controls.Count > 0 Then
                Dim mainPanel As Panel = CType(Me.Controls(0), Panel)
                mainPanel.Controls.AddRange({lblMaMH, txtMaMH, lblTenMH, txtTenMH, lblSoTC, numSoTC, lblKhoa, cboKhoa})
            Else
                ' Thêm controls trực tiếp vào form nếu không có panel
                Me.Controls.AddRange({lblMaMH, txtMaMH, lblTenMH, txtTenMH, lblSoTC, numSoTC, lblKhoa, cboKhoa})
            End If
        End Sub

        Private Sub LoadComboData()
            Try
                ' Load danh sách khoa
                Dim sqlKhoa As String = "SELECT MaKhoa, TenKhoa FROM Khoa ORDER BY TenKhoa"
                Dim dtKhoa As DataTable = DatabaseHelper.ExecuteQuery(sqlKhoa)
                If dtKhoa IsNot Nothing AndAlso dtKhoa.Rows.Count > 0 Then
                    cboKhoa.DataSource = dtKhoa
                    cboKhoa.DisplayMember = "TenKhoa"
                    cboKhoa.ValueMember = "MaKhoa"
                Else
                    MessageBox.Show("Không có dữ liệu khoa nào trong cơ sở dữ liệu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message & vbCrLf & "Stack Trace: " & ex.StackTrace, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub LoadMonHocData(maMH As String)
            Try
                Dim dt As DataTable = DatabaseHelper.GetMonHocByMaMH(maMH)

                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    Dim row As DataRow = dt.Rows(0)
                    
                    txtMaMH.Text = row("MaMH").ToString()
                    txtTenMH.Text = row("TenMH").ToString()
                    numSoTC.Value = If(IsDBNull(row("SoTinChi")), 3, Convert.ToDecimal(row("SoTinChi")))
                    
                    If Not IsDBNull(row("MaKhoa")) Then
                        cboKhoa.SelectedValue = row("MaKhoa").ToString()
                    End If
                    
                    ' Hiển thị thông báo
                    MessageBox.Show($"Đã tải dữ liệu môn học: {maMH}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Không tìm thấy dữ liệu môn học!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show("Lỗi khi tải dữ liệu môn học: " & ex.Message & vbCrLf & "Stack Trace: " & ex.StackTrace, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub BtnLuu_Click(sender As Object, e As EventArgs)
            Try
                If ValidateInput() Then
                    Dim monHoc As New MonHoc()
                    monHoc.MaMH = txtMaMH.Text.Trim()
                    monHoc.TenMH = txtTenMH.Text.Trim()
                    monHoc.SoTinChi = Convert.ToInt32(numSoTC.Value)
                    monHoc.MaKhoa = If(cboKhoa.SelectedValue IsNot Nothing, cboKhoa.SelectedValue.ToString(), Nothing)

                    Dim success As Boolean
                    If isEditMode Then
                        success = DatabaseHelper.UpdateMonHoc(monHoc)
                        If success Then
                            MessageBox.Show("Cập nhật môn học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Me.DialogResult = DialogResult.OK
                            Me.Close()
                        Else
                            MessageBox.Show("Lỗi khi cập nhật dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    Else
                        success = DatabaseHelper.AddMonHoc(monHoc)
                        If success Then
                            MessageBox.Show("Thêm môn học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Me.DialogResult = DialogResult.OK
                            Me.Close()
                        Else
                            MessageBox.Show("Đã tồn tại môn học với mã này!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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
            If String.IsNullOrEmpty(txtMaMH.Text.Trim()) Then
                MessageBox.Show("Vui lòng nhập mã môn học!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtMaMH.Focus()
                Return False
            End If

            If String.IsNullOrEmpty(txtTenMH.Text.Trim()) Then
                MessageBox.Show("Vui lòng nhập tên môn học!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtTenMH.Focus()
                Return False
            End If

            If numSoTC.Value < 1 Then
                MessageBox.Show("Số tín chỉ phải lớn hơn 0!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                numSoTC.Focus()
                Return False
            End If

            Return True
        End Function
    End Class
End Namespace 