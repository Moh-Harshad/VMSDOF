<%@ Page Title="" Language="VB" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false" CodeFile="VisitRequest.aspx.vb" Inherits="VIP_VisitRequest" Theme="SvTheme" Culture="auto" UICulture="auto" %>

<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<%@ Register Src="~/UserControls/VisitHeader.ascx" TagName="VisitHeader" TagPrefix="uc1" %>
<%@ Register Src="~/UserControls/VisitTrans.ascx" TagName="VisitTrans" TagPrefix="uc1" %>
<%@ Import Namespace="SmartV.UTILITIES" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:HiddenField ID="hidenFieldHideButtons" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <script type="text/javascript"></script>
            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="true" ShowSummary="false" ValidationGroup="SaveVisit" />
            <asp:ValidationSummary ID="ValidationSummary2" runat="server" ShowMessageBox="true" ShowSummary="false" ValidationGroup="SaveVechile" />
            <asp:ValidationSummary ID="ValidationSummary3" runat="server" ShowMessageBox="true" ShowSummary="false" ValidationGroup="SaveVisitor" />

            <div class="row">
                <div class="col-xs-12">
                    <uc1:PageHeader ID="VisitsTitle" runat="server" />
                </div>
            </div>
            <div class="row">
                <div class="col-xs-12">
                    <uc1:VisitHeader ID="VisitHeader1" runat="server" Visible="false"></uc1:VisitHeader>
                </div>
            </div>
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
                    <div class="row">
                        <div class="col-md-12">
                            <div class="row">
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblReasonVisit" runat="server" Text="<%$Resources:Strings, MeetingReason %>"></asp:Label>
                                    </div>
                                    <div class="pull-left">
                                        <span class="mandatorynew">*</span>
                                    </div>
                                    <asp:DropDownList ID="ddlVisitSubject" runat="server" AppendDataBoundItems="true"></asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlVisitSubject" Display="None" ValidationGroup="SaveVisit" meta:resourcekey="rfVisitReason" CssClass="mandatory" InitialValue="-1"></asp:RequiredFieldValidator>
                                </div>
                                <div class="col-md-3">
                                    <div class="pull-left mar-40">
                                        <asp:CheckBox ID="chkSameDate" Text="<%$ Resources:Strings,FullDay %>" runat="server" CssClass="Profiletitletxt" TabIndex="1" onclick="FullDay(this)" />
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblVisitStartDate" runat="server" Text="<%$Resources:Strings, FromDate %>"></asp:Label>
                                    </div>
                                    <div class="pull-left">
                                        <span class="mandatorynew">*</span>
                                    </div>
                                    <div class="clear">
                                    </div>
                                    <asp:Label ID="lblStartStartDateFormat" runat="server" SkinID="help1">dd/mm/yyyy</asp:Label>
                                    <%--                                    <telerik:RadDatePicker ID="txtStartDateFrom" Style="vertical-align: middle;" MinDate="2006-02-01"
    runat="server" MaxDate="2099-12-16" Culture="English (United States)" FocusedDate="2006-02-01"
    Width="136px" AutoPostBack="false">
    <DateInput ID="DateInput3" runat="server" DateFormat="dd-MMM-yyyy" Height="20px"
        AutoPostBack="false">
    </DateInput>
    <Calendar ID="Calendar3" runat="server" UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False"
        ViewSelectorText="x">
    </Calendar>
