<%@ Page Title="" Language="VB" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false" CodeFile="VisitsFollowup.aspx.vb" Inherits="VIP_VisitsFollowup" Theme="SvTheme" Culture="auto"
    UICulture="auto" %>

<%@ Register Src="~/UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript">

        function ShowFromDatePopup() {
            $find("<%= txtFromDate.ClientID %>").showPopup();
        }

        function ShowToDatePopup() {
            $find("<%= txtToDate.ClientID %>").showPopup();
        }


        function SetVisitTime() {
            VisitTime = $("#hfStartVisitHour").val();

            $("#txtVisitTime").timepicker({

                "step": $("#hfVisitInterval").val(),
                "minTime": VisitTime,
                "maxTime": $("#hfEndVisitHour").val(),
                'timeFormat': 'h:i A'
            });

            $("#txtLeaveTime").timepicker({
                "step": $("#hfVisitInterval").val(),
                "minTime": VisitTime,
                "maxTime": $("#hfEndVisitHour").val(),
                'timeFormat': 'h:i A'
            });
        }





    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <uc1:PageHeader ID="PageHeader1" runat="server" />
    <!--search panel -->
    <asp:UpdatePanel ID="upSearch" runat="server">
        <ContentTemplate>
            <div class="Svpanel">
                <h3>
                    <a data-toggle="collapse" href="#collapse1" class="collapse-link clearfix">
                        <span class="pull-left">
                            <asp:Label CssClass="accordionHeader" ID="lblSearchTitle" runat="server"   Text="<%$Resources:Strings, lblSearchTools %>" ></asp:Label>
                        </span>
                        <span class="pull-right">
                            <i class="fa fa-angle-down"></i>
                        </span>
                    </a>
                </h3>
                <div id="collapse1" class="collapse in">
                    <div class="">
                        <div class="row">
                            <div class="col-md-6">
                                <div class="mar-y10 clearfix">
                                    <asp:Label ID="lblHost" runat="server" meta:resourcekey="lblHost"></asp:Label>
                                    <asp:DropDownList ID="ddlHost" runat="server" AppendDataBoundItems="True">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="mar-y10 clearfix">
                                    <asp:Label ID="lblAppNo" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lbvoucherNoResource1"></asp:Label>
                                    <asp:TextBox ID="txtAppNo" runat="server" TabIndex="1" CssClass="txtbox" meta:resourcekey="txtAppNoResource1"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-md-3">
                                <div class="mar-y10 clearfix">
                                    <asp:Label ID="lblFromDate" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblFromDate"></asp:Label>
                                    <asp:Label ID="lblFromDateFormat" runat="server" SkinID="help1">dd/mm/yyyy</asp:Label>
                                    <Telerik:RadDatePicker ID="txtFromDate" runat="server" TabIndex="1" MinDate="1900-01-01" Calendar-FirstDayOfWeek="Monday">
                                        <Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" ViewSelectorText="x">
                                            <SpecialDays>
                                                <Telerik:RadCalendarDay Repeatable="Today">
                                                    <ItemStyle CssClass="rcToday" />
                                                </Telerik:RadCalendarDay>
                                            </SpecialDays>
                                        </Calendar>
                                        <DatePopupButton ImageUrl="" HoverImageUrl="" TabIndex="1"></DatePopupButton>
                                        <DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" TabIndex="1">
                                            <ClientEvents OnFocus="ShowFromDatePopup" />
                                        </DateInput>
                                    </Telerik:RadDatePicker>
                                </div>
                            </div>
                              <div class="col-md-3">
                                <div class="mar-y10 clearfix">
                                    <asp:Label ID="lblVisitTime" runat="server" meta:resourcekey="lblVisitTime"></asp:Label>
                                    <div class="clear">
                                    </div>
                                    <div class="arrowico">
                                        <asp:TextBox ID="txtVisitTime" runat="server" ClientIDMode="Static"></asp:TextBox>
                                    </div>
                                    <asp:RegularExpressionValidator ID="revVisitTime" runat="server" ControlToValidate="txtVisitTime"
                                        ValidationExpression="^(1[0-2]|0[1-9]):[0-5][0-9]\040(AM|PM)$" Display="None"
                                        SetFocusOnError="True" ValidationGroup="SaveVisit" meta:resourcekey="revVisitTimeResource1"></asp:RegularExpressionValidator>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="mar-y10 clearfix">
                                    <asp:Label ID="lblToDate" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblToDate"></asp:Label>
                                    <asp:Label ID="lblToDateFormat" runat="server" SkinID="help1">dd/mm/yyyy</asp:Label>
                                    <Telerik:RadDatePicker ID="txtTodate" runat="server" TabIndex="1" MinDate="1900-01-01" Calendar-FirstDayOfWeek="Monday">
                                        <Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" ViewSelectorText="x">
                                            <SpecialDays>
                                                <Telerik:RadCalendarDay Repeatable="Today">
                                                    <ItemStyle CssClass="rcToday" />
                                                </Telerik:RadCalendarDay>
                                            </SpecialDays>
                                        </Calendar>
                                        <DatePopupButton ImageUrl="" HoverImageUrl="" TabIndex="1"></DatePopupButton>
                                        <DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" TabIndex="1">
                                            <ClientEvents OnFocus="ShowToDatePopup" />
                                        </DateInput>
                                    </Telerik:RadDatePicker>
                                </div>
                            </div>
                          
                            <div class="col-md-3">
                                <div class="mar-y10 clearfix">
                                    <asp:Label ID="lblLeaveTime" runat="server" meta:resourcekey="lblLeaveTime"></asp:Label>
                                    <div class="clear">
                                    </div>
                                    <div class="arrowico">
                                        <asp:TextBox ID="txtLeaveTime" runat="server" ClientIDMode="Static"></asp:TextBox>
                                    </div>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtLeaveTime"
                                        ValidationExpression="^(1[0-2]|0[1-9]):[0-5][0-9]\040(AM|PM)$" Display="None"
                                        SetFocusOnError="True" ValidationGroup="SaveVisit" meta:resourcekey="revVisitTimeResource1"></asp:RegularExpressionValidator>
                                </div>
                            </div>
                        </div>
                        <div class="row">

                            <div class="col-xs-12 no-space mar-p-top-30">
                                <div class="mar-y10 clearfix">
                                    <asp:Label ID="Label2" runat="server" Text="&nbsp;"> </asp:Label>
                                    <asp:Button ID="imgSearch" runat="server" ValidationGroup="VoucherSet" CausesValidation="false"
                                        TabIndex="2" SkinID="search" Text="<%$ Resources:Strings,btnSearch %>" />
                                </div>
                            </div>
                        </div>
                        <div class="clear">
                        </div>
                    </div>
                </div>
            </div>
            <!--inbox-->
            <div class="no-mar">
                <div class="row">
                    <div class="col-lg-2 col-md-3 col-sm-4 col-xs-12">
                        <div class="Svpanel clearfix pad-y0  mar-0-l10">
                            <div class="leftinbox">
                                <div class="inbox-head">
                                    <!-- <asp:Label ID="Label1" runat="server" Text="FOLDERS"></asp:Label> -->
                                    <div class="heading-corresponding">
                                        <div class="clearfix">
                                            <div class="pull-left">
                                                <asp:Label ID="Label19" runat="server" Text="<%$ Resources:Strings,Total %>"></asp:Label>
                                                <asp:Label ID="lblAppCount" runat="server" Text="0"></asp:Label>
                                            </div>
                                            <div class="pull-right">
                                                <div class="refresh-btn">
                                                    <asp:ImageButton ID="btnRefresh" runat="server" ImageUrl="~/assets/img/refreshico.png" Width="20" Style="margin: 5px 0 0 0;" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="inbox">
                                    <asp:Label ID="Label3" runat="server" Text="<%$Resources:Strings, Inbox %>" ></asp:Label>
                                    <asp:Label ID="lblInboxCount" runat="server" Text="0"></asp:Label>
                                    <div class="clear"></div>
                                    <div class="inbox-application">
                                        <div id="divNew" runat="server" class="new-application bg1">
                                            <asp:LinkButton ID="lnkInboxNewApplication" runat="server" Text="<%$Resources:Strings, NewApp %>"></asp:LinkButton>
                                            <asp:Label ID="lblInboxNewApplicationCount" runat="server" Text="0"></asp:Label>
                                        </div>
                                        <div id="divPending" runat="server" class="new-application bg3">
                                            <asp:LinkButton ID="lnkApprovalPending" runat="server" Text="<%$Resources:Strings, PendingApp %>"></asp:LinkButton>
                                            <asp:Label ID="lblApprovalPendingCount" runat="server" Text="0"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                                <div class="newrequest">
                                    <asp:Label ID="lblNewRequest" runat="server" Text="<%$Resources:Strings, ActionHistory %>"></asp:Label>
                                    <asp:Label ID="lblNewRequestCount" runat="server" Text="0"></asp:Label>
                                    <div class="clear"></div>
                                    <div class="newrequest-application ">
                                        <div id="divApproved" runat="server" class="newrequest-box bg1">
                                            <asp:LinkButton ID="lnkApproved" runat="server" Text="<%$Resources:Strings, ApprovedApp %>"></asp:LinkButton>
                                            <asp:Label ID="lblApprovedCount" runat="server" Text="0"></asp:Label>
                                        </div>
                                        <div id="divReject" runat="server" class="newrequest-box bg2">
                                            <asp:LinkButton ID="lnkRejected" runat="server" Text="<%$Resources:Strings, RejectedApp %>"></asp:LinkButton>
                                            <asp:Label ID="lblRejectedCount" runat="server" Text="0"></asp:Label>
                                        </div>
                                        <div id="divCancelled" runat="server" class="newrequest-box bg3">
                                            <asp:LinkButton ID="lnkCancelled" runat="server" Text="<%$Resources:Strings, CancelledApp %>"></asp:LinkButton>
                                            <asp:Label ID="lblCancelledCount" runat="server" Text="0"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-10 col-md-9 col-sm-8 col-xs-12">

                        <div class="mar-0">
                            <div class="table-responsive coloricon  visit-table-block minus-table-block">
                                <asp:GridView ID="gvVisit" runat="server" AutoGenerateColumns="False" CssClass="mGrid" AllowSorting="true" Width="100%">
                                    <Columns>
                                        <asp:TemplateField HeaderText="#" Visible="false">
                                            <ItemTemplate>
                                                <%#Container.DataItemIndex + 1%>
                                            </ItemTemplate>
                                            <HeaderStyle />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField meta:resourcekey="gvAppNo" SortExpression="AppNo">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnAppNo" runat="server" CommandArgument='<%#Eval("AppNo") %>' CommandName="AppNo" Text='<%#Eval("AppNo") %>'></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField meta:resourcekey="gvVisitStatusName" SortExpression="VisitStatusName">
                                            <ItemTemplate>
                                                <div class='<%#Eval("TextCss") %>'>
                                                    <asp:Label ID="lblVisitStatus" runat="server" Style="font-weight: 600" Text='<%#Eval("VisitStatusName") %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="MeetingReason" meta:resourcekey="gvMeetingReason" SortExpression="MeetingReason" />
                                        <asp:TemplateField meta:resourcekey="gvVisitDate" SortExpression="ArrivalDate">
                                            <ItemTemplate>
                                                <div class="date-time date-time-calander">
                                                    <span class="SVlabel">
                                                        <%#CDate(Eval("ArrivalDate")).ToString("dd/MM/yyyy")%>
                                                    </span>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField meta:resourcekey="gvTime" SortExpression="ArrivalTime">
                                            <ItemTemplate>
                                                <div class="date-time">
                                                    <span class="SVlabel">
                                                        <%#Eval("ArrivalTime") & " - " & Eval("DepartureTime")%>
                                                    </span>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField meta:resourcekey="gvHost" SortExpression="HostFullName">
                                            <ItemTemplate>
                                                <div class="h-truncate" title='<%#Eval("HostFullName") %>'>

                                                    <%#Eval("HostFullName") %>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="FocalPointName" meta:resourcekey="gvFocalPoint" SortExpression="FocalPointName" />
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <table border="0" cellpadding="1" cellspacing="1">
                                                    <tr>
                                                        <td class="colorlist">
                                                            <asp:ImageButton ID="btnCancelConfirm" runat="server" ImageUrl="~/UserControls/img/cancel.png" ToolTip="Cancel" ImageAlign="AbsMiddle" OnClientClick=<%# String.Format("return ShowConfirm(this, '{0}')", IIf(Lang = 0, Messages.CancelAppConfirmEn, Messages.CancelAppConfirmAr)) %> />
                                                            <asp:Button ID="btnCancel" runat="server" data-cancel="cancel" CommandArgument='<%#Eval("AppNo") %>' CommandName="CancelApp" Style="display: none;" CausesValidation="false" />
                                                        </td>
                                                        <td class="colorlist">
                                                            <asp:ImageButton ID="btnEdit" runat="server" CommandArgument='<%#Eval("AppNo") %>'
                                                                CommandName="Upd" ImageAlign="AbsMiddle" ImageUrl="~/UserControls/img/edit.png"
                                                                meta:resourcekey="btnEdit" OnClientClick=<%#IIf(Eval("MapStatusID") = 9, "return ShowConfirm(this, 'By selecting Edit, your current visit request will be withdrawn until you reapprove the visit.')", "return true;")  %> />
                                                            <asp:ImageButton ID="btnUpdate" runat="server" CommandArgument='<%#Eval("AppNo") %>' CommandName="Upd" data-cancel="cancel" Style="display: none;" />
                                                        </td>
                                                        <td class="colorlist">
                                                            <asp:ImageButton ID="btnView" runat="server" CssClass="Imagebtn" ImageUrl="~/UserControls/img/View.png" meta:resourcekey="btnView" CommandName="View" CommandArgument='<%#Eval("AppNo") %>' />
                                                        </td>
                                                        <td class="colorlist">
                                                            <asp:ImageButton ID="imgDelete" runat="server" CausesValidation="false" CssClass="Imagebtn"
                                                                ImageAlign="AbsMiddle" ImageUrl="~/UserControls/img/deleten.png" OnClientClick=<%# String.Format("return ShowConfirm(this, '{0}')", IIf(Lang = 0, Messages.DeleteVisitWithAllRelationDataEn, Messages.DeleteVisitWithAllRelationDataAr)) %> />
                                                            <asp:Button ID="btnDel" runat="server" CausesValidation="false" CommandArgument='<%# Eval("AppNo") %>' CommandName="Del" data-cancel="cancel" Style="display: none;" />
                                                        </td>
                                                        <td class="colorlist colornoti">
                                                            <asp:ImageButton ID="ImageViewVisitors" runat="server" CommandArgument='<%#Eval("AppNo") %>'
                                                                CommandName="ViewVisitors" ImageAlign="AbsMiddle" ImageUrl="~/UserControls/img/users.png"
                                                                ToolTip="View Visitor" />
                                                            <asp:Label ID="lblVisitorsCount" runat="server" Text='<%#Eval("VisitorsCount")%>'
                                                                ToolTip="Visitor Count"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                                <asp:HiddenField ID="hfMapStatusID" runat="server" Value='<%#Eval("MapStatusID") %>' />
                                                <asp:HiddenField ID="hfCreatedID" runat="server" Value='<%#Eval("CreatedID") %>' />
                                                <asp:HiddenField ID="hfVisitDate" runat="server" Value='<%#Eval("ArrivalDate") %>' />

                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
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
                                            CommandArgument='<%# Eval("Value") %>' Enabled='<%# Eval("Enabled") %>' CommandName="Paging"></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:Repeater>
                                <div class="visitorsdidemenu">
                                    <div id="mySidenav" class="sidenav animated fadeInRight">
                                        <div class="positionhead">
                                            <asp:Label ID="Label5" runat="server" Text="Visitors"></asp:Label>
                                        </div>
                                        <a class="closebtn" href="javascript:void(0)" onclick="closeNav()">×</a>
                                        <asp:DataList ID="dlVisitors" runat="server" ItemStyle-CssClass="col-md" RepeatColumns="2"
                                            RepeatLayout="Flow" Width="100%">
                                            <ItemTemplate>
                                                <div class="visitordetailspopup">
                                                    <div class="popuppropic">
                                                        <img src="../assets/img/profileImg.jpg" />
                                                    </div>
                                                    <div class="popupdetails">
                                                        <span>
                                                            <%#Eval("Name")%>
                                                        </span><span>
                                                            <%#Eval("Company")%></span>

                                                    </div>
                                                </div>
                                            </ItemTemplate>
                                        </asp:DataList>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>

    </asp:UpdatePanel>
    <script>
        $(document).ready(function () {
            SetVisitTime();
        });

        function pageLoad() {
            SetVisitTime();
        }
        function openNav() {
            document.getElementById("mySidenav").style.width = "300px";
            document.getElementById("mySidenav").style.boxShadow = "#828282 9px 26px 12px 13px";
            document.getElementById("mySidenav").style.padding = "40px 6px 0 10px";
        }

        function closeNav() {
            document.getElementById("mySidenav").style.width = "0";
            document.getElementById("mySidenav").style.padding = "0";
            document.getElementById("mySidenav").style.boxShadow = "none";

        }
    </script>

</asp:Content>

