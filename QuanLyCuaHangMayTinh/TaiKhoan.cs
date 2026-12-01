using System.Data;

namespace QuanLyCuaHangMayTinh
{
    public class TaiKhoan
    {
        ThaotacCSDL db;

        public TaiKhoan()
        {
            db = new ThaotacCSDL();
        }

        public DataTable dangNhap(string tenDangNhap, string matKhau)
        {
            string sql = string.Format(
                @"SELECT tk.TenDangNhap, tk.TrangThai, nv.MaNV, nv.TenNV, nv.ChucVu
                  FROM Tai_Khoan tk
                  INNER JOIN Nhan_Vien nv ON tk.MaNV = nv.MaNV
                  WHERE tk.TenDangNhap = '{0}' AND tk.MatKhau = N'{1}'",
                tenDangNhap.Replace("'", "''"), matKhau.Replace("'", "''"));
            return db.Execute(sql);
        }

        public DataTable getDSTaiKhoan()
        {
            string sql = @"SELECT tk.TenDangNhap, tk.MatKhau, tk.TrangThai, tk.MaNV, nv.TenNV, nv.ChucVu
                           FROM Tai_Khoan tk
                           INNER JOIN Nhan_Vien nv ON tk.MaNV = nv.MaNV
                           ORDER BY tk.TenDangNhap";
            return db.Execute(sql);
        }

        public void addTaiKhoan(string tenDangNhap, string matKhau, bool trangThai, string maNV)
        {
            int tt = trangThai ? 1 : 0;
            string sql = string.Format(
                "INSERT INTO Tai_Khoan VALUES('{0}', N'{1}', {2}, '{3}')",
                tenDangNhap.Replace("'", "''"), matKhau.Replace("'", "''"), tt, maNV.Replace("'", "''"));
            db.ExecuteNonQuery(sql);
        }

        public void updateTaiKhoan(string tenDangNhap, string matKhau, bool trangThai, string maNV)
        {
            int tt = trangThai ? 1 : 0;
            string sql = string.Format(
                "UPDATE Tai_Khoan SET MatKhau = N'{1}', TrangThai = {2}, MaNV = '{3}' WHERE TenDangNhap = '{0}'",
                tenDangNhap.Replace("'", "''"), matKhau.Replace("'", "''"), tt, maNV.Replace("'", "''"));
            db.ExecuteNonQuery(sql);
        }

        public void deleteTaiKhoan(string tenDangNhap)
        {
            string sql = string.Format("DELETE FROM Tai_Khoan WHERE TenDangNhap = '{0}'",
                tenDangNhap.Replace("'", "''"));
            db.ExecuteNonQuery(sql);
        }

        public void doiMatKhau(string tenDangNhap, string matKhauMoi)
        {
            string sql = string.Format(
                "UPDATE Tai_Khoan SET MatKhau = N'{1}' WHERE TenDangNhap = '{0}'",
                tenDangNhap.Replace("'", "''"), matKhauMoi.Replace("'", "''"));
            db.ExecuteNonQuery(sql);
        }
    }
}
