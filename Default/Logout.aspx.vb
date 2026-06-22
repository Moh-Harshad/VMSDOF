Imports SmartV.UTILITIES
Partial Class Default_Logout
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        Session.Clear()
        Session.Abandon()
        Session.RemoveAll()

        If Request.Cookies("ASP.NET_SessionId") IsNot Nothing Then
            Response.Cookies("ASP.NET_SessionId").Value = String.Empty
            'Response.Cookies("ASP.NET_SessionId").Expires = DateTime.Now.AddMonths(-20)
        End If

        If Request.Cookies("LoginToken") IsNot Nothing Then
            Response.Cookies("LoginToken").Value = String.Empty
            ' Response.Cookies("LoginToken").Expires = DateTime.Now.AddMonths(-20)
        End If

        Response.Redirect("Login.aspx")
    End Sub
End Class
