using System;
using DatPhongKhachSan.DAL;

namespace DatPhongKhachSan.Admin
{
    public partial class AdminMaster : System.Web.UI.MasterPage
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            if (!BaoMat.LaAdmin(Session))
            {
                Response.Redirect("~/DangNhap.aspx?ReturnUrl=" + Server.UrlEncode(Request.RawUrl), true);
                return;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!BaoMat.LaAdmin(Session))
            {
                Response.Redirect("~/DangNhap.aspx?ReturnUrl=" + Server.UrlEncode(Request.RawUrl), true);
                return;
            }
            lblAdminName.Text = Server.HtmlEncode(Convert.ToString(Session["FullName"]));
        }

        protected void btnDangXuat_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/DangNhap.aspx");
        }
    }
}
