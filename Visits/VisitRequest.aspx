<%@ Page Title="" Language="VB" MasterPageFile="~/Default/DefaultMaster.master" Theme="SvTheme" Culture="auto" UICulture="auto" AutoEventWireup="false" CodeFile="VisitRequest.aspx.vb" Inherits="Visits_VisitRequest" %>

<%@ Register Src="~/UserControls/VisitTrans.ascx" TagPrefix="uc1" TagName="VisitTrans" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsVisitRequest" runat="server" ShowMessageBox="true" ShowSummary="false" ValidationGroup="SaveVisit" />
            <asp:ValidationSummary ID="vsVisitorSave" runat="server" ShowMessageBox="true" ShowSummary="false" ValidationGroup="SaveVisitor" />
            <div class="pad-130">
                <div class="label-heading-data">
                    <h3>
                        <asp:Label ID="lblHeader" runat="server"></asp:Label>
                    </h3>
                </div>
                <asp:Panel ID="pnlHeader" runat="server" Visible="false">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="Svpanelheadervisit">
                                <div class="row ">
                                    <div class="center-block">
                                        <div class="col-md-12">
                                            <div class="panel-heading table-bordered seashellBG" style="border-bottom: 1px solid #ccc; border-radius: 8px;">
                                                <div class="row border_dot_bottom">
                                                    <div class="col-md-4">
                                                        <div class="clearfix">
                                                            <div class="pull-left b5 r-data">
                                                                <asp:Label ID="lblAppNoTitle" runat="server" Text="<%$Resources:Strings, RequestNo %>"></asp:Label>
                                                            </div>
                                                            <div class="pull-right   r-answer">
                                                                <asp:Label ID="lblAppNoHeader" runat="server" SkinID="bold"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <div class="clearfix">
                                                            <div class="pull-left b5 r-data">
                                                                <asp:Label ID="lblAppDateTitle" runat="server" Text="<%$Resources:Strings, RequestDate %>"></asp:Label>
                                                            </div>
                                                            <div class="pull-right  r-answer">
                                                                <asp:Label ID="lblAppDateHeader" runat="server"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <div class="clearfix">
                                                            <div class="pull-left b5 r-data">
                                                                <asp:Label ID="lblAppStatusTitle" runat="server" Text="<%$Resources:Strings, Status %>"></asp:Label>
                                                            </div>
                                                            <div class="pull-right   r-answer">
                                                                <asp:Label ID="lblAppStatusHeader" runat="server"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row border_dot_bottom">
                                                    <div class="col-md-4">
                                                        <div class="clearfix">
                                                            <div class="pull-left b5 r-data">
                                                                <asp:Label ID="lblHostTitle" runat="server" Text="<%$Resources:Strings, Host %>"></asp:Label>
                                                            </div>
                                                            <div class="pull-right   r-answer">
                                                                <asp:Label ID="lblHostHeader" runat="server"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <div class="clearfix">
                                                            <div class="pull-left b5 r-data">
                                                                <asp:Label ID="lblSectionTitle" runat="server" Text="<%$Resources:Strings, Function %>"></asp:Label>
                                                            </div>
                                                            <div class="pull-right  r-answer">
                                                                <asp:Label ID="lblSectionHeader" runat="server"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <div class="clearfix">
                                                            <div class="pull-left b5 r-data">
                                                                <asp:Label ID="lblDepartmentTitle" runat="server" Text="<%$Resources:Strings, Division %>"></asp:Label>
                                                            </div>
                                                            <div class="pull-right  r-answer">
                                                                <asp:Label ID="lblDepartmentHeader" runat="server"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row ">
                                                    <div class="col-md-4">
                                                        <div class="clearfix">
                                                            <div class="pull-left b5 r-data">
                                                                <asp:Label ID="lblBuildingTitle" runat="server" Text="<%$Resources:Strings, Building %>"></asp:Label>
                                                            </div>
                                                            <div class="pull-right   r-answer">
                                                                <asp:Label ID="lblBuildingHeader" runat="server"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <div class="clearfix">
                                                            <div class="pull-left b5 r-data">
                                                                <asp:Label ID="lblFloorTitle" runat="server" Text="<%$Resources:Strings, Floor %>"></asp:Label>
                                                            </div>
                                                            <div class="pull-right  r-answer">
                                                                <asp:Label ID="lblFloorHeader" runat="server"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <div class="clearfix">
                                                            <div class="pull-left b5 r-data">
                                                                <asp:Label ID="lblRoomTitle" runat="server" Text="<%$Resources:Strings, MeetingLocation %>"></asp:Label>
                                                            </div>
                                                            <div class="pull-right  r-answer">
                                                                <asp:Label ID="lblRoomHeader" runat="server"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="btn_close12">
                                            <asp:HyperLink ID="btnBack" runat="server">
                                                <img src="../Images/Icons/close.png" runat="server" id="lnkBack" />
                                            </asp:HyperLink>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>

                <div class="Svpanel">

                    <h3 class="clearfix" data-toggle="collapse" data-target="#rt01">
                        <span class="pull-left">
                            <i class="fa fa-file-text-o fa-fw" aria-hidden="true"></i>
                            <asp:Label ID="lblVisitDetails" runat="server" Text="<%$Resources:Strings, VisitDetails %>"></asp:Label>
                        </span>
                        <span class="pull-right">
                            <i class="fa fa-angle-down" aria-hidden="true"></i>
                        </span>
                    </h3>
                    <div id="rt01" class="collapse in">
                        <asp:Panel ID="pnlVisitDetails" runat="server">
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="row">

                                        <div class="col-md-4">
                                            <div class="pull-left">
                                                <asp:Label ID="lblReasonVisit" runat="server" Text="<%$Resources:Strings, MeetingReason %>"></asp:Label>
                                            </div>
                                            <div class="pull-left">
                                                <span class="mandatorynew">*</span>
                                            </div>
                                            <asp:DropDownList ID="ddlVisitReason" runat="server" AppendDataBoundItems="true"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfVisitReason" runat="server" ControlToValidate="ddlVisitReason" Display="None" ValidationGroup="SaveVisit" meta:resourcekey="rfVisitReason" CssClass="mandatory" InitialValue="-1"></asp:RequiredFieldValidator>
                                        </div>
                                        <asp:Panel ID="pnlHost" runat="server" Style="display: none;">
                                            <div class="col-md-4">
                                                <div class="pull-left">
                                                    <asp:Label ID="lblHost" runat="server" Text="<%$Resources:Strings, Host %>"></asp:Label>
                                                </div>
                                                <div class="pull-left">
                                                    <span class="mandatorynew">*</span>
                                                </div>
                                                <div class="btn-addon-form">
                                                    <asp:TextBox ID="txtHost" runat="server" onchange="ClearAutoCompleteData();" ClientIDMode="Static"></asp:TextBox>
                                                    <%-- <div class="btn-inner-form">
                                                        <asp:Button ID="btnHostAvailability" runat="server" ClientIDMode="Static" Text="<%$Resources:Strings, CheckHostStatus %>" Visible="false" />
                                                    </div>--%>
                                                </div>

                                                <asp:Button ID="btnHost" runat="server" Style="display: none;" ClientIDMode="Static" />
                                                <asp:Button ID="btnClearHost" runat="server" Style="display: none;" ClientIDMode="Static" />
                                                <asp:RequiredFieldValidator ID="rfvHost" runat="server" ControlToValidate="txtHost" Display="None" ValidationGroup="SaveVisit" meta:resourcekey="rfvHost" CssClass="mandatory"></asp:RequiredFieldValidator>

                                            </div>
                                        </asp:Panel>
                                        <%--<div class="col-md-4">
                                            <div class="pull-left">
                                                <asp:Label ID="lblVisitMulti" runat="server" Text="<%$Resources:Strings, MultiVisit %>"></asp:Label>
                                            </div>
                                            <div class="pull-left">
                                                <span class="mandatorynew">*</span>
                                            </div>
                                            <asp:DropDownList ID="ddlVisitMulti" runat="server" CssClass="ddlVisitMulti" meta:resourcekey="ddlVisitMultiResource1" ClientIDMode="Static" onchange="MuiltiVisit_OnChange(this);">
                                                <asp:ListItem meta:resourcekey="LiNoVisit"></asp:ListItem>
                                                <asp:ListItem meta:resourcekey="LiYesVisit"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>--%>
                                        <div class="col-md-4">
                                            <div class="pull-left mar-40">
                                                <asp:CheckBox ID="chkFullDay" Text="<%$ Resources:Strings,FullDay %>" runat="server" CssClass="Profiletitletxt" TabIndex="1" onclick="FullDay(this)" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">

                                        <div class="col-md-3">
                                            <div class="pull-left">
                                                <asp:Label ID="lblVisitDate" runat="server" Text="<%$Resources:Strings, FromDate %>"></asp:Label>
                                            </div>
                                            <div class="pull-left">
                                                <span class="mandatorynew">*</span>
                                            </div>
                                            <div class="clear">
                                            </div>
                                            <asp:Label ID="lblDateFormat" runat="server" SkinID="help1">dd/mm/yyyy</asp:Label>
                                            <Telerik:RadDatePicker ID="dtpVisitDate" runat="server" ClientIDMode="Static" TabIndex="1" MinDate="1900-01-01" Culture="en-US" HiddenInputTitleAttibute="Visually hidden input created for functionality purposes."
                                                meta:resourcekey="RadDatePicker4Resource1" WrapperTableSummary="Table holding date picker control for selection of dates.">
                                                <ClientEvents OnDateSelected="SelectedDate" />
                                                <DateInput>
                                                    <ClientEvents OnFocus="StartDate_Popup" />
                                                </DateInput>
                                                <Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" ViewSelectorText="x">
                                                    <SpecialDays>
                                                        <Telerik:RadCalendarDay Repeatable="Today" Date="" meta:resourcekey="RadCalendarDayResource4">
                                                            <ItemStyle CssClass="rcToday" />
                                                        </Telerik:RadCalendarDay>
                                                    </SpecialDays>
                                                </Calendar>
                                                <DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" TabIndex="1" LabelWidth="64px"></DateInput>
                                                <DatePopupButton ImageUrl="" HoverImageUrl="" TabIndex="1" CssClass="" OnClick="StartDate_Popup();"></DatePopupButton>
                                            </Telerik:RadDatePicker>
                                            <asp:RequiredFieldValidator ID="rfFromVisitDate" runat="server" ControlToValidate="dtpVisitDate" Display="None" SetFocusOnError="True" ValidationGroup="SaveVisit" meta:resourcekey="rfFromVisitDate" CssClass="mandatory"></asp:RequiredFieldValidator>
                                            <asp:CompareValidator ID="cvFromVisitDate" runat="server" ControlToValidate="dtpVisitDate" Display="None" SetFocusOnError="True" Operator="DataTypeCheck" Type="Date" ValidationGroup="SaveVisit" CssClass="mandatory" meta:resourcekey="cvFromVisitDate"></asp:CompareValidator>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="pull-left">
                                                <asp:Label ID="lblVisitTime" runat="server" Text="<%$Resources:Strings, FromTime %>"></asp:Label>
                                            </div>
                                            <div class="pull-left">
                                                <span class="mandatorynew">*</span>
                                            </div>
                                            <div class="clear">
                                            </div>
                                            <div class="arrowico">
                                                <asp:TextBox ID="txtVisitTime" runat="server" ClientIDMode="Static" onkeydown="return false;"></asp:TextBox>
                                            </div>
                                            <asp:RequiredFieldValidator ID="rfFromVisitTime" runat="server" meta:resourcekey="rfFromVisitTime" ControlToValidate="txtVisitTime" Display="None" ValidationGroup="SaveVisit"></asp:RequiredFieldValidator>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="pull-left">
                                                <asp:Label ID="lblEndVisitDate" runat="server" Text="<%$Resources:Strings, ToDate %>"></asp:Label>
                                            </div>
                                            <div class="pull-left">
                                                <span class="mandatorynew">*</span>
                                            </div>
                                            <div class="clear">
                                            </div>
                                            <asp:Label ID="lblDateFormat2" runat="server" SkinID="help1">dd/mm/yyyy</asp:Label>
                                            <Telerik:RadDatePicker ID="rdpEndVisitDate" runat="server" ClientIDMode="Static" TabIndex="1" MinDate="1900-01-01" Culture="en-US" HiddenInputTitleAttibute="Visually hidden input created for functionality purposes."
                                                meta:resourcekey="RadDatePicker4Resource1" WrapperTableSummary="Table holding date picker control for selection of dates.">
                                                <DateInput>
                                                    <ClientEvents OnFocus="EndDate_Popup" />
                                                </DateInput>
                                                <Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" ViewSelectorText="x">
                                                    <SpecialDays>
                                                        <Telerik:RadCalendarDay Repeatable="Today" Date="" meta:resourcekey="RadCalendarDayResource4">
                                                            <ItemStyle CssClass="rcToday" />
                                                        </Telerik:RadCalendarDay>
                                                    </SpecialDays>
                                                </Calendar>
                                                <DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" TabIndex="1" LabelWidth="64px"></DateInput>
                                                <DatePopupButton ImageUrl="" HoverImageUrl="" TabIndex="1" CssClass="" OnClick="EndDate_Popup();"></DatePopupButton>
                                            </Telerik:RadDatePicker>
                                            <asp:RequiredFieldValidator ID="rfEndVisitDate" runat="server" meta:resourcekey="rfEndVisitDate" CssClass="mandatory" ControlToValidate="rdpEndVisitDate" Display="None" ValidationGroup="SaveVisit"></asp:RequiredFieldValidator>
                                            <%--<asp:CompareValidator ID="cvEndVisitDate" runat="server" ControlToCompare="dtpVisitDate" ControlToValidate="rdpEndVisitDate" meta:resourcekey="cvEndVisitDate" Type="Date" Display="None" Operator="GreaterThan" ValidationGroup="SaveVisit" SkinID="RequiredFieldValidatornew1" />--%>
                                            <asp:CustomValidator ID="cuvEndVisitDate" runat="server" ClientValidationFunction="compareDate" ControlToValidate="rdpEndVisitDate" Display="None" ValidationGroup="SaveVisit" ValidateEmptyText="True" ForeColor="Red" meta:resourcekey="cvEndVisitDate" CssClass="mandatory"></asp:CustomValidator>

                                        </div>



                                        <div class="col-md-3">
                                            <div class="pull-left">
                                                <asp:Label ID="lblLeaveTime" runat="server" Text="<%$Resources:Strings, ToTime %>"></asp:Label>
                                            </div>
                                            <div class="pull-left">
                                                <span class="mandatorynew">*</span>
                                            </div>
                                            <div class="clear">
                                            </div>
                                            <div class="arrowico">
                                                <asp:TextBox ID="txtLeaveTime" runat="server" ClientIDMode="Static" onkeydown="return false;"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfLeaveTime" runat="server" meta:resourcekey="rfLeaveTime" ControlToValidate="txtLeaveTime" Display="None" ValidationGroup="SaveVisit"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-xs-12">
                                            <div id="divMsg" runat="server" class="hightlitelabelred">
                                                <asp:Label ID="lblMsg" runat="server" Visible="false"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="pull-left">
                                                <asp:Label ID="lblExtension" runat="server" Text="<%$Resources:Strings, Extension %>"></asp:Label>
                                            </div>
                                            <asp:TextBox ID="txtExtension" runat="server" ClientIDMode="Static"></asp:TextBox>
                                        </div>
                                        <div class="col-md-6">
                                            <div class="pull-left">
                                                <asp:Label ID="lblPhoneNumber" runat="server" Text="<%$Resources:Strings, MobileNo %>"></asp:Label>
                                            </div>
                                            <div class="pull-left">
                                                <span class="mandatorynew">*</span>
                                            </div>
                                            <asp:TextBox ID="txtPhoneNumber" runat="server" ClientIDMode="Static"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfPhoneNumber" runat="server" meta:resourcekey="rfPhoneNumber" ControlToValidate="txtPhoneNumber" Display="None" ValidationGroup="SaveVisit"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <asp:Panel ID="pnlGroup" runat="server" Style="display: none;">
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="pull-left">
                                                    <asp:Label ID="lblGroupName" runat="server" Text="<%$Resources:Strings, Groups %>"></asp:Label>
                                                </div>
                                                <div class="pull-left">
                                                    <span class="mandatorynew">*</span>
                                                </div>
                                                <asp:DropDownList ID="ddlGroup" runat="server" AutoPostBack="True" AppendDataBoundItems="True" ClientIDMode="Static">
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="rfGroup" runat="server" ControlToValidate="ddlGroup" Display="None" InitialValue="-1" ValidationGroup="SaveVisit" meta:resourcekey="rfGroup"></asp:RequiredFieldValidator>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="pull-left">
                                                    <asp:Label ID="lblFunction" runat="server" Text="<%$Resources:Strings, Function %>"></asp:Label>
                                                </div>
                                                <div class="pull-left">
                                                    <span class="mandatorynew">*</span>
                                                </div>
                                                <asp:DropDownList ID="ddlSection" runat="server" AutoPostBack="True" AppendDataBoundItems="True" ClientIDMode="Static">
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="rfSection" runat="server" ControlToValidate="ddlSection" Display="None" InitialValue="-1" ValidationGroup="SaveVisit" meta:resourcekey="rfSection"></asp:RequiredFieldValidator>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="pull-left">
                                                    <asp:Label ID="lblDivisions" runat="server" Text="<%$Resources:Strings, Division %>"></asp:Label>
                                                </div>
                                                <div class="pull-left">
                                                    <span class="mandatorynew">*</span>
                                                </div>
                                                <asp:DropDownList ID="ddlDivisions" runat="server" AppendDataBoundItems="True" AutoPostBack="true" ClientIDMode="Static">
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="rfDivision" runat="server" ControlToValidate="ddlDivisions" Display="None" InitialValue="-1" ValidationGroup="SaveVisit" meta:resourcekey="rfDivision"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                    <div class="row">
                                        <div class="col-md-4">
                                            <div class="pull-left">
                                                <asp:Label ID="lblBuilding" runat="server" Text="<%$Resources:Strings, Building %>"></asp:Label>
                                            </div>
                                            <div class="pull-left">
                                                <span class="mandatorynew">*</span>
                                            </div>
                                            <asp:DropDownList ID="ddlBuildings" runat="server" AppendDataBoundItems="True" AutoPostBack="True" ClientIDMode="Static" Enabled="false">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfBuildings" runat="server" ControlToValidate="ddlBuildings" Display="None" InitialValue="-1" ValidationGroup="SaveVisit" meta:resourcekey="rfBuildings"></asp:RequiredFieldValidator>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="pull-left">
                                                <asp:Label ID="lblFloor" runat="server" Text="<%$Resources:Strings, Floor %>"></asp:Label>
                                            </div>
                                            <div class="pull-left">
                                                <span class="mandatorynew">*</span>
                                            </div>
                                            <asp:DropDownList ID="ddlFloor" runat="server" AppendDataBoundItems="True" AutoPostBack="true">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfFloor" runat="server" ControlToValidate="ddlFloor" Display="None" InitialValue="-1" ValidationGroup="SaveVisit" meta:resourcekey="rfFloor"></asp:RequiredFieldValidator>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="pull-left">
                                                <asp:Label ID="lblRooms" runat="server" Text="<%$Resources:Strings, MeetingRooms %>"></asp:Label>
                                            </div>
                                            <div class="pull-left">
                                                <span class="mandatorynew">*</span>
                                            </div>
                                            <asp:DropDownList ID="ddlRooms" runat="server" AppendDataBoundItems="True" ClientIDMode="Static" onchange="Rooms_OnChange(this);">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfRooms" runat="server" ControlToValidate="ddlRooms" Display="None" InitialValue="-1" ValidationGroup="SaveVisit" meta:resourcekey="rfRooms"></asp:RequiredFieldValidator>
                                        </div>
                                        <asp:Panel ID="pnlRooms" runat="server" Style="display: none;" ClientIDMode="Static">
                                            <div class="col-md-4">
                                                <div class="pull-left">
                                                    <asp:Label ID="lblMeetingLocation" runat="server" Text="<%$Resources:Strings, MeetingLocation %>"></asp:Label>
                                                </div>
                                                <div class="pull-left">
                                                    <span class="mandatorynew">*</span>
                                                </div>
                                                <asp:TextBox ID="txtMeetingLocation" runat="server" ClientIDMode="Static"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfMeetingLocation" runat="server" ClientIDMode="Static" ControlToValidate="txtMeetingLocation" Display="None" ValidationGroup="SaveVisit" meta:resourcekey="rfMeetingLocation"></asp:RequiredFieldValidator>
                                            </div>
                                        </asp:Panel>
                                        <asp:Panel ID="pnlRbsRooms" runat="server" Visible="false">
                                            <div class="col-md-4">
                                                <asp:Button ID="btnRbs" runat="server" CssClass="button" meta:resourcekey="btnRbs" ValidationGroup="GetRbs" />
                                            </div>
                                        </asp:Panel>
                                    </div>
                                    <div class="row">

                                        <div class="col-md-12">
                                            <div class="pull-left">
                                                <asp:Label ID="Label7" runat="server" Text="<%$Resources:Strings, Notes %>"></asp:Label>
                                            </div>
                                            <asp:TextBox ID="txtVisitNotes" TextMode="MultiLine" meta:resourcekey="Strings" runat="server" PlaceHolder="<%$Resources:Strings, Maximum100Characters %>"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>
                    </div>
                </div>

                <div class="Svpanel">
                    <h3 class="clearfix" data-toggle="collapse" data-target="#rt02">
                        <span class="pull-left">
                            <i class="fa fa-user-o fa-fw" aria-hidden="true"></i>
                            <asp:Label ID="lblVisitorsDetails" runat="server" Text="<%$Resources:Strings, VisitorsDetails %>"></asp:Label>
                        </span>
                        <span class="pull-right">
                            <i class="fa fa-angle-down" aria-hidden="true"></i>
                        </span>
                    </h3>
                    <div id="rt02" class="collapse in">

                        <div class="row">
                            <div class="col-md-12">
                                <asp:Panel ID="pnlVisitors" runat="server">
                                    <asp:Panel ID="pnlContractor" runat="server" Visible="false">
                                        <div class="row">
                                            <div class="col-md-12">
                                                <asp:RadioButtonList ID="rbContractor" runat="server" AutoPostBack="true">
                                                    <asp:ListItem Selected="True" Value="0" Text="<%$Resources:Strings, WithoutContract %>"></asp:ListItem>
                                                    <asp:ListItem Value="1" Text="<%$Resources:Strings, WithContract %>"></asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                    <div class="row">
                                        <div class="col-md-10">
                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="pull-left">
                                                        <asp:Label ID="lblEmail" runat="server" Text="<%$Resources:Strings, Email %>"></asp:Label>
                                                    </div>
                                                    <div class="pull-left">
                                                        <span class="mandatorynew">*</span>
                                                    </div>
                                                    <asp:TextBox ID="txtEmail" runat="server" ClientIDMode="Static"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvEmail" runat="server" meta:resourcekey="rfvEmail" ControlToValidate="txtEmail" Display="None" SetFocusOnError="True" ValidationGroup="SaveVisitor"></asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator ID="exvEmail" runat="server" meta:resourcekey="exvEmail" ControlToValidate="txtEmail" Display="None" SetFocusOnError="True" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ValidationGroup="SaveVisitor"></asp:RegularExpressionValidator>
                                                    <asp:Label ID="lblEmailFormat" runat="server" meta:resourcekey="lblEmailFormateg" SkinID="help"></asp:Label>
                                                </div>
                                                <asp:Panel ID="pnlMobile" runat="server" Style="display: none">
                                                    <div class="col-md-3">
                                                        <div class="pull-left">
                                                            <asp:Label ID="lblMobileNumber" runat="server" Text="<%$Resources:Strings, MobileNo %>"></asp:Label>
                                                        </div>
                                                        <div class="pull-left">
                                                            <span class="mandatorynew">*</span>
                                                        </div>
                                                        <asp:TextBox ID="txtMobileNumber" runat="server" MaxLength="14" ClientIDMode="Static"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfMobile" runat="server" meta:resourcekey="rfMobile" ControlToValidate="txtMobileNumber" Display="None" SetFocusOnError="True" ValidationGroup="SaveVisitor" Enabled="false"></asp:RequiredFieldValidator>
                                                        <asp:CompareValidator ID="cvMobile" runat="server" meta:resourcekey="revMobile" ControlToValidate="txtMobileNumber" Display="None" Operator="DataTypeCheck" SetFocusOnError="True" Type="Double" ValidationGroup="SaveVisitor" Enabled="false"></asp:CompareValidator>
                                                        <asp:Label ID="Label9" runat="server" meta:resourcekey="lblMobileFormateg" SkinID="help"></asp:Label>
                                                    </div>
                                                </asp:Panel>
                                                <div class="col-md-3">
                                                    <div class="pull-left">
                                                        <asp:Label ID="lblVisitorName" runat="server" Text="<%$Resources:Strings, VisitorName %>"></asp:Label>
                                                    </div>
                                                    <div class="pull-left">
                                                        <span class="mandatorynew">*</span>
                                                    </div>
                                                    <asp:TextBox ID="txtFullName" runat="server" ClientIDMode="Static"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfVisitorName" runat="server" meta:resourcekey="rfVisitorName" ControlToValidate="txtFullName" Display="None" SetFocusOnError="True" ValidationGroup="SaveVisitor"></asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator ID="reFullName" runat="server" meta:resourcekey="reFullName" ControlToValidate="txtFullName" Display="None" SetFocusOnError="True" ValidationExpression="^[\u0621-\u064Aa-zA-Z\-_\s]+$" ValidationGroup="SaveVisitor"></asp:RegularExpressionValidator>

                                                </div>
                                                <div class="col-md-3">
                                                    <div class="pull-left">
                                                        <asp:Label ID="lblCompanyName" runat="server" Text="<%$Resources:Strings, Company %>"></asp:Label>
                                                    </div>
                                                    <div class="pull-left">
                                                        <span class="mandatorynew">*</span>
                                                    </div>
                                                    <asp:Panel ID="pnlCompany" runat="server" Visible="false" Enabled="false">
                                                        <asp:TextBox ID="txtSupplier" runat="server" ClientIDMode="Static"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="RequiredtxtSupplier" runat="server" meta:resourcekey="rfCompany" ControlToValidate="txtSupplier" Display="None" SetFocusOnError="True" ValidationGroup="SaveVisitor"></asp:RequiredFieldValidator>
                                                        <asp:RegularExpressionValidator Display="None" ControlToValidate="txtSupplier" ID="reCompany" ValidationExpression="^[\u0621-\u064Aa-zA-Z\-_\s]*[^!@%~?:#$%^&*()0']{3,}$" runat="server" meta:resourcekey="reCompany" ValidationGroup="SaveVisitor"></asp:RegularExpressionValidator>
                                                    </asp:Panel>
                                                    <asp:Panel ID="pnlCompanyList" runat="server" Visible="false" Enabled="false">
                                                        <asp:DropDownList ID="ddlCompany" runat="server" AppendDataBoundItems="True">
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="rfCompanyList" runat="server" meta:resourcekey="rfCompanyList" ControlToValidate="ddlCompany" Display="None" SetFocusOnError="True" ValidationGroup="SaveVisitor" InitialValue="-1"></asp:RequiredFieldValidator>
                                                    </asp:Panel>
                                                </div>
                                            </div>
                                            <asp:Panel ID="pnlEida" runat="server" Style="display: none">
                                                <div class="row">
                                                    <div class="col-md-3">
                                                        <div class="pull-left">
                                                            <asp:Label ID="lblNationality" runat="server" Text="<%$Resources:Strings, Nationality %>"></asp:Label>
                                                        </div>
                                                        <div class="pull-left">
                                                            <span class="mandatorynew">*</span>
                                                        </div>
                                                        <div class="clear">
                                                        </div>
                                                        <asp:DropDownList ID="ddlNatinality" runat="server" AppendDataBoundItems="True" ClientIDMode="Static">
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="rfNat" runat="server" meta:resourcekey="rfNationality" ControlToValidate="ddlNatinality" Display="None" SetFocusOnError="True" ValidationGroup="SaveVisitor" InitialValue="-1" Enabled="false"> </asp:RequiredFieldValidator>
                                                    </div>
                                                    <div class="col-md-3">
                                                        <div class="pull-left">
                                                            <asp:Label ID="lblDocType" runat="server" Text="<%$Resources:Strings, DocumentType %>"></asp:Label>
                                                        </div>
                                                        <div id="divDocType" runat="server" class="pull-left">
                                                            <span class="mandatorynew">*</span>
                                                        </div>
                                                        <div class="clear">
                                                        </div>
                                                        <asp:DropDownList ID="ddlEvidenceType" runat="server" AppendDataBoundItems="True" ClientIDMode="Static">
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="rfDocType" runat="server" meta:resourcekey="rfDocType" ControlToValidate="ddlEvidenceType" Display="None" ValidationGroup="SaveVisitor" InitialValue="-1" Enabled="false"></asp:RequiredFieldValidator>
                                                    </div>
                                                    <div class="col-md-3">
                                                        <div class="pull-left">
                                                            <asp:Label ID="lblDocumentNo" runat="server" Text="<%$Resources:Strings, DocumentNo%>"></asp:Label>
                                                        </div>
                                                        <div id="divDocNo" runat="server" class="pull-left">
                                                            <span class="mandatorynew">*</span>
                                                        </div>
                                                        <asp:TextBox ID="txtIDNo" runat="server" ClientIDMode="Static"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfIDNo" runat="server" meta:resourcekey="rfIDNo" ControlToValidate="txtIDNo" Display="None" ValidationGroup="SaveVisitor" Enabled="false"></asp:RequiredFieldValidator>
                                                    </div>
                                                    <div class="col-md-3">
                                                        <div class="pull-left">
                                                            <asp:Label ID="lblDocExpiryDate" runat="server" Text="<%$Resources:Strings, DocumentExpiryDate%>"></asp:Label>
                                                        </div>
                                                        <div id="divDocExpiryDate" runat="server" class="pull-left">
                                                            <span class="mandatorynew">*</span>
                                                        </div>
                                                        <asp:Label ID="Label11" runat="server" SkinID="help1">dd/mm/yyyy</asp:Label>
                                                        <Telerik:RadDatePicker ID="txtDocExpiryDate" runat="server" TabIndex="1" MinDate="1900-01-01" ClientIDMode="Static"
                                                            PopupDirection="TopLeft" Culture="en-US" HiddenInputTitleAttibute="Visually hidden input created for functionality purposes."
                                                            meta:resourcekey="dtpDealingDateResource1" WrapperTableSummary="Table holding date picker control for selection of dates.">
                                                            <DateInput>
                                                                <ClientEvents OnFocus="ShowExpiryDatePopup" />
                                                            </DateInput>
                                                            <Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" ViewSelectorText="x">
                                                                <SpecialDays>
                                                                    <Telerik:RadCalendarDay Repeatable="Today" Date="" meta:resourcekey="RadCalendarDayResource1">
                                                                        <ItemStyle CssClass="rcToday" />
                                                                    </Telerik:RadCalendarDay>
                                                                </SpecialDays>
                                                            </Calendar>
                                                            <DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" TabIndex="1" LabelWidth="64px"></DateInput>
                                                            <DatePopupButton ImageUrl="" HoverImageUrl="" TabIndex="1" CssClass="" OnClick="ShowDate_Popup('txtDocExpiryDate');"></DatePopupButton>
                                                        </Telerik:RadDatePicker>
                                                        <asp:RequiredFieldValidator ID="rfDocExpiryDate" runat="server" meta:resourcekey="rfDocExpiryDate" ControlToValidate="txtDocExpiryDate" Display="None" ValidationGroup="SaveVisitor" Enabled="false"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                            </asp:Panel>
                                            <div class="row">
                                                <asp:Panel ID="pnlAccessCardNo" runat="server" Visible="false" CssClass="col-md-3">

                                                    <div class="pull-left">
                                                        <asp:Label ID="lblAccessCardNo" runat="server" Text="<%$ Resources:Strings,AccessCardNo %>"></asp:Label>
                                                    </div>
                                                    <asp:TextBox ID="txtAccessCardNo" runat="server"></asp:TextBox>

                                                </asp:Panel>
                                                <div class="col-md-6">
                                                    <asp:Label ID="lblVisitorNotes" runat="server" Text="<%$Resources:Strings, Notes %>"></asp:Label>
                                                    <asp:TextBox ID="txtVisitorNotes" runat="server" TextMode="MultiLine"></asp:TextBox>

                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-md-2 text-center">
                                            <asp:Image ID="imgVisitor" runat="server" CssClass="pro_imgnew" ImageUrl="~/assets/img/profileImg.jpg" ClientIDMode="Static" />
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-12 visit-list-button">
                                            <ul class="list-inline">
                                                <li>
                                                    <asp:Button ID="btnSaveVisitor" SkinID="add" runat="server" CssClass="button" meta:resourcekey="AddVisitor" ValidationGroup="SaveVisitor" OnClientClick="return hfEnableOtherDocumentsConfirmMessage();" />
                                                    <button type="button" class="button" data-toggle="modal" data-target="#divBulk"><%= Resources.Strings.VisitorsBulk  %></button>
                                                </li>
                                                <li>
                                                    <asp:Panel ID="pnlData" runat="server" Visible="false">
                                                        <button type="button" class="button" onclick="ReadEIDA();"><%= Resources.Strings.ReadEida  %></button>
                                                        <button type="button" class="button" onclick="ReadPassportData();"><%= Resources.Strings.ReadPassport  %></button>
                                                        <asp:Button ID="btnMoi" runat="server" CssClass="button" Text='<%$ Resources:Strings,ReadMoi  %>'></asp:Button>
                                                    </asp:Panel>
                                                </li>
                                                <li>
                                                    <asp:Button ID="btnSearchShow" runat="server" SkinID="search" Text="<%$Resources:Strings, btnSearch%>" OnClientClick="txtFocus();" />
                                                    <AjaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" PopupControlID="pnlSearch" TargetControlID="btnSearchShow" CancelControlID="btnSearchClose" BackgroundCssClass="modalBackground"></AjaxToolkit:ModalPopupExtender>
                                                </li>
                                            </ul>
                                        </div>
                                    </div>
                                    <div class="space">
                                    </div>
                                    <div class="clear">
                                    </div>
                                </asp:Panel>
                                <div class="row">
                                    <div class="col-md-12">
                                        <div class="table-responsive coloricon visit-table-block rd-block-visit">
                                            <asp:GridView ID="gvVisitors" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                                                CssClass="mGrid" Width="100%">
                                                <AlternatingRowStyle CssClass="alt" />
                                                <Columns>
                                                    <asp:TemplateField HeaderText="#">
                                                        <ItemTemplate>
                                                            <%#Container.DataItemIndex + 1%>
                                                        </ItemTemplate>
                                                        <HeaderStyle Width="20px" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField meta:resourcekey="gvVisitorsName">
                                                        <ItemTemplate>
                                                            <div class="b-list">
                                                                <asp:Image ID="imgWatchList" runat="server" ImageUrl="~/Images/Icons/WatchList.gif" CssClass="blackl-img" ToolTip="Watch List Visitor" />
                                                                <%#Eval("VisitorName")%>
                                                            </div>
                                                        </ItemTemplate>
                                                        <HeaderStyle />
                                                    </asp:TemplateField>
                                                    <%--<asp:BoundField meta:resourcekey="gvNationality" DataField="NationalityName" SortExpression="NationalityName" />--%>
                                                    <asp:BoundField HeaderText="<%$Resources:Strings, Company %>" DataField="CompanyName" SortExpression="CompanyName" />
                                                    <asp:BoundField HeaderText="<%$Resources:Strings, Email %>" DataField="Email" SortExpression="Email" />
                                                    <asp:BoundField HeaderText="<%$Resources:Strings, MobileNo %>" DataField="MobileNo" SortExpression="MobileNo" Visible="false" />

                                                    <asp:TemplateField HeaderStyle-Width="100px">
                                                        <ItemTemplate>
                                                            <asp:Image runat="server" ID="imgPhoto" class="pro_img"></asp:Image>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <table cellpadding="1" cellspacing="1" border="0">
                                                                <tr>
                                                                    <td style="border-width: 0px;">
                                                                        <asp:ImageButton ID="imgEdit" runat="server" CausesValidation="False" TabIndex="1" ImageAlign="AbsMiddle" ImageUrl="../UserControls/img/edit.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,imgEdit %>" CommandName="Upd" CommandArgument='<%# Eval("VisitorID") %>' />
                                                                    </td>
                                                                    <td>&nbsp;
                                                                    </td>
                                                                    <td style="border-width: 0px;">
                                                                        <asp:ImageButton ID="imgDelete" runat="server" CausesValidation="False" TabIndex="1" ImageAlign="AbsMiddle" ImageUrl="../UserControls/img/deleten.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,ImgDel %>" OnClientClick=<%# String.Format("return ShowConfirm(this, '{0}', 'td')", IIf(Lang = 0, Messages.DeleteConfirmEn, Messages.DeleteConfirmAr)) %> />
                                                                        <asp:Button ID="btnDel" runat="server" CommandName="Del" CommandArgument='<%# Eval("VisitorID") %>' ClientIDMode="Static" CssClass="btnDel" Style="display: none;" data-cancel="cancel" CausesValidation="false" />
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                            <asp:HiddenField ID="hfCompanyID" runat="server" Value='<%#Eval("CompanyID") %>' />
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" Width="80px"></ItemStyle>
                                                    </asp:TemplateField>
                                                </Columns>
                                                <PagerStyle CssClass="pgr" />
                                                <RowStyle CssClass="raw" />
                                                <SelectedRowStyle BackColor="GrayText" />
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>
                </div>
                <asp:Panel ID="pnlAction" runat="server">
                    <div class="Svpanel Svpanel2">
                        <div class="row">
                            <div class="col-md-12">
                                <div class="panel with-nav-tabs panel-default" id="TabContainer3" runat="server">
                                    <div id="Div1" class="panel-heading">
                                        <h3 class="clearfix" data-toggle="tab" href="#home">
                                            <span class="pull-left">
                                                <i class="fa fa-circle-o-notch fa-fw"></i>
                                                <asp:Label ID="lblVisitFinishTitle" runat="server" CssClass="titletxtblack" Text="<%$Resources:Strings, RequestActions %>"></asp:Label>
                                            </span>
                                        </h3>
                                        <span class="pull-right">
                                            <button type="button" class="button" data-toggle="modal" data-target="#divHistory">
                                                <i class="fa fa-exchange fa-fw"></i>
                                                <asp:Label ID="lblTransTitle" runat="server" ForeColor="White" CssClass="titletxtblack" meta:resourcekey="lblTransTitle"></asp:Label>
                                            </button>
                                        </span>
                                        <%--<ul class="nav nav-tabs">
                                            <li class="active">
                                                <a data-toggle="tab" href="#home">
                                                    <i class="fa fa-circle-o-notch fa-fw"></i>
                                                    <asp:Label ID="lblVisitFinishTitle" runat="server" CssClass="titletxtblack" Text="<%$Resources:Strings, RequestActions %>"></asp:Label>
                                                </a>
                                            </li>
                                            <li>
                                                <a data-toggle="tab" href="#menu1" class="">
                                                    <i class="fa fa-exchange fa-fw"></i>
                                                    <asp:Label ID="lblTransTitle" runat="server" CssClass="titletxtblack" meta:resourcekey="lblTransTitle"></asp:Label>
                                                </a>
                                            </li>
                                        </ul>--%>
                                    </div>
                                    <div class="panel-body">
                                        <div class="tab-content">
                                            <div id="home" class="tab-pane fade in active">
                                                <asp:Panel ID="pnlVisitFinish" runat="server">
                                                    <asp:Panel ID="pnlComments" runat="server">
                                                        <div class="row">
                                                            <div class="col-md-6">
                                                                <asp:Label ID="lblNotes" runat="server" meta:resourcekey="lblNotes"></asp:Label>
                                                                <asp:TextBox ID="txtNotes" runat="server" TextMode="MultiLine"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="rfComments" runat="server" ControlToValidate="txtNotes"
                                                                    Display="None" ValidationGroup="RejectNotes" meta:resourcekey="rfComments"></asp:RequiredFieldValidator>
                                                            </div>
                                                        </div>
                                                    </asp:Panel>
                                                    <div class="row">
                                                        <div class="col-md-12">
                                                            <div class="table-responsive res-width  coloricon visit-table-block rd-block-visit">
                                                                <div class="inline-block12">
                                                                    <asp:Button ID="btnDraftSave" runat="server" SkinID="Savedraft" Text="<%$Resources:Strings, SaveAsDraft %>" ValidationGroup="SaveVisit" />
                                                                </div>
                                                                <div class="inline-block12">
                                                                    <asp:DataList ID="dlStatus" runat="server" CellPadding="10" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="btn-area-dynamic">
                                                                        <ItemTemplate>
                                                                            <div class='<%#Eval("Style") %>'>
                                                                                <asp:Button ID="btnVisitFnish" runat="server" Text='<%#IIf(Lang = 0, Eval("DescEn"), Eval("DescAr")) %>' CommandName="FinishStatus" CommandArgument='<%#Eval("VStatusID") %>' OnClientClick="return HostNotAvailableConfirmMessage();" />
                                                                            </div>
                                                                        </ItemTemplate>
                                                                    </asp:DataList>
                                                                </div>
                                                            </div>
                                                            <div class="clear">
                                                            </div>
                                                        </div>
                                                    </div>
                                                </asp:Panel>
                                            </div>
                                            <%--<div id="menu1" class="tab-pane fade">
                                               
                                            </div>--%>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>
                <div id="divBulk" class="modal fade" role="dialog">
                    <div class="modal-dialog">

                        <!-- Modal content-->
                        <div class="modal-content">
                            <div class="modal-header file-upload-header">
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                            </div>
                            <div class="modal-body">
                                <div class="row">
                                    <div class="col-xs-12">
                                        <div class="input-group">
                                            <span class="input-group-btn">
                                                <span class="btn btn-primary btn-file"><%=Resources.Strings.Brows %>&hellip;
                                                    <AjaxToolkit:AsyncFileUpload runat="server" ID="FileVisitorBulk" CompleteBackColor="blue" UploaderStyle="Traditional" BorderStyle="None" PersistedStoreType="Session" PersistFile="true" ClientIDMode="Static" ThrobberID="imgLoad" CssClass="" OnClientUploadComplete="BulkComplete" />
                                                </span>
                                            </span>
                                            <input type="text" id="txtBulk" class="form-control" readonly />
                                            <asp:Image ID="imgLoad" runat="server" ImageUrl="~/Images/Icons/ajax-loader.gif" />
                                        </div>
                                    </div>
                                </div>
                                <div class="row file-upload">
                                    <div class="col-md-6 mar-20">
                                        <asp:HyperLink ID="hlTemplate" runat="server" Text="<%$Resources:Strings, TemplateDownload %>" CssClass="btn btn-primary btn-block"></asp:HyperLink>
                                    </div>
                                    <div class="col-md-6 mar-20">
                                        <asp:Button ID="btnSaveBulk" runat="server" Text="<%$Resources:Strings, Submit %>" OnClientClick="HideModalBackground();" />
                                    </div>
                                </div>
                            </div>

                        </div>

                    </div>
                </div>
                <div id="divHistory" class="modal fade" role="dialog">
                    <div class="modal-dialog">

                        <!-- Modal content-->
                        <div class="modal-content">
                            <div class="modal-header file-upload-header">
                            </div>
                            <div class="modal-body">
                                <uc1:VisitTrans ID="VisitTrans1" runat="server"></uc1:VisitTrans>
                            </div>

                        </div>

                    </div>
                </div>
                <asp:Panel ID="pnlSearch" runat="server" CssClass="modalPopup searchpopup" Style="display: none;">
                    <div class="header">
                        <asp:Label ID="lblSearchNote" runat="server" meta:resourcekey="lblSearchNote"></asp:Label>
                        <a class="close" id="btnSearchClose" meta:resourcekey="btnSearchClose">x</a>
                    </div>
                    <div class="body">
                        <div class="no-mar1">
                            <div class="row">
                                <div class="col-xs-12">
                                    <div class="pull-left">
                                        <asp:Label ID="lblNameAr" runat="server" meta:resourcekey="lblSearch"></asp:Label>
                                    </div>
                                    <asp:TextBox ID="txtNameAr" runat="server" ClientIDMode="Static"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvNameAr" runat="server" meta:resourcekey="rfvNameAr"
                                        Display="None" ValidationGroup="BookSearch" ControlToValidate="txtNameAr"></asp:RequiredFieldValidator>
                                    <div class="search-btn-modal">
                                        <asp:Label ID="Label6" runat="server" Text="&nbsp;"></asp:Label>

                                        <asp:Button ID="btnSearch" runat="server" SkinID="Search" meta:resourcekey="btnSearch"
                                            OnClientClick="txtFocus();" ValidationGroup="BookSearch" />
                                    </div>
                                </div>

                            </div>
                        </div>
                        <div class="space">
                        </div>
                        <div class="row">
                            <div class="col-md-12">
                                <div class="table-responsive autotable">
                                    <asp:GridView ID="gvBook" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                                        PageSize="5">
                                        <Columns>
                                            <asp:BoundField DataField="IDN" SortExpression="IDN" meta:resourcekey="gvIDn" />
                                            <asp:BoundField DataField="NameEn" SortExpression="NameEn" meta:resourcekey="gvName" />
                                            <asp:BoundField DataField="NationalityEn" SortExpression="NationalityEn" meta:resourcekey="gvNationality" />
                                            <asp:TemplateField HeaderStyle-CssClass="wid80">
                                                <ItemTemplate>
                                                    <asp:Image ID="imgVisitor" runat="server" Width="65" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:Button ID="btnSelect" runat="server" CommandName="SelectVisitor" CommandArgument='<%#Eval("BookID") %>' meta:resourcekey="btnSelect" SkinID="Select" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>

                <asp:HiddenField ID="hfHostID" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfHostAvailableStatus" runat="server" ClientIDMode="Static" Value="1" />
                <asp:HiddenField ID="hfUserPin" runat="server" ClientIDMode="Static" />

                <asp:HiddenField ID="hfVisitInterval" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfVisitTime" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfStartVisitHour" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfEndVisitHour" runat="server" ClientIDMode="Static" />

                <asp:HiddenField ID="hfPhoto" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfSignature" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfBookID" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfVisitorID" runat="server" />

                <asp:HiddenField ID="hfLoginUserID" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfDocSize" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfEnableOtherDocuments" runat="server" ClientIDMode="Static" />
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <script src="../assets/js/VisitRequest.js"></script>
    <script src="../assets/js/EIDAReader.js"></script>
    <script type="text/javascript">
        Sys.UI.Point = function Sys$UI$Point(x, y) {
            x = Math.round(x);
            y = Math.round(y);

            var e = Function._validateParams(arguments, [
                { name: "x", type: Number, integer: true },
                { name: "y", type: Number, integer: true }
            ]);
            if (e) throw e;
            this.x = x;
            this.y = y;
        }
    </script>
</asp:Content>


