Imports System.ComponentModel.DataAnnotations

Namespace Models
    Public Class DangKy
        <Key>
        Public Property MaDangKy As Integer

        <Required(ErrorMessage:="Mã sinh viên không được để trống")>
        <StringLength(10, ErrorMessage:="Mã sinh viên không được quá 10 ký tự")>
        Public Property MaSV As String

        <Required(ErrorMessage:="Mã môn học không được để trống")>
        <StringLength(10, ErrorMessage:="Mã môn học không được quá 10 ký tự")>
        Public Property MaMH As String

        <Required(ErrorMessage:="Mã học kỳ không được để trống")>
        <StringLength(10, ErrorMessage:="Mã học kỳ không được quá 10 ký tự")>
        Public Property MaHK As String

        Public Property NgayDangKy As DateTime?

        <StringLength(20, ErrorMessage:="Trạng thái không được quá 20 ký tự")>
        Public Property TrangThai As String

        ' Navigation properties
        Public Overridable Property SinhVien As SinhVien
        Public Overridable Property MonHoc As MonHoc
        Public Overridable Property HocKy As HocKy
    End Class
End Namespace 