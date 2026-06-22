<%@ Page Title="" Language="VB" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false" CodeFile="Dashboard.aspx.vb" Inherits="VIP_Dashboard" Theme="SvTheme" Culture="auto" UICulture="auto" %>

<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<%@ Import Namespace="SmartV.UTILITIES" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="true" ShowSummary="false" ValidationGroup="VipSearch" />
            <div>
                <uc1:PageHeader ID="VisitsTitle" runat="server" />
            </div>

            <div class="Svpanel">
                <div class="row">
                    <div class="col-md-6 text-right pull-right">
                        <div class="refresh_logtym">
                            <input type="image" name="ctl00$ContentPlaceHolder1$btnRefresh" id="ContentPlaceHolder1_btnRefresh" text="Refresh" src="../App_Themes/img/refresh1.png" style="margin-top: 0px;">
                            <asp:Label ID="lblLastRefresh" runat="server"><%=DateTime.Now.ToString("dd/MM/yyyy") %></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
            <div class="Svpanel">
                <div class="">
                    <div class="">
                        <div class="">
                            <div class="">
                                <h3 class="clearfix" data-toggle="collapse" data-target="#collapse1rr">
                                    <span class="pull-left">
                                        <asp:Label ID="lblSearchTitle" CssClass="accordionHeader" runat="server" meta:resourcekey="lblSearchTitle"></asp:Label>
                                    </span>
                                    <span class="pull-right">

                                        <i class="fa fa-angle-down"></i>
                                    </span>

                                </h3>
                                <div id="collapse1rr" class="panel-collapse collapse in">
                                    <div class="">
                                        <div class="row">
                                            <div class="col-md-3">
                                                <asp:Label ID="lblHost" runat="server" CssClass="titletxtblack" meta:resourcekey="lblHost"></asp:Label>
                                                <asp:TextBox ID="txtHost" runat="server"></asp:TextBox>
                                                <asp:HiddenField ID="hfHostID" runat="server" Value="0" />
                                            </div>
                                            <div class="col-md-3">
                                                <asp:Label ID="lblVisitorName" runat="server" CssClass="titletxtblack" meta:resourcekey="lblVisitorName"></asp:Label>
                                                <asp:TextBox ID="txtVisitorName" runat="server"></asp:TextBox>
                                            </div>
                                            <div class="col-md-3">
                                                <asp:Label ID="lblCompany" runat="server" CssClass="titletxtblack" meta:resourcekey="lblCompany"></asp:Label>
                                                <asp:TextBox ID="txtCompany" runat="server"></asp:TextBox>
                                            </div>
                                            <div class="col-md-3">
                                                <asp:Label ID="lblPhoneNo" runat="server" CssClass="titletxtblack" meta:resourcekey="lblPhoneNo"></asp:Label>
                                                <asp:TextBox ID="txtPhoneNo" runat="server"></asp:TextBox>
                                            </div>

                                        </div>
                                        <div class="row">
                                            <div class="col-md-3">
                                                <asp:Label ID="lblQRID" runat="server" CssClass="titletxtblack" Text="<%$Resources:Strings, QR %>"></asp:Label>
                                                <asp:TextBox ID="txtQRID" runat="server" ></asp:TextBox>
                                            </div>
                                            <div class="col-md-3">
                                                <asp:Label ID="lblAccessCardNo" runat="server" CssClass="titletxtblack" Text="<%$Resources:Strings, AccessCardNo %>"></asp:Label>
                                                <asp:TextBox ID="txtAccessCardNo" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <%--<div class="col-md-3">
                                                <asp:Label ID="lblReqNo" runat="server" CssClass="titletxtblack" meta:resourcekey="lblReqNo"></asp:Label>
                                                <asp:TextBox ID="txtReqNo" runat="server"></asp:TextBox>
                                            </div>--%>

                                            <div class="col-md-4">
                                                <asp:Button ID="btnSearch" runat="server" SkinID="Search" CssClass="btn btn-primary" meta:resourcekey="btnSearch" ValidationGroup="VipSearch" />
                                                <asp:Button ID="btnClear" runat="server" SkinID="Clear" CssClass="btn btn-primary" meta:resourcekey="btnClear" />
                                            </div>
                                        </div>

                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="visit-table-space">
                <div class="table-responsive coloricon visit-table-block">
                    <asp:GridView ID="gvDashBoard" runat="server" AutoGenerateColumns="False" CssClass="mGrid" AllowSorting="true" Width="100%">
                        <Columns>
                            <asp:BoundField DataField="VisitorName" HeaderText='<%$Resources:Strings, VisitorName %>' />
                            <asp:BoundField DataField="HostFullName" HeaderText='<%$Resources:Strings, Host %>' />
                            <asp:TemplateField meta:resourcekey="gvFocalPointName">
                                <ItemTemplate>
                                    <%#Eval("FocalPointName") & " - " & Eval("UserMobileNo") %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText='<%$Resources:Strings, MeetingLocation %>'>
                                <ItemTemplate>
                                    <%#Eval("BuildingName") & " - " & Eval("FloorName") & " - " & Eval("MeetingLocationName") %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="EntryPointName" meta:resourcekey="gvEntryPointName" />
                            <asp:TemplateField meta:resourcekey="gvVisitDate">
                                <ItemTemplate>
                                    <%#CDate(Eval("ArrivalDate").ToString).ToString("dd/MM/yyyy") & " " & Eval("ArrivalTime").ToString & " - " & Eval("DepartureTime").ToString  %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="QRID" SortExpression="QRID" HeaderText="<%$Resources:Strings, QR %>" />
                            <asp:BoundField DataField="GatePassNo" SortExpression="GatePassNo" HeaderText="<%$Resources:Strings, AccessCardNo %>" />
                            <%--<asp:BoundField DataField="NumberOfGuest" SortExpression="NumberOfGuest" meta:resourcekey="gvNumberOfGuest" />--%>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:ImageButton ID="btnCheckIn" runat="server" ImageUrl="~/Images/checkin.png" CommandArgument='<%#Eval("VisitorID") %>' CommandName="CheckIn" />
                                            </td>
                                            <td>
                                                <asp:ImageButton ID="btnCheckOut" runat="server" ImageUrl="~/Images/checkout.png" CommandArgument='<%#Eval("VisitorID") %>' CommandName="CheckOut" Visible="false" />
                                            </td>
                                            <td>
                                                <asp:ImageButton ID="btnPrint" runat="server" ImageUrl="~/assets/img/reprint.png" CommandArgument='<%#Eval("VisitorID") %>' CommandName="Print" Visible="false" />
                                            </td>
                                        </tr>
                                    </table>
                                    <asp:HiddenField ID="hfArrivalDate" runat="server" Value='<%#Eval("ArrivalDate") %>' />
                                    <asp:HiddenField ID="hfArrivalTime" runat="server" Value='<%#Eval("ArrivalTime") %>' />
                                    <asp:HiddenField ID="hfDepartureTime" runat="server" Value='<%#Eval("DepartureTime") %>' />
                                    <asp:HiddenField ID="hfIsVisitorCardPrint" runat="server" Value='<%#Eval("IsVisitorCardPrint") %>' />
                                    <asp:HiddenField ID="hfIsVisitorCardUsed" runat="server" Value='<%#Eval("IsVisitorCardUsed") %>' />
                                    <asp:HiddenField ID="hfTransID" runat="server" Value='<%#Eval("TransID") %>' />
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
                                CommandArgument='<%# Eval("Value") %>' Enabled='<%# Eval("Enabled") %>'></asp:LinkButton>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
            <div class="modal fade" id="divPrintConfirm">
                <div class="modal-dialog minwidth-model dashbaord-print-modal">
                    <div class="modal-content">
                        <!-- Modal Header -->
                        <div class="modal-header">
                            <h4 class="modal-title">
                                <asp:Label ID="lblPrintTitle" runat="server"></asp:Label></h4>
                            <button type="button" class="close" data-dismiss="modal">
                                &times;</button>
                        </div>
                        <!-- Modal body -->
                        <div class="modal-body text-center bigtext">
                            <asp:Label ID="lblPrintMsg" runat="server" SkinID="modal-body-SVlabel"></asp:Label>
                            <div class="cardwrapper text-left">

                                <div class="logo">
                                    <asp:Image ID="imgClient" runat="server" />
                                </div>
                                <div class="clear">
                                </div>
                                <table style="padding: 0 15px; width: 100%" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td class="wid-65-print">
                                            <asp:Label ID="lblPrintVisitorNameTitle" runat="server" Text="<%$ Resources:Strings,VisitorName%>"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblPrintVisitorName" runat="server" SkinID="Truncate"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="height: 3px"></td>
                                    </tr>
                                    <tr>
                                        <td style="height: 3px"></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblPrintHostTitle" runat="server" Text="<%$ Resources:Strings,Host%>"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblPrintHost" runat="server" CssClass="company_name"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="height: 3px"></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblPrintFloorTitle" runat="server" Text="<%$ Resources:Strings,Floor%>"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblPrintFloor" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <%--  <tr>
                                        <td>
                                            <asp:Label ID="lblPrintVisitDateTitle" runat="server" Text="<%$ Resources:Strings,VisitDate%>"></asp:Label>
                                        </td>
                                      
                                    </tr>--%>
                                    <tr>
                                        <td style="height: 3px"></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblPrintVisitTimeTitle" runat="server" Text="<%$ Resources:Strings,VisitTime%>"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblPrintVisitTimeFrom" runat="server"></asp:Label>
                                            <asp:Label ID="Label16" runat="server" Text="-"></asp:Label>
                                            <asp:Label ID="lblPrintVisitTimeTo" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr style="display: none;">
                                        <td colspan="2" align="center" class="bar-no">
                                            <asp:Label ID="lblPrintVisitorID" runat="server" CssClass="bar-no" Style="margin-left: -20px;"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" align="center" class="barcode">
                                            <asp:Image ID="imgQR" runat="server" Style="margin-left: -15px;" />
                                        </td>
                                    </tr>
                                </table>
                                <div class="clear space-sm">
                                </div>
                                <table style="padding: 0 15px; width: 100%; margin-top: 15px;" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td colspan="2" class="border-top"></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblPrintVisitDate" runat="server"></asp:Label>
                                        </td>
                                        <td align="right" dir="rtl">
                                            <asp:Label ID="lblGroupNameAr" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" colspan="2">
                                            <asp:Label ID="lblGroupNameEn" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </div>
                        <!-- Modal footer -->
                        <div class="modal-footer text-center">
                            <asp:LinkButton ID="btnPrint" runat="server" CssClass="btn btn-default btn-sml Bt-model-print" Text="print" meta:resourcekey="btnPrint"></asp:LinkButton>
                            <input type="button" class="btn btn-default btn-sml Bt-model-close" data-dismiss="modal" value="<%= Resources.Strings.Close%>" />
                        </div>
                    </div>
                </div>
            </div>
            <script type="text/javascript">
                $(document).ready(function () {

                    HostSearch();

                });
                function pageLoad() {
                    HostSearch();
                }

                function HostSearch() {
                    var Lang = $("#hfMasterLang").val();
                    var AdnocGroupID = '<%=SessionVariables.LoginUser.CompanyGrpID  %>'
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
                                $("#<%=hfHostID.ClientID %>").val("0");
                            }
                        },
                        close: function (event, ui) {

                        }

                    });

                }

                function OpenPrintDialog() {
                    $('#divPrintConfirm').modal('show');
                    $("#divPrintConfirm").appendTo("body");
                }

                function PrintCard(url) {
                    window.open(url, 'popUpWindow', 'height=500,width=400,left=100,top=100,resizable=yes,scrollbars=yes,toolbar=yes,menubar=no,location=no,directories=no, status=yes');
                }
            </script>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

