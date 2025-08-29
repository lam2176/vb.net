# Hệ thống Quản lý Sinh viên - VB.NET

## Mô tả
Hệ thống quản lý sinh viên được phát triển bằng VB.NET với giao diện Windows Forms và cơ sở dữ liệu SQL Server. Hệ thống cung cấp các chức năng quản lý thông tin sinh viên, môn học, điểm số và thống kê.

## Cấu trúc Cơ sở dữ liệu

### Các bảng chính:

1. **Khoa** - Quản lý thông tin các khoa
   - MaKhoa (PK)
   - TenKhoa
   - DiaChi
   - DienThoai
   - Email
   - NgayThanhLap

2. **Lớp** - Quản lý thông tin các lớp học
   - MaLop (PK)
   - TenLop
   - MaKhoa (FK)
   - SiSo
   - NamNhapHoc
   - GiaoVienChuNhiem

3. **Sinh viên** - Quản lý thông tin sinh viên
   - MaSV (PK)
   - HoTen
   - NgaySinh
   - GioiTinh
   - DiaChi
   - DienThoai
   - Email
   - MaLop (FK)
   - NgayNhapHoc
   - TrangThai

4. **Giáo viên** - Quản lý thông tin giáo viên
   - MaGV (PK)
   - HoTen
   - NgaySinh
   - GioiTinh
   - DiaChi
   - DienThoai
   - Email
   - MaKhoa (FK)
   - ChucVu
   - NgayVaoLam

5. **Học kỳ** - Quản lý thông tin học kỳ
   - MaHK (PK)
   - TenHK
   - NamHoc
   - NgayBatDau
   - NgayKetThuc
   - TrangThai

6. **Môn học** - Quản lý thông tin môn học
   - MaMH (PK)
   - TenMH
   - SoTinChi
   - MaKhoa (FK)
   - MoTa
   - TrangThai

7. **Đăng ký** - Quản lý đăng ký môn học
   - MaDangKy (PK)
   - MaSV (FK)
   - MaMH (FK)
   - MaHK (FK)
   - NgayDangKy
   - TrangThai

8. **Điểm** - Quản lý điểm số sinh viên
   - MaDiem (PK)
   - MaSV (FK)
   - MaMH (FK)
   - MaHK (FK)
   - DiemChuyenCan
   - DiemGiuaKy
   - DiemCuoiKy
   - DiemTB
   - GhiChu
   - NgayCapNhat

## Quan hệ ràng buộc

- **Khoa** → **Lớp** (1:N)
- **Khoa** → **Giáo viên** (1:N)
- **Khoa** → **Môn học** (1:N)
- **Lớp** → **Sinh viên** (1:N)
- **Sinh viên** → **Đăng ký** (1:N)
- **Sinh viên** → **Điểm** (1:N)
- **Môn học** → **Đăng ký** (1:N)
- **Môn học** → **Điểm** (1:N)
- **Học kỳ** → **Đăng ký** (1:N)
- **Học kỳ** → **Điểm** (1:N)

## Tính năng chính

### 1. Quản lý Sinh viên
- Thêm, sửa, xóa thông tin sinh viên
- Tìm kiếm sinh viên theo từ khóa
- Hiển thị danh sách sinh viên với thông tin lớp và khoa

### 2. Quản lý Môn học
- Xem danh sách môn học
- Hiển thị thông tin khoa của môn học

### 3. Quản lý Điểm
- Thêm, sửa điểm cho sinh viên
- Quản lý điểm chuyên cần, giữa kỳ, cuối kỳ
- Tính điểm trung bình
- Ghi chú cho điểm

### 4. Thống kê
- Tổng số sinh viên
- Tổng số môn học
- Tổng số giáo viên
- Tổng số khoa
- Tổng số lớp

## Yêu cầu hệ thống

### Phần mềm cần thiết:
- Visual Studio 2019/2022 hoặc .NET 6.0 SDK
- SQL Server (Express hoặc cao hơn)
- Windows 10/11

