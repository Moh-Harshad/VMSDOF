Imports CipherSecurity
Imports SmartV.UTILITIES

Partial Class VisitTransactionDetails
    Inherits BilingualPage

    Protected Sub VisitTransactionDetails_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
        SetTitle()
        If String.IsNullOrEmpty(securl("AppNo").ToString) Then
            Response.Redirect("~/Default/Logout.aspx")
        Else
            VisitTrans1.AppNo = securl("AppNo").ToString
        End If
    End Sub

    Protected Sub VisitTransactionDetails_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        Dim formID As String = "244"

        If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
            Response.Redirect("~/Default/Logout.aspx")
        End If
    End Sub
    Public Sub SetTitle()
        If SessionVariables.CultureInfo.Value = "en-US" Then
            PageHeader1.HeaderText = "View visit transactions"
            VisitHeader1.Lang = 0
            VisitTrans1.Lang = 0
        Else
            PageHeader1.HeaderText = "حركات طلب الزيارة"
            VisitHeader1.Lang = 1
            VisitTrans1.Lang = 1
        End If

    End Sub
End Class
