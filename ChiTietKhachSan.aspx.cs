using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using DatPhongKhachSan.DAL;

namespace DatPhongKhachSan
{
    public partial class ChiTietKhachSan : System.Web.UI.Page
    {
        private readonly KetNoiChung _db = new KetNoiChung();

        private int LayHotelId()
        {
            int id = 0;
            if (Context.Items["HotelId"] != null)
            {
                int.TryParse(Convert.ToString(Context.Items["HotelId"]), out id);
            }
            if (id <= 0 && Request.QueryString["id"] != null)
            {
                int.TryParse(Request.QueryString["id"], out id);
            }
            return id;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (BaoMat.LaAdmin(Session))
            {
                Response.Redirect("~/Admin/ThongKe.aspx", true);
                return;
            }

            int hotelId = LayHotelId();
            if (hotelId <= 0)
            {
                pnlNoiDung.Visible = false;
                lblLoi.Text = "Không tìm thấy mã cơ sở lưu trú hợp lệ.";
                lblLoi.Visible = true;
                return;
            }

            if (!Page.IsPostBack)
            {
                DateTime dNhan, dTra;
                txtNgayNhan.Text = DateTime.TryParse(Request.QueryString["nhan"], out dNhan)
                    ? dNhan.ToString("yyyy-MM-dd")
                    : DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");
                txtNgayTra.Text = DateTime.TryParse(Request.QueryString["tra"], out dTra)
                    ? dTra.ToString("yyyy-MM-dd")
                    : DateTime.Today.AddDays(2).ToString("yyyy-MM-dd");

                NapThongTinKhachSan(hotelId);
                NapLoaiPhong(hotelId);
                NapDanhGia(hotelId);
                KiemTraQuyenDanhGia(hotelId);
            }
        }

        private void NapThongTinKhachSan(int hotelId)
        {
            DataTable dt = _db.LayDataTable(
                "SELECT * FROM dbo.Hotels WHERE HotelId = @HotelId AND IsVisible = 1 AND ApprovalStatus = N'Đã duyệt'",
                new SqlParameter("@HotelId", hotelId));

            if (dt.Rows.Count == 0)
            {
                pnlNoiDung.Visible = false;
                lblLoi.Text = "Cơ sở lưu trú không tồn tại hoặc đang tạm ẩn.";
                lblLoi.Visible = true;
                return;
            }

            DataRow row = dt.Rows[0];
            lblTenKhachSan.Text = Server.HtmlEncode(Convert.ToString(row["HotelName"]));
            lblDiaDiem.Text = Server.HtmlEncode(Convert.ToString(row["Location"]));
            lblDiaChi.Text = Server.HtmlEncode(Convert.ToString(row["Address"]));
            lblDienThoai.Text = Server.HtmlEncode(Convert.ToString(row["ContactPhone"]));
            string email = Convert.ToString(row["ContactEmail"]);
            lblEmail.Text = string.IsNullOrWhiteSpace(email) ? "" : " &bull; Email: " + Server.HtmlEncode(email);
            lblMoTa.Text = Server.HtmlEncode(Convert.ToString(row["Description"]));

            DataTable dtTienNghi = _db.LayDataTable(
                @"SELECT a.AmenityName
                  FROM dbo.HotelAmenities ha
                  INNER JOIN dbo.Amenities a ON ha.AmenityId = a.AmenityId
                  WHERE ha.HotelId = @HotelId
                  ORDER BY a.AmenityName",
                new SqlParameter("@HotelId", hotelId));
            rptTienNghi.DataSource = dtTienNghi;
            rptTienNghi.DataBind();

            DataTable dtHinh = _db.LayDataTable(
                "SELECT ImageUrl, Caption FROM dbo.HotelImages WHERE HotelId = @HotelId ORDER BY SortOrder, ImageId",
                new SqlParameter("@HotelId", hotelId));
            rptHinhAnh.DataSource = dtHinh;
            rptHinhAnh.DataBind();
        }

