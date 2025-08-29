Imports System.ComponentModel.DataAnnotations

Namespace Models
    Public Class Lop
        <Key>
        Public Property MaLop As String

        <Required(ErrorMessage:="Tên lớp không được để trống")>
        <StringLength(100, ErrorMessage:="Tên lớp không được quá 100 ký tự")>
        Public Property TenLop As String

        <Required(ErrorMessage:="Mã khoa không được để trống")>
        <StringLength(10, ErrorMessage:="Mã khoa không được quá 10 ký tự")>
        Public Property MaKhoa As String

        Public Property SiSo As Integer

        Public Property NamNhapHoc As Integer?

        <StringLength(100, ErrorMessage:="Tên giáo viên chủ nhiệm không được quá 100 ký tự")>
        Public Property GiaoVienChuNhiem As String

        ' Navigation properties
        Public Overridable Property Khoa As Khoa
        Public Overridable Property SinhViens As ICollection(Of SinhVien)
    End Class
End Namespace 