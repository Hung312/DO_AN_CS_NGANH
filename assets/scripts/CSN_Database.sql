-- ============================================================================
-- Unified Database Creation, Migration, Constraints, Views & Seed Script
-- Project: Quan Ly Cua Hang Ban May Tinh (CSN)
-- ============================================================================

IF DB_ID('CSN') IS NULL
BEGIN
    CREATE DATABASE [CSN];
END
GO

USE [CSN];
GO

SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

-- ============================================================================
-- 1. Address Entities: Tinh_ThanhPho & Phuong_Huyen
-- ============================================================================
IF OBJECT_ID('dbo.Tinh_ThanhPho', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Tinh_ThanhPho](
        [MaTinh] [varchar](20) NOT NULL,
        [TenTinh] [nvarchar](100) NOT NULL,
        CONSTRAINT [PK_Tinh_ThanhPho] PRIMARY KEY CLUSTERED ([MaTinh] ASC)
    ) ON [PRIMARY];
END
GO

IF OBJECT_ID('dbo.Phuong_Huyen', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Phuong_Huyen](
        [MaPhuongHuyen] [varchar](20) NOT NULL,
        [TenPhuongHuyen] [nvarchar](100) NOT NULL,
        [MaTinh] [varchar](20) NOT NULL,
        CONSTRAINT [PK_Phuong_Huyen] PRIMARY KEY CLUSTERED ([MaPhuongHuyen] ASC),
        CONSTRAINT [FK_Phuong_Huyen_Tinh_ThanhPho] FOREIGN KEY ([MaTinh])
            REFERENCES [dbo].[Tinh_ThanhPho]([MaTinh])
    ) ON [PRIMARY];
END
GO

-- Seed Tinh_ThanhPho (Idempotent)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Tinh_ThanhPho])
BEGIN
    INSERT INTO [dbo].[Tinh_ThanhPho] ([MaTinh], [TenTinh]) VALUES
    ('T01', N'Vĩnh Long'),
    ('T02', N'Cần Thơ'),
    ('T03', N'TP. Hồ Chí Minh'),
    ('T04', N'Tiền Giang'),
    ('T05', N'Đồng Tháp'),
    ('T06', N'An Giang'),
    ('T07', N'Hà Nội'),
    ('T08', N'Đà Nẵng'),
    ('T09', N'Trà Vinh');
END
GO

-- Seed Phuong_Huyen (Idempotent)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Phuong_Huyen])
BEGIN
    INSERT INTO [dbo].[Phuong_Huyen] ([MaPhuongHuyen], [TenPhuongHuyen], [MaTinh]) VALUES
    -- Vĩnh Long
    ('PH01', N'Phường 1 - TP. Vĩnh Long', 'T01'),
    ('PH02', N'Phường 4 - TP. Vĩnh Long', 'T01'),
    ('PH03', N'Huyện Long Hồ', 'T01'),
    ('PH04', N'TX. Bình Minh', 'T01'),
    -- Cần Thơ
    ('PH05', N'Quận Ninh Kiều', 'T02'),
    ('PH06', N'Quận Cái Răng', 'T02'),
    ('PH07', N'Quận Bình Thủy', 'T02'),
    -- TP. Hồ Chí Minh
    ('PH08', N'Quận 1', 'T03'),
    ('PH09', N'Quận 3', 'T03'),
    ('PH10', N'Quận Bình Thạnh', 'T03'),
    ('PH11', N'TP. Thủ Đức', 'T03'),
    -- Tiền Giang
    ('PH12', N'TP. Mỹ Tho', 'T04'),
    ('PH13', N'Huyện Châu Thành', 'T04'),
    -- Đồng Tháp
    ('PH14', N'TP. Cao Lãnh', 'T05'),
    ('PH15', N'TP. Sa Đéc', 'T05'),
    -- An Giang
    ('PH16', N'TP. Long Xuyên', 'T06'),
    ('PH17', N'TP. Châu Đốc', 'T06'),
    -- Hà Nội
    ('PH18', N'Quận Hoàn Kiếm', 'T07'),
    ('PH19', N'Quận Cầu Giấy', 'T07'),
    -- Đà Nẵng
    ('PH20', N'Quận Hải Châu', 'T08'),
    ('PH21', N'Quận Sơn Trà', 'T08'),
    -- Trà Vinh
    ('PH22', N'TP. Trà Vinh', 'T09'),
    ('PH23', N'Huyện Châu Thành - Trà Vinh', 'T09');
