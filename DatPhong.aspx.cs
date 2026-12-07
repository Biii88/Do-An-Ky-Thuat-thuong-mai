using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using DatPhongKhachSan.DAL;

namespace DatPhongKhachSan
{
    public partial class DatPhong : System.Web.UI.Page
    {
        private readonly KetNoiChung _db = new KetNoiChung();

        private int HotelId
        {
            get
            {
                int id = 0;
                int.TryParse(Request.QueryString["hotelId"], out id);
                return id;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/DangNhap.aspx?ReturnUrl=" + Server.UrlEncode(Request.RawUrl));
                return;
            }

            if (BaoMat.LaAdmin(Session))
            {
                Response.Redirect("~/Admin/ThongKe.aspx", true);
                return;
            }

            if (BaoMat.LaKhachSan(Session))
            {
                pnlFormDat.Visible = false;
                HienLoi("Tài khoản Khách sạn không được phép đặt phòng. Chỉ tài khoản Khách hàng mới có thể đặt phòng.");
                return;
            }

            if (HotelId <= 0)
            {
                pnlFormDat.Visible = false;
                HienLoi("Thiếu thông tin cơ sở lưu trú để đặt phòng.");
                return;
            }

            if (!Page.IsPostBack)
            {
                NapThongTinBanDau();
            }
        }

        private void NapThongTinBanDau()
        {
            DataTable dtHotel = _db.LayDataTable(
                "SELECT HotelName FROM dbo.Hotels WHERE HotelId = @HotelId AND IsVisible = 1 AND ApprovalStatus = N'Đã duyệt'",
                new SqlParameter("@HotelId", HotelId));
            if (dtHotel.Rows.Count == 0)
            {
                pnlFormDat.Visible = false;
                HienLoi("Cơ sở lưu trú không tồn tại hoặc đang tạm ẩn.");
                return;
            }

            lblTenKhachSan.Text = Server.HtmlEncode(Convert.ToString(dtHotel.Rows[0]["HotelName"]));
            lnkQuayLai.NavigateUrl = "~/ChiTietKhachSan.aspx?id=" + HotelId;

            DataTable dtRooms = _db.LayDataTable(
                "SELECT RoomTypeId, RoomTypeName + N' (' + CAST(Capacity AS NVARCHAR(10)) + N' khách)' AS TenHienThi FROM dbo.RoomTypes WHERE HotelId = @HotelId ORDER BY PricePerNight",
                new SqlParameter("@HotelId", HotelId));
            ddlLoaiPhong.DataSource = dtRooms;
            ddlLoaiPhong.DataTextField = "TenHienThi";
            ddlLoaiPhong.DataValueField = "RoomTypeId";
            ddlLoaiPhong.DataBind();

            string reqRoomType = Request.QueryString["roomTypeId"];
            if (!string.IsNullOrEmpty(reqRoomType) && ddlLoaiPhong.Items.FindByValue(reqRoomType) != null)
            {
                ddlLoaiPhong.SelectedValue = reqRoomType;
            }

            DateTime dNhan, dTra;
            txtNgayNhan.Text = DateTime.TryParse(Request.QueryString["nhan"], out dNhan)
                ? dNhan.ToString("yyyy-MM-dd")
                : DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");
            txtNgayTra.Text = DateTime.TryParse(Request.QueryString["tra"], out dTra)
                ? dTra.ToString("yyyy-MM-dd")
                : DateTime.Today.AddDays(2).ToString("yyyy-MM-dd");

            txtHoTenKhach.Text = Convert.ToString(Session["FullName"]);
            txtDienThoaiKhach.Text = Convert.ToString(Session["Phone"]);
            txtEmailKhach.Text = Convert.ToString(Session["Email"]);

            TinhTamTinh();
        }

        private void TinhTamTinh()
        {
            lblThongBao.Visible = false;
            int roomTypeId;
            if (!int.TryParse(ddlLoaiPhong.SelectedValue, out roomTypeId))
            {
                return;
            }

            DateTime ngayNhan, ngayTra;
            if (!DateTime.TryParse(txtNgayNhan.Text, out ngayNhan) || !DateTime.TryParse(txtNgayTra.Text, out ngayTra))
            {
                HienLoi("Ngày nhận/trả phòng không hợp lệ.");
                return;
            }

            if (ngayTra <= ngayNhan)
            {
                HienLoi("Ngày trả phòng phải sau ngày nhận phòng.");
                lblSoDem.Text = "0 đêm";
                lblTongTien.Text = "0 VNĐ";
                return;
            }

            int soDem = (ngayTra.Date - ngayNhan.Date).Days;
            int soLuong = 1;
            if (!int.TryParse(txtSoLuong.Text, out soLuong) || soLuong < 1)
            {
                soLuong = 1;
                txtSoLuong.Text = "1";
            }

            object giaObj = _db.LayGiaTri(
                "SELECT PricePerNight FROM dbo.RoomTypes WHERE RoomTypeId = @RoomTypeId",
                new SqlParameter("@RoomTypeId", roomTypeId));
            decimal donGia = giaObj != null ? Convert.ToDecimal(giaObj) : 0;

            int phongTrong = _db.DemSoPhongKhaDung(roomTypeId, ngayNhan, ngayTra);
            decimal tongTien = donGia * soLuong * soDem;

            lblPhongTrong.Text = phongTrong + " phòng";
            lblDonGia.Text = string.Format("{0:N0} VNĐ", donGia);
            lblSoDem.Text = soDem + " đêm";
            lblTongTien.Text = string.Format("{0:N0} VNĐ", tongTien);
        }

