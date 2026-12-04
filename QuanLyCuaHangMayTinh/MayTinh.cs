using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyCuaHangMayTinh
{
    public class MayTinh
    {
        ThaotacCSDL db;

        public MayTinh()
        {
            db = new ThaotacCSDL();
        }

        public string taoMaMoi()
        {
            return db.TaoMaTuDong("May_Tinh", "MaMT", "MT", 2);
        }

        public DataTable getDSMayTinh()
        {
            string sql = "SELECT MaMT, TenMT, DonGia, SoLuong, MaNCC FROM May_Tinh ORDER BY MaMT";
            DataTable dt = db.Execute(sql);
            return dt;
        }

        public DataTable timKiemMayTinh(string tuKhoa)
        {
            string kw = tuKhoa;
            string sql = string.Format(
                "SELECT MaMT, TenMT, DonGia, SoLuong, MaNCC FROM May_Tinh WHERE MaMT LIKE N'%{0}%' OR TenMT LIKE N'%{0}%' ORDER BY MaMT",
                kw);
            return db.Execute(sql);
        }

        public void addMayTinh(string maMT, string tenMT, float donGia, int soLuong, string maNCC)
        {
            string sql = string.Format(
                "INSERT INTO May_Tinh VALUES('{0}', N'{1}', {2}, {3}, '{4}')",
                maMT, tenMT, donGia, soLuong, maNCC);
            db.ExecuteNonQuery(sql);
        }

        public void updateMayTinh(string maMT, string tenMT, float donGia, int soLuong, string maNCC)
        {
            string sql = string.Format(
                "UPDATE May_Tinh SET TenMT = N'{1}', DonGia = {2}, SoLuong = {3}, MaNCC = '{4}' WHERE MaMT = '{0}'",
                maMT, tenMT, donGia, soLuong, maNCC);
            db.ExecuteNonQuery(sql);
        }

        public void nhapSoLuong(string maMT, int soLuongNhap)
        {
            string sql = "UPDATE May_Tinh SET SoLuong = SoLuong + @sl WHERE MaMT = @maMT";
            db.ExecuteNonQuery(sql,
                new SqlParameter("@sl", soLuongNhap),
                new SqlParameter("@maMT", maMT));
        }

        public void capNhatSoLuong(string maMT, int soLuongMoi)
        {
            string sql = "UPDATE May_Tinh SET SoLuong = @sl WHERE MaMT = @maMT";
            db.ExecuteNonQuery(sql,
                new SqlParameter("@sl", soLuongMoi),
                new SqlParameter("@maMT", maMT));
        }

        public void giamSoLuong(string maMT, int soLuongGiam)
        {
            string sql = "UPDATE May_Tinh SET SoLuong = CASE WHEN SoLuong - @sl < 0 THEN 0 ELSE SoLuong - @sl END WHERE MaMT = @maMT";
            db.ExecuteNonQuery(sql,
                new SqlParameter("@sl", soLuongGiam),
                new SqlParameter("@maMT", maMT));
        }

        public void deleteMayTinh(string maMT)
        {
            string sql = string.Format("DELETE FROM May_Tinh WHERE MaMT = '{0}'",
                maMT);
            db.ExecuteNonQuery(sql);
        }
    }
}
