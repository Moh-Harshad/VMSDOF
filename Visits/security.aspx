<%@ Page Language="VB" AutoEventWireup="false" CodeFile="security.aspx.vb" Inherits="Visits_security"
    MasterPageFile="~/Default/DefaultMaster.master" Theme="SvTheme" %>

<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:HiddenField ID="hdStatus" runat="server" Value="-1" />
            <uc1:PageHeader ID="PageHeader1" runat="server" />
            <div class="voucher-count security">
                <div class="voucherdaysarea1 clearfix">
                    <div class="box">
                        <div class="excepted-box">
                            <asp:Label ID="Label1" runat="server">
                                <asp:LinkButton ID="lnkExpected" runat="server" Text="0"></asp:LinkButton></asp:Label>
                            <div class="clear">
                            </div>
                            <asp:Label ID="lblExpectedVisitors" runat="server" Text="<%$Resources:Strings, ExpectedVisitors %>" SkinID="Todaytxt"></asp:Label>
                        </div>
                    </div>
                    <div class="box">
                        <div class="excepted-box eb-1">
                            <asp:Label ID="lblina" runat="server">
                                <asp:LinkButton ID="lnkCheckIn" runat="server" Text="0"></asp:LinkButton></asp:Label>
                            <div class="clear">
                            </div>
                            <asp:Label ID="lblCheckInVisitors" runat="server" Text="<%$Resources:Strings, CheckInVisitors %>" SkinID="Todaytxt"></asp:Label>
                        </div>
                    </div>
                    <div class="box">
                        <div class="excepted-box eb-2">
                            <asp:Label ID="lblouta" runat="server">
                                <asp:LinkButton ID="lnkCheckOut" runat="server" Text="0"></asp:LinkButton></asp:Label>
                            <div class="clear">
                            </div>
                            <asp:Label ID="lblCheckOutVisitors" runat="server" Text="<%$Resources:Strings, CheckOutVisitors %>" SkinID="Todaytxt"></asp:Label>
                        </div>
                    </div>
                    <div class="box">
                        <div class="excepted-box eb-3">
                            <asp:Label ID="lblsuma" runat="server">
                                <asp:LinkButton ID="lnkTotal" runat="server" Text="0"></asp:LinkButton></asp:Label>
                            <div class="clear">
                            </div>
                            <asp:Label ID="lblTotalVisitors" runat="server" Text="<%$Resources:Strings, TotalVisitors %>" SkinID="Todaytxt"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
            <%--<div class="Svpanel">
                <div class="row">
                    <div class="col-md-3">
                        <div class="mar-y10 clearfix">
                            <div class="pull-left">
                                <asp:Label ID="lblGroupName" runat="server" Text="<%$Resources:Strings, Groups %>"></asp:Label>
                            </div>

                            <asp:DropDownList ID="ddlCompanyGroup" runat="server" AutoPostBack="True" AppendDataBoundItems="True">
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="mar-y10 clearfix">
                            <div class="pull-left">
                                <asp:Label ID="lblBuilding" runat="server" Text="<%$Resources:Strings, Building %>"></asp:Label>
                            </div>

                            <asp:DropDownList ID="ddlBuildings" runat="server" AppendDataBoundItems="True">
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-3" style="padding-top: 35px;">

                        <asp:Button ID="btnSearch" runat="server" SkinID="Search" Text="<%$Resources:Strings, btnSearch %>" CssClass="btn btn-primary" Style="margin-top: 0px;" />

                    </div>
                </div>
            </div>--%>
            <div>
                <div>
                    <div class="table-responsive coloricon visit-table-block">
                        <asp:GridView ID="gvDashBoard" runat="server" AutoGenerateColumns="False" CssClass="mGrid" Width="100%">
                            <Columns>
                                <asp:BoundField DataField="Visit_No" SortExpression="Visit_No" HeaderText="<%$Resources:Strings, VisitNo %>" />
                                <asp:BoundField DataField="VisitorName" SortExpression="VisitorName" HeaderText="<%$Resources:Strings, VisitorName %>" />
                                <asp:BoundField DataField="Email" SortExpression="Email" HeaderText="<%$Resources:Strings, Email %>" />
                                <asp:BoundField DataField="DocumentNo" SortExpression="DocumentNo" HeaderText="<%$Resources:Strings, DocumentNo %>" />
                                <asp:TemplateField SortExpression="HostName" HeaderText="<%$Resources:Strings, Host %>">
                                    <ItemTemplate>
                                        <%#Eval("HostName") & " - " & Eval("SectionEnName")%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField SortExpression="FloorName" HeaderText="<%$Resources:Strings, Location %>">
                                    <ItemTemplate>
                                        <%#Eval("BuildingName") & " - " & Eval("FloorName") & " - " & Eval("MeetingLocation") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="ScheduleFromDate" SortExpression="ScheduleFromDate" HeaderText="<%$Resources:Strings,FromTime %>" DataFormatString="{0:dd/MM/yyyy}" />
                                <asp:BoundField DataField="CheckIn" SortExpression="CheckIn" HeaderText="<%$Resources:Strings, CheckInTime %>" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" />
                                <asp:BoundField DataField="CheckOut" SortExpression="CheckOut" HeaderText="<%$Resources:Strings, CheckOutTime %>" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" />
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:Image ID="imgVisitor" runat="server" CssClass="pro_img" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                <asp:Panel ID="pnlEmpty" runat="server" CssClass="pnlEmpty">
                                    <asp:Label ID="lblEmpty" runat="server" SkinID="error" Text="<%$ Resources:Strings,NoData %>"></asp:Label>
                                </asp:Panel>
                            </EmptyDataTemplate>
                        </asp:GridView>
                        <asp:Repeater ID="rptPager" runat="server">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkPage" runat="server" CssClass="PagerStyler" Text='<%#Eval("Text") %>'
                                    CommandArgument='<%# Eval("Value") %>' Enabled='<%# Eval("Enabled") %>' CommandName="Paging"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
            </div>
            <script type="text/javascript">
                //                $(document).ready(function () {
                //                    setTimeout(function () { DataLoad() }, 10000);
                //                });

                setTimeout(function () { DataLoad() }, 10000);

                function DataLoad() {


                    var status = $("#<%=hdStatus.ClientID %>").val();
                    if (status == 0) {
                        $("#<%=lnkExpected.ClientID %>").trigger("click");;
                    }
                    else if (status == -1) {
                        $("#<%=lnkTotal.ClientID %>").trigger("click");;
                    }
                    else if (status == 1) {
                        $("#<%=lnkCheckIn.ClientID %>").trigger("click");;
                    }
                    else if (status == 2) {
                        $("#<%=lnkCheckOut.ClientID %>").trigger("click");;
                    }
                }
            </script>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
