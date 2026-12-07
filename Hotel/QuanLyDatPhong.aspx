<%@ Page Title="Xác nhận đặt phòng" Language="C#" MasterPageFile="~/Hotel/Hotel.Master" AutoEventWireup="true" CodeBehind="QuanLyDatPhong.aspx.cs" Inherits="DatPhongKhachSan.Hotel.QuanLyDatPhong" %>
<%@ Import Namespace="DatPhongKhachSan.DAL" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Xác nhận &amp; Quản lý Đặt phòng
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="page-title">Xác nhận &amp; Quản lý Đặt phòng của Khách sạn</h1>
    <asp:Label ID="lblThongBao" runat="server" Visible="false" style="display:block;" />

    <div class="card">
        <div style="display:flex; gap:12px; align-items:end; max-width:420px;">
            <div class="form-group" style="flex:1; margin-bottom:0;">
                <label for="ddlLocTrangThai">Lọc theo trạng thái</label>
                <asp:DropDownList ID="ddlLocTrangThai" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlLocTrangThai_SelectedIndexChanged">
                    <asp:ListItem Value="" Text="-- Tất cả trạng thái --" />
                    <asp:ListItem Value="Chờ xác nhận" Text="Chờ xác nhận" />
                    <asp:ListItem Value="Đã xác nhận" Text="Đã xác nhận" />
                    <asp:ListItem Value="Đã nhận phòng" Text="Đã nhận phòng" />
                    <asp:ListItem Value="Đã trả phòng" Text="Đã trả phòng" />
                    <asp:ListItem Value="Từ chối" Text="Từ chối" />
                    <asp:ListItem Value="Đã hủy" Text="Đã hủy" />
                </asp:DropDownList>
            </div>
        </div>
    </div>

    <div class="card">
        <asp:GridView ID="gvDonDat" runat="server" AutoGenerateColumns="False" CssClass="grid-table"
            EmptyDataText="Chưa có đơn đặt phòng nào cho cơ sở của bạn." OnRowCommand="gvDonDat_RowCommand">
            <Columns>
                <asp:BoundField DataField="BookingId" HeaderText="Mã" />
                <asp:TemplateField HeaderText="Khách hàng">
                    <ItemTemplate>
                        <strong><%# Server.HtmlEncode(Convert.ToString(Eval("GuestName"))) %></strong><br />
                        <span style="font-size:12px; color:#64748b;"><%# Server.HtmlEncode(Convert.ToString(Eval("GuestPhone"))) %></span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Cơ sở &amp; Phòng">
                    <ItemTemplate>
                        <strong><%# Server.HtmlEncode(Convert.ToString(Eval("HotelName"))) %></strong><br />
                        <span style="font-size:12px; color:#475569;">
                            <%# Server.HtmlEncode(Convert.ToString(Eval("RoomTypeName"))) %> (SL: <%# Eval("Quantity") %> &bull; <%# Eval("Nights") %> đêm)
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Ngày lưu trú">
                    <ItemTemplate>
                        <%# string.Format("{0:dd/MM/yyyy}", Eval("CheckInDate")) %> &rarr;
                        <%# string.Format("{0:dd/MM/yyyy}", Eval("CheckOutDate")) %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Tổng tiền">
                    <ItemTemplate>
                        <%# string.Format("{0:N0} VNĐ", Eval("TotalAmount")) %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Trạng thái">
                    <ItemTemplate>
                        <span class='badge <%# BaoMat.HienThiTrangThaiBadge(Convert.ToString(Eval("Status"))) %>'>
                            <%# Server.HtmlEncode(Convert.ToString(Eval("Status"))) %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Xử lý đơn">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnXacNhan" runat="server" CssClass="btn btn-success btn-sm"
                            CommandName="XacNhan" CommandArgument='<%# Eval("BookingId") %>'
                            Visible='<%# Convert.ToString(Eval("Status")) == "Chờ xác nhận" %>'>Xác nhận</asp:LinkButton>
                        <asp:LinkButton ID="btnTuChoi" runat="server" CssClass="btn btn-danger btn-sm"
                            CommandName="TuChoi" CommandArgument='<%# Eval("BookingId") %>'
                            Visible='<%# Convert.ToString(Eval("Status")) == "Chờ xác nhận" %>'>Từ chối</asp:LinkButton>
                        <asp:LinkButton ID="btnNhanPhong" runat="server" CssClass="btn btn-primary btn-sm"
                            CommandName="NhanPhong" CommandArgument='<%# Eval("BookingId") %>'
                            Visible='<%# Convert.ToString(Eval("Status")) == "Đã xác nhận" %>'>Nhận phòng</asp:LinkButton>
                        <asp:LinkButton ID="btnTraPhong" runat="server" CssClass="btn btn-warning btn-sm"
                            CommandName="TraPhong" CommandArgument='<%# Eval("BookingId") %>'
                            Visible='<%# Convert.ToString(Eval("Status")) == "Đã nhận phòng" %>'>Trả phòng</asp:LinkButton>
                        <asp:LinkButton ID="btnHuy" runat="server" CssClass="btn btn-secondary btn-sm"
                            CommandName="HuyDon" CommandArgument='<%# Eval("BookingId") %>'
                            Visible='<%# Convert.ToString(Eval("Status")) == "Đã xác nhận" %>'
                            OnClientClick="return confirm('Hủy đơn đã xác nhận này?');">Hủy</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
