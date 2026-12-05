using System;
using System.Data.SqlClient;
using DatPhongKhachSan.DAL;

namespace DatPhongKhachSan
{
    public partial class DangKy : System.Web.UI.Page
    {
        private readonly KetNoiChung _db = new KetNoiChung();

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnDangKy_Click(object sender, EventArgs e)
        {
            string username = txtTenDangNhap.Text.Trim();
            string fullName = txtHoTen.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtSoDienThoai.Text.Trim();
            string pass = txtMatKhau.Text;
            string confirm = txtXacNhanMatKhau.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(fullName) ||
                string.IsNullOrEmpty(email) || string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(pass))
            {
                HienThongBao("Vui lòng nhập đầy đủ tất cả thông tin bắt buộc.", false);
                return;
            }
            if (pass.Length < 6)
            {
                HienThongBao("Mật khẩu phải có ít nhất 6 ký tự.", false);
                return;
            }
            if (pass != confirm)
            {
                HienThongBao("Mật khẩu xác nhận không khớp.", false);
                return;
            }

            object exists = _db.LayGiaTri(
                "SELECT COUNT(*) FROM dbo.Users WHERE Username = @Username",
                new SqlParameter("@Username", username));

            if (Convert.ToInt32(exists ?? 0) > 0)
            {
                HienThongBao("Tên đăng nhập đã tồn tại, vui lòng chọn tên khác.", false);
                return;
            }

            string hash = BaoMat.BamMatKhau(pass);
            _db.ThucThiLenh(
                @"INSERT INTO dbo.Users (Username, FullName, Email, Phone, PasswordHash, Role)
                  VALUES (@Username, @FullName, @Email, @Phone, @PasswordHash, N'Customer')",
                new SqlParameter("@Username", username),
                new SqlParameter("@FullName", fullName),
                new SqlParameter("@Email", email),
                new SqlParameter("@Phone", phone),
                new SqlParameter("@PasswordHash", hash));

            HienThongBao("Đăng ký thành công! Bạn có thể đăng nhập ngay bây giờ.", true);
            txtTenDangNhap.Text = "";
            txtHoTen.Text = "";
            txtEmail.Text = "";
            txtSoDienThoai.Text = "";
        }

        private void HienThongBao(string msg, bool thanhCong)
        {
            lblThongBao.CssClass = thanhCong ? "alert alert-success" : "alert alert-danger";
            lblThongBao.Text = msg;
            lblThongBao.Visible = true;
        }
    }
}
