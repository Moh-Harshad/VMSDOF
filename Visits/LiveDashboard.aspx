<%@ Page Title="" Language="VB" MasterPageFile="~/Default/DefaultMaster.master" Theme="SvTheme" AutoEventWireup="false" CodeFile="LiveDashboard.aspx.vb" Inherits="Visits_LiveDashboard" %>

<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="upLiveDashBoard" runat="server" ClientIDMode="Static">
        <ContentTemplate>
            <div class="row">
                <div class="col-xs-12">
                    <uc1:PageHeader ID="PageHeader1" runat="server" />
                </div>
            </div>
            <div class="visit-table-space">
                <div class="table-responsive coloricon visit-table-block">
                    <asp:GridView ID="gvDashBoard" runat="server" AutoGenerateColumns="False" CssClass="mGrid" AllowSorting="true" Width="100%" AllowPaging="true">
                        <Columns>
                            <asp:BoundField DataField="VisitorName" SortExpression="VisitorName" HeaderText="<%$Resources:Strings, VisitorName %>" />
                            <asp:TemplateField HeaderText="<%$Resources:Strings, visitDate %>">
                                <ItemTemplate>
                                    <%#Eval("TimeFrom") & " - " & Eval("TimeTo") %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="HostName" SortExpression="HostName" HeaderText="<%$Resources:Strings, Host %>" />
                            <asp:BoundField DataField="MeetingLocation" SortExpression="MeetingLocation" HeaderText="<%$Resources:Strings, MeetingLocation %>" />
                            <asp:BoundField DataField="CheckIn_DateTime" SortExpression="CheckIn_DateTime" HeaderText="<%$Resources:Strings, CheckInTime %>" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" />
                            <asp:BoundField DataField="CheckOut_DateTime" SortExpression="CheckOut_DateTime" HeaderText="<%$Resources:Strings, CheckOutTime %>" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" />
                            <asp:BoundField DataField="DocumentType" SortExpression="DocumentType" HeaderText="<%$Resources:Strings, DocumentType %>" />
                            <asp:BoundField DataField="DocumentNo" SortExpression="DocumentNo" HeaderText="<%$Resources:Strings, DocumentNo %>" />
                            <asp:BoundField DataField="VisitorStatus" SortExpression="VisitorStatus" HeaderText="<%$Resources:Strings, ComingVisitorStatus %>" />
                            <asp:BoundField DataField="VisitType" SortExpression="VisitType" HeaderText="<%$Resources:Strings, VisitType %>" />
                            <asp:BoundField DataField="ActionTime" SortExpression="ActionTime" HeaderText="<%$Resources:Strings, ActionTime %>" />
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Image ID="OrginalImage" runat="server" CssClass="pro_img" />
                                </ItemTemplate>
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
        </ContentTemplate>
    </asp:UpdatePanel>
    <script src="../assets/js/LiveDashboard.js"></script>
</asp:Content>

