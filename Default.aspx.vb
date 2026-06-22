Imports Microsoft.Owin.Security
Imports Microsoft.Owin.Security.WsFederation
Imports System.Security.Claims
Partial Class _Default
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        Response.Redirect("default/login.aspx")
    End Sub
End Class
