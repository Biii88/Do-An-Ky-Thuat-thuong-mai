<%@ Page Title="Đăng nhập" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DangNhap.aspx.cs" Inherits="DatPhongKhachSan.DangNhap" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Đăng nhập hệ thống
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card auth-card">
        <h1 class="page-title">Đăng nhập hệ thống</h1>
        <p class="auth-subtitle">Đăng nhập để đặt phòng và theo dõi đơn đặt phòng của bạn.</p>
        <asp:Label ID="lblThongBao" runat="server" CssClass="alert alert-danger" Visible="false" style="display:block;" />

        <div class="form-group">
            <label for="txtTenDangNhap">Tên đăng nhập</label>
            <asp:TextBox ID="txtTenDangNhap" runat="server" CssClass="form-control" placeholder="Nhập tên đăng nhập..." />
        </div>
        <div class="form-group">
            <label for="txtMatKhau">Mật khẩu</label>
            <asp:TextBox ID="txtMatKhau" runat="server" CssClass="form-control" TextMode="Password" placeholder="Nhập mật khẩu..." />
        </div>
        <div class="form-group">
            <asp:Button ID="btnDangNhap" runat="server" Text="Đăng nhập" CssClass="btn btn-primary" style="width:100%;" OnClick="btnDangNhap_Click" />
        </div>

        <p style="font-size:13px; color:#64748b; margin-top:12px;">
            Chưa có tài khoản? <a href="~/DangKy.aspx" runat="server">Đăng ký ngay</a>
        </p>
        <div class="alert alert-info" style="font-size:12px; margin-bottom:0;">
            <strong>Tài khoản mẫu (mật khẩu: 123456):</strong><br />
            Khách hàng: <code>khach1</code> | Khách sạn: <code>hotel1</code> | Quản trị: <code>admin</code>
        </div>
    </div>
</asp:Content>
