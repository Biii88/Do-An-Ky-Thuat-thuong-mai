<%@ Page Title="Đơn đặt của tôi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DonDatCuaToi.aspx.cs" Inherits="DatPhongKhachSan.DonDatCuaToi" %>
<%@ Import Namespace="DatPhongKhachSan.DAL" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Đơn đặt phòng của tôi
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card">
        <h1 class="page-title">Lịch sử &amp; Trạng thái đặt phòng</h1>
        <asp:Label ID="lblThongBao" runat="server" Visible="false" style="display:block;" />

        <asp:GridView ID="gvDonDat" runat="server" AutoGenerateColumns="False" CssClass="grid-table"
            EmptyDataText="Bạn chưa có đơn đặt phòng nào." OnRowCommand="gvDonDat_RowCommand">
            <Columns>
                <asp:BoundField DataField="BookingId" HeaderText="Mã đơn" />
                <asp:TemplateField HeaderText="Khách sạn &amp; Phòng">
                    <ItemTemplate>
                        <strong><%# Server.HtmlEncode(Convert.ToString(Eval("HotelName"))) %></strong><br />
                        <span style="font-size:13px; color:#475569;">
                            <%# Server.HtmlEncode(Convert.ToString(Eval("RoomTypeName"))) %>
                            (SL: <%# Eval("Quantity") %> &bull; <%# Eval("Nights") %> đêm &bull;
                            <%# string.Format("{0:N0} đ/đêm", Eval("PricePerNight")) %>)
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Nhận / Trả phòng">
                    <ItemTemplate>
                        Nhận: <%# string.Format("{0:dd/MM/yyyy}", Eval("CheckInDate")) %><br />
                        Trả: <%# string.Format("{0:dd/MM/yyyy}", Eval("CheckOutDate")) %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Tổng tiền">
                    <ItemTemplate>
                        <strong><%# string.Format("{0:N0} VNĐ", Eval("TotalAmount")) %></strong>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Trạng thái">
                    <ItemTemplate>
                        <span class='badge <%# BaoMat.HienThiTrangThaiBadge(Convert.ToString(Eval("Status"))) %>'>
                            <%# Server.HtmlEncode(Convert.ToString(Eval("Status"))) %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Thao tác">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnHuy" runat="server"
                            CssClass="btn btn-danger btn-sm"
                            CommandName="HuyDon"
                            CommandArgument='<%# Eval("BookingId") %>'
                            Visible='<%# CoTheHuy(Eval("Status")) %>'
                            OnClientClick="return confirm('Bạn chắc chắn muốn hủy đơn đặt phòng này?');">
                            Hủy đơn
                        </asp:LinkButton>
                        <asp:HyperLink ID="lnkDanhGia" runat="server"
                            CssClass="btn btn-primary btn-sm"
                            NavigateUrl='<%# "~/ChiTietKhachSan.aspx?id=" + Eval("HotelId") %>'
                            Visible='<%# Convert.ToString(Eval("Status")) == "Đã trả phòng" %>'>
                            Đánh giá
                        </asp:HyperLink>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
