Imports SmartV.UTILITIES

Partial Class VisitTransaction
    Inherits BilingualPage

    Protected Sub Visits_SearchVisitorsAll_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        Dim formID As String = "244"
        
        If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
            Response.Redirect("~/default/Logout.aspx")
        End If
    End Sub
End Class
