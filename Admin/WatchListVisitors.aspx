<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master"
    AutoEventWireup="false" CodeFile="WatchListVisitors.aspx.vb" Inherits="Admin_WatchListVisitors" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript">
        function ShowBuildings() {
            $("#divBuildings").modal("show");
        }

        function ShowAttachment() {
            $("#divAttachment").modal("show");
        }

        function ShowComments() {
            $("#divComments").modal("show");
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:PageHeader ID="PageHeader1" runat="server" />
            <div class="Svpanel">
                <div class="row">
                    <div class="col-md-4">
                        <asp:Label ID="lblName" runat="server" CssClass="normaltxt" meta:resourcekey="lblName"></asp:Label>
                        <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
                    </div>
                    <div class="col-md-4">
                        <asp:Label ID="lblDocNo" runat="server" CssClass="normaltxt" meta:resourcekey="lblDocNo"></asp:Label>
                        <asp:TextBox ID="txtDocNo" runat="server"></asp:TextBox>
                    </div>
                    <div class="col-md-4">
                        <asp:Label ID="lblMobile" runat="server" CssClass="normaltxt" meta:resourcekey="lblMobile"></asp:Label>
                        <asp:TextBox ID="txtMobile" runat="server"></asp:TextBox>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">
                        <asp:Label ID="lblEmail" runat="server" CssClass="normaltxt" meta:resourcekey="lblEmail"></asp:Label>
                        <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>
                    </div>
                    <div class="col-md-4">
                        <asp:Label ID="lblNationality" runat="server" CssClass="normaltxt" meta:resourcekey="lblNationality"></asp:Label>
                        <asp:DropDownList ID="ddlNationality" runat="server" AppendDataBoundItems="True">
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-4">
                        <asp:Label ID="lblCompany" runat="server" CssClass="normaltxt" meta:resourcekey="lblCompany"></asp:Label>
                        <asp:TextBox ID="txtCompany" runat="server"></asp:TextBox>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">
                        <asp:Label ID="lblGroup" runat="server" CssClass="normaltxt" meta:resourcekey="lblGroup"></asp:Label>
                        <asp:DropDownList ID="ddlGroup" runat="server" AppendDataBoundItems="True">
                        </asp:DropDownList>
                    </div>
                     <div class="col-md-8">
                        <ul class="list-inline btn-list-block-sub mar-t6">

                            <li>
                                
                                <a href="WatchListDetails.aspx" class="btn-primary-sub Bt-Add add-bt-middle">
                                <%= Resources.Strings.Add %>
                               </a>
                                

                            </li>
                            <li>
                                <asp:Button ID="btnDeleteMulti" runat="server" SkinID="Delete" Text="<%$ Resources:Strings,btnDelete %>" />


                            </li>
                            <li>
                                <asp:Button ID="btnSearch" runat="server" SkinID="Search" Text="<%$ Resources:Strings,btnSearch %>" />
                            </li>
                            <li>
                                <asp:Button ID="btnClear" runat="server" SkinID="Clear" Text="<%$ Resources:Strings,btnClear %>" />
                            </li>
                        </ul>
                    </div>
                    <%--<div class="col-md-3">
                        <asp:Label ID="lblBuildings" runat="server" CssClass="normaltxt" meta:resourcekey="lblBuildings"></asp:Label>
                        <asp:DropDownCheckBoxes ID="ddlBuildings" runat="server" AddJQueryReference="false" UseButtons="False" UseSelectAllNode="false" AppendDataBoundItems="true" onchange="Building_OnSelect();">
                        </asp:DropDownCheckBoxes>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="lblIsActive" runat="server" CssClass="normaltxt" meta:resourcekey="lblIsActive"></asp:Label>
                        <asp:DropDownList ID="ddlIsActive" runat="server" AppendDataBoundItems="True">
                        </asp:DropDownList>
                    </div>--%>
                </div>
                <%--  <div class="row">
                    <div class="col-md-3">
                        <asp:Label ID="lblIsPermanent" runat="server" CssClass="normaltxt" meta:resourcekey="lblIsPermanent"></asp:Label>
                        <asp:DropDownList ID="ddlIsPermanent" runat="server" AppendDataBoundItems="True">
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="lblExpiryDateFrom" runat="server" CssClass="normaltxt" meta:resourcekey="lblExpiryDateFrom"></asp:Label>
                        <Telerik:RadDatePicker ID="txtExpiryDateFrom" runat="server" TabIndex="1" MinDate="1900-01-01"
                            Culture="en-US" HiddenInputTitleAttibute="Visually hidden input created for functionality purposes."
                            meta:resourcekey="RadDatePicker4Resource1" WrapperTableSummary="Table holding date picker control for selection of dates.">
                            <Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" ViewSelectorText="x">
                                <SpecialDays>
                                    <Telerik:RadCalendarDay Repeatable="Today" Date="" meta:resourcekey="RadCalendarDayResource4">
                                        <ItemStyle CssClass="rcToday" />
                                    </Telerik:RadCalendarDay>
                                </SpecialDays>
                            </Calendar>
                            <DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" TabIndex="1" LabelWidth="64px">
                            </DateInput><DatePopupButton ImageUrl="" HoverImageUrl="" TabIndex="1" CssClass=""></DatePopupButton>
                        </Telerik:RadDatePicker>

                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="lblExpiryDateTo" runat="server" CssClass="normaltxt" meta:resourcekey="lblExpiryDateTo"></asp:Label>
                        <Telerik:RadDatePicker ID="txtExpiryDateTo" runat="server" TabIndex="1" MinDate="1900-01-01"
                            Culture="en-US" HiddenInputTitleAttibute="Visually hidden input created for functionality purposes."
                            meta:resourcekey="RadDatePicker4Resource1" WrapperTableSummary="Table holding date picker control for selection of dates.">
                            <Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" ViewSelectorText="x">
                                <SpecialDays>
                                    <Telerik:RadCalendarDay Repeatable="Today" Date="" meta:resourcekey="RadCalendarDayResource4">
                                        <ItemStyle CssClass="rcToday" />
                                    </Telerik:RadCalendarDay>
                                </SpecialDays>
                            </Calendar>
                            <DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" TabIndex="1" LabelWidth="64px">
                            </DateInput><DatePopupButton ImageUrl="" HoverImageUrl="" TabIndex="1" CssClass=""></DatePopupButton>
                        </Telerik:RadDatePicker>

                    </div>

                    
                </div>--%>
                <div class="row">
                    <div class="col-md-12">
                        <div class="table-responsive coloricon visit-table-block">
                            <asp:GridView ID="gvBlackList" runat="server" AutoGenerateColumns="False" CssClass="mGrid" AllowSorting="true" Width="100%">
                                <Columns>
                                    <asp:TemplateField meta:resourcekey="TemplateFieldResource1" HeaderStyle-Width="20px">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkBlackList" Text=" " runat="server" />
                                            <asp:HiddenField ID="hfBlackListID" runat="server" Value='<%#Eval("RecID") %>' />

                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="80px">
                                        <ItemTemplate>
                                            <table cellpadding="1" cellspacing="1" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:ImageButton ID="btnView" runat="server" ImageAlign="AbsMiddle" ImageUrl="../UserControls/img/View.png" ToolTip="<%$ Resources:Strings,imgView %>" CommandName="View" CommandArgument='<%#Eval("RecID") %>' />
                                                    </td>
                                                    <td>
                                                        <asp:ImageButton ID="btnUpd" runat="server" ImageAlign="AbsMiddle" ImageUrl="../UserControls/img/edit.png" ToolTip="<%$ Resources:Strings,imgEdit %>" CommandName="Upd" CommandArgument='<%#Eval("RecID") %>' />
                                                    </td>
                                                    <td>
                                                        <asp:ImageButton ID="btnDel" runat="server" ImageAlign="AbsMiddle" ImageUrl="../UserControls/img/deleten.png" ToolTip="<%$ Resources:Strings,ImgDel %>" CommandName="Del" CommandArgument='<%#Eval("RecID") %>' />
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>

                                    </asp:TemplateField>
                                    <asp:BoundField DataField="VisitorName" meta:resourcekey="gvVisitorName" SortExpression="VisitorName" />
                                    <asp:BoundField DataField="IDN" meta:resourcekey="gvDocumentNo" SortExpression="IDN" />
                                    <asp:BoundField DataField="MobileNo" meta:resourcekey="gvMobileNo" SortExpression="MobileNo" />
                                    <asp:BoundField DataField="Email" meta:resourcekey="gvEmail" SortExpression="Email" />
                                    <asp:BoundField DataField="NationalityName" meta:resourcekey="gvNationality" SortExpression="NationalityName" />
                                    <asp:BoundField DataField="CompanyName" meta:resourcekey="gvCompany" SortExpression="CompanyName" />

                                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="50px">
                                        <ItemTemplate>
                                            <table cellpadding="1" cellspacing="1" border="0">
                                                <tr>
                                                    <td style="width: 30px;">
                                                        <asp:ImageButton ID="btnComments" runat="server" ImageAlign="AbsMiddle" ImageUrl="~/Images/Icons/comments.png" ToolTip="View Comments" CommandName="ViewComment" CommandArgument='<%#Eval("RecID") %>' Visible="false" />
                                                        <asp:HiddenField ID="hfComments" runat="server" Value='<%#Eval("Reason") %>' />
                                                    </td>
                                                    <td style="width: 30px;">
                                                        <asp:ImageButton ID="btnAttachment" runat="server" ImageAlign="AbsMiddle" ImageUrl="~/Images/Icons/attachment.png" ToolTip="View Attachment" CommandName="ViewAttachment" CommandArgument='<%#Eval("RecID") %>' Visible="false" />
                                                    </td>
                                                    <td>
                                                        <asp:ImageButton ID="btnViewBuildings" runat="server" ImageAlign="AbsMiddle" ImageUrl="~/Images/Icons/Building.png" ToolTip="View Buildings" CommandName="ViewBuildings" CommandArgument='<%#Eval("RecID") %>' />
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <RowStyle CssClass="raw" />
                                <SelectedRowStyle BackColor="GrayText" />
                            </asp:GridView>
                            <asp:Repeater ID="rptPager" runat="server">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkPage" runat="server" CssClass="PagerStyler" Text='<%#Eval("Text") %>'
                                        CommandArgument='<%# Eval("Value") %>' Enabled='<%# Eval("Enabled") %>'></asp:LinkButton>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                    </div>
                </div>
            </div>
            <div id="divBuildings" class="modal fade" role="dialog">
                <div class="modal-dialog">

                    <!-- Modal content-->
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                        </div>
                        <div class="modal-body">
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="table-responsive">
                                        <asp:GridView ID="gvBuildings" runat="server" Width="100%" AutoGenerateColumns="false" AllowPaging="true" PageSize="10" AllowSorting="false">
                                            <Columns>
                                                <asp:BoundField HeaderText="<%$Resources:Strings, Groups %>" DataField="GroupName" />
                                                <asp:BoundField HeaderText="Building" DataField="BuildingName" />
                                                <asp:TemplateField HeaderText="Is Active">
                                                    <ItemTemplate>
                                                        <%#IIf(Eval("IsActive") = 1, "Yes", "No") %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Is Permanent">
                                                    <ItemTemplate>
                                                        <%#IIf(Eval("IsPermanent") = 1, "Yes", "No") %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Expiry Date" DataField="ExpiryDate" DataFormatString="{0:dd/MM/yyyy}" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>

                        </div>

                    </div>

                </div>
            </div>

            <div id="divAttachment" class="modal fade" role="dialog">
                <div class="modal-dialog">

                    <!-- Modal content-->
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                        </div>
                        <div class="modal-body">
                            <div class="row">
                                <div class="col-md-12">
                                    <asp:Image ID="imgAttachment" runat="server" CssClass="fullwidth" />
                                </div>
                            </div>

                        </div>

                    </div>

                </div>
            </div>
             <div id="divComments" class="modal fade" role="dialog">
                <div class="modal-dialog">

                    <!-- Modal content-->
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                        </div>
                        <div class="modal-body">
                            <div class="row">
                                <div class="col-md-12">
                                    <asp:TextBox ID="txtComment" runat="server" TextMode="MultiLine" Height="100px"></asp:TextBox>
                                </div>
                            </div>

                        </div>

                    </div>

                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
