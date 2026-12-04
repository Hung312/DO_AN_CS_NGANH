using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyCuaHangMayTinh
{
    public class KhachHang
    {
        ThaotacCSDL db;

        public KhachHang()
        {
            db = new ThaotacCSDL();
        }

        public string taoMaMoi()
        {
            return db.TaoMaTuDong("Khach_Hang", "MaKH", "KH", 2);
        }

        public DataTable getDSTinhThanhPho()
        {
            string sql = "SELECT MaTinh, TenTinh FROM Tinh_ThanhPho ORDER BY TenTinh";
            return db.Execute(sql);
        }

        public DataTable getDSPhuongHuyen(string maTinh)
        {
            string sql = "SELECT MaPhuongHuyen, TenPhuongHuyen, MaTinh FROM Phuong_Huyen WHERE MaTinh = @maTinh ORDER BY TenPhuongHuyen";
            return db.Execute(sql, new SqlParameter("@maTinh", maTinh));
        }

        public DataTable getDSKhachHang()
        {
            string sql = @"SELECT kh.MaKH, kh.HoTenKH, kh.SDT, kh.DiaChiCuThe,
                                  ph.TenPhuongHuyen, t.TenTinh,
                                  (kh.DiaChiCuThe + N', ' + ph.TenPhuongHuyen + N', ' + t.TenTinh) AS DiaChiDayDu,
                                  kh.MaPhuongHuyen, ph.MaTinh
                           FROM Khach_Hang kh
                           INNER JOIN Phuong_Huyen ph ON kh.MaPhuongHuyen = ph.MaPhuongHuyen
                           INNER JOIN Tinh_ThanhPho t ON ph.MaTinh = t.MaTinh
                           ORDER BY kh.MaKH";
            return db.Execute(sql);
        }

        public void addKhachHang(string maKH, string hoTen, string sdt, string diaChiCuThe, string maPhuongHuyen)
        {
            string sql = "INSERT INTO Khach_Hang (MaKH, HoTenKH, SDT, DiaChiCuThe, MaPhuongHuyen) VALUES (@maKH, @hoTen, @sdt, @diaChiCuThe, @maPH)";
            db.ExecuteNonQuery(sql,
                new SqlParameter("@maKH", maKH),
                new SqlParameter("@hoTen", hoTen),
                new SqlParameter("@sdt", sdt),
                new SqlParameter("@diaChiCuThe", diaChiCuThe),
                new SqlParameter("@maPH", maPhuongHuyen));
        }

        public void updateKhachHang(string maKH, string hoTen, string sdt, string diaChiCuThe, string maPhuongHuyen)
        {
            string sql = "UPDATE Khach_Hang SET HoTenKH = @hoTen, SDT = @sdt, DiaChiCuThe = @diaChiCuThe, MaPhuongHuyen = @maPH WHERE MaKH = @maKH";
            db.ExecuteNonQuery(sql,
                new SqlParameter("@maKH", maKH),
                new SqlParameter("@hoTen", hoTen),
                new SqlParameter("@sdt", sdt),
                new SqlParameter("@diaChiCuThe", diaChiCuThe),
                new SqlParameter("@maPH", maPhuongHuyen));
        }

        public void deleteKhachHang(string maKH)
        {
            string sql = "DELETE FROM Khach_Hang WHERE MaKH = @maKH";
            db.ExecuteNonQuery(sql, new SqlParameter("@maKH", maKH));
        }
    }
}
