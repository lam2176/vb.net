
-- Tạo database
CREATE DATABASE QuanLySinhVien
GO

USE QuanLySinhVien
GO

-- Bảng Khoa
CREATE TABLE Khoa (
    MaKhoa VARCHAR(10) PRIMARY KEY,
    TenKhoa NVARCHAR(100) NOT NULL,
    DiaChi NVARCHAR(200),
    DienThoai VARCHAR(15),
    Email VARCHAR(100),
    NgayThanhLap DATE DEFAULT GETDATE()
)

-- Bảng Lớp
CREATE TABLE Lop (
    MaLop VARCHAR(10) PRIMARY KEY,
    TenLop NVARCHAR(100) NOT NULL,
    MaKhoa VARCHAR(10) NOT NULL,
    SiSo INT DEFAULT 0,
    NamNhapHoc INT,
    GiaoVienChuNhiem NVARCHAR(100),
    FOREIGN KEY (MaKhoa) REFERENCES Khoa(MaKhoa) ON DELETE CASCADE
)

-- Bảng Giáo viên
CREATE TABLE GiaoVien (
    MaGV VARCHAR(10) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    NgaySinh DATE,
    GioiTinh NVARCHAR(10) CHECK (GioiTinh IN (N'Nam', N'Nữ')),
    DiaChi NVARCHAR(200),
    DienThoai VARCHAR(15),
    Email VARCHAR(100),
    MaKhoa VARCHAR(10),
    ChucVu NVARCHAR(50),
    NgayVaoLam DATE DEFAULT GETDATE(),
    FOREIGN KEY (MaKhoa) REFERENCES Khoa(MaKhoa) ON DELETE SET NULL
)

-- Bảng Sinh viên
CREATE TABLE SinhVien (
    MaSV VARCHAR(10) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    NgaySinh DATE,
    GioiTinh NVARCHAR(10) CHECK (GioiTinh IN (N'Nam', N'Nữ')),
    DiaChi NVARCHAR(200),
    DienThoai VARCHAR(15),
    Email VARCHAR(100),
    MaLop VARCHAR(10) NOT NULL,
    NgayNhapHoc DATE DEFAULT GETDATE(),
    TrangThai NVARCHAR(20) DEFAULT N'Đang học' CHECK (TrangThai IN (N'Đang học', N'Tạm nghỉ', N'Đã tốt nghiệp', N'Bị đình chỉ')),
    FOREIGN KEY (MaLop) REFERENCES Lop(MaLop) ON DELETE CASCADE
)

-- Bảng Học kỳ
CREATE TABLE HocKy (
    MaHK VARCHAR(10) PRIMARY KEY,
    TenHK NVARCHAR(50) NOT NULL,
    NamHoc VARCHAR(10) NOT NULL,
    NgayBatDau DATE,
    NgayKetThuc DATE,
    TrangThai NVARCHAR(20) DEFAULT N'Chưa bắt đầu' CHECK (TrangThai IN (N'Chưa bắt đầu', N'Đang diễn ra', N'Đã kết thúc'))
)

-- Bảng Môn học
CREATE TABLE MonHoc (
    MaMH VARCHAR(10) PRIMARY KEY,
    TenMH NVARCHAR(100) NOT NULL,
    SoTinChi INT NOT NULL CHECK (SoTinChi > 0),
    MaKhoa VARCHAR(10),
    MoTa NVARCHAR(500),
    TrangThai NVARCHAR(20) DEFAULT N'Hoạt động' CHECK (TrangThai IN (N'Hoạt động', N'Không hoạt động')),
    FOREIGN KEY (MaKhoa) REFERENCES Khoa(MaKhoa) ON DELETE SET NULL
)

-- Bảng Đăng ký môn học
CREATE TABLE DangKy (
    MaDangKy INT IDENTITY(1,1) PRIMARY KEY,
    MaSV VARCHAR(10) NOT NULL,
    MaMH VARCHAR(10) NOT NULL,
    MaHK VARCHAR(10) NOT NULL,
    NgayDangKy DATETIME DEFAULT GETDATE(),
    TrangThai NVARCHAR(20) DEFAULT N'Đã đăng ký' CHECK (TrangThai IN (N'Đã đăng ký', N'Đã hủy', N'Đã hoàn thành')),
    FOREIGN KEY (MaSV) REFERENCES SinhVien(MaSV) ON DELETE CASCADE,
    FOREIGN KEY (MaMH) REFERENCES MonHoc(MaMH) ON DELETE CASCADE,
    FOREIGN KEY (MaHK) REFERENCES HocKy(MaHK) ON DELETE CASCADE,
    UNIQUE (MaSV, MaMH, MaHK)
)

