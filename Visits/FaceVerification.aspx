<%@ Page Title="" Language="VB" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false"
    CodeFile="FaceVerification.aspx.vb" Inherits="Visits_FaceVerification" Theme="SvTheme" %>

<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="row">
        <div class="col-md-12">
            <uc1:PageHeader ID="PageHeader1" runat="server" />
        </div>
    </div>
    <asp:UpdatePanel ID="upFace" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <div class="Svpanel"> 
                <h3>
                    <a data-toggle="collapse" href="#collapse1" class="collapse-link clearfix">
                        <span class="pull-left">
                            <asp:Label ID="lblSearchTitle" Style="display: inline-block !important; margin: 0px !important;"
                                CssClass="accordionHeader" runat="server" meta:resourcekey="lblSearchTitle"></asp:Label>
                        </span>
                        <span class="pull-right">
                            <i class="fa fa-angle-down"></i>
                        </span>
                    </a>
                </h3>    
                <div id="collapse1" class="collapse in">
                    <div class="row">
                        <div class="col-md-3">
                              <div class="mar-y10 clearfix">
                            <asp:Label ID="lblVisitorName" runat="server" CssClass="titletxtblack" Text="<%$ Resources:Strings,VisitorName%>"></asp:Label>
                            <asp:TextBox ID="txtVisitorName" runat="server"></asp:TextBox>
                                  </div>
                        </div>
                        <div class="col-md-3">
                              <div class="mar-y10 clearfix">
                            <asp:Label ID="lblVisitorEmail" runat="server" Text="<%$ Resources:Strings,Email%>"></asp:Label>
                            <asp:TextBox ID="txtVisitorEmail" runat="server"></asp:TextBox>
                                  </div>
                        </div>
                        <div class="col-md-3">
                              <div class="mar-y10 clearfix">
                            <asp:Label ID="lblCardNo" runat="server" CssClass="titletxtblack" Text="<%$ Resources:Strings,CardNo%>"></asp:Label>
                            <asp:TextBox ID="txtCardNo" runat="server" onkeyup="QrRead();"></asp:TextBox>
                                  </div>
                        </div>
                        <div class="col-md-3">
                              <div class="mar-y10 clearfix">
                            <asp:Label ID="lblIDNo" runat="server" CssClass="titletxtblack" Text="<%$ Resources:Strings,DocumentNo%>"></asp:Label>
                            <asp:TextBox ID="txtIDNo" runat="server"></asp:TextBox>
                                  </div>
                        </div>
                        <div class="col-md-3">
                              <div class="mar-y10 clearfix">
                            <asp:Label ID="lblVisitNo" runat="server" CssClass="titletxtblack" Text="<%$ Resources:Strings,VisitNo%>"></asp:Label>
                            <asp:TextBox ID="txtVisitNo" runat="server"></asp:TextBox>
                                  </div>
                        </div>
                        <div class="col-md-3">
                              <div class="mar-y10 clearfix">
                            <asp:Button ID="btnSearch2" runat="server" SkinID="Search" Text="Search" CssClass="btn btn-primary"
                                ClientIDMode="Static" meta:resourcekey="btnSearch" Style="margin-top: 35px;" />
                                  </div>
                        </div>
                    </div>
                </div>
                 </div>
       
                        <div class="table-responsive coloricon visit-table-block">
                           
                                <asp:GridView ID="gvDashBoard" runat="server" PageSize="10" AutoGenerateColumns="False" CssClass="mGrid" AllowSorting="true" AllowPaging="true"
                                Width="100%">
                                <Columns>
                                    <asp:BoundField DataField="QRID" SortExpression="QRID" HeaderText="<%$ Resources:Strings,CardNo%>"/>
                                    <asp:BoundField DataField="VisitorName" SortExpression="VisitorName" HeaderText="<%$ Resources:Strings,VisitorName%>" />
                                    <asp:BoundField DataField="Email" SortExpression="Email" HeaderText="<%$ Resources:Strings,Email%>" />
                                    <asp:BoundField DataField="NationalityName" SortExpression="NationalityName" HeaderText="<%$ Resources:Strings,Nationality%>"/>
                                    <asp:BoundField DataField="CompanyName" SortExpression="CompanyName" meta:resourcekey="gvCompanyName" />
                                    <asp:BoundField DataField="DocumentNo" SortExpression="DocumentNo" HeaderText="<%$ Resources:Strings,DocumentNo%>"/>
                                    <asp:BoundField DataField="Schedule_From_Date" SortExpression="Schedule_From_Date" HeaderText="<%$ Resources:Strings,FromDate%>"/>
                                    <asp:BoundField DataField="Schedule_To_Date" SortExpression="Schedule_To_Date" HeaderText="<%$ Resources:Strings,ToDate%>"/>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:ImageButton ID="btnFaceVerify" runat="server" ImageUrl="~/Images/checkin.png" CommandArgument='<%#Eval("VisitorID") %>' CommandName="FaceVerify" />
                                                        <%--<asp:HiddenField ID="hfVisitorName" runat="server" Value='<%#Eval("VisitorName") %>' />
                                                        <asp:HiddenField ID="hfQRID" runat="server" Value='<%#Eval("QRID") %>' />
                                                        <asp:HiddenField ID="hfTimeFrom" runat="server" Value='<%#Eval("Appt_ArrivalTime") %>' />
                                                        <asp:HiddenField ID="hfTimeTo" runat="server" Value='<%#Eval("Appt_DepartureTime") %>' />
                                                        <asp:HiddenField ID="hfDocumentNo" runat="server" Value='<%#Eval("DocumentNo") %>' />
                                                        <asp:HiddenField ID="hfEmail" runat="server" Value='<%#Eval("Email") %>' />
                                                        <asp:HiddenField ID="hfMobileNo" runat="server" Value='<%#Eval("MobileNo") %>' />
                                                        <asp:HiddenField ID="hfNatID" runat="server" Value='<%#Eval("Nationality") %>' />  --%>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <PagerSettings Position="TopAndBottom" />
                            </asp:GridView>
                          
                        </div>
               
           

    
                   
         

            <div class="modal fade" id="divFaceVerify" role="dialog">
                <div class="modal-dialog">
                    <!-- Modal content-->
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal">
                                &times;</button>
                            <h4 class="modal-title">
                                <asp:Label ID="lblFaceVerfy" runat="server" meta:resourcekey="lblFaceVerfy"></asp:Label></h4>
                        </div>
                        <div class="modal-body">
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="compair_pic">
                                        <asp:Label ID="lblOrginalImage" runat="server" meta:resourcekey="lblOrginalImage"></asp:Label>
                                        <asp:Image ID="imgOrginal" runat="server" CssClass="rounded float-left" />
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="compair_pic">
                                        <asp:Label ID="lblCaptureImage" runat="server" meta:resourcekey="lblCaptureImage"></asp:Label>
                                        <asp:Image ID="imgCapture" runat="server" CssClass="rounded float-left" />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="clear">
                        </div>
                        <div class="modal-footer">
                            <asp:Button ID="btnFaceVerify" runat="server" CssClass="btn btn-default" meta:resourcekey="btnFaceVerify"
                                UseSubmitBehavior="false" data-dismiss="modal" />
                        </div>
                    </div>
                </div>
            </div>
            <div class="modal fade" id="divPrintConfirm">
                <div class="modal-dialog minwidth-model">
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
                                <div class="header">
                                </div>
                                <div class="logo">
                                    <img src="../assets/img/logo-client.jpg" />
                                </div>
                                <div class="clear">
                                </div>
                                <table style="padding: 0 15px; width: 100%" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblPrintVisitorNameTitle" runat="server" Text="<%$ Resources:Strings,VisitorName%>"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblPrintVisitorName" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="50">
                                            <asp:Label ID="lblPrintCompanyTitle" runat="server" Text="<%$ Resources:Strings,Company%>"></asp:Label>
                                        </td>
                                        <td class="company_name">
                                            <asp:Label ID="lblPrintCompany" runat="server" CssClass="company_name"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblPrintHostTitle" runat="server" Text="<%$ Resources:Strings,Host%>"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblPrintHost" runat="server" CssClass="company_name"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                                <table style="padding: 0 15px; width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td width="50">
                                            <asp:Label ID="lblPrintFloorTitle" runat="server" Text="<%$ Resources:Strings,Floor%>"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblPrintFloor" runat="server"></asp:Label>
                                        </td>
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
                                    <tr>
                                        <td colspan="2" align="center" class="bar-no">
                                            <asp:Label ID="lblPrintVisitorID" runat="server" CssClass="bar-no"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" align="center" class="barcode">
                                            <img src="../assets/img/barcode.png" />
                                        </td>
                                    </tr>
                                </table>
                                <div class="clear space-sm">
                                </div>
                                <table style="padding: 0 15px; width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td colspan="2" class="border-top"></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblPrintVisitDate" runat="server"></asp:Label>
                                        </td>
                                        <td align="right" dir="rtl">
                                            <asp:Label ID="Label15" runat="server" Text="شركة بترول أبوظبي"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" colspan="2">
                                            <asp:Label ID="Label19" runat="server" Text="Abu Dabi National Oil Company"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </div>
                        <!-- Modal footer -->
                        <div class="modal-footer text-center">
                            <asp:HiddenField ID="hfPrintUrl" runat="server" />
                            <asp:LinkButton ID="btnPrint" runat="server" CssClass="btn btn-default btn-sml Bt-model-print"
                                Text="print" meta:resourcekey="btnPrint"></asp:LinkButton>
                            <input type="button" class="btn btn-default btn-sml Bt-model-close" data-dismiss="modal"
                                value="<%= Resources.Strings.Close%>" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript">
        function SetCursor() {
            setTimeout(function () { $('#<%=txtCardNo.ClientID %>').focus() }, 1000);
        }

        function ShowSearch() {
            $("#collapse1").addClass("panel-collapse collapse in");
        }

    </script>
    <script type="text/javascript">
        function OpenFaceDialog() {
            $('#divFaceVerify').modal('show');
            $("#divFaceVerify").appendTo("body");
        }

        function OpenPrintDialog() {
            $('#divPrintConfirm').modal('show');
            $("#divPrintConfirm").appendTo("body");
        }

        function PrintCard(url) {
            window.open(url, 'popUpWindow', 'height=500,width=400,left=100,top=100,resizable=yes,scrollbars=yes,toolbar=yes,menubar=no,location=no,directories=no, status=yes');
        }

        //function PrintCard(url) {
        //    window.open = url;
        //}

    </script>
</asp:Content>
