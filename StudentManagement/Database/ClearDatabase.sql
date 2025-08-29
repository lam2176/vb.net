-- Script xóa dữ liệu cũ trong database
USE QuanLySinhVien
GO

-- Xóa dữ liệu theo thứ tự để tránh vi phạm ràng buộc khóa ngoại
    DELETE FROM Diem
    DELETE FROM DangKy
    DELETE FROM SinhVien
    DELETE FROM MonHoc
    DELETE FROM GiaoVien
    DELETE FROM Lop
    DELETE FROM HocKy
    DELETE FROM Khoa

-- Reset identity columns
DBCC CHECKIDENT ('Diem', RESEED, 0)
DBCC CHECKIDENT ('DangKy', RESEED, 0)

PRINT 'Đã xóa tất cả dữ liệu trong database QuanLySinhVien'
PRINT 'Bây giờ bạn có thể chạy lại script CreateDatabase.sql để thêm dữ liệu mẫu' 