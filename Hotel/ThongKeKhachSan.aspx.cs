using System;
using System.Data;
using System.Data.SqlClient;
using DatPhongKhachSan.DAL;

namespace DatPhongKhachSan.Hotel
{
    public partial class ThongKeKhachSan : System.Web.UI.Page
    {
        private readonly KetNoiChung _db = new KetNoiChung();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                NapChiSoTongQuan();
                NapThongKeTrangThai();
                NapThongKeKhachSan();
            }
        }

        private void NapChiSoTongQuan()
        {
            int ownerUserId = Convert.ToInt32(Session["UserId"]);
            lblTongKhachSan.Text = Convert.ToString(_db.LayGiaTri(
                "SELECT COUNT(*) FROM dbo.Hotels WHERE OwnerUserId = @OwnerUserId",
                new SqlParameter("@OwnerUserId", ownerUserId)) ?? 0);

            lblTongPhong.Text = Convert.ToString(_db.LayGiaTri(
                @"SELECT COUNT(*) FROM dbo.Rooms r
                  INNER JOIN dbo.RoomTypes rt ON r.RoomTypeId = rt.RoomTypeId
                  INNER JOIN dbo.Hotels h ON rt.HotelId = h.HotelId
                  WHERE h.OwnerUserId = @OwnerUserId",
                new SqlParameter("@OwnerUserId", ownerUserId)) ?? 0);

            lblTongDon.Text = Convert.ToString(_db.LayGiaTri(
                @"SELECT COUNT(*) FROM dbo.Bookings b
                  INNER JOIN dbo.Hotels h ON b.HotelId = h.HotelId
                  WHERE h.OwnerUserId = @OwnerUserId",
                new SqlParameter("@OwnerUserId", ownerUserId)) ?? 0);

            lblDonCho.Text = Convert.ToString(_db.LayGiaTri(
                @"SELECT COUNT(*) FROM dbo.Bookings b
                  INNER JOIN dbo.Hotels h ON b.HotelId = h.HotelId
                  WHERE h.OwnerUserId = @OwnerUserId AND b.Status = N'Chờ xác nhận'",
                new SqlParameter("@OwnerUserId", ownerUserId)) ?? 0);

            object doanhThu = _db.LayGiaTri(
                @"SELECT ISNULL(SUM(b.TotalAmount), 0)
                  FROM dbo.Bookings b
                  INNER JOIN dbo.Hotels h ON b.HotelId = h.HotelId
                  WHERE h.OwnerUserId = @OwnerUserId AND b.Status = N'Đã trả phòng'",
                new SqlParameter("@OwnerUserId", ownerUserId));
            lblDoanhThu.Text = string.Format("{0:N0} VNĐ", Convert.ToDecimal(doanhThu ?? 0));
        }

        private void NapThongKeTrangThai()
        {
            int ownerUserId = Convert.ToInt32(Session["UserId"]);
            DataTable dt = _db.LayDataTable(@"
                SELECT b.Status, COUNT(*) AS SoDon, ISNULL(SUM(b.TotalAmount), 0) AS TongGiaTri
                FROM dbo.Bookings b
                INNER JOIN dbo.Hotels h ON b.HotelId = h.HotelId
                WHERE h.OwnerUserId = @OwnerUserId
                GROUP BY b.Status
                ORDER BY SoDon DESC",
                new SqlParameter("@OwnerUserId", ownerUserId));
            gvTrangThai.DataSource = dt;
            gvTrangThai.DataBind();
        }

        private void NapThongKeKhachSan()
        {
            int ownerUserId = Convert.ToInt32(Session["UserId"]);
            DataTable dt = _db.LayDataTable(@"
                SELECT h.HotelName, h.Location, h.ApprovalStatus,
                       (SELECT COUNT(*) FROM dbo.RoomTypes rt WHERE rt.HotelId = h.HotelId) AS SoLoaiPhong,
                       (SELECT COUNT(*) FROM dbo.Rooms r INNER JOIN dbo.RoomTypes rt ON r.RoomTypeId = rt.RoomTypeId WHERE rt.HotelId = h.HotelId) AS SoPhong,
                       (SELECT COUNT(*) FROM dbo.Bookings b WHERE b.HotelId = h.HotelId) AS SoDonDat
                FROM dbo.Hotels h
                WHERE h.OwnerUserId = @OwnerUserId
                ORDER BY h.HotelId DESC",
                new SqlParameter("@OwnerUserId", ownerUserId));
            gvTheoKhachSan.DataSource = dt;
            gvTheoKhachSan.DataBind();
        }
    }
}
