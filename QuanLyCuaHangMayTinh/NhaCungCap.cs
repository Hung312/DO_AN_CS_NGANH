using System.Data;

namespace QuanLyCuaHangMayTinh
{
    public class NhaCungCap
    {
        ThaotacCSDL db;

        public NhaCungCap()
        {
            db = new ThaotacCSDL();
        }

        public string taoMaMoi()
        {
            return db.TaoMaTuDong("Nha_Cung_Cap", "MaNCC", "NCC", 2);
        }

        public DataTable getDSNhaCungCap()
        {
            string sql = "SELECT MaNCC, TenNCC FROM Nha_Cung_Cap ORDER BY MaNCC";
            DataTable dt = db.Execute(sql);
            return dt;
        }

        public void addNhaCungCap(string maNCC, string tenNCC)
        {
            string sql = string.Format("INSERT INTO Nha_Cung_Cap VALUES('{0}', N'{1}')",
                maNCC.Replace("'", "''"), tenNCC.Replace("'", "''"));
            db.ExecuteNonQuery(sql);
        }

        public void updateNhaCungCap(string maNCC, string tenNCC)
        {
            string sql = string.Format("UPDATE Nha_Cung_Cap SET TenNCC = N'{1}' WHERE MaNCC = '{0}'",
                maNCC.Replace("'", "''"), tenNCC.Replace("'", "''"));
            db.ExecuteNonQuery(sql);
        }

        public void deleteNhaCungCap(string maNCC)
        {
            string sql = string.Format("DELETE FROM Nha_Cung_Cap WHERE MaNCC = '{0}'",
                maNCC.Replace("'", "''"));
            db.ExecuteNonQuery(sql);
        }
    }
}