        private void NapLoaiPhong(int hotelId)
        {
            lblThongBaoNgay.Visible = false;
            DateTime ngayNhan, ngayTra;
            if (!DateTime.TryParse(txtNgayNhan.Text, out ngayNhan) || !DateTime.TryParse(txtNgayTra.Text, out ngayTra))
            {
                lblThongBaoNgay.Text = "Vui lòng chọn ngày nhận và ngày trả phòng hợp lệ.";
                lblThongBaoNgay.Visible = true;
                dlLoaiPhong.DataSource = null;
                dlLoaiPhong.DataBind();
                return;
            }
            if (ngayNhan.Date < DateTime.Today)
            {
                lblThongBaoNgay.Text = "Ngày nhận phòng không được nhỏ hơn ngày hiện tại.";
                lblThongBaoNgay.Visible = true;
                dlLoaiPhong.DataSource = null;
                dlLoaiPhong.DataBind();
                return;
            }
            if (ngayTra <= ngayNhan)
            {
                lblThongBaoNgay.Text = "Vui lòng chọn ngày trả phòng sau ngày nhận phòng.";
                lblThongBaoNgay.Visible = true;
                dlLoaiPhong.DataSource = null;
                dlLoaiPhong.DataBind();
                return;
            }

            string sql = @"
                SELECT rt.RoomTypeId, rt.RoomTypeName, rt.Capacity, rt.PricePerNight, rt.Description, rt.ImageUrl,
                       (
                           (SELECT COUNT(*) FROM dbo.Rooms r WHERE r.RoomTypeId = rt.RoomTypeId AND r.Status = N'Available')
                           -
                           ISNULL((
                               SELECT SUM(bd.Quantity)
                               FROM dbo.BookingDetails bd
                               INNER JOIN dbo.Bookings b ON bd.BookingId = b.BookingId
                               WHERE bd.RoomTypeId = rt.RoomTypeId
                                 AND b.Status IN (N'Chờ xác nhận', N'Đã xác nhận', N'Đã nhận phòng')
                                 AND b.CheckInDate < @CheckOutDate
                                 AND b.CheckOutDate > @CheckInDate
                           ), 0)
                       ) AS SoPhongTrong
                FROM dbo.RoomTypes rt
                WHERE rt.HotelId = @HotelId
                ORDER BY rt.PricePerNight";

            DataTable dt = _db.LayDataTable(
                sql,
                new SqlParameter("@HotelId", hotelId),
                new SqlParameter("@CheckInDate", ngayNhan.Date),
                new SqlParameter("@CheckOutDate", ngayTra.Date));

            foreach (DataRow r in dt.Rows)
            {
                int trong = Convert.ToInt32(r["SoPhongTrong"]);
                if (trong < 0) r["SoPhongTrong"] = 0;
            }

            dlLoaiPhong.DataSource = dt;
            dlLoaiPhong.DataBind();
        }

        private void NapDanhGia(int hotelId)
        {
            DataTable dt = _db.LayDataTable(
                @"SELECT r.Rating, r.Comment, r.CreatedAt, u.FullName
                  FROM dbo.Reviews r
                  INNER JOIN dbo.Users u ON r.UserId = u.UserId
                  WHERE r.HotelId = @HotelId
                  ORDER BY r.CreatedAt DESC",
                new SqlParameter("@HotelId", hotelId));
            rptDanhGia.DataSource = dt;
            rptDanhGia.DataBind();
            lblChuaCoDanhGia.Visible = dt.Rows.Count == 0;
        }

        private void KiemTraQuyenDanhGia(int hotelId)
        {
            if (Session["UserId"] == null)
            {
                pnlGuiDanhGia.Visible = false;
                return;
            }
            int userId = Convert.ToInt32(Session["UserId"]);
            object count = _db.LayGiaTri(
                @"SELECT COUNT(*) FROM dbo.Bookings b
                  WHERE b.UserId = @UserId
                    AND b.HotelId = @HotelId
                    AND b.Status = N'Đã trả phòng'
                    AND NOT EXISTS (SELECT 1 FROM dbo.Reviews r WHERE r.BookingId = b.BookingId)",
                new SqlParameter("@UserId", userId),
                new SqlParameter("@HotelId", hotelId));
            pnlGuiDanhGia.Visible = Convert.ToInt32(count ?? 0) > 0;
        }

        protected void btnKiemTraPhong_Click(object sender, EventArgs e)
        {
            NapLoaiPhong(LayHotelId());
        }

