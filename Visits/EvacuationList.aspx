<%@ Page Title="" Language="VB" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false" CodeFile="EvacuationList.aspx.vb" Inherits="Visits_EvacuationList" Theme="SvTheme" Culture="auto" UICulture="auto" %>

<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript">


        function pageLoad() {
            HostSearch();
        }


        function HostSearch() {
            var Lang = $("#hfMasterLang").val();
            var AdnocGroupID = $("#<%=ddlCompanyGroup.ClientID%>").val();
            var SectionID = $("#<%=ddlSection.ClientID%>").val();
            var DivisionID = $("#<%=ddlDivisions.ClientID%>").val();
            var UserID ='<%=SmartV.UTILITIES.SessionVariables.LoginUser.ID%>'

            $("#<%= txtHost.ClientID %>").autocomplete({
                minLength: 3,
                source: function (request, response) {
                    $.ajax({
                        url: '<%=ResolveUrl("~/Services/AutoComplete.asmx/HostSearch") %>',
                        data: "{ 'HostName': '" + request.term + "','AdnocGroupID':" + AdnocGroupID + ",'SectionID':" + SectionID + ",'DivisionID':" + DivisionID + ",'UserID':" + UserID + ",'Lang':" + Lang + "}",
                        dataType: "json",
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        success: function (data) {
                            if (data.d.length > 0) {
                                var jsonData = JSON.parse(data.d);
                                response($.map(jsonData, function (item) {
                                    return {
                                        value: item.Keys,
                                        label: item.Values

                                    }
                                }))
                            }
                        },
                        error: function (response) {
                            console.log(response.responseText);
                        },
                        failure: function (response) {
                            console.log(response.responseText);
                        }
                    });
                },

                select: function (event, ui) {
                    var name = ui.item.label.split(" - ");
                    $("#<%=txtHost.ClientID %>").val(name[0]);
                    $("#<%=hfHostID.ClientID %>").val(ui.item.value);


                    //document.getElementsByClassName("ui-autocomplete").style.display = "none"; 
                    return false;
                },
                focus: function (event, ui) {
                    event.preventDefault();
                    var name = ui.item.label.split(" - ");
                    $("#<%=txtHost.ClientID %>").val(name[0]);
                },
                change: function (event, ui) {

                    if (!ui.item) {
                        $("#<%=txtHost.ClientID %>").val('');
                        $("#<%=hfHostID.ClientID %>").val("0");
                    }
                },
                close: function (event, ui) {

                }

            });

        }

        function SelectAllVisitors(objRef) {
            if (objRef.checked) {

                $("#<%=gvEvacuation.ClientID %> input[id*='chkVisitor']:checkbox").attr('checked', true);
            }
            else {
                $("#<%=gvEvacuation.ClientID %> input[id*='chkVisitor']:checkbox").attr('checked', false);
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="upEvacuationList" runat="server">
        <ContentTemplate>
            <div class="row">
                <div class="col-md-12">
                    <uc1:PageHeader ID="PageHeader1" runat="server" />
                </div>
            </div>
            <div class="Svpanel">
                <h3>
                    <a data-toggle="collapse" href="#collapse1" class="collapse-link clearfix">
                        <span class="pull-left">
                            <asp:Label ID="lblSearchTitle" Style="display: inline-block !important; margin: 0px !important;"
                                CssClass="accordionHeader" runat="server" meta:resourcekey="lblSearchTitle"></asp:Label>
                        </span>
                        <span class="pull-right">
                            <i class="fa fa-angle-down"></i>
                        </span>
                    </a>
                </h3>
                <div id="collapse1" class="collapse in">
                    <div class="">
                        <div class="row">
                            <div class="col-md-3">
                                <div class="mar-y10 clearfix">
                                    <div class="pull-left">
                                        <asp:Label ID="lblVisitorStatus" runat="server" Text="<%$Resources:Strings, ComingVisitorStatus %>"></asp:Label>
                                    </div>
                                    <asp:DropDownList ID="ddlVisitorStatus" runat="server" AppendDataBoundItems="True">
                                        <asp:ListItem Text="All" Value="-1" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="Expected Visitor" Value="0"></asp:ListItem>
                                        <asp:ListItem Text="Checked In Visitor" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="Checked Out Visitor" Value="2"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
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
                                    <asp:DropDownList ID="ddlBuilding" runat="server" AutoPostBack="True" AppendDataBoundItems="True">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="mar-y10 clearfix">
                                    <div class="pull-left">
                                        <asp:Label ID="lblFloor" runat="server" Text="<%$Resources:Strings, Floor %>"></asp:Label>
                                    </div>
                                    <asp:DropDownList ID="ddlFloor" runat="server" AppendDataBoundItems="True">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="mar-y10 clearfix">
                                    <div class="pull-left">
                                        <asp:Label ID="lblSection" runat="server" Text="<%$Resources:Strings, Function %>"></asp:Label>
                                    </div>
                                    <asp:DropDownList ID="ddlSection" runat="server" AutoPostBack="True" AppendDataBoundItems="True"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-md-3">
                                <div class="mar-y10 clearfix">
                                    <div class="pull-left">
                                        <asp:Label ID="lblDivisions" runat="server" Text="<%$Resources:Strings, Division %>"></asp:Label>
                                    </div>
                                    <asp:DropDownList ID="ddlDivisions" runat="server" AppendDataBoundItems="True" AutoPostBack="true"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="mar-y10 clearfix">
                                    <div class="pull-left">
                                        <asp:Label ID="lblHost" runat="server" Text="<%$Resources:Strings, Host %>"></asp:Label>
                                    </div>
                                    <asp:TextBox ID="txtHost" runat="server"></asp:TextBox>
                                    <asp:HiddenField ID="hfHostID" runat="server" Value="0" />
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="mar-y10 clearfix">
                                    <asp:Label ID="lblVisitorName" runat="server" CssClass="titletxtblack" Text="<%$Resources:Strings, VisitorName %>"></asp:Label>
                                    <asp:TextBox ID="txtVisitorName" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="mar-y10 clearfix">
                                    <asp:Label ID="lblVisitorEmail" runat="server" Text="<%$Resources:Strings, Email %>"></asp:Label>
                                    <asp:TextBox ID="txtVisitorEmail" runat="server"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-md-3">
                                <div class="mar-y10 clearfix">
                                    <asp:Label ID="lblIDNo" runat="server" CssClass="titletxtblack" Text="<%$Resources:Strings, DocumentNo %>"></asp:Label>
                                    <asp:TextBox ID="txtIDNo" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="mar-y10 clearfix">
                                    <asp:Label ID="lblCardNo" runat="server" CssClass="titletxtblack" Text="<%$Resources:Strings, CardNo %>"></asp:Label>
                                    <asp:TextBox ID="txtCardNo" runat="server" onkeyup="QrRead();"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="mar-y10 clearfix">
                                    <asp:Label ID="lblVisitNo" runat="server" CssClass="titletxtblack" Text="<%$Resources:Strings, VisitNo %>"></asp:Label>
                                    <asp:TextBox ID="txtVisitNo" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="mar-y10 clearfix">
                                    <asp:Label ID="lblAccessCardNo" runat="server" CssClass="titletxtblack" Text="<%$Resources:Strings, AccessCardNo %>"></asp:Label>
                                    <asp:TextBox ID="txtAccessCardNo" runat="server"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-4">
                                <asp:Button ID="btnSearch" runat="server" SkinID="Search" CssClass="btn btn-primary" Text="<%$Resources:Strings, btnSearch %>" Style="margin-top: 28px;" />
                                <asp:Button ID="btnExcel" runat="server" SkinID="Excel" CssClass="btn btn-primary" Text="<%$Resources:Strings, lblExportToExcel %>" Style="margin-top: 28px;" />
                                <asp:Button ID="btnNotification" runat="server" SkinID="Excel" CssClass="btn btn-primary" Text="<%$Resources:Strings, SendNotifications %>" Style="margin-top: 28px;" />

                            </div>
                        </div>
                    </div>
                </div>

            </div>
            <div>
                <div class="table-responsive coloricon visit-table-block">
                    <asp:GridView ID="gvEvacuation" runat="server" AutoGenerateColumns="False" CssClass="mGrid"
                        AllowSorting="true" Width="100%">
                        <Columns>

                            <asp:BoundField DataField="Visit_No" SortExpression="Visit_No" HeaderText="<%$Resources:Strings, VisitNo %>" />
                            <asp:BoundField DataField="VisitorName" SortExpression="VisitorName" HeaderText="<%$Resources:Strings, VisitorName %>" />
                            <asp:BoundField DataField="Email" SortExpression="Email" HeaderText="<%$Resources:Strings, Email %>" />
                            <asp:BoundField DataField="MobileNo" SortExpression="MobileNo" HeaderText="<%$Resources:Strings, MobileNo %>" />
                            <asp:BoundField DataField="DocumentNo" SortExpression="DocumentNo" HeaderText="<%$Resources:Strings, DocumentNo %>" />
                            <asp:BoundField DataField="CompanyName" SortExpression="CompanyName" HeaderText="<%$Resources:Strings, Company %>" />
                            <asp:TemplateField SortExpression="Host_UserName" HeaderText="<%$Resources:Strings, Host %>">
                                <ItemTemplate>
                                    <%#Eval("Host_UserName") & " - " & Eval("SectionName")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField SortExpression="FloorName" HeaderText="<%$Resources:Strings, MeetingRooms %>">
                                <ItemTemplate>
                                    <%#Eval("BuildingName") & " - " & Eval("FloorName") & " - " & Eval("MeetingLocation") %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="CompanyGroupName" SortExpression="CompanyGroupName" HeaderText="<%$Resources:Strings, Groups %>" />
                            <asp:BoundField DataField="Schedule_From_Date" SortExpression="Schedule_From_Date" HeaderText="<%$Resources:Strings, FromDate %>" DataFormatString="{0:dd/MM/yyyy}" />
                            <asp:BoundField DataField="Appt_ArrivalTime" SortExpression="Appt_ArrivalTime" HeaderText="<%$Resources:Strings, FromTime %>" />
                            <asp:BoundField DataField="Appt_DepartureTime" SortExpression="Appt_DepartureTime" HeaderText="<%$Resources:Strings, ToTime %>" />
                            <asp:BoundField DataField="CheckIn_DateTime" SortExpression="CheckIn_DateTime" HeaderText="<%$Resources:Strings, CheckInTime %>" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" />
                            <asp:BoundField DataField="CheckOut_DateTime" SortExpression="CheckOut_DateTime" HeaderText="<%$Resources:Strings, CheckOutTime %>" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" />
                            <asp:TemplateField HeaderText="<%$Resources:Strings, AccessCardNo %>">
                                <ItemTemplate>
                                    <%#IIf(Eval("IsVisitorCardUsed") = 1, Eval("CardNo"), Eval("QRID")) %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Image ID="imgVisitor" runat="server" CssClass="pro_img1" />
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                        <EmptyDataTemplate>
                            <div class="no-notification">
                                <asp:Label ID="Label1" runat="server" Text="<%$ Resources:Strings,NoData %>"></asp:Label>
                            </div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                    <asp:Repeater ID="rptPager" runat="server">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkPage" runat="server" CssClass="PagerStyler" Text='<%#Eval("Text") %>'
                                CommandArgument='<%# Eval("Value") %>' Enabled='<%# Eval("Enabled") %>'></asp:LinkButton>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExcel" />
        </Triggers>
    </asp:UpdatePanel>


</asp:Content>
