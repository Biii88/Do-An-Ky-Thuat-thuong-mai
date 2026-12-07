using System;
using System.Data;
using System.Web.UI.WebControls;
using DatPhongKhachSan.DAL;

namespace DatPhongKhachSan
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        private readonly KetNoiChung _db = new KetNoiChung();

        protected void Page_Load(object sender, EventArgs e)
        {
            CapNhatTrangThaiDangNhap();

            bool anSidebar = Page is DangNhap || Page is DangKy;
            pnlSidebar.Visible = !anSidebar;
            mainContainer.Attributes["class"] = anSidebar ? "main-container no-sidebar" : "main-container";

            if (!anSidebar)
            {
                NapThongKe();
                if (!Page.IsPostBack)
                {
                    NapDanhSachDiaDiem();
                }
            }
        }

        private void CapNhatTrangThaiDangNhap()
        {
            bool daDangNhap = Session["UserId"] != null;
            lnkDangNhap.Visible = !daDangNhap;
            lnkDangKy.Visible = !daDangNhap;

            lnkDonDatCuaToi.Visible = daDangNhap;
            lnkThongTinCaNhan.Visible = daDangNhap;
            lblXinChao.Visible = daDangNhap;
            btnDangXuat.Visible = daDangNhap;

            if (daDangNhap)
            {
                lblXinChao.Text = "Xin chào, " + Server.HtmlEncode(Convert.ToString(Session["FullName"]));
                if (BaoMat.LaAdmin(Session))
                {
                    lnkDonDatCuaToi.Visible = false;
                    lnkQuanTri.Visible = true;
                    lnkQuanTri.Text = "Quản trị hệ thống";
                    lnkQuanTri.NavigateUrl = "~/Admin/ThongKe.aspx";
                }
                else if (BaoMat.LaKhachSan(Session))
                {
                    lnkDonDatCuaToi.Visible = false;
                    lnkQuanTri.Visible = true;
                    lnkQuanTri.Text = "Quản lý khách sạn";
                    lnkQuanTri.NavigateUrl = "~/Hotel/QuanLyDatPhong.aspx";
                }
                else
                {
                    lnkQuanTri.Visible = false;
                }
            }
            else
            {
                lnkQuanTri.Visible = false;
            }
        }

        private void NapDanhSachDiaDiem()
        {
            string sql = @"
                SELECT Location, COUNT(*) AS SoLuong
                FROM dbo.Hotels
                WHERE IsVisible = 1 AND ApprovalStatus = N'Đã duyệt'
                GROUP BY Location
                ORDER BY Location";
            DataTable dt = _db.LayDataTable(sql);
            rptDiaDiem.DataSource = dt;
            rptDiaDiem.DataBind();
        }

        private void NapThongKe()
        {
            object tongKs = _db.LayGiaTri("SELECT COUNT(*) FROM dbo.Hotels WHERE IsVisible = 1 AND ApprovalStatus = N'Đã duyệt'");
            object tongPhong = _db.LayGiaTri("SELECT COUNT(*) FROM dbo.Rooms r INNER JOIN dbo.RoomTypes rt ON r.RoomTypeId = rt.RoomTypeId INNER JOIN dbo.Hotels h ON rt.HotelId = h.HotelId WHERE h.IsVisible = 1 AND h.ApprovalStatus = N'Đã duyệt' AND r.Status = N'Available'");
            object donCho = _db.LayGiaTri("SELECT COUNT(*) FROM dbo.Bookings WHERE Status = N'Chờ xác nhận'");

            lblTongKhachSan.Text = Convert.ToString(tongKs ?? 0);
            lblTongPhong.Text = Convert.ToString(tongPhong ?? 0);
            lblDonCho.Text = Convert.ToString(donCho ?? 0);
        }

        protected void rptDiaDiem_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ChonDiaDiem")
            {
                string diaDiem = Convert.ToString(e.CommandArgument);
                Response.Redirect("~/DanhSachKhachSan.aspx?diadiem=" + Server.UrlEncode(diaDiem));
            }
        }

        protected void lnkTatCaDiaDiem_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/DanhSachKhachSan.aspx");
        }

        protected void btnDangXuat_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Home.aspx");
        }
    }
}
