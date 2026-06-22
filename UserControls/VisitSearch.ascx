<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Src="PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>

<%@ Control Language="VB" AutoEventWireup="false" CodeFile="VisitSearch.ascx.vb"
    Inherits="UserControls_VisitSearch" %>

<script type="text/javascript">
    $(document).ready(function () {
        SetVisitTime();
    });
    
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

<style>
    .voffset
    {
        margin-top: 5px;
    }
    
    
    .voffset1
    {
        margin-top: 10px;
    }
    
    
    .voffset2
    {
        margin-top: 15px;
    }
    
    
    .voffset3
    {
        margin-top: 20px;
    }
    
    
    .voffset4
    {
        margin-top: 25px;
    }
    
    .voffset5
    {
        margin-top: 35px;
    }
    
    .voffset6
    {
        margin-top: 50px;
    }
    
    .colour_pallet td, th
    {
        padding: 2px 6px;
    }
</style>
<uc1:PageHeader ID="PageHeader1" runat="server" />
<div class="Svpanel">
    <asp:UpdatePanel ID="upSearch" runat="server">
        <ContentTemplate>
            <div class="SearchWitTree">
                <div class="Svpanel">
                   <h3>
                       
                            <a data-toggle="collapse" href="#collapse1" class="collapse-link clearfix">
                                <span class="pull-left">
                                    <asp:Label ID="lblSearchTitle" runat="server" meta:resourcekey="lblSearchTitle" Style="display: inline-block !important;
                                        margin: 0px !important;"></asp:Label>
