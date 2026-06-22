Imports System.Data
Imports SmartV.UTILITIES
Imports System.Reflection
Imports CipherSecurity

Partial Class Security_DefineUsers
    Inherits BilingualPage


    Public Property Lang As Integer
        Set(value As Integer)
            ViewState("Lang") = value
        End Set
        Get
            Return ViewState("Lang")
        End Get
    End Property

    Public Property Desc As String
        Set(value As String)
            ViewState("Desc") = value
        End Set
        Get
            Return ViewState("Desc")
        End Get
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


    Public Sub LoadUserType()
        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.GetAllUserType(Lang)
            ddlUserType.Items.Clear()
            ddlUserType.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlUserType.DataTextField = "UserType"
            ddlUserType.DataValueField = "ID"
            ddlUserType.DataSource = MessageResult.Data
            ddlUserType.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Public Sub LoadSections()
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpSections = obj.GetSectionsByCompanyGroupID(ddlCompanyGroup.SelectedValue, Lang)
            ddlSection.Items.Clear()
            ddlSection.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlSection.DataTextField = "SectionName"
            ddlSection.DataValueField = "SectionID"
            ddlSection.DataSource = MessageResult.Data
            ddlSection.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try


    End Sub

    Public Sub LoadDivisions()
        Try
            ddlDivision.Items.Clear()
            ddlDivision.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            If ddlSection.SelectedValue <> -1 Then
                Dim obj As New LookupService.LookupServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As LookupService.MessageResultOfLkpDivisions = obj.GetBySectionID(ddlSection.SelectedValue, 1)
                ddlDivision.DataTextField = Desc
                ddlDivision.DataValueField = "DivisionID"
                ddlDivision.DataSource = MessageResult.list
                ddlDivision.DataBind()
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Public Sub LoadGroups()
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfSYSGroups = obj.GetAllGroups(Lang, 1)
            ddlGroups.Items.Clear()
            ddlGroups.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlGroups.DataTextField = "GroupName"
            ddlGroups.DataValueField = "GroupID"
            ddlGroups.DataSource = MessageResult.Data
            ddlGroups.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            Dim formID As String = "218"

            If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
                Response.Redirect("~/default/Logout.aspx")
            End If
            If SessionVariables.CultureInfo.Value = "en-US" Then
                Lang = 0
                Desc = "DescEn"
                PageHeader1.HeaderText = "Define User"
            Else
                Lang = 1
                Desc = "DescAr"
                PageHeader1.HeaderText = "تعريف المستخدمين"
            End If


            LoadUserType()


            LoadCompanyGroup()
            FillBuilding()
            LoadSections()
            LoadDivisions()
            LoadGroups()
            imgDelete.Attributes.Add("onclick", "javascript:return confirmDelete('" & gvUsers.ClientID & "');")

            Try
                PageSize = ConfigurationManager.AppSettings.Get("GridViewPageSize")
            Catch ex As Exception
                PageSize = 10
            End Try

            SortBy = "User_FullName"
            SortDirection = "ASC"
            PageIndex = 1
            LoadUsers()

        End If

    End Sub
    Private Sub LoadUsers()
        If SessionVariables.LoginUser.Isadmin = 0 Then
            ddlCompanyGroup.SelectedValue = SessionVariables.LoginUser.CompanyGrpID
            ddlCompanyGroup.Enabled = False
        End If
        Dim s As New SysUsersService.SYSUsers
        s.UsrID = txtUserID.Text
        s.fullName = txtFullName.Text
        s.UserType = ddlUserType.SelectedValue
        s.GroupId = ddlGroups.SelectedValue
        s.Section = ddlSection.SelectedValue
        s.Division = ddlDivision.SelectedValue
        s.BuildingID = ddlbuilding.SelectedValue
        s.CompanyGrp = ddlCompanyGroup.SelectedValue
        s.UserEmail = txtEmail.Text
        If chkSearchActive.Checked Then
            s.Active = 1
        Else
            s.Active = 0
        End If

        If chkIsEvs.Checked Then
            s.IsEvs = 1
        Else
            s.IsEvs = 0
        End If

        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.UserSearch(Lang, s, PageIndex, PageSize, SortBy, SortDirection, RecordCount)

            gvUsers.DataSource = MessageResult.Data
            gvUsers.DataBind()

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

        PopulatePager(RecordCount)
    End Sub

    Private Sub SetArrowDirection()

        If gvUsers.Rows.Count > 0 Then
            Dim img As System.Web.UI.WebControls.Image = New System.Web.UI.WebControls.Image()
            If Not String.IsNullOrEmpty(SortBy) Then
                If SortDirection = "ASC" Then
                    img.ImageUrl = "~/Images/DesignImgs/Asc.png"
                Else
                    img.ImageUrl = "~/Images/DesignImgs/Desc.png"
                End If
                Select Case SortBy
                    Case "User_FullName"
                        gvUsers.HeaderRow.Cells(3).Controls.Add(New LiteralControl(" "))
                        gvUsers.HeaderRow.Cells(3).Controls.Add(img)
                    Case "GROUPNAME"
                        gvUsers.HeaderRow.Cells(4).Controls.Add(New LiteralControl(" "))
                        gvUsers.HeaderRow.Cells(4).Controls.Add(img)
                    Case "LoginName"
                        gvUsers.HeaderRow.Cells(5).Controls.Add(New LiteralControl(" "))
                        gvUsers.HeaderRow.Cells(5).Controls.Add(img)
                    Case "UserEmail"
                        gvUsers.HeaderRow.Cells(6).Controls.Add(New LiteralControl(" "))
                        gvUsers.HeaderRow.Cells(6).Controls.Add(img)
                    Case "UserTypeName"
                        gvUsers.HeaderRow.Cells(7).Controls.Add(New LiteralControl(" "))
                        gvUsers.HeaderRow.Cells(7).Controls.Add(img)
                    Case "UserStatus"
                        gvUsers.HeaderRow.Cells(8).Controls.Add(New LiteralControl(" "))
                        gvUsers.HeaderRow.Cells(8).Controls.Add(img)

                End Select
            End If
        End If

    End Sub

    Protected Sub imgClear_Click(sender As Object, e As EventArgs) Handles imgClear.Click
        txtUserID.Text = ""
        txtFullName.Text = ""
        ddlUserType.SelectedValue = -1
        ddlGroups.SelectedValue = -1
        ddlSection.SelectedValue = -1
        LoadCompanyGroup()
        FillBuilding()
        LoadSections()
        LoadDivisions()
        LoadUsers()

    End Sub


    Protected Sub gvUsers_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvUsers.DataBound
        SetArrowDirection()
    End Sub

    Protected Sub gvUsers_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvUsers.PageIndexChanging
        gvUsers.PageIndex = e.NewPageIndex
        LoadUsers()
    End Sub

    Protected Sub gvUsers_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvUsers.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim imgDelete As ImageButton = DirectCast(e.Row.FindControl("imgDelete"), ImageButton)
            imgDelete.OnClientClick = "return confirm(' " & GetResourceValue("DeleteConfirm") & "');"

            Dim UserStatus As Integer = DataBinder.Eval(e.Row.DataItem, "UserStatus")

            If Lang = 1 Then
                If UserStatus = 1 Then
                    CType(e.Row.FindControl("lblUserStatus"), Label).Text = "فعال"
                Else
                    CType(e.Row.FindControl("lblUserStatus"), Label).Text = "غير فعال"
                End If
            Else
                If UserStatus = 1 Then
                    CType(e.Row.FindControl("lblUserStatus"), Label).Text = "Active"
                Else
                    CType(e.Row.FindControl("lblUserStatus"), Label).Text = "Not Active"
                End If
            End If

        End If
    End Sub

    Protected Sub gvUsers_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvUsers.Sorting
        If SortDirection = "ASC" Then
            SortDirection = "DESC"
        Else
            SortDirection = "ASC"
        End If
        SortBy = e.SortExpression
        LoadUsers()
    End Sub

    Protected Sub ddlSection_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlSection.SelectedIndexChanged
        LoadDivisions()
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
            ddlCompanyGroup.SelectedValue = SessionVariables.LoginUser.CompanyGrpID
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    Private Sub FillBuilding()
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpBuildings = obj.GetBuildingsByCompanyGroupID(Lang, ddlCompanyGroup.SelectedValue)
            ddlbuilding.Items.Clear()
            ddlbuilding.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlbuilding.DataTextField = "BuildingName"
            ddlbuilding.DataValueField = "BuildingID"
            ddlbuilding.DataSource = MessageResult.Data
            ddlbuilding.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Protected Sub ddlCompanyGroup_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCompanyGroup.SelectedIndexChanged
        FillBuilding()
        LoadSections()
        LoadDivisions()
    End Sub

    Public Sub PopulatePager(ByVal recordCount As Integer)
        rptPager.DataSource = New Helper().PopulatePager(recordCount, PageSize, PageIndex)
        rptPager.DataBind()
    End Sub

    Private Sub rptPager_ItemCommand(source As Object, e As RepeaterCommandEventArgs) Handles rptPager.ItemCommand
        If e.CommandName = "Paging" Then
            PageIndex = Integer.Parse(e.CommandArgument)
            LoadUsers()
        End If
    End Sub

    Private Sub rptPager_ItemDataBound(sender As Object, e As RepeaterItemEventArgs) Handles rptPager.ItemDataBound
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim scriptMan As ScriptManager = ScriptManager.GetCurrent(Me)
            Dim btn As LinkButton = CType(e.Item.FindControl("lnkPage"), LinkButton)
            If btn IsNot Nothing Then
                '            {
                'btn.Click += LinkButton1_Click;
                scriptMan.RegisterAsyncPostBackControl(btn)

            End If
        End If
    End Sub

    Private Sub gvUsers_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvUsers.RowCommand
        If e.CommandName = "Upd" Then
            ' Fix: validate CommandArgument before using as AppNo
            Dim rawId As String = CStr(If(e.CommandArgument, ""))
            If String.IsNullOrEmpty(rawId) OrElse Not Regex.IsMatch(rawId, "^\d+$") Then
                Exit Sub
            End If
            Dim strLink As String = "~/Security/AddUsers.aspx?id=" & SafeEncode(rawId) & "&Type=U"
            Response.Redirect(New SecureUrl(strLink).ToString)

        ElseIf e.CommandName = "View" Then
            Dim rawId As String = CStr(If(e.CommandArgument, ""))
            If String.IsNullOrEmpty(rawId) OrElse Not Regex.IsMatch(rawId, "^\d+$") Then
                Exit Sub
            End If
            Dim strLink As String = "~/Security/AddUsers.aspx?id=" & SafeEncode(rawId) & "&Type=V"
            Response.Redirect(New SecureUrl(strLink).ToString)

        ElseIf e.CommandName = "Del" Then
            Dim rawId As String = CStr(If(e.CommandArgument, ""))
            If String.IsNullOrEmpty(rawId) OrElse Not Regex.IsMatch(rawId, "^\d+$") Then
                Exit Sub
            End If

            Dim dt As New DataTable("Table")
            dt.Columns.Add("ID", GetType(Integer))
            dt.Rows.Add(rawId)

            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.DeleteUsers(dt)

            If MessageResult.ErrorCode = 0 Then
                LoadUsers()
                Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteSuccessEn, Messages.DeleteSuccessAr), Messages.success, Page)

            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorAr), Messages.err, Page)

            End If
        End If
    End Sub
    ' Helper: null-safe URL encode — accepts Object to handle Nothing, Date, Integer etc.
    Private Function SafeEncode(value As Object) As String
        Return Server.UrlEncode(CStr(If(value, "")))
    End Function
    Private Sub imgSearch_Click(sender As Object, e As EventArgs) Handles imgSearch.Click
        SortBy = "User_FullName"
        SortDirection = "ASC"
        PageIndex = 1
        LoadUsers()
    End Sub

    Private Sub imgDelete_Click(sender As Object, e As EventArgs) Handles imgDelete.Click
        Dim dt As New DataTable("Table")
        dt.Columns.Add("ID", GetType(Integer))
        For Each row As GridViewRow In gvUsers.Rows
            Dim chkUser As CheckBox = CType(row.FindControl("chkUser"), CheckBox)
            If chkUser.Checked Then
                dt.Rows.Add(CType(row.FindControl("hfUserID"), HiddenField).Value)
            End If
        Next

        Dim obj As New SysUsersService.SysUsersServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.DeleteUsers(dt)

        If MessageResult.ErrorCode = 0 Then
            LoadUsers()
            Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteSuccessEn, Messages.DeleteSuccessAr), Messages.success, Page)

        Else
            Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorAr), Messages.err, Page)

        End If
    End Sub
End Class
