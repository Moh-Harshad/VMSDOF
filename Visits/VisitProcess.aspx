<%@ Page Language="VB" AutoEventWireup="false" CodeFile="VisitProcess.aspx.vb" Inherits="Visits_VisitProcess" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>:: Visitor Management Portal::</title>
    <meta content="" charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=10" />
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1, minimum-scale=1" />
    <meta name="description" content="" />
    <meta name="author" content="" />
    <link rel="icon" href="assets/img/favicon.png" />
    <!-- Favicon -->
    <link href="../assets/css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="../assets/css/succes.css" rel="stylesheet" type="text/css" />
    <link href="../assets/css/font-awesome.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="modal-dialog modal-confirm">
            <div class="modal-content popupmodel">
                <div class="modal-header">
                    <div id="divMsgType" runat="server">
                        <i class="fa fa-check"></i>
                    </div>
                    <h4 class="modal-title"><asp:Label ID="lblTitle" runat="server"></asp:Label></h4>
                </div>
                <div class="modal-body">
                    <p class="text-center">
                        <asp:Label ID="lblMessage" runat="server"></asp:Label>
                    </p>
                </div>
                
            </div>
        </div>
    </form>
</body>
</html>
