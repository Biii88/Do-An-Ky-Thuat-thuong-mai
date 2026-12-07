using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using DatPhongKhachSan.DAL;

namespace DatPhongKhachSan
{
    public partial class DanhSachKhachSan : System.Web.UI.Page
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
                NapDiaDiem();

                string diaDiem = Request.QueryString["diadiem"];
                string nhan = Request.QueryString["nhan"];
                string tra = Request.QueryString["tra"];
                string khach = Request.QueryString["khach"];

                if (!string.IsNullOrEmpty(diaDiem) && ddlDiaDiem.Items.FindByValue(diaDiem) != null)
                {
                    ddlDiaDiem.SelectedValue = diaDiem;
                }

                DateTime dNhan, dTra;
                txtNgayNhan.Text = DateTime.TryParse(nhan, out dNhan) ? dNhan.ToString("yyyy-MM-dd") : DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");
                txtNgayTra.Text = DateTime.TryParse(tra, out dTra) ? dTra.ToString("yyyy-MM-dd") : DateTime.Today.AddDays(2).ToString("yyyy-MM-dd");

                int soKhach = 1;
                if (int.TryParse(khach, out soKhach) && soKhach >= 1)
                {
                    txtSoKhach.Text = soKhach.ToString();
                }

                TimKiemKhachSan();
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

        private void TimKiemKhachSan()
        {
            lblLoi.Visible = false;
            DateTime ngayNhan, ngayTra;
            if (!DateTime.TryParse(txtNgayNhan.Text, out ngayNhan) || !DateTime.TryParse(txtNgayTra.Text, out ngayTra))
            {
                lblLoi.Text = "Ngày nhận phòng hoặc trả phòng không hợp lệ.";
                lblLoi.Visible = true;
                return;
            }
            if (ngayNhan.Date < DateTime.Today)
            {
                lblLoi.Text = "Ngày nhận phòng không được nhỏ hơn ngày hiện tại.";
                lblLoi.Visible = true;
                dlKhachSan.DataSource = null;
                dlKhachSan.DataBind();
                lblKetQua.Text = "";
                lblKhongCo.Visible = false;
                return;
            }
            if (ngayTra <= ngayNhan)
            {
                lblLoi.Text = "Ngày trả phòng phải sau ngày nhận phòng.";
                lblLoi.Visible = true;
                dlKhachSan.DataSource = null;
                dlKhachSan.DataBind();
                lblKetQua.Text = "";
                lblKhongCo.Visible = false;
                return;
            }

            int soKhach = 1;
            if (!int.TryParse(txtSoKhach.Text, out soKhach) || soKhach < 1)
            {
                soKhach = 1;
            }

            List<SqlParameter> parameters = new List<SqlParameter>();
            string sql = @"
                SELECT h.HotelId, h.HotelName, h.Address, h.Location, h.Description, h.ThumbnailUrl,
                       (SELECT MIN(rt.PricePerNight) FROM dbo.RoomTypes rt WHERE rt.HotelId = h.HotelId) AS GiaThapNhat,
                       (SELECT AVG(CAST(rv.Rating AS FLOAT)) FROM dbo.Reviews rv WHERE rv.HotelId = h.HotelId) AS DiemTrungBinh,
                       (SELECT COUNT(*) FROM dbo.Reviews rv WHERE rv.HotelId = h.HotelId) AS SoDanhGia
                FROM dbo.Hotels h
                WHERE h.IsVisible = 1
                  AND h.ApprovalStatus = N'Đã duyệt'
                  AND EXISTS (
                      SELECT 1
                      FROM dbo.RoomTypes rt
                      WHERE rt.HotelId = h.HotelId
                        AND rt.Capacity >= @SoKhach
                        AND (
                            (SELECT COUNT(*) FROM dbo.Rooms r WHERE r.RoomTypeId = rt.RoomTypeId AND r.Status = N'Available')
                            -
                            ISNULL((
                                SELECT SUM(bd.Quantity)
                                FROM dbo.BookingDetails bd
                                INNER JOIN dbo.Bookings b ON bd.BookingId = b.BookingId
                                WHERE bd.RoomTypeId = rt.RoomTypeId
                                  AND b.Status IN (N'Chờ xác nhận', N'Đã xác nhận', N'Đã nhận phòng')
                                  AND b.CheckInDate < @CheckOutDate
                                  AND b.CheckOutDate > @CheckInDate
                            ), 0)
                        ) > 0
                  )";

            parameters.Add(new SqlParameter("@SoKhach", soKhach));
            parameters.Add(new SqlParameter("@CheckInDate", ngayNhan.Date));
            parameters.Add(new SqlParameter("@CheckOutDate", ngayTra.Date));

            if (!string.IsNullOrEmpty(ddlDiaDiem.SelectedValue))
            {
                sql += " AND h.Location = @Location";
                parameters.Add(new SqlParameter("@Location", ddlDiaDiem.SelectedValue));
            }

            if (!string.IsNullOrWhiteSpace(txtTuKhoa.Text))
            {
                sql += " AND (h.HotelName LIKE @TuKhoa OR h.Address LIKE @TuKhoa)";
                parameters.Add(new SqlParameter("@TuKhoa", "%" + txtTuKhoa.Text.Trim() + "%"));
            }

            sql += " ORDER BY h.IsFeatured DESC, h.HotelId ASC";

            DataTable dt = _db.LayDataTable(sql, parameters.ToArray());
            dlKhachSan.DataSource = dt;
            dlKhachSan.DataBind();

            lblKetQua.Text = string.Format("Tìm thấy {0} cơ sở lưu trú phù hợp.", dt.Rows.Count);
            lblKhongCo.Visible = dt.Rows.Count == 0;
        }

        protected void btnLoc_Click(object sender, EventArgs e)
        {
            TimKiemKhachSan();
        }

        protected void dlKhachSan_ItemCommand(object source, DataListCommandEventArgs e)
        {
            if (e.CommandName == "XemChiTiet")
            {
                int hotelId;
                if (int.TryParse(Convert.ToString(e.CommandArgument), out hotelId))
                {
                    string url = string.Format(
                        "~/ChiTietKhachSan.aspx?id={0}&nhan={1}&tra={2}&khach={3}",
                        hotelId,
                        Server.UrlEncode(txtNgayNhan.Text),
                        Server.UrlEncode(txtNgayTra.Text),
                        Server.UrlEncode(txtSoKhach.Text));
                    Response.Redirect(url);
                }
            }
        }
    }
}
