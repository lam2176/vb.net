Imports System.ComponentModel.DataAnnotations

Namespace Models
    Public Class GiaoVien
        <Key>
        Public Property MaGV As String

        <Required(ErrorMessage:="Họ tên không được để trống")>
        <StringLength(100, ErrorMessage:="Họ tên không được quá 100 ký tự")>
        Public Property HoTen As String

        Public Property NgaySinh As DateTime?

        <StringLength(10, ErrorMessage:="Giới tính không được quá 10 ký tự")>
        Public Property GioiTinh As String

        <StringLength(200, ErrorMessage:="Địa chỉ không được quá 200 ký tự")>
        Public Property DiaChi As String

        <StringLength(15, ErrorMessage:="Số điện thoại không được quá 15 ký tự")>
        Public Property DienThoai As String

        <EmailAddress(ErrorMessage:="Email không hợp lệ")>
        <StringLength(100, ErrorMessage:="Email không được quá 100 ký tự")>
        Public Property Email As String

        <StringLength(10, ErrorMessage:="Mã khoa không được quá 10 ký tự")>
        Public Property MaKhoa As String

        <StringLength(50, ErrorMessage:="Chức vụ không được quá 50 ký tự")>
        Public Property ChucVu As String

        Public Property NgayVaoLam As DateTime?

        ' Navigation properties
        Public Overridable Property Khoa As Khoa
    End Class
End Namespace 