-- Bảng Điểm
CREATE TABLE Diem (
    MaDiem INT IDENTITY(1,1) PRIMARY KEY,
    MaSV VARCHAR(10) NOT NULL,
    MaMH VARCHAR(10) NOT NULL,
    MaHK VARCHAR(10) NOT NULL,
    DiemChuyenCan DECIMAL(4,2) CHECK (DiemChuyenCan >= 0 AND DiemChuyenCan <= 10),
    DiemGiuaKy DECIMAL(4,2) CHECK (DiemGiuaKy >= 0 AND DiemGiuaKy <= 10),
    DiemCuoiKy DECIMAL(4,2) CHECK (DiemCuoiKy >= 0 AND DiemCuoiKy <= 10),
    DiemTB DECIMAL(4,2) CHECK (DiemTB >= 0 AND DiemTB <= 10),
    GhiChu NVARCHAR(200),
    NgayCapNhat DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (MaSV) REFERENCES SinhVien(MaSV) ON DELETE CASCADE,
    FOREIGN KEY (MaMH) REFERENCES MonHoc(MaMH) ON DELETE CASCADE,
    FOREIGN KEY (MaHK) REFERENCES HocKy(MaHK) ON DELETE CASCADE,
    UNIQUE (MaSV, MaMH, MaHK)
)

-- Tạo Index để tối ưu hiệu suất
CREATE INDEX IX_SinhVien_MaLop ON SinhVien(MaLop)
CREATE INDEX IX_Lop_MaKhoa ON Lop(MaKhoa)
CREATE INDEX IX_GiaoVien_MaKhoa ON GiaoVien(MaKhoa)
CREATE INDEX IX_MonHoc_MaKhoa ON MonHoc(MaKhoa)
CREATE INDEX IX_DangKy_MaSV ON DangKy(MaSV)
CREATE INDEX IX_DangKy_MaMH ON DangKy(MaMH)
CREATE INDEX IX_Diem_MaSV ON Diem(MaSV)
CREATE INDEX IX_Diem_MaMH ON Diem(MaMH)

-- Thêm dữ liệu mẫu
IF NOT EXISTS (SELECT 1 FROM Khoa WHERE MaKhoa = 'CNTT')
    INSERT INTO Khoa (MaKhoa, TenKhoa, DiaChi, DienThoai, Email) VALUES
    ('CNTT', N'Công nghệ thông tin', N'Tầng 3, Tòa A', '0123456789', 'cntt@university.edu.vn')

IF NOT EXISTS (SELECT 1 FROM Khoa WHERE MaKhoa = 'KT')
    INSERT INTO Khoa (MaKhoa, TenKhoa, DiaChi, DienThoai, Email) VALUES
    ('KT', N'Kinh tế', N'Tầng 2, Tòa B', '0123456790', 'kt@university.edu.vn')
	
IF NOT EXISTS (SELECT 1 FROM Khoa WHERE MaKhoa = 'YK')
    INSERT INTO Khoa (MaKhoa, TenKhoa, DiaChi, DienThoai, Email) VALUES
    ('YK', N'Y khoa', N'Tầng 2, Tòa C', '0987654321', 'yk@university.edu.vn')

IF NOT EXISTS (SELECT 1 FROM Khoa WHERE MaKhoa = 'NN')
    INSERT INTO Khoa (MaKhoa, TenKhoa, DiaChi, DienThoai, Email) VALUES
    ('NN', N'Ngoại ngữ', N'Tầng 1, Tòa C', '0123456791', 'nn@university.edu.vn')

IF NOT EXISTS (SELECT 1 FROM Lop WHERE MaLop = 'CNTT01')
    INSERT INTO Lop (MaLop, TenLop, MaKhoa, SiSo, NamNhapHoc, GiaoVienChuNhiem) VALUES
    ('CNTT01', N'Lớp CNTT Th1', 'CNTT', 30, 2023, N'Nguyễn Văn A')

IF NOT EXISTS (SELECT 1 FROM Lop WHERE MaLop = 'CNTT02')
    INSERT INTO Lop (MaLop, TenLop, MaKhoa, SiSo, NamNhapHoc, GiaoVienChuNhiem) VALUES
    ('CNTT02', N'Lớp CNTT Th2', 'CNTT', 28, 2023, N'Trần Thị B')

