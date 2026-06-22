Imports SmartV.UTILITIES
Imports System.Data
Imports System.Reflection

Partial Class Visits_security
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

    'Private Sub LoadCompanyGroupByAssignedBuildings()
    '    Try
    '        Dim MessageResult As SysUsersService.MessageResultOfSYSGroups = New SysUsersService.SysUsersServiceSoapClient().CompanyGroup_GetByAssignedBuildings(SessionVariables.LoginUser.ID, SessionVariables.LoginUser.UserType, Lang)
    '        ddlCompanyGroup.Items.Clear()
    '        ddlCompanyGroup.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
    '        ddlCompanyGroup.DataTextField = "DescEn"
    '        ddlCompanyGroup.DataValueField = "CompanyGroupID"
    '        ddlCompanyGroup.DataSource = MessageResult.Data
    '        ddlCompanyGroup.DataBind()
    '    Catch ex As Exception
    '        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
    '    End Try

    'End Sub

    'Private Sub LoadCompanyGroupAll()
    '    Try
    '        Dim MessageResult As SysUsersService.MessageResultOfSYSGroups = New SysUsersService.SysUsersServiceSoapClient().CompanyGroup_GetAll(Lang)
    '        ddlCompanyGroup.Items.Clear()
    '        ddlCompanyGroup.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
    '        ddlCompanyGroup.DataTextField = "CompanyGroupName"
    '        ddlCompanyGroup.DataValueField = "CompanyGroupID"
    '        ddlCompanyGroup.DataSource = MessageResult.Data
    '        ddlCompanyGroup.DataBind()
    '    Catch ex As Exception
    '        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
    '    End Try

    'End Sub

    'Public Sub LoadBuildingsByAssignedBuilding()
    '    Try

    '        ddlBuildings.Items.Clear()
    '        ddlBuildings.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
    '        If ddlCompanyGroup.SelectedValue > 0 Then
    '            Dim MessageResult As LookupService.MessageResultOfLkpBuildings = New LookupService.LookupServiceSoapClient().GetBuildingsByAssignedBuilding(SessionVariables.LoginUser.ID, SessionVariables.LoginUser.UserType, ddlCompanyGroup.SelectedValue, Lang)
    '            ddlBuildings.DataTextField = "BuildingName"
    '            ddlBuildings.DataValueField = "BuildingID"
    '            ddlBuildings.DataSource = MessageResult.Data
    '            ddlBuildings.DataBind()
    '        End If
    '    Catch ex As Exception
    '        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
    '    End Try

    'End Sub

    'Public Sub LoadBuildingsByAdnocGroup()
    '    Try

    '        ddlBuildings.Items.Clear()
    '        ddlBuildings.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
    '        If ddlCompanyGroup.SelectedValue > 0 Then
    '            Dim MessageResult As LookupService.MessageResultOfLkpBuildings = New LookupService.LookupServiceSoapClient().GetBuildingsByCompanyGroupID(Lang, ddlCompanyGroup.SelectedValue)
    '            ddlBuildings.DataTextField = "BuildingName"
    '            ddlBuildings.DataValueField = "BuildingID"
    '            ddlBuildings.DataSource = MessageResult.Data
    '            ddlBuildings.DataBind()
    '        End If
    '    Catch ex As Exception
    '        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
    '    End Try

    'End Sub

    Protected Sub Visits_security_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            Dim formID As String = "252"

            If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
                Response.Redirect("~/default/Logout.aspx", False)
            End If

            If SessionVariables.CultureInfo.Value = "en-US" Then
                Lang = 0
                PageHeader1.HeaderText = "Security View Data"
            Else
                Lang = 1
                PageHeader1.HeaderText = "شاشة الأمن"
            End If


            Try
                PageSize = ConfigurationManager.AppSettings.Get("GridViewPageSize")
            Catch ex As Exception
                PageSize = 10
            End Try

            'If SessionVariables.LoginUser.Isadmin = 0 Then
            '    LoadCompanyGroupByAssignedBuildings()
            '    LoadBuildingsByAssignedBuilding()
            'Else
            '    LoadCompanyGroupAll()
            '    LoadBuildingsByAdnocGroup()
            'End If

            SortBy = "Schedule_From_Date"
            SortDirection = "DESC"
            PageIndex = 1
            VisitStatus = -1
            LoadGrid()
        End If


    End Sub
    Public Sub LoadGrid()
        Dim obj As New DashboardService.DashboardServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As DashboardService.MessageResultOfDashboard = obj.SecurityDashboard("", 0, "", VisitStatus, "", "", SessionVariables.LoginUser.CompanyGrpID, SessionVariables.LoginUser.ID, Lang, PageIndex, PageSize, SortBy, SortDirection, 0, "", SessionVariables.LoginUser.BuildingID)

        'If MessageResult.Data IsNot Nothing AndAlso MessageResult.Data.Rows.Count > 0 Then

        gvDashBoard.DataSource = MessageResult.Data
        gvDashBoard.DataBind()

        PopulatePager(RecordCount)
        LoadInfo()
        'End If
    End Sub

    Protected Sub lnkExpected_Click(sender As Object, e As System.EventArgs) Handles lnkExpected.Click
        VisitStatus = 0
        PageIndex = 1
        LoadGrid()
        hdStatus.Value = 0
    End Sub

    Protected Sub lnkCheckIn_Click(sender As Object, e As System.EventArgs) Handles lnkCheckIn.Click
        VisitStatus = 1
        PageIndex = 1
        LoadGrid()
        hdStatus.Value = 1
    End Sub

    Protected Sub lnkCheckOut_Click(sender As Object, e As System.EventArgs) Handles lnkCheckOut.Click
        VisitStatus = 2
        PageIndex = 1
        LoadGrid()
        hdStatus.Value = 2
    End Sub

    Protected Sub lnkTotal_Click(sender As Object, e As System.EventArgs) Handles lnkTotal.Click
        VisitStatus = -1
        PageIndex = 1
        LoadGrid()
        hdStatus.Value = -1
    End Sub
    Protected Sub LoadInfo()
        lnkExpected.Text = 0
        lnkTotal.Text = 0
        lnkCheckIn.Text = 0
        lnkCheckOut.Text = 0

        'Dim MessageReult As SysUsersService.MessageResultOfSYSUsers = New SysUsersService.SysUsersServiceSoapClient().GetVisitSummary(SessionVariables.LoginUser.ID)
        'Dim Data As DataTable = MessageReult.Data
        Try

            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As SysUsersService.MessageResultOfSYSUsers = obj.GetVisitSummaryWLocation(SessionVariables.LoginUser.ID, SessionVariables.LoginUser.BuildingID)
            Dim Data As DataTable = MessageReult.Data
            If Data IsNot Nothing AndAlso Data.Rows.Count > 0 Then
                lnkExpected.Text = Data.Rows(0)("Expected")
                lnkCheckIn.Text = Data.Rows(0)("CheckedIn")
                lnkCheckOut.Text = Data.Rows(0)("CheckedOut")
            End If
            lnkTotal.Text = Convert.ToInt32(lnkExpected.Text) + Convert.ToInt32(lnkCheckIn.Text) + Convert.ToInt32(lnkCheckOut.Text)
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

        'Try
        '    Dim MessageReult As SysUsersService.MessageResultOfSYSUsers = New SysUsersService.SysUsersServiceSoapClient().VipVisitSummary(SessionVariables.LoginUser.ID, SessionVariables.LoginUser.BuildingID)
        '    Dim Data As DataTable = MessageReult.Data
        '    If Data IsNot Nothing AndAlso Data.Rows.Count > 0 Then
        '        lblVipTotal.Text = Data.Rows(0)("VipTotal")
        '    End If
        '    lblsum.Text = Convert.ToInt32(lblsum.Text) + Convert.ToInt32(lblVipTotal.Text)
        'Catch ex As Exception
        '    CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        'End Try




    End Sub
    Protected Sub gvDashBoard_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvDashBoard.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Try

                Dim Status As Integer = DataBinder.Eval(e.Row.DataItem, "Status").ToString
                Dim VisitDate As DateTime = DataBinder.Eval(e.Row.DataItem, "ScheduleFromDate").ToString
                If Status = 0 Then
                    e.Row.BackColor = GetColor("#ffbfd5")

                ElseIf Status = 1 Then
                    e.Row.BackColor = GetColor("#ffb8b8")

                ElseIf Status = 2 Then
                    e.Row.BackColor = GetColor("#bad4f7")
                End If

                If IsDBNull(DataBinder.Eval(e.Row.DataItem, "Photo")) Then
                    CType(e.Row.FindControl("imgVisitor"), Image).ImageUrl = "../Assets/img/profileImg.jpg"
                Else
                    CType(e.Row.FindControl("imgVisitor"), Image).ImageUrl = "data:image/jpeg;base64," & Convert.ToBase64String(DataBinder.Eval(e.Row.DataItem, "Photo"))
                End If
            Catch ex As Exception
                CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            End Try

        End If
    End Sub
    Public Function GetColor(Hex As String) As Drawing.Color
        Return Drawing.ColorTranslator.FromHtml(Hex)
    End Function
    Private Sub PopulatePager(ByVal recordCount As Integer)
        rptPager.DataSource = New Helper().PopulatePager(recordCount, PageSize, PageIndex)
        rptPager.DataBind()
    End Sub

    Protected Sub Page_Changed(ByVal sender As Object, ByVal e As EventArgs)
        PageIndex = Integer.Parse(CType(sender, LinkButton).CommandArgument)
        LoadGrid()
    End Sub


    Protected Sub rptPager_ItemCreated(sender As Object, e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rptPager.ItemCreated
        If ((e.Item.ItemType = ListItemType.Item) _
            OrElse (e.Item.ItemType = ListItemType.AlternatingItem)) Then
            Dim scriptMan As ScriptManager = ScriptManager.GetCurrent(Me)
            Dim btn As LinkButton = CType(e.Item.FindControl("lnkPage"), LinkButton)
            If (Not (btn) Is Nothing) Then
                AddHandler btn.Click, AddressOf Me.Page_Changed
                scriptMan.RegisterAsyncPostBackControl(btn)
            End If

        End If
    End Sub

    'Private Sub ddlCompanyGroup_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCompanyGroup.SelectedIndexChanged
    '    If SessionVariables.LoginUser.Isadmin = 0 Then
    '        LoadBuildingsByAssignedBuilding()
    '    Else
    '        LoadBuildingsByAdnocGroup()
    '    End If
    'End Sub

    'Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
    '    LoadGrid()
    'End Sub
End Class
