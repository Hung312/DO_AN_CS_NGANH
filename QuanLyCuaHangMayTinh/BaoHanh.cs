using System.Data;

namespace QuanLyCuaHangMayTinh
{
    public class BaoHanh
    {
        ThaotacCSDL db;

        public BaoHanh()
        {
            db = new ThaotacCSDL();
        }

        public string taoMaMoi()
        {
            return db.TaoMaTuDong("Bao_Hanh", "MaBaoHanh", "BH", 2);
        }

        public DataTable getDSBaoHanh()
        {
            string sql = "SELECT MaBaoHanh, HanBaoHanh, PhanLoai, MaMT FROM Bao_Hanh ORDER BY MaBaoHanh";
            return db.Execute(sql);
        }

        public void addBaoHanh(string maBH, string hanBH, string phanLoai, string maMT)
        {
            string sql = string.Format(
                "INSERT INTO Bao_Hanh VALUES('{0}', '{1}', N'{2}', '{3}')",
                maBH.Replace("'", "''"), hanBH, phanLoai.Replace("'", "''"), maMT.Replace("'", "''"));
            db.ExecuteNonQuery(sql);
        }

        public void updateBaoHanh(string maBH, string hanBH, string phanLoai, string maMT)
        {
            string sql = string.Format(
                "UPDATE Bao_Hanh SET HanBaoHanh = '{1}', PhanLoai = N'{2}', MaMT = '{3}' WHERE MaBaoHanh = '{0}'",
                maBH.Replace("'", "''"), hanBH, phanLoai.Replace("'", "''"), maMT.Replace("'", "''"));
            db.ExecuteNonQuery(sql);
        }

        public void deleteBaoHanh(string maBH)
        {
            string sql = string.Format("DELETE FROM Bao_Hanh WHERE MaBaoHanh = '{0}'",
                maBH.Replace("'", "''"));
            db.ExecuteNonQuery(sql);
        }
    }
}
