<%@ Page Title="Thống kê cơ sở" Language="C#" MasterPageFile="~/Hotel/Hotel.Master" AutoEventWireup="true" CodeBehind="ThongKeKhachSan.aspx.cs" Inherits="DatPhongKhachSan.Hotel.ThongKeKhachSan" %>
<%@ Import Namespace="DatPhongKhachSan.DAL" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Thống kê Khách sạn
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="page-title">Tổng quan &amp; Thống kê Cơ sở của bạn</h1>

    <div class="kpi-grid">
        <div class="kpi-card">
            <div class="kpi-label">Cơ sở đang quản lý</div>
            <div class="kpi-value"><asp:Label ID="lblTongKhachSan" runat="server" Text="0" /></div>
        </div>
        <div class="kpi-card">
            <div class="kpi-label">Tổng số phòng</div>
            <div class="kpi-value"><asp:Label ID="lblTongPhong" runat="server" Text="0" /></div>
        </div>
        <div class="kpi-card">
            <div class="kpi-label">Tổng đơn đặt phòng</div>
            <div class="kpi-value"><asp:Label ID="lblTongDon" runat="server" Text="0" /></div>
        </div>
        <div class="kpi-card" style="border-left-color:#d97706;">
            <div class="kpi-label">Đơn chờ xác nhận</div>
            <div class="kpi-value"><asp:Label ID="lblDonCho" runat="server" Text="0" /></div>
        </div>
        <div class="kpi-card" style="border-left-color:#15803d;">
            <div class="kpi-label">Doanh thu đã trả phòng</div>
            <div class="kpi-value"><asp:Label ID="lblDoanhThu" runat="server" Text="0 VNĐ" /></div>
        </div>
    </div>

    <div class="card">
        <h2 class="section-title">Thống kê đơn theo trạng thái</h2>
        <asp:GridView ID="gvTrangThai" runat="server" AutoGenerateColumns="False" CssClass="grid-table" EmptyDataText="Chưa có đơn nào.">
            <Columns>
                <asp:TemplateField HeaderText="Trạng thái">
                    <ItemTemplate>
                        <span class='badge <%# BaoMat.HienThiTrangThaiBadge(Convert.ToString(Eval("Status"))) %>'>
                            <%# Server.HtmlEncode(Convert.ToString(Eval("Status"))) %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="SoDon" HeaderText="Số lượng đơn" />
                <asp:TemplateField HeaderText="Tổng giá trị">
                    <ItemTemplate>
                        <%# string.Format("{0:N0} VNĐ", Eval("TongGiaTri")) %>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <div class="card">
        <h2 class="section-title">Tình hình từng cơ sở của bạn</h2>
        <asp:GridView ID="gvTheoKhachSan" runat="server" AutoGenerateColumns="False" CssClass="grid-table" EmptyDataText="Bạn chưa đăng ký cơ sở nào.">
            <Columns>
                <asp:BoundField DataField="HotelName" HeaderText="Cơ sở lưu trú" />
                <asp:BoundField DataField="Location" HeaderText="Địa điểm" />
                <asp:TemplateField HeaderText="Trạng thái duyệt">
                    <ItemTemplate>
                        <span class='badge <%# BaoMat.HienThiTrangThaiDuyetBadge(Convert.ToString(Eval("ApprovalStatus"))) %>'>
                            <%# Server.HtmlEncode(Convert.ToString(Eval("ApprovalStatus"))) %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="SoLoaiPhong" HeaderText="Loại phòng" />
                <asp:BoundField DataField="SoPhong" HeaderText="Tổng phòng" />
                <asp:BoundField DataField="SoDonDat" HeaderText="Số đơn đặt" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
