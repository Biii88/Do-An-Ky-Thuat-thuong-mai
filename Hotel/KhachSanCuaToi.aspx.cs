using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using DatPhongKhachSan.DAL;

namespace DatPhongKhachSan.Hotel
{
    public partial class KhachSanCuaToi : System.Web.UI.Page
    {
        private readonly KetNoiChung _db = new KetNoiChung();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                NapDanhSachKhachSan();
                NapDanhMucTienNghi();
            }
        }

        private void NapDanhSachKhachSan()
        {
            int ownerUserId = Convert.ToInt32(Session["UserId"]);
            DataTable dt = _db.LayDataTable(
                "SELECT * FROM dbo.Hotels WHERE OwnerUserId = @OwnerUserId ORDER BY HotelId DESC",
                new SqlParameter("@OwnerUserId", ownerUserId));
            gvKhachSan.DataSource = dt;
            gvKhachSan.DataBind();
        }

        private void NapDanhMucTienNghi()
        {
            DataTable dt = _db.LayDataTable("SELECT AmenityId, AmenityName FROM dbo.Amenities ORDER BY AmenityName");
            cblTienNghi.DataSource = dt;
            cblTienNghi.DataTextField = "AmenityName";
            cblTienNghi.DataValueField = "AmenityId";
            cblTienNghi.DataBind();
        }

        protected void btnLuuKhachSan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenKhachSan.Text) ||
                string.IsNullOrWhiteSpace(txtDiaDiem.Text) ||
                string.IsNullOrWhiteSpace(txtDiaChi.Text) ||
                string.IsNullOrWhiteSpace(txtDienThoai.Text))
            {
                HienThongBao("Vui lòng nhập đầy đủ Tên, Địa điểm, Địa chỉ và Điện thoại.", false);
                return;
            }

            int ownerUserId = Convert.ToInt32(Session["UserId"]);
            int hotelId = Convert.ToInt32(hfHotelId.Value);
            string thumb = string.IsNullOrWhiteSpace(txtAnhDaiDien.Text) ? "Images/hotel-dalat.png" : txtAnhDaiDien.Text.Trim();

            if (hotelId == 0)
            {
                _db.ThucThiLenh(
                    @"INSERT INTO dbo.Hotels (HotelName, Location, Address, ContactPhone, ContactEmail, ThumbnailUrl, Description, IsVisible, IsFeatured, OwnerUserId, ApprovalStatus)
                      VALUES (@HotelName, @Location, @Address, @ContactPhone, @ContactEmail, @ThumbnailUrl, @Description, @IsVisible, 0, @OwnerUserId, N'Chờ duyệt')",
                    new SqlParameter("@HotelName", txtTenKhachSan.Text.Trim()),
                    new SqlParameter("@Location", txtDiaDiem.Text.Trim()),
                    new SqlParameter("@Address", txtDiaChi.Text.Trim()),
                    new SqlParameter("@ContactPhone", txtDienThoai.Text.Trim()),
                    new SqlParameter("@ContactEmail", txtEmail.Text.Trim()),
                    new SqlParameter("@ThumbnailUrl", thumb),
                    new SqlParameter("@Description", txtMoTa.Text.Trim()),
                    new SqlParameter("@IsVisible", chkHienThi.Checked),
                    new SqlParameter("@OwnerUserId", ownerUserId));
                HienThongBao("Đã gửi đăng ký cơ sở mới! Cơ sở sẽ hiển thị sau khi Quản trị viên phê duyệt.", true);
            }
            else
            {
                int rows = _db.ThucThiLenh(
                    @"UPDATE dbo.Hotels
                      SET HotelName = @HotelName, Location = @Location, Address = @Address,
                          ContactPhone = @ContactPhone, ContactEmail = @ContactEmail,
                          ThumbnailUrl = @ThumbnailUrl, Description = @Description,
                          IsVisible = @IsVisible
                      WHERE HotelId = @HotelId AND OwnerUserId = @OwnerUserId",
                    new SqlParameter("@HotelName", txtTenKhachSan.Text.Trim()),
                    new SqlParameter("@Location", txtDiaDiem.Text.Trim()),
                    new SqlParameter("@Address", txtDiaChi.Text.Trim()),
                    new SqlParameter("@ContactPhone", txtDienThoai.Text.Trim()),
                    new SqlParameter("@ContactEmail", txtEmail.Text.Trim()),
                    new SqlParameter("@ThumbnailUrl", thumb),
                    new SqlParameter("@Description", txtMoTa.Text.Trim()),
                    new SqlParameter("@IsVisible", chkHienThi.Checked),
                    new SqlParameter("@HotelId", hotelId),
                    new SqlParameter("@OwnerUserId", ownerUserId));
                if (rows > 0)
                    HienThongBao("Đã cập nhật thông tin cơ sở lưu trú.", true);
                else
                    HienThongBao("Bạn không có quyền sửa cơ sở này.", false);
            }

            NapDanhSachKhachSan();
        }

        protected void btnLamMoi_Click(object sender, EventArgs e)
        {
            hfHotelId.Value = "0";
            lblTieuDeForm.Text = "Đăng ký cơ sở lưu trú mới (Chờ Admin duyệt)";
            txtTenKhachSan.Text = "";
            txtDiaDiem.Text = "";
            txtDiaChi.Text = "";
            txtDienThoai.Text = "";
            txtEmail.Text = "";
            txtAnhDaiDien.Text = "Images/hotel-dalat.png";
            txtMoTa.Text = "";
            chkHienThi.Checked = true;
            pnlTienNghiHinhAnh.Visible = false;
            lblThongBao.Visible = false;
        }

        protected void gvKhachSan_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int hotelId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out hotelId)) return;
            int ownerUserId = Convert.ToInt32(Session["UserId"]);

            if (e.CommandName == "Sua")
            {
                DataTable dt = _db.LayDataTable(
                    "SELECT * FROM dbo.Hotels WHERE HotelId = @HotelId AND OwnerUserId = @OwnerUserId",
                    new SqlParameter("@HotelId", hotelId),
                    new SqlParameter("@OwnerUserId", ownerUserId));
                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    hfHotelId.Value = hotelId.ToString();
                    lblTieuDeForm.Text = "Chỉnh sửa cơ sở #" + hotelId;
                    txtTenKhachSan.Text = Convert.ToString(r["HotelName"]);
                    txtDiaDiem.Text = Convert.ToString(r["Location"]);
                    txtDiaChi.Text = Convert.ToString(r["Address"]);
                    txtDienThoai.Text = Convert.ToString(r["ContactPhone"]);
                    txtEmail.Text = Convert.ToString(r["ContactEmail"]);
                    txtAnhDaiDien.Text = Convert.ToString(r["ThumbnailUrl"]);
                    txtMoTa.Text = Convert.ToString(r["Description"]);
                    chkHienThi.Checked = Convert.ToBoolean(r["IsVisible"]);

                    lblTenDangChon.Text = Server.HtmlEncode(Convert.ToString(r["HotelName"]));
                    pnlTienNghiHinhAnh.Visible = true;
                    NapTienNghiCuaKhachSan(hotelId);
                    NapHinhAnhCuaKhachSan(hotelId);
                }
            }
            else if (e.CommandName == "ToggleHienThi")
            {
                _db.ThucThiLenh(
                    "UPDATE dbo.Hotels SET IsVisible = CASE WHEN IsVisible = 1 THEN 0 ELSE 1 END WHERE HotelId = @HotelId AND OwnerUserId = @OwnerUserId",
                    new SqlParameter("@HotelId", hotelId),
                    new SqlParameter("@OwnerUserId", ownerUserId));
                NapDanhSachKhachSan();
            }
        }

        private void NapTienNghiCuaKhachSan(int hotelId)
        {
            DataTable dt = _db.LayDataTable(
                "SELECT AmenityId FROM dbo.HotelAmenities WHERE HotelId = @HotelId",
                new SqlParameter("@HotelId", hotelId));
            foreach (ListItem item in cblTienNghi.Items)
            {
                item.Selected = false;
                foreach (DataRow r in dt.Rows)
                {
                    if (Convert.ToString(r["AmenityId"]) == item.Value)
                    {
                        item.Selected = true;
                        break;
                    }
                }
            }
        }

        private void NapHinhAnhCuaKhachSan(int hotelId)
        {
            DataTable dt = _db.LayDataTable(
                "SELECT ImageId, ImageUrl, Caption FROM dbo.HotelImages WHERE HotelId = @HotelId ORDER BY SortOrder, ImageId",
                new SqlParameter("@HotelId", hotelId));
            gvHinhAnh.DataSource = dt;
            gvHinhAnh.DataBind();
        }

        protected void btnLuuTienNghi_Click(object sender, EventArgs e)
        {
            int hotelId = Convert.ToInt32(hfHotelId.Value);
            int ownerUserId = Convert.ToInt32(Session["UserId"]);
            if (hotelId <= 0) return;

            object ok = _db.LayGiaTri(
                "SELECT COUNT(*) FROM dbo.Hotels WHERE HotelId = @HotelId AND OwnerUserId = @OwnerUserId",
                new SqlParameter("@HotelId", hotelId),
                new SqlParameter("@OwnerUserId", ownerUserId));
            if (Convert.ToInt32(ok ?? 0) == 0) return;

            _db.ThucThiLenh("DELETE FROM dbo.HotelAmenities WHERE HotelId = @HotelId", new SqlParameter("@HotelId", hotelId));
            foreach (ListItem item in cblTienNghi.Items)
            {
                if (item.Selected)
                {
                    _db.ThucThiLenh(
                        "INSERT INTO dbo.HotelAmenities (HotelId, AmenityId) VALUES (@HotelId, @AmenityId)",
                        new SqlParameter("@HotelId", hotelId),
                        new SqlParameter("@AmenityId", Convert.ToInt32(item.Value)));
                }
            }
            HienThongBao("Đã cập nhật danh sách tiện nghi.", true);
        }

        protected void btnThemHinh_Click(object sender, EventArgs e)
        {
            int hotelId = Convert.ToInt32(hfHotelId.Value);
            int ownerUserId = Convert.ToInt32(Session["UserId"]);
            if (hotelId <= 0 || string.IsNullOrWhiteSpace(txtHinhUrl.Text)) return;

            object ok = _db.LayGiaTri(
                "SELECT COUNT(*) FROM dbo.Hotels WHERE HotelId = @HotelId AND OwnerUserId = @OwnerUserId",
                new SqlParameter("@HotelId", hotelId),
                new SqlParameter("@OwnerUserId", ownerUserId));
            if (Convert.ToInt32(ok ?? 0) == 0) return;

            _db.ThucThiLenh(
                "INSERT INTO dbo.HotelImages (HotelId, ImageUrl, Caption) VALUES (@HotelId, @ImageUrl, @Caption)",
                new SqlParameter("@HotelId", hotelId),
                new SqlParameter("@ImageUrl", txtHinhUrl.Text.Trim()),
                new SqlParameter("@Caption", txtHinhMoTa.Text.Trim()));

            txtHinhUrl.Text = "";
            txtHinhMoTa.Text = "";
            NapHinhAnhCuaKhachSan(hotelId);
        }

        protected void gvHinhAnh_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "XoaHinh")
            {
                int imageId;
                int hotelId = Convert.ToInt32(hfHotelId.Value);
                if (int.TryParse(Convert.ToString(e.CommandArgument), out imageId))
                {
                    _db.ThucThiLenh(
                        "DELETE FROM dbo.HotelImages WHERE ImageId = @ImageId AND HotelId = @HotelId",
                        new SqlParameter("@ImageId", imageId),
                        new SqlParameter("@HotelId", hotelId));
                    NapHinhAnhCuaKhachSan(hotelId);
                }
            }
        }

        private void HienThongBao(string msg, bool ok)
        {
            lblThongBao.CssClass = ok ? "alert alert-success" : "alert alert-danger";
            lblThongBao.Text = msg;
            lblThongBao.Visible = true;
        }
    }
}