        protected void dlLoaiPhong_ItemCommand(object source, DataListCommandEventArgs e)
        {
            if (e.CommandName == "DatPhong")
            {
                if (BaoMat.LaAdmin(Session) || BaoMat.LaKhachSan(Session))
                {
                    lblThongBaoNgay.Text = "Chỉ tài khoản Khách hàng mới được phép đặt phòng.";
                    lblThongBaoNgay.Visible = true;
                    return;
                }
                int hotelId = LayHotelId();
                int roomTypeId;
                if (int.TryParse(Convert.ToString(e.CommandArgument), out roomTypeId))
                {
                    string url = string.Format(
                        "~/DatPhong.aspx?hotelId={0}&roomTypeId={1}&nhan={2}&tra={3}",
                        hotelId,
                        roomTypeId,
                        Server.UrlEncode(txtNgayNhan.Text),
                        Server.UrlEncode(txtNgayTra.Text));
                    Response.Redirect(url);
                }
            }
        }

        protected void btnGuiDanhGia_Click(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/DangNhap.aspx");
                return;
            }

            int hotelId = LayHotelId();
            int userId = Convert.ToInt32(Session["UserId"]);
            int rating;
            if (!int.TryParse(ddlSoSao.SelectedValue, out rating) || rating < 1 || rating > 5)
            {
                lblThongBaoDanhGia.CssClass = "alert alert-danger";
                lblThongBaoDanhGia.Text = "Số sao đánh giá không hợp lệ.";
                lblThongBaoDanhGia.Visible = true;
                return;
            }

            object daTraPhongCount = _db.LayGiaTri(
                @"SELECT COUNT(*) FROM dbo.Bookings
                  WHERE UserId = @UserId AND HotelId = @HotelId AND Status = N'Đã trả phòng'",
                new SqlParameter("@UserId", userId),
                new SqlParameter("@HotelId", hotelId));
            if (Convert.ToInt32(daTraPhongCount ?? 0) == 0)
            {
                lblThongBaoDanhGia.CssClass = "alert alert-danger";
                lblThongBaoDanhGia.Text = "Chỉ khách hàng đã trả phòng tại cơ sở này mới có thể gửi đánh giá.";
                lblThongBaoDanhGia.Visible = true;
                return;
            }

            object bookingIdObj = _db.LayGiaTri(
                @"SELECT TOP 1 b.BookingId
                  FROM dbo.Bookings b
                  WHERE b.UserId = @UserId
                    AND b.HotelId = @HotelId
                    AND b.Status = N'Đã trả phòng'
                    AND NOT EXISTS (SELECT 1 FROM dbo.Reviews r WHERE r.BookingId = b.BookingId)
                  ORDER BY b.CheckOutDate DESC",
                new SqlParameter("@UserId", userId),
                new SqlParameter("@HotelId", hotelId));

            if (bookingIdObj == null || bookingIdObj == DBNull.Value)
            {
                lblThongBaoDanhGia.CssClass = "alert alert-danger";
                lblThongBaoDanhGia.Text = "Bạn đã gửi đánh giá cho các đơn đã trả phòng tại cơ sở này rồi.";
                lblThongBaoDanhGia.Visible = true;
                return;
            }

            string comment = txtNoiDungDanhGia.Text.Trim();

            if (string.IsNullOrEmpty(comment))
            {
                lblThongBaoDanhGia.CssClass = "alert alert-danger";
                lblThongBaoDanhGia.Text = "Vui lòng nhập nội dung nhận xét.";
                lblThongBaoDanhGia.Visible = true;
                return;
            }

            _db.ThucThiLenh(
                @"INSERT INTO dbo.Reviews (UserId, HotelId, BookingId, Rating, Comment)
                  VALUES (@UserId, @HotelId, @BookingId, @Rating, @Comment)",
                new SqlParameter("@UserId", userId),
                new SqlParameter("@HotelId", hotelId),
                new SqlParameter("@BookingId", Convert.ToInt32(bookingIdObj)),
                new SqlParameter("@Rating", rating),
                new SqlParameter("@Comment", comment));

            txtNoiDungDanhGia.Text = "";
            lblThongBaoDanhGia.CssClass = "alert alert-success";
            lblThongBaoDanhGia.Text = "Cảm ơn bạn đã gửi đánh giá!";
            lblThongBaoDanhGia.Visible = true;
            NapDanhGia(hotelId);
            KiemTraQuyenDanhGia(hotelId);
        }
    }
}
