using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using DatPhongKhachSan.DAL;

namespace DatPhongKhachSan.Hotel
{
    public partial class QuanLyDatPhong : System.Web.UI.Page
    {
        private readonly KetNoiChung _db = new KetNoiChung();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                NapDanhSachDon();
            }
        }

        private void NapDanhSachDon()
        {
            int ownerUserId = Convert.ToInt32(Session["UserId"]);
            string sql = @"
                SELECT b.BookingId, b.GuestName, b.GuestPhone, b.CheckInDate, b.CheckOutDate,
                       b.Status, b.TotalAmount, b.CreatedAt,
                       h.HotelName, rt.RoomTypeName, bd.Quantity, bd.Nights
                FROM dbo.Bookings b
                INNER JOIN dbo.Hotels h ON b.HotelId = h.HotelId
                INNER JOIN dbo.BookingDetails bd ON b.BookingId = bd.BookingId
                INNER JOIN dbo.RoomTypes rt ON bd.RoomTypeId = rt.RoomTypeId
                WHERE h.OwnerUserId = @OwnerUserId";

            if (!string.IsNullOrEmpty(ddlLocTrangThai.SelectedValue))
            {
                sql += " AND b.Status = @Status ORDER BY b.CreatedAt DESC";
                gvDonDat.DataSource = _db.LayDataTable(sql,
                    new SqlParameter("@OwnerUserId", ownerUserId),
                    new SqlParameter("@Status", ddlLocTrangThai.SelectedValue));
            }
            else
            {
                sql += " ORDER BY b.CreatedAt DESC";
                gvDonDat.DataSource = _db.LayDataTable(sql, new SqlParameter("@OwnerUserId", ownerUserId));
            }
            gvDonDat.DataBind();
        }

        protected void ddlLocTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            NapDanhSachDon();
        }

        protected void gvDonDat_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int bookingId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out bookingId)) return;
            int ownerUserId = Convert.ToInt32(Session["UserId"]);

            // Kiểm tra đơn này có thuộc khách sạn của chủ đang đăng nhập không
            object thuocQuyen = _db.LayGiaTri(
                @"SELECT COUNT(*)
                  FROM dbo.Bookings b
                  INNER JOIN dbo.Hotels h ON b.HotelId = h.HotelId
                  WHERE b.BookingId = @BookingId AND h.OwnerUserId = @OwnerUserId",
                new SqlParameter("@BookingId", bookingId),
                new SqlParameter("@OwnerUserId", ownerUserId));
            if (Convert.ToInt32(thuocQuyen ?? 0) == 0)
            {
                HienThongBao("Bạn không có quyền xử lý đơn đặt phòng này.", false);
                return;
            }

            string trangThaiMoi = null;
            string trangThaiYeuCau = null;
            switch (e.CommandName)
            {
                case "XacNhan":
                    if (!KiemTraDuPhongChoDon(bookingId))
                    {
                        HienThongBao("Không đủ phòng trống trong khoảng ngày này để xác nhận đơn #" + bookingId + ".", false);
                        return;
                    }
                    trangThaiMoi = "Đã xác nhận";
                    trangThaiYeuCau = "Chờ xác nhận";
                    break;
                case "TuChoi":
                    trangThaiMoi = "Từ chối";
                    trangThaiYeuCau = "Chờ xác nhận";
                    break;
                case "NhanPhong":
                    trangThaiMoi = "Đã nhận phòng";
                    trangThaiYeuCau = "Đã xác nhận";
                    break;
                case "TraPhong":
                    trangThaiMoi = "Đã trả phòng";
                    trangThaiYeuCau = "Đã nhận phòng";
                    break;
                case "HuyDon":
                    trangThaiMoi = "Đã hủy";
                    break;
            }

            if (trangThaiMoi != null)
            {
                int rows;
                if (e.CommandName == "HuyDon")
                {
                    rows = _db.ThucThiLenh(
                        @"UPDATE dbo.Bookings
                          SET Status = @Status
                          WHERE BookingId = @BookingId
                            AND Status IN (N'Chờ xác nhận', N'Đã xác nhận')",
                        new SqlParameter("@Status", trangThaiMoi),
                        new SqlParameter("@BookingId", bookingId));
                }
                else
                {
                    rows = _db.ThucThiLenh(
                        @"UPDATE dbo.Bookings
                          SET Status = @Status
                          WHERE BookingId = @BookingId
                            AND Status = @ExpectedStatus",
                        new SqlParameter("@Status", trangThaiMoi),
                        new SqlParameter("@BookingId", bookingId),
                        new SqlParameter("@ExpectedStatus", trangThaiYeuCau));
                }

                if (rows > 0)
                {
                    HienThongBao("Đã cập nhật đơn #" + bookingId + " sang trạng thái '" + trangThaiMoi + "'.", true);
                }
                else
                {
                    HienThongBao("Không thể chuyển đơn #" + bookingId + " sang '" + trangThaiMoi + "' từ trạng thái hiện tại.", false);
                }
                NapDanhSachDon();
            }
        }

        private bool KiemTraDuPhongChoDon(int bookingId)
        {
            DataTable dt = _db.LayDataTable(@"
                SELECT b.CheckInDate, b.CheckOutDate, bd.RoomTypeId, bd.Quantity
                FROM dbo.Bookings b
                INNER JOIN dbo.BookingDetails bd ON b.BookingId = bd.BookingId
                WHERE b.BookingId = @BookingId",
                new SqlParameter("@BookingId", bookingId));

            if (dt.Rows.Count == 0) return false;

            foreach (DataRow row in dt.Rows)
            {
                int roomTypeId = Convert.ToInt32(row["RoomTypeId"]);
                int quantity = Convert.ToInt32(row["Quantity"]);
                DateTime checkIn = Convert.ToDateTime(row["CheckInDate"]);
                DateTime checkOut = Convert.ToDateTime(row["CheckOutDate"]);

                object totalAvailObj = _db.LayGiaTri(@"
                    SELECT
                        (SELECT COUNT(*) FROM dbo.Rooms WHERE RoomTypeId = @RoomTypeId AND Status = N'Available')
                        -
                        ISNULL((
                            SELECT SUM(bd2.Quantity)
                            FROM dbo.BookingDetails bd2
                            INNER JOIN dbo.Bookings b2 ON bd2.BookingId = b2.BookingId
                            WHERE bd2.RoomTypeId = @RoomTypeId
                              AND b2.BookingId <> @BookingId
                              AND b2.Status IN (N'Đã xác nhận', N'Đã nhận phòng')
                              AND b2.CheckInDate < @CheckOutDate
                              AND b2.CheckOutDate > @CheckInDate
                        ), 0)",
                    new SqlParameter("@RoomTypeId", roomTypeId),
                    new SqlParameter("@BookingId", bookingId),
                    new SqlParameter("@CheckInDate", checkIn),
                    new SqlParameter("@CheckOutDate", checkOut));

                int avail = Convert.ToInt32(totalAvailObj ?? 0);
                if (avail < quantity) return false;
            }
            return true;
        }

        private void HienThongBao(string msg, bool ok)
        {
            lblThongBao.CssClass = ok ? "alert alert-success" : "alert alert-danger";
            lblThongBao.Text = msg;
            lblThongBao.Visible = true;
        }
    }
}
