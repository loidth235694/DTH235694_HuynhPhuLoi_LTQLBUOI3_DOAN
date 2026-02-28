INSERT INTO TaiKhoan (TenDangNhap, MatKhau, VaiTro)
VALUES (N'admin', N'123', N'Admin');

INSERT INTO TaiKhoan (TenDangNhap, MatKhau, VaiTro)
VALUES (N'nv1', N'123', N'NhanVien');

ALTER TABLE dbo.MayTinh
ADD MaMay NVARCHAR(50) NOT NULL DEFAULT('');
select * from dbo.MayTinh

EXEC sp_rename 'dbo.MayTinh.DangSuDung', 'TrangThai', 'COLUMN';
