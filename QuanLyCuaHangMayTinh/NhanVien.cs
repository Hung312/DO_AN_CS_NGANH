using System.Data;

namespace QuanLyCuaHangMayTinh
{
    public class NhanVien
    {
        ThaotacCSDL db;

        public NhanVien()
        {
            db = new ThaotacCSDL();
        }

        public string taoMaMoi()
        {
            return db.TaoMaTuDong("Nhan_Vien", "MaNV", "NV", 2);
        }

        public DataTable getDSNhanVien()
        {
            string sql = "SELECT MaNV, TenNV, ChucVu, SDT FROM Nhan_Vien ORDER BY MaNV";
            DataTable dt = db.Execute(sql);
            return dt;
        }

        public void addNhanVien(string maNV, string tenNV, string chucVu, string sdt)
        {
            string sql = string.Format(
                "INSERT INTO Nhan_Vien VALUES('{0}', N'{1}', N'{2}', '{3}')",
                maNV.Replace("'", "''"), tenNV.Replace("'", "''"), chucVu.Replace("'", "''"), sdt.Replace("'", "''"));
            db.ExecuteNonQuery(sql);
        }

        public void updateNhanVien(string maNV, string tenNV, string chucVu, string sdt)
        {
            string sql = string.Format(
                "UPDATE Nhan_Vien SET TenNV = N'{1}', ChucVu = N'{2}', SDT = '{3}' WHERE MaNV = '{0}'",
                maNV.Replace("'", "''"), tenNV.Replace("'", "''"), chucVu.Replace("'", "''"), sdt.Replace("'", "''"));
            db.ExecuteNonQuery(sql);
        }

        public void deleteNhanVien(string maNV)
        {
            string sql = string.Format("DELETE FROM Nhan_Vien WHERE MaNV = '{0}'",
                maNV.Replace("'", "''"));
            db.ExecuteNonQuery(sql);
        }
    }
}
