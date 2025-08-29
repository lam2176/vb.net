Imports System.ComponentModel.DataAnnotations

Namespace Models
    Public Class SinhVien
        <Key>
        Public Property MaSV As String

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

        <Required(ErrorMessage:="Mã lớp không được để trống")>
        <StringLength(10, ErrorMessage:="Mã lớp không được quá 10 ký tự")>
        Public Property MaLop As String

        Public Property NgayNhapHoc As DateTime?

        <StringLength(20, ErrorMessage:="Trạng thái không được quá 20 ký tự")>
        Public Property TrangThai As String

        ' Navigation properties
        Public Overridable Property Lop As Lop
        Public Overridable Property DangKies As ICollection(Of DangKy)
        Public Overridable Property Diems As ICollection(Of Diem)
    End Class
End Namespace 