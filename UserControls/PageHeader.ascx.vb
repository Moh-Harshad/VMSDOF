
Partial Class UserColntrols_PageHeader
    Inherits System.Web.UI.UserControl
    Public WriteOnly Property HeaderText() As String

        Set(ByVal value As String)
            LbHeader.Text = value
        End Set
    End Property

End Class
