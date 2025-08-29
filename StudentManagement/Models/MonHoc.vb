Imports System.ComponentModel.DataAnnotations

Namespace Models
    Public Class MonHoc
        <Key>
        Public Property MaMH As String

        <Required(ErrorMessage:="Tên môn học không được để trống")>
        <StringLength(100, ErrorMessage:="Tên môn học không được quá 100 ký tự")>
        Public Property TenMH As String

        <Required(ErrorMessage:="Số tín chỉ không được để trống")>
        <Range(1, 10, ErrorMessage:="Số tín chỉ phải từ 1 đến 10")>
        Public Property SoTinChi As Integer

        <StringLength(10, ErrorMessage:="Mã khoa không được quá 10 ký tự")>
        Public Property MaKhoa As String

        <StringLength(500, ErrorMessage:="Mô tả không được quá 500 ký tự")>
        Public Property MoTa As String

        <StringLength(20, ErrorMessage:="Trạng thái không được quá 20 ký tự")>
        Public Property TrangThai As String

        ' Navigation properties
        Public Overridable Property Khoa As Khoa
        Public Overridable Property DangKies As ICollection(Of DangKy)
        Public Overridable Property Diems As ICollection(Of Diem)
    End Class
End Namespace 