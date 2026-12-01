using System.Data;

namespace QuanLyCuaHangMayTinh
{
    public class SuaChua
    {
        ThaotacCSDL db;

        public SuaChua()
        {
            db = new ThaotacCSDL();
        }

        public string taoMaMoi()
        {
            return db.TaoMaTuDong("Sua_Chua", "MaSuaChua", "SC", 2);
        }

        public DataTable getDSSuaChua()
        {
            string sql = "SELECT MaSuaChua, ThongTin, ChiPhi, NgaySua, MaMT FROM Sua_Chua ORDER BY MaSuaChua";
            return db.Execute(sql);
        }

        public void addSuaChua(string maSC, string thongTin, float chiPhi, string ngaySua, string maMT)
        {
            string sql = string.Format(
                "INSERT INTO Sua_Chua VALUES('{0}', N'{1}', {2}, '{3}', '{4}')",
                maSC.Replace("'", "''"), thongTin.Replace("'", "''"), chiPhi, ngaySua, maMT.Replace("'", "''"));
            db.ExecuteNonQuery(sql);
        }

        public void updateSuaChua(string maSC, string thongTin, float chiPhi, string ngaySua, string maMT)
        {
            string sql = string.Format(
                "UPDATE Sua_Chua SET ThongTin = N'{1}', ChiPhi = {2}, NgaySua = '{3}', MaMT = '{4}' WHERE MaSuaChua = '{0}'",
                maSC.Replace("'", "''"), thongTin.Replace("'", "''"), chiPhi, ngaySua, maMT.Replace("'", "''"));
            db.ExecuteNonQuery(sql);
        }

        public void deleteSuaChua(string maSC)
        {
            string sql = string.Format("DELETE FROM Sua_Chua WHERE MaSuaChua = '{0}'",
                maSC.Replace("'", "''"));
            db.ExecuteNonQuery(sql);
        }
    }
}
