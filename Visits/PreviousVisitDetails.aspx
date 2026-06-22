<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master"
    AutoEventWireup="false" CodeFile="PreviousVisitDetails.aspx.vb" Inherits="Visits_PreviousVisitDetails" %>

<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript">
        function VisitorTransactions() {
            $('#divVisitorTransaction').modal('show');
            //$("#divAccessCardNo").appendTo("body");
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:PageHeader ID="PageHeader1" runat="server" />
    <div class="btn_close12">
        <asp:HyperLink ID="lnkBack" runat="server">
            <asp:Image ID="imgBack" runat="server" ToolTip="<%$ Resources:Strings,imgBack %>"
                ImageAlign="AbsMiddle" ImageUrl="~/Images/Icons/Cancelo.png" CssClass="Hyperlink" />

        </asp:HyperLink>
    </div>
    <div class="row">
        <div class="col-md-12">
            <div class="voucher-count1">
                <div class="panel panel-profile">
                    <div class="bg-info clearfix bg_panel">
                        <div class="text-center profile">
                            <asp:Image ID="imgVisitor" runat="server" ImageUrl="../assets/img/profileImg.jpg" CssClass="img-circle" />
                        </div>
                    </div>
                    <div class="previous-visit-details">

                        <div class="row">
                            <div class="col-md-3">
                                <div class="pull-left">
                                    <asp:Label ID="lblNameAr" runat="server" Text="<%$Resources:Strings, ArabicName %>"></asp:Label>
                                </div>
                                <asp:TextBox runat="server" ID="lblArabicName" onkeydown="return false;"></asp:TextBox>

                            </div>
                            <div class="col-md-3">
                                <div class="pull-left">
                                    <asp:Label ID="lblNameEn" runat="server" Text="<%$Resources:Strings, EnglishName %>"></asp:Label>
                                </div>
                                <asp:TextBox runat="server" ID="lblEnglishName" onkeydown="return false;"></asp:TextBox>

                            </div>
                            <div class="col-md-3">
                                <div class="pull-left">
                                    <asp:Label ID="lblNationalityTitle" runat="server" Text="<%$Resources:Strings, Nationality %>"></asp:Label>
                                </div>
                                <asp:TextBox runat="server" ID="lblNationality" onkeydown="return false;"></asp:TextBox>
                            </div>
                            <div class="col-md-3">
                                <div class="pull-left">
                                    <asp:Label ID="lblDobTitle" runat="server" Text="<%$Resources:Strings, Dob %>"></asp:Label>
                                </div>
                                <asp:TextBox runat="server" ID="lblDob" onkeydown="return false;"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-3">
                                <div class="pull-left">
                                    <asp:Label ID="lblGenderTitle" runat="server" Text="<%$Resources:Strings, Gender %>"></asp:Label>
                                </div>
                                <asp:TextBox runat="server" ID="lblGender" onkeydown="return false;"></asp:TextBox>
                            </div>
                            <div class="col-md-3">
                                <div class="pull-left">
                                    <asp:Label ID="lblEmailTitle" runat="server" Text="<%$Resources:Strings, Email %>"></asp:Label>
                                </div>
                                <asp:TextBox runat="server" ID="lblEmail" onkeydown="return false;"></asp:TextBox>
                            </div>
                            <div class="col-md-3">
                                <div class="pull-left">
                                    <asp:Label ID="lblMobNoTitle" runat="server" Text="<%$Resources:Strings, MobileNo %>"></asp:Label>
                                </div>
                                <asp:TextBox runat="server" ID="lblMobNo" onkeydown="return false;"></asp:TextBox>
                            </div>
                            <div class="col-md-3">
                                <div class="pull-left">
                                    <asp:Label ID="lblCompanyTitle" runat="server" Text="<%$Resources:Strings, Company %>"></asp:Label>
                                </div>
                                <asp:TextBox runat="server" ID="lblCompany" onkeydown="return false;"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-3">
                                <div class="pull-left">
                                    <asp:Label ID="lblDocTypeTitle" runat="server" Text="<%$Resources:Strings, DocumentType %>"></asp:Label>
                                </div>
                                <asp:TextBox runat="server" ID="lblDocType" onkeydown="return false;"></asp:TextBox>

                            </div>
                            <div class="col-md-3">
                                <div class="pull-left">
                                    <asp:Label ID="lblDocNoTitle" runat="server" Text="<%$Resources:Strings, DocumentNo %>"></asp:Label>
                                </div>
                                <asp:TextBox runat="server" ID="lblDocNo" onkeydown="return false;"></asp:TextBox>
                            </div>
                            <div class="col-md-3">
                                <div class="pull-left">
                                    <asp:Label ID="lblDocIssueDateTitle" runat="server" Text="<%$Resources:Strings, IssueDate %>"></asp:Label>
                                </div>
                                <asp:TextBox runat="server" ID="lblDocIssueDate" onkeydown="return false;"></asp:TextBox>
                            </div>
                            <div class="col-md-3">
                                <div class="pull-left">
                                    <asp:Label ID="lblDocExpiryDateTitle" runat="server" Text="<%$Resources:Strings, ExpiryDate %>"></asp:Label>
                                </div>
                                <asp:TextBox runat="server" ID="lblDocExpiryDate" onkeydown="return false;"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-3">
                                <div class="pull-left">
                                    <asp:Label ID="lblResidencyNoTitle" runat="server" Text="<%$Resources:Strings, ResidencyNo %>"></asp:Label>
                                </div>
                                <asp:TextBox runat="server" ID="lblResidencyNumber" onkeydown="return false;"></asp:TextBox>
                            </div>

                            <%--<div class="col-md-3">
                                <div class="pull-left">
                                    <asp:Label ID="lblCardNoTitle" runat="server" Text="Card No"></asp:Label>
                                </div>
                                <asp:TextBox runat="server" ID="lblCardNumber" onkeydown="return false;"></asp:TextBox>
                            </div>--%>

                        </div>

                    </div>
                </div>
            </div>
        </div>
    </div>
    <asp:UpdatePanel ID="upVisit" runat="server">
        <ContentTemplate>
            <div class="visit-table-block pad-y10">
            <div class="table-responsive">
                <asp:GridView ID="gvVisit" runat="server" AutoGenerateColumns="False" CssClass="mGrid" AllowSorting="true" Width="100%">
                    <Columns>
                        <asp:BoundField DataField="DayName" ItemStyle-CssClass="grdlblArabic" SortExpression="DayName" HeaderText="<%$Resources:Strings, DayName %>" />
                        <asp:BoundField DataField="Visit_Date" ItemStyle-CssClass="grdlblArabic" SortExpression="Visit_Date" HeaderText="<%$Resources:Strings, VisitDate %>" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" />
                        <asp:BoundField DataField="CheckinTime" ItemStyle-CssClass="grdlblArabic" SortExpression="CheckinTime" HeaderText="<%$Resources:Strings, CheckInTime %>" DataFormatString="{0: hh:mm tt}"  />
                        <asp:BoundField DataField="checkoutTime" ItemStyle-CssClass="grdlblArabic" SortExpression="checkoutTime" HeaderText="<%$Resources:Strings, CheckOutTime %>" DataFormatString="{0: hh:mm tt}" />
                        <asp:BoundField DataField="Visit_No" ItemStyle-CssClass="grdlblArabic" SortExpression="Visit_No" HeaderText="<%$Resources:Strings, VisitNo %>" />
                        <asp:BoundField DataField="Host_UserName" ItemStyle-CssClass="grdlblArabic" SortExpression="Host_UserName" HeaderText="<%$Resources:Strings, Host %>" />
                        <asp:BoundField DataField="SectionName" SortExpression="SectionName" HeaderText="<%$Resources:Strings, Function %>" />
                        <asp:BoundField DataField="DivisionName" SortExpression="DivisionName" HeaderText="<%$Resources:Strings, Division %>" />
                        <asp:BoundField DataField="BuildingName" ItemStyle-CssClass="grdlblArabic" SortExpression="BuildingName" HeaderText="<%$Resources:Strings, Building %>" />
                        <asp:BoundField DataField="FloorName" ItemStyle-CssClass="grdlblArabic" SortExpression="FloorName" HeaderText="<%$Resources:Strings, Floor %>" />
                        <asp:BoundField DataField="RoomName" ItemStyle-CssClass="grdlblArabic" SortExpression="RoomName" HeaderText="<%$Resources:Strings, MeetingRooms %>" />
                        <asp:TemplateField>
                            <ItemTemplate>
                                <table border="0" cellpadding="1" cellspacing="1">
                                    <tr>
                                        <td class="colorlist">
                                            <asp:ImageButton ID="btnCancelConfirm" runat="server" ImageUrl="~/UserControls/img/transactionGreen.png" ToolTip="View Transaction" ImageAlign="AbsMiddle" CommandArgument='<%#Eval("VisitorID") %>' CommandName="Transaction" />
                                        </td>
                                        <td class="colorlist">
                                            <asp:ImageButton ID="btnView" runat="server" CssClass="Imagebtn" ImageUrl="~/UserControls/img/View.png" ToolTip="View Visit" CommandArgument='<%#Eval("AppNo") %>' CommandName="View" />
                                            <asp:HiddenField ID="hfVisitType" runat="server" Value='<%#Eval("VTypeID") %>' />
                                        </td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        <div class="no-notification">
                            <asp:Label ID="lblNoData" runat="server" Text="<%$ Resources:Strings,NoData %>"></asp:Label>
                        </div>
                    </EmptyDataTemplate>
                </asp:GridView>
                <asp:Repeater ID="rptPager" runat="server">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkPage" runat="server" CssClass="PagerStyler" Text='<%#Eval("Text") %>'
                            CommandArgument='<%# Eval("Value") %>' Enabled='<%# Eval("Enabled") %>' CommandName="Paging"></asp:LinkButton>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            </div>
            <div class="modal" id="divVisitorTransaction">
                <div class="modal-dialog max-width90">
                    <div class="modal-content">

                        <!-- Modal Header -->
                        <div class="modal-header file-upload-header">
                            <h4 class="modal-title" style="line-height: 45px;">'<%=Resources.Strings.VisitorTransaction %></h4>
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                        </div>

                        <!-- Modal body -->
                        <div class="modal-body text-center bigtext">
                            <div class="table-responsive coloricon visit-table-block rd-block-visit" style="max-height: 307px;">
                                <asp:GridView ID="gvTransaction" runat="server" Width="100%" CssClass="mGrid" AutoGenerateColumns="false" HeaderStyle-HorizontalAlign="Center">
                                    <Columns>
                                        <asp:BoundField DataField="TransactionSource" ItemStyle-CssClass="grdlblArabic" SortExpression="TransactionSource" HeaderText="<%$ Resources:Strings,TransactionSource %>" />
                                        <asp:BoundField DataField="TransactionDate" ItemStyle-CssClass="grdlblArabic" SortExpression="TransactionDate" HeaderText="<%$ Resources:Strings,DayName %>" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" />
                                        <asp:BoundField DataField="CardNo" ItemStyle-CssClass="grdlblArabic" SortExpression="CardNo" HeaderText="<%$ Resources:Strings,AccessCardNo %>" />
                                        <%--<asp:BoundField DataField="AccessPointName" ItemStyle-CssClass="grdlblArabic" SortExpression="AccessPointName" HeaderText="<%$ Resources:Strings,NoData %>"/>
                                        <asp:BoundField DataField="EntranceName" ItemStyle-CssClass="grdlblArabic" SortExpression="EntranceName" HeaderText="Entrance Name" />--%>
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <div class="no-notification">
                                            <asp:Label ID="Label1" runat="server" Text="<%$ Resources:Strings,NoData %>"></asp:Label>
                                        </div>
                                    </EmptyDataTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:GridView>
                            </div>
                        </div>

                        <!-- Modal footer -->
                        <div class="clear"></div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
