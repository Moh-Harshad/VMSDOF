<%@ Control Language="VB" AutoEventWireup="false" CodeFile="AlertIndicator.ascx.vb"
    Inherits="Controls_AlertIndicator" %>
<div class="voucher-count-noti minheight199">

    <div class="vip-list-dashboard">
        <h3>
            <asp:Label ID="lblNormalNotifications" runat="server" meta:resourcekey="lblNormalNotifications" SkinID="inline"></asp:Label>
        </h3>
        <div class="quicklink-datalist no-notifications-list">
            <asp:GridView ID="gvNotification" DataKeyNames="CountApp,status_Desc" runat="server"
                    AutoGenerateColumns="False" CellPadding="4" GridLines="None" Width="100%" ShowHeader="False"
                    meta:resourcekey="gvUsersResource1" Border="0" ForeColor="#333333">
                    <AlternatingRowStyle BackColor="White" />
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:HyperLink ID="hlStatus" runat="server" Text='<%#Eval("status_Desc") %>'></asp:HyperLink>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField ControlStyle-CssClass="tableAlign" SortExpression="CountApp" ItemStyle-HorizontalAlign="right">
                            <ItemTemplate>
                                <span class="badge" style="font-size: 15px; vertical-align: bottom;">
                                    <asp:Label ID="lblCountApp" runat="server" Text='<%# Bind("CountApp") %>'></asp:Label>
                                </span>
                            </ItemTemplate>
                            <ControlStyle CssClass="tableAlign" />
                            <ItemStyle />
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        <div class="no-notification">
                            <asp:Label ID="lblNoData" runat="server" Text="<%$ Resources:Strings,NoData %>"></asp:Label>
                        </div>
                    </EmptyDataTemplate>
                </asp:GridView>            
        </div>
    </div>

    <div class="vip-list-dashboard">
        <h3>
            <asp:Label ID="lblVipNotifications" runat="server" meta:resourcekey="lblVipNotifications" SkinID="inline"></asp:Label>
        </h3>
        <div class="quicklink-datalist no-notifications-list">
            <asp:GridView ID="gvVipNotification" runat="server" AutoGenerateColumns="False" CellPadding="4" GridLines="None" Width="100%" ShowHeader="False" Border="0" ForeColor="#333333">
                <AlternatingRowStyle BackColor="White" />
                <Columns>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:HyperLink ID="hlStatus" runat="server" Text='<%#Eval("StatusName") %>'></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField ControlStyle-CssClass="tableAlign" ItemStyle-HorizontalAlign="right">
                        <ItemTemplate>
                            <span class="badge" style="font-size: 15px; vertical-align: bottom;">
                                <asp:Label ID="lblCountApp" runat="server" Text='<%# Bind("CountApp") %>'></asp:Label>
                            </span>
                        </ItemTemplate>
                        <ControlStyle CssClass="tableAlign" />
                        <ItemStyle />
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <div class="no-notification">
                        <asp:Label ID="lblNoData" runat="server" Text="<%$ Resources:Strings,NoData %>"></asp:Label>
                    </div>
                </EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
</div>