END
GO

-- ============================================================================
-- 2. Core Entities
-- ============================================================================
IF OBJECT_ID('dbo.Nha_Cung_Cap', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Nha_Cung_Cap](
        [MaNCC] [varchar](50) NOT NULL,
        [TenNCC] [nvarchar](50) NOT NULL,
        CONSTRAINT [PK_Nha_Cung_Cap] PRIMARY KEY CLUSTERED ([MaNCC] ASC)
    ) ON [PRIMARY];
END
GO

IF OBJECT_ID('dbo.May_Tinh', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[May_Tinh](
        [MaMT] [varchar](50) NOT NULL,
        [TenMT] [nvarchar](50) NOT NULL,
        [DonGia] [real] NOT NULL,
        [SoLuong] [int] NOT NULL,
        [MaNCC] [varchar](50) NOT NULL,
        CONSTRAINT [PK_May_Tinh] PRIMARY KEY CLUSTERED ([MaMT] ASC),
        CONSTRAINT [FK_May_Tinh_Nha_Cung_Cap] FOREIGN KEY ([MaNCC])
            REFERENCES [dbo].[Nha_Cung_Cap]([MaNCC])
    ) ON [PRIMARY];
END
GO

IF OBJECT_ID('dbo.Khach_Hang', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Khach_Hang](
        [MaKH] [varchar](50) NOT NULL,
        [HoTenKH] [nvarchar](50) NOT NULL,
        [SDT] [varchar](50) NOT NULL,
        [DiaChiCuThe] [nvarchar](150) NOT NULL,
        [MaPhuongHuyen] [varchar](20) NOT NULL,
        CONSTRAINT [PK_Khach_Hang] PRIMARY KEY CLUSTERED ([MaKH] ASC),
        CONSTRAINT [FK_Khach_Hang_Phuong_Huyen] FOREIGN KEY ([MaPhuongHuyen])
            REFERENCES [dbo].[Phuong_Huyen]([MaPhuongHuyen])
    ) ON [PRIMARY];
END
ELSE
BEGIN
    -- Migrate existing Khach_Hang table if it still uses legacy DiaChi column
    IF COL_LENGTH('dbo.Khach_Hang', 'DiaChiCuThe') IS NULL
        ALTER TABLE [dbo].[Khach_Hang] ADD [DiaChiCuThe] [nvarchar](150) NULL;

    IF COL_LENGTH('dbo.Khach_Hang', 'MaPhuongHuyen') IS NULL
        ALTER TABLE [dbo].[Khach_Hang] ADD [MaPhuongHuyen] [varchar](20) NULL;
END
GO

-- Migrate legacy DiaChi data into DiaChiCuThe & MaPhuongHuyen if legacy column exists
IF COL_LENGTH('dbo.Khach_Hang', 'DiaChi') IS NOT NULL
BEGIN
    EXEC(N'
        UPDATE [dbo].[Khach_Hang]
        SET
            [DiaChiCuThe] = CASE
                WHEN [DiaChiCuThe] IS NULL OR LTRIM(RTRIM([DiaChiCuThe])) = '''' THEN ISNULL([DiaChi], N''Số 01 Đường chính'')
                ELSE [DiaChiCuThe]
            END,
            [MaPhuongHuyen] = CASE
                WHEN [MaPhuongHuyen] IS NOT NULL THEN [MaPhuongHuyen]
                WHEN [DiaChi] LIKE N''%Cần Thơ%'' THEN ''PH05''
                WHEN [DiaChi] LIKE N''%Hồ Chí Minh%'' THEN ''PH08''
                WHEN [DiaChi] LIKE N''%Tiền Giang%'' THEN ''PH12''
                WHEN [DiaChi] LIKE N''%Trà Vinh%'' THEN ''PH22''
                ELSE ''PH01''
            END;
    ');

    ALTER TABLE [dbo].[Khach_Hang] ALTER COLUMN [DiaChiCuThe] [nvarchar](150) NOT NULL;
    ALTER TABLE [dbo].[Khach_Hang] ALTER COLUMN [MaPhuongHuyen] [varchar](20) NOT NULL;
    ALTER TABLE [dbo].[Khach_Hang] DROP COLUMN [DiaChi];
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Khach_Hang_Phuong_Huyen')
BEGIN
    ALTER TABLE [dbo].[Khach_Hang] WITH CHECK ADD CONSTRAINT [FK_Khach_Hang_Phuong_Huyen]
        FOREIGN KEY ([MaPhuongHuyen]) REFERENCES [dbo].[Phuong_Huyen]([MaPhuongHuyen]);
END
GO

IF OBJECT_ID('dbo.Nhan_Vien', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Nhan_Vien](
        [MaNV] [varchar](50) NOT NULL,
        [TenNV] [nvarchar](50) NOT NULL,
        [ChucVu] [nvarchar](50) NOT NULL,
        [SDT] [varchar](50) NOT NULL,
        CONSTRAINT [PK_Nhan_Vien] PRIMARY KEY CLUSTERED ([MaNV] ASC)
    ) ON [PRIMARY];
END
GO

IF OBJECT_ID('dbo.Tai_Khoan', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Tai_Khoan](
        [TenDangNhap] [varchar](50) NOT NULL,
        [MatKhau] [nvarchar](100) NOT NULL,
        [TrangThai] [bit] NOT NULL CONSTRAINT [DF_Tai_Khoan_TrangThai] DEFAULT (1),
        [MaNV] [varchar](50) NOT NULL,
        CONSTRAINT [PK_Tai_Khoan] PRIMARY KEY CLUSTERED ([TenDangNhap] ASC),
        CONSTRAINT [UQ_Tai_Khoan_MaNV] UNIQUE ([MaNV]),
        CONSTRAINT [FK_Tai_Khoan_Nhan_Vien] FOREIGN KEY ([MaNV]) REFERENCES [dbo].[Nhan_Vien]([MaNV])
    ) ON [PRIMARY];
END
GO

IF OBJECT_ID('dbo.Giao_Dich', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Giao_Dich](
        [MaGiaoDich] [varchar](50) NOT NULL,
        [NgayTao] [date] NOT NULL,
        [TrangThai] [nvarchar](50) NOT NULL,
        [DonGiaBan] [real] NOT NULL,
        [MaKH] [varchar](50) NOT NULL,
        [MaNV] [varchar](50) NOT NULL,
        CONSTRAINT [PK_Giao_Dich] PRIMARY KEY CLUSTERED ([MaGiaoDich] ASC),
        CONSTRAINT [FK_Giao_Dich_Khach_Hang] FOREIGN KEY ([MaKH]) REFERENCES [dbo].[Khach_Hang]([MaKH]),
        CONSTRAINT [FK_Giao_Dich_Nhan_Vien] FOREIGN KEY ([MaNV]) REFERENCES [dbo].[Nhan_Vien]([MaNV])
    ) ON [PRIMARY];
END
GO

IF OBJECT_ID('dbo.Bao_Gom', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Bao_Gom](
        [MaGiaoDich] [varchar](50) NOT NULL,
        [MaMT] [varchar](50) NOT NULL,
        [SoLuongBan] [int] NOT NULL,
        [KhuyenMai] [real] NOT NULL,
        CONSTRAINT [PK_Bao_Gom] PRIMARY KEY CLUSTERED ([MaGiaoDich] ASC, [MaMT] ASC),
        CONSTRAINT [FK_Bao_Gom_Giao_Dich] FOREIGN KEY ([MaGiaoDich]) REFERENCES [dbo].[Giao_Dich]([MaGiaoDich]),
        CONSTRAINT [FK_Bao_Gom_May_Tinh] FOREIGN KEY ([MaMT]) REFERENCES [dbo].[May_Tinh]([MaMT])
    ) ON [PRIMARY];
END
GO

IF OBJECT_ID('dbo.Bao_Hanh', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Bao_Hanh](
        [MaBaoHanh] [varchar](50) NOT NULL,
        [HanBaoHanh] [date] NOT NULL,
        [PhanLoai] [nvarchar](50) NOT NULL,
        [MaMT] [varchar](50) NOT NULL,
        CONSTRAINT [PK_Bao_Hanh] PRIMARY KEY CLUSTERED ([MaBaoHanh] ASC),
        CONSTRAINT [FK_Bao_Hanh_May_Tinh] FOREIGN KEY ([MaMT]) REFERENCES [dbo].[May_Tinh]([MaMT])
    ) ON [PRIMARY];
END
GO

IF OBJECT_ID('dbo.Sua_Chua', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Sua_Chua](
        [MaSuaChua] [varchar](50) NOT NULL,
        [ThongTin] [nvarchar](50) NOT NULL,
        [ChiPhi] [real] NOT NULL,
        [NgaySua] [date] NOT NULL,
        [MaMT] [varchar](50) NOT NULL,
        CONSTRAINT [PK_Sua_Chua] PRIMARY KEY CLUSTERED ([MaSuaChua] ASC),
        CONSTRAINT [FK_Sua_Chua_May_Tinh] FOREIGN KEY ([MaMT]) REFERENCES [dbo].[May_Tinh]([MaMT])
    ) ON [PRIMARY];
END
GO

-- ============================================================================
-- 3. Data Integrity Check Constraints
-- ============================================================================
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_May_Tinh_DonGia')
    ALTER TABLE [dbo].[May_Tinh] ADD CONSTRAINT [CK_May_Tinh_DonGia] CHECK ([DonGia] > 0);
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_May_Tinh_SoLuong')
    ALTER TABLE [dbo].[May_Tinh] ADD CONSTRAINT [CK_May_Tinh_SoLuong] CHECK ([SoLuong] >= 0);
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Bao_Gom_SoLuongBan')
    ALTER TABLE [dbo].[Bao_Gom] ADD CONSTRAINT [CK_Bao_Gom_SoLuongBan] CHECK ([SoLuongBan] > 0);
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Bao_Gom_KhuyenMai')
    ALTER TABLE [dbo].[Bao_Gom] ADD CONSTRAINT [CK_Bao_Gom_KhuyenMai] CHECK ([KhuyenMai] >= 0 AND [KhuyenMai] <= 100);
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Sua_Chua_ChiPhi')
    ALTER TABLE [dbo].[Sua_Chua] ADD CONSTRAINT [CK_Sua_Chua_ChiPhi] CHECK ([ChiPhi] >= 0);
GO

-- ============================================================================
-- 4. Reporting Views
-- ============================================================================
CREATE OR ALTER VIEW [dbo].[vw_BaoCaoTheoQuy]
AS
SELECT
    YEAR(gd.NgayTao) AS Nam,
    DATEPART(QUARTER, gd.NgayTao) AS Quy,
    COUNT(DISTINCT gd.MaGiaoDich) AS SoGiaoDich,
    ISNULL(SUM(bg.SoLuongBan), 0) AS TongSoLuongBan,
    SUM(gd.DonGiaBan) AS TongDoanhThu
FROM [dbo].[Giao_Dich] gd
LEFT JOIN [dbo].[Bao_Gom] bg ON gd.MaGiaoDich = bg.MaGiaoDich
WHERE gd.TrangThai <> N'Đã hủy'
GROUP BY YEAR(gd.NgayTao), DATEPART(QUARTER, gd.NgayTao);
GO

CREATE OR ALTER VIEW [dbo].[vw_BaoCaoTheoNam]
AS
SELECT
    YEAR(gd.NgayTao) AS Nam,
    COUNT(DISTINCT gd.MaGiaoDich) AS SoGiaoDich,
    ISNULL(SUM(bg.SoLuongBan), 0) AS TongSoLuongBan,
    SUM(gd.DonGiaBan) AS TongDoanhThu
FROM [dbo].[Giao_Dich] gd
LEFT JOIN [dbo].[Bao_Gom] bg ON gd.MaGiaoDich = bg.MaGiaoDich
WHERE gd.TrangThai <> N'Đã hủy'
GROUP BY YEAR(gd.NgayTao);
GO

-- ============================================================================
-- 5. Sample Seed Data (Idempotent) & Account Format Migration
-- ============================================================================
IF NOT EXISTS (SELECT 1 FROM [dbo].[Nha_Cung_Cap])
BEGIN
    INSERT INTO [dbo].[Nha_Cung_Cap] ([MaNCC], [TenNCC]) VALUES
    ('NCC01', N'Dell'),
    ('NCC02', N'ASUS'),
    ('NCC03', N'Lenovo'),
    ('NCC04', N'HP'),
    ('NCC05', N'Apple');
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[May_Tinh])
BEGIN
    INSERT INTO [dbo].[May_Tinh] ([MaMT], [TenMT], [DonGia], [SoLuong], [MaNCC]) VALUES
    ('MT01', N'Dell XPS 13 9340', 32500000, 12, 'NCC01'),
    ('MT02', N'Dell Inspiron 15 3530', 16900000, 20, 'NCC01'),
    ('MT03', N'ASUS ROG Strix G16', 38900000, 8, 'NCC02'),
    ('MT04', N'ASUS Zenbook 14 OLED', 26500000, 15, 'NCC02'),
    ('MT05', N'Lenovo ThinkPad X1 Carbon', 41000000, 7, 'NCC03'),
    ('MT06', N'HP Pavilion 15', 18200000, 18, 'NCC04'),
    ('MT07', N'MacBook Air M3 13 inch', 27990000, 14, 'NCC05');
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[Khach_Hang])
BEGIN
    INSERT INTO [dbo].[Khach_Hang] ([MaKH], [HoTenKH], [SDT], [DiaChiCuThe], [MaPhuongHuyen]) VALUES
    ('KH01', N'Nguyễn Văn An', '0901234567', N'123 Phạm Thái Bường', 'PH02'),
    ('KH02', N'Trần Thị Bình', '0912345678', N'45 Đường 30/4', 'PH05'),
    ('KH03', N'Lê Hoàng Cường', '0938765432', N'78 Nguyễn Huệ', 'PH08'),
    ('KH04', N'Phạm Minh Duy', '0977654321', N'15 Ấp Bắc', 'PH12');
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[Nhan_Vien])
BEGIN
    INSERT INTO [dbo].[Nhan_Vien] ([MaNV], [TenNV], [ChucVu], [SDT]) VALUES
    ('NV01', N'Nguyễn Trường Hưng', N'Quản lý', '0966842312'),
    ('NV02', N'Trần Quốc Bảo', N'Nhân viên bán hàng', '0988112233'),
    ('NV03', N'Lê Minh Tuấn', N'Nhân viên kỹ thuật', '0977445566');
END
GO

-- Migrate legacy staff usernames to <name>@<MaNV> format if present, keeping 'admin' unchanged
IF EXISTS (SELECT 1 FROM [dbo].[Tai_Khoan] WHERE [TenDangNhap] = 'banhang' AND [MaNV] = 'NV02')
   AND NOT EXISTS (SELECT 1 FROM [dbo].[Tai_Khoan] WHERE [TenDangNhap] = 'bao@NV02')
BEGIN
    UPDATE [dbo].[Tai_Khoan] SET [TenDangNhap] = 'bao@NV02' WHERE [TenDangNhap] = 'banhang';
END
GO

IF EXISTS (SELECT 1 FROM [dbo].[Tai_Khoan] WHERE [TenDangNhap] = 'kythuat' AND [MaNV] = 'NV03')
   AND NOT EXISTS (SELECT 1 FROM [dbo].[Tai_Khoan] WHERE [TenDangNhap] = 'tuan@NV03')
BEGIN
    UPDATE [dbo].[Tai_Khoan] SET [TenDangNhap] = 'tuan@NV03' WHERE [TenDangNhap] = 'kythuat';
END
GO

-- Seed Tai_Khoan (admin unchanged; sales & engineers follow <name>@<MaNV>)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Tai_Khoan] WHERE [MaNV] = 'NV01')
    INSERT INTO [dbo].[Tai_Khoan] ([TenDangNhap], [MatKhau], [TrangThai], [MaNV]) VALUES ('admin', N'123', 1, 'NV01');

IF NOT EXISTS (SELECT 1 FROM [dbo].[Tai_Khoan] WHERE [MaNV] = 'NV02')
    INSERT INTO [dbo].[Tai_Khoan] ([TenDangNhap], [MatKhau], [TrangThai], [MaNV]) VALUES ('bao@NV02', N'123', 1, 'NV02');

IF NOT EXISTS (SELECT 1 FROM [dbo].[Tai_Khoan] WHERE [MaNV] = 'NV03')
    INSERT INTO [dbo].[Tai_Khoan] ([TenDangNhap], [MatKhau], [TrangThai], [MaNV]) VALUES ('tuan@NV03', N'123', 1, 'NV03');
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[Giao_Dich])
BEGIN
    INSERT INTO [dbo].[Giao_Dich] ([MaGiaoDich], [NgayTao], [TrangThai], [DonGiaBan], [MaKH], [MaNV]) VALUES
    ('GD01', '2026-02-15', N'Đã hoàn tất', 32500000, 'KH01', 'NV02'),
    ('GD02', '2026-05-20', N'Đã thanh toán', 37050000, 'KH02', 'NV02'),
    ('GD03', '2026-08-10', N'Đang giao hàng', 26500000, 'KH03', 'NV01'),
    ('GD04', '2026-11-05', N'Chờ thanh toán', 27990000, 'KH04', 'NV02');
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[Bao_Gom])
BEGIN
    INSERT INTO [dbo].[Bao_Gom] ([MaGiaoDich], [MaMT], [SoLuongBan], [KhuyenMai]) VALUES
    ('GD01', 'MT01', 1, 0),
    ('GD02', 'MT03', 1, 5),
    ('GD03', 'MT04', 1, 0),
    ('GD04', 'MT07', 1, 0);
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[Bao_Hanh])
BEGIN
    INSERT INTO [dbo].[Bao_Hanh] ([MaBaoHanh], [HanBaoHanh], [PhanLoai], [MaMT]) VALUES
    ('BH01', '2028-02-15', N'Theo Hãng', 'MT01'),
    ('BH02', '2027-05-20', N'Theo Cửa hàng', 'MT03'),
    ('BH03', '2028-08-10', N'Theo Hãng', 'MT04');
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[Sua_Chua])
BEGIN
    INSERT INTO [dbo].[Sua_Chua] ([MaSuaChua], [ThongTin], [ChiPhi], [NgaySua], [MaMT]) VALUES
    ('SC01', N'Thay keo tản nhiệt & vệ sinh', 350000, '2026-09-12', 'MT03'),
    ('SC02', N'Nâng cấp RAM 16GB', 1200000, '2026-10-18', 'MT02');
END
GO
