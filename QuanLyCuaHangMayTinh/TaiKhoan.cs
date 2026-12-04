using System.Data;
using System.Globalization;
using System.Text;
using Microsoft.Data.SqlClient;

namespace QuanLyCuaHangMayTinh
{
    public class TaiKhoan
    {
        ThaotacCSDL db;

        public TaiKhoan()
        {
            db = new ThaotacCSDL();
        }

        public static string BoDauTiengViet(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";
            string normalized = text.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();
            foreach (char c in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }
            return sb.ToString()
                .Normalize(NormalizationForm.FormC)
                .Replace('đ', 'd')
                .Replace('Đ', 'D');
        }

        public static string TaoTenDangNhap(string tenNV, string maNV, string chucVu)
        {
            if (!string.IsNullOrWhiteSpace(chucVu) &&
                (chucVu.Contains("Quản lý") || chucVu.Contains("Chủ cửa hàng")))
            {
                return "admin";
            }

            string cleanName = BoDauTiengViet(tenNV).Trim();
            string[] parts = cleanName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string givenName = parts.Length > 0 ? parts[^1].ToLowerInvariant() : "user";
            return string.Format("{0}@{1}", givenName, maNV.Trim());
        }

        public DataTable dangNhap(string tenDangNhap, string matKhau)
        {
            string sql = @"SELECT tk.TenDangNhap, tk.TrangThai, nv.MaNV, nv.TenNV, nv.ChucVu
                           FROM Tai_Khoan tk
                           INNER JOIN Nhan_Vien nv ON tk.MaNV = nv.MaNV
                           WHERE tk.TenDangNhap = @user AND tk.MatKhau = @pass";
            return db.Execute(sql,
                new SqlParameter("@user", tenDangNhap),
                new SqlParameter("@pass", matKhau));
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
            string sql = "INSERT INTO Tai_Khoan (TenDangNhap, MatKhau, TrangThai, MaNV) VALUES (@user, @pass, @tt, @maNV)";
            db.ExecuteNonQuery(sql,
                new SqlParameter("@user", tenDangNhap),
                new SqlParameter("@pass", matKhau),
                new SqlParameter("@tt", trangThai),
                new SqlParameter("@maNV", maNV));
        }

        public void updateTaiKhoan(string tenDangNhap, string matKhau, bool trangThai, string maNV)
        {
            string sql = "UPDATE Tai_Khoan SET MatKhau = @pass, TrangThai = @tt, MaNV = @maNV WHERE TenDangNhap = @user";
            db.ExecuteNonQuery(sql,
                new SqlParameter("@user", tenDangNhap),
                new SqlParameter("@pass", matKhau),
                new SqlParameter("@tt", trangThai),
                new SqlParameter("@maNV", maNV));
        }

        public void deleteTaiKhoan(string tenDangNhap)
        {
            string sql = "DELETE FROM Tai_Khoan WHERE TenDangNhap = @user";
            db.ExecuteNonQuery(sql, new SqlParameter("@user", tenDangNhap));
        }

        public void doiMatKhau(string tenDangNhap, string matKhauMoi)
        {
            string sql = "UPDATE Tai_Khoan SET MatKhau = @pass WHERE TenDangNhap = @user";
            db.ExecuteNonQuery(sql,
                new SqlParameter("@user", tenDangNhap),
                new SqlParameter("@pass", matKhauMoi));
        }
    }
}
