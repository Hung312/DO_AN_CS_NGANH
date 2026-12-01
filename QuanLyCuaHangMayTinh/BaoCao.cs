using System.Data;

namespace QuanLyCuaHangMayTinh
{
    public class BaoCao
    {
        ThaotacCSDL db;

        public BaoCao()
        {
            db = new ThaotacCSDL();
        }

        public DataTable getBaoCaoTheoQuy(int? nam = null)
        {
            string sql;
            if (nam.HasValue)
            {
                sql = string.Format("SELECT Nam, Quy, SoGiaoDich, TongSoLuongBan, TongDoanhThu FROM vw_BaoCaoTheoQuy WHERE Nam = {0} ORDER BY Quy", nam.Value);
            }
            else
            {
                sql = "SELECT Nam, Quy, SoGiaoDich, TongSoLuongBan, TongDoanhThu FROM vw_BaoCaoTheoQuy ORDER BY Nam DESC, Quy";
            }
            return db.Execute(sql);
        }

        public DataTable getBaoCaoTheoNam()
        {
            string sql = "SELECT Nam, SoGiaoDich, TongSoLuongBan, TongDoanhThu FROM vw_BaoCaoTheoNam ORDER BY Nam DESC";
            return db.Execute(sql);
        }
    }
}
