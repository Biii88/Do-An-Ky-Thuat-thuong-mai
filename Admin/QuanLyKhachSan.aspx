<%@ Page Title="Quản lý khách sạn" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="QuanLyKhachSan.aspx.cs" Inherits="DatPhongKhachSan.Admin.QuanLyKhachSan" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Quản lý Khách sạn &amp; Nhà nghỉ
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="page-title">Quản lý Khách sạn &amp; Nhà nghỉ</h1>
    <asp:Label ID="lblThongBao" runat="server" Visible="false" style="display:block;" />

    <div class="card">
        <h2 class="section-title"><asp:Label ID="lblTieuDeForm" runat="server" Text="Thêm cơ sở lưu trú mới" /></h2>
        <asp:HiddenField ID="hfHotelId" runat="server" Value="0" />

        <div class="search-grid">
            <div class="form-group">
                <label for="txtTenKhachSan">Tên khách sạn / nhà nghỉ *</label>
                <asp:TextBox ID="txtTenKhachSan" runat="server" CssClass="form-control" />
            </div>
            <div class="form-group">
                <label for="txtDiaDiem">Địa điểm (Thành phố/Khu vực) *</label>
                <asp:TextBox ID="txtDiaDiem" runat="server" CssClass="form-control" placeholder="VD: Đà Lạt, Phú Quốc..." />
            </div>
            <div class="form-group">
                <label for="txtDiaChi">Địa chỉ *</label>
                <asp:TextBox ID="txtDiaChi" runat="server" CssClass="form-control" />
            </div>
            <div class="form-group">
                <label for="txtDienThoai">Điện thoại liên hệ *</label>
                <asp:TextBox ID="txtDienThoai" runat="server" CssClass="form-control" />
            </div>
            <div class="form-group">
                <label for="txtEmail">Email</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" />
            </div>
            <div class="form-group">
                <label for="txtAnhDaiDien">Đường dẫn ảnh đại diện</label>
                <asp:TextBox ID="txtAnhDaiDien" runat="server" CssClass="form-control" Text="Images/hotel-dalat.png" />
            </div>
        </div>

        <div class="form-group">
            <label for="txtMoTa">Mô tả</label>
            <asp:TextBox ID="txtMoTa" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" />
        </div>

        <div style="display:flex; gap:20px; margin-bottom:14px;">
            <label><asp:CheckBox ID="chkHienThi" runat="server" Checked="true" /> Hiển thị trên trang khách</label>
            <label><asp:CheckBox ID="chkNoiBat" runat="server" /> Nổi bật ở trang chủ</label>
        </div>

        <asp:Button ID="btnLuuKhachSan" runat="server" Text="Lưu cơ sở lưu trú" CssClass="btn btn-primary" OnClick="btnLuuKhachSan_Click" />
        <asp:Button ID="btnLamMoi" runat="server" Text="Thêm mới / Hủy chọn" CssClass="btn btn-secondary" style="margin-left:8px;" OnClick="btnLamMoi_Click" />
    </div>

    <asp:Panel ID="pnlTienNghiHinhAnh" runat="server" Visible="false" CssClass="card">
        <h2 class="section-title">Tiện nghi &amp; Hình ảnh của: <asp:Label ID="lblTenDangChon" runat="server" /></h2>
        <div style="display:grid; grid-template-columns:1fr 1fr; gap:20px;">
            <div>
                <h3 style="margin:0 0 8px 0; font-size:15px;">Chọn tiện nghi</h3>
                <asp:CheckBoxList ID="cblTienNghi" runat="server" RepeatColumns="2" CellPadding="4" />
                <asp:Button ID="btnLuuTienNghi" runat="server" Text="Cập nhật tiện nghi" CssClass="btn btn-success btn-sm" style="margin-top:8px;" OnClick="btnLuuTienNghi_Click" />
            </div>
            <div>
                <h3 style="margin:0 0 8px 0; font-size:15px;">Thêm hình ảnh</h3>
                <div class="form-group">
                    <asp:TextBox ID="txtHinhUrl" runat="server" CssClass="form-control" placeholder="VD: Images/room-deluxe.svg" />
                </div>
                <div class="form-group">
                    <asp:TextBox ID="txtHinhMoTa" runat="server" CssClass="form-control" placeholder="Chú thích ảnh..." />
                </div>
                <asp:Button ID="btnThemHinh" runat="server" Text="Thêm ảnh" CssClass="btn btn-primary btn-sm" OnClick="btnThemHinh_Click" />

                <asp:GridView ID="gvHinhAnh" runat="server" AutoGenerateColumns="False" CssClass="grid-table" OnRowCommand="gvHinhAnh_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="ImageUrl" HeaderText="Đường dẫn" />
                        <asp:BoundField DataField="Caption" HeaderText="Chú thích" />
                        <asp:TemplateField HeaderText="Xóa">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnXoaHinh" runat="server" CssClass="btn btn-danger btn-sm"
                                    CommandName="XoaHinh" CommandArgument='<%# Eval("ImageId") %>'>Xóa</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </asp:Panel>

    <div class="card">
        <h2 class="section-title">Danh sách cơ sở lưu trú</h2>
        <asp:GridView ID="gvKhachSan" runat="server" AutoGenerateColumns="False" CssClass="grid-table" OnRowCommand="gvKhachSan_RowCommand">
            <Columns>
                <asp:BoundField DataField="HotelId" HeaderText="Mã" />
                <asp:BoundField DataField="HotelName" HeaderText="Tên cơ sở" />
                <asp:BoundField DataField="Location" HeaderText="Địa điểm" />
                <asp:BoundField DataField="ContactPhone" HeaderText="Điện thoại" />
                <asp:TemplateField HeaderText="Hiển thị">
                    <ItemTemplate>
                        <%# Convert.ToBoolean(Eval("IsVisible")) ? "<span class='badge badge-success'>Đang hiện</span>" : "<span class='badge badge-secondary'>Đang ẩn</span>" %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Nổi bật">
                    <ItemTemplate>
                        <%# Convert.ToBoolean(Eval("IsFeatured")) ? "Có" : "Không" %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Thao tác">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnSua" runat="server" CssClass="btn btn-primary btn-sm"
                            CommandName="Sua" CommandArgument='<%# Eval("HotelId") %>'>Sửa / Tiện nghi</asp:LinkButton>
                        <asp:LinkButton ID="btnAnHien" runat="server" CssClass="btn btn-warning btn-sm"
                            CommandName="ToggleHienThi" CommandArgument='<%# Eval("HotelId") %>'>Ẩn/Hiện</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
