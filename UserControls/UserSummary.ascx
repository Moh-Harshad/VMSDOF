<%@ Control Language="VB" AutoEventWireup="false" CodeFile="UserSummary.ascx.vb"
    Inherits="UserControls_UserSummary" %>
<script type="text/javascript"> 
    function ShowDate_Popup(pickerID) {
        
        var datePicker = $find(pickerID);
        var textBox = datePicker.get_textBox();
        var popupElement = datePicker.get_popupContainer();
        var dimensions = datePicker.getElementDimensions(popupElement);
        var position = datePicker.getElementPosition(textBox);
        console.log(position.x)
        console.log(position.y)
        datePicker.showPopup(position.x, (position.y + 35));
    }
    function ShowDatePopup() {
        $find("<%= raddateSearch.ClientID %>").showPopup();
    }
</script>
<style type="text/css">
   .data-picker-home-page .SvCalendar .riSingle .riTextBox[type="text"]
    {
        color: #000 !important;
        border-bottom: 1px solid #000 !important;
    }
</style>
<div class="voucher-count">
    <div class="headh3">
        <div class="row">
            <div class="col-md-10">
                <i class="vouchericon"></i>
                <asp:Label ID="lblvisit0" runat="server" meta:resourcekey="lblvisit" SkinID="inline"></asp:Label>
                <asp:Label ID="lblvisit1" runat="server" meta:resourcekey="lblvisit" SkinID="inline"></asp:Label>
            </div>
            <div class="col-md-2">
                <div class="row">
                    <%--<div class="col-sm-6">
                        <asp:DropDownList ID="ddlLocation" runat="server" AutoPostBack="true" AppendDataBoundItems="true"></asp:DropDownList>
                    </div>--%>
                   <div class="col-sm-6 hide">
                        <asp:Label ID="lblvisit" runat="server" meta:resourcekey="lblvisit" SkinID="inline-calender"></asp:Label>
                    </div>
                    <div class="col-sm-12 data-picker-home-page" style ="color:black">
                        <Telerik:RadDatePicker ID="raddateSearch" runat="server" ClientIDMode="Static" TabIndex="1" MinDate="1900-01-01" Calendar-FirstDayOfWeek="Monday"
                            Culture="en-US" HiddenInputTitleAttibute="Visually hidden input created for functionality purposes."
                            meta:resourcekey="dtpDealingDateResource1" WrapperTableSummary="Table holding date picker control for selection of dates."
                            PopupDirection="BottomLeft" AutoPostBack ="true" >
                            
                            <Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" ViewSelectorText="x">
                                <SpecialDays>
                                    <Telerik:RadCalendarDay Repeatable="Today" Date="" meta:resourcekey="RadCalendarDayResource1">
                                        <ItemStyle CssClass="rcToday" />
                                    </Telerik:RadCalendarDay>
                                </SpecialDays>
                            </Calendar>
                            <DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" TabIndex="1" LabelWidth="64px">
                                <ClientEvents OnFocus="ShowDatePopup" />
                            </DateInput>

                        </Telerik:RadDatePicker>
                    </div>
                </div>
            </div>
        </div>

    </div>

    <div class="voucherdaysarea">
        <div class="box">
            <div class="inner-section-box">
                <div class="dashbaord-icons">
                    <asp:Image ID="Image01" ImageUrl="~/assets/img/icon-1.png" runat="server" />
                </div>
                <div class="dashbaord-contents">
                    <asp:Label ID="lblexpected" runat="server"></asp:Label>
                    <asp:Label ID="lblExpectedVisitors" runat="server" Text="<%$Resources:Strings, ExpectedVisitors %>" SkinID="Todaytxt"></asp:Label>
                </div>
            </div>
        </div>
        <div class="box">
            <div class="inner-section-box">
                <div class="dashbaord-icons cir-bglight-green">
                    <asp:Image ID="Image02" ImageUrl="~/assets/img/icon-2.png" runat="server" />
                </div>
                <div class="dashbaord-contents">
                    <asp:Label ID="lblin" runat="server"></asp:Label>
                    <asp:Label ID="lblCheckInVisitors" runat="server" Text="<%$Resources:Strings, CheckInVisitors %>" SkinID="Todaytxt"></asp:Label>
                </div>
            </div>
        </div>
        <div class="box">
            <div class="inner-section-box">
                <div class="dashbaord-icons cir-bglight-red">
                    <asp:Image ID="Image03" ImageUrl="~/assets/img/icon-3.png" runat="server" />
                </div>
                <div class="dashbaord-contents">
                    <asp:Label ID="lblout" runat="server" Text="0"></asp:Label>
                    <asp:Label ID="lblCheckOutVisitors" runat="server" Text="<%$Resources:Strings, CheckOutVisitors %>" SkinID="Todaytxt"></asp:Label>
                </div>
            </div>
        </div>
        <div class="box">
            <div class="inner-section-box">
                <div class="dashbaord-icons cir-bglight-yellow">
                    <asp:Image ID="Image5" ImageUrl="~/assets/img/icon-5.png" runat="server" />
                </div>
                <div class="dashbaord-contents">
                    <asp:Label ID="lblVipTotal" runat="server" Text="0"></asp:Label>
                    <asp:Label ID="lblVip" runat="server" Text="<%$Resources:Strings, Vip %>" SkinID="Todaytxt"></asp:Label>
                </div>
            </div>
        </div>
        <div class="box">
            <div class="inner-section-box">
                <div class="dashbaord-icons cir-bglight-blue">
                    <asp:Image ID="Image04" ImageUrl="~/assets/img/icon-4.png" runat="server" />
                </div>
                <div class="dashbaord-contents">
                    <asp:Label ID="lblsum" runat="server" Text="0"></asp:Label>
                    <asp:Label ID="lblTotalVisitors" runat="server" Text="<%$Resources:Strings, TotalVisitors %>" SkinID="Todaytxt"></asp:Label>
                </div>
            </div>
        </div>

    </div>
</div>
