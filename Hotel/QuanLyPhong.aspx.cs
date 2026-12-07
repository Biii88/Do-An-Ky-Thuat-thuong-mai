using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using DatPhongKhachSan.DAL;

namespace DatPhongKhachSan.Hotel
{
    public partial class QuanLyPhong : System.Web.UI.Page
    {
        private readonly KetNoiChung _db = new KetNoiChung();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                NapKhachSan();
                NapLoaiPhong();
            }
        }

        private void NapKhachSan()
        {
            int ownerUserId = Convert.ToInt32(Session["UserId"]);
            DataTable dt = _db.LayDataTable(
                "SELECT HotelId, HotelName FROM dbo.Hotels WHERE OwnerUserId = @OwnerUserId ORDER BY HotelName",
                new SqlParameter("@OwnerUserId", ownerUserId));
            ddlKhachSan.DataSource = dt;
            ddlKhachSan.DataTextField = "HotelName";
            ddlKhachSan.DataValueField = "HotelId";
            ddlKhachSan.DataBind();
        }

        private void NapLoaiPhong()
        {
            int hotelId;
            if (!int.TryParse(ddlKhachSan.SelectedValue, out hotelId))
            {
                gvLoaiPhong.DataSource = null;
                gvLoaiPhong.DataBind();
                return;
            }

            string sql = @"
                SELECT rt.RoomTypeId, rt.RoomTypeName, rt.Capacity, rt.PricePerNight,
                       (SELECT COUNT(*) FROM dbo.Rooms r WHERE r.RoomTypeId = rt.RoomTypeId) AS TongPhong,
                       (SELECT COUNT(*) FROM dbo.Rooms r WHERE r.RoomTypeId = rt.RoomTypeId AND r.Status = N'Available') AS PhongSanSang
                FROM dbo.RoomTypes rt
                WHERE rt.HotelId = @HotelId
                ORDER BY rt.PricePerNight";

            DataTable dt = _db.LayDataTable(sql, new SqlParameter("@HotelId", hotelId));
            gvLoaiPhong.DataSource = dt;
            gvLoaiPhong.DataBind();
        }

        protected void ddlKhachSan_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnLamMoiLoaiPhong_Click(sender, e);
            NapLoaiPhong();
        }

        protected void btnLuuLoaiPhong_Click(object sender, EventArgs e)
        {
            int hotelId;
            int sucChua;
            decimal giaDem;
            if (!int.TryParse(ddlKhachSan.SelectedValue, out hotelId) ||
                string.IsNullOrWhiteSpace(txtTenLoaiPhong.Text) ||
                !int.TryParse(txtSucChua.Text, out sucChua) || sucChua < 1 ||
                !decimal.TryParse(txtGiaDem.Text, out giaDem) || giaDem < 0)
            {
                HienThongBao("Vui lòng chọn cơ sở và nhập hợp lệ tên loại phòng, sức chứa, giá mỗi đêm.", false);
                return;
            }

            int ownerUserId = Convert.ToInt32(Session["UserId"]);
            object thuocQuyen = _db.LayGiaTri(
                "SELECT COUNT(*) FROM dbo.Hotels WHERE HotelId = @HotelId AND OwnerUserId = @OwnerUserId",
                new SqlParameter("@HotelId", hotelId),
                new SqlParameter("@OwnerUserId", ownerUserId));
            if (Convert.ToInt32(thuocQuyen ?? 0) == 0)
            {
                HienThongBao("Bạn không có quyền chỉnh sửa cơ sở này.", false);
                return;
            }

            int roomTypeId = Convert.ToInt32(hfRoomTypeId.Value);
            string img = string.IsNullOrWhiteSpace(txtAnhPhong.Text) ? "Images/room-standard.png" : txtAnhPhong.Text.Trim();

            if (roomTypeId == 0)
            {
                _db.ThucThiLenh(
                    @"INSERT INTO dbo.RoomTypes (HotelId, RoomTypeName, Capacity, PricePerNight, Description, ImageUrl)
                      VALUES (@HotelId, @RoomTypeName, @Capacity, @PricePerNight, @Description, @ImageUrl)",
                    new SqlParameter("@HotelId", hotelId),
                    new SqlParameter("@RoomTypeName", txtTenLoaiPhong.Text.Trim()),
                    new SqlParameter("@Capacity", sucChua),
                    new SqlParameter("@PricePerNight", giaDem),
                    new SqlParameter("@Description", txtMoTaPhong.Text.Trim()),
                    new SqlParameter("@ImageUrl", img));
                HienThongBao("Đã thêm loại phòng mới.", true);
            }
            else
            {
                _db.ThucThiLenh(
                    @"UPDATE dbo.RoomTypes
                      SET RoomTypeName = @RoomTypeName, Capacity = @Capacity, PricePerNight = @PricePerNight,
                          Description = @Description, ImageUrl = @ImageUrl
                      WHERE RoomTypeId = @RoomTypeId AND HotelId = @HotelId",
                    new SqlParameter("@RoomTypeName", txtTenLoaiPhong.Text.Trim()),
                    new SqlParameter("@Capacity", sucChua),
                    new SqlParameter("@PricePerNight", giaDem),
                    new SqlParameter("@Description", txtMoTaPhong.Text.Trim()),
                    new SqlParameter("@ImageUrl", img),
                    new SqlParameter("@RoomTypeId", roomTypeId),
                    new SqlParameter("@HotelId", hotelId));
                HienThongBao("Đã cập nhật loại phòng.", true);
            }

            NapLoaiPhong();
        }

        protected void btnLamMoiLoaiPhong_Click(object sender, EventArgs e)
        {
            hfRoomTypeId.Value = "0";
            lblTieuDeLoaiPhong.Text = "Thêm loại phòng mới";
            txtTenLoaiPhong.Text = "";
            txtSucChua.Text = "2";
            txtGiaDem.Text = "500000";
            txtAnhPhong.Text = "Images/room-standard.png";
            txtMoTaPhong.Text = "";
            pnlDanhSachPhong.Visible = false;
            lblThongBao.Visible = false;
        }

        protected void gvLoaiPhong_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int roomTypeId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out roomTypeId)) return;

            int ownerUserId = Convert.ToInt32(Session["UserId"]);
            DataTable dt = _db.LayDataTable(
                @"SELECT rt.* FROM dbo.RoomTypes rt
                  INNER JOIN dbo.Hotels h ON rt.HotelId = h.HotelId
                  WHERE rt.RoomTypeId = @RoomTypeId AND h.OwnerUserId = @OwnerUserId",
                new SqlParameter("@RoomTypeId", roomTypeId),
                new SqlParameter("@OwnerUserId", ownerUserId));
            if (dt.Rows.Count == 0)
            {
                HienThongBao("Bạn không có quyền thao tác với loại phòng này.", false);
                return;
            }

            if (e.CommandName == "Sua")
            {
                DataRow r = dt.Rows[0];
                hfRoomTypeId.Value = roomTypeId.ToString();
                lblTieuDeLoaiPhong.Text = "Chỉnh sửa loại phòng #" + roomTypeId;
                txtTenLoaiPhong.Text = Convert.ToString(r["RoomTypeName"]);
                txtSucChua.Text = Convert.ToString(r["Capacity"]);
                txtGiaDem.Text = Convert.ToString(r["PricePerNight"]);
                txtAnhPhong.Text = Convert.ToString(r["ImageUrl"]);
                txtMoTaPhong.Text = Convert.ToString(r["Description"]);
            }
            else if (e.CommandName == "ChonPhong")
            {
                hfRoomTypeId.Value = roomTypeId.ToString();
                lblTenLoaiDangChon.Text = Server.HtmlEncode(Convert.ToString(dt.Rows[0]["RoomTypeName"]));
                pnlDanhSachPhong.Visible = true;
                NapDanhSachPhongCon(roomTypeId);
            }
        }

        private void NapDanhSachPhongCon(int roomTypeId)
        {
            DataTable dt = _db.LayDataTable(
                "SELECT RoomId, RoomCode, Status FROM dbo.Rooms WHERE RoomTypeId = @RoomTypeId ORDER BY RoomCode",
                new SqlParameter("@RoomTypeId", roomTypeId));
            gvPhong.DataSource = dt;
            gvPhong.DataBind();
        }

        protected void btnThemPhong_Click(object sender, EventArgs e)
        {
            int roomTypeId = Convert.ToInt32(hfRoomTypeId.Value);
            string code = txtMaPhong.Text.Trim();
            if (roomTypeId <= 0 || string.IsNullOrEmpty(code))
            {
                HienThongBao("Vui lòng nhập mã phòng hợp lệ.", false);
                return;
            }

            object exists = _db.LayGiaTri(
                "SELECT COUNT(*) FROM dbo.Rooms WHERE RoomTypeId = @RoomTypeId AND RoomCode = @RoomCode",
                new SqlParameter("@RoomTypeId", roomTypeId),
                new SqlParameter("@RoomCode", code));
            if (Convert.ToInt32(exists ?? 0) > 0)
            {
                HienThongBao("Mã phòng '" + Server.HtmlEncode(code) + "' đã tồn tại trong loại phòng này.", false);
                return;
            }

            _db.ThucThiLenh(
                "INSERT INTO dbo.Rooms (RoomTypeId, RoomCode, Status) VALUES (@RoomTypeId, @RoomCode, N'Available')",
                new SqlParameter("@RoomTypeId", roomTypeId),
                new SqlParameter("@RoomCode", code));

            txtMaPhong.Text = "";
            HienThongBao("Đã thêm phòng '" + Server.HtmlEncode(code) + "'.", true);
            NapDanhSachPhongCon(roomTypeId);
            NapLoaiPhong();
        }

        private bool CoTheGiamPhongSanSang(int roomId, int roomTypeId)
        {
            object stObj = _db.LayGiaTri("SELECT Status FROM dbo.Rooms WHERE RoomId = @RoomId", new SqlParameter("@RoomId", roomId));
            string currentStatus = Convert.ToString(stObj);
            if (!string.Equals(currentStatus, "Available", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            int currentAvail = Convert.ToInt32(_db.LayGiaTri(
                "SELECT COUNT(*) FROM dbo.Rooms WHERE RoomTypeId = @RoomTypeId AND Status = N'Available'",
                new SqlParameter("@RoomTypeId", roomTypeId)) ?? 0);

            int maxBooked = Convert.ToInt32(_db.LayGiaTri(@"
                SELECT ISNULL(MAX(TongDat), 0)
                FROM (
                    SELECT SUM(bd.Quantity) AS TongDat
                    FROM dbo.BookingDetails bd
                    INNER JOIN dbo.Bookings b ON bd.BookingId = b.BookingId
                    WHERE bd.RoomTypeId = @RoomTypeId
                      AND b.Status IN (N'Chờ xác nhận', N'Đã xác nhận', N'Đã nhận phòng')
                      AND b.CheckOutDate > CAST(GETDATE() AS DATE)
                    GROUP BY b.CheckInDate
                ) t",
                new SqlParameter("@RoomTypeId", roomTypeId)) ?? 0);

            return (currentAvail - 1) >= maxBooked;
        }

        protected void gvPhong_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int roomId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out roomId)) return;
            int roomTypeId = Convert.ToInt32(hfRoomTypeId.Value);

            if (e.CommandName == "ToggleStatus")
            {
                if (!CoTheGiamPhongSanSang(roomId, roomTypeId))
                {
                    HienThongBao("Không thể chuyển sang bảo trì vì số phòng sẵn sàng còn lại sẽ nhỏ hơn số phòng đã được đặt.", false);
                    return;
                }
                _db.ThucThiLenh(
                    "UPDATE dbo.Rooms SET Status = CASE WHEN Status = N'Available' THEN N'Maintenance' ELSE N'Available' END WHERE RoomId = @RoomId",
                    new SqlParameter("@RoomId", roomId));
            }
            else if (e.CommandName == "XoaPhong")
            {
                if (!CoTheGiamPhongSanSang(roomId, roomTypeId))
                {
                    HienThongBao("Không thể xóa phòng này vì số phòng sẵn sàng còn lại sẽ nhỏ hơn số phòng đã được đặt.", false);
                    return;
                }
                _db.ThucThiLenh("DELETE FROM dbo.Rooms WHERE RoomId = @RoomId", new SqlParameter("@RoomId", roomId));
            }

            NapDanhSachPhongCon(roomTypeId);
            NapLoaiPhong();
        }

        private void HienThongBao(string msg, bool ok)
        {
            lblThongBao.CssClass = ok ? "alert alert-success" : "alert alert-danger";
            lblThongBao.Text = msg;
            lblThongBao.Visible = true;
        }
    }
}
