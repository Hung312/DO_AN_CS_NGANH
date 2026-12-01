using System.Data;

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

        public DataTable getDSKhachHang()
        {
            string sql = "SELECT MaKH, HoTenKH, SDT, DiaChi FROM Khach_Hang ORDER BY MaKH";
            DataTable dt = db.Execute(sql);
            return dt;
        }

        public void addKhachHang(string maKH, string hoTen, string sdt, string diaChi)
        {
            string sql = string.Format(
                "INSERT INTO Khach_Hang VALUES('{0}', N'{1}', '{2}', N'{3}')",
                maKH.Replace("'", "''"), hoTen.Replace("'", "''"), sdt.Replace("'", "''"), diaChi.Replace("'", "''"));
            db.ExecuteNonQuery(sql);
        }

        public void updateKhachHang(string maKH, string hoTen, string sdt, string diaChi)
        {
            string sql = string.Format(
                "UPDATE Khach_Hang SET HoTenKH = N'{1}', SDT = '{2}', DiaChi = N'{3}' WHERE MaKH = '{0}'",
                maKH.Replace("'", "''"), hoTen.Replace("'", "''"), sdt.Replace("'", "''"), diaChi.Replace("'", "''"));
            db.ExecuteNonQuery(sql);
        }

        public void deleteKhachHang(string maKH)
        {
            string sql = string.Format("DELETE FROM Khach_Hang WHERE MaKH = '{0}'",
                maKH.Replace("'", "''"));
            db.ExecuteNonQuery(sql);
        }
    }
}