IF NOT EXISTS (SELECT 1 FROM Lop WHERE MaLop = 'YK01')
    INSERT INTO Lop (MaLop, TenLop, MaKhoa, SiSo, NamNhapHoc, GiaoVienChuNhiem) VALUES
    ('YK01', N'Lớp Y khoa Y1', 'YK', 25, 2023, N'Nguyễn Văn E')

IF NOT EXISTS (SELECT 1 FROM Lop WHERE MaLop = 'KT01')
    INSERT INTO Lop (MaLop, TenLop, MaKhoa, SiSo, NamNhapHoc, GiaoVienChuNhiem) VALUES
    ('KT01', N'Lớp Kinh tế K1', 'KT', 35, 2023, N'Lê Văn C')

IF NOT EXISTS (SELECT 1 FROM Lop WHERE MaLop = 'NN01')
    INSERT INTO Lop (MaLop, TenLop, MaKhoa, SiSo, NamNhapHoc, GiaoVienChuNhiem) VALUES
    ('NN01', N'Lớp Ngoại ngữ K1', 'NN', 25, 2023, N'Phạm Thị D')

IF NOT EXISTS (SELECT 1 FROM GiaoVien WHERE MaGV = 'GV001')
    INSERT INTO GiaoVien (MaGV, HoTen, NgaySinh, GioiTinh, DiaChi, DienThoai, Email, MaKhoa, ChucVu) VALUES
    ('GV001', N'Nguyễn Văn A', '1980-05-15', N'Nam', N'Hà Nội', '0987654321', 'nguyenvana@university.edu.vn', 'CNTT', N'Giảng viên')

IF NOT EXISTS (SELECT 1 FROM GiaoVien WHERE MaGV = 'GV002')
    INSERT INTO GiaoVien (MaGV, HoTen, NgaySinh, GioiTinh, DiaChi, DienThoai, Email, MaKhoa, ChucVu) VALUES
    ('GV002', N'Trần Thị B', '1985-08-20', N'Nữ', N'Hà Nội', '0987654322', 'tranthib@university.edu.vn', 'CNTT', N'Giảng viên')

IF NOT EXISTS (SELECT 1 FROM GiaoVien WHERE MaGV = 'GV003')
    INSERT INTO GiaoVien (MaGV, HoTen, NgaySinh, GioiTinh, DiaChi, DienThoai, Email, MaKhoa, ChucVu) VALUES
    ('GV003', N'Lê Văn C', '1975-12-10', N'Nam', N'Hà Nội', '0987654323', 'levanc@university.edu.vn', 'KT', N'Trưởng khoa')

IF NOT EXISTS (SELECT 1 FROM GiaoVien WHERE MaGV = 'GV004')
    INSERT INTO GiaoVien (MaGV, HoTen, NgaySinh, GioiTinh, DiaChi, DienThoai, Email, MaKhoa, ChucVu) VALUES
    ('GV004', N'Phạm Thị D', '1982-03-25', N'Nữ', N'Hà Nội', '0987654324', 'phamthid@university.edu.vn', 'NN', N'Giảng viên')

IF NOT EXISTS (SELECT 1 FROM SinhVien WHERE MaSV = 'SV001')
    INSERT INTO SinhVien (MaSV, HoTen, NgaySinh, GioiTinh, DiaChi, DienThoai, Email, MaLop) VALUES
    ('SV001', N'Nguyễn Tùng Lâm', '2006-07-21', N'Nam', N'Hà Nội', '0123456789', 'tunglam@email.com', 'CNTT01')

IF NOT EXISTS (SELECT 1 FROM SinhVien WHERE MaSV = 'SV002')
    INSERT INTO SinhVien (MaSV, HoTen, NgaySinh, GioiTinh, DiaChi, DienThoai, Email, MaLop) VALUES
    ('SV002', N'Lê Mạnh Linh', '2006-03-20', N'Nam', N'Bắc Giang', '0123456790', 'manhlinh@email.com', 'CNTT01')

IF NOT EXISTS (SELECT 1 FROM SinhVien WHERE MaSV = 'SV003')
    INSERT INTO SinhVien (MaSV, HoTen, NgaySinh, GioiTinh, DiaChi, DienThoai, Email, MaLop) VALUES
    ('SV003', N'Trần Xuân Thành', '2006-05-10', N'Nam', N'Nam Định', '0123456791', 'xuanthanh@email.com', 'YK01')

