using System;
using System.Data;
using System.Data.SqlClient;
using DatPhongKhachSan.DAL;

namespace DatPhongKhachSan
{
    public partial class ThongTinCaNhan : System.Web.UI.Page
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
                int userId = Convert.ToInt32(Session["UserId"]);
                DataTable dt = _db.LayDataTable(
                    "SELECT Username, FullName, Email, Phone FROM dbo.Users WHERE UserId = @UserId",
                    new SqlParameter("@UserId", userId));
                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    txtTenDangNhap.Text = Convert.ToString(r["Username"]);
                    txtHoTen.Text = Convert.ToString(r["FullName"]);
                    txtEmail.Text = Convert.ToString(r["Email"]);
                    txtSoDienThoai.Text = Convert.ToString(r["Phone"]);
                }
            }
        }

        protected void btnCapNhat_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text.Trim();
            string email = txtEmail.Text.Trim();
            string sdt = txtSoDienThoai.Text.Trim();

            if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(sdt))
            {
                lblThongBao.CssClass = "alert alert-danger";
                lblThongBao.Text = "Vui lòng nhập đầy đủ họ tên, email và số điện thoại.";
                lblThongBao.Visible = true;
                return;
            }

            int userId = Convert.ToInt32(Session["UserId"]);
            _db.ThucThiLenh(
                "UPDATE dbo.Users SET FullName = @FullName, Email = @Email, Phone = @Phone WHERE UserId = @UserId",
                new SqlParameter("@FullName", hoTen),
                new SqlParameter("@Email", email),
                new SqlParameter("@Phone", sdt),
                new SqlParameter("@UserId", userId));

            Session["FullName"] = hoTen;
            Session["Email"] = email;
            Session["Phone"] = sdt;

            lblThongBao.CssClass = "alert alert-success";
            lblThongBao.Text = "Cập nhật thông tin liên hệ thành công.";
            lblThongBao.Visible = true;
        }
    }
}
