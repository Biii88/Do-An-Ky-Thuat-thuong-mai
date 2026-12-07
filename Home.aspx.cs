using System;
using System.Data;
using System.Web.UI.WebControls;
using DatPhongKhachSan.DAL;

namespace DatPhongKhachSan
{
    public partial class Home : System.Web.UI.Page
    {
        private readonly KetNoiChung _db = new KetNoiChung();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (BaoMat.LaAdmin(Session))
            {
                Response.Redirect("~/Admin/ThongKe.aspx", true);
                return;
            }

            if (!Page.IsPostBack)
            {
                txtNgayNhan.Text = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");
                txtNgayTra.Text = DateTime.Today.AddDays(2).ToString("yyyy-MM-dd");
                NapDiaDiem();
                NapKhachSanNoiBat();
            }
        }

        private void NapDiaDiem()
        {
            DataTable dt = _db.LayDataTable("SELECT DISTINCT Location FROM dbo.Hotels WHERE IsVisible = 1 AND ApprovalStatus = N'Đã duyệt' ORDER BY Location");
            ddlDiaDiem.DataSource = dt;
            ddlDiaDiem.DataTextField = "Location";
            ddlDiaDiem.DataValueField = "Location";
            ddlDiaDiem.DataBind();
            ddlDiaDiem.Items.Insert(0, new ListItem("-- Tất cả địa điểm --", ""));
        }

        private void NapKhachSanNoiBat()
        {
            string sql = @"
                SELECT h.HotelId, h.HotelName, h.Address, h.Location, h.ThumbnailUrl,
                       (SELECT MIN(rt.PricePerNight) FROM dbo.RoomTypes rt WHERE rt.HotelId = h.HotelId) AS GiaThapNhat
                FROM dbo.Hotels h
                WHERE h.IsVisible = 1 AND h.ApprovalStatus = N'Đã duyệt' AND h.IsFeatured = 1
                ORDER BY h.HotelId";
            DataTable dt = _db.LayDataTable(sql);
            dlKhachSanNoiBat.DataSource = dt;
            dlKhachSanNoiBat.DataBind();
        }

        protected void btnTimKiem_Click(object sender, EventArgs e)
        {
            lblThongBaoTim.Visible = false;
            DateTime ngayNhan, ngayTra;
            if (!DateTime.TryParse(txtNgayNhan.Text, out ngayNhan) || !DateTime.TryParse(txtNgayTra.Text, out ngayTra))
            {
                lblThongBaoTim.Text = "Vui lòng chọn ngày nhận và ngày trả phòng hợp lệ.";
                lblThongBaoTim.Visible = true;
                return;
            }
            if (ngayNhan.Date < DateTime.Today)
            {
                lblThongBaoTim.Text = "Ngày nhận phòng không được nhỏ hơn ngày hiện tại.";
                lblThongBaoTim.Visible = true;
                return;
            }
            if (ngayTra <= ngayNhan)
            {
                lblThongBaoTim.Text = "Ngày trả phòng phải sau ngày nhận phòng.";
                lblThongBaoTim.Visible = true;
                return;
            }

            int soKhach = 1;
            int.TryParse(txtSoKhach.Text, out soKhach);
            if (soKhach < 1) soKhach = 1;

            string url = string.Format(
                "~/DanhSachKhachSan.aspx?diadiem={0}&nhan={1}&tra={2}&khach={3}",
                Server.UrlEncode(ddlDiaDiem.SelectedValue),
                Server.UrlEncode(ngayNhan.ToString("yyyy-MM-dd")),
                Server.UrlEncode(ngayTra.ToString("yyyy-MM-dd")),
                soKhach);
            Response.Redirect(url);
        }

        protected void dlKhachSanNoiBat_ItemCommand(object source, DataListCommandEventArgs e)
        {
            if (e.CommandName == "XemChiTiet")
            {
                int hotelId;
                if (int.TryParse(Convert.ToString(e.CommandArgument), out hotelId))
                {
                    Response.Redirect("~/ChiTietKhachSan.aspx?id=" + hotelId);
                }
            }
        }
    }
}
