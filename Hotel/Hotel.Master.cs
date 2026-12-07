using System;
using DatPhongKhachSan.DAL;

namespace DatPhongKhachSan.Hotel
{
    public partial class HotelMaster : System.Web.UI.MasterPage
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            if (!BaoMat.LaKhachSan(Session))
            {
                Response.Redirect("~/DangNhap.aspx?ReturnUrl=" + Server.UrlEncode(Request.RawUrl), true);
                return;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!BaoMat.LaKhachSan(Session))
            {
                Response.Redirect("~/DangNhap.aspx?ReturnUrl=" + Server.UrlEncode(Request.RawUrl), true);
                return;
            }
            lblHotelOwnerName.Text = Server.HtmlEncode(Convert.ToString(Session["FullName"]));
        }

        protected void btnDangXuat_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/DangNhap.aspx");
        }
    }
}
