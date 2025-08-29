Imports System.Windows.Forms
Imports StudentManagement.Forms
Imports StudentManagement.Data
Imports Microsoft.Data.SqlClient

Module Program
    <STAThread>
    Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        
        Try
            ' Tạm thời bỏ qua kiểm tra database để test UI
            ' Dim connection As SqlConnection = DatabaseHelper.GetConnection()
            ' connection.Open()
            ' connection.Close()
            
            ' Dim testResult As String = DatabaseHelper.TestConnection()
            ' If testResult.Contains("Lỗi") OrElse testResult.Contains("thiếu") Then
            '     MessageBox.Show("Cảnh báo kết nối cơ sở dữ liệu: " & testResult & vbCrLf & 
            '                   "Vui lòng kiểm tra:" & vbCrLf &
            '                   "1. SQL Server đã được cài đặt và đang chạy" & vbCrLf &
            '                   "2. Database QuanLySinhVien đã được tạo" & vbCrLf &
            '                   "3. Connection string trong DatabaseHelper.vb đã đúng" & vbCrLf &
            '                   "4. Script CreateDatabase.sql đã được chạy thành công", 
            '                   "Cảnh báo Kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            ' End If
            
            ' Khởi chạy form chính
            Application.Run(New MainForm())
        Catch ex As Exception
            MessageBox.Show("Lỗi khởi động ứng dụng: " & ex.Message & vbCrLf & 
                          "Vui lòng kiểm tra:" & vbCrLf &
                          "1. SQL Server đã được cài đặt và đang chạy" & vbCrLf &
                          "2. Database QuanLySinhVien đã được tạo" & vbCrLf &
                          "3. Connection string trong DatabaseHelper.vb đã đúng", 
                          "Lỗi Kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Module 