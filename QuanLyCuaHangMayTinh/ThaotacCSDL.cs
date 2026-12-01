using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyCuaHangMayTinh
{
    public class ThaotacCSDL
    {
        SqlConnection sqlConn;
        SqlDataAdapter da;
        DataSet ds;

        public ThaotacCSDL()
        {
            string strCnn = @"Data Source=.\SQLEXPRESS; Database=CSN; Integrated Security=True; TrustServerCertificate=True;";
            sqlConn = new SqlConnection(strCnn);
        }

        // Cho cau lenh SELECT
        public DataTable Execute(string sqlStr)
        {
            da = new SqlDataAdapter(sqlStr, sqlConn);
            ds = new DataSet();
            da.Fill(ds);
            return ds.Tables[0];
        }

        // Cho cau lenh Them, Xoa, Sua
        public void ExecuteNonQuery(string strSQL)
        {
            SqlCommand sqlcmd = new SqlCommand(strSQL, sqlConn);
            try
            {
                sqlConn.Open();
                sqlcmd.ExecuteNonQuery();
            }
            finally
            {
                if (sqlConn.State == ConnectionState.Open)
                    sqlConn.Close();
            }
        }

        // Tao ma tu dong tang theo tien to (VD: NCC01 -> NCC02)
        public string TaoMaTuDong(string tenBang, string tenCotMa, string tienTo, int doDaiSo = 2)
        {
            string sql = string.Format("SELECT {0} FROM {1} WHERE {0} LIKE '{2}%'",
                tenCotMa, tenBang, tienTo);
            DataTable dt = Execute(sql);

            int max = 0;
            foreach (DataRow row in dt.Rows)
            {
                string ma = row[0].ToString().Trim();
                if (ma.Length > tienTo.Length)
                {
                    string phanSo = ma.Substring(tienTo.Length);
                    if (int.TryParse(phanSo, out int so) && so < 10000 && so > max)
                    {
                        max = so;
                    }
                }
            }

            return tienTo + (max + 1).ToString("D" + doDaiSo);
        }
    }
}
