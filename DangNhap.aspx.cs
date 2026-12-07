using System;
using System.Data;
using System.Data.SqlClient;
using DatPhongKhachSan.DAL;

namespace DatPhongKhachSan
{
    public partial class DangNhap : System.Web.UI.Page
    {
        private readonly KetNoiChung _db = new KetNoiChung();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] != null)
            {
                DieuHuongTheoVaiTro(Convert.ToString(Session["Role"]));
            }
        }

        private void DieuHuongTheoVaiTro(string role)
        {
            if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect("~/Admin/ThongKe.aspx");
            }
            else if (string.Equals(role, "Hotel", StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect("~/Hotel/QuanLyDatPhong.aspx");
            }
            else
            {
                Response.Redirect("~/Home.aspx");
            }
        }

        protected void btnDangNhap_Click(object sender, EventArgs e)
        {
            string username = txtTenDangNhap.Text.Trim();
            string password = txtMatKhau.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblThongBao.Text = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
                lblThongBao.Visible = true;
                return;
            }

            string hash = BaoMat.BamMatKhau(password);
            DataTable dt = _db.LayDataTable(
                @"SELECT UserId, Username, FullName, Email, Phone, Role
                  FROM dbo.Users
                  WHERE Username = @Username AND PasswordHash = @PasswordHash",
                new SqlParameter("@Username", username),
                new SqlParameter("@PasswordHash", hash));

            if (dt.Rows.Count == 0)
            {
                lblThongBao.Text = "Tên đăng nhập hoặc mật khẩu không chính xác.";
                lblThongBao.Visible = true;
                return;
            }

            DataRow user = dt.Rows[0];
            Session["UserId"] = Convert.ToInt32(user["UserId"]);
            Session["Username"] = Convert.ToString(user["Username"]);
            Session["FullName"] = Convert.ToString(user["FullName"]);
            Session["Email"] = Convert.ToString(user["Email"]);
            Session["Phone"] = Convert.ToString(user["Phone"]);
            Session["Role"] = Convert.ToString(user["Role"]);

            string role = Convert.ToString(user["Role"]);
            string returnUrl = Request.QueryString["ReturnUrl"];
            if (!string.IsNullOrEmpty(returnUrl) && returnUrl.StartsWith("/") && !returnUrl.StartsWith("//"))
            {
                // Không đưa Admin về trang tìm kiếm/đặt phòng của khách
                if (!string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
                {
                    Response.Redirect(returnUrl);
                    return;
                }
            }

            DieuHuongTheoVaiTro(role);
        }
    }
}
