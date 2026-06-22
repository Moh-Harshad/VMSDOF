<%@ Page Title="" Language="VB" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false"
    CodeFile="DashBoard.aspx.vb" Inherits="Visits_DashBoard" Theme="SvTheme" Culture="auto"
    UICulture="auto" %>

<%--<%@ Register Src="~/UserControls/VisitorComments.ascx" TagName="VisitorComments"
    TagPrefix="uc1" %>--%>
<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .loading {
            background: transparent !important;
        }

        .lds-facebook div {
            background: #9eb9ff !important;
        }


        .onlycheckbox .inlineradio .ui-radio {
            margin: 0px;
        }

        .tick {
            padding-top: 0 !important;
            position: relative;
        }


            .tick label {
                padding: 0 20px 0 20px;
                border-radius: 3px;
                border: 1px solid #D1D3D4;
                line-height: 24px;
            }



            .tick .ui-radio input[type="radio"] + span:before, .tick .ui-radio input[type="radio"] + label:before {
                position: absolute;
                display: block;
                top: -1px;
                bottom: 0;
                left: 0;
                content: '';
                width: 25px;
                height: 26px;
                border-radius: 3px 0 0 3px;
                border: 1px solid #ccc !important;
                background: #ffffff !important;
            }

            .tick .ui-radio input[type="radio"]:checked + span:after, .tick .ui-radio input[type="radio"]:checked + label:after {
                /* content: '\2714'; */
                text-indent: 2px;
                color: #ffffff;
                background-size: 14px 18px;
                border: 0px;
                line-height: 13px;
                height: 24px;
                width: 24px;
                top: 0px;
                padding: 5px;
            }

        .ui-radio input[type="radio"] + span:before, .ui-radio input[type="radio"] + label:before {
            border-width: 0px !important;
        }

        .colour_palletDash .SVlabel {
            margin-bottom: -2px !important;
        }
    </style>
    <script type="text/javascript">

        function ShowBlackListConfirm(message) {
            Lobibox.confirm({
                msg: message,
                title: 'Notification',
                callback: function ($this, type, ev) {
                    if (type == 'yes') {
                        $("#<%=btnCheckIn.ClientID%>").click();

                    }
                    else {
                        return false;
                    }
                    //Your code goes here
                }
            });
            return false;

        }
        function pageLoad() {
            VisitorCheckIn();

            setInterval(function () {

                $("#btnSearch").trigger("click");
                // SetCursor();
            },

                $('#<%=rblRefreshTime.ClientID %> input:checked').val() * 60000
            );

        }

        function SetCursor() {
            setTimeout(function () { $('#<%=txtCardNo.ClientID %>').focus() }, 500);
        }

        function ShowSearch() {
            $("#collapse1").addClass("panel-collapse collapse in");
        }

        function QrRead() {
            var cardNo = $('#<%=txtCardNo.ClientID %>').val();
            
            if (cardNo.length >= 7) {
                $("#<%=btnSearch.ClientID%>").trigger("click");
                <%--var matches = cardNo.match(/\#(.*?)\#/);

                if (matches) {
                    var submatch = matches[1];
                    $('#<%=txtCardNo.ClientID %>').val(submatch);
                    $("#<%=btnSearch.ClientID%>").trigger("click");
                }--%>

            }
            setTimeout(function () { $('#<%=txtCardNo.ClientID %>').focus() }, 500);

        }
    </script>
    <script type="text/javascript">
        //        function GetAssets(id) {
        //            var AssetID = $("#" + id).data("id");
        //            var status = $("#" + id + ' input:checked').val()
        //            if (status == "yes") {
        //                $("#hfAssetsCheck").val($("#hfAssetsCheck").val() + "," + AssetID);
        //                $("#hfAssetsUnCheck").val($("#hfAssetsUnCheck").val().replace("," + AssetID, ""));
        //            }
        //            else {
        //                $("#hfAssetsCheck").val($("#hfAssetsCheck").val().replace("," + AssetID, ""));
        //                $("#hfAssetsUnCheck").val($("#hfAssetsUnCheck").val() + "," + AssetID);
        //            }
        //            var e = $("#hfAssetsCheck").val();
        //        }

        function OpenPrintDialog() {
            $('#divPrintConfirm').modal('show');
            $("#divPrintConfirm").appendTo("body");
        }
        function PrintVisitCard() {
            window.open("CardPreview.aspx?ApplnNo=" + $("#hfVisitorID").val(), "popup", "width=800,height=650,left=175,top=10,resizable=yes");
        }

        function PrintCard(url) {
            window.open(url, 'popUpWindow', 'height=500,width=400,left=100,top=100,resizable=yes,scrollbars=yes,toolbar=yes,menubar=no,location=no,directories=no, status=yes');
        }

        function OpenAccessCardDialog() {
            setTimeout(function () { $('#<%=txtAccessCardNoInsert.ClientID %>').focus() }, 1000);

            $('#divAccessCardNo').modal('show');
            //$("#divAccessCardNo").appendTo("body");
        }

        //function PrintCard(url) {
        //    window.location = url;
        //}
        function VisitorCheckIn() {
            $('#<%=txtAccessCardNoInsert.ClientID %>').keypress(function (e) {
                var key = e.which;
                if (key == 13)  // the enter key code
                {
                    $('#<%=btnAccessCardNo.ClientID %>').click();
                    return false;
                }
            });
        }

        function HideAccessCardDialog() {

            setTimeout(function () { $('#<%=txtCardNo.ClientID %>').focus() }, 500);
            $(".modal-backdrop").hide();
            $('#divAccessCardNo').modal('hide');
            //$("#divAccessCardNo").appendTo("body");
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Button ID="btnCheckIn" runat="server" Style="display: none;" />
            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="true" ShowSummary="false" ValidationGroup="SaveAccessCardNo" />
            <div class="row">
                <div class="col-xs-12">
                    <uc1:PageHeader ID="PageHeader1" runat="server" />
                </div>
            </div>
            <div class="dashboard-icons-header">
                <div class="dashboard-icons-angle-left">
                    <i class="fa fa-angle-left" aria-hidden="true"></i>
                </div>
                <ul class="list-inline">
                    <li>
                        <a href="#">
                            <div class="icons-header-notifc">
                                <img src="../assets/img/icon-grey1.png" title="<%=Resources.Strings.ExpectedVisitors %>" class="img-responsive" />
                                <asp:Label ID="lblExpected" runat="server" CssClass="number bg-blue-number" Text="0" SkinID="Normal"></asp:Label>
                            </div>
                        </a>
                    </li>
                    <li>
                        <a href="#">
                            <div class="icons-header-notifc">
                                <img src="../assets/img/icon-grey2.png" title="<%=Resources.Strings.CheckInVisitors %>"  class="img-responsive" />
                                <asp:Label ID="lblCheckIn" runat="server" Cssclass="number bg-green-number" Text="0" SkinID="Normal"></asp:Label>
                            </di>
                        </a>
                    </li>
                    <li>
                        <a href="#">
                            <div class="icons-header-notifc">
                                <img src="../assets/img/icon-grey3.png" title="<%=Resources.Strings.CheckOutVisitors %>" class="img-responsive" />
                                <asp:Label ID="lblCheckOut" runat="server" Cssclass="number bg-red-number" Text="0" SkinID="Normal"></asp:Label>
                            </div>
                        </a>
                    </li>
                    <li>
                        <a href="#">
                            <div class="icons-header-notifc">
                                <img src="../assets/img/icon-grey5.png" title="<%=Resources.Strings.Vip %>" class="img-responsive" />
                                <asp:Label ID="lblVip" runat="server" Cssclass="number bg-yellow-number" Text="0" SkinID="Normal"></asp:Label>
                            </div>
                        </a>
                    </li>
                    <li>
                        <a href="#">
                            <div class="icons-header-notifc">
                                <img src="../assets/img/icon-grey4.png" title="<%=Resources.Strings.TotalVisitors %>"  class="img-responsive" />
                                <asp:Label ID="lblTotalVisitor" runat="server" Cssclass="number bg-lightblue-number" Text="0" SkinID="Normal"></asp:Label>
                            </div>
                        </a>
                    </li>
                </ul>

            </div>
            <div class="Svpanel">
                <div class="row">
                    <div class="col-md-6">
                        <div class="radiobtn tick">
                            <span style="margin: 15px 10px 0 0;">
                                <asp:Label ID="lblRefresh" runat="server" meta:resourcekey="lblRefresh"></asp:Label>
                            </span>
                            <span class="radio-btn-table">
                                <asp:RadioButtonList ID="rblRefreshTime" runat="server" AutoPostBack="true">
                                    <asp:ListItem>1</asp:ListItem>
                                    <asp:ListItem>10</asp:ListItem>
                                    <asp:ListItem>30</asp:ListItem>
                                </asp:RadioButtonList>
                            </span>
                            <span class="minlbl">
                                <asp:Label ID="Label3" runat="server" Text="/ Min"></asp:Label>
                            </span>
                        </div>
                    </div>
                    <div class="col-md-6 text-right pull-right">
                        <div class="refresh_logtym">
                            <asp:ImageButton ID="btnRefresh" runat="server" ImageUrl="~/App_Themes/img/refresh1.png"
                                meta:resourcekey="btnRefresh" SkinID="Refresh" Style="margin-top: 0px;" />
                            <asp:Label ID="lblLastRefresh" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>

            <div class="Svpanel">
                <h3 class="clearfix" data-toggle="collapse" href="#collapse1" class="collapse-link">
                    <span class="pull-left">
                        <asp:Label ID="Label2" CssClass="accordionHeader" runat="server" meta:resourcekey="NlblSearchTitle"></asp:Label>
                    </span>
                    <span class="pull-right">
                        <i class="fa fa-angle-down pull-right"></i>
                    </span>
                </h3>
                <div id="collapse1" class="panel-collapse collapse in  pb-0">
                    <div class="checkbox-collapse">
                        <div class="row">
                            <div class="col-md-10">
                                <div class="radiobtn tick">
                                    <asp:RadioButtonList ID="rblStatus" runat="server">
                                        <asp:ListItem Value="-1" meta:resourcekey="liAll"></asp:ListItem>
                                        <asp:ListItem Selected="True" Value="0" meta:resourcekey="liArrival"></asp:ListItem>
                                        <asp:ListItem Value="1" meta:resourcekey="liCheckIn"></asp:ListItem>
                                        <asp:ListItem Value="2" meta:resourcekey="liCheckOut"></asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                            </div>
                            <div class="col-md-2 mar-5 trd">
                                <asp:Button ID="btnSearch" runat="server" SkinID="Search" Text="Search" CssClass="btn btn-primary"
                                    ClientIDMode="Static" meta:resourcekey="btnSearch" Style="margin-top: 0px;" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="Svpanel">
                <h3 class="clearfix" data-toggle="collapse" href="#Div2" class="collapse-link">
                    <span class="pull-left">
                        <asp:Label ID="lblSearchTitle" CssClass="accordionHeader" runat="server" meta:resourcekey="lblSearchTitle"></asp:Label>
                    </span>
                    <span class="pull-right">
                        <i class="fa fa-angle-down pull-right"></i>
                    </span>
                </h3>
                <div id="Div2" class="panel-collapse collapse in">
                    <div class="row">
                        <div class="col-md-3">
                            <div class="pull-left">
                                <asp:Label ID="lblGroupName" runat="server" Text="<%$Resources:Strings, Groups %>"></asp:Label>
                            </div>
                            <div class="pull-left">
                                <span class="mandatorynew">*</span>
                            </div>
                            <asp:DropDownList ID="ddlCompanyGroup" runat="server" AutoPostBack="True" AppendDataBoundItems="True">
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3">
                            <asp:Label ID="lblVisitorName" runat="server" CssClass="titletxtblack" meta:resourcekey="lblVisitorName"></asp:Label>
                            <asp:TextBox ID="txtVisitorName" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <asp:Label ID="lblVisitorEmail" runat="server" meta:resourcekey="lblEmailVisitor"></asp:Label>
                            <asp:TextBox ID="txtVisitorEmail" runat="server"></asp:TextBox>
                        </div>

                    </div>
                    <div class="row">
                        <div class="col-md-3">
                            <asp:Label ID="lblIDNo" runat="server" CssClass="titletxtblack" meta:resourcekey="lblIDNo"></asp:Label>
                            <asp:TextBox ID="txtIDNo" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <asp:Label ID="lblCardNo" runat="server" CssClass="titletxtblack" Text="<%$Resources:Strings, QR %>"></asp:Label>
                            <asp:TextBox ID="txtCardNo" runat="server" onkeyup="QrRead();"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <asp:Label ID="lblVisitNo" runat="server" CssClass="titletxtblack" meta:resourcekey="lblVisitNo"></asp:Label>
                            <asp:TextBox ID="txtVisitNo" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <asp:Label ID="lblAccessCardNo" runat="server" CssClass="titletxtblack"  Text="<%$Resources:Strings, AccessCardNo %>"></asp:Label>
                            <asp:TextBox ID="txtAccessCardNo" runat="server"></asp:TextBox>
                        </div>

                    </div>
                    <div class="row">
                        <div class="col-md-3">
                            <asp:Button ID="btnSearch2" runat="server" SkinID="Search" Text="Search" CssClass="btn btn-primary"
                                ClientIDMode="Static" meta:resourcekey="btnSearch" Style="margin-top: 28px;" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="table-responsive coloricon visit-table-block">
                <asp:GridView ID="gvDashBoard" runat="server" AutoGenerateColumns="False" CssClass="mGrid"
                    AllowSorting="true" Width="100%">
                    <Columns>
                        <asp:BoundField DataField="Visit_No" SortExpression="Visit_No" HeaderText="<%$Resources:Strings, VisitNo %>" />
                        <asp:TemplateField SortExpression="VisitorName" HeaderText="<%$Resources:Strings, VisitorName %>">
                            <ItemTemplate>
                                <div class="b-list">
                                    <asp:Image ID="imgWatchList" runat="server" ImageUrl="~/Images/Icons/WatchList.gif" CssClass="blackl-img" ToolTip="Watch List Visitor" />
                                    <%#Eval("VisitorName")%>
                                </div>
                            </ItemTemplate>
                            <HeaderStyle />
                        </asp:TemplateField>
                        <asp:BoundField DataField="Email" SortExpression="Email" HeaderText="<%$Resources:Strings, Email %>" />
                        <asp:BoundField DataField="DocumentNo" SortExpression="DocumentNo" HeaderText="<%$Resources:Strings, DocumentNo %>" />
                        <asp:TemplateField SortExpression="HostName" HeaderText="<%$Resources:Strings, Host %>">
                            <ItemTemplate>
                                <%#Eval("HostName") & " - " & Eval("SectionEnName")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="FloorName" SortExpression="FloorName" HeaderText="<%$Resources:Strings, Floor %>" />
                       <asp:TemplateField HeaderText="<%$Resources:Strings, FromTime %>" SortExpression="VisitStartTime">
                            <ItemTemplate>
                                <%#CDate(Eval("ScheduleFromDate")).ToString("dd/MM/yyyy") & " " & Eval("VisitStartTime") %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="<%$Resources:Strings, ToTime %>" SortExpression="VisitEndTime">
                            <ItemTemplate>
                                <%#CDate(Eval("ScheduleToDate")).ToString("dd/MM/yyyy") & " " & Eval("VisitEndTime") %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <%--<asp:BoundField DataField="VisitEndTime" SortExpression="VisitEndTime" HeaderText="<%$Resources:Strings, ToTime %>" />--%>
                        <%--<asp:BoundField DataField="VisitStartTime" SortExpression="VisitStartTime" HeaderText="<%$Resources:Strings, FromTime %>" />
                        <asp:BoundField DataField="VisitEndTime" SortExpression="VisitEndTime" HeaderText="<%$Resources:Strings, ToTime %>" />--%>
                        <asp:BoundField DataField="CheckIn" SortExpression="CheckIn" HeaderText="<%$Resources:Strings, CheckInTime %>" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" />
                        <asp:BoundField DataField="CheckOut" SortExpression="CheckOut" HeaderText="<%$Resources:Strings, CheckOutTime %>" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" />
                        <asp:BoundField DataField="QRID" SortExpression="QRID" HeaderText="<%$Resources:Strings, QR %>"  />
                        <asp:BoundField DataField="GatePassNo" SortExpression="GatePassNo" HeaderText="<%$Resources:Strings, AccessCardNo %>"  />
                      
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Image ID="imgVisitor" runat="server" CssClass="pro_img1" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <table>
                                    <tr>
                                        <td>
                                            <asp:ImageButton ID="btnCheckIn" runat="server" ImageUrl="~/Images/checkin.png" CommandArgument='<%#Eval("VisitorID") %>' CommandName="CheckIn" ToolTip="<%$Resources:Strings, CheckIn %>"/>
                                        </td>
                                        <td>
                                            <asp:ImageButton ID="btnCheckOut" runat="server" ImageUrl="~/Images/checkout.png" CommandArgument='<%#Eval("VisitorID") %>' CommandName="CheckOut" Visible="false" ToolTip="<%$Resources:Strings, CheckOut %>"/>
                                        </td>
                                        <td>
                                            <asp:ImageButton ID="btnPrint" runat="server" ImageUrl="~/assets/img/reprint.png" CommandArgument='<%#Eval("VisitorID") %>' CommandName="Print" Visible="false" ToolTip="<%$Resources:Strings, PrintVisitorCard %>"/>
                                        </td>
                                    </tr>
                                </table>
                                <asp:HiddenField ID="hfIsCompanyEmp" runat="server" Value='<%#Eval("IsCompanyEmployee") %>' />
                                <asp:HiddenField ID="hfEmpCardNo" runat="server" Value='<%#Eval("EmpCardNo") %>' />
                                <asp:HiddenField ID="hfScheduleFromDate" runat="server" Value='<%#Eval("ScheduleFromDate") %>' />
                                <asp:HiddenField ID="hfScheduleToDate" runat="server" Value='<%#Eval("ScheduleToDate") %>' />
                                <asp:HiddenField ID="hfVisitorStatus" runat="server" Value='<%#Eval("VisitorStatus") %>' />
                                <asp:HiddenField ID="hfBookID" runat="server" Value='<%#Eval("BookID") %>' />
                                <asp:HiddenField ID="hfVisitorName" runat="server" Value='<%#Eval("VisitorName") %>' />
                                <asp:HiddenField ID="hfQRID" runat="server" Value='<%#Eval("QRID") %>' />
                                <asp:HiddenField ID="hfTimeFrom" runat="server" Value='<%#Eval("AccessControlFromTime") %>' />
                                <asp:HiddenField ID="hfTimeTo" runat="server" Value='<%#Eval("AccessControlToTime") %>' />
                                <asp:HiddenField ID="hfTransID" runat="server" Value='<%#Eval("TransID") %>' />
                                <asp:HiddenField ID="hfIsVisitorCardPrint" runat="server" Value='<%#Eval("IsVisitorCardPrint") %>' />
                                <asp:HiddenField ID="hfIsVisitorCardUsed" runat="server" Value='<%#Eval("IsVisitorCardUsed") %>' />
                                <asp:HiddenField ID="hfBuildingID" runat="server" Value='<%#Eval("BuildingID") %>' />
                                <asp:HiddenField ID="hfCreatedUserType" runat="server" Value='<%#Eval("CreatedUserType") %>' />
                                <asp:HiddenField ID="hfDocumentType" runat="server" Value='<%#Eval("DocumentType") %>' />
                                <asp:HiddenField ID="hfDocumentNo" runat="server" Value='<%#Eval("DocumentNo") %>' />
                                <asp:HiddenField ID="hfEmail" runat="server" Value='<%#Eval("Email") %>' />
                                <asp:HiddenField ID="hfMobileNo" runat="server" Value='<%#Eval("MobileNo") %>' />
                                <asp:HiddenField ID="hfNatID" runat="server" Value='<%#Eval("Nationality") %>' />
                                <asp:HiddenField ID="hfIsSecurityApprove" runat="server" Value='<%#Eval("IsSecurityApprove") %>' />
                                <asp:HiddenField ID="hfEnableOtherDocuments" runat="server" Value='<%#Eval("EnableOtherDocuments") %>' />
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
                                        <td>
                                            <asp:Label ID="lblPrintCompanyTitle" runat="server" Text="<%$ Resources:Strings,Company%>"></asp:Label>
                                        </td>
                                        <td class="company_name">
                                            <asp:Label ID="lblPrintCompany" runat="server" CssClass="company_name"></asp:Label>
                                        </td>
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

            <div class="modal" id="divAccessCardNo">
                <div class="modal-dialog max-width90">
                    <div class="modal-content">

                        <!-- Modal Header -->
                        <div class="modal-header">
                            <h4 class="modal-title">Access Card No</h4>
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                        </div>

                        <!-- Modal body -->
                        <div class="modal-body text-center bigtext">
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="pull-left">
                                        <asp:Label ID="lblAccessCardNoInsert" runat="server" Text="Access Card No"></asp:Label>
                                    </div>
                                    <div class="pull-left">
                                        <span class="mandatorynew">*</span>
                                    </div>
                                    <asp:TextBox ID="txtAccessCardNoInsert" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfAccessCard" runat="server" ControlToValidate="txtAccessCardNoInsert" Display="None" ValidationGroup="SaveAccessCardNo" ErrorMessage="Please, Insert access card number"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>

                        <!-- Modal footer -->
                        <div class="modal-footer">
                            <asp:Button ID="btnAccessCardNo" runat="server" SkinID="Save" Text="Save" CssClass="btn btn-primary" ValidationGroup="SaveAccessCardNo" />
                            <asp:HiddenField ID="hfCheckInType" runat="server" />
                        </div>
                        <div class="clear"></div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
