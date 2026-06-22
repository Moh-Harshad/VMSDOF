<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false" CodeFile="Visit_Status_List_Report.aspx.vb" Inherits="RPT_Visit_Status_List_Report" %>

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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:PageHeader ID="PageHeader1" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" >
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
                        <asp:Label ID="lblBuildingsAd" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblLocation"></asp:Label>
                         <asp:DropDownList ID="ddlbuilding" runat="server" AppendDataBoundItems="true"></asp:DropDownList>

                    </div> 
                </div>
              
                <div class="row">
                    <div class="col-xs-12">
                        <asp:Button ID="btn_Show" runat="server" meta:resourcekey="btn_Show" SkinID="Show" />
                         <asp:Button ID="btnExcel" runat="server" SkinID="Show" Text="To Excel"  meta:resourcekey="btnExcel"/>
                        <asp:Button ID="btnclear" runat="server" meta:resourcekey="btnclear" SkinID="Clear" />
                     
                    </div>
                </div>




            </div>


        </ContentTemplate>
       
           
    </asp:UpdatePanel>
   
</asp:Content>