</span>
                                <span class="pull-right">
                                    <i class="fa fa-chevron-down pull-right"></i>
                              </span>
                            </a>
                        </h3>
                        <div id="collapse1" class="collapse in">
                         
                                <div class="row">
                                    <div class="col-md-3" runat="server" id="pnlDocYear" visible="false" > 
                                        <asp:Label ID="lblYear" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblYearResource1"></asp:Label>
                                        <asp:TextBox ID="txtDocYear" runat="server" Width="60px" TabIndex="1" CssClass="txtbox"
                                            MaxLength="4" meta:resourcekey="txtDocYearResource1"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtDocYear"
                                            CssClass="ValidationNew" SetFocusOnError="True" ValidationGroup="VoucherSet"
                                            ErrorMessage="*" meta:resourcekey="RequiredFieldValidator2Resource1"></asp:RequiredFieldValidator>
                                    </div>
                                    <div class="col-md-3">
                                        <asp:Label ID="lblSection" runat="server" Text="<%$Resources:Strings, Function %>"></asp:Label>
                                        <asp:DropDownList ID="ddlSection" runat="server" AutoPostBack="True" AppendDataBoundItems="True">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfSection" runat="server" ErrorMessage="*" ControlToValidate="ddlSection"
                                            Display="Dynamic" InitialValue="-1" ValidationGroup="SaveVisit"></asp:RequiredFieldValidator>
                                    </div>
                                    <div class="col-md-3">
                                        <asp:Label ID="lblDivisions" runat="server" Text="<%$Resources:Strings, Division %>"></asp:Label>
                                        <asp:DropDownList ID="ddlDivisions" runat="server" AutoPostBack="true" AppendDataBoundItems="True">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfDivision" runat="server" ErrorMessage="*" ControlToValidate="ddlDivisions"
                                            Display="Dynamic" InitialValue="-1" ValidationGroup="SaveVisit"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-3">
                                        <asp:Label ID="lblHost" runat="server" meta:resourcekey="lblHost"></asp:Label>
                                        <asp:DropDownList ID="ddlHost" runat="server" AppendDataBoundItems="True">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-3">
                                        <asp:Label ID="lblStatus" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblStatusResource1"></asp:Label>
                                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="dropDwonListblack" TabIndex="1"
                                            AppendDataBoundItems="true">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlStatus"
                                            CssClass="ValidationNew" SetFocusOnError="True" ValidationGroup="VoucherSet"
                                            ErrorMessage="*" Display="Dynamic"></asp:RequiredFieldValidator>
                                    </div>
                                    <div class="col-md-3">
                                        <asp:Label ID="lbvoucherNo" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lbvoucherNoResource1"></asp:Label>
                                        <asp:TextBox ID="txtAppNo" runat="server" TabIndex="1" CssClass="txtbox" meta:resourcekey="txtAppNoResource1"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="reqVoucherNo" runat="server" ControlToValidate="txtAppNo"
                                            CssClass="ValidationNew" SetFocusOnError="True" ValidationGroup="VoucherSet0"
                                            ErrorMessage="*" Display="Dynamic"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-3">
                                        <asp:Label ID="lblVisitNo" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblVisitNo"></asp:Label>
                                        <asp:TextBox ID="txtVisitNo" runat="server" TabIndex="1" CssClass="txtbox"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="reqVFromNo" runat="server" ControlToValidate="txtVisitNo"
                                            CssClass="ValidationNew" SetFocusOnError="True" ValidationGroup="VoucherSet0"
                                            Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                                    </div>
                                    <div class="col-md-3">
                                        <asp:Label ID="lblFromDate" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblFromDate"></asp:Label>
                                        <asp:Label ID="lblFromDateFormat" runat="server" SkinID="help1">dd/mm/yyyy</asp:Label>
                                        <telerik:RadDatePicker ID="txtFromDate" runat="server" TabIndex="1" MinDate="1900-01-01">
                                            <Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" ViewSelectorText="x">
                                                <SpecialDays>
                                                    <telerik:RadCalendarDay Repeatable="Today">
                                                        <ItemStyle CssClass="rcToday" />
                                                    </telerik:RadCalendarDay>
                                                </SpecialDays>
                                            </Calendar>
                                            <DatePopupButton ImageUrl="" HoverImageUrl="" TabIndex="1"></DatePopupButton>
                                            <DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" TabIndex="1">
                                                <ClientEvents OnFocus="ShowFromDatePopup" />
                                            </DateInput>
                                        </telerik:RadDatePicker>
                                    </div>
                                    <div class="col-md-3">
                                        <asp:Label ID="lblToDate" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblToDate"></asp:Label>
                                        <asp:Label ID="lblToDateFormat" runat="server" SkinID="help1">dd/mm/yyyy</asp:Label>
                                        <telerik:RadDatePicker ID="txtTodate" runat="server" TabIndex="1" MinDate="1900-01-01">
                                            <Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" ViewSelectorText="x">
                                                <SpecialDays>
                                                    <telerik:RadCalendarDay Repeatable="Today">
                                                        <ItemStyle CssClass="rcToday" />
                                                    </telerik:RadCalendarDay>
                                                </SpecialDays>
                                            </Calendar>
                                            <DatePopupButton ImageUrl="" HoverImageUrl="" TabIndex="1"></DatePopupButton>
                                            <DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" TabIndex="1">
                                                <ClientEvents OnFocus="ShowToDatePopup" />
                                            </DateInput>
                                        </telerik:RadDatePicker>
                                    </div>
                                    
                                    <div class="col-md-3" id="pnlid" runat="server" visible="false">
                                        <asp:Label ID="lblIdNo" runat="server" CssClass="Profiletitletxt" meta:resourcekey="lblIdNo"></asp:Label>
                                        <asp:TextBox ID="txtIDNo" runat="server" TabIndex="1" CssClass="txtbox"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtIDNo"
                                            CssClass="ValidationNew" SetFocusOnError="True" ValidationGroup="VoucherSet0"
                                            Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-3">
                                        <asp:Label ID="lblVisitTime" runat="server" meta:resourcekey="lblVisitTime"></asp:Label>
                                        <div class="clear">
                                        </div>
                                        <div class="arrowico">
                                            <asp:TextBox ID="txtVisitTime" runat="server" ClientIDMode="Static" ></asp:TextBox>
                                        </div>
                                        <asp:RegularExpressionValidator ID="revVisitTime" runat="server" ControlToValidate="txtVisitTime"
                                            ValidationExpression="^(1[0-2]|0[1-9]):[0-5][0-9]\040(AM|PM)$" Display="None"
                                            SetFocusOnError="True" ValidationGroup="SaveVisit" meta:resourcekey="revVisitTimeResource1"></asp:RegularExpressionValidator>
                                    </div>
                                    <div class="col-md-3">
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
                                    <div class="col-md-2">
                                        <asp:Label ID="Label2" runat="server" Text="&nbsp;"> </asp:Label>
                                        <asp:Button ID="imgSearch" runat="server" ValidationGroup="VoucherSet" TabIndex="2"
                                            SkinID="search" Text="<%$ Resources:Strings,btnSearch %>" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-12">
                                        <div class="VoucherSearchCont">
                                            <div id="troption1" runat="server" style="display: none">
                                            </div>
                                            <div id="troption2" runat="server" style="display: none">
                                                <div class="row">
                                                </div>
                                            </div>
                                            <div id="troption3" runat="server" style="display: none">
                                                <div class="row">
                                                </div>
                                            </div>
                                            <div id="troption4" runat="server" style="display: none">
                                                <div class="row">
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="clear">
                                </div>
                           
                        </div>
                    
                </div>
                 <div class="Svpanel">
                <div class="row colour_pallet">
                    <div class="col-md-12 table-responsive">
                        <table>
                            <tr>
                                <td>
                                    <span class="SVlabel" style="display: inline-block; border-radius: 50%; background-color: #BBDBA1;
                                        height: 15px; width: 15px;"></span>&nbsp;<asp:Label ID="lblApprove" runat="server"
                                            meta:resourcekey="lblApprove"></asp:Label>
                                </td>
                                <td>
                                    <span class="SVlabel" style="display: inline-block; border-radius: 50%; background-color: #E8A9A9;
                                        height: 15px; width: 15px;"></span>&nbsp;
                                    <asp:Label ID="lblReject" runat="server" meta:resourcekey="lblReject"></asp:Label>
                                </td>
                                <td>
                                    <span class="SVlabel" style="display: inline-block; border-radius: 50%; background-color: #e80131;
                                        height: 15px; width: 15px;"></span>&nbsp;
                                    <asp:Label ID="lblBlackList" runat="server" meta:resourcekey="lblBlackList"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
                <div class="table-responsive">
                    <asp:GridView ID="gvVisit" runat="server" DataKeyNames="AppNo" AllowPaging="True"
                        PageSize="10" AllowSorting="True" AutoGenerateColumns="False" CssClass="mGrid"
                        ShowFooter="True" meta:resourcekey="gvVisit" PagerSettings-Position="TopAndBottom"
                        PagerSettings-Mode="NumericFirstLast" PagerSettings-FirstPageText="First" PagerSettings-LastPageText="Last"
                        PagerSettings-NextPageText="Next" PagerSettings-PreviousPageText="Previous">
                        <Columns>
                            <asp:TemplateField HeaderText="#">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex + 1%>
                                </ItemTemplate>
                                <HeaderStyle />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField SortExpression="AppNo" meta:resourcekey="gvAppNo">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnAppNo" runat="server" CommandName="AppNo" CommandArgument='<%#Eval("AppNo") %>'
                                        Text='<%#Eval("AppNo") %>'></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="VisitStatusName" SortExpression="VisitStatusName" meta:resourcekey="gvVisitStatusName" />
                            <asp:BoundField DataField="SectionName" SortExpression="SectionName" HeaderText="<%$Resources:Strings, Function %>" />
                            <asp:BoundField DataField="MeetingReason" SortExpression="MeetingReason" meta:resourcekey="gvMeetingReason" />
                            <%--<asp:BoundField DataField="Host_UserName" SortExpression="Host_UserName" meta:resourcekey="gvHostName" />--%>
                            <asp:BoundField DataField="Visit_No" SortExpression="Visit_No" meta:resourcekey="gvVisitNo" />
                            <asp:BoundField DataField="Schedule_From_Date" SortExpression="Schedule_From_Date" meta:resourcekey="gvVisitDate" DataFormatString="{0:dd/MM/yyyy}" />
                            <asp:BoundField DataField="Appt_ArrivalTime" SortExpression="Appt_ArrivalTime" meta:resourcekey="gvVisitStartTime" />
                            <asp:BoundField DataField="Appt_DepartureTime" SortExpression="Appt_DepartureTime" meta:resourcekey="gvVisitEndTime" />
                            
                            <%--<asp:BoundField DataField="DivisionName" SortExpression="DivisionName" HeaderText="<%$Resources:Strings, Division %>" />--%>
                            <asp:TemplateField meta:resourcekey="gvVisitors" ItemStyle-CssClass="TdNopadding">
                                <ItemTemplate>
                                    <asp:GridView ID="gvVisitors" runat="server" Width="100%" AutoGenerateColumns="false"
                                        OnRowDataBound="gvVisitors_RowDataBound">
                                        <Columns>
                                            <asp:TemplateField meta:resourcekey="gvVisitorName" ControlStyle-CssClass="table_grid_tr">
                                                <ItemTemplate>
                                                    <span>
                                                        <%#Eval("ArName1") & " " & Eval("ArName2") & " " & Eval("ArName3") & " " & Eval("ArName4")%>
                                                    </span>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField meta:resourcekey="gvVisitorCompany" ControlStyle-CssClass="table_grid_tr">
                                                <ItemTemplate>
                                                    <%#Eval("CompanyName")%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="NationalityName" meta:resourcekey="gvVisitorNationality"
                                                ControlStyle-CssClass="table_grid_tr" />
                                           <%-- <asp:TemplateField meta:resourcekey="gvVisitCount" ControlStyle-CssClass="table_grid_tr">
                                                <ItemTemplate>
                                                    <%#Eval("VisitCount")%>
                                                </ItemTemplate>
                                            </asp:TemplateField>--%>
                                        </Columns>
                                    </asp:GridView>
                                </ItemTemplate>
                                <ItemStyle CssClass="TdNopadding" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <table border="0" cellpadding="1" cellspacing="1">
                                        <tr>
                                            <td>
                                                <asp:ImageButton ID="btnEdit" runat="server" CommandName="Upd" ImageUrl="~/UserControls/img/edit.png"
                                                    CommandArgument='<%#Eval("AppNo") %>' ImageAlign="AbsMiddle" meta:resourcekey="btnEdit" />
                                            </td>
                                            <td>
                                                <a href='<%# New CipherSecurity.SecureUrl("VisitRequest.aspx?AppNo=" & Eval("AppNo") & "&VisitType=" & Eval("VTypeid") & "&Year=" & txtDocYear.Text & "&VisitStatus=" & ddlStatus.SelectedValue & "&SectionID=" & ddlSection.SelectedValue & "&DivitionID=" & ddlDivisions.SelectedValue & "&Search=1" & "&txtAppNo=" & txtAppNo.Text & "&VisitNo=" & txtVisitNo.Text & "&FromDate=" & txtFromDate.DbSelectedDate & "&ToDate=" & txtTodate.DbSelectedDate & "&Mode=Search").ToString%>'>
                                                    <asp:Image runat="server" ID="imgView" ImageUrl="~/UserControls/img/View.png" class="Imagebtn"
                                                        align="middle" meta:resourcekey="btnView" />
                                                </a>
                                            </td>
                                            <td>
                                                <asp:ImageButton ID="imgDelete" runat="server" CausesValidation="false" ImageAlign="AbsMiddle"
                                                    ImageUrl="~/UserControls/img/deleten.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,ImgDel %>"
                                                    OnClientClick=<%# String.Format("return ShowConfirm(this, '{0}')",  IIF(Lang = 0, Messages.DeleteVisitWithAllRelationDataEn, Messages.DeleteVisitWithAllRelationDataAr)) %> />
                                                <asp:Button ID="btnDel" runat="server" CommandName="Del" CommandArgument='<%# Eval("AppNo") %>'
                                                    ClientIDMode="Static" CssClass="btnDel" Style="display: none;" data-cancel="cancel" CausesValidation="false" />
                                            </td>
                                        </tr>
                                    </table>
                                    <asp:HiddenField ID="hfVisitType" runat="server" Value='<%#Eval("VTypeid") %>' />
                                    <asp:HiddenField ID="hfMapStatusID" runat="server" Value='<%#Eval("MapStatusID") %>' />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                            </asp:TemplateField>
                        </Columns>
                        <PagerSettings FirstPageText="First" LastPageText="Last" Mode="NumericFirstLast"
                            NextPageText="Next" Position="TopAndBottom" PreviousPageText="Previous" />
                        <RowStyle CssClass="raw"></RowStyle>
                    </asp:GridView>
                </div>
                     </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>
<script type="text/javascript">
    function CollapseOnload() {
        document.getElementById('collapse1').className = "panel-collapse collapse";
    }
    function CollapseOnClick() {
        document.getElementById('collapse1').className = "panel-collapse";
    }
    
</script>
