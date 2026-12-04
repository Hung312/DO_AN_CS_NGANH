using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyCuaHangMayTinh
{
    public class GiaoDich
    {
        ThaotacCSDL db;

        public GiaoDich()
        {
            db = new ThaotacCSDL();
        }

        public string taoMaMoi()
        {
            return db.TaoMaTuDong("Giao_Dich", "MaGiaoDich", "GD", 2);
        }

        public DataTable getDSGiaoDich(string trangThai = "")
        {
            if (string.IsNullOrEmpty(trangThai) || trangThai == "Tất cả")
            {
                string sql = @"SELECT gd.MaGiaoDich, gd.NgayTao, gd.TrangThai, gd.DonGiaBan, gd.MaKH, kh.HoTenKH, gd.MaNV, nv.TenNV
                               FROM Giao_Dich gd
                               INNER JOIN Khach_Hang kh ON gd.MaKH = kh.MaKH
                               INNER JOIN Nhan_Vien nv ON gd.MaNV = nv.MaNV
                               ORDER BY gd.NgayTao DESC, gd.MaGiaoDich DESC";
                return db.Execute(sql);
            }
            else
            {
                string sql = @"SELECT gd.MaGiaoDich, gd.NgayTao, gd.TrangThai, gd.DonGiaBan, gd.MaKH, kh.HoTenKH, gd.MaNV, nv.TenNV
                               FROM Giao_Dich gd
                               INNER JOIN Khach_Hang kh ON gd.MaKH = kh.MaKH
                               INNER JOIN Nhan_Vien nv ON gd.MaNV = nv.MaNV
                               WHERE gd.TrangThai = @trangThai
                               ORDER BY gd.NgayTao DESC, gd.MaGiaoDich DESC";
                return db.Execute(sql, new SqlParameter("@trangThai", trangThai));
            }
        }

        public DataTable getGiaoDichById(string maGiaoDich)
        {
            string sql = @"SELECT MaGiaoDich, NgayTao, TrangThai, DonGiaBan, MaKH, MaNV
                           FROM Giao_Dich
                           WHERE MaGiaoDich = @maGD";
            return db.Execute(sql, new SqlParameter("@maGD", maGiaoDich));
        }

        public DataTable getChiTietGiaoDich(string maGiaoDich)
        {
            string sql = @"SELECT bg.MaGiaoDich, bg.MaMT, mt.TenMT, mt.DonGia, bg.SoLuongBan, bg.KhuyenMai,
                                  (mt.DonGia * bg.SoLuongBan * (1.0 - bg.KhuyenMai / 100.0)) AS ThanhTien
                           FROM Bao_Gom bg
                           INNER JOIN May_Tinh mt ON bg.MaMT = mt.MaMT
                           WHERE bg.MaGiaoDich = @maGD";
            return db.Execute(sql, new SqlParameter("@maGD", maGiaoDich));
        }

        public void addGiaoDichVaChiTiet(string maGD, string ngayTao, string trangThai, float donGiaBan, string maKH, string maNV, DataTable dtGioHang)
        {
            db.ExecuteTransaction((conn, tran) =>
            {
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Giao_Dich (MaGiaoDich, NgayTao, TrangThai, DonGiaBan, MaKH, MaNV) VALUES (@maGD, @ngayTao, @trangThai, @donGiaBan, @maKH, @maNV)",
                    conn, tran))
                {
                    cmd.Parameters.AddWithValue("@maGD", maGD);
                    cmd.Parameters.AddWithValue("@ngayTao", DateTime.Parse(ngayTao));
                    cmd.Parameters.AddWithValue("@trangThai", trangThai);
                    cmd.Parameters.AddWithValue("@donGiaBan", donGiaBan);
                    cmd.Parameters.AddWithValue("@maKH", maKH);
                    cmd.Parameters.AddWithValue("@maNV", maNV);
                    cmd.ExecuteNonQuery();
                }

                InsertOrderItemsAndDeductStock(conn, tran, maGD, dtGioHang);
            });
        }

        public void updateGiaoDich(string maGD, string ngayTao, string trangThai, float donGiaBan, string maKH, string maNV, DataTable dtGioHang)
        {
            db.ExecuteTransaction((conn, tran) =>
            {
                RestoreStockForOrder(conn, tran, maGD);

                using (SqlCommand delItems = new SqlCommand("DELETE FROM Bao_Gom WHERE MaGiaoDich = @maGD", conn, tran))
                {
                    delItems.Parameters.AddWithValue("@maGD", maGD);
                    delItems.ExecuteNonQuery();
                }

                using (SqlCommand updOrder = new SqlCommand(
                    @"UPDATE Giao_Dich
                      SET NgayTao = @ngayTao, TrangThai = @trangThai, DonGiaBan = @donGiaBan, MaKH = @maKH, MaNV = @maNV
                      WHERE MaGiaoDich = @maGD",
                    conn, tran))
                {
                    updOrder.Parameters.AddWithValue("@maGD", maGD);
                    updOrder.Parameters.AddWithValue("@ngayTao", DateTime.Parse(ngayTao));
                    updOrder.Parameters.AddWithValue("@trangThai", trangThai);
                    updOrder.Parameters.AddWithValue("@donGiaBan", donGiaBan);
                    updOrder.Parameters.AddWithValue("@maKH", maKH);
                    updOrder.Parameters.AddWithValue("@maNV", maNV);
                    updOrder.ExecuteNonQuery();
                }

                InsertOrderItemsAndDeductStock(conn, tran, maGD, dtGioHang);
            });
        }

        public void deleteGiaoDich(string maGD)
        {
            db.ExecuteTransaction((conn, tran) =>
            {
                RestoreStockForOrder(conn, tran, maGD);

                using (SqlCommand delItems = new SqlCommand("DELETE FROM Bao_Gom WHERE MaGiaoDich = @maGD", conn, tran))
                {
                    delItems.Parameters.AddWithValue("@maGD", maGD);
                    delItems.ExecuteNonQuery();
                }

                using (SqlCommand delOrder = new SqlCommand("DELETE FROM Giao_Dich WHERE MaGiaoDich = @maGD", conn, tran))
                {
                    delOrder.Parameters.AddWithValue("@maGD", maGD);
                    delOrder.ExecuteNonQuery();
                }
            });
        }

        public void updateTrangThai(string maGD, string trangThai)
        {
            string sql = "UPDATE Giao_Dich SET TrangThai = @trangThai WHERE MaGiaoDich = @maGD";
            db.ExecuteNonQuery(sql,
                new SqlParameter("@maGD", maGD),
                new SqlParameter("@trangThai", trangThai));
        }

        private static void RestoreStockForOrder(SqlConnection conn, SqlTransaction tran, string maGD)
        {
            var oldItems = new List<(string MaMT, int SoLuongBan)>();
            using (SqlCommand getItems = new SqlCommand("SELECT MaMT, SoLuongBan FROM Bao_Gom WHERE MaGiaoDich = @maGD", conn, tran))
            {
                getItems.Parameters.AddWithValue("@maGD", maGD);
                using SqlDataReader reader = getItems.ExecuteReader();
                while (reader.Read())
                {
                    oldItems.Add((reader.GetString(0), reader.GetInt32(1)));
                }
            }

            foreach (var item in oldItems)
            {
                using SqlCommand restore = new SqlCommand("UPDATE May_Tinh SET SoLuong = SoLuong + @sl WHERE MaMT = @maMT", conn, tran);
                restore.Parameters.AddWithValue("@sl", item.SoLuongBan);
                restore.Parameters.AddWithValue("@maMT", item.MaMT);
                restore.ExecuteNonQuery();
            }
        }

        private static void InsertOrderItemsAndDeductStock(SqlConnection conn, SqlTransaction tran, string maGD, DataTable dtGioHang)
        {
            foreach (DataRow row in dtGioHang.Rows)
            {
                string maMT = row["MaMT"].ToString();
                int slBan = Convert.ToInt32(row["SoLuongBan"]);
                float km = Convert.ToSingle(row["KhuyenMai"]);

                using (SqlCommand checkStock = new SqlCommand("SELECT SoLuong FROM May_Tinh WHERE MaMT = @maMT", conn, tran))
                {
                    checkStock.Parameters.AddWithValue("@maMT", maMT);
                    object result = checkStock.ExecuteScalar();
                    int tonKho = result == null ? 0 : Convert.ToInt32(result);
                    if (slBan > tonKho)
                        throw new InvalidOperationException($"Không đủ tồn kho cho sản phẩm {maMT} (Còn: {tonKho}, Cần: {slBan}).");
                }

                using (SqlCommand insItem = new SqlCommand(
                    "INSERT INTO Bao_Gom (MaGiaoDich, MaMT, SoLuongBan, KhuyenMai) VALUES (@maGD, @maMT, @slBan, @km)",
                    conn, tran))
                {
                    insItem.Parameters.AddWithValue("@maGD", maGD);
                    insItem.Parameters.AddWithValue("@maMT", maMT);
                    insItem.Parameters.AddWithValue("@slBan", slBan);
                    insItem.Parameters.AddWithValue("@km", km);
                    insItem.ExecuteNonQuery();
                }

                using (SqlCommand deduct = new SqlCommand(
                    "UPDATE May_Tinh SET SoLuong = SoLuong - @sl WHERE MaMT = @maMT",
                    conn, tran))
                {
                    deduct.Parameters.AddWithValue("@sl", slBan);
                    deduct.Parameters.AddWithValue("@maMT", maMT);
                    deduct.ExecuteNonQuery();
                }
            }
        }
    }
}
