using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using DatPhongKhachSan.DAL;

namespace DatPhongKhachSan.Admin
{
    public partial class QuanLyKhachSan : System.Web.UI.Page
    {
        private readonly KetNoiChung _db = new KetNoiChung();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                NapDanhSachKhachSan();
            }
        }

        private void NapDanhSachKhachSan()
        {
            string sql = @"
                SELECT h.HotelId, h.HotelName, h.Location, h.Address, h.ContactPhone,
                       h.ApprovalStatus, h.IsVisible, h.IsFeatured,
                       ISNULL(u.FullName + N' (' + u.Username + N')', N'Hệ thống') AS ChuSoHuu
                FROM dbo.Hotels h
                LEFT JOIN dbo.Users u ON h.OwnerUserId = u.UserId";

            if (!string.IsNullOrEmpty(ddlLocTrangThai.SelectedValue))
            {
                sql += " WHERE h.ApprovalStatus = @Status ORDER BY h.HotelId DESC";
                gvKhachSan.DataSource = _db.LayDataTable(sql, new SqlParameter("@Status", ddlLocTrangThai.SelectedValue));
            }
            else
            {
                sql += " ORDER BY CASE WHEN h.ApprovalStatus = N'Chờ duyệt' THEN 0 ELSE 1 END, h.HotelId DESC";
                gvKhachSan.DataSource = _db.LayDataTable(sql);
            }
            gvKhachSan.DataBind();
        }

        protected void ddlLocTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            NapDanhSachKhachSan();
        }

        protected void gvKhachSan_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int hotelId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out hotelId)) return;

            if (e.CommandName == "Duyet")
            {
                _db.ThucThiLenh(
                    "UPDATE dbo.Hotels SET ApprovalStatus = N'Đã duyệt', IsVisible = 1 WHERE HotelId = @HotelId",
                    new SqlParameter("@HotelId", hotelId));
                HienThongBao("Đã xác nhận duyệt cơ sở #" + hotelId + " hoạt động trên hệ thống.", true);
            }
            else if (e.CommandName == "HuyDangKy")
            {
                _db.ThucThiLenh(
                    "UPDATE dbo.Hotels SET ApprovalStatus = N'Đã hủy', IsVisible = 0, IsFeatured = 0 WHERE HotelId = @HotelId",
                    new SqlParameter("@HotelId", hotelId));
                HienThongBao("Đã hủy đăng ký cơ sở #" + hotelId + " khỏi hệ thống.", true);
            }
            else if (e.CommandName == "ToggleNoiBat")
            {
                _db.ThucThiLenh(
                    "UPDATE dbo.Hotels SET IsFeatured = CASE WHEN IsFeatured = 1 THEN 0 ELSE 1 END WHERE HotelId = @HotelId AND ApprovalStatus = N'Đã duyệt'",
                    new SqlParameter("@HotelId", hotelId));
                HienThongBao("Đã cập nhật trạng thái nổi bật cho cơ sở #" + hotelId + ".", true);
            }

            NapDanhSachKhachSan();
        }

        private void HienThongBao(string msg, bool ok)
        {
            lblThongBao.CssClass = ok ? "alert alert-success" : "alert alert-danger";
            lblThongBao.Text = msg;
            lblThongBao.Visible = true;
        }
    }
}
