Imports System.ComponentModel.DataAnnotations

Namespace Models
    Public Class Khoa
        <Key>
        Public Property MaKhoa As String

        <Required(ErrorMessage:="Tên khoa không được để trống")>
        <StringLength(100, ErrorMessage:="Tên khoa không được quá 100 ký tự")>
        Public Property TenKhoa As String

        <StringLength(200, ErrorMessage:="Địa chỉ không được quá 200 ký tự")>
        Public Property DiaChi As String

        <StringLength(15, ErrorMessage:="Số điện thoại không được quá 15 ký tự")>
        Public Property DienThoai As String

        <EmailAddress(ErrorMessage:="Email không hợp lệ")>
        <StringLength(100, ErrorMessage:="Email không được quá 100 ký tự")>
        Public Property Email As String

        Public Property NgayThanhLap As DateTime?

        ' Navigation properties
        Public Overridable Property Lops As ICollection(Of Lop)
        Public Overridable Property GiaoViens As ICollection(Of GiaoVien)
        Public Overridable Property MonHocs As ICollection(Of MonHoc)
    End Class
End Namespace 