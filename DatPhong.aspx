<%@ Page Title="Đặt phòng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DatPhong.aspx.cs" Inherits="DatPhongKhachSan.DatPhong" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Xác nhận yêu cầu đặt phòng
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card">
        <h1 class="page-title">Gửi yêu cầu đặt phòng</h1>
        <asp:Label ID="lblThongBao" runat="server" Visible="false" style="display:block;" />

        <asp:Panel ID="pnlFormDat" runat="server">
            <div class="alert alert-info">
                Cơ sở lưu trú: <strong><asp:Label ID="lblTenKhachSan" runat="server" /></strong>
                &bull; Hình thức thanh toán: <strong>Thanh toán trực tiếp tại cơ sở lưu trú</strong>
            </div>

            <div class="search-grid">
                <div class="form-group">
                    <label for="ddlLoaiPhong">Loại phòng</label>
                    <asp:DropDownList ID="ddlLoaiPhong" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="CapNhatTamTinh_Changed" />
                </div>
                <div class="form-group">
                    <label for="txtSoLuong">Số lượng phòng</label>
                    <asp:TextBox ID="txtSoLuong" runat="server" CssClass="form-control" TextMode="Number" Text="1" min="1" AutoPostBack="true" OnTextChanged="CapNhatTamTinh_Changed" />
                </div>
                <div class="form-group">
                    <label for="txtNgayNhan">Ngày nhận phòng</label>
                    <asp:TextBox ID="txtNgayNhan" runat="server" CssClass="form-control" TextMode="Date" AutoPostBack="true" OnTextChanged="CapNhatTamTinh_Changed" />
                </div>
                <div class="form-group">
                    <label for="txtNgayTra">Ngày trả phòng</label>
                    <asp:TextBox ID="txtNgayTra" runat="server" CssClass="form-control" TextMode="Date" AutoPostBack="true" OnTextChanged="CapNhatTamTinh_Changed" />
                </div>
            </div>

            <div class="card" style="background:#f8fafc; margin-top:12px;">
                <div class="stat-row">
                    <span>Số phòng còn khả dụng</span>
                    <asp:Label ID="lblPhongTrong" runat="server" CssClass="stat-value" />
                </div>
                <div class="stat-row">
                    <span>Đơn giá mỗi đêm</span>
                    <asp:Label ID="lblDonGia" runat="server" CssClass="stat-value" />
                </div>
                <div class="stat-row">
                    <span>Số đêm lưu trú</span>
                    <asp:Label ID="lblSoDem" runat="server" CssClass="stat-value" />
                </div>
                <div class="stat-row">
                    <span><strong>Tổng tiền dự kiến</strong></span>
                    <asp:Label ID="lblTongTien" runat="server" CssClass="price-tag" style="margin:0;" />
                </div>
            </div>

            <h3 class="section-title">Thông tin người nhận phòng</h3>
            <div class="search-grid">
                <div class="form-group">
                    <label for="txtHoTenKhach">Họ và tên *</label>
                    <asp:TextBox ID="txtHoTenKhach" runat="server" CssClass="form-control" />
                </div>
                <div class="form-group">
                    <label for="txtDienThoaiKhach">Số điện thoại *</label>
                    <asp:TextBox ID="txtDienThoaiKhach" runat="server" CssClass="form-control" />
                </div>
                <div class="form-group">
                    <label for="txtEmailKhach">Email *</label>
                    <asp:TextBox ID="txtEmailKhach" runat="server" CssClass="form-control" TextMode="Email" />
                </div>
            </div>

            <div class="form-group">
                <label for="txtGhiChu">Ghi chú thêm</label>
                <asp:TextBox ID="txtGhiChu" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" placeholder="Ví dụ: Nhận phòng trễ, yêu cầu tầng cao..." />
            </div>

            <asp:Button ID="btnGuiYeuCau" runat="server" Text="Gửi yêu cầu đặt phòng" CssClass="btn btn-success" OnClick="btnGuiYeuCau_Click" />
            <asp:HyperLink ID="lnkQuayLai" runat="server" CssClass="btn btn-secondary" style="margin-left:8px;">Quay lại</asp:HyperLink>
        </asp:Panel>
    </div>
</asp:Content>
