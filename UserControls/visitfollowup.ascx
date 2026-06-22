<%@ Control Language="VB" AutoEventWireup="false" CodeFile="visitfollowup.ascx.vb"
    Inherits="UserControls_visitfollowup" %>
<%@ Register Src="PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<%@ Register Src="~/UserControls/VisitTrans.ascx" TagPrefix="uc1" TagName="VisitTrans" %>
<script type="text/javascript">
    $(document).ready(function () {
        SetVisitTime();
    });

    function pageLoad() {
        SetVisitTime();
    }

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
<uc1:PageHeader ID="PageHeader1" runat="server" />
<!--search panel -->
<asp:UpdatePanel ID="upSearch" runat="server">
    <ContentTemplate>

        <div class="Svpanel">
            <h3>
                <a data-toggle="collapse" href="#collapse1" class="collapse-link clearfix">
                    <span class="pull-left">
                        <asp:Label CssClass="accordionHeader" ID="lblSearchTitle" runat="server" Text="<%$Resources:Strings, lblSearchTools %>"></asp:Label>
                    </span>
                    <span class="pull-right">
                        <i class="fa fa-angle-down"></i>
                    </span>
                </a>
            </h3>
            <div id="collapse1" class="collapse in">
                <asp:Panel CssClass="row" runat="server" ID="pnlSection">
                    <div class="col-md-4">
                        <div class="mar-y10">
                            <asp:Label ID="lblSection" runat="server" Text="<%$Resources:Strings, Function %>"></asp:Label>
                            <asp:DropDownList ID="ddlSection" runat="server" AutoPostBack="True" AppendDataBoundItems="True"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="mar-y10">
                            <asp:Label ID="lblDivisions" runat="server" Text="<%$Resources:Strings, Division %>"></asp:Label>
                            <asp:DropDownList ID="ddlDivisions" runat="server" AutoPostBack="true" AppendDataBoundItems="True"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="mar-y10">
                            <asp:Label ID="lblHost" runat="server" Text="<%$Resources:Strings, Host %>"></asp:Label>
                            <asp:DropDownList ID="ddlHost" runat="server" AppendDataBoundItems="True"></asp:DropDownList>
                        </div>
                    </div>

                </asp:Panel>
                <div class="row">
                    <div class="col-md-6">
                        <div class="mar-y10">
                            <asp:Label ID="lblAppNo" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, RequestNo %>"></asp:Label>
                            <asp:TextBox ID="txtAppNo" runat="server" TabIndex="1" CssClass="txtbox"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="mar-y10">
                            <asp:Label ID="lblVisitNo" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, VisitNo %>"></asp:Label>
                            <asp:TextBox ID="txtVisitNo" runat="server" TabIndex="1" CssClass="txtbox"></asp:TextBox>
                        </div>
                    </div>

                </div>
                <div class="row">
                    <div class="col-md-3">
                        <div class="mar-y10">
                            <asp:Label ID="lblFromDate" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, FromDate %>"></asp:Label>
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
                        <div class="mar-y10">
                            <asp:Label ID="lblVisitTime" runat="server" Text="<%$Resources:Strings, FromTime %>"></asp:Label>
                            <div class="clear">
                            </div>
                            <div class="arrowico">
                                <asp:TextBox ID="txtVisitTime" runat="server" ClientIDMode="Static"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="mar-y10">
                            <asp:Label ID="lblToDate" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, Todate %>"></asp:Label>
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
                        <div class="mar-y10">
                            <asp:Label ID="lblLeaveTime" runat="server" Text="<%$Resources:Strings, ToTime %>"></asp:Label>
                            <div class="clear">
                            </div>
                            <div class="arrowico">
                                <asp:TextBox ID="txtLeaveTime" runat="server" ClientIDMode="Static"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-12 no-space mar-p-top-30">
                        <div class="mar-y10">
                            <asp:Label ID="Label2" runat="server" Text="&nbsp;"> </asp:Label>
                            <asp:Button ID="imgSearch" CssClass="mar-top-30" runat="server" CausesValidation="false" TabIndex="2" SkinID="search" Text="<%$ Resources:Strings,btnSearch %>" />
                        </div>
                    </div>
                </div>
            </div>
        </div>


        <!--inbox-->
        <div class="no-mar">
            <div class="row">
                <div class="col-lg-3 col-md-3 col-sm-4 col-xs-12">
                    <div class="Svpanel clearfix pad-y0 mar-0-l10">
                        <div class="leftinbox">
                            <div class="inbox-head">
                                <!--<asp:Label ID="Label1" runat="server" Text="FOLDERS"></asp:Label>-->
                                <div class="heading-corresponding">
                                    <div class="clearfix">
                                        <div class="pull-left">
                                            <asp:Label ID="lblTotal" runat="server" Text="<%$ Resources:Strings,Total %>"></asp:Label>
                                            <asp:Label ID="lblAppCount" runat="server" Text="0"></asp:Label>
                                        </div>
                                        <div class="pull-right">
                                            <asp:ImageButton ID="btnRefresh" runat="server" ImageUrl="~/assets/img/refreshico.png" Width="20" Style="margin: 5px 0 0 0;" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="inbox">
                                <asp:Label ID="Label3" runat="server" Text="<%$Resources:Strings, Inbox %>"></asp:Label>
                                <asp:Label ID="lblInboxCount" runat="server" Text="0"></asp:Label>
                                <div class="clear"></div>
                                <div class="inbox-application">
                                    <div id="divNew" runat="server"  class="new-application bg1">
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
                <div class="col-lg-9 col-md-9 col-sm-8 col-xs-12">



                    <div class="table-responsive coloricon visit-table-block minus-table-block">
                        <asp:GridView ID="gvVisit" runat="server" AutoGenerateColumns="False" CssClass="mGrid" AllowSorting="true" Width="100%">
                            <Columns>
                                <asp:TemplateField HeaderText="#" Visible="false">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex + 1%>
                                    </ItemTemplate>
                                    <HeaderStyle />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="<%$Resources:Strings, RequestNo %>" SortExpression="AppNo">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnAppNo" runat="server" CommandArgument='<%#Eval("AppNo") %>' CommandName="AppNo" Text='<%#Eval("AppNo") %>'></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="<%$Resources:Strings, Status %>" SortExpression="VisitStatusName">
                                    <ItemTemplate>
                                        <div class='<%#Eval("TextCss") %>'>
                                            <asp:Label ID="lblGStatus" runat="server" Text='<%#Eval("VisitStatusName") %>' Style="font-weight: 600"></asp:Label>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="SectionName" HeaderText="<%$Resources:Strings, Function %>" SortExpression="SectionName" Visible="false" />
                                <asp:BoundField DataField="MeetingReason" HeaderText="<%$Resources:Strings, MeetingReason %>" SortExpression="MeetingReason" />
                                <asp:BoundField DataField="Visit_No" HeaderText="<%$Resources:Strings, VisitNo %>" SortExpression="Visit_No" />
                                <asp:TemplateField HeaderText="<%$Resources:Strings, VisitDate %>" SortExpression="Schedule_From_Date">
                                    <ItemTemplate>
                                        <div class="date-time">
                                            <asp:Label ID="lblVisitDate" runat="server" Text='<%#CDate(Eval("Schedule_From_Date")).ToString("dd/MM/yyyy")%>'></asp:Label>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="<%$Resources:Strings, VisitTime %>" SortExpression="VisitTime">
                                    <ItemTemplate>
                                        <div class="date-time date-time-calander">
                                            <asp:Label ID="lblGTime" runat="server" Text='<%#Eval("Appt_ArrivalTime") & " - " & Eval("Appt_DepartureTime")%>'></asp:Label>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <table border="0" class="icons-tables-tr">
                                            <tr>
                                                <td>
                                                    <div class="td-i1">
                                                        <asp:ImageButton ID="btnCancelConfirm" runat="server" ImageUrl="~/UserControls/img/cancel.png" ToolTip="<%$Resources:Strings, Cancel %>" ImageAlign="AbsMiddle" Visible="false" OnClientClick=<%# String.Format("return ShowConfirm(this, '{0}', 'div')", IIf(Lang = 0, Messages.CancelAppConfirmEn, Messages.CancelAppConfirmAr)) %> />
                                                        <asp:Button ID="btnCancel" runat="server" data-cancel="cancel" CommandArgument='<%#Eval("AppNo") %>' CommandName="CancelApp" Style="display: none;" CausesValidation="false" />
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="td-i1">
                                                        <asp:ImageButton ID="btnEdit" runat="server" CommandArgument='<%#Eval("AppNo") %>' CommandName="Upd" ImageAlign="AbsMiddle" ImageUrl="~/UserControls/img/edit.png" ToolTip="<%$Resources:Strings, Edit %>" OnClientClick=<%#IIf(Eval("MapStatusID") = 9, "return ShowConfirm(this, 'By selecting Edit, your current visit request will be withdrawn until you reapprove the visit.')", "return true;")  %> />
                                                        <asp:ImageButton ID="btnUpdate" runat="server" CommandArgument='<%#Eval("AppNo") %>' CommandName="Upd" data-cancel="cancel" Style="display: none;" />
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="td-i1">
                                                        <asp:ImageButton ID="btnView" runat="server" CssClass="Imagebtn" ImageUrl="~/UserControls/img/View.png" ToolTip="<%$Resources:Strings, View %>" CommandName="View" CommandArgument='<%#Eval("AppNo") %>' />
                                                    </div>
                                                </td>
                                                <td>
                                                    <div class="td-i1">
                                                        <asp:ImageButton ID="imgDelete" runat="server" CausesValidation="false" CssClass="Imagebtn" ToolTip="<%$Resources:Strings, Delete %>" ImageAlign="AbsMiddle" ImageUrl="~/UserControls/img/deleten.png" OnClientClick=<%# String.Format("return ShowConfirm(this, '{0}', 'div')", IIf(Lang = 0, Messages.DeleteVisitWithAllRelationDataEn, Messages.DeleteVisitWithAllRelationDataAr)) %> />
                                                        <asp:Button ID="btnDel" runat="server" CausesValidation="false" CommandArgument='<%# Eval("AppNo") %>' CommandName="Del" data-cancel="cancel" Style="display: none;" />
                                                    </div>
                                                </td>
                                                <td class=" colornoti">
                                                    <div class="td-i1">
                                                        <asp:ImageButton ID="ImageViewVisitors" runat="server" CommandArgument='<%#Eval("AppNo") %>' CommandName="ViewVisitors" ImageAlign="AbsMiddle" ImageUrl="~/UserControls/img/users.png" ToolTip="View Visitor" />
                                                        <asp:Label ID="lblVisitorsCount" runat="server" Text='<%#Eval("VisitorsCount")%>' ToolTip="<%$Resources:Strings, Visitors %>"></asp:Label>
                                                    </div>
                                                </td>

                                            </tr>
                                        </table>
                                        <asp:HiddenField ID="hfMapStatusID" runat="server" Value='<%#Eval("MapStatusID") %>' />
                                        <asp:HiddenField ID="hfHost_UserID" runat="server" Value='<%#Eval("Host_UserID") %>' />
                                        <asp:HiddenField ID="hfCreatedUserID" runat="server" Value='<%#Eval("CreatedUserID") %>' />
                                        <asp:HiddenField ID="hfVisitDate" runat="server" Value='<%#Eval("Schedule_From_Date") %>' />
                                        <asp:HiddenField ID="hfVisitType" runat="server" Value='<%#Eval("VTypeid") %>' />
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
                                    <asp:Label ID="Label5" runat="server" Text="<%$Resources:Strings, Visitors %>"></asp:Label>
                                </div>
                                <a class="closebtn" href="javascript:void(0)" onclick="closeNav()">×</a>
                                <ul class="list-inline sidemenu-list-bar clearfix">
                                    <li>
                                        <div class="sidemenu-normal str">
                                            <span></span>
                                            <span><%= GetGlobalResourceObject("Strings", "Normal")%>  </span>
                                        </div>
                                    </li>
                                    <li>
                                        <div class="sidemenu-PendingApproval str">
                                            <span></span>
                                            <span><%= GetGlobalResourceObject("Strings", "PendingApproval")%>  </span>
                                        </div>
                                    </li>
                                    <li>
                                        <div class="sidemenu-CheckOutRejected str">
                                            <span></span>
                                            <span><%= GetGlobalResourceObject("Strings", "CheckOutRejected")%></span>
                                        </div>
                                    </li>
                                    <li>
                                        <div class="sidemenu-FaceVerificationFailed str">
                                            <span></span>
                                            <span><%= GetGlobalResourceObject("Strings", "FaceVerificationFailed")%></span>
                                        </div>
                                    </li>
                                </ul>
                                <asp:DataList ID="dl_Sub" runat="server" ItemStyle-CssClass="col-md" RepeatColumns="2"
                                    RepeatLayout="Flow" Width="100%">
                                    <ItemTemplate>
                                        <div class="visitordetailspopup">
                                            <div class="popuppropic">
                                                <asp:Image ID="imgVisitor" runat="server" />
                                            </div>
                                            <div class="popupdetails">
                                                <span>
                                                    <%#IIf(String.IsNullOrEmpty(Eval("VisitorName").ToString), Eval("Email"), Eval("VisitorName")) %>
                                                </span><span>
                                                    <%#Eval("CompanyName")%></span>
                                                <%--<span><%#Eval("NationalityName")%>
                                                        </span>--%>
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
<script type="text/javascript">
    function CollapseOnload() {
        document.getElementById('collapse1').className = "collapse in";
    }
    function CollapseOnClick() {
        document.getElementById('collapse1').className = "panel-collapse";
    }

</script>
<script type="text/javascript">
    function confirmCancel(ctrl, gvName) {
        var TargetBaseControl = null;
        try {
            //get target base control.
            TargetBaseControl = document.getElementById(gvName);

        }
        catch (err) {
            TargetBaseControl = null;
        }

        if (TargetBaseControl == null) {
            ShowMessage("Select visit request from list", "info");
            return false;
        }

        //get all the control of the type INPUT in the base control.
        var Inputs = TargetBaseControl.getElementsByTagName("input");
        var TargetChildControl = "chkAD";
        for (var n = 0; n < Inputs.length; ++n) {
            if (Inputs[n].type == 'checkbox' && Inputs[n].checked && Inputs[n].id.indexOf(TargetChildControl, 0) >= 0) {
                return ShowConfirm(ctrl, 'Selected visits will be cancelled, continue?');
            }

        }
        ShowMessage("Select visit request from list", "info");
        return false;
    }

</script>
