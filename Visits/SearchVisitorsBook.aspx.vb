Imports SmartV.UTILITIES

Partial Class Visits_SearchVisitorsABook
    Inherits BilingualPage

    Protected Sub Visits_SearchVisitorsABook_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        Dim formID As String = "231"
        If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
            Response.Redirect("~/default/Logout.aspx")
        End If
    End Sub
End Class
