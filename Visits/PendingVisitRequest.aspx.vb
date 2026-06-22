Imports SmartV.UTILITIES
Imports System.Data
Imports System.Reflection

Partial Class PendingVisitRequest
    Inherits BilingualPage

    Public Property Lang() As Integer
        Get
            Return ViewState("Lang")
        End Get
        Set(ByVal value As Integer)
            ViewState("Lang") = value
        End Set
    End Property
    Private Property SortBy() As String
        Get
            Return ViewState("SortBy")
        End Get
        Set(ByVal value As String)
            ViewState("SortBy") = value
        End Set
    End Property
    Private Property SortDirection() As String
        Get
            Return ViewState("SortDIrection")
        End Get
        Set(ByVal value As String)
            ViewState("SortDIrection") = value
        End Set
    End Property
    Private Property PageIndex() As Integer
        Get
            Return ViewState("PageIndex")
        End Get
        Set(ByVal value As Integer)
            ViewState("PageIndex") = value
        End Set
    End Property
    Public Property PageSize() As Integer
        Get
            Return ViewState("PageSize")
        End Get
        Set(ByVal value As Integer)
            ViewState("PageSize") = value
        End Set
    End Property

    Public Property RecordCount() As Integer
        Get
            Return ViewState("RecordCount")
        End Get
        Set(ByVal value As Integer)
            ViewState("RecordCount") = value
        End Set
    End Property

    Public Property VisitStatus() As Integer
        Get
            Return ViewState("VisitStatus")
        End Get
        Set(ByVal value As Integer)
            ViewState("VisitStatus") = value
        End Set
    End Property


    Protected Sub Visits_security_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            Dim formID As String = "252"

            If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
                Response.Redirect("~/default/Logout.aspx", False)
            End If

            If SessionVariables.CultureInfo.Value = "en-US" Then
                Lang = 0
                PageHeader1.HeaderText = "Pending Visitor Request"
            Else
                Lang = 1
                PageHeader1.HeaderText = "شاشة الزوار المنتظرين"
            End If


            Try
                PageSize = ConfigurationManager.AppSettings.Get("GridViewPageSize")
            Catch ex As Exception
                PageSize = 10
            End Try

            SortBy = "Schedule_From_Date"
            SortDirection = "DESC"
            PageIndex = 1
            VisitStatus = -1
            LoadGrid()
        End If


    End Sub
    Public Sub LoadGrid()
        Dim obj As New VisitorService.VisitorServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As VisitorService.MessageResultOfVisitorPendingRequest = obj.Visitor_PendingRequestApproval(txtEmail.Text, txtName.Text, Lang)

        If MessageResult.Data IsNot Nothing AndAlso MessageResult.Data.Rows.Count > 0 Then
            gvVisitors.DataSource = MessageResult.Data
            gvVisitors.DataBind()
            PopulatePager(RecordCount)
        Else
            gvVisitors.DataSource = Nothing
            gvVisitors.DataBind()
        End If
    End Sub

    Public Sub PopulatePager(ByVal recordCount As Integer)
        rptPager.DataSource = New Helper().PopulatePager(recordCount, PageSize, PageIndex)
        rptPager.DataBind()
    End Sub

    Protected Sub Page_Changed(ByVal sender As Object, ByVal e As EventArgs)
        PageIndex = Integer.Parse(CType(sender, LinkButton).CommandArgument)
        LoadGrid()
    End Sub


    Protected Sub rptPager_ItemCreated(sender As Object, e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rptPager.ItemCreated
        If ((e.Item.ItemType = ListItemType.Item) OrElse (e.Item.ItemType = ListItemType.AlternatingItem)) Then
            Dim scriptMan As ScriptManager = ScriptManager.GetCurrent(Me)
            Dim btn As LinkButton = CType(e.Item.FindControl("lnkPage"), LinkButton)
            If (Not (btn) Is Nothing) Then
                AddHandler btn.Click, AddressOf Me.Page_Changed
                scriptMan.RegisterAsyncPostBackControl(btn)
            End If

        End If
    End Sub

    Private Sub gvVisitors_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvVisitors.RowCommand
        If e.CommandName = "Approved" Then
            Dim obj As New VisitorService.VisitorServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As VisitorService.MessageResultOfVisitorPendingRequest = obj.Visitor_ChangeStatusRequestApproval(e.CommandArgument, SessionVariables.LoginUser.ID, CtlCommon.VisitorApproveStatus, "", SessionVariables.LoginUser.fullName)
            If MessageReult.ErrorCode = 0 Then
                LoadGrid()
                Messages.ShowMessage(IIf(Lang = 0, Messages.SecurityVisitorApproveEn, Messages.SecurityVisitorApproveAr), Messages.success, Page)
            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.AppProcessErrorEn, Messages.AppProcessErrorAr), Messages.err, Page)
            End If
        ElseIf e.CommandName = "Rejected" Then
            Dim obj As New VisitorService.VisitorServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As VisitorService.MessageResultOfVisitorPendingRequest = obj.Visitor_ChangeStatusRequestApproval(e.CommandArgument, SessionVariables.LoginUser.ID, CtlCommon.VisitorRejectStatus, "", SessionVariables.LoginUser.fullName)
            If MessageReult.ErrorCode = 0 Then
                LoadGrid()
                Messages.ShowMessage(IIf(Lang = 0, Messages.SecurityVisitorRejectEn, Messages.SecurityVisitorRejectAr), Messages.success, Page)
            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.AppProcessErrorEn, Messages.AppProcessErrorAr), Messages.err, Page)
            End If
        End If
    End Sub
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadGrid()
    End Sub

    'Public Sub CheckIn()
    '    Try


    '        Else
    '            Dim MessageResult As DashboardService.MessageResultOfDashboard = New DashboardService.DashboardServiceSoapClient().VisitorCheckIn(v, SessionVariables.LoginUser.UsrID, IsVisitorCardUsed)
    '            If MessageResult.ErrorCode = 0 Then

    '                Dim AEOSAIntegration As Integer = System.Configuration.ConfigurationManager.AppSettings("AccessControlIntegration").ToString
    '                If AEOSAIntegration = 1 Then
    '                    Dim helper As New Helper()
    '                    helper.AccessControlIntegration(VisitorID, 1)
    '                End If

    '                Dim url As String = New SecureUrl("../Visits/CardPrint.aspx?VisitorID=" & v.VisitorID).ToString
    '                ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "PrintCard('" & url & "','" & IsVisitorCardPrint & "');", True)

    '                'Dim url As String = New SecureUrl("../Handler/VisitorCard.ashx?VisitorID=" & v.VisitorID).ToString
    '                'ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "PrintCard('" & url & "');", True)

    '            ElseIf MessageResult.ErrorCode = -2 Then
    '                Messages.ShowMessage(IIf(Lang = 0, Messages.VisitorDocExpiredEn, Messages.VisitorDocExpiredAr), Messages.err, Page)

    '            ElseIf MessageResult.ErrorCode = -3 Then
    '                Messages.ShowMessage(IIf(Lang = 0, Messages.ActionErrorEn, Messages.ActionErrorAr), Messages.info, Page)

    '            ElseIf MessageResult.ErrorCode = -4 Then
    '                Messages.ShowMessage(IIf(Lang = 0, Messages.CardAlreadyIsUsedEn, Messages.CardAlreadyIsUsedAr), Messages.info, Page)

    '            ElseIf MessageResult.ErrorCode = -5 Then
    '                Messages.ShowMessage(IIf(Lang = 0, Messages.AccessCardRequiredEn, Messages.AccessCardRequiredAr), Messages.info, Page)

    '            ElseIf MessageResult.ErrorCode = -6 Then
    '                Messages.ShowMessage(IIf(Lang = 0, Messages.WatchListExistEn, Messages.WatchListExistAr), Messages.info, Page)

    '            Else
    '                Messages.ShowMessage(IIf(Lang = 0, Messages.CheckInErrorEn, Messages.CheckInErrorAr), Messages.err, Page)
    '            End If
    '        End If
    '    Catch ex As Exception
    '        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
    '        Messages.ShowMessage(IIf(Lang = 0, Messages.CheckInErrorEn, Messages.CheckInErrorAr), Messages.err, Page)
    '    End Try

    'End Sub
End Class
