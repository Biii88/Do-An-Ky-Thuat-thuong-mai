<%@ Page Title="Quản lý phòng của khách sạn" Language="C#" MasterPageFile="~/Hotel/Hotel.Master" AutoEventWireup="true" CodeBehind="QuanLyPhong.aspx.cs" Inherits="DatPhongKhachSan.Hotel.QuanLyPhong" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Quản lý Phòng &amp; Loại phòng
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="page-title">Quản lý Loại phòng &amp; Phòng của Cơ sở</h1>
    <asp:Label ID="lblThongBao" runat="server" Visible="false" style="display:block;" />

    <div class="card">
        <div class="form-group" style="max-width:420px;">
            <label for="ddlKhachSan">Chọn cơ sở lưu trú của bạn</label>
            <asp:DropDownList ID="ddlKhachSan" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlKhachSan_SelectedIndexChanged" />
        </div>

        <h2 class="section-title"><asp:Label ID="lblTieuDeLoaiPhong" runat="server" Text="Thêm loại phòng mới" /></h2>
        <asp:HiddenField ID="hfRoomTypeId" runat="server" Value="0" />

        <div class="search-grid">
            <div class="form-group">
                <label for="txtTenLoaiPhong">Tên loại phòng *</label>
                <asp:TextBox ID="txtTenLoaiPhong" runat="server" CssClass="form-control" />
            </div>
            <div class="form-group">
                <label for="txtSucChua">Sức chứa (khách) *</label>
                <asp:TextBox ID="txtSucChua" runat="server" CssClass="form-control" TextMode="Number" Text="2" min="1" />
            </div>
            <div class="form-group">
                <label for="txtGiaDem">Giá mỗi đêm (VNĐ) *</label>
                <asp:TextBox ID="txtGiaDem" runat="server" CssClass="form-control" TextMode="Number" Text="500000" min="0" />
            </div>
            <div class="form-group">
                <label for="txtAnhPhong">Ảnh loại phòng</label>
                <asp:TextBox ID="txtAnhPhong" runat="server" CssClass="form-control" Text="Images/room-standard.png" />
            </div>
        </div>
        <div class="form-group">
            <label for="txtMoTaPhong">Mô tả</label>
            <asp:TextBox ID="txtMoTaPhong" runat="server" CssClass="form-control" />
        </div>
        <asp:Button ID="btnLuuLoaiPhong" runat="server" Text="Lưu loại phòng" CssClass="btn btn-primary" OnClick="btnLuuLoaiPhong_Click" />
        <asp:Button ID="btnLamMoiLoaiPhong" runat="server" Text="Thêm mới / Hủy chọn" CssClass="btn btn-secondary" style="margin-left:8px;" OnClick="btnLamMoiLoaiPhong_Click" />
    </div>

    <div class="card">
        <h2 class="section-title">Danh sách loại phòng</h2>
        <asp:GridView ID="gvLoaiPhong" runat="server" AutoGenerateColumns="False" CssClass="grid-table"
            EmptyDataText="Chưa có loại phòng nào cho cơ sở này." OnRowCommand="gvLoaiPhong_RowCommand">
            <Columns>
                <asp:BoundField DataField="RoomTypeId" HeaderText="Mã" />
                <asp:BoundField DataField="RoomTypeName" HeaderText="Tên loại phòng" />
                <asp:BoundField DataField="Capacity" HeaderText="Sức chứa" />
                <asp:TemplateField HeaderText="Giá / đêm">
                    <ItemTemplate>
                        <%# string.Format("{0:N0} VNĐ", Eval("PricePerNight")) %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="TongPhong" HeaderText="Tổng phòng" />
                <asp:BoundField DataField="PhongSanSang" HeaderText="Sẵn sàng" />
                <asp:TemplateField HeaderText="Thao tác">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnSua" runat="server" CssClass="btn btn-primary btn-sm"
                            CommandName="Sua" CommandArgument='<%# Eval("RoomTypeId") %>'>Sửa</asp:LinkButton>
                        <asp:LinkButton ID="btnQuanLyPhongCon" runat="server" CssClass="btn btn-success btn-sm"
                            CommandName="ChonPhong" CommandArgument='<%# Eval("RoomTypeId") %>'>Quản lý phòng</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <asp:Panel ID="pnlDanhSachPhong" runat="server" Visible="false" CssClass="card">
        <h2 class="section-title">Danh sách mã phòng thuộc loại: <asp:Label ID="lblTenLoaiDangChon" runat="server" /></h2>
        <div style="display:flex; gap:10px; align-items:end; max-width:460px; margin-bottom:14px;">
            <div class="form-group" style="flex:1; margin-bottom:0;">
                <label for="txtMaPhong">Mã phòng mới (VD: 101, P205)</label>
                <asp:TextBox ID="txtMaPhong" runat="server" CssClass="form-control" />
            </div>
            <asp:Button ID="btnThemPhong" runat="server" Text="Thêm phòng" CssClass="btn btn-success" OnClick="btnThemPhong_Click" />
        </div>

        <asp:GridView ID="gvPhong" runat="server" AutoGenerateColumns="False" CssClass="grid-table"
            EmptyDataText="Chưa có phòng nào." OnRowCommand="gvPhong_RowCommand">
            <Columns>
                <asp:BoundField DataField="RoomId" HeaderText="ID" />
                <asp:BoundField DataField="RoomCode" HeaderText="Mã phòng" />
                <asp:TemplateField HeaderText="Tình trạng">
                    <ItemTemplate>
                        <%# Convert.ToString(Eval("Status")) == "Available"
                            ? "<span class='badge badge-success'>Sẵn sàng</span>"
                            : "<span class='badge badge-warning'>Bảo trì</span>" %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Thao tác">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnDoiTrangThai" runat="server" CssClass="btn btn-warning btn-sm"
                            CommandName="ToggleStatus" CommandArgument='<%# Eval("RoomId") %>'>Đổi trạng thái</asp:LinkButton>
                        <asp:LinkButton ID="btnXoa" runat="server" CssClass="btn btn-danger btn-sm"
                            CommandName="XoaPhong" CommandArgument='<%# Eval("RoomId") %>'
                            OnClientClick="return confirm('Xóa mã phòng này?');">Xóa</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </asp:Panel>
</asp:Content>