        protected void CapNhatTamTinh_Changed(object sender, EventArgs e)
        {
            TinhTamTinh();
        }

        protected void btnGuiYeuCau_Click(object sender, EventArgs e)
        {
            DateTime ngayNhan, ngayTra;
            if (!DateTime.TryParse(txtNgayNhan.Text, out ngayNhan) || !DateTime.TryParse(txtNgayTra.Text, out ngayTra) || ngayTra <= ngayNhan)
            {
                HienLoi("Ngày trả phòng phải sau ngày nhận phòng.");
                return;
            }
            if (ngayNhan.Date < DateTime.Today)
            {
                HienLoi("Ngày nhận phòng không được nhỏ hơn ngày hiện tại.");
                return;
            }

            int roomTypeId;
            int soLuong = 1;
            if (!int.TryParse(ddlLoaiPhong.SelectedValue, out roomTypeId) || !int.TryParse(txtSoLuong.Text, out soLuong) || soLuong < 1)
            {
                HienLoi("Vui lòng chọn loại phòng và số lượng phòng hợp lệ.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtHoTenKhach.Text) || string.IsNullOrWhiteSpace(txtDienThoaiKhach.Text) || string.IsNullOrWhiteSpace(txtEmailKhach.Text))
            {
                HienLoi("Vui lòng nhập đầy đủ họ tên, số điện thoại và email liên hệ.");
                return;
            }

            // Kiểm tra loại phòng có đúng thuộc cơ sở lưu trú đang hiển thị & đã duyệt hay không
            object giaObj = _db.LayGiaTri(
                @"SELECT rt.PricePerNight
                  FROM dbo.RoomTypes rt
                  INNER JOIN dbo.Hotels h ON rt.HotelId = h.HotelId
                  WHERE rt.RoomTypeId = @RoomTypeId AND rt.HotelId = @HotelId AND h.IsVisible = 1 AND h.ApprovalStatus = N'Đã duyệt'",
                new SqlParameter("@RoomTypeId", roomTypeId),
                new SqlParameter("@HotelId", HotelId));
            if (giaObj == null || giaObj == DBNull.Value)
            {
                HienLoi("Loại phòng không thuộc cơ sở lưu trú này hoặc cơ sở đang tạm ẩn.");
                return;
            }

            // Kiểm tra lại số phòng còn trống
            int phongTrong = _db.DemSoPhongKhaDung(roomTypeId, ngayNhan, ngayTra);
            if (phongTrong < soLuong)
            {
                HienLoi(string.Format("Số phòng trống không đủ (hiện chỉ còn {0} phòng khả dụng trong khoảng ngày này).", phongTrong));
                TinhTamTinh();
                return;
            }

            decimal donGia = Convert.ToDecimal(giaObj);
            int soDem = (ngayTra.Date - ngayNhan.Date).Days;
            decimal tongTien = donGia * soLuong * soDem;
            int userId = Convert.ToInt32(Session["UserId"]);

            int bookingId = _db.ThucThiThemLayId(
                @"INSERT INTO dbo.Bookings (UserId, HotelId, GuestName, GuestPhone, GuestEmail, CheckInDate, CheckOutDate, Status, TotalAmount, Notes)
                  VALUES (@UserId, @HotelId, @GuestName, @GuestPhone, @GuestEmail, @CheckInDate, @CheckOutDate, N'Chờ xác nhận', @TotalAmount, @Notes)",
                new SqlParameter("@UserId", userId),
                new SqlParameter("@HotelId", HotelId),
                new SqlParameter("@GuestName", txtHoTenKhach.Text.Trim()),
                new SqlParameter("@GuestPhone", txtDienThoaiKhach.Text.Trim()),
                new SqlParameter("@GuestEmail", txtEmailKhach.Text.Trim()),
                new SqlParameter("@CheckInDate", ngayNhan.Date),
                new SqlParameter("@CheckOutDate", ngayTra.Date),
                new SqlParameter("@TotalAmount", tongTien),
                new SqlParameter("@Notes", txtGhiChu.Text.Trim()));

            if (bookingId <= 0)
            {
                HienLoi("Không thể tạo đơn đặt phòng, vui lòng thử lại.");
                return;
            }

            _db.ThucThiLenh(
                @"INSERT INTO dbo.BookingDetails (BookingId, RoomTypeId, Quantity, PricePerNight, Nights)
                  VALUES (@BookingId, @RoomTypeId, @Quantity, @PricePerNight, @Nights)",
                new SqlParameter("@BookingId", bookingId),
                new SqlParameter("@RoomTypeId", roomTypeId),
                new SqlParameter("@Quantity", soLuong),
                new SqlParameter("@PricePerNight", donGia),
                new SqlParameter("@Nights", soDem));

            Response.Redirect("~/DonDatCuaToi.aspx?created=1");
        }

        private void HienLoi(string msg)
        {
            lblThongBao.CssClass = "alert alert-danger";
            lblThongBao.Text = msg;
            lblThongBao.Visible = true;
        }
    }
}
