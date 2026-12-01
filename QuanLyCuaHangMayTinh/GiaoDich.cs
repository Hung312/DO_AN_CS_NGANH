using System.Data;

namespace QuanLyCuaHangMayTinh
{
    public class GiaoDich
    {
        ThaotacCSDL db;

        public GiaoDich()
        {
            db = new ThaotacCSDL();
        }

        public string taoMaMoi()
        {
            return db.TaoMaTuDong("Giao_Dich", "MaGiaoDich", "GD", 2);
        }

        public DataTable getDSGiaoDich(string trangThai = "")
        {
            string sql;
            if (string.IsNullOrEmpty(trangThai) || trangThai == "Tất cả")
            {
                sql = @"SELECT gd.MaGiaoDich, gd.NgayTao, gd.TrangThai, gd.DonGiaBan, gd.MaKH, kh.HoTenKH, gd.MaNV, nv.TenNV
                        FROM Giao_Dich gd
                        INNER JOIN Khach_Hang kh ON gd.MaKH = kh.MaKH
                        INNER JOIN Nhan_Vien nv ON gd.MaNV = nv.MaNV
                        ORDER BY gd.NgayTao DESC, gd.MaGiaoDich DESC";
            }
            else
            {
                sql = string.Format(@"SELECT gd.MaGiaoDich, gd.NgayTao, gd.TrangThai, gd.DonGiaBan, gd.MaKH, kh.HoTenKH, gd.MaNV, nv.TenNV
                        FROM Giao_Dich gd
                        INNER JOIN Khach_Hang kh ON gd.MaKH = kh.MaKH
                        INNER JOIN Nhan_Vien nv ON gd.MaNV = nv.MaNV
                        WHERE gd.TrangThai = N'{0}'
                        ORDER BY gd.NgayTao DESC, gd.MaGiaoDich DESC", trangThai.Replace("'", "''"));
            }
            return db.Execute(sql);
        }

        public DataTable getChiTietGiaoDich(string maGiaoDich)
        {
            string sql = string.Format(@"SELECT bg.MaGiaoDich, bg.MaMT, mt.TenMT, mt.DonGia, bg.SoLuongBan, bg.KhuyenMai
                        FROM Bao_Gom bg
                        INNER JOIN May_Tinh mt ON bg.MaMT = mt.MaMT
                        WHERE bg.MaGiaoDich = '{0}'", maGiaoDich.Replace("'", "''"));
            return db.Execute(sql);
        }

        public void addGiaoDich(string maGD, string ngayTao, string trangThai, float donGiaBan, string maKH, string maNV)
        {
            string sql = string.Format(
                "INSERT INTO Giao_Dich VALUES('{0}', '{1}', N'{2}', {3}, '{4}', '{5}')",
                maGD.Replace("'", "''"), ngayTao, trangThai.Replace("'", "''"), donGiaBan, maKH.Replace("'", "''"), maNV.Replace("'", "''"));
            db.ExecuteNonQuery(sql);
        }

        public void addChiTietGiaoDich(string maGD, string maMT, int soLuongBan, float khuyenMai)
        {
            string sql = string.Format(
                "INSERT INTO Bao_Gom VALUES('{0}', '{1}', {2}, {3})",
                maGD.Replace("'", "''"), maMT.Replace("'", "''"), soLuongBan, khuyenMai);
            db.ExecuteNonQuery(sql);

            string sqlTruKho = string.Format(
                "UPDATE May_Tinh SET SoLuong = SoLuong - {1} WHERE MaMT = '{0}'",
                maMT.Replace("'", "''"), soLuongBan);
            db.ExecuteNonQuery(sqlTruKho);
        }

        public void updateTrangThai(string maGD, string trangThai)
        {
            string sql = string.Format(
                "UPDATE Giao_Dich SET TrangThai = N'{1}' WHERE MaGiaoDich = '{0}'",
                maGD.Replace("'", "''"), trangThai.Replace("'", "''"));
            db.ExecuteNonQuery(sql);
        }
    }
}
