<%@ Page Title="Duyệt đăng ký khách sạn" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="QuanLyKhachSan.aspx.cs" Inherits="DatPhongKhachSan.Admin.QuanLyKhachSan" %>
<%@ Import Namespace="DatPhongKhachSan.DAL" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Duyệt &amp; Quản lý Khách sạn đăng ký
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="page-title">Duyệt đăng ký &amp; Quản lý Khách sạn trong Hệ thống</h1>
    <asp:Label ID="lblThongBao" runat="server" Visible="false" style="display:block;" />

    <div class="card">
        <div style="display:flex; gap:12px; align-items:end; max-width:420px;">
            <div class="form-group" style="flex:1; margin-bottom:0;">
                <label for="ddlLocTrangThai">Lọc theo trạng thái đăng ký</label>
                <asp:DropDownList ID="ddlLocTrangThai" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlLocTrangThai_SelectedIndexChanged">
                    <asp:ListItem Value="" Text="-- Tất cả --" />
                    <asp:ListItem Value="Chờ duyệt" Text="Chờ duyệt" />
                    <asp:ListItem Value="Đã duyệt" Text="Đã duyệt" />
                    <asp:ListItem Value="Đã hủy" Text="Đã hủy" />
                </asp:DropDownList>
            </div>
        </div>
    </div>

    <div class="card">
        <h2 class="section-title">Danh sách cơ sở lưu trú đăng ký</h2>
        <asp:GridView ID="gvKhachSan" runat="server" AutoGenerateColumns="False" CssClass="grid-table"
            EmptyDataText="Không có cơ sở lưu trú nào." OnRowCommand="gvKhachSan_RowCommand">
            <Columns>
                <asp:BoundField DataField="HotelId" HeaderText="Mã" />
                <asp:TemplateField HeaderText="Cơ sở lưu trú">
                    <ItemTemplate>
                        <strong><%# Server.HtmlEncode(Convert.ToString(Eval("HotelName"))) %></strong><br />
                        <span style="font-size:12px; color:#64748b;">
                            <%# Server.HtmlEncode(Convert.ToString(Eval("Location"))) %> &bull; <%# Server.HtmlEncode(Convert.ToString(Eval("Address"))) %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="ChuSoHuu" HeaderText="Chủ cơ sở" />
                <asp:BoundField DataField="ContactPhone" HeaderText="Điện thoại" />
                <asp:TemplateField HeaderText="Phê duyệt">
                    <ItemTemplate>
                        <span class='badge <%# BaoMat.HienThiTrangThaiDuyetBadge(Convert.ToString(Eval("ApprovalStatus"))) %>'>
                            <%# Server.HtmlEncode(Convert.ToString(Eval("ApprovalStatus"))) %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Nổi bật">
                    <ItemTemplate>
                        <%# Convert.ToBoolean(Eval("IsFeatured")) ? "Có" : "Không" %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Thao tác">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnDuyet" runat="server" CssClass="btn btn-success btn-sm"
                            CommandName="Duyet" CommandArgument='<%# Eval("HotelId") %>'
                            Visible='<%# Convert.ToString(Eval("ApprovalStatus")) != "Đã duyệt" %>'>Xác nhận duyệt</asp:LinkButton>
                        <asp:LinkButton ID="btnHuyDangKy" runat="server" CssClass="btn btn-danger btn-sm"
                            CommandName="HuyDangKy" CommandArgument='<%# Eval("HotelId") %>'
                            Visible='<%# Convert.ToString(Eval("ApprovalStatus")) != "Đã hủy" %>'
                            OnClientClick="return confirm('Hủy đăng ký cơ sở này khỏi hệ thống?');">Hủy đăng ký</asp:LinkButton>
                        <asp:LinkButton ID="btnNoiBat" runat="server" CssClass="btn btn-primary btn-sm"
                            CommandName="ToggleNoiBat" CommandArgument='<%# Eval("HotelId") %>'
                            Visible='<%# Convert.ToString(Eval("ApprovalStatus")) == "Đã duyệt" %>'>Nổi bật</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
