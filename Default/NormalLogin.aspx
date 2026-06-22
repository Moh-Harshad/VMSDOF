<%@ Page Language="VB" AutoEventWireup="false" CodeFile="NormalLogin.aspx.vb" Inherits="Default_NormalLogin" %>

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
    <link href="../Styles/Load.css" rel="stylesheet" type="text/css" />


</head>
<body>
    <div>
        <div class="intro">
            <form id="form1" runat="server">
                <div id="divloading" class="loading" style="z-index: 999999 !important;">
                    <div class="lds-facebook center-loading">
                        <div>
                        </div>
                        <div>
                        </div>
                        <div>
                        </div>
                    </div>
                </div>
                <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="True">
                </asp:ScriptManager>
                <div class="login-page">

                    <div class="row">
                        <div class="col-md-6 left-col">
                            <div class="centerscreenbottom">
                                <div class="Bannertxt">
                                    <asp:Label ID="Label1" runat="server" Text="Welcome" CssClass="welcome-title"></asp:Label>
                                    <div class="clear">
                                        <div class="logo_client">
                                            <asp:Image ID="Image3" ImageUrl="~/assets/img/login-logo-pattern.png" runat="server" />
                                        </div>
                                    </div>
                                    <asp:Label ID="Label2" runat="server" Text="Visitor Management Portal" CssClass="sub-text"></asp:Label>
                                </div>
                                <div class="clear">
                                </div>
                            </div>
                        </div>
                        <div class="col-md-6 right-col bg_login">

                            <div class="login-panel">
                                <div class="bg-logo-pattern">
                                </div>
                                <div class="center-area-login">
                                    <div class="logo">
                                        <asp:Image ID="Image2" ImageUrl="~/assets/img/logo-adoff.png" runat="server" />
                                        <div class="vms-logo-brand-color" />
                                    </div>
                                </div>
                                <div class="clear">
                                </div>
                                <asp:UpdatePanel ID="upLogin" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>

                                        <asp:ValidationSummary ID="vsCheckIn" runat="server" ShowMessageBox="true" ShowSummary="false" ValidationGroup="Login" />
                                        <div class="form-group fgUser">
                                            <div class="input-group input-group-lg">
                                                <asp:TextBox ID="txtUserName" runat="server" CssClass="form-control  form-control_login " placeholder="User ID">
                                                </asp:TextBox>
                                                <span class="input-group-addon"><span class="sv-user">
                                                    <asp:Image ID="Image4" ImageUrl="~/assets/img/Licon_username.png" runat="server" />
                                                </span></span>
                                                <asp:RequiredFieldValidator runat="server" Display="None" ID="rfvUserName" ControlToValidate="txtUserName" ErrorMessage="Please Insert User Name" ValidationGroup="Login"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="form-group fgPswd">
                                            <div class="input-group input-group-lg">
                                                <asp:TextBox ID="txtPassword" runat="server" autocomplete="off" TextMode="Password" CssClass="form-control form-control_login" placeholder="Password">
                                                </asp:TextBox>
                                                <span class="input-group-addon"><span class="sv-user">
                                                    <asp:Image ID="Image5" ImageUrl="~/assets/img/Licon_pswrd.png" runat="server" />
                                                </span></span>
                                                <asp:RequiredFieldValidator runat="server" Display="None" ID="rfvPassword" ControlToValidate="txtPassword" ErrorMessage="Please Insert Password" ValidationGroup="Login"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="form-group">
                                            <asp:Button ID="btnLogin" runat="server" CssClass="btn-login btn-lg btn-block mainbutton" Text="Sign In" ValidationGroup="Login" />
                                        </div>
                                        <script type="text/javascript">
                                            function HideModalBackground() {
                                                $(".modal-backdrop").hide();
                                            }

                                            Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(startRequest);
                                            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function (evt, args) {
                                                endRequest()
                                            });
                                            function startRequest(sender, e) {
                                                document.getElementById('divloading').style.height = document.body.scrollHeight;
                                                document.getElementById('divloading').style.display = "block";

                                            }
                                            function endRequest() {
                                                document.getElementById('divloading').style.display = "none";
                                            }
                                        </script>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <div class="login-footer">
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="footer" style="display: none;">
                        <span>Copyright &copy;
                            <%=DateTime.Now.Year%>
                            | Smart Vision for Information Systems | All Rights Reserved </span>
                    </div>
                </div>
                <div class="clear">
                </div>
            </form>
        </div>
    </div>
</body>
</html>
