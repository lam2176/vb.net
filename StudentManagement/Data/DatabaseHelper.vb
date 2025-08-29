Imports Microsoft.Data.SqlClient
Imports System.Data
Imports System.Windows.Forms
Imports StudentManagement.Models

Namespace Data
    Public Class DatabaseHelper
        Private Shared ReadOnly ConnectionString As String = "Data Source=TUNGLAM2107\SQLEXPRESS;Initial Catalog=QuanLySinhVien;Integrated Security=True;TrustServerCertificate=True;Connection Timeout=30"

        ' Phương thức lấy kết nối
        Public Shared Function GetConnection() As SqlConnection
            Return New SqlConnection(ConnectionString)
        End Function

        ' Phương thức thực thi câu lệnh SQL không trả về dữ liệu
        Public Shared Function ExecuteNonQuery(sql As String, Optional parameters As SqlParameter() = Nothing) As Integer
            Using connection As SqlConnection = GetConnection()
                Using command As SqlCommand = New SqlCommand(sql, connection)
                    If parameters IsNot Nothing Then
                        command.Parameters.AddRange(parameters)
                    End If
                    connection.Open()
                    Return command.ExecuteNonQuery()
                End Using
            End Using
        End Function

        ' Phương thức thực thi câu lệnh SQL trả về DataTable
        Public Shared Function ExecuteQuery(sql As String, Optional parameters As SqlParameter() = Nothing) As DataTable
            Using connection As SqlConnection = GetConnection()
                Using command As SqlCommand = New SqlCommand(sql, connection)
                    If parameters IsNot Nothing Then
                        command.Parameters.AddRange(parameters)
                    End If
                    Using adapter As SqlDataAdapter = New SqlDataAdapter(command)
                        Dim dataTable As DataTable = New DataTable()
                        adapter.Fill(dataTable)
                        Return dataTable
                    End Using
                End Using
            End Using
        End Function

        ' Phương thức thực thi câu lệnh SQL trả về giá trị đơn
        Public Shared Function ExecuteScalar(sql As String, Optional parameters As SqlParameter() = Nothing) As Object
            Using connection As SqlConnection = GetConnection()
                Using command As SqlCommand = New SqlCommand(sql, connection)
                    If parameters IsNot Nothing Then
                        command.Parameters.AddRange(parameters)
                    End If
                    connection.Open()
                    Return command.ExecuteScalar()
                End Using
            End Using
        End Function

        ' Phương thức lấy tất cả sinh viên
        Public Shared Function GetAllSinhVien() As DataTable
            Dim sql As String = "SELECT sv.*, l.TenLop, k.TenKhoa FROM SinhVien sv " &
                               "INNER JOIN Lop l ON sv.MaLop = l.MaLop " &
                               "INNER JOIN Khoa k ON l.MaKhoa = k.MaKhoa " &
                               "ORDER BY sv.MaSV"
            Return ExecuteQuery(sql)
        End Function

        ' Phương thức lấy tất cả môn học
        Public Shared Function GetAllMonHoc() As DataTable
            Dim sql As String = "SELECT mh.*, k.TenKhoa FROM MonHoc mh " &
                               "LEFT JOIN Khoa k ON mh.MaKhoa = k.MaKhoa " &
                               "ORDER BY mh.MaMH"
            Return ExecuteQuery(sql)
        End Function

        ' Phương thức lấy tất cả điểm
        Public Shared Function GetAllDiem() As DataTable
            Dim sql As String = "SELECT d.*, sv.HoTen AS TenSinhVien, mh.TenMH, hk.TenHK " &
                               "FROM Diem d " &
                               "INNER JOIN SinhVien sv ON d.MaSV = sv.MaSV " &
                               "INNER JOIN MonHoc mh ON d.MaMH = mh.MaMH " &
                               "INNER JOIN HocKy hk ON d.MaHK = hk.MaHK " &
                               "ORDER BY d.MaSV, d.MaMH"
            Return ExecuteQuery(sql)
        End Function

        ' Phương thức thêm sinh viên mới
        Public Shared Function AddSinhVien(sinhVien As SinhVien) As Boolean
            Try
                ' Kiểm tra xem sinh viên đã tồn tại chưa
                Dim checkSql As String = "SELECT COUNT(*) FROM SinhVien WHERE MaSV = @MaSV"
                Dim checkParam As SqlParameter() = {New SqlParameter("@MaSV", sinhVien.MaSV)}
                Dim existingCount As Integer = Convert.ToInt32(ExecuteScalar(checkSql, checkParam))
                
                If existingCount > 0 Then
                    Return False ' Sinh viên đã tồn tại
                End If

                Dim sql As String = "INSERT INTO SinhVien (MaSV, HoTen, NgaySinh, GioiTinh, DiaChi, DienThoai, Email, MaLop, NgayNhapHoc, TrangThai) " &
                                   "VALUES (@MaSV, @HoTen, @NgaySinh, @GioiTinh, @DiaChi, @DienThoai, @Email, @MaLop, @NgayNhapHoc, @TrangThai)"

                Dim parameters As SqlParameter() = {
                    New SqlParameter("@MaSV", sinhVien.MaSV),
                    New SqlParameter("@HoTen", sinhVien.HoTen),
                    New SqlParameter("@NgaySinh", If(sinhVien.NgaySinh.HasValue, sinhVien.NgaySinh.Value, DBNull.Value)),
                    New SqlParameter("@GioiTinh", If(String.IsNullOrEmpty(sinhVien.GioiTinh), DBNull.Value, sinhVien.GioiTinh)),
                    New SqlParameter("@DiaChi", If(String.IsNullOrEmpty(sinhVien.DiaChi), DBNull.Value, sinhVien.DiaChi)),
                    New SqlParameter("@DienThoai", If(String.IsNullOrEmpty(sinhVien.DienThoai), DBNull.Value, sinhVien.DienThoai)),
                    New SqlParameter("@Email", If(String.IsNullOrEmpty(sinhVien.Email), DBNull.Value, sinhVien.Email)),
                    New SqlParameter("@MaLop", sinhVien.MaLop),
                    New SqlParameter("@NgayNhapHoc", If(sinhVien.NgayNhapHoc.HasValue, sinhVien.NgayNhapHoc.Value, DBNull.Value)),
                    New SqlParameter("@TrangThai", If(String.IsNullOrEmpty(sinhVien.TrangThai), "Đang học", sinhVien.TrangThai))
                }

                ExecuteNonQuery(sql, parameters)
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Function

        ' Phương thức cập nhật sinh viên
        Public Shared Function UpdateSinhVien(sinhVien As SinhVien) As Boolean
            Try
                Dim sql As String = "UPDATE SinhVien SET HoTen = @HoTen, NgaySinh = @NgaySinh, GioiTinh = @GioiTinh, " &
                                   "DiaChi = @DiaChi, DienThoai = @DienThoai, Email = @Email, MaLop = @MaLop, " &
                                   "NgayNhapHoc = @NgayNhapHoc, TrangThai = @TrangThai WHERE MaSV = @MaSV"

                Dim parameters As SqlParameter() = {
                    New SqlParameter("@MaSV", sinhVien.MaSV),
                    New SqlParameter("@HoTen", sinhVien.HoTen),
                    New SqlParameter("@NgaySinh", If(sinhVien.NgaySinh.HasValue, sinhVien.NgaySinh.Value, DBNull.Value)),
                    New SqlParameter("@GioiTinh", If(String.IsNullOrEmpty(sinhVien.GioiTinh), DBNull.Value, sinhVien.GioiTinh)),
                    New SqlParameter("@DiaChi", If(String.IsNullOrEmpty(sinhVien.DiaChi), DBNull.Value, sinhVien.DiaChi)),
                    New SqlParameter("@DienThoai", If(String.IsNullOrEmpty(sinhVien.DienThoai), DBNull.Value, sinhVien.DienThoai)),
                    New SqlParameter("@Email", If(String.IsNullOrEmpty(sinhVien.Email), DBNull.Value, sinhVien.Email)),
                    New SqlParameter("@MaLop", sinhVien.MaLop),
                    New SqlParameter("@NgayNhapHoc", If(sinhVien.NgayNhapHoc.HasValue, sinhVien.NgayNhapHoc.Value, DBNull.Value)),
                    New SqlParameter("@TrangThai", If(String.IsNullOrEmpty(sinhVien.TrangThai), "Đang học", sinhVien.TrangThai))
                }

                ExecuteNonQuery(sql, parameters)
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Function

        ' Phương thức xóa sinh viên
        Public Shared Function DeleteSinhVien(maSV As String) As Boolean
            Try
                Dim sql As String = "DELETE FROM SinhVien WHERE MaSV = @MaSV"
                Dim parameters As SqlParameter() = {New SqlParameter("@MaSV", maSV)}
                ExecuteNonQuery(sql, parameters)
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Function

        ' Phương thức thêm điểm
        Public Shared Function AddDiem(diem As Diem) As Boolean
            Try
                ' Kiểm tra xem điểm đã tồn tại chưa
                Dim checkSql As String = "SELECT COUNT(*) FROM Diem WHERE MaSV = @MaSV AND MaMH = @MaMH AND MaHK = @MaHK"
                Dim checkParam As SqlParameter() = {
                    New SqlParameter("@MaSV", diem.MaSV),
                    New SqlParameter("@MaMH", diem.MaMH),
                    New SqlParameter("@MaHK", diem.MaHK)
                }
                Dim existingCount As Integer = Convert.ToInt32(ExecuteScalar(checkSql, checkParam))
                
                If existingCount > 0 Then
                    Return False ' Điểm đã tồn tại
                End If

                Dim sql As String = "INSERT INTO Diem (MaSV, MaMH, MaHK, DiemChuyenCan, DiemGiuaKy, DiemCuoiKy, DiemTB, GhiChu, NgayCapNhat) " &
                                   "VALUES (@MaSV, @MaMH, @MaHK, @DiemChuyenCan, @DiemGiuaKy, @DiemCuoiKy, @DiemTB, @GhiChu, @NgayCapNhat)"

                Dim parameters As SqlParameter() = {
                    New SqlParameter("@MaSV", diem.MaSV),
                    New SqlParameter("@MaMH", diem.MaMH),
                    New SqlParameter("@MaHK", diem.MaHK),
                    New SqlParameter("@DiemChuyenCan", If(diem.DiemChuyenCan.HasValue, diem.DiemChuyenCan.Value, DBNull.Value)),
                    New SqlParameter("@DiemGiuaKy", If(diem.DiemGiuaKy.HasValue, diem.DiemGiuaKy.Value, DBNull.Value)),
                    New SqlParameter("@DiemCuoiKy", If(diem.DiemCuoiKy.HasValue, diem.DiemCuoiKy.Value, DBNull.Value)),
                    New SqlParameter("@DiemTB", If(diem.DiemTB.HasValue, diem.DiemTB.Value, DBNull.Value)),
                    New SqlParameter("@GhiChu", If(String.IsNullOrEmpty(diem.GhiChu), DBNull.Value, diem.GhiChu)),
                    New SqlParameter("@NgayCapNhat", DateTime.Now)
                }

                ExecuteNonQuery(sql, parameters)
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Function

        ' Phương thức cập nhật điểm
        Public Shared Function UpdateDiem(diem As Diem) As Boolean
            Try
                Dim sql As String = "UPDATE Diem SET DiemChuyenCan = @DiemChuyenCan, DiemGiuaKy = @DiemGiuaKy, " &
                                   "DiemCuoiKy = @DiemCuoiKy, DiemTB = @DiemTB, GhiChu = @GhiChu, NgayCapNhat = @NgayCapNhat " &
                                   "WHERE MaSV = @MaSV AND MaMH = @MaMH AND MaHK = @MaHK"

                Dim parameters As SqlParameter() = {
                    New SqlParameter("@MaSV", diem.MaSV),
                    New SqlParameter("@MaMH", diem.MaMH),
                    New SqlParameter("@MaHK", diem.MaHK),
                    New SqlParameter("@DiemChuyenCan", If(diem.DiemChuyenCan.HasValue, diem.DiemChuyenCan.Value, DBNull.Value)),
                    New SqlParameter("@DiemGiuaKy", If(diem.DiemGiuaKy.HasValue, diem.DiemGiuaKy.Value, DBNull.Value)),
                    New SqlParameter("@DiemCuoiKy", If(diem.DiemCuoiKy.HasValue, diem.DiemCuoiKy.Value, DBNull.Value)),
                    New SqlParameter("@DiemTB", If(diem.DiemTB.HasValue, diem.DiemTB.Value, DBNull.Value)),
                    New SqlParameter("@GhiChu", If(String.IsNullOrEmpty(diem.GhiChu), DBNull.Value, diem.GhiChu)),
                    New SqlParameter("@NgayCapNhat", DateTime.Now)
                }

                ExecuteNonQuery(sql, parameters)
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Function

        ' Phương thức xóa điểm
        Public Shared Function DeleteDiem(maSV As String, maMH As String, maHK As String) As Boolean
            Try
                Dim sql As String = "DELETE FROM Diem WHERE MaSV = @MaSV AND MaMH = @MaMH AND MaHK = @MaHK"
                Dim parameters As SqlParameter() = {
                    New SqlParameter("@MaSV", maSV),
                    New SqlParameter("@MaMH", maMH),
                    New SqlParameter("@MaHK", maHK)
                }
                ExecuteNonQuery(sql, parameters)
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Function

        ' Phương thức lấy điểm theo khóa
        Public Shared Function GetDiemByKey(maSV As String, maMH As String, maHK As String) As DataTable
            Try
                Dim sql As String = "SELECT * FROM Diem WHERE MaSV = @MaSV AND MaMH = @MaMH AND MaHK = @MaHK"
                Dim parameters As SqlParameter() = {
                    New SqlParameter("@MaSV", maSV),
                    New SqlParameter("@MaMH", maMH),
                    New SqlParameter("@MaHK", maHK)
                }
                Return ExecuteQuery(sql, parameters)
            Catch ex As Exception
                MessageBox.Show("Lỗi khi lấy dữ liệu điểm: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return New DataTable()
            End Try
        End Function

        ' Phương thức lấy sinh viên theo mã
        Public Shared Function GetSinhVienByMaSV(maSV As String) As DataTable
            Try
                Dim sql As String = "SELECT * FROM SinhVien WHERE MaSV = @MaSV"
                Dim parameters As SqlParameter() = {New SqlParameter("@MaSV", maSV)}
                Return ExecuteQuery(sql, parameters)
            Catch ex As Exception
                MessageBox.Show("Lỗi khi lấy dữ liệu sinh viên: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return New DataTable()
            End Try
        End Function

        ' Phương thức tìm kiếm sinh viên
        Public Shared Function SearchSinhVien(keyword As String) As DataTable
            Dim sql As String = "SELECT sv.*, l.TenLop, k.TenKhoa FROM SinhVien sv " &
                               "INNER JOIN Lop l ON sv.MaLop = l.MaLop " &
                               "INNER JOIN Khoa k ON l.MaKhoa = k.MaKhoa " &
                               "WHERE sv.MaSV LIKE @Keyword OR sv.HoTen LIKE @Keyword OR sv.Email LIKE @Keyword " &
                               "ORDER BY sv.MaSV"

            Dim parameters As SqlParameter() = {
                New SqlParameter("@Keyword", "%" & keyword & "%")
            }

            Return ExecuteQuery(sql, parameters)
        End Function

        ' Phương thức lấy tất cả đăng ký môn học
        Public Shared Function GetAllDangKy() As DataTable
            Dim sql As String = "SELECT dk.*, sv.HoTen AS TenSinhVien, mh.TenMH " &
                               "FROM DangKy dk " &
                               "INNER JOIN SinhVien sv ON dk.MaSV = sv.MaSV " &
                               "INNER JOIN MonHoc mh ON dk.MaMH = mh.MaMH " &
                               "ORDER BY dk.MaSV, dk.MaMH"
            Return ExecuteQuery(sql)
        End Function

        ' Phương thức thêm môn học
        Public Shared Function AddMonHoc(monHoc As MonHoc) As Boolean
            Try
                ' Kiểm tra xem môn học đã tồn tại chưa
                Dim checkSql As String = "SELECT COUNT(*) FROM MonHoc WHERE MaMH = @MaMH"
                Dim checkParam As SqlParameter() = {New SqlParameter("@MaMH", monHoc.MaMH)}
                Dim existingCount As Integer = Convert.ToInt32(ExecuteScalar(checkSql, checkParam))
                
                If existingCount > 0 Then
                    Return False ' Môn học đã tồn tại
                End If

                Dim sql As String = "INSERT INTO MonHoc (MaMH, TenMH, SoTinChi, MaKhoa) VALUES (@MaMH, @TenMH, @SoTinChi, @MaKhoa)"
                Dim parameters As SqlParameter() = {
                    New SqlParameter("@MaMH", monHoc.MaMH),
                    New SqlParameter("@TenMH", monHoc.TenMH),
                    New SqlParameter("@SoTinChi", monHoc.SoTinChi),
                    New SqlParameter("@MaKhoa", If(monHoc.MaKhoa, DBNull.Value, monHoc.MaKhoa))
                }
                ExecuteNonQuery(sql, parameters)
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Function

        ' Phương thức cập nhật môn học
        Public Shared Function UpdateMonHoc(monHoc As MonHoc) As Boolean
            Try
                Dim sql As String = "UPDATE MonHoc SET TenMH = @TenMH, SoTinChi = @SoTinChi, MaKhoa = @MaKhoa WHERE MaMH = @MaMH"
                Dim parameters As SqlParameter() = {
                    New SqlParameter("@MaMH", monHoc.MaMH),
                    New SqlParameter("@TenMH", monHoc.TenMH),
                    New SqlParameter("@SoTinChi", monHoc.SoTinChi),
                    New SqlParameter("@MaKhoa", If(monHoc.MaKhoa, DBNull.Value, monHoc.MaKhoa))
                }
                ExecuteNonQuery(sql, parameters)
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Function

        ' Phương thức xóa môn học
        Public Shared Function DeleteMonHoc(maMH As String) As Boolean
            Try
                Dim sql As String = "DELETE FROM MonHoc WHERE MaMH = @MaMH"
                Dim parameters As SqlParameter() = {New SqlParameter("@MaMH", maMH)}
                ExecuteNonQuery(sql, parameters)
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Function

        ' Phương thức lấy môn học theo mã
        Public Shared Function GetMonHocByMaMH(maMH As String) As DataTable
            Try
                Dim sql As String = "SELECT * FROM MonHoc WHERE MaMH = @MaMH"
                Dim parameters As SqlParameter() = {New SqlParameter("@MaMH", maMH)}
                Return ExecuteQuery(sql, parameters)
            Catch ex As Exception
                MessageBox.Show("Lỗi khi lấy dữ liệu môn học: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return New DataTable()
            End Try
        End Function

        ' Phương thức thêm đăng ký môn học
        Public Shared Function AddDangKy(dangKy As DangKy) As Boolean
            Try
                ' Kiểm tra xem đăng ký đã tồn tại chưa
                Dim checkSql As String = "SELECT COUNT(*) FROM DangKy WHERE MaSV = @MaSV AND MaMH = @MaMH AND MaHK = @MaHK"
                Dim checkParam As SqlParameter() = {
                    New SqlParameter("@MaSV", dangKy.MaSV),
                    New SqlParameter("@MaMH", dangKy.MaMH),
                    New SqlParameter("@MaHK", dangKy.MaHK)
                }
                Dim existingCount As Integer = Convert.ToInt32(ExecuteScalar(checkSql, checkParam))
                
                If existingCount > 0 Then
                    MessageBox.Show($"Đã tồn tại đăng ký cho sinh viên {dangKy.MaSV} với môn học {dangKy.MaMH} trong học kỳ {dangKy.MaHK} (số lượng: {existingCount})", "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return False ' Đăng ký đã tồn tại
                End If

                Dim sql As String = "INSERT INTO DangKy (MaSV, MaMH, MaHK, NgayDangKy, TrangThai) VALUES (@MaSV, @MaMH, @MaHK, @NgayDangKy, @TrangThai)"
                Dim parameters As SqlParameter() = {
                    New SqlParameter("@MaSV", dangKy.MaSV),
                    New SqlParameter("@MaMH", dangKy.MaMH),
                    New SqlParameter("@MaHK", dangKy.MaHK),
                    New SqlParameter("@NgayDangKy", dangKy.NgayDangKy),
                    New SqlParameter("@TrangThai", dangKy.TrangThai)
                }
                ExecuteNonQuery(sql, parameters)
                Return True
            Catch ex As Exception
                MessageBox.Show("Lỗi khi thêm đăng ký: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            End Try
        End Function

        ' Phương thức cập nhật đăng ký môn học
        Public Shared Function UpdateDangKy(dangKy As DangKy) As Boolean
            Try
                Dim sql As String = "UPDATE DangKy SET NgayDangKy = @NgayDangKy, TrangThai = @TrangThai WHERE MaSV = @MaSV AND MaMH = @MaMH AND MaHK = @MaHK"
                Dim parameters As SqlParameter() = {
                    New SqlParameter("@MaSV", dangKy.MaSV),
                    New SqlParameter("@MaMH", dangKy.MaMH),
                    New SqlParameter("@MaHK", dangKy.MaHK),
                    New SqlParameter("@NgayDangKy", dangKy.NgayDangKy),
                    New SqlParameter("@TrangThai", dangKy.TrangThai)
                }
                ExecuteNonQuery(sql, parameters)
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Function

        ' Phương thức xóa đăng ký môn học
        Public Shared Function DeleteDangKy(maSV As String, maMH As String, maHK As String) As Boolean
            Try
                Dim sql As String = "DELETE FROM DangKy WHERE MaSV = @MaSV AND MaMH = @MaMH AND MaHK = @MaHK"
                Dim parameters As SqlParameter() = {
                    New SqlParameter("@MaSV", maSV),
                    New SqlParameter("@MaMH", maMH),
                    New SqlParameter("@MaHK", maHK)
                }
                ExecuteNonQuery(sql, parameters)
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Function

        ' Phương thức lấy đăng ký theo khóa
        Public Shared Function GetDangKyByKey(maSV As String, maMH As String, maHK As String) As DataTable
            Try
                Dim sql As String = "SELECT * FROM DangKy WHERE MaSV = @MaSV AND MaMH = @MaMH AND MaHK = @MaHK"
                Dim parameters As SqlParameter() = {
                    New SqlParameter("@MaSV", maSV),
                    New SqlParameter("@MaMH", maMH),
                    New SqlParameter("@MaHK", maHK)
                }
                Return ExecuteQuery(sql, parameters)
            Catch ex As Exception
                MessageBox.Show("Lỗi khi lấy dữ liệu đăng ký: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return New DataTable()
            End Try
        End Function

        ' Phương thức lấy thống kê
        Public Shared Function GetStatistics() As DataTable
            Dim sql As String = "SELECT " &
                               "(SELECT COUNT(*) FROM SinhVien) AS TongSinhVien, " &
                               "(SELECT COUNT(*) FROM MonHoc) AS TongMonHoc, " &
                               "(SELECT COUNT(*) FROM GiaoVien) AS TongGiaoVien, " &
                               "(SELECT COUNT(*) FROM Khoa) AS TongKhoa, " &
                               "(SELECT COUNT(*) FROM Lop) AS TongLop"

            Return ExecuteQuery(sql)
        End Function

        ' Phương thức lấy danh sách sinh viên đã đăng ký môn học (cho nhập điểm)
        Public Shared Function GetSinhVienDangKy() As DataTable
            Dim sql As String = "SELECT DISTINCT sv.MaSV, sv.HoTen " &
                               "FROM SinhVien sv " &
                               "INNER JOIN DangKy dk ON sv.MaSV = dk.MaSV " &
                               "ORDER BY sv.HoTen"
            Return ExecuteQuery(sql)
        End Function

        ' Phương thức lấy danh sách môn học đã đăng ký của một sinh viên
        Public Shared Function GetMonHocDangKyBySinhVien(maSV As String) As DataTable
            Dim sql As String = "SELECT DISTINCT mh.MaMH, mh.TenMH, dk.MaHK, hk.TenHK " &
                               "FROM MonHoc mh " &
                               "INNER JOIN DangKy dk ON mh.MaMH = dk.MaMH " &
                               "INNER JOIN HocKy hk ON dk.MaHK = hk.MaHK " &
                               "WHERE dk.MaSV = @MaSV " &
                               "ORDER BY mh.TenMH, dk.MaHK"
            Dim parameters As SqlParameter() = {New SqlParameter("@MaSV", maSV)}
            Return ExecuteQuery(sql, parameters)
        End Function

        ' Phương thức lấy đăng ký môn học theo sinh viên
        Public Shared Function GetDangKyBySinhVien(maSV As String) As DataTable
            Try
                Dim sql As String = "SELECT dk.MaSV, sv.HoTen, dk.MaMH, mh.TenMH, dk.MaHK, hk.TenHK, " &
                                   "dk.NgayDangKy, dk.TrangThai " &
                                   "FROM DangKy dk " &
                                   "INNER JOIN SinhVien sv ON dk.MaSV = sv.MaSV " &
                                   "INNER JOIN MonHoc mh ON dk.MaMH = mh.MaMH " &
                                   "INNER JOIN HocKy hk ON dk.MaHK = hk.MaHK " &
                                   "WHERE dk.MaSV = @MaSV " &
                                   "ORDER BY dk.MaHK, mh.TenMH"
                Dim parameters As SqlParameter() = {New SqlParameter("@MaSV", maSV)}
                Return ExecuteQuery(sql, parameters)
            Catch ex As Exception
                MessageBox.Show("Lỗi khi lấy dữ liệu đăng ký: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return New DataTable()
            End Try
        End Function

        ' Phương thức lấy điểm theo sinh viên
        Public Shared Function GetDiemBySinhVien(maSV As String) As DataTable
            Try
                Dim sql As String = "SELECT d.MaSV, sv.HoTen AS TenSinhVien, d.MaMH, mh.TenMH, d.MaHK, hk.TenHK, " &
                                   "d.DiemChuyenCan, d.DiemGiuaKy, d.DiemCuoiKy, d.DiemTB, d.GhiChu " &
                                   "FROM Diem d " &
                                   "INNER JOIN SinhVien sv ON d.MaSV = sv.MaSV " &
                                   "INNER JOIN MonHoc mh ON d.MaMH = mh.MaMH " &
                                   "INNER JOIN HocKy hk ON d.MaHK = hk.MaHK " &
                                   "WHERE d.MaSV = @MaSV " &
                                   "ORDER BY d.MaHK, mh.TenMH"
                Dim parameters As SqlParameter() = {New SqlParameter("@MaSV", maSV)}
                Return ExecuteQuery(sql, parameters)
            Catch ex As Exception
                MessageBox.Show("Lỗi khi lấy dữ liệu điểm: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return New DataTable()
            End Try
        End Function

        ' Phương thức kiểm tra kết nối và dữ liệu
        Public Shared Function TestConnection() As String
            Try
                Using connection As SqlConnection = GetConnection()
                    connection.Open()
                    
                    ' Kiểm tra các bảng có tồn tại không
                    Dim tables As String() = {"Khoa", "Lop", "GiaoVien", "SinhVien", "HocKy", "MonHoc", "DangKy", "Diem"}
                    Dim missingTables As New List(Of String)
                    
                    For Each table As String In tables
                        Try
                            Dim sql As String = $"SELECT COUNT(*) FROM {table}"
                            Dim count As Integer = Convert.ToInt32(ExecuteScalar(sql))
                            If count = 0 Then
                                missingTables.Add($"{table} (0 dòng)")
                            End If
                        Catch ex As Exception
                            missingTables.Add($"{table} (lỗi: {ex.Message})")
                        End Try
                    Next
                    
                    If missingTables.Count > 0 Then
                        Return "Các bảng thiếu hoặc không có dữ liệu: " & String.Join(", ", missingTables)
                    Else
                        Return "Kết nối thành công và tất cả bảng đều có dữ liệu"
                    End If
                End Using
            Catch ex As Exception
                Return "Lỗi kết nối: " & ex.Message
            End Try
        End Function

        ' Phương thức kiểm tra dữ liệu đăng ký
        Public Shared Function TestDangKyData() As String
            Try
                ' Kiểm tra số lượng đăng ký
                Dim countSql As String = "SELECT COUNT(*) FROM DangKy"
                Dim totalCount As Integer = Convert.ToInt32(ExecuteScalar(countSql))
                
                Dim result As String = $"Tổng số đăng ký: {totalCount}" & vbCrLf
                
                If totalCount > 0 Then
                    ' Lấy một số đăng ký mẫu
                    Dim sampleSql As String = "SELECT TOP 5 dk.*, sv.HoTen, mh.TenMH, hk.TenHK " &
                                             "FROM DangKy dk " &
                                             "INNER JOIN SinhVien sv ON dk.MaSV = sv.MaSV " &
                                             "INNER JOIN MonHoc mh ON dk.MaMH = mh.MaMH " &
                                             "INNER JOIN HocKy hk ON dk.MaHK = hk.MaHK"
                    Dim dt As DataTable = ExecuteQuery(sampleSql)
                    
                    result &= "Mẫu đăng ký:" & vbCrLf
                    For Each row As DataRow In dt.Rows
                        result &= $"- {row("MaSV")} ({row("HoTen")}) đăng ký {row("MaMH")} ({row("TenMH")}) - HK: {row("MaHK")} ({row("TenHK")})" & vbCrLf
                    Next
                Else
                    result &= "Không có dữ liệu đăng ký nào!"
                End If
                
                Return result
            Catch ex As Exception
                Return "Lỗi khi kiểm tra dữ liệu đăng ký: " & ex.Message
            End Try
        End Function
    End Class
End Namespace 