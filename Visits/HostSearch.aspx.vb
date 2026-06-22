
Imports System.Reflection

Partial Class Visits_HostSearch
    Inherits BilingualPage

    Protected Sub Visits_HostSearch_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim formID As String = "194"
            If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
                Response.Redirect("~/default/Logout.aspx")
            End If
        End If
    End Sub

End Class