### Cấu hình:
- .NET 6.0
- Windows Forms
- SQL Server Client

## Hướng dẫn cài đặt

### Bước 1: Chuẩn bị cơ sở dữ liệu
1. Cài đặt SQL Server (Express hoặc cao hơn)
2. Mở SQL Server Management Studio
3. Chạy script `StudentManagement/Database/CreateDatabase.sql` để tạo database và các bảng

**Lưu ý:** Nếu gặp lỗi "Violation of PRIMARY KEY constraint" khi chạy script, có nghĩa là dữ liệu đã tồn tại. Bạn có thể:
- Chạy script `StudentManagement/Database/ClearDatabase.sql` trước để xóa dữ liệu cũ
- Hoặc script đã được cập nhật để kiểm tra trước khi thêm dữ liệu, nên có thể chạy lại an toàn

### Bước 2: Cấu hình kết nối
1. Mở file `StudentManagement/Data/DatabaseHelper.vb`
2. Sửa connection string trong biến `ConnectionString` cho phù hợp với máy của bạn:
```vb
Private Shared ReadOnly ConnectionString As String = "Data Source=.\SQLEXPRESS;Initial Catalog=QuanLySinhVien;Integrated Security=True;TrustServerCertificate=True"
```

### Bước 3: Build và chạy ứng dụng
1. Mở solution `StudentManagement.sln` trong Visual Studio
2. Build solution (Ctrl+Shift+B)
3. Chạy ứng dụng (F5)

## Cấu trúc thư mục

```
StudentManagement/
├── Database/
│   └── CreateDatabase.sql
├── Data/
│   └── DatabaseHelper.vb
├── Forms/
│   ├── MainForm.vb
│   ├── SinhVienForm.vb
│   └── DiemForm.vb
├── Models/
│   ├── Khoa.vb
│   ├── Lop.vb
│   ├── GiaoVien.vb
│   ├── SinhVien.vb
│   ├── HocKy.vb
│   ├── MonHoc.vb
│   ├── DangKy.vb
│   └── Diem.vb
├── Program.vb
└── StudentManagement.vbproj
```

## Tính năng bảo mật và validation

- Validation dữ liệu đầu vào
- Kiểm tra ràng buộc khóa ngoại
- Xử lý lỗi kết nối database
- Kiểm tra trùng lặp dữ liệu
- Validation email format
- Kiểm tra điểm trong khoảng 0-10

## Giao diện người dùng

- Giao diện Windows Forms hiện đại
- Tab-based navigation
- DataGridView để hiển thị dữ liệu
- Form dialog cho thêm/sửa
- Thông báo lỗi và thành công
- Tìm kiếm real-time

## Hướng dẫn sử dụng

### Thêm sinh viên mới:
1. Chọn tab "Quản lý Sinh viên"
2. Nhấn nút "Thêm"
3. Điền thông tin sinh viên
4. Nhấn "Lưu"

### Sửa thông tin sinh viên:
1. Chọn sinh viên trong danh sách
2. Nhấn nút "Sửa"
3. Sửa thông tin cần thiết
4. Nhấn "Lưu"

### Thêm điểm:
1. Chọn tab "Quản lý Điểm"
2. Nhấn nút "Thêm điểm"
3. Chọn sinh viên, môn học, học kỳ
4. Nhập điểm
5. Nhấn "Lưu"

### Tìm kiếm sinh viên:
1. Nhập từ khóa vào ô tìm kiếm
2. Nhấn nút "Tìm kiếm"
3. Kết quả sẽ hiển thị trong bảng

## Lưu ý

- Đảm bảo SQL Server đang chạy trước khi khởi động ứng dụng
- Kiểm tra connection string phù hợp với cấu hình SQL Server
- Backup database trước khi thực hiện các thay đổi lớn
- Đảm bảo quyền truy cập database cho user hiện tại

## Tác giả

Hệ thống được phát triển bằng VB.NET với kiến trúc 3-layer:
- Presentation Layer (Forms)
- Business Logic Layer (Models)
- Data Access Layer (DatabaseHelper) 