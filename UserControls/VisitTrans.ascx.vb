Imports SmartV.UTILITIES

Imports System.Data

Partial Class UserControls_VisitTrans
    Inherits System.Web.UI.UserControl

    Property Lang() As Integer
        Get
            Return ViewState("Lang")
        End Get
        Set(ByVal value As Integer)
            ViewState("Lang") = value
        End Set
    End Property
    Public Property Desc() As String
        Get
            Return ViewState("Desc")
        End Get
        Set(ByVal value As String)
            ViewState("Desc") = value
        End Set
    End Property
    Public Property AppNo() As String
        Get
            Return ViewState("AppNo")
        End Get
        Set(ByVal value As String)
            ViewState("AppNo") = value
        End Set
    End Property
    Public Sub gvTransLogBind()
        Dim obj As New VisitorService.VisitorServiceSoapClient()
        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageReult As VisitorService.MessageResultOfVisitorsTrans = obj.GetByAppNoUserID(AppNo, SessionVariables.LoginUser.ID, Lang)
        gvTransLog.DataSource = MessageReult.list
        gvTransLog.DataBind()
    End Sub

    Protected Sub gvTransLog_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvTransLog.PageIndexChanging
        gvTransLog.PageIndex = e.NewPageIndex
        gvTransLogBind()
    End Sub

    Protected Sub UserControls_VisitTrans_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If SessionVariables.CultureInfo.Value = "en-US" Then
                Lang = 0
            Else
                Lang = 1
            End If
            If Not String.IsNullOrEmpty(AppNo) Then
                gvTransLogBind()
                LoadDiagram()
            End If
        End If
    End Sub
    Public Sub LoadDiagram()
        Dim obj As New VisitorService.VisitorServiceSoapClient()
        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageReult As VisitorService.MessageResultOfVisitorsTrans = obj.GetByAppNoUserIDForTransDiagram(AppNo, SessionVariables.LoginUser.ID, Lang)
        rpTransfer.DataSource = MessageReult.list
        rpTransfer.DataBind()
    End Sub
End Class
