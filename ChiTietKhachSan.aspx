<%@ Page Title="Chi tiết khách sạn" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ChiTietKhachSan.aspx.cs" Inherits="DatPhongKhachSan.ChiTietKhachSan" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Chi tiết cơ sở lưu trú
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Label ID="lblLoi" runat="server" CssClass="alert alert-danger" Visible="false" style="display:block;" />

    <asp:Panel ID="pnlNoiDung" runat="server">
        <div class="card">
            <h1 class="page-title"><asp:Label ID="lblTenKhachSan" runat="server" /></h1>
            <div class="hotel-meta">
                Khu vực: <strong><asp:Label ID="lblDiaDiem" runat="server" /></strong> &bull;
                Địa chỉ: <asp:Label ID="lblDiaChi" runat="server" /> &bull;
                Điện thoại: <asp:Label ID="lblDienThoai" runat="server" />
                <asp:Label ID="lblEmail" runat="server" />
            </div>
            <p><asp:Label ID="lblMoTa" runat="server" /></p>

            <h3 class="section-title" style="margin-top:16px;">Tiện nghi nổi bật</h3>
            <div>
                <asp:Repeater ID="rptTienNghi" runat="server">
                    <ItemTemplate>
                        <span class="amenity-chip"><%# Eval("AmenityName") %></span>
                    </ItemTemplate>
                </asp:Repeater>
            </div>

            <h3 class="section-title" style="margin-top:18px;">Hình ảnh cơ sở</h3>
            <div style="display:flex; gap:12px; flex-wrap:wrap;">
                <asp:Repeater ID="rptHinhAnh" runat="server">
                    <ItemTemplate>
                        <div style="width:220px;">
                            <asp:Image ID="imgGallery" runat="server"
                                ImageUrl='<%# "~/" + Eval("ImageUrl") %>'
                                AlternateText='<%# Eval("Caption") %>'
                                style="width:100%; height:140px; object-fit:cover; border-radius:8px; border:1px solid #e2e8f0;" />
                            <div style="font-size:12px; color:#64748b; margin-top:4px;"><%# Eval("Caption") %></div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>

        <div class="card">
            <h2 class="section-title">Danh sách loại phòng &amp; Tình trạng phòng trống</h2>
            <div class="search-grid" style="margin-bottom:16px;">
                <div class="form-group">
                    <label for="txtNgayNhan">Ngày nhận phòng</label>
                    <asp:TextBox ID="txtNgayNhan" runat="server" CssClass="form-control" TextMode="Date" />
                </div>
                <div class="form-group">
                    <label for="txtNgayTra">Ngày trả phòng</label>
                    <asp:TextBox ID="txtNgayTra" runat="server" CssClass="form-control" TextMode="Date" />
                </div>
                <div class="form-group">
                    <asp:Button ID="btnKiemTraPhong" runat="server" Text="Kiểm tra phòng trống" CssClass="btn btn-secondary" OnClick="btnKiemTraPhong_Click" />
                </div>
            </div>

            <asp:Label ID="lblThongBaoNgay" runat="server" CssClass="alert alert-danger" Visible="false" style="display:block;" />

            <asp:DataList ID="dlLoaiPhong" runat="server" RepeatColumns="2" RepeatDirection="Horizontal"
                CssClass="datalist-grid" OnItemCommand="dlLoaiPhong_ItemCommand">
                <ItemStyle VerticalAlign="Top" Width="50%" />
                <ItemTemplate>
                    <div class="hotel-card">
                        <asp:Image ID="imgRoom" runat="server" CssClass="hotel-thumb"
                            ImageUrl='<%# "~/" + Eval("ImageUrl") %>'
                            AlternateText='<%# Eval("RoomTypeName") %>' />
                        <div class="hotel-body">
                            <div>
                                <h3 class="hotel-title"><%# Eval("RoomTypeName") %></h3>
                                <div class="hotel-meta">
                                    Sức chứa tối đa: <strong><%# Eval("Capacity") %> khách</strong><br />
                                    Còn trống: <strong><%# Eval("SoPhongTrong") %> phòng</strong>
                                </div>
                                <p style="font-size:13px; color:#475569; margin:0 0 8px 0;"><%# Eval("Description") %></p>
                            </div>
                            <div>
                                <div class="price-tag"><%# string.Format("{0:N0} VNĐ/đêm", Eval("PricePerNight")) %></div>
                                <asp:LinkButton ID="lnkDatPhong" runat="server"
                                    CssClass='<%# Convert.ToInt32(Eval("SoPhongTrong")) > 0 ? "btn btn-success btn-sm" : "btn btn-secondary btn-sm" %>'
                                    CommandName="DatPhong"
                                    CommandArgument='<%# Eval("RoomTypeId") %>'
                                    Enabled='<%# Convert.ToInt32(Eval("SoPhongTrong")) > 0 %>'>
                                    <%# Convert.ToInt32(Eval("SoPhongTrong")) > 0 ? "Đặt phòng này" : "Hết phòng" %>
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:DataList>
        </div>

        <div class="card">
            <h2 class="section-title">Đánh giá từ khách hàng</h2>

            <asp:Panel ID="pnlGuiDanhGia" runat="server" Visible="false" style="margin-bottom:18px; padding:14px; background:#f8fafc; border-radius:8px; border:1px solid #e2e8f0;">
                <h3 style="margin:0 0 10px 0; font-size:16px;">Gửi đánh giá của bạn</h3>
                <asp:Label ID="lblThongBaoDanhGia" runat="server" Visible="false" style="display:block;" />
                <div class="form-group" style="max-width:200px;">
                    <label for="ddlSoSao">Số sao</label>
                    <asp:DropDownList ID="ddlSoSao" runat="server" CssClass="form-control">
                        <asp:ListItem Value="5" Text="5 sao - Tuyệt vời" Selected="True" />
                        <asp:ListItem Value="4" Text="4 sao - Rất tốt" />
                        <asp:ListItem Value="3" Text="3 sao - Bình thường" />
                        <asp:ListItem Value="2" Text="2 sao - Chưa hài lòng" />
                        <asp:ListItem Value="1" Text="1 sao - Kém" />
                    </asp:DropDownList>
                </div>
                <div class="form-group">
                    <label for="txtNoiDungDanhGia">Nhận xét</label>
                    <asp:TextBox ID="txtNoiDungDanhGia" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" placeholder="Chia sẻ trải nghiệm lưu trú của bạn..." />
                </div>
                <asp:Button ID="btnGuiDanhGia" runat="server" Text="Gửi đánh giá" CssClass="btn btn-primary btn-sm" OnClick="btnGuiDanhGia_Click" />
            </asp:Panel>

            <asp:Repeater ID="rptDanhGia" runat="server">
                <ItemTemplate>
                    <div style="border-bottom:1px solid #e2e8f0; padding:10px 0;">
                        <strong><%# Server.HtmlEncode(Convert.ToString(Eval("FullName"))) %></strong>
                        <span class="badge badge-warning" style="margin-left:8px;"><%# Eval("Rating") %> / 5 ★</span>
                        <span style="font-size:12px; color:#64748b; margin-left:8px;"><%# string.Format("{0:dd/MM/yyyy}", Eval("CreatedAt")) %></span>
                        <p style="margin:6px 0 0 0; font-size:14px;"><%# Server.HtmlEncode(Convert.ToString(Eval("Comment"))) %></p>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
            <asp:Label ID="lblChuaCoDanhGia" runat="server" Text="Chưa có đánh giá nào cho cơ sở này." Visible="false" CssClass="hotel-meta" />
        </div>
    </asp:Panel>
</asp:Content>
