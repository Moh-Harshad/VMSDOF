<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master"
    AutoEventWireup="false" CodeFile="ApplicationSetup.aspx.vb" Inherits="Admin_ApplicationSetup"
    Culture="auto" meta:resourcekey="PageResource1" UICulture="auto" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../Scripts/jquery-2.1.4.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#txtStartVisitHour").timepicker({
                "step": 60,
                'timeFormat': 'h:i A'
            });
            $("#txtEndVisitHour").timepicker({
                "step": 60,
                'timeFormat': 'h:i A'
            });
            $("#txtCutOfTime").timepicker({
                "step": 60,
                'timeFormat': 'h:i A'
            });
        });

        function pageLoad() {
            $("#txtStartVisitHour").timepicker({
                "step": 60,
                'timeFormat': 'h:i A'
            });
            $("#txtEndVisitHour").timepicker({
                "step": 60,
                'timeFormat': 'h:i A'
            });
            $("#txtCutOfTime").timepicker({
                "step": 30,
                'timeFormat': 'h:i A'
            });
        }


        function compareTime(sender, args) {

            var mode1 = $("#txtStartVisitHour").val().split(" ")[1];
            var mode2 = $("#txtEndVisitHour").val().split(" ")[1];
            var visitTime = $("#txtStartVisitHour").val().split(" ")[0];
            var leaveTime = $("#txtEndVisitHour").val().split(" ")[0];
            var StartHourVisitTime = parseInt($("#txtStartVisitHour").val().split(":")[0]);
            var EndHourVisitTime = parseInt($("#txtEndVisitHour").val().split(":")[0]);

            if (mode1 == "PM") {
                if (StartHourVisitTime === 12) {
                    visitTime = StartHourVisitTime + ":" + visitTime.split(":")[1];
                }
                else {
                    visitTime = (parseInt(visitTime.split(":")[0]) + 12) + ":" + visitTime.split(":")[1];
                }
            }
            if (mode2 == "PM") {
                if (EndHourVisitTime === 12) {
                    leaveTime = EndHourVisitTime + ":" + leaveTime.split(":")[1];
                }
                else {
                    leaveTime = (parseInt(leaveTime.split(":")[0]) + 12) + ":" + leaveTime.split(":")[1];
                }

            }
            //new Date(year, month, day, hours, minutes, seconds, milliseconds)
            var starttime = new Date(0, 0, 0, visitTime.split(":")[0], visitTime.split(":")[1]);
            var endtime = new Date(0, 0, 0, leaveTime.split(":")[0], leaveTime.split(":")[1]);
            if (endtime > starttime) {
                args.IsValid = true;
            }
            else {
                args.IsValid = false;
            }
        }

    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:PageHeader ID="PageHeader1" runat="server" />
    <asp:UpdatePanel ID="upSettings" runat="server">
        <ContentTemplate>
            <div class="Svpanel">
                <div class="row">
                    <div class="col-md-4">
                        <div class="pull-left">
                            <asp:Label ID="lblGroupName" runat="server" Text="<%$Resources:Strings, Groups %>"></asp:Label>
                        </div>
                        <asp:DropDownList ID="ddlGroup" runat="server" AutoPostBack="True" AppendDataBoundItems="True" ClientIDMode="Static">
                        </asp:DropDownList>

                    </div>
                </div>
                <div class="pad-y10"></div>
                <div class="row">
                    <div class="col-md-12">
                        <AjaxToolkit:TabContainer ID="TabContainer1" runat="server" Width="100%" TabStripPlacement="Top"
                            ScrollBars="None" UseVerticalStripPlacement="false" VerticalStripWidth="120px"
                            CssClass="MyTabStyle" ActiveTabIndex="0">
                            <AjaxToolkit:TabPanel ID="TabPanel1" runat="server" Enabled="true" ScrollBars="Auto"
                                OnDemandMode="Once" TabIndex="0">
                                <HeaderTemplate>
                                    <table>
                                        <tr class="fa fa-file-o">
                                            <td style="display: inline-block">
                                                <asp:Label ID="lblCompanyDetails" runat="server" CssClass="titletxtblack" meta:resourcekey="lblCompanyDetailsResource1"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ContentTemplate>
                                    <%--<asp:UpdatePanel ID="upCompanyDetails" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>--%>
                                    <div class="">
                                        <div class="row">
                                            <div class="col-md-6">
                                                <asp:Label ID="lblEnglishName" runat="server" CssClass="normaltxt" Text="Organization English Name"
                                                    meta:resourcekey="lblEnglishNameResource1"></asp:Label>
                                                <asp:TextBox ID="txtCompanyName" runat="server" meta:resourcekey="txtCompanyNameResource1"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="*"
                                                    ControlToValidate="txtCompanyName" Display="Dynamic" SetFocusOnError="True" ValidationGroup="SaveAppSettings"></asp:RequiredFieldValidator>
                                            </div>
                                            <div class="col-md-6">
                                                <asp:Label ID="lblArabicName" runat="server" CssClass="normaltxt" Text="Organization Arabic Name"
                                                    meta:resourcekey="lblArabicNameResource1"></asp:Label>
                                                <asp:TextBox ID="txtCompanyArabName" runat="server" meta:resourcekey="txtCompanyArabNameResource1"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="*"
                                                    ControlToValidate="txtCompanyArabName" Display="Dynamic" SetFocusOnError="True"
                                                    ValidationGroup="SaveAppSettings"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <%-- <div class="row">
                                            <div class="col-md-6">
                                                <asp:Label ID="lblVideoPath" runat="server" CssClass="normaltxt" meta:resourcekey="lblVideoPath"></asp:Label>
                                                <asp:TextBox ID="txtVideoPath" runat="server"></asp:TextBox>
                                            </div>
                                        </div>--%>
                                        <div class="row">
                                            <div class="col-md-6">
                                                <asp:Button ID="btnSaveCompanyDetails" SkinID="Save" runat="server" CssClass="button"
                                                    meta:resourcekey="btnSaveResource1" ValidationGroup="SaveAppSettings" />

                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                                <%-- </asp:UpdatePanel>

                        </ContentTemplate>--%>
                            </AjaxToolkit:TabPanel>
                            <AjaxToolkit:TabPanel ID="TabPanel2" runat="server" Enabled="true" ScrollBars="Auto"
                                OnDemandMode="Once" TabIndex="0">
                                <HeaderTemplate>
                                    <table>
                                        <tr>
                                            <td class="fa fa-clock-o">
                                                <asp:Label ID="lblTimeInternalSettings" runat="server" CssClass="titletxtblack" meta:resourcekey="lblTimeInternalSettingsResource1"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ContentTemplate>
                                    <%-- <asp:UpdatePanel ID="upTimeSettings" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>--%>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <asp:Label ID="lblVisitInterval" runat="server" CssClass="normaltxt" meta:resourcekey="lblVisitIntervalResource1"></asp:Label>
                                            <asp:TextBox ID="txtVisitInterval" runat="server" ></asp:TextBox>
                                            <asp:CompareValidator ID="CompareValidator1" runat="server" ErrorMessage="*" ControlToValidate="txtVisitInterval"
                                                Display="Dynamic" Operator="DataTypeCheck" SetFocusOnError="True" Type="Integer"
                                                ValidationGroup="SaveTimeSettings"></asp:CompareValidator>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="*"
                                                ControlToValidate="txtVisitInterval" Display="Dynamic" SetFocusOnError="True"
                                                ValidationGroup="SaveTimeSettings"></asp:RequiredFieldValidator>
                                        </div>
                                        <div class="col-md-3">
                                            <asp:Label ID="lblVisitTime" runat="server" CssClass="normaltxt" meta:resourcekey="lblVisitTimeResource1"></asp:Label>
                                            <asp:TextBox ID="txtVisitTime" runat="server" ></asp:TextBox>
                                            <asp:CompareValidator ID="CompareValidator2" runat="server" ErrorMessage="*" ControlToValidate="txtVisitTime"
                                                Display="Dynamic" Operator="DataTypeCheck" SetFocusOnError="True" Type="Integer"
                                                ValidationGroup="SaveTimeSettings"></asp:CompareValidator>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="*"
                                                ControlToValidate="txtVisitTime" Display="Dynamic" SetFocusOnError="True" ValidationGroup="SaveTimeSettings"></asp:RequiredFieldValidator>
                                        </div>
                                        <div class="col-md-3">
                                            <asp:Label ID="lblStartVisitHour" runat="server" CssClass="normaltxt" meta:resourcekey="lblStartVisitHour"></asp:Label>
                                            <asp:TextBox ID="txtStartVisitHour" runat="server" placeholder="HH:MM AM/PM"
                                                onkeydown="return false;" ClientIDMode="Static"></asp:TextBox>
                                            <asp:RegularExpressionValidator ID="revVisitTime" runat="server" ErrorMessage="*"
                                                ControlToValidate="txtStartVisitHour" ValidationExpression="^(1[0-2]|0[1-9]):[0-5][0-9]\040(AM|PM)$"
                                                Display="Dynamic" SetFocusOnError="True" ValidationGroup="SaveTimeSettings" meta:resourcekey="revVisitTimeResource1"
                                                CssClass="mandatory"></asp:RegularExpressionValidator>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*"
                                                ControlToValidate="txtStartVisitHour" Display="Dynamic" SetFocusOnError="True"
                                                ValidationGroup="SaveTimeSettings" CssClass="mandatory"></asp:RequiredFieldValidator>
                                        </div>
                                        <div class="col-md-3">
                                            <asp:Label ID="lblEndVisitHour" runat="server" CssClass="normaltxt" meta:resourcekey="lblEndVisitHour"></asp:Label>
                                            <asp:TextBox ID="txtEndVisitHour" runat="server" placeholder="HH:MM AM/PM"
                                                onkeydown="return false;" ClientIDMode="Static"></asp:TextBox>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="*"
                                                ControlToValidate="txtEndVisitHour" ValidationExpression="^(1[0-2]|0[1-9]):[0-5][0-9]\040(AM|PM)$"
                                                Display="Dynamic" SetFocusOnError="True" ValidationGroup="SaveTimeSettings" meta:resourcekey="revVisitTimeResource1"></asp:RegularExpressionValidator>
                                            <asp:CustomValidator ID="CustomValidator1" runat="server" ErrorMessage="*" ClientValidationFunction="compareTime"
                                                ControlToValidate="txtEndVisitHour" Display="Dynamic" ValidationGroup="SaveTimeSettings"
                                                ValidateEmptyText="True" ForeColor="Red"></asp:CustomValidator>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*"
                                                ControlToValidate="txtEndVisitHour" Display="Dynamic" SetFocusOnError="True"
                                                ValidationGroup="SaveTimeSettings"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="row">

                                        <div class="col-md-3">
                                            <asp:Label ID="lblGP" runat="server" CssClass="normaltxt" meta:resourcekey="lblGP"></asp:Label>
                                            <asp:TextBox ID="txtGP" runat="server" ></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="*"
                                                ControlToValidate="txtGP" SetFocusOnError="True" ValidationGroup="SaveTimeSettings"></asp:RequiredFieldValidator>
                                        </div>
                                        <div class="col-md-3">
                                            <asp:Label ID="lblVehGraceFrom" runat="server" CssClass="normaltxt" meta:resourcekey="lblVehGraceFrom"></asp:Label>
                                            <asp:TextBox ID="txtVehGraceFrom" runat="server" ></asp:TextBox>
                                        </div>
                                        <div class="col-md-3">
                                            <asp:Label ID="lblVehGraceTo" runat="server" CssClass="normaltxt" meta:resourcekey="lblVehGraceTo"></asp:Label>
                                            <asp:TextBox ID="txtVehGraceTo" runat="server" ></asp:TextBox>
                                        </div>
                                        <div class="col-md-3">
                                            <asp:Label ID="lblCutOfTime" runat="server" CssClass="normaltxt" meta:resourcekey="lblCutOfTime"></asp:Label>
                                            <asp:TextBox ID="txtCutOfTime" runat="server" placeholder="HH:MM AM/PM" onkeydown="return false;" ClientIDMode="Static"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">

                                         <div class="col-md-3">
                                            <asp:Label ID="lblMultiVisit" runat="server" CssClass="normaltxt" Text="<%$Resources:Strings, MultiVisit %>"></asp:Label>
                                            <asp:DropDownList ID="ddlMultiVisit" runat="server" AppendDataBoundItems="True">
                                                <asp:ListItem Text="<%$Resources:Strings, No %>" Value="0"></asp:ListItem>
                                                <asp:ListItem Text="<%$Resources:Strings, Yes %>" Value="1"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="row" style="display: none;">
                                        <div class="col-md-4">
                                            <asp:Label ID="lblActive2" runat="server" CssClass="normaltxt" Text="Auto Close Un Closed Visits"
                                                meta:resourcekey="lblActive2Resource1"></asp:Label>
                                            <asp:RadioButtonList ID="rblAutoClose" runat="server" CssClass="normaltxt" RepeatDirection="Horizontal"
                                                AutoPostBack="true" meta:resourcekey="rblAutoCloseResource1">
                                                <asp:ListItem Value="1" meta:resourcekey="ListItemResource5">Yes</asp:ListItem>
                                                <asp:ListItem Value="0" meta:resourcekey="ListItemResource6">No</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>
                                    </div>
                                    <asp:Panel ID="pnlAutoClose" runat="server" Visible="false">
                                        <div class="row">
                                            <div class="col-md-4">
                                                <asp:Label ID="lblAutoCloseVistTime" runat="server" CssClass="normaltxt" meta:resourcekey="lblAutoCloseVistTimeResource1"></asp:Label>
                                                <%-- <Telerik:RadDatePicker ID="dtpAutoCloseVisitTime" runat="server" TabIndex="1" MinDate="1900-01-01"
                                                            Width="120px">
                                                            <Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" ViewSelectorText="x">
                                                                <SpecialDays>
                                                                    <Telerik:RadCalendarDay Repeatable="Today">
                                                                        <ItemStyle CssClass="rcToday" />
                                                                    </Telerik:RadCalendarDay>
                                                                </SpecialDays>
                                                            </Calendar>
                                                            <DatePopupButton ImageUrl="" HoverImageUrl="" TabIndex="1"></DatePopupButton>
                                                            <DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" TabIndex="1">
                                                            </DateInput>
                                                        </Telerik:RadDatePicker>--%>
                                                <Telerik:RadTimePicker ID="time" runat="server">
                                                    <TimeView Interval="01:00:00" runat="server" BorderWidth="0">
                                                    </TimeView>
                                                </Telerik:RadTimePicker>
                                                <asp:RequiredFieldValidator ID="cvAutoClose" runat="server" ErrorMessage="*" ControlToValidate="time"
                                                    SetFocusOnError="True" ValidationGroup="SaveTimeSettings"></asp:RequiredFieldValidator>
                                                <%--  <asp:CompareValidator ID="cvAutoClose" runat="server" ErrorMessage="*"  ControlToValidate="time"
                                                            Display="Dynamic" Operator="DataTypeCheck" SetFocusOnError="True" 
                                                            ValidationGroup="SaveTimeSettings"></asp:CompareValidator>--%>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                    <%--<div class="row">
                                                    <div class="col-md-4">
                                                        <asp:Label ID="lblVisitorPreRegistration" runat="server" CssClass="normaltxt" meta:resourcekey="lblVisitorPreRegistrationResource1"
                                                            Text="Enable Pre-Registration Notification to Visitor"></asp:Label>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <asp:RadioButtonList ID="rbllblVisitorPreRegistration" runat="server" CssClass="normaltxt"
                                                            meta:resourcekey="rbllblVisitorPreRegistrationResource1" RepeatDirection="Horizontal">
                                                            <asp:ListItem meta:resourcekey="ListItemResource9" Value="1">Yes</asp:ListItem>
                                                            <asp:ListItem meta:resourcekey="ListItemResource10" Value="0" Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-md-4">
                                                        <asp:Label ID="lblVisitorCheckInNotification" runat="server" CssClass="normaltxt"
                                                            meta:resourcekey="lblVisitorCheckInNotificationResource1" Text="Enable Visitor Check IN Notification to Host"></asp:Label>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <asp:RadioButtonList ID="rblVisitorCheckInNotification" runat="server" CssClass="normaltxt"
                                                            meta:resourcekey="rblVisitorCheckInNotificationResource1" RepeatDirection="Horizontal">
                                                            <asp:ListItem meta:resourcekey="ListItemResource9" Value="1">Yes</asp:ListItem>
                                                            <asp:ListItem meta:resourcekey="ListItemResource10" Value="0" Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-md-4">
                                                        <asp:Label ID="lblVisitorCheckOutNotification" runat="server" CssClass="normaltxt"
                                                            meta:resourcekey="lblVisitorCheckOutNotificationResource1" Text="Enable Visitor Check OUT Notification to Host"></asp:Label>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <asp:RadioButtonList ID="rblVisitorCheckOutNotification" runat="server" CssClass="normaltxt"
                                                            meta:resourcekey="rblVisitorCheckOutNotificationResource1" RepeatDirection="Horizontal">
                                                            <asp:ListItem meta:resourcekey="ListItemResource9" Value="1">Yes</asp:ListItem>
                                                            <asp:ListItem meta:resourcekey="ListItemResource10" Value="0" Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList>
                                                    </div>
                                                </div>--%>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <asp:Button ID="btnSaveTimeSettings" SkinID="Save" runat="server" CssClass="button"
                                                ValidationGroup="SaveTimeSettings" Text="Save" meta:resourcekey="btnSaveResource1" />
                                        </div>
                                    </div>
                                </ContentTemplate>
                                <%--</asp:UpdatePanel>
                        </ContentTemplate>--%>
                            </AjaxToolkit:TabPanel>
                            <AjaxToolkit:TabPanel ID="TabPanel3" runat="server" Enabled="true" ScrollBars="Auto"
                                OnDemandMode="Once" TabIndex="0">
                                <HeaderTemplate>
                                    <table>
                                        <tr>
                                            <td class="fa fa-info-circle">
                                                <asp:Label ID="lblNotifications" runat="server" CssClass="titletxtblack" meta:resourcekey="lblNotificationsResource1"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ContentTemplate>
                                    <%--<asp:UpdatePanel ID="upNotifications" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>--%>
                                    <div class="application-setup">
                                        <div class="app-card-row">
                                            <asp:Repeater ID="rpTransType" runat="server">
                                                <ItemTemplate>

                                                    <div class="app-card-box">
                                                        <div class="panel panel-default">
                                                            <div class="panel-headingnew">
                                                                <label>
                                                                    <%#Eval("Title") %>
                                                                </label>
                                                                <asp:HiddenField ID="hfTransType" runat="server" Value='<%#Eval("TransType") %>' />
                                                            </div>
                                                            <div class="table-responsive">
                                                                <table class="table table-hover">
                                                                    <asp:Repeater ID="rpActors" runat="server" OnItemDataBound="rpActors_ItemDataBound">
                                                                        <ItemTemplate>
                                                                            <tr>
                                                                                <td>
                                                                                    <%#Eval("Name") %>
                                                                                </td>
                                                                                <td>
                                                                                    <i class="fa fa-mobile" style="font-size: 15pt; color: #00BFFF"></i>
                                                                                    <asp:CheckBox ID="chkSms" runat="server" Text="&nbsp;" />
                                                                                </td>
                                                                                <td>
                                                                                    <span class="glyphicon glyphicon-envelope" style="font-size: 10pt; color: #00BFFF"></span>
                                                                                    <asp:CheckBox ID="chkEmail" runat="server" Text="&nbsp;" />
                                                                                    <asp:HiddenField ID="hfActorID" runat="server" Value='<%#Eval("ActorID") %>' />
                                                                                </td>
                                                                            </tr>
                                                                        </ItemTemplate>
                                                                    </asp:Repeater>
                                                                </table>
                                                            </div>
                                                        </div>
                                                    </div>

                                                </ItemTemplate>

                                            </asp:Repeater>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <asp:Button ID="btnSaveNotifications" SkinID="Save" runat="server" CssClass="button"
                                                Text="Save" meta:resourcekey="btnSaveResource1" />
                                        </div>
                                    </div>
                                </ContentTemplate>
                                <%-- </asp:UpdatePanel>
                        </ContentTemplate>--%>
                            </AjaxToolkit:TabPanel>
                        </AjaxToolkit:TabContainer>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
