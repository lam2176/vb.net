Imports System.ComponentModel.DataAnnotations

Namespace Models
    Public Class Diem
        <Key>
        Public Property MaDiem As Integer

        <Required(ErrorMessage:="Mã sinh viên không được để trống")>
        <StringLength(10, ErrorMessage:="Mã sinh viên không được quá 10 ký tự")>
        Public Property MaSV As String

        <Required(ErrorMessage:="Mã môn học không được để trống")>
        <StringLength(10, ErrorMessage:="Mã môn học không được quá 10 ký tự")>
        Public Property MaMH As String

        <Required(ErrorMessage:="Mã học kỳ không được để trống")>
        <StringLength(10, ErrorMessage:="Mã học kỳ không được quá 10 ký tự")>
        Public Property MaHK As String

        <Range(0, 10, ErrorMessage:="Điểm chuyên cần phải từ 0 đến 10")>
        Public Property DiemChuyenCan As Decimal?

        <Range(0, 10, ErrorMessage:="Điểm giữa kỳ phải từ 0 đến 10")>
        Public Property DiemGiuaKy As Decimal?

        <Range(0, 10, ErrorMessage:="Điểm cuối kỳ phải từ 0 đến 10")>
        Public Property DiemCuoiKy As Decimal?

        <Range(0, 10, ErrorMessage:="Điểm trung bình phải từ 0 đến 10")>
        Public Property DiemTB As Decimal?

        <StringLength(200, ErrorMessage:="Ghi chú không được quá 200 ký tự")>
        Public Property GhiChu As String

        Public Property NgayCapNhat As DateTime?

        ' Navigation properties
        Public Overridable Property SinhVien As SinhVien
        Public Overridable Property MonHoc As MonHoc
        Public Overridable Property HocKy As HocKy
    End Class
End Namespace 