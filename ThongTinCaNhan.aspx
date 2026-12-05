<%@ Page Title="Thông tin cá nhân" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ThongTinCaNhan.aspx.cs" Inherits="DatPhongKhachSan.ThongTinCaNhan" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Cập nhật thông tin cá nhân
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card" style="max-width:560px; margin:0 auto;">
        <h1 class="page-title">Thông tin liên hệ của bạn</h1>
        <asp:Label ID="lblThongBao" runat="server" Visible="false" style="display:block;" />

        <div class="form-group">
            <label>Tên đăng nhập</label>
            <asp:TextBox ID="txtTenDangNhap" runat="server" CssClass="form-control" ReadOnly="true" />
        </div>
        <div class="form-group">
            <label for="txtHoTen">Họ và tên</label>
            <asp:TextBox ID="txtHoTen" runat="server" CssClass="form-control" />
        </div>
        <div class="form-group">
            <label for="txtEmail">Email</label>
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" />
        </div>
        <div class="form-group">
            <label for="txtSoDienThoai">Số điện thoại</label>
            <asp:TextBox ID="txtSoDienThoai" runat="server" CssClass="form-control" />
        </div>
        <div class="form-group">
            <asp:Button ID="btnCapNhat" runat="server" Text="Lưu thay đổi" CssClass="btn btn-primary" OnClick="btnCapNhat_Click" />
        </div>
    </div>
</asp:Content>
