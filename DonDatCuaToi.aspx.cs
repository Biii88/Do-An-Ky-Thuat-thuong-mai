using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using DatPhongKhachSan.DAL;

namespace DatPhongKhachSan
{
    public partial class DonDatCuaToi : System.Web.UI.Page
    {
        private readonly KetNoiChung _db = new KetNoiChung();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/DangNhap.aspx?ReturnUrl=" + Server.UrlEncode(Request.RawUrl));
                return;
            }

            if (!Page.IsPostBack)
            {
                if (Request.QueryString["created"] == "1")
                {
                    lblThongBao.CssClass = "alert alert-success";
                    lblThongBao.Text = "Yêu cầu đặt phòng đã được gửi với trạng thái 'Chờ xác nhận'. Bạn sẽ thanh toán tại cơ sở lưu trú.";
                    lblThongBao.Visible = true;
                }
                NapDanhSachDon();
            }
        }

        private void NapDanhSachDon()
        {
            int userId = Convert.ToInt32(Session["UserId"]);
            string sql = @"
                SELECT b.BookingId, b.HotelId, h.HotelName, b.CheckInDate, b.CheckOutDate,
                       b.CreatedAt, b.Status, b.TotalAmount,
                       rt.RoomTypeName, bd.Quantity, bd.Nights, bd.PricePerNight
                FROM dbo.Bookings b
                INNER JOIN dbo.Hotels h ON b.HotelId = h.HotelId
                INNER JOIN dbo.BookingDetails bd ON b.BookingId = bd.BookingId
                INNER JOIN dbo.RoomTypes rt ON bd.RoomTypeId = rt.RoomTypeId
                WHERE b.UserId = @UserId
                ORDER BY b.CreatedAt DESC";

            DataTable dt = _db.LayDataTable(sql, new SqlParameter("@UserId", userId));
            gvDonDat.DataSource = dt;
            gvDonDat.DataBind();
        }

        protected bool CoTheHuy(object statusObj)
        {
            string status = Convert.ToString(statusObj);
            return status == "Chờ xác nhận" || status == "Đã xác nhận";
        }

        protected void gvDonDat_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "HuyDon")
            {
                int bookingId;
                if (!int.TryParse(Convert.ToString(e.CommandArgument), out bookingId))
                {
                    return;
                }
                int userId = Convert.ToInt32(Session["UserId"]);

                int rows = _db.ThucThiLenh(
                    @"UPDATE dbo.Bookings
                      SET Status = N'Đã hủy'
                      WHERE BookingId = @BookingId
                        AND UserId = @UserId
                        AND Status IN (N'Chờ xác nhận', N'Đã xác nhận')",
                    new SqlParameter("@BookingId", bookingId),
                    new SqlParameter("@UserId", userId));

                if (rows > 0)
                {
                    lblThongBao.CssClass = "alert alert-success";
                    lblThongBao.Text = "Đã hủy đơn #" + bookingId + " thành công.";
                }
                else
                {
                    lblThongBao.CssClass = "alert alert-danger";
                    lblThongBao.Text = "Không thể hủy đơn này ở trạng thái hiện tại.";
                }
                lblThongBao.Visible = true;
                NapDanhSachDon();
            }
        }
    }
}
