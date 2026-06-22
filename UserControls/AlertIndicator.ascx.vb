Imports CipherSecurity
Imports SmartV.UTILITIES
Imports System.Drawing
Imports System.Reflection


Partial Class Controls_AlertIndicator
    Inherits System.Web.UI.UserControl

    Public Property Lang() As Integer
        Get
            Return ViewState("Lang")
        End Get
        Set(ByVal value As Integer)
            ViewState("Lang") = value
        End Set
    End Property

    Public Sub LoadApplications()
        Dim obj As New SysUsersService.SysUsersServiceSoapClient()
        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.GetAlertByUserID(Lang, SessionVariables.LoginUser.ID, SessionVariables.LoginUser.UserType, SessionVariables.LoginUser.CompanyGrpID)
        gvNotification.DataSource = MessageResult.Data
        gvNotification.DataBind()
    End Sub

    Protected Sub gvNotification_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvNotification.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim hlStatus As HyperLink = CType(e.Row.FindControl("hlStatus"), HyperLink)
            Dim MapStatusID As Integer = CInt(DataBinder.Eval(e.Row.DataItem, "VISitStatus"))

            If MapStatusID = 1 Then
                e.Row.CssClass = "new-request-color"

            ElseIf MapStatusID = 2 Then
                e.Row.CssClass = "Under-Processing-Host"

            ElseIf MapStatusID = 3 Then
                e.Row.CssClass = "pending-approval-color"

            ElseIf MapStatusID = 4 Then
                e.Row.CssClass = "rejected-color"

            ElseIf MapStatusID = 9 Then
                e.Row.CssClass = "Approved-color"

            ElseIf MapStatusID = 22 Then
                e.Row.CssClass = "cancelled-color"
            End If

            If MapStatusID = 2 Then
                MapStatusID = 1
            End If
            'Dim AppCount As Integer = CInt(DataBinder.Eval(e.Row.DataItem, "CountApp"))


            'If AppCount <= 5 Then
            '    e.Row.BackColor = HexToColor("#E5E5E5")
            '    e.Row.ForeColor = Drawing.Color.Black

            'ElseIf AppCount > 5 AndAlso AppCount < 10 Then
            '    e.Row.ForeColor = Drawing.Color.Black
            '    e.Row.BackColor = HexToColor("#e4cf9a")
            'Else
            '    e.Row.BackColor = HexToColor("#119200")
            '    e.Row.ForeColor = Drawing.Color.Black
            'End If
            hlStatus.NavigateUrl = New SecureUrl("../Visits/HostSearch.aspx?VisitStatusID=" & MapStatusID & "&FromDate=" & Date.Now.ToShortDateString & "&ToDate=" & Date.Now.ToShortDateString).ToString

        End If
    End Sub


    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If SessionVariables.CultureInfo.Value = "en-US" Then
            Lang = 0
        Else
            Lang = 1
        End If
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            Try
                'If SessionVariables.LoginUser.UserType = 8 Or SessionVariables.LoginUser.UserType = 9 Or SessionVariables.LoginUser.UserType = 10 Or SessionVariables.LoginUser.UserType = 11 Then
                '    pnlNormal.Visible = True
                '    pnlVIP.Visible = True

                'ElseIf SessionVariables.LoginUser.UserType = 6 Then
                '    pnlNormal.Visible = True
                '    pnlVIP.Visible = True

                'ElseIf SessionVariables.LoginUser.UserType = 2 Then
                '    pnlNormal.Visible = True
                '    pnlVIP.Visible = True

                'Else
                '    pnlNormal.Visible = True
                'End If

                LoadApplications()
                LoadVipNotifications()
            Catch ex As Exception
                CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            End Try

        End If
    End Sub

    Public Function HexToColor(hex As String) As Color
        Return ColorTranslator.FromHtml(hex)
    End Function

    Public Sub LoadVipNotifications()
        Dim obj As New SysUsersService.SysUsersServiceSoapClient()
        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.VIP_Visits_Notification(SessionVariables.LoginUser.ID, Lang)
        gvVipNotification.DataSource = MessageResult.Data
        gvVipNotification.DataBind()
    End Sub

    Private Sub gvVipNotification_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvVipNotification.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim hlStatus As HyperLink = CType(e.Row.FindControl("hlStatus"), HyperLink)
            Dim MapStatusID As Integer = CInt(DataBinder.Eval(e.Row.DataItem, "MapStatusID"))

            If MapStatusID = 1 Then
                e.Row.CssClass = "new-request-color"

            ElseIf MapStatusID = 2 Then
                e.Row.CssClass = "Under-Processing-Host"

            ElseIf MapStatusID = 3 Then
                e.Row.CssClass = "pending-approval-color"

            ElseIf MapStatusID = 4 Then
                e.Row.CssClass = "rejected-color"

            ElseIf MapStatusID = 9 Then
                e.Row.CssClass = "Approved-color"

            ElseIf MapStatusID = 22 Then
                e.Row.CssClass = "cancelled-color"
            End If

            If MapStatusID = 2 Then
                MapStatusID = 1
            End If
            ' Dim AppCount As Integer = CInt(DataBinder.Eval(e.Row.DataItem, "CountApp"))


            'If AppCount <= 5 Then
            '    e.Row.BackColor = HexToColor("#E5E5E5")
            '    e.Row.ForeColor = Drawing.Color.Black

            'ElseIf AppCount > 5 AndAlso AppCount < 10 Then
            '    e.Row.ForeColor = Drawing.Color.Black
            '    e.Row.BackColor = HexToColor("#e4cf9a")
            'Else
            '    e.Row.BackColor = HexToColor("#119200")
            '    e.Row.ForeColor = Drawing.Color.Black
            'End If

            hlStatus.NavigateUrl = New SecureUrl("../VIP/VisitsFollowup.aspx?VisitStatusID=" & MapStatusID & "&FromDate=" & Date.Now.ToShortDateString & "&ToDate=" & Date.Now.ToShortDateString).ToString
        End If
    End Sub
End Class
