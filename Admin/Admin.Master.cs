using System;
using DatPhongKhachSan.DAL;

namespace DatPhongKhachSan.Admin
{
    public partial class AdminMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!BaoMat.LaAdmin(Session))
            {
                Response.Redirect("~/DangNhap.aspx?ReturnUrl=" + Server.UrlEncode(Request.RawUrl));
                return;
            }
            lblAdminName.Text = Server.HtmlEncode(Convert.ToString(Session["FullName"]));
        }

        protected void btnDangXuat_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Home.aspx");
        }
    }
}
