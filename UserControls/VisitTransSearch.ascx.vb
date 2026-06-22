Imports CipherSecurity
Imports SmartV.UTILITIES
Imports System.Data
Imports System.Reflection

Partial Class VisitTransSearch
    Inherits System.Web.UI.UserControl
    Private Property Data() As DataTable
        Get
            Return ViewState("dt")
        End Get
        Set(ByVal value As DataTable)
            ViewState("dt") = value
        End Set
    End Property
    Private Property SortExep() As String
        Get
            Return ViewState("sortExp")
        End Get
        Set(ByVal value As String)
            ViewState("sortExp") = value
        End Set
    End Property
    Private Property SortExepression() As String
        Get
            Return ViewState("sortExepression")
        End Get
        Set(ByVal value As String)
            ViewState("sortExepression") = value
        End Set
    End Property

    Property Lang() As Integer
        Get
            Return ViewState("Lang")
        End Get
        Set(ByVal value As Integer)
            ViewState("Lang") = value
        End Set
    End Property

    Private Property Desc() As String
        Get
            Return ViewState("Desc")
        End Get
        Set(ByVal value As String)
            ViewState("Desc") = value
        End Set
    End Property

    Private Property SortDir() As String
        Get
            Return ViewState("SortDirection")
        End Get
        Set(ByVal value As String)
            ViewState("SortDirection") = value
        End Set
    End Property

    Private Property VisitList() As DataTable
        Get
            Return ViewState("VisitList")
        End Get
        Set(ByVal value As DataTable)
            ViewState("VisitList") = value
        End Set
    End Property
    Private Sub LoadCompanyGroupByAssignedBuildings()
        Try

            Dim obj As New SysUsersService.SysUsersServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSGroups = obj.CompanyGroup_GetByAssignedBuildings(SessionVariables.LoginUser.ID, SessionVariables.LoginUser.UserType, Lang)
            ddlCompanyGroup.Items.Clear()
            ddlCompanyGroup.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlCompanyGroup.DataTextField = "CompanyGroupName"
            ddlCompanyGroup.DataValueField = "CompanyGroupID"
            ddlCompanyGroup.DataSource = MessageResult.Data
            ddlCompanyGroup.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub LoadCompanyGroup()
        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSGroups = obj.CompanyGroup_GetAll(Lang)
            ddlCompanyGroup.Items.Clear()
            ddlCompanyGroup.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlCompanyGroup.DataTextField = "CompanyGroupName"
            ddlCompanyGroup.DataValueField = "CompanyGroupID"
            ddlCompanyGroup.DataSource = MessageResult.Data
            ddlCompanyGroup.DataBind()

            If SessionVariables.LoginUser.Isadmin <> 1 And SessionVariables.LoginUser.UserType <> 4 Then
                ddlCompanyGroup.SelectedValue = SessionVariables.LoginUser.CompanyGrpID
                ddlCompanyGroup.Enabled = False
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    Public Sub LoadBuildingsByAssignedBuilding()
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            ddlBuildings.Items.Clear()
            ddlBuildings.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            If ddlCompanyGroup.SelectedValue > 0 Then
                Dim MessageResult As LookupService.MessageResultOfLkpBuildings = obj.GetBuildingsByAssignedBuilding(SessionVariables.LoginUser.ID, SessionVariables.LoginUser.UserType, ddlCompanyGroup.SelectedValue, Lang)
                ddlBuildings.DataTextField = "BuildingName"
                ddlBuildings.DataValueField = "BuildingID"
                ddlBuildings.DataSource = MessageResult.Data
                ddlBuildings.DataBind()
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Public Sub LoadBuildings()
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            ddlBuildings.Items.Clear()
            ddlBuildings.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            If ddlCompanyGroup.SelectedValue > 0 Then
                Dim MessageResult As LookupService.MessageResultOfLkpBuildings = obj.GetBuildingsByCompanyGroupID(0, ddlCompanyGroup.SelectedValue)
                ddlBuildings.DataTextField = "BuildingName"
                ddlBuildings.DataValueField = "BuildingID"
                ddlBuildings.DataSource = MessageResult.Data
                ddlBuildings.DataBind()
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    Public Sub LoadSections()
        Try

            ddlSection.Items.Clear()
            ddlSection.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            If ddlCompanyGroup.SelectedValue > 0 Then

                Dim obj As New LookupService.LookupServiceSoapClient()
                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As LookupService.MessageResultOfLkpSections = obj.GetSectionsByCompanyGroupID(ddlCompanyGroup.SelectedValue, Lang)
                ddlSection.DataTextField = "SectionName"
                ddlSection.DataValueField = "SectionID"
                ddlSection.DataSource = MessageResult.Data
                ddlSection.DataBind()

                If SessionVariables.LoginUser.Isadmin <> 1 And SessionVariables.LoginUser.UserType <> 4 Then
                    ddlSection.SelectedValue = SessionVariables.LoginUser.Section
                    ddlSection.Enabled = False
                End If
            End If

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Public Sub LoadDepartments()
        Try
            ddlDepartment.Items.Clear()
            ddlDepartment.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            If ddlSection.SelectedValue > 0 Then

                Dim obj As New LookupService.LookupServiceSoapClient()
                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As LookupService.MessageResultOfLkpDivisions = obj.GetBySectionID(ddlSection.SelectedValue, 1)
                ddlDepartment.DataTextField = Desc
                ddlDepartment.DataValueField = "DivisionID"
                ddlDepartment.DataSource = MessageResult.list
                ddlDepartment.DataBind()

                If SessionVariables.LoginUser.Isadmin <> 1 And SessionVariables.LoginUser.UserType <> 4 Then
                    ddlDepartment.SelectedValue = SessionVariables.LoginUser.Division
                    ddlDepartment.Enabled = False
                End If
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    'Public Sub LoadHostByDivision()
    '    Try
    '        ddlHost.Items.Clear()
    '        ddlHost.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
    '        If ddlDepartment.SelectedIndex <> 0 Then
    '            Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = New SysUsersService.SysUsersServiceSoapClient().GetHostsByADNOCGrp(SessionVariables.LoginUser.ADNOCGrpID, ddlDepartment.SelectedValue, 1)
    '            ddlHost.DataTextField = "User_FullName"
    '            ddlHost.DataValueField = "ID"
    '            ddlHost.DataSource = MessageResult.Data
    '            ddlHost.DataBind()
    '            ddlHost.SelectedValue = SessionVariables.LoginUser.ID
    '            If SessionVariables.LoginUser.Isadmin <> 1 Then
    '                ddlHost.Enabled = False
    '            End If
    '        End If

    '    Catch ex As Exception
    '        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
    '    End Try
    'End Sub

    Public Sub GetMapStatus()
        ddlStatus.Items.Clear()
        ddlStatus.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
        ddlStatus.DataTextField = Desc
        ddlStatus.DataValueField = "MapStatusID"

        Dim obj As New VisitService.VisitServiceSoapClient()
        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As VisitService.MessageResultOfLkpVisitStatusMap = obj.GetMapStatus()
        ddlStatus.DataSource = MessageResult.list
        ddlStatus.DataBind()

    End Sub



    Public Function UrlEncrypt(url As String) As String
        Return New SecureUrl(url).ToString
    End Function


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            If SessionVariables.CultureInfo.Value = "en-US" Then
                Lang = 0
                Desc = "DescEn"
                PageHeader1.HeaderText = "View visit transactions"
            Else
                Lang = 1
                Desc = "DescAr"
                PageHeader1.HeaderText = "حركات طلب الزيارة"

            End If
            txtFromDate.DbSelectedDate = DateTime.Now
            txtTodate.DbSelectedDate = DateTime.Now
            If SessionVariables.LoginUser.Isadmin = 1 Then
                LoadCompanyGroup()
                LoadBuildings()
            Else
                LoadCompanyGroupByAssignedBuildings()
                ddlCompanyGroup.SelectedValue = SessionVariables.LoginUser.CompanyGrpID
                ddlCompanyGroup.Enabled = False

                LoadBuildingsByAssignedBuilding()
            End If


            LoadSections()
            LoadDepartments()
            'LoadHostByDivision()
            GetMapStatus()
            SetRequest()
            gvSearchBind()
        End If
    End Sub

    Public Sub gvSearchBind()
        Dim v As New VisitorService.VisitorsMaster
        v.VisitYear = 0
        v.CompanyGroupID = ddlCompanyGroup.SelectedValue
        v.SectionID = ddlSection.SelectedValue
        v.DivisionID = ddlDepartment.SelectedValue
        v.MapStatusID = ddlStatus.SelectedValue
        v.AppNo = txtAppNo.Text
        v.BuildingID = ddlBuildings.SelectedValue
        v.QRID = txtQR.Text
        If String.IsNullOrEmpty(txtVisitNo.Text) Then
            v.VisitNo = 0
        Else
            v.VisitNo = txtVisitNo.Text
        End If
        v.Schedule_FromDate = txtFromDate.DbSelectedDate 'IIf(txtFromDate.DbSelectedDate Is Nothing, "01/01/1900", txtFromDate.DbSelectedDate)
        v.Schedule_To_Date = txtTodate.DbSelectedDate 'IIf(txtTodate.DbSelectedDate Is Nothing, "01/01/1900", txtTodate.DbSelectedDate)
        v.HostUserID = IIf(String.IsNullOrEmpty(hfHostID.Value), -1, hfHostID.Value)
        If txtVisitTime.Text <> "" Then
            v.Appt_ArrivalDateTime = txtVisitTime.Text
        Else
            v.Appt_ArrivalDateTime = Nothing
        End If
        If txtLeaveTime.Text <> "" Then
            v.Appt_DepartureDateTime = txtLeaveTime.Text
        Else
            v.Appt_DepartureDateTime = Nothing
        End If

        Dim obj As New VisitorService.VisitorServiceSoapClient()
        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As VisitorService.MessageResultOfVisitorsMaster = obj.Visit_TransactionAll(v, Lang)
        Data = MessageResult.Data
        gvVisit.DataSource = Data
        gvVisit.DataBind()

    End Sub

    Protected Sub imgSearch_Click(sender As Object, e As System.EventArgs) Handles imgSearch.Click
        ' ddlCompanyGroup.SelectedValue = SessionVariables.LoginUser.ADNOCGrpID
        ' LoadSections()
        'LoadDepartments()
        ' ddlStatus.SelectedValue = -1
        ' txtAppNo.Text = ""
        ' txtVisitNo.Text = ""
        ' txtFromDate.DbSelectedDate = DateTime.Now
        ' txtTodate.DbSelectedDate = DateTime.Now
        gvSearchBind()
    End Sub
    Protected Sub gvVisit_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvVisit.PageIndexChanging
        gvVisit.PageIndex = e.NewPageIndex
        gvSearchBind()
    End Sub

    Protected Sub ddlSection_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlSection.SelectedIndexChanged
        LoadDepartments()
        txtHost.Text = ""
        hfHostID.Value = ""
        'LoadHostByDivision()
    End Sub

    Protected Sub ddlCompanyGroup_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlCompanyGroup.SelectedIndexChanged
        If SessionVariables.LoginUser.Isadmin = 1 Then
            LoadBuildings()
        Else
            LoadBuildingsByAssignedBuilding()
        End If
        LoadSections()
        LoadDepartments()
        txtHost.Text = ""
        hfHostID.Value = ""
        'LoadHostByDivision()
    End Sub

    Protected Sub ddlDepartment_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlDepartment.SelectedIndexChanged
        'LoadHostByDivision()
        txtHost.Text = ""
        hfHostID.Value = ""
    End Sub
    Protected Sub gvVisit_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvVisit.Sorting
        If SortDir = "ASC" Then
            SortDir = "DESC"
        Else
            SortDir = "ASC"
        End If
        SortExepression = e.SortExpression & Space(1) & SortDir
        Dim dv As New DataView((ViewState("dt")))
        dv.Sort = SortExepression
        ViewState("SortExp") = e.SortExpression
        SortExep = ViewState("SortExp")
        gvVisit.DataSource = dv
        gvVisit.DataBind()
    End Sub
    Protected Sub gvVisit_DataBound(sender As Object, e As System.EventArgs) Handles gvVisit.DataBound
        SetArrowDirection()
    End Sub
    Private Sub SetArrowDirection()
        Dim img As System.Web.UI.WebControls.Image = New System.Web.UI.WebControls.Image()
        If Not SortDir = Nothing AndAlso Not SortDir = String.Empty Then
            If SortDir = "ASC" Then
                img.ImageUrl = "~/Images/DesignImgs/Asc.png"
            Else
                img.ImageUrl = "~/Images/DesignImgs/Desc.png"
            End If
            Select Case SortExep
                Case "AppNo"
                    gvVisit.HeaderRow.Cells(1).Controls.Add(New LiteralControl(" "))
                    gvVisit.HeaderRow.Cells(1).Controls.Add(img)
                Case "SysDateTime"
                    gvVisit.HeaderRow.Cells(2).Controls.Add(New LiteralControl(" "))
                    gvVisit.HeaderRow.Cells(2).Controls.Add(img)
                Case "StatusDesc"
                    gvVisit.HeaderRow.Cells(3).Controls.Add(New LiteralControl(" "))
                    gvVisit.HeaderRow.Cells(3).Controls.Add(img)
                Case "Schedule_From_Date"
                    gvVisit.HeaderRow.Cells(4).Controls.Add(New LiteralControl(" "))
                    gvVisit.HeaderRow.Cells(4).Controls.Add(img)
                Case "SectionDesc"
                    gvVisit.HeaderRow.Cells(5).Controls.Add(New LiteralControl(" "))
                    gvVisit.HeaderRow.Cells(5).Controls.Add(img)
                Case "DivisionDesc"
                    gvVisit.HeaderRow.Cells(6).Controls.Add(New LiteralControl(" "))
                    gvVisit.HeaderRow.Cells(6).Controls.Add(img)
                Case "Host_UserName"
                    gvVisit.HeaderRow.Cells(7).Controls.Add(New LiteralControl(" "))
                    gvVisit.HeaderRow.Cells(7).Controls.Add(img)
            End Select
        End If
    End Sub

    Private Sub btnHost_Click(sender As Object, e As EventArgs) Handles btnHost.Click
        Try


            If Not String.IsNullOrEmpty(hfHostID.Value) Then

                Dim obj As New SysUsersService.SysUsersServiceSoapClient()
                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.GetActiveWID(hfHostID.Value)
                Dim data As DataTable = MessageResult.Data

                If data IsNot Nothing AndAlso data.Rows.Count > 0 Then

                    If Not String.IsNullOrEmpty(data.Rows(0)("Company_GroupID").ToString) Then
                        ddlCompanyGroup.SelectedValue = data.Rows(0)("Company_GroupID").ToString
                    End If

                    If SessionVariables.LoginUser.Isadmin = 1 Then
                        LoadBuildings()
                    Else
                        LoadBuildingsByAssignedBuilding()
                    End If
                    If Not String.IsNullOrEmpty(data.Rows(0)("Def_BuildingID").ToString) Then
                        ddlBuildings.SelectedValue = data.Rows(0)("Def_BuildingID").ToString
                    End If

                    LoadSections()
                    If Not String.IsNullOrEmpty(data.Rows(0)("SectionID").ToString) Then
                        ddlSection.SelectedValue = data.Rows(0)("SectionID").ToString
                    End If

                    LoadDepartments()
                    If Not String.IsNullOrEmpty(data.Rows(0)("DivisionID").ToString) Then
                        ddlDepartment.SelectedValue = data.Rows(0)("DivisionID").ToString
                    End If

                End If

            End If

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Private Sub gvVisit_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvVisit.RowCommand
        If e.CommandName = "View" Then

            ' Fix: validate CommandArgument before using as AppNo
            Dim rawAppNo As String = CStr(If(e.CommandArgument, ""))
            If String.IsNullOrEmpty(rawAppNo) OrElse Not Regex.IsMatch(rawAppNo, "^[A-Za-z]?\d+$") Then
                Exit Sub
            End If

            Dim row As GridViewRow = CType(CType(e.CommandSource, ImageButton).NamingContainer, GridViewRow)
            Dim VisitType As Integer = CType(row.FindControl("hfVisitType"), HiddenField).Value

            If VisitType = 1 Then
                ' Fix: SafeEncode all params in VIP redirect
                Dim RedirectUrl As String = "../Vip/VisitRequest.aspx?Mode=V" &
                "&AppNo=" & SafeEncode(rawAppNo) &
                "&Redirect=VipVisitsFollowup" &
                "&HostID=-1" &
                "&VisitStatusID=" & SafeEncode(ddlStatus.SelectedValue) &
                "&RequestNo=" & SafeEncode(txtAppNo.Text) &
                "&FromDate=" & SafeEncode(txtFromDate.SelectedDate) &
                "&ToDate=" & SafeEncode(txtTodate.SelectedDate) &
                "&FromTime=" & SafeEncode(txtVisitTime.Text) &
                "&ToTime=" & SafeEncode(txtLeaveTime.Text)
                Response.Redirect(New SecureUrl(RedirectUrl).ToString)
            Else
                ' Fix: SafeEncode all params in Visit redirect
                Dim RedirectUrl As String = "../Visits/VisitRequest.aspx?AppNo=" & SafeEncode(rawAppNo) &
                "&Redirect=VisitTransaction" &
                "&AdnocGroupID=" & SafeEncode(ddlCompanyGroup.SelectedValue) &
                "&FunctionID=" & SafeEncode(ddlSection.SelectedValue) &
                "&DivisionID=" & SafeEncode(ddlDepartment.SelectedValue) &
                "&HostID=" & SafeEncode(hfHostID.Value) &
                "&VisitStatusID=" & SafeEncode(ddlStatus.SelectedValue) &
                "&RequestNo=" & SafeEncode(txtAppNo.Text) &
                "&VisitNo=" & SafeEncode(txtVisitNo.Text) &
                "&FromDate=" & SafeEncode(txtFromDate.SelectedDate) &
                "&ToDate=" & SafeEncode(txtTodate.SelectedDate) &
                "&FromTime=" & SafeEncode(txtVisitTime.Text) &
                "&ToTime=" & SafeEncode(txtLeaveTime.Text) &
                "&VisitType=" & SafeEncode(VisitType) &
                "&Type=V"
                Response.Redirect(New SecureUrl(RedirectUrl).ToString)
            End If
        End If
    End Sub

    ' Helper: null-safe URL encode — accepts Object to handle Nothing, Date, Integer etc.
    Private Function SafeEncode(value As Object) As String
        Return Server.UrlEncode(CStr(If(value, "")))
    End Function

    Public Sub SetRequest()
        Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)

        If Not String.IsNullOrEmpty(securl("RequestNo")) Then
            txtAppNo.Text = securl("RequestNo")
        End If

        If Not String.IsNullOrEmpty(securl("AdnocGroupID")) Then
            ddlCompanyGroup.SelectedValue = securl("AdnocGroupID")
        End If

        If Not String.IsNullOrEmpty(securl("FunctionID")) Then
            ddlSection.SelectedValue = securl("FunctionID")
        End If

        If Not String.IsNullOrEmpty(securl("DivisionID")) Then
            ddlDepartment.SelectedValue = securl("DivisionID")
        End If

        If Not String.IsNullOrEmpty(securl("HostID")) Then
            hfHostID.Value = securl("HostID")
        End If

        If Not String.IsNullOrEmpty(securl("VisitStatusID")) Then
            ddlStatus.SelectedValue = securl("VisitStatusID")
        End If

        If Not String.IsNullOrEmpty(securl("VisitNo")) Then
            txtVisitNo.Text = securl("VisitNo")
        End If

        If Not String.IsNullOrEmpty(securl("VisitNo")) Then
            txtVisitNo.Text = securl("VisitNo")
        End If

        If Not String.IsNullOrEmpty(securl("FromDate")) Then
            txtFromDate.DbSelectedDate = securl("FromDate")
        End If

        If Not String.IsNullOrEmpty(securl("ToDate")) Then
            txtTodate.DbSelectedDate = securl("ToDate")
        End If

        If Not String.IsNullOrEmpty(securl("FromTime")) Then
            txtVisitTime.Text = securl("FromTime")
        End If

        If Not String.IsNullOrEmpty(securl("ToTime")) Then
            txtLeaveTime.Text = securl("ToTime")
        End If
    End Sub
End Class
