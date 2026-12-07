    <%@ Page Title="Trang chủ" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="DatPhongKhachSan.Home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Trang chủ - Đặt phòng Khách sạn &amp; Nhà nghỉ
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <section class="hero-search">
        <h1>Tìm phòng khách sạn &amp; nhà nghỉ phù hợp</h1>
        <p>Đặt phòng nhanh chóng, giữ chỗ ngay và thanh toán trực tiếp tại cơ sở lưu trú.</p>

        <asp:Label ID="lblThongBaoTim" runat="server" CssClass="alert alert-danger" Visible="false" style="display:block;" />

        <div class="search-grid">
            <div class="form-group">
                <label for="ddlDiaDiem">Địa điểm</label>
                <asp:DropDownList ID="ddlDiaDiem" runat="server" CssClass="form-control" />
            </div>
            <div class="form-group">
                <label for="txtNgayNhan">Ngày nhận phòng</label>
                <asp:TextBox ID="txtNgayNhan" runat="server" CssClass="form-control" TextMode="Date" />
            </div>
            <div class="form-group">
                <label for="txtNgayTra">Ngày trả phòng</label>
                <asp:TextBox ID="txtNgayTra" runat="server" CssClass="form-control" TextMode="Date" />
            </div>
            <div class="form-group">
                <label for="txtSoKhach">Số khách</label>
                <asp:TextBox ID="txtSoKhach" runat="server" CssClass="form-control" TextMode="Number" Text="2" min="1" max="20" />
            </div>
            <div class="form-group">
                <asp:Button ID="btnTimKiem" runat="server" Text="Tìm phòng" CssClass="btn btn-warning" style="width:100%;" OnClick="btnTimKiem_Click" />
            </div>
        </div>
    </section>

    <div class="card">
        <h2 class="section-title">Cơ sở lưu trú nổi bật</h2>
        <asp:DataList ID="dlKhachSanNoiBat" runat="server" RepeatColumns="3" RepeatDirection="Horizontal"
            CssClass="datalist-grid" OnItemCommand="dlKhachSanNoiBat_ItemCommand">
            <ItemStyle VerticalAlign="Top" Width="33%" />
            <ItemTemplate>
                <div class="hotel-card">
                    <asp:Image ID="imgHotel" runat="server" CssClass="hotel-thumb"
                        ImageUrl='<%# "~/" + Eval("ThumbnailUrl") %>'
                        AlternateText='<%# Eval("HotelName") %>' />
                    <div class="hotel-body">
                        <div>
                            <h3 class="hotel-title"><%# Eval("HotelName") %></h3>
                            <div class="hotel-meta">
                                Khu vực: <strong><%# Eval("Location") %></strong><br />
                                <%# Eval("Address") %>
                            </div>
                        </div>
                        <div>
                            <div class="price-tag">
                                Từ <%# Eval("GiaThapNhat") != DBNull.Value ? string.Format("{0:N0} VNĐ/đêm", Eval("GiaThapNhat")) : "Liên hệ" %>
                            </div>
                            <asp:LinkButton ID="lnkXemChiTiet" runat="server"
                                CssClass="btn btn-primary btn-sm"
                                CommandName="XemChiTiet"
                                CommandArgument='<%# Eval("HotelId") %>'>
                                Xem chi tiết &amp; phòng
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:DataList>
    </div>
</asp:Content>