IF NOT EXISTS (SELECT 1 FROM SinhVien WHERE MaSV = 'SV004')
    INSERT INTO SinhVien (MaSV, HoTen, NgaySinh, GioiTinh, DiaChi, DienThoai, Email, MaLop) VALUES
    ('SV004', N'Phạm Duy Phát', '2006-07-25', N'Nam', N'Hải Phòng', '0123456792', 'duyphat@email.com', 'KT01')

IF NOT EXISTS (SELECT 1 FROM SinhVien WHERE MaSV = 'SV005')
    INSERT INTO SinhVien (MaSV, HoTen, NgaySinh, GioiTinh, DiaChi, DienThoai, Email, MaLop) VALUES
    ('SV005', N'Trần Nam Anh', '2006-09-30', N'Nam', N'Hải Dương', '0123456793', 'hoangvanem@email.com', 'NN01')

IF NOT EXISTS (SELECT 1 FROM HocKy WHERE MaHK = 'HK1-2025')
    INSERT INTO HocKy (MaHK, TenHK, NamHoc, NgayBatDau, NgayKetThuc, TrangThai) VALUES
    ('HK1-2025', N'Học kỳ 1', '2025-2026', '2025-09-01', '2026-01-15', N'Đã kết thúc')

IF NOT EXISTS (SELECT 1 FROM HocKy WHERE MaHK = 'HK2-2026')
    INSERT INTO HocKy (MaHK, TenHK, NamHoc, NgayBatDau, NgayKetThuc, TrangThai) VALUES
    ('HK2-2026', N'Học kỳ 2', '2025-2026', '2026-02-01', '2026-06-15', N'Đang diễn ra')

IF NOT EXISTS (SELECT 1 FROM HocKy WHERE MaHK = 'HK1-2026')
    INSERT INTO HocKy (MaHK, TenHK, NamHoc, NgayBatDau, NgayKetThuc, TrangThai) VALUES
    ('HK1-2026', N'Học kỳ 1', '2026-2027', '2026-09-01', '2027-01-15', N'Chưa bắt đầu')

IF NOT EXISTS (SELECT 1 FROM MonHoc WHERE MaMH = 'MH001')
    INSERT INTO MonHoc (MaMH, TenMH, SoTinChi, MaKhoa, MoTa) VALUES
    ('MH001', N'Lập trình C#', 3, 'CNTT', N'Môn học cơ bản về lập trình C#')

IF NOT EXISTS (SELECT 1 FROM MonHoc WHERE MaMH = 'MH002')
    INSERT INTO MonHoc (MaMH, TenMH, SoTinChi, MaKhoa, MoTa) VALUES
    ('MH002', N'Cơ sở dữ liệu', 3, 'CNTT', N'Môn học về thiết kế và quản lý CSDL')

IF NOT EXISTS (SELECT 1 FROM MonHoc WHERE MaMH = 'MH003')
    INSERT INTO MonHoc (MaMH, TenMH, SoTinChi, MaKhoa, MoTa) VALUES
    ('MH003', N'Lập trình Web', 3, 'CNTT', N'Môn học về phát triển ứng dụng web')

IF NOT EXISTS (SELECT 1 FROM MonHoc WHERE MaMH = 'MH004')
    INSERT INTO MonHoc (MaMH, TenMH, SoTinChi, MaKhoa, MoTa) VALUES
    ('MH004', N'Kinh tế học', 3, 'KT', N'Môn học cơ bản về kinh tế')

IF NOT EXISTS (SELECT 1 FROM MonHoc WHERE MaMH = 'MH005')
    INSERT INTO MonHoc (MaMH, TenMH, SoTinChi, MaKhoa, MoTa) VALUES
    ('MH005', N'Tiếng Anh', 2, 'NN', N'Môn học tiếng Anh cơ bản')

-- Thêm dữ liệu mẫu cho bảng Diem
IF NOT EXISTS (SELECT 1 FROM Diem WHERE MaSV = 'SV001' AND MaMH = 'MH001' AND MaHK = 'HK1-2025')
    INSERT INTO Diem (MaSV, MaMH, MaHK, DiemChuyenCan, DiemGiuaKy, DiemCuoiKy, DiemTB, GhiChu, NgayCapNhat) VALUES
    ('SV001', 'MH001', 'HK1-2025', 8.5, 7.5, 8.0, 8.0, N'Cần cải thiện điểm giữa kỳ', GETDATE())

