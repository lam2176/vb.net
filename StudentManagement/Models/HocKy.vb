Imports System.ComponentModel.DataAnnotations

Namespace Models
    Public Class HocKy
        <Key>
        Public Property MaHK As String

        <Required(ErrorMessage:="Tên học kỳ không được để trống")>
        <StringLength(50, ErrorMessage:="Tên học kỳ không được quá 50 ký tự")>
        Public Property TenHK As String

        <Required(ErrorMessage:="Năm học không được để trống")>
        <StringLength(10, ErrorMessage:="Năm học không được quá 10 ký tự")>
        Public Property NamHoc As String

        Public Property NgayBatDau As DateTime?

        Public Property NgayKetThuc As DateTime?

        <StringLength(20, ErrorMessage:="Trạng thái không được quá 20 ký tự")>
        Public Property TrangThai As String

        ' Navigation properties
        Public Overridable Property DangKies As ICollection(Of DangKy)
        Public Overridable Property Diems As ICollection(Of Diem)
    End Class
End Namespace 