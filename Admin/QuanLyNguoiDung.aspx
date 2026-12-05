<%@ Page Title="Quản lý người dùng và đánh giá" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="QuanLyNguoiDung.aspx.cs" Inherits="DatPhongKhachSan.Admin.QuanLyNguoiDung" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Quản lý Người dùng &amp; Đánh giá
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="page-title">Quản lý Người dùng &amp; Đánh giá</h1>
    <asp:Label ID="lblThongBao" runat="server" Visible="false" style="display:block;" />

    <div class="card">
        <h2 class="section-title">Danh sách tài khoản</h2>
        <asp:GridView ID="gvNguoiDung" runat="server" AutoGenerateColumns="False" CssClass="grid-table" OnRowCommand="gvNguoiDung_RowCommand">
            <Columns>
                <asp:BoundField DataField="UserId" HeaderText="ID" />
                <asp:BoundField DataField="Username" HeaderText="Tài khoản" />
                <asp:BoundField DataField="FullName" HeaderText="Họ tên" />
                <asp:BoundField DataField="Email" HeaderText="Email" />
                <asp:BoundField DataField="Phone" HeaderText="Số điện thoại" />
                <asp:TemplateField HeaderText="Vai trò">
                    <ItemTemplate>
                        <span class='badge <%# Convert.ToString(Eval("Role")) == "Admin" ? "badge-primary" : "badge-secondary" %>'>
                            <%# Eval("Role") %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Thao tác">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnDoiVaiTro" runat="server" CssClass="btn btn-warning btn-sm"
                            CommandName="DoiVaiTro" CommandArgument='<%# Eval("UserId") %>'>Đổi vai trò</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <div class="card">
        <h2 class="section-title">Danh sách đánh giá khách sạn</h2>
        <asp:GridView ID="gvDanhGia" runat="server" AutoGenerateColumns="False" CssClass="grid-table"
            EmptyDataText="Chưa có đánh giá nào." OnRowCommand="gvDanhGia_RowCommand">
            <Columns>
                <asp:BoundField DataField="ReviewId" HeaderText="ID" />
                <asp:BoundField DataField="HotelName" HeaderText="Khách sạn" />
                <asp:BoundField DataField="FullName" HeaderText="Khách hàng" />
                <asp:BoundField DataField="Rating" HeaderText="Số sao" />
                <asp:BoundField DataField="Comment" HeaderText="Nội dung" />
                <asp:TemplateField HeaderText="Ngày gửi">
                    <ItemTemplate>
                        <%# string.Format("{0:dd/MM/yyyy}", Eval("CreatedAt")) %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Xóa">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnXoaDanhGia" runat="server" CssClass="btn btn-danger btn-sm"
                            CommandName="XoaDanhGia" CommandArgument='<%# Eval("ReviewId") %>'
                            OnClientClick="return confirm('Xóa đánh giá này?');">Xóa</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