</telerik:RadDatePicker>--%>
                                    <Telerik:RadDatePicker ID="txtStartDateFrom" runat="server" ClientIDMode="Static" TabIndex="1" MinDate="1900-01-01" Culture="en-US" HiddenInputTitleAttibute="Visually hidden input created for functionality purposes."
                                        meta:resourcekey="RadDatePicker4Resource1" WrapperTableSummary="Table holding date picker control for selection of dates.">
                                        <ClientEvents OnDateSelected="SelectedStartDate" />
                                        <DateInput>
                                            <ClientEvents OnFocus="ShowStartDatePopup" />
                                        </DateInput>
                                        <Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" ViewSelectorText="x">
                                            <SpecialDays>
                                                <Telerik:RadCalendarDay Repeatable="Today" Date="" meta:resourcekey="RadCalendarDayResource4">
                                                    <ItemStyle CssClass="rcToday" />
                                                </Telerik:RadCalendarDay>
                                            </SpecialDays>
                                        </Calendar>
                                        <DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" TabIndex="1" LabelWidth="64px"></DateInput>
                                        <DatePopupButton ImageUrl="" HoverImageUrl="" TabIndex="1" CssClass="" OnClick="ShowStartDatePopup();"></DatePopupButton>
                                    </Telerik:RadDatePicker>
                                    <asp:RequiredFieldValidator ID="rfStartDateFrom" runat="server" ControlToValidate="txtStartDateFrom" Calendar-FirstDayOfWeek="Monday"
                                        Display="None" SetFocusOnError="True" ValidationGroup="SaveVisit" meta:resourcekey="rfStartDateFrom"
                                        CssClass="mandatory">
                                    </asp:RequiredFieldValidator>
                                    <asp:CompareValidator ID="cvStartDateFrom" runat="server" ControlToValidate="txtStartDateFrom"
                                        Display="None" SetFocusOnError="True" Operator="DataTypeCheck" Type="Date" ValidationGroup="SaveVisit"
                                        CssClass="mandatory" meta:resourcekey="cvStartDateFrom">
                                    </asp:CompareValidator>
                                </div>

                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblTimeFrom" runat="server" Text="<%$Resources:Strings, FromTime %>"></asp:Label>
                                    </div>
                                    <div class="pull-left">
                                        <span class="mandatorynew">*</span>
                                    </div>
                                    <div class="clear">
                                    </div>
                                    <div class="arrowico">
                                        <asp:TextBox ID="txtTimeFrom" runat="server" onkeydown="return false;" ClientIDMode="Static"></asp:TextBox>
                                    </div>
                                    <asp:RequiredFieldValidator ID="rfTimeFrom" runat="server" meta:resourcekey="rfTimeFrom"
                                        ControlToValidate="txtTimeFrom" Display="None" ValidationGroup="SaveVisit"> </asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="reTimeFrom" runat="server" ControlToValidate="txtTimeFrom"
                                        ValidationExpression="^(1[0-2]|0[1-9]):[0-5][0-9]\040(AM|PM)$" Display="None"
                                        SetFocusOnError="True" ValidationGroup="SaveVisit" meta:resourcekey="reTimeFrom"> </asp:RegularExpressionValidator>
                                </div>

                                <div class="col-md-3">
                                    <div class="clearfix">
                                        <div class="pull-left">
                                            <asp:Label ID="lblVisitEndDate" runat="server" Text="<%$Resources:Strings, ToDate %>"></asp:Label>
                                        </div>
                                        <div class="pull-left">
                                            <span class="mandatorynew">*</span>
                                        </div>
                                    </div>


                                    <asp:Label ID="lblStartEndDateFormat" runat="server" SkinID="help1">dd/mm/yyyy</asp:Label>
                                    <Telerik:RadDatePicker ID="txtEndDateFrom" runat="server" ClientIDMode="Static" TabIndex="1" MinDate="1900-01-01" Culture="en-US" HiddenInputTitleAttibute="Visually hidden input created for functionality purposes."
                                        meta:resourcekey="RadDatePicker4Resource1" WrapperTableSummary="Table holding date picker control for selection of dates.">
                                        <DateInput>
                                            <ClientEvents OnFocus="ShowEndDatePopup" />
                                        </DateInput>
                                        <Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" ViewSelectorText="x">
                                            <SpecialDays>
                                                <Telerik:RadCalendarDay Repeatable="Today" Date="" meta:resourcekey="RadCalendarDayResource4">
                                                    <ItemStyle CssClass="rcToday" />
                                                </Telerik:RadCalendarDay>
                                            </SpecialDays>
                                        </Calendar>
                                        <DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" TabIndex="1" LabelWidth="64px"></DateInput>
                                        <DatePopupButton ImageUrl="" HoverImageUrl="" TabIndex="1" CssClass="" OnClick="ShowEndDatePopup();"></DatePopupButton>
                                    </Telerik:RadDatePicker>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtEndDateFrom" Calendar-FirstDayOfWeek="Monday"
                                        Display="None" SetFocusOnError="True" ValidationGroup="SaveVisit" meta:resourcekey="rfStartDateFrom"
                                        CssClass="mandatory"> </asp:RequiredFieldValidator>
                                    <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="txtEndDateFrom"
                                        Display="None" SetFocusOnError="True" Operator="DataTypeCheck" Type="Date" ValidationGroup="SaveVisit"
                                        CssClass="mandatory" meta:resourcekey="cvStartDateFrom"> </asp:CompareValidator>
                                </div>



                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblTimeTo" runat="server" Text="<%$Resources:Strings, ToTime %>"></asp:Label>
                                    </div>
                                    <div class="pull-left">
                                        <span class="mandatorynew">*</span>
                                    </div>
                                    <div class="clear">
                                    </div>
                                    <div class="arrowico">
                                        <asp:TextBox ID="txtTimeTo" runat="server" ClientIDMode="Static"></asp:TextBox>
                                    </div>
                                    <asp:CustomValidator ID="cvTimeTo" runat="server" ClientValidationFunction="compareTime"
                                        ControlToValidate="txtTimeTo" Display="None" ValidationGroup="SaveVisit" ValidateEmptyText="True"
                                        ForeColor="Red" meta:resourcekey="cvTimeTo" CssClass="mandatory"> </asp:CustomValidator>
                                    <asp:RegularExpressionValidator ID="reTimeTo" runat="server" ControlToValidate="txtTimeTo"
                                        ValidationExpression="^(1[0-2]|0[1-9]):[0-5][0-9]\040(AM|PM)$" Display="None"
                                        SetFocusOnError="True" ValidationGroup="SaveVisit" meta:resourcekey="reTimeTo"> </asp:RegularExpressionValidator>
                                </div>

                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-3">
                            <div class="pull-left">
                                <asp:Label ID="lblHost" runat="server" Text="<%$Resources:Strings, Host %>"></asp:Label>
                            </div>
                            <div class="pull-left">
                                <span class="mandatorynew">*</span>
                            </div>
                            <asp:TextBox ID="txtHost" runat="server"></asp:TextBox>
                            <asp:HiddenField ID="hfHostID" runat="server" />
                            <asp:Button ID="btnHost" runat="server" Style="display: none;" />
                            <asp:RequiredFieldValidator ID="rfHost" runat="server" ControlToValidate="txtHost" Display="None" ValidationGroup="SaveVisit" meta:resourcekey="rfHost" CssClass="mandatory"> </asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-3">
                            <div class="pull-left">
                                <asp:Label ID="lblExtension" runat="server" Text="<%$Resources:Strings, Extension %>"></asp:Label>
                            </div>

                            <asp:TextBox ID="txtExtension" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <div class="pull-left">
                                <asp:Label ID="lblGuestTotal" runat="server" meta:resourcekey="lblGuestTotal"></asp:Label>
                            </div>

                            <asp:TextBox ID="txtGuestTotal" runat="server" onkeypress="return IsNumber(event)"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <div class="pull-left">
                                <asp:Label ID="lblRequestBy" runat="server" meta:resourcekey="lblRequestBy"></asp:Label>
                            </div>

                            <asp:TextBox ID="txtRequestBy" runat="server"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-3">
                            <asp:Panel ID="pnlFocalPoint" runat="server" Visible="false" Enabled="false">
                                <div class="pull-left">
                                    <asp:Label ID="lblFocalPointInfo" runat="server" CssClass="newHeaderPagetxt" Text="<%$ Resources:Strings,lblFocalPointInfo %>"></asp:Label>
                                </div>
                                <div class="pull-left">
                                    <span class="mandatorynew">*</span>
                                </div>
                                <asp:DropDownList ID="ddlFocalPoint" runat="server" AppendDataBoundItems="True"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfFocalPoint" runat="server" InitialValue="-1" ControlToValidate="ddlFocalPoint" Display="None" ValidationGroup="SaveVisit" meta:resourcekey="rfFocalPoint" SetFocusOnError="true"> </asp:RequiredFieldValidator>
                            </asp:Panel>
                        </div>
                    </div>
                    <fieldset class="fieldset">
                        <legend>

                            <asp:Label ID="name" runat="server" CssClass="newHeaderPagetxt" Text="<%$ Resources:Strings,MeetingLocation %>"></asp:Label>
                        </legend>

                        <div class="row">
                            <div class="col-md-3">
                                <div class="pull-left">
                                    <asp:Label ID="lblBuilding" runat="server" Text="<%$ Resources:Strings,Building %>"></asp:Label>
                                </div>
                                <div class="pull-left">
                                    <span class="mandatorynew">*</span>
                                </div>
                                <asp:DropDownList ID="ddlBuildings" runat="server" AppendDataBoundItems="True" Enabled="false">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfBuildings" runat="server" ControlToValidate="ddlBuildings" Display="None" InitialValue="-1" ValidationGroup="SaveVisit" meta:resourcekey="rfBuildings"> </asp:RequiredFieldValidator>

                            </div>

                            <div class="col-md-3">
                                <div class="pull-left">
                                    <asp:Label ID="lblFloor" runat="server" Text="<%$ Resources:Strings,Floor %>"></asp:Label>
                                </div>
                                <div class="pull-left">
                                    <span class="mandatorynew">*</span>
                                </div>

                                <asp:DropDownList ID="ddlFloor" runat="server" AppendDataBoundItems="True" AutoPostBack="true"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfFloor" runat="server" ControlToValidate="ddlFloor" Display="None" InitialValue="-1" ValidationGroup="SaveVisit" meta:resourcekey="rfFloor"> </asp:RequiredFieldValidator>
                            </div>
                            <asp:Panel ID="pnlDDLMeetingLocation" runat="server">
                                <div class="col-md-3">

                                    <div class="pull-left">
                                        <asp:Label ID="lblRoom" runat="server" Text="<%$ Resources:Strings,MeetingRooms %>"></asp:Label>
                                    </div>
                                    <div class="pull-left">
                                        <span class="mandatorynew">*</span>
                                    </div>
                                    <asp:DropDownList ID="ddlMeetingLocation" runat="server" AppendDataBoundItems="True" AutoPostBack="true">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfMetingLocation" runat="server" ControlToValidate="ddlMeetingLocation"
                                        Display="None" InitialValue="-1" ValidationGroup="SaveVisit" meta:resourcekey="rfMetingLocation"> </asp:RequiredFieldValidator>

                                </div>
                            </asp:Panel>
                            <asp:Panel ID="pnltxtMeetingLocation" runat="server" Enabled="false" Visible="false">
                                <div class="col-md-3">

                                    <div class="pull-left">
                                        <asp:Label ID="lblMeetingLocation" runat="server" Text="<%$ Resources:Strings,MeetingLocation %>"></asp:Label>
                                    </div>
                                    <div class="pull-left">
                                        <span class="mandatorynew">*</span>
                                    </div>
                                    <asp:TextBox ID="txtMeetingLocation" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rftxtMeetingLocation" runat="server" ControlToValidate="txtMeetingLocation"
                                        Display="None" ValidationGroup="SaveVisit" meta:resourcekey="rftxtMeetingLocation"> </asp:RequiredFieldValidator>

                                </div>
                            </asp:Panel>
                        </div>

                    </fieldset>
                    <fieldset class="fieldset">
                        <legend>
                            <asp:Label ID="lblGateInfo" runat="server" CssClass="newHeaderPagetxt" Text="<%$ Resources:Strings,GateInformation %>"></asp:Label>
                        </legend>
                        <div class="row">
                            <div class="col-md-3">
                                <div class="pull-left">
                                    <asp:Label ID="lblVipVisitType" runat="server" meta:resourcekey="lblVipVisitType"></asp:Label>
                                </div>
                                <div class="pull-left">
                                    <span class="mandatorynew">*</span>
                                </div>
                                <asp:DropDownList ID="ddlVisitType" runat="server" AppendDataBoundItems="True" Enabled="false">
                                    <asp:ListItem Text='<%$ Resources:Strings,EVS %>' Value="1"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfVisitType" runat="server" ControlToValidate="ddlVisitType"
                                    Display="None" InitialValue="-1" ValidationGroup="SaveVisit" meta:resourcekey="rfVisitType"> </asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-3">
                                <div class="pull-left">
                                    <asp:Label ID="lblParkingType" runat="server" meta:resourcekey="lblParkingType"></asp:Label>
                                </div>
                                <asp:DropDownList ID="ddlParkingType" runat="server" AppendDataBoundItems="True">
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-3">
                                <div class="pull-left">
                                    <asp:Label ID="lblEntryPoint" runat="server" meta:resourcekey="lblEntryPoint"></asp:Label>
                                </div>
                                <div class="pull-left">
                                    <span class="mandatorynew">*</span>
                                </div>
                                <asp:DropDownList ID="ddlEntryPoint" runat="server" AppendDataBoundItems="True" AutoPostBack="true">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfDDLEntryPoint" runat="server" ControlToValidate="ddlEntryPoint"
                                    Display="None" InitialValue="-1" ValidationGroup="SaveVisit" meta:resourcekey="rfDDLEntryPoint"> </asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-3">
                                <asp:Panel ID="pnltxtEntryPoint" runat="server" Enabled="false" Visible="false">
                                    <div class="pull-left">
                                        <asp:Label ID="lblEntryPointName" runat="server" meta:resourcekey="lblEntryPointName"></asp:Label>
                                    </div>
                                    <div class="pull-left">
                                        <span class="mandatorynew">*</span>
                                    </div>
                                    <asp:TextBox ID="txtEntryPoint" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rftxtEntryPoint" runat="server" ControlToValidate="txtEntryPoint"
                                        Display="None" ValidationGroup="SaveVisit" meta:resourcekey="rftxtEntryPoint"> </asp:RequiredFieldValidator>
                                </asp:Panel>
                            </div>
                        </div>
                    </fieldset>

                    <div class="row">
                        <div class="col-md-6">
                            <div class="pull-left">
                                <asp:Label ID="lblVisitNotes" runat="server" meta:resourcekey="lblNotes"></asp:Label>
                            </div>
                            <asp:TextBox ID="txtVisitNotes" TextMode="MultiLine" meta:resourcekey="Strings" runat="server" PlaceHolder="<%$Resources:Strings, Maximum100Characters %>"></asp:TextBox>

                        </div>
                    </div>

                </div>

            </div>
            <div class="Svpanel">
                <h3 class="clearfix" data-toggle="collapse" data-target="#rt02">
                    <span class="pull-left">
                        <i class="fa fa-user-o fa-fw" aria-hidden="true"></i>
                        <asp:Label ID="lblVisitorsDetails" runat="server" meta:resourcekey="lblVisitorsTitle"></asp:Label>
                    </span>
                    <span class="pull-right">
                        <i class="fa fa-angle-down" aria-hidden="true"></i>
                    </span>
                </h3>
                <div id="rt02" class="collapse in">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="row divEditMode">
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblVisitorType" runat="server" meta:resourcekey="lblVisitorType"></asp:Label>
                                    </div>
                                    <div class="pull-left">
                                        <span class="mandatorynew">*</span>
                                    </div>
                                    <asp:DropDownList ID="ddlVisitorType" runat="server">
                                        <asp:ListItem Selected="True" meta:resourcekey="dllVisitorVisitors" Text="Visitor" Value="0"></asp:ListItem>
                                        <asp:ListItem meta:resourcekey="ddlVisitorFocalPoint" Value="1"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="row divEditMode">
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblVisitorTitle" runat="server" meta:resourcekey="lblVisitorTitle"></asp:Label>
                                    </div>
                                    <div class="pull-left">
                                        <span class="mandatorynew">*</span>
                                    </div>
                                    <asp:TextBox ID="txtVisitorTitle" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfVisitorTitle" runat="server" meta:resourcekey="rfVisitorTitle"
                                        ControlToValidate="txtVisitorTitle" Display="None" SetFocusOnError="True" ValidationGroup="SaveVisitor"></asp:RequiredFieldValidator>
                                </div>
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblVisitorName" runat="server" Text="<%$ Resources:Strings,VisitorName %>"></asp:Label>
                                    </div>
                                    <div class="pull-left">
                                        <span class="mandatorynew">*</span>
                                    </div>
                                    <asp:TextBox ID="txtVisitorName" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfVisitorName" runat="server" meta:resourcekey="rfVisitorName"
                                        ControlToValidate="txtVisitorName" Display="None" SetFocusOnError="True" ValidationGroup="SaveVisitor"></asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator Display="None" ControlToValidate="txtVisitorName" ID="reFullName" ValidationExpression="^[\u0621-\u064Aa-zA-Z\-_\s]+$" runat="server" ErrorMessage="Only alphabets required and no special characters for Visitor Name." ValidationGroup="SaveVisitor"></asp:RegularExpressionValidator>

                                </div>
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblVisitorCompany" runat="server" Text="<%$ Resources:Strings,Company %>"></asp:Label>
                                    </div>
                                    <asp:TextBox ID="txtVisitorCompany" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblVisitorNo" runat="server" Text="<%$ Resources:Strings,MobileNo %>"></asp:Label>
                                    </div>
                                    <asp:TextBox ID="txtVisitorContactNo" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblVisitorEmail" runat="server" Text="<%$ Resources:Strings,Email %>"></asp:Label>
                                    </div>
                                    <asp:TextBox ID="txtVisitorEmail" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblVisitorNationality" runat="server" Text="<%$ Resources:Strings,Nationality %>"></asp:Label>
                                    </div>
                                    <asp:DropDownList ID="ddlVisitorNationality" runat="server" AppendDataBoundItems="true"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="row divEditMode" id="divVisitorSave">
                                <div class="col-md-12">
                                    <asp:Button ID="btnSaveVisitor" SkinID="add" runat="server" CssClass="button" meta:resourcekey="AddVisitor" ValidationGroup="SaveVisitor" />
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-md-12">
                                    <div class="table-responsive coloricon visit-table-block rd-block-visit">
                                        <asp:GridView ID="gvVisitors" runat="server" AllowPaging="True" AutoGenerateColumns="False" CssClass="mGrid" Width="100%">
                                            <AlternatingRowStyle CssClass="alt" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="#">
                                                    <ItemTemplate>
                                                        <%#Container.DataItemIndex + 1%>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="20px" />
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="Title" SortExpression="Title" meta:resourcekey="gvVisitorsTitle" />
                                                <asp:BoundField DataField="Name" SortExpression="Name" meta:resourcekey="gvVisitorsName" />
                                                <asp:BoundField DataField="Company" SortExpression="Company" meta:resourcekey="gvVisitorsCompany" />
                                                <asp:BoundField DataField="Phone" SortExpression="Phone" meta:resourcekey="gvVisitorsPhone" />
                                                <asp:BoundField DataField="Email" SortExpression="Email" meta:resourcekey="gvVisitorsEmail" />
                                                <asp:BoundField DataField="Nationality" SortExpression="Nationality" meta:resourcekey="gvVisitorsNationality" />
                                                <asp:TemplateField meta:resourcekey="gvVisitorsType">
                                                    <ItemTemplate>
                                                        <%#IIf(Eval("IsFocalPoint") = 1, "Focal Point", "Visitor") %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <table cellpadding="1" cellspacing="1" border="0">
                                                            <tr>
                                                                <td style="border-width: 0px;">
                                                                    <asp:ImageButton ID="imgEdit" runat="server" CausesValidation="False" TabIndex="1" ImageAlign="AbsMiddle" ImageUrl="../UserControls/img/edit.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,imgEdit %>" CommandName="Upd" CommandArgument='<%# Eval("VisitorID") %>' />
                                                                </td>
                                                                <td style="border-width: 0px;">
                                                                    <asp:ImageButton ID="imgDelete" runat="server" CausesValidation="False" TabIndex="1" ImageAlign="AbsMiddle" ImageUrl="../UserControls/img/deleten.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,ImgDel %>" OnClientClick=<%# String.Format("return ShowConfirm(this, '{0}')", IIf(Lang = 0, Messages.DeleteConfirmEn, Messages.DeleteConfirmAr)) %> />
                                                                    <asp:Button ID="btnDel" runat="server" CommandName="Del" CommandArgument='<%# Eval("VisitorID") %>' ClientIDMode="Static" CssClass="btnDel" Style="display: none;" data-cancel="cancel" CausesValidation="false" />
                                                                </td>
                                                            </tr>
                                                        </table>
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
            <div class="Svpanel">
                <h3 class="clearfix" data-toggle="collapse" data-target="#rt03">
                    <span class="pull-left">
                        <i class="fa fa-user-o fa-fw" aria-hidden="true"></i>
                        <asp:Label ID="Label1" runat="server" meta:resourcekey="lblVehicle"></asp:Label>
                    </span>
                    <span class="pull-right">
                        <i class="fa fa-angle-down" aria-hidden="true"></i>
                    </span>
                </h3>
                <div id="rt03" class="collapse in">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="row divEditMode">
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblPlateNo" runat="server" meta:resourcekey="lblPlateNo"></asp:Label>
                                    </div>
                                    <div class="pull-left">
                                        <span class="mandatorynew">*</span>
                                    </div>
                                    <asp:TextBox ID="txtPlateNo" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfPlateNo" runat="server" meta:resourcekey="rfPlateNo"
                                        ControlToValidate="txtPlateNo" Display="None" SetFocusOnError="True" ValidationGroup="SaveVechile"></asp:RequiredFieldValidator>
                                </div>
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblEmirates" runat="server" Text="<%$ Resources:Strings,Emirates %>"></asp:Label>
                                    </div>
                                    <div class="pull-left">
                                        <span class="mandatorynew">*</span>
                                    </div>
                                    <asp:DropDownList ID="ddlEmirates" runat="server" AppendDataBoundItems="true"></asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfEmirates" runat="server" ErrorMessage="<%$ Resources:Strings,rfEmirates %>" ControlToValidate="ddlEmirates" Display="None" SetFocusOnError="True" ValidationGroup="SaveVechile" InitialValue="-1"></asp:RequiredFieldValidator>
                                </div>
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblPlateColor" runat="server" meta:resourcekey="lblPlateColor"></asp:Label>
                                    </div>
                                    <asp:TextBox ID="txtPlateColor" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblCategoryNo" runat="server" meta:resourcekey="lblCategoryNo"></asp:Label>
                                    </div>
                                    <asp:TextBox ID="txtCategoryNo" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row divEditMode">
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblVehicleType" runat="server" meta:resourcekey="lblVehicleType"></asp:Label>
                                    </div>
                                    <asp:TextBox ID="txtVehicleType" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblDriverName" runat="server" meta:resourcekey="lblDriverName"></asp:Label>
                                    </div>
                                    <asp:TextBox ID="txtDriverName" runat="server"></asp:TextBox>
                                    <asp:RegularExpressionValidator Display="None" ControlToValidate="txtDriverName" ID="RegularExpressionValidator1" ValidationExpression="[a-zA-Z ]*$" runat="server" ErrorMessage="Only alphabets required and no special characters for Driver Name." ValidationGroup="SaveVechile"></asp:RegularExpressionValidator>
                                </div>
                                <div class="col-md-3">
                                    <div class="pull-left">
                                        <asp:Label ID="lblMobile" runat="server" meta:resourcekey="lblMobile"></asp:Label>
                                    </div>
                                    <asp:TextBox ID="txtMobile" runat="server"></asp:TextBox>
                                </div>
                                <br />
                                <div class="col-md-3" id="divVechileSave">
                                    <asp:Button ID="btnSaveVechile" SkinID="Save" runat="server" CssClass="button" meta:resourcekey="btnSaveVechile" ValidationGroup="SaveVechile" />
                                </div>
                                <div class="space">
                                </div>
                                <div class="clear">
                                </div>

                            </div>
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="table-responsive coloricon visit-table-block rd-block-visit">
                                        <asp:GridView ID="gvVehicle" runat="server" AllowPaging="True" AutoGenerateColumns="False" CssClass="mGrid" Width="100%">
                                            <AlternatingRowStyle CssClass="alt" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="#">
                                                    <ItemTemplate>
                                                        <%#Container.DataItemIndex + 1%>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="20px" />
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="PlateNo" SortExpression="PlateNo" meta:resourcekey="gvPlateNo" />
                                                <asp:BoundField DataField="PlateColor" SortExpression="PlateColor" meta:resourcekey="gvPlateColor" />
                                                <asp:BoundField DataField="CategoryNo" SortExpression="CategoryNo" meta:resourcekey="gvCategoryNo" />
                                                <asp:BoundField DataField="VehicleType" SortExpression="VehicleType" meta:resourcekey="gvVehicleType" />
                                                <asp:BoundField DataField="DriverName" SortExpression="DriverName" meta:resourcekey="gvDriverName" />
                                                <asp:BoundField DataField="Mobile" SortExpression="Mobile" meta:resourcekey="gvDriverMobile" />
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <table cellpadding="1" cellspacing="1" border="0">
                                                            <tr>
                                                                <td style="border-width: 0px;">
                                                                    <asp:ImageButton ID="imgEdit" runat="server" CausesValidation="False" TabIndex="1" ImageAlign="AbsMiddle" ImageUrl="../UserControls/img/edit.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,imgEdit %>" CommandName="Upd" CommandArgument='<%# Eval("VehicleID") %>' />
                                                                <td style="border-width: 0px;">
                                                                    <asp:ImageButton ID="imgDelete" runat="server" CausesValidation="False" TabIndex="1" ImageAlign="AbsMiddle" ImageUrl="../UserControls/img/deleten.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,ImgDel %>" OnClientClick=<%# String.Format("return ShowConfirm(this, '{0}')", IIf(Lang = 0, Messages.DeleteConfirmEn, Messages.DeleteConfirmAr)) %> />
                                                                    <asp:Button ID="btnDel" runat="server" CommandName="Del" CommandArgument='<%# Eval("VehicleID") %>' ClientIDMode="Static" CssClass="btnDel" Style="display: none;" data-cancel="cancel" CausesValidation="false" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" Width="80px"></ItemStyle>
                                                </asp:TemplateField>
                                            </Columns>
                                            <EmptyDataTemplate>
                                                <div class="no-notification">
                                                    <asp:Label ID="lblNoData" runat="server" Text="<%$ Resources:Strings,NoData %>"></asp:Label>
                                                </div>
                                            </EmptyDataTemplate>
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
            <div class="Svpanel" id="divVisitSave">
                <div class="row">
                    <div class="col-md-12">
                        <asp:Panel ID="pnlComments" runat="server">
                            <div class="row">
                                <div class="col-md-12">
                                    <asp:Label ID="lblNotes" runat="server" meta:resourcekey="lblNotes"></asp:Label>
                                    <asp:TextBox ID="txtNotes" runat="server" TextMode="MultiLine"></asp:TextBox>
                                </div>
                            </div>
                        </asp:Panel>
                        <div class="row">
                            <div class="col-md-12">
                                <div class="table-responsive res-width  coloricon visit-table-block rd-block-visit">
                                    <div class="inline-block12">
                                        <asp:Button ID="btnDraftSave" runat="server" SkinID="Savedraft" meta:resourcekey="btnSaveDraft" ValidationGroup="SaveVisit" />
                                    </div>
                                    <div class="inline-block12">
                                        <asp:DataList ID="dlStatus" runat="server" CellPadding="10" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="btn-area-dynamic">
                                            <ItemTemplate>
                                                <div class='<%#Eval("Style") %>'>
                                                    <asp:Button ID="btnVisitFnish" runat="server" Text='<%#IIf(Lang = 0, Eval("Desc_En"), Eval("Desc_Ar")) %>' CommandName="FinishStatus" CommandArgument='<%#Eval("VStatusID") %>' ValidationGroup='<%#IIf(Eval("MapStatusID") = 9, "SaveVisit", "") %>' />
                                                    <asp:HiddenField ID="hdMapStatusID" runat="server" Value='<%#Eval("MapStatusID") %>' />
                                                </div>
                                            </ItemTemplate>
                                        </asp:DataList>
                                    </div>
                                </div>
                                <div class="clear">
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>


            <script type="text/javascript">
                $(document).ready(function () {
                    HideButtons();
                    HostSearch();
                    SetVisitTime();
                    TimeOnChange();
                });

                function ShowStartDatePopup() {
                    $find("txtStartDateFrom").showPopup();
                }
                function ShowEndDatePopup() {
                    $find("txtEndDateFrom").showPopup();
                }
                function TimeOnChange() {
                    $('txtTimeFrom').on('changeTime', function () {
                        TimeDiff(this);
                    });
                }
                function SelectedStartDate() {
                    
                    //var chkSamDay = document.getElementById("<%=chkSameDate.ClientID%>")
                    var startDate = new Date(document.getElementById("<%=txtStartDateFrom.ClientID%>").value);
                    var dateEndPicker = $find("<%=txtEndDateFrom.ClientID %>");
                    //var dateStartPicker = $find("<%=txtStartDateFrom.ClientID %>");
                     dateEndPicker.set_selectedDate(startDate);
                    //if (chkSamDay.checked) {
                    //    dateEndPicker.set_selectedDate(startDate);
                    //}
                }

                function HideButtons() {
                    var action = document.getElementById("<%=hidenFieldHideButtons.ClientID%>")

                    if (action.value == "V") {
                        document.getElementById("divVisitorSave").style.display = "none";
                        document.getElementById("divVechileSave").style.display = "none";
                        document.getElementById("divVisitSave").style.display = "none";
                        var elements = document.getElementsByClassName("divEditMode")
                        for (var i = 0; i < elements.length; i++) {
                            elements[i].style.display = 'none';
                        }
                    }
                }

                function pageLoad() {
                    HideButtons();
                    HostSearch();
                    SetVisitTime();
                    TimeOnChange();
                    //SelectedStartDate();
                    //SelectedStartDate();

                }

                function HostSearch() {
                    var Lang = $("#hfMasterLang").val();
                    var AdnocGroupID = '<%=SessionVariables.LoginUser.CompanyGrpID %>'
                    var SectionID = 0
                    var DivisionID = 0
                    var UserID ='<%=SessionVariables.LoginUser.ID%>'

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
                            $("#<%=btnHost.ClientID %>").click();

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
                                $("#<%=hfHostID.ClientID %>").val("");
                            }
                        },
                        close: function (event, ui) {

                        }

                    });

                }

                function FullDay(ctrl) {
                    if (ctrl.checked === true) {
                        $("#txtTimeFrom").val(formatAMPM(new Date("01/01/" + new Date().getFullYear() + " " + '<%=SessionVariables.setupApp.StartVisitTime%>')));
                        $("#txtTimeTo").val(formatAMPM(new Date("01/01/" + new Date().getFullYear() + " " + '<%=SessionVariables.setupApp.EndVisitTime%>')));
                    }

                    else {

                        var now = new Date();
                        now.setMinutes(now.getMinutes() + 60); // timestamp
                        now = new Date(now); // Date object

                        $("#txtTimeFrom").val(formatAMPM(new Date()));
                        $("#txtTimeTo").val(formatAMPM(now));
                    }
                }

                function formatAMPM(date) {
                    var hours = date.getHours();
                    var minutes = date.getMinutes();
                    var ampm = hours >= 12 ? 'PM' : 'AM';
                    hours = hours % 12;
                    hours = hours ? hours : 12; // the hour '0' should be '12'
                    minutes = minutes < 10 ? '0' + minutes : minutes;
                    var strTime = hours + ':' + minutes + ' ' + ampm;
                    return strTime;
                }

                function IsNumber(evt) {

                    evt = (evt) ? evt : window.event;
                    var charCode = (evt.which) ? evt.which : evt.keyCode;
                    if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                        return false;
                    }
                    var txtGuestTotal = $("#<%=txtGuestTotal.ClientID %>").val().length;
                    if (txtGuestTotal >= 2) {
                        return false;
                    }
                    return true;
                }


                function TimeDiff(StartDate) {

                    var visitTime = parseInt(<%=SessionVariables.setupApp.DefaultVisitTime%>);
                    var VistHours = 0;
                    var VisitMinutes = 0;
                    if (visitTime > 60) {
                        VistHours = Math.floor(visitTime / 60);
                        VisitMinutes = visitTime % 60;
                    }
                    else {
                        VisitMinutes = visitTime;
                    }
                    var time = $(StartDate).val().split(" ")[0];
                    var mode = $(StartDate).val().split(" ")[1];
                    var hour = time.split(":")[0];
                    var min = time.split(":")[1]

                    var NewHours = parseInt(hour) + parseInt(VistHours);
                    var NewMinutes = parseInt(min) + parseInt(VisitMinutes);
                    if (NewMinutes >= 60) {
                        NewHours = NewHours + (Math.floor(NewMinutes / 60));
                        NewMinutes = NewMinutes % 60
                    }
                    if (NewMinutes == 0) {
                        NewMinutes = "00";
                    }
                    if (NewHours > 12) {
                        $('#<%=txtTimeTo.ClientID %>').val("0" + (NewHours - 12).toString() + ":" + NewMinutes.toString() + " PM");
                    }
                    else if (NewHours == 12) {
                        $('#<%=txtTimeTo.ClientID %>').val(NewHours.toString() + ":" + NewMinutes.toString() + " PM");
                    }
                    else {

                        if (NewHours < 10) {
                            $('#<%=txtTimeTo.ClientID %>').val("0" + NewHours.toString() + ":" + NewMinutes.toString() + " " + mode);
                        }
                        else {
                            $('#<%=txtTimeTo.ClientID %>').val(NewHours.toString() + ":" + NewMinutes.toString() + " " + mode);
                        }

                    }


                }

                function compareTime(sender, args) {

                    var mode1 = $("#<%=txtTimeFrom.ClientID%>").val().split(" ")[1];
                    var mode2 = $("#<%=txtTimeTo.ClientID %>").val().split(" ")[1];
                    var visitTime = $("#<%=txtTimeFrom.ClientID%>").val().split(" ")[0];
                    var leaveTime = $("#<%=txtTimeTo.ClientID %>").val().split(" ")[0];

                    if (mode1 == "PM") {
                        var hour = visitTime.split(":")[0];
                        if (hour == "12") {
                            visitTime = (parseInt(visitTime.split(":")[0])) + ":" + visitTime.split(":")[1]
                        }
                        else {
                            visitTime = (parseInt(visitTime.split(":")[0]) + 12) + ":" + visitTime.split(":")[1]
                        }

                    }
                    if (mode2 == "PM") {
                        var hour = leaveTime.split(":")[0];
                        if (hour == "12") {
                            leaveTime = (parseInt(leaveTime.split(":")[0])) + ":" + leaveTime.split(":")[1]
                        }
                        else {
                            leaveTime = (parseInt(leaveTime.split(":")[0]) + 12) + ":" + leaveTime.split(":")[1]
                        }

                    }
                    //new Date(year, month, day, hours, minutes, seconds, milliseconds)
                    var starttime = new Date(0, 0, 0, visitTime.split(":")[0], visitTime.split(":")[1]);
                    var endtime = new Date(0, 0, 0, leaveTime.split(":")[0], leaveTime.split(":")[1]);
                    if (endtime >= starttime) {
                        args.IsValid = true;


                    }
                    else {
                        args.IsValid = false;

                    }


                }

                function SetVisitTime() {
                    VisitTime = '<%=SessionVariables.setupApp.StartVisitTime%>';

                    $("#<%=txtTimeFrom.ClientID %>").timepicker({

                        "step": $("#<%=SessionVariables.setupApp.DefaultVisitInterval%>").val(),
                        "minTime": VisitTime,
                        "maxTime": '<%=SessionVariables.setupApp.EndVisitTime%>',
                        'timeFormat': 'h:i A'
                    });

                    $("#<%=txtTimeTo.ClientID %>").timepicker({
                        "step": '<%=SessionVariables.setupApp.DefaultVisitInterval%>',
                        "minTime": VisitTime,
                        "maxTime": '<%=SessionVariables.setupApp.EndVisitTime%>',
                        'timeFormat': 'h:i A'
                    });
                }


            </script>
        </ContentTemplate>
    </asp:UpdatePanel>


</asp:Content>

