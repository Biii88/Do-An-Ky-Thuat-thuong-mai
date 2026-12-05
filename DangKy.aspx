<%@ Page Title="Đăng ký" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DangKy.aspx.cs" Inherits="DatPhongKhachSan.DangKy" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Đăng ký tài khoản
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card auth-card">
        <h1 class="page-title">Đăng ký tài khoản</h1>
        <p class="auth-subtitle">Tạo tài khoản khách hàng miễn phí chỉ trong vài bước.</p>
        <asp:Label ID="lblThongBao" runat="server" Visible="false" style="display:block;" />

        <div class="form-group">
            <label for="txtTenDangNhap">Tên đăng nhập *</label>
            <asp:TextBox ID="txtTenDangNhap" runat="server" CssClass="form-control" />
        </div>
        <div class="form-group">
            <label for="txtHoTen">Họ và tên *</label>
            <asp:TextBox ID="txtHoTen" runat="server" CssClass="form-control" />
        </div>
        <div class="form-group">
            <label for="txtEmail">Email *</label>
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" />
        </div>
        <div class="form-group">
            <label for="txtSoDienThoai">Số điện thoại *</label>
            <asp:TextBox ID="txtSoDienThoai" runat="server" CssClass="form-control" />
        </div>
        <div class="form-group">
            <label for="txtMatKhau">Mật khẩu *</label>
            <asp:TextBox ID="txtMatKhau" runat="server" CssClass="form-control" TextMode="Password" />
        </div>
        <div class="form-group">
            <label for="txtXacNhanMatKhau">Xác nhận mật khẩu *</label>
            <asp:TextBox ID="txtXacNhanMatKhau" runat="server" CssClass="form-control" TextMode="Password" />
        </div>
        <div class="form-group">
            <asp:Button ID="btnDangKy" runat="server" Text="Tạo tài khoản" CssClass="btn btn-success" style="width:100%;" OnClick="btnDangKy_Click" />
        </div>
        <p style="font-size:13px; color:#64748b; margin-bottom:0;">
            Đã có tài khoản? <a href="~/DangNhap.aspx" runat="server">Đăng nhập</a>
        </p>
    </div>
</asp:Content>