IF NOT EXISTS (SELECT 1 FROM Diem WHERE MaSV = 'SV001' AND MaMH = 'MH002' AND MaHK = 'HK1-2025')
    INSERT INTO Diem (MaSV, MaMH, MaHK, DiemChuyenCan, DiemGiuaKy, DiemCuoiKy, DiemTB, GhiChu, NgayCapNhat) VALUES
    ('SV001', 'MH002', 'HK1-2025', 9.0, 8.5, 9.0, 8.8, N'Kết quả tốt', GETDATE())

IF NOT EXISTS (SELECT 1 FROM Diem WHERE MaSV = 'SV002' AND MaMH = 'MH001' AND MaHK = 'HK1-2025')
    INSERT INTO Diem (MaSV, MaMH, MaHK, DiemChuyenCan, DiemGiuaKy, DiemCuoiKy, DiemTB, GhiChu, NgayCapNhat) VALUES
    ('SV002', 'MH001', 'HK1-2025', 7.5, 8.0, 8.5, 8.0, N'Tiến bộ đều', GETDATE())

IF NOT EXISTS (SELECT 1 FROM Diem WHERE MaSV = 'SV002' AND MaMH = 'MH003' AND MaHK = 'HK1-2025')
    INSERT INTO Diem (MaSV, MaMH, MaHK, DiemChuyenCan, DiemGiuaKy, DiemCuoiKy, DiemTB, GhiChu, NgayCapNhat) VALUES
    ('SV002', 'MH003', 'HK1-2025', 8.0, 7.0, 8.5, 7.8, N'Cần chăm chỉ hơn', GETDATE())

IF NOT EXISTS (SELECT 1 FROM Diem WHERE MaSV = 'SV003' AND MaMH = 'MH004' AND MaHK = 'HK1-2025')
    INSERT INTO Diem (MaSV, MaMH, MaHK, DiemChuyenCan, DiemGiuaKy, DiemCuoiKy, DiemTB, GhiChu, NgayCapNhat) VALUES
    ('SV003', 'MH004', 'HK1-2025', 9.5, 9.0, 9.5, 9.3, N'Xuất sắc', GETDATE())

IF NOT EXISTS (SELECT 1 FROM Diem WHERE MaSV = 'SV004' AND MaMH = 'MH004' AND MaHK = 'HK1-2025')
    INSERT INTO Diem (MaSV, MaMH, MaHK, DiemChuyenCan, DiemGiuaKy, DiemCuoiKy, DiemTB, GhiChu, NgayCapNhat) VALUES
    ('SV004', 'MH004', 'HK1-2025', 8.0, 7.5, 8.0, 7.8, N'Kết quả khá', GETDATE())

IF NOT EXISTS (SELECT 1 FROM Diem WHERE MaSV = 'SV005' AND MaMH = 'MH005' AND MaHK = 'HK1-2025')
    INSERT INTO Diem (MaSV, MaMH, MaHK, DiemChuyenCan, DiemGiuaKy, DiemCuoiKy, DiemTB, GhiChu, NgayCapNhat) VALUES
    ('SV005', 'MH005', 'HK1-2025', 7.0, 6.5, 7.5, 7.0, N'Cần cải thiện', GETDATE())

IF NOT EXISTS (SELECT 1 FROM Diem WHERE MaSV = 'SV001' AND MaMH = 'MH003' AND MaHK = 'HK2-2026')
    INSERT INTO Diem (MaSV, MaMH, MaHK, DiemChuyenCan, DiemGiuaKy, DiemCuoiKy, DiemTB, GhiChu, NgayCapNhat) VALUES
    ('SV001', 'MH003', 'HK2-2026', 8.5, 8.0, 8.5, 8.3, N'Tiến bộ tốt', GETDATE())

IF NOT EXISTS (SELECT 1 FROM Diem WHERE MaSV = 'SV002' AND MaMH = 'MH002' AND MaHK = 'HK2-2026')
    INSERT INTO Diem (MaSV, MaMH, MaHK, DiemChuyenCan, DiemGiuaKy, DiemCuoiKy, DiemTB, GhiChu, NgayCapNhat) VALUES
    ('SV002', 'MH002', 'HK2-2026', 9.0, 8.5, 9.0, 8.8, N'Kết quả xuất sắc', GETDATE())

-- Cập nhật số lượng sinh viên trong lớp
UPDATE Lop SET SiSo = (SELECT COUNT(*) FROM SinhVien WHERE SinhVien.MaLop = Lop.MaLop) 
