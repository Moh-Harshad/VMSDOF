<%@ Page Language="VB" AutoEventWireup="false" CodeFile="CardPrint.aspx.vb" Theme="SvTheme" Inherits="Visits_CardPrint" %>

<!DOCTYPE html  >
<html>
<head runat="server">
    <title></title>
    <link href="../assets/css/CardPrint.css" rel="stylesheet" />

    <!--====new CSS Added=====-->
   <script type="text/javascript"> 
        function Print() {
            try {
                window.print();

                open(location, '_self').close();
            }
            catch (ex) {
                console.log(ex);
            }
        }
    </script>

</head>
<body onload="Print();">
    <form id="form1" runat="server">

        <table class="TableStyle">
            <tr>
                <td class="tdlogo">
                    <asp:Image ID="imgClient" runat="server" CssClass="logo" />
                </td>
            </tr>
            <tr>
                <td>
                    <table class="innerTable">
                        <tr>
                            <td class="Lables">
                                <asp:Label ID="lblPrintVisitorNameTitle" runat="server" Text="<%$ Resources:Strings,VisitorName%>" SkinID="PrintCard"></asp:Label>
                            </td>
                            <td class="Data">
                                <asp:Label ID="lblPrintVisitorName" runat="server" SkinID="PrintCard" CssClass="printout-truncate"></asp:Label>
                            </td>
                        </tr>

                        <tr>
                            <td class="Lables">
                                <asp:Label ID="lblPrintCompanyTitle" runat="server" Text="<%$ Resources:Strings,Company%>" SkinID="PrintCard"></asp:Label>
                            </td>
                            <td class="Data">
                                <asp:Label ID="lblPrintCompany" runat="server" SkinID="PrintCard" CssClass="printout-truncate"></asp:Label>
                            </td>
                        </tr>

                        <tr>
                            <td class="Lables">
                                <asp:Label ID="lblPrintHostTitle" runat="server" Text="<%$ Resources:Strings,Host%>" SkinID="PrintCard"></asp:Label>
                            </td>
                            <td class="Data">
                                <asp:Label ID="lblPrintHost" runat="server" SkinID="PrintCard" CssClass="printout-truncate"></asp:Label>
                            </td>
                        </tr>

                        <tr>
                            <td class="Lables">
                                <asp:Label ID="lblPrintFloorTitle" runat="server" Text="<%$ Resources:Strings,Floor%>" SkinID="PrintCard"></asp:Label>
                            </td>
                            <td class="Data">
                                <asp:Label ID="lblPrintFloor" runat="server" SkinID="PrintCard"></asp:Label>
                            </td>
                        </tr>

                        <tr>
                            <td class="Lables">
                                <asp:Label ID="lblPrintVisitTimeTitle" runat="server" Text="<%$ Resources:Strings,VisitTime%>" SkinID="PrintCard"></asp:Label>
                            </td>
                            <td class="Data">
                                <asp:Label ID="lblPrintVisitTimeFrom" runat="server" SkinID="PrintCard"></asp:Label>
                                <asp:Label ID="Label16" runat="server" Text="-" SkinID="PrintCard"></asp:Label>
                                <asp:Label ID="lblPrintVisitTimeTo" runat="server" SkinID="PrintCard"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td class="tdQr">
                    <asp:Image ID="imgQR" runat="server" CssClass="Qr" />
                </td>
            </tr>
            <tr>
                <td class="border-top"></td>
            </tr>
            <tr>
                <td>
                    <table class="innerTable">
                        <tr>
                            <td class="footerleft">
                                <asp:Label ID="lblPrintVisitDate" runat="server" SkinID="PrintCard"></asp:Label>
                            </td>
                            <td class="footerright">
                                <asp:Label ID="lblGroupNameAr" runat="server" SkinID="PrintCard"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td class="footercenter">
                    <asp:Label ID="lblGroupNameEn" runat="server" SkinID="PrintCard"></asp:Label>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
