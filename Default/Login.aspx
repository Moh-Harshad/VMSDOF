<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Login.aspx.vb" Inherits="Default_Login" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <title>:: Visitor Management Portal ::</title>
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1, minimum-scale=1">
    <meta name="description" content="">
    <meta name="author" content="">
    <link rel="icon" href="../assets/img/favicon.png">
    <link href="../assets/css/bootstrap.min.css" rel="stylesheet">
    <link href="../assets/css/custom.css" rel="stylesheet" />
    <link href="../assets/css/loginpage.css" rel="stylesheet" />
</head>
<body>
    <div class="bgform"></div>
    <div class="intro">
        <form id="form1" runat="server">
            <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="True">
            </asp:ScriptManager>

            <div class="Bannerform">
                <asp:Label ID="Label1" runat="server" Text="Welcome To" CssClass="welcome-titleform"></asp:Label>


                <div class="clear">
                </div>
                <div class="logo">
                    <asp:Image ID="Image2" ImageUrl="~/assets/img/logo1.png" runat="server" />
                </div>

            </div>
            <div class="footer">
                <span>Copyright &copy;
                    <%=DateTime.Now.Year%>
                    | Smart Vision for Information Systems | All Rights Reserved </span>
            </div>
        </form>
    </div>

</body>
</html>
