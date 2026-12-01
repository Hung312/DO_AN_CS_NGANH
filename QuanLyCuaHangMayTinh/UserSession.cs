namespace QuanLyCuaHangMayTinh
{
    public static class UserSession
    {
        public static string TenDangNhap { get; set; } = "";
        public static string MaNV { get; set; } = "";
        public static string TenNV { get; set; } = "";
        public static string ChucVu { get; set; } = "";

        public static bool DaDangNhap => !string.IsNullOrEmpty(MaNV);

        public static void Clear()
        {
            TenDangNhap = "";
            MaNV = "";
            TenNV = "";
            ChucVu = "";
        }
    }
}
