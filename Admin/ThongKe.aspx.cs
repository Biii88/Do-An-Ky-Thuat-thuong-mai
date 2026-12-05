using System;
using System.Data;
using DatPhongKhachSan.DAL;

namespace DatPhongKhachSan.Admin
{
    public partial class ThongKe : System.Web.UI.Page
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
            lblTongKhachSan.Text = Convert.ToString(_db.LayGiaTri("SELECT COUNT(*) FROM dbo.Hotels") ?? 0);
            lblTongPhong.Text = Convert.ToString(_db.LayGiaTri("SELECT COUNT(*) FROM dbo.Rooms") ?? 0);
            lblTongDon.Text = Convert.ToString(_db.LayGiaTri("SELECT COUNT(*) FROM dbo.Bookings") ?? 0);
            lblDonCho.Text = Convert.ToString(_db.LayGiaTri("SELECT COUNT(*) FROM dbo.Bookings WHERE Status = N'Chờ xác nhận'") ?? 0);

            object doanhThu = _db.LayGiaTri("SELECT ISNULL(SUM(TotalAmount), 0) FROM dbo.Bookings WHERE Status = N'Đã trả phòng'");
            lblDoanhThu.Text = string.Format("{0:N0} VNĐ", Convert.ToDecimal(doanhThu ?? 0));
        }

        private void NapThongKeTrangThai()
        {
            DataTable dt = _db.LayDataTable(@"
                SELECT Status, COUNT(*) AS SoDon, ISNULL(SUM(TotalAmount), 0) AS TongGiaTri
                FROM dbo.Bookings
                GROUP BY Status
                ORDER BY SoDon DESC");
            gvTrangThai.DataSource = dt;
            gvTrangThai.DataBind();
        }

        private void NapThongKeKhachSan()
        {
            DataTable dt = _db.LayDataTable(@"
                SELECT h.HotelName, h.Location,
                       (SELECT COUNT(*) FROM dbo.RoomTypes rt WHERE rt.HotelId = h.HotelId) AS SoLoaiPhong,
                       (SELECT COUNT(*) FROM dbo.Rooms r INNER JOIN dbo.RoomTypes rt ON r.RoomTypeId = rt.RoomTypeId WHERE rt.HotelId = h.HotelId) AS SoPhong,
                       (SELECT COUNT(*) FROM dbo.Bookings b WHERE b.HotelId = h.HotelId) AS SoDonDat
                FROM dbo.Hotels h
                ORDER BY h.HotelId");
            gvTheoKhachSan.DataSource = dt;
            gvTheoKhachSan.DataBind();
        }
    }
}
