<%@ Page Title="Danh sách khách sạn" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DanhSachKhachSan.aspx.cs" Inherits="DatPhongKhachSan.DanhSachKhachSan" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Danh sách Khách sạn &amp; Nhà nghỉ
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card">
        <h1 class="page-title">Tìm kiếm Khách sạn &amp; Nhà nghỉ</h1>
        <asp:Label ID="lblLoi" runat="server" CssClass="alert alert-danger" Visible="false" style="display:block;" />

        <div class="search-grid">
            <div class="form-group">
                <label for="txtTuKhoa">Tên cơ sở / Địa chỉ</label>
                <asp:TextBox ID="txtTuKhoa" runat="server" CssClass="form-control" placeholder="Nhập tên khách sạn..." />
            </div>
            <div class="form-group">
                <label for="ddlDiaDiem">Địa điểm</label>
                <asp:DropDownList ID="ddlDiaDiem" runat="server" CssClass="form-control" />
            </div>
            <div class="form-group">
                <label for="txtNgayNhan">Nhận phòng</label>
                <asp:TextBox ID="txtNgayNhan" runat="server" CssClass="form-control" TextMode="Date" />
            </div>
            <div class="form-group">
                <label for="txtNgayTra">Trả phòng</label>
                <asp:TextBox ID="txtNgayTra" runat="server" CssClass="form-control" TextMode="Date" />
            </div>
            <div class="form-group">
                <label for="txtSoKhach">Số khách</label>
                <asp:TextBox ID="txtSoKhach" runat="server" CssClass="form-control" TextMode="Number" Text="1" min="1" max="20" />
            </div>
            <div class="form-group">
                <asp:Button ID="btnLoc" runat="server" Text="Tìm kiếm" CssClass="btn btn-primary" style="width:100%;" OnClick="btnLoc_Click" />
            </div>
        </div>
    </div>

    <div class="card">
        <asp:Label ID="lblKetQua" runat="server" CssClass="hotel-meta" style="display:block; margin-bottom:10px;" />

        <asp:DataList ID="dlKhachSan" runat="server" RepeatColumns="2" RepeatDirection="Horizontal"
            CssClass="datalist-grid" OnItemCommand="dlKhachSan_ItemCommand">
            <ItemStyle VerticalAlign="Top" Width="50%" />
            <ItemTemplate>
                <div class="hotel-card">
                    <asp:Image ID="imgHotel" runat="server" CssClass="hotel-thumb"
                        ImageUrl='<%# "~/" + Eval("ThumbnailUrl") %>'
                        AlternateText='<%# Eval("HotelName") %>' />
                    <div class="hotel-body">
                        <div>
                            <h3 class="hotel-title"><%# Eval("HotelName") %></h3>
                            <div class="hotel-meta">
                                <strong><%# Eval("Location") %></strong> &bull; <%# Eval("Address") %><br />
                                Đánh giá: <strong><%# Eval("DiemTrungBinh") != DBNull.Value ? string.Format("{0:0.0}/5", Eval("DiemTrungBinh")) : "Chưa có" %></strong>
                                (<%# Eval("SoDanhGia") %> lượt)
                            </div>
                            <p style="font-size:13px; color:#475569; margin:0 0 8px 0;">
                                <%# Eval("Description") %>
                            </p>
                        </div>
                        <div>
                            <div class="price-tag">
                                Từ <%# Eval("GiaThapNhat") != DBNull.Value ? string.Format("{0:N0} VNĐ/đêm", Eval("GiaThapNhat")) : "Liên hệ" %>
                            </div>
                            <asp:LinkButton ID="lnkChiTiet" runat="server"
                                CssClass="btn btn-primary btn-sm"
                                CommandName="XemChiTiet"
                                CommandArgument='<%# Eval("HotelId") %>'>
                                Xem phòng &amp; Đặt chỗ
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:DataList>

        <asp:Label ID="lblKhongCo" runat="server" Text="Không tìm thấy cơ sở lưu trú phù hợp với tiêu chí của bạn."
            Visible="false" CssClass="alert alert-info" style="display:block;" />
    </div>
</asp:Content>
