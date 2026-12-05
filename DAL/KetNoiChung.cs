using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace DatPhongKhachSan.DAL
{
    /// <summary>
    /// Lớp truy cập dữ liệu dùng chung với ADO.NET và SQL Server LocalDB.
    /// Mọi truy vấn có dữ liệu người dùng đều sử dụng SqlParameter để chống SQL Injection.
    /// </summary>
    public class KetNoiChung
    {
        private readonly string _chuoiKetNoi;
        private SqlConnection _ketNoi;

        public KetNoiChung()
        {
            _chuoiKetNoi = ConfigurationManager.ConnectionStrings["KetNoiDB"].ConnectionString;
        }

        public SqlConnection MoKetNoi()
        {
            if (_ketNoi == null)
            {
                _ketNoi = new SqlConnection(_chuoiKetNoi);
            }
            if (_ketNoi.State != ConnectionState.Open)
            {
                _ketNoi.Open();
            }
            return _ketNoi;
        }

        public void DongKetNoi()
        {
            if (_ketNoi != null)
            {
                if (_ketNoi.State != ConnectionState.Closed)
                {
                    _ketNoi.Close();
                }
                _ketNoi.Dispose();
                _ketNoi = null;
            }
        }

        /// <summary>
        /// Thực thi câu lệnh SELECT và trả về DataTable.
        /// </summary>
        public DataTable LayDataTable(string sql, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(_chuoiKetNoi))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    conn.Open();
                    da.Fill(dt);
                }
            }
            return dt;
        }

        /// <summary>
        /// Lấy một giá trị tổng hợp (COUNT, SUM, MAX, ...) bằng ExecuteScalar.
        /// </summary>
        public object LayGiaTri(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(_chuoiKetNoi))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        /// <summary>
        /// Thực thi INSERT, UPDATE, DELETE bằng ExecuteNonQuery.
        /// </summary>
        public int ThucThiLenh(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(_chuoiKetNoi))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Thực thi INSERT và trả về ID vừa tạo (SCOPE_IDENTITY).
        /// </summary>
        public int ThucThiThemLayId(string sql, params SqlParameter[] parameters)
        {
            string fullSql = sql.TrimEnd(';') + "; SELECT CAST(SCOPE_IDENTITY() AS INT);";
            object result = LayGiaTri(fullSql, parameters);
            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
        }

        /// <summary>
        /// Đếm số lượng phòng còn khả dụng của một loại phòng trong khoảng ngày [checkIn, checkOut).
        /// </summary>
        public int DemSoPhongKhaDung(int roomTypeId, DateTime checkIn, DateTime checkOut)
        {
            string sql = @"
                SELECT
                    (SELECT COUNT(*) FROM dbo.Rooms WHERE RoomTypeId = @RoomTypeId AND Status = N'Available')
                    -
                    ISNULL((
                        SELECT SUM(bd.Quantity)
                        FROM dbo.BookingDetails bd
                        INNER JOIN dbo.Bookings b ON bd.BookingId = b.BookingId
                        WHERE bd.RoomTypeId = @RoomTypeId
                          AND b.Status IN (N'Chờ xác nhận', N'Đã xác nhận', N'Đã nhận phòng')
                          AND b.CheckInDate < @CheckOutDate
                          AND b.CheckOutDate > @CheckInDate
                    ), 0)";

            object result = LayGiaTri(
                sql,
                new SqlParameter("@RoomTypeId", roomTypeId),
                new SqlParameter("@CheckInDate", checkIn.Date),
                new SqlParameter("@CheckOutDate", checkOut.Date));

            int available = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
            return available < 0 ? 0 : available;
        }
    }
}
