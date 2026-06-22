<%@ Page Title="" Language="VB" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false" CodeFile="ReceptionistActivityReport.aspx.vb" Inherits="RPT_ReceptionistActivityReport" Theme="SvTheme" Culture="auto" UICulture="auto" %>

<%@ Register Src="~/UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript">
        function ShowFromDatePopup() {
            $find("<%= txtFromDate.ClientID %>").showPopup();
        }

        function ShowToDatePopup() {
            $find("<%= txtTodate.ClientID %>").showPopup();
        }
    </script>
    <style type="text/css">
        .TotalCss {
            font-weight: bold !important;
            background-color: #ccc;
            color: black !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:PageHeader ID="PageHeader1" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="Svpanel">
                <div class="row">
                    <div class="col-md-4">
                        <asp:Label ID="lblfrom" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblfrom"></asp:Label>
                        <asp:Label ID="lblFromDateFormat" runat="server" SkinID="help1">dd/mm/yyyy</asp:Label>
                        <Telerik:RadDatePicker ID="txtFromDate" Width="200px" runat="server" TabIndex="1" Calendar-FirstDayOfWeek="Monday"
                            MinDate="1900-01-01" PopupDirection="BottomRight">
                            <Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" ViewSelectorText="x" runat="server">
                                <SpecialDays>


                                    <Telerik:RadCalendarDay Repeatable="Today">
                                        <ItemStyle CssClass="rcToday" />
                                    </Telerik:RadCalendarDay>
                                </SpecialDays>
                            </Calendar>
                            <DatePopupButton ImageUrl="" HoverImageUrl="" TabIndex="1"></DatePopupButton>
                            <DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" TabIndex="1" runat="server">
                                <ClientEvents OnFocus="ShowFromDatePopup" />
                            </DateInput>
                        </Telerik:RadDatePicker>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtFromDate">*</asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-4">
                        <asp:Label ID="lblTo" runat="server" meta:resourcekey="lblTo"></asp:Label>
                        <asp:Label ID="lblToDateFormat" runat="server" SkinID="help1">dd/mm/yyyy</asp:Label>
                        <Telerik:RadDatePicker ID="txtTodate" Width="200px" runat="server" TabIndex="1" MinDate="1900-01-01" Calendar-FirstDayOfWeek="Monday">
                            <Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" ViewSelectorText="x" runat="server">
                                <SpecialDays>
                                    <Telerik:RadCalendarDay Repeatable="Today">
                                        <ItemStyle CssClass="rcToday" />
                                    </Telerik:RadCalendarDay>
                                </SpecialDays>
                            </Calendar>
                            <DatePopupButton ImageUrl="" HoverImageUrl="" TabIndex="1"></DatePopupButton>
                            <DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" TabIndex="1" runat="server">
                                <ClientEvents OnFocus="ShowToDatePopup" />
                            </DateInput>
                        </Telerik:RadDatePicker>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtTodate">*</asp:RequiredFieldValidator>
                    </div>
                     <div class="col-md-4">
                        <asp:Label ID="lblReceptionist" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblReceptionist"></asp:Label>
                        <asp:DropDownList ID="ddlReceptionist" runat="server" AppendDataBoundItems="true"></asp:DropDownList>

                    </div>
                </div>
            
                <div class="row">
                    <div class="col-xs-12">
                        <asp:Button ID="btnSearch" runat="server" SkinID="Search" Text="Search" CssClass="btn btn-primary" meta:resourcekey="btnSearch" />
                        <asp:Button ID="btnExcel" runat="server" SkinID="Excel" Text="Export to Excel" CssClass="btn btn-primary" meta:resourcekey="btnSearch" Visible="false" />
                    </div>
                </div>
                </div>
                <div class="row">
                    <div class="col-xs-12">
                        <asp:Panel ID="pnlReport" runat="server" Visible="false">
                            <div class="row">
                                <div class="col-xs-12">
                                    <asp:Label ID="Label1" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblReceptionist"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-xs-12">
                                    <div class="main-visit-table-block">
                                        <div class="table-responsive coloricon visit-table-block">
                                        <asp:GridView ID="gvReceptionist" runat="server" AutoGenerateColumns="False" CssClass="mGrid" Width="100%" AllowPaging="false" ShowFooter="true" FooterStyle-CssClass="TotalCss">
                                            <Columns>
                                                
                                                <asp:BoundField DataField="UserID" meta:resourcekey="gvUserID" />
                                               
                                                <asp:BoundField DataField="User_FullName" meta:resourcekey="gvUserFullName" />
                                                <asp:BoundField DataField="TotalApp" meta:resourcekey="gvTotalApp" />
                                                <asp:BoundField DataField="TotalCheckIn" meta:resourcekey="gvTotalCheckIn" />
                                                <asp:BoundField DataField="TotalCheckOut" meta:resourcekey="gvTotalCheckOut" />
                                                <asp:TemplateField meta:resourcekey="gvTotal" ItemStyle-CssClass="TotalCss" HeaderStyle-CssClass="TotalCss">
                                                    <ItemTemplate>
                                                        <%#Eval("TotalApp") + Eval("TotalCheckIn") + Eval("TotalCheckOut") %>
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
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-xs-12">
                                    <asp:Label ID="Label2" runat="server" CssClass="Profiletitletxt" Text="<%$ Resources:Strings,KIOSK %>" ></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-xs-12">
                                    <div class="main-visit-table-block">
                                        <div class="table-responsive coloricon visit-table-block">
                                        <asp:GridView ID="gvKiosk" runat="server" AutoGenerateColumns="False" CssClass="mGrid" Width="100%" AllowPaging="false">
                                            <Columns>
                                                <asp:BoundField DataField="TransactionDoneBy" meta:resourcekey="gvSource" ItemStyle-CssClass="TotalCss" />
                                                <asp:BoundField DataField="TotalCheckIn" meta:resourcekey="gvTotalCheckIn" ItemStyle-CssClass="TotalCss"  />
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
                            </div>
                        </asp:Panel>
                    </div>
                </div>
          
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExcel" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

