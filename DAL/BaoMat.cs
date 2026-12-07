using System;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace DatPhongKhachSan.DAL
{
    /// <summary>
    /// Tiện ích bảo mật: băm mật khẩu SHA-256 và kiểm tra phiên đăng nhập.
    /// </summary>
    public static class BaoMat
    {
        public static string BamMatKhau(string matKhau)
        {
            if (string.IsNullOrEmpty(matKhau))
            {
                return string.Empty;
            }
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(matKhau));
                StringBuilder sb = new StringBuilder(bytes.Length * 2);
                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        public static bool DaDangNhap(HttpSessionStateBase session)
        {
            return session != null && session["UserId"] != null;
        }

        public static bool LaAdmin(System.Web.SessionState.HttpSessionState session)
        {
            return session != null
                && session["UserId"] != null
                && string.Equals(Convert.ToString(session["Role"]), "Admin", StringComparison.OrdinalIgnoreCase);
        }

        public static bool LaKhachSan(System.Web.SessionState.HttpSessionState session)
        {
            return session != null
                && session["UserId"] != null
                && string.Equals(Convert.ToString(session["Role"]), "Hotel", StringComparison.OrdinalIgnoreCase);
        }

        public static string HienThiTrangThaiDuyetBadge(string approvalStatus)
        {
            switch (approvalStatus)
            {
                case "Đã duyệt":
                    return "badge-success";
                case "Chờ duyệt":
                    return "badge-warning";
                case "Đã hủy":
                    return "badge-danger";
                default:
                    return "badge-secondary";
            }
        }

        public static string HienThiTrangThaiBadge(string status)
        {
            switch (status)
            {
                case "Chờ xác nhận":
                    return "badge-warning";
                case "Đã xác nhận":
                    return "badge-info";
                case "Đã nhận phòng":
                    return "badge-primary";
                case "Đã trả phòng":
                    return "badge-success";
                case "Từ chối":
                case "Đã hủy":
                    return "badge-danger";
                default:
                    return "badge-secondary";
            }
        }
    }
}
