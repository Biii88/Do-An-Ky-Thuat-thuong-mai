using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using DatPhongKhachSan.DAL;

namespace DatPhongKhachSan.Admin
{
    public partial class QuanLyNguoiDung : System.Web.UI.Page
    {
        private readonly KetNoiChung _db = new KetNoiChung();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                NapNguoiDung();
                NapDanhGia();
            }
        }

        private void NapNguoiDung()
        {
            DataTable dt = _db.LayDataTable("SELECT UserId, Username, FullName, Email, Phone, Role FROM dbo.Users ORDER BY UserId");
            gvNguoiDung.DataSource = dt;
            gvNguoiDung.DataBind();
        }

        private void NapDanhGia()
        {
            DataTable dt = _db.LayDataTable(@"
                SELECT r.ReviewId, h.HotelName, u.FullName, r.Rating, r.Comment, r.CreatedAt
                FROM dbo.Reviews r
                INNER JOIN dbo.Hotels h ON r.HotelId = h.HotelId
                INNER JOIN dbo.Users u ON r.UserId = u.UserId
                ORDER BY r.CreatedAt DESC");
            gvDanhGia.DataSource = dt;
            gvDanhGia.DataBind();
        }

        protected void gvNguoiDung_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DoiVaiTro")
            {
                int userId;
                if (!int.TryParse(Convert.ToString(e.CommandArgument), out userId)) return;

                if (Session["UserId"] != null && Convert.ToInt32(Session["UserId"]) == userId)
                {
                    lblThongBao.CssClass = "alert alert-danger";
                    lblThongBao.Text = "Không thể tự đổi vai trò của tài khoản đang đăng nhập.";
                    lblThongBao.Visible = true;
                    return;
                }

                _db.ThucThiLenh(
                    @"UPDATE dbo.Users
                      SET Role = CASE
                          WHEN Role = N'Customer' THEN N'Hotel'
                          WHEN Role = N'Hotel' THEN N'Admin'
                          ELSE N'Customer'
                      END
                      WHERE UserId = @UserId",
                    new SqlParameter("@UserId", userId));

                lblThongBao.CssClass = "alert alert-success";
                lblThongBao.Text = "Đã chuyển đổi vai trò người dùng (Customer -> Hotel -> Admin).";
                lblThongBao.Visible = true;
                NapNguoiDung();
            }
        }

        protected void gvDanhGia_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "XoaDanhGia")
            {
                int reviewId;
                if (!int.TryParse(Convert.ToString(e.CommandArgument), out reviewId)) return;

                _db.ThucThiLenh("DELETE FROM dbo.Reviews WHERE ReviewId = @ReviewId", new SqlParameter("@ReviewId", reviewId));
                lblThongBao.CssClass = "alert alert-success";
                lblThongBao.Text = "Đã xóa đánh giá.";
                lblThongBao.Visible = true;
                NapDanhGia();
            }
        }
    }
}
