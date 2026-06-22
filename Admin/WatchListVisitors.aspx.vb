
Imports System.Data
Imports System.Reflection
Imports CipherSecurity
Imports SmartV.UTILITIES

Partial Class Admin_WatchListVisitors
    Inherits BilingualPage


    Public Sub LoadNationality()
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As LookupService.MessageResultOfLkpNationality = obj.GetAllNationalities(Lang, 1)
            ddlNationality.Items.Clear()
            ddlNationality.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlNationality.DataTextField = If(SessionVariables.CultureInfo.Value = "en-US", "DescEn", "DescAr")
            ddlNationality.DataValueField = "NationalityID"
            ddlNationality.DataSource = MessageReult.list
            ddlNationality.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    Private Sub LoadCompanyGroup()
        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSGroups = obj.CompanyGroup_GetByAssignedBuildings(SessionVariables.LoginUser.ID, SessionVariables.LoginUser.UserType, Lang)
            ddlGroup.Items.Clear()

            If SessionVariables.LoginUser.IsWatchListGlobal = 1 Then
                ddlGroup.Items.Insert(0, New ListItem("Global", "0"))
            Else
                ddlGroup.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            End If


            ddlGroup.DataTextField = "DescEn"
            ddlGroup.DataValueField = "CompanyGroupID"
            ddlGroup.DataSource = MessageResult.Data
            ddlGroup.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    'Public Sub LoadBuildings()
    '    Try

    '        ddlBuildings.Items.Clear()
    '        If ddlGroup.SelectedValue > 0 Then
    '            Dim MessageResult As LookupService.MessageResultOfLkpBuildings = New LookupService.LookupServiceSoapClient().GetBuildingsByAssignedBuilding(SessionVariables.LoginUser.ID, SessionVariables.LoginUser.UserType, ddlGroup.SelectedValue)
    '            ddlBuildings.DataTextField = "DescEn"
    '            ddlBuildings.DataValueField = "BuildingID"
    '            ddlBuildings.DataSource = MessageResult.Data
    '            ddlBuildings.DataBind()
    '        End If
    '    Catch ex As Exception
    '        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
    '    End Try

    'End Sub
    'Private Sub LoadIsActive()
    '    Try

    '        ddlIsActive.Items.Clear()
    '        ddlIsActive.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
    '        ddlIsActive.Items.Insert(1, New ListItem(IIf(Lang = 0, "Yes", "نعم"), "1"))
    '        ddlIsActive.Items.Insert(2, New ListItem(IIf(Lang = 0, "No", "لا"), "0"))


    '    Catch ex As Exception
    '        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
    '    End Try
    'End Sub
    'Private Sub LoadIsPermanent()
    '    Try

    '        ddlIsPermanent.Items.Clear()
    '        ddlIsPermanent.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
    '        ddlIsPermanent.Items.Insert(1, New ListItem(IIf(Lang = 0, "Yes", "نعم"), "1"))
    '        ddlIsPermanent.Items.Insert(2, New ListItem(IIf(Lang = 0, "No", "لا"), "0"))


    '    Catch ex As Exception
    '        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
    '    End Try
    'End Sub


    Property Lang() As Integer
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
    Private Property BlackListBuildings() As DataTable
        Get
            Return ViewState("BlackListBuildings")
        End Get
        Set(ByVal value As DataTable)
            ViewState("BlackListBuildings") = value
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
    Public Property PageSize() As Integer
        Get
            Return ViewState("PageSize")
        End Get
        Set(ByVal value As Integer)
            ViewState("PageSize") = value
        End Set
    End Property

    Private Sub Admin_WatchListVisitors_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim formID As String = "229"

            If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
                Response.Redirect("~/default/Logout.aspx")
            End If

            Try
                PageSize = ConfigurationManager.AppSettings.Get("GridViewPageSize")
            Catch ex As Exception
                PageSize = 10
            End Try

            If SessionVariables.CultureInfo.Value = "en-US" Then
                PageHeader1.HeaderText = "Watch List Visitors"
                Lang = 0
            Else
                PageHeader1.HeaderText = "القائمة السوداء للزائرين"
                Lang = 1
            End If
            btnDeleteMulti.Attributes.Add("onclick", "javascript:return confirmDelete('" & gvBlackList.ClientID & "');")

            LoadCompanyGroup()
            'LoadBuildings()
            'LoadIsActive()
            'LoadIsPermanent()
            LoadNationality()

            SortBy = "VisitorName"
            SortDirection = "ASC"
            PageIndex = 1

            LoadBlackList()
        End If
    End Sub

    'Private Sub ddlGroup_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlGroup.SelectedIndexChanged
    '    LoadBuildings()
    'End Sub

    Public Sub LoadBlackList()

        Dim dtGroup As New DataTable("IDs")
        dtGroup.Columns.Add("ID", GetType(Integer))
        If ddlGroup.SelectedValue = -1 Then
            For Each item As ListItem In ddlGroup.Items
                If item.Value <> -1 Then
                    dtGroup.Rows.Add(item.Value)
                End If
            Next
        Else
            dtGroup.Rows.Add(ddlGroup.SelectedValue)
        End If

        Dim dtBuildings As New DataTable("IDs")
        dtBuildings.Columns.Add("ID", GetType(Integer))
        'For Each item As ListItem In ddlBuildings.Items
        '    If item.Selected = True Then
        '        dtBuildings.Rows.Add(item.Value)
        '    End If
        'Next


        Dim MessageResult As LookupService.MessageResultOfBlackListBLL
        Dim obj As New LookupService.LookupServiceSoapClient()
        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        MessageResult = obj.BlackList_Search(txtName.Text, txtDocNo.Text, txtMobile.Text, txtEmail.Text, ddlNationality.SelectedValue, txtCompany.Text, -1, -1, Nothing, Nothing, dtGroup, dtBuildings, PageIndex, PageSize, SortBy, SortDirection, SessionVariables.LoginUser.ID, RecordCount)
        gvBlackList.DataSource = MessageResult.Data
        gvBlackList.DataBind()


        PopulatePager(PageIndex)

    End Sub
    Private Sub PopulatePager(ByVal currentPage As Integer)
        Dim dblPageCount As Double = CType((CType(RecordCount, Decimal) / Decimal.Parse(PageSize)), Double)
        Dim pageCount As Integer = CType(Math.Ceiling(dblPageCount), Integer)
        Dim pages As New List(Of ListItem)
        If (pageCount > 1) Then
            'pages.Add(New ListItem("First", "1", (currentPage > 1)))
            Dim i As Integer = 1
            Do While (i <= pageCount)
                pages.Add(New ListItem(i.ToString, i.ToString, (i <> currentPage)))
                i = (i + 1)
            Loop
            'pages.Add(New ListItem("Last", pageCount.ToString, (currentPage < pageCount)))
        End If
        rptPager.DataSource = pages
        rptPager.DataBind()
    End Sub

    Protected Sub Page_Changed(ByVal sender As Object, ByVal e As EventArgs)
        PageIndex = Integer.Parse(CType(sender, LinkButton).CommandArgument)
        LoadBlackList()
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

    Private Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        SortBy = "VisitorName"
        SortDirection = "ASC"
        PageIndex = 1
        LoadBlackList()
    End Sub

    Private Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        txtName.Text = ""
        txtDocNo.Text = ""
        txtMobile.Text = ""
        txtEmail.Text = ""
        ddlNationality.SelectedValue = -1
        txtCompany.Text = ""
        ddlGroup.SelectedValue = 0
        ' LoadBuildings()
        ' ddlIsActive.SelectedValue = -1
        'ddlIsPermanent.SelectedValue = -1
        ' txtExpiryDateFrom.SelectedDate = Nothing
        'txtExpiryDateTo.SelectedDate = Nothing
        SortBy = "VisitorName"
        SortDirection = "ASC"
        PageIndex = 1

        LoadBlackList()
    End Sub

    Private Sub gvBlackList_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvBlackList.RowCommand
        Try
            ' Fix: validate CommandArgument is numeric (BlackListID is always an integer)
            ' Note: ViewComment does not use CommandArgument so validation still applies
            ' to all other commands that do use it
            Dim rawBlackListID As String = CStr(If(e.CommandArgument, ""))

            ' ViewComment reads from HiddenField directly, not CommandArgument
            ' so skip validation only for that command
            If e.CommandName <> "ViewComment" Then
                If String.IsNullOrEmpty(rawBlackListID) OrElse Not Regex.IsMatch(rawBlackListID, "^\d+$") Then
                    Exit Sub
                End If
            End If

            If e.CommandName = "View" Then
                Response.Redirect(New SecureUrl("~/admin/WatchListDetails.aspx?BlackListID=" & SafeEncode(rawBlackListID) & "&Mode=V").ToString)

            ElseIf e.CommandName = "Upd" Then
                Response.Redirect(New SecureUrl("~/admin/WatchListDetails.aspx?BlackListID=" & SafeEncode(rawBlackListID) & "&Mode=U").ToString)

            ElseIf e.CommandName = "Del" Then
                Dim row As GridViewRow = CType(CType(e.CommandSource, ImageButton).NamingContainer, GridViewRow)
                Dim dt As New DataTable("IDs")
                dt.Columns.Add("ID", GetType(Long))
                ' Fix: parse to Long since column type is Long
                dt.Rows.Add(Long.Parse(rawBlackListID))
                BlackList_Delete(dt)

            ElseIf e.CommandName = "ViewBuildings" Then
                ' Fix: use validated rawBlackListID
                LoadBlackListBuildings(rawBlackListID)
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "ShowBuildings();", True)

            ElseIf e.CommandName = "ViewAttachment" Then
                ' Fix: use validated rawBlackListID
                ShowBlackListAttachment(rawBlackListID)
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "ShowAttachment();", True)

            ElseIf e.CommandName = "ViewComment" Then
                Dim row As GridViewRow = CType(CType(e.CommandSource, ImageButton).NamingContainer, GridViewRow)
                ' Fix: HtmlEncode comment value from HiddenField before rendering in TextBox
                Dim rawComment As String = CType(row.FindControl("hfComments"), HiddenField).Value
                txtComment.Text = Server.HtmlEncode(If(rawComment, ""))
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "ShowComments();", True)
            End If

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    ' Helper: null-safe URL encode — accepts Object to handle Nothing, Date, Integer etc.
    Private Function SafeEncode(value As Object) As String
        Return Server.UrlEncode(CStr(If(value, "")))
    End Function

    Private Sub gvBlackList_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvBlackList.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim imgDelete As ImageButton = DirectCast(e.Row.FindControl("btnDel"), ImageButton)
            If SessionVariables.LoginUser.AllowWatchListDelete = 1 Then
                imgDelete.OnClientClick = "return confirm(' " & GetResourceValue("DeleteConfirm") & "');"
            Else
                imgDelete.Visible = False
            End If

            If IsDBNull(DataBinder.Eval(e.Row.DataItem, "Attachment")) = False Then
                CType(e.Row.FindControl("btnAttachment"), ImageButton).Visible = True
            End If

            If Not String.IsNullOrEmpty(DataBinder.Eval(e.Row.DataItem, "Reason").ToString) Then
                CType(e.Row.FindControl("btnComments"), ImageButton).Visible = True
            End If

        End If

    End Sub

    Public Sub BlackList_Delete(BlackListIDs As DataTable)

        Try
            Dim MessageResult As LookupService.MessageResultOfBlackListBLL
            Dim obj As New LookupService.LookupServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            MessageResult = obj.BlackList_Delete(SessionVariables.LoginUser.ID, BlackListIDs)
            If MessageResult.ErrorCode = 0 Then

                SortBy = "VisitorName"
                SortDirection = "ASC"
                PageIndex = 1
                LoadBlackList()

                Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteSuccessEn, Messages.DeleteSuccessAr), Messages.success, Page)
            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorEn), Messages.err, Page)
            End If

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorEn), Messages.err, Page)
        End Try

    End Sub

    Private Sub btnDeleteMulti_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDeleteMulti.Click
        If gvBlackList.Rows.Count > 0 Then
            Dim dt As New DataTable("IDs")
            dt.Columns.Add("ID", GetType(Long))

            For Each row As GridViewRow In gvBlackList.Rows
                Dim chkBlackList As CheckBox = CType(row.FindControl("chkBlackList"), CheckBox)
                If chkBlackList.Checked = True Then
                    dt.Rows.Add(CType(row.FindControl("hfBlackListID"), HiddenField).Value)
                End If
            Next

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                BlackList_Delete(dt)
            End If
        End If
    End Sub

    Private Sub gvBlackList_Sorting(sender As Object, e As GridViewSortEventArgs) Handles gvBlackList.Sorting
        If SortDirection = "ASC" Then
            SortDirection = "DESC"
        Else
            SortDirection = "ASC"
        End If
        SortBy = e.SortExpression
        LoadBlackList()
    End Sub

    Private Sub SetArrowDirection()
        Dim img As System.Web.UI.WebControls.Image = New System.Web.UI.WebControls.Image()
        If Not String.IsNullOrEmpty(SortBy) Then
            If SortDirection = "ASC" Then
                img.ImageUrl = "~/Images/DesignImgs/Asc.png"
            Else
                img.ImageUrl = "~/Images/DesignImgs/Desc.png"
            End If
            Select Case SortBy
                Case "VisitorName"
                    gvBlackList.HeaderRow.Cells(2).Controls.Add(New LiteralControl(" "))
                    gvBlackList.HeaderRow.Cells(2).Controls.Add(img)
                Case "IDN"
                    gvBlackList.HeaderRow.Cells(3).Controls.Add(New LiteralControl(" "))
                    gvBlackList.HeaderRow.Cells(3).Controls.Add(img)
                Case "MobileNo"
                    gvBlackList.HeaderRow.Cells(4).Controls.Add(New LiteralControl(" "))
                    gvBlackList.HeaderRow.Cells(4).Controls.Add(img)
                Case "Email"
                    gvBlackList.HeaderRow.Cells(5).Controls.Add(New LiteralControl(" "))
                    gvBlackList.HeaderRow.Cells(5).Controls.Add(img)
                Case "NationalityName"
                    gvBlackList.HeaderRow.Cells(6).Controls.Add(New LiteralControl(" "))
                    gvBlackList.HeaderRow.Cells(6).Controls.Add(img)
                Case "CompanyName"
                    gvBlackList.HeaderRow.Cells(7).Controls.Add(New LiteralControl(" "))
                    gvBlackList.HeaderRow.Cells(7).Controls.Add(img)

            End Select
        End If
    End Sub

    Private Sub gvBlackList_DataBound(sender As Object, e As EventArgs) Handles gvBlackList.DataBound
        If gvBlackList.Rows.Count > 0 Then
            SetArrowDirection()
        End If

    End Sub

    Public Sub LoadBlackListBuildings(BlackListID As Long)
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfBlackListBLL = obj.Buildings_GetByBlackListID(SessionVariables.LoginUser.ID, BlackListID)
            BlackListBuildings = MessageResult.Data
            gvBuildings.DataSource = MessageResult.Data
            gvBuildings.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Public Sub ShowBlackListAttachment(BlackListID As Long)
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfBlackListBLL = obj.BlackListAttachment_GetByID(BlackListID)
            If MessageResult.Data IsNot Nothing AndAlso MessageResult.Data.Rows.Count > 0 Then
                imgAttachment.ImageUrl = "data:image/jpg;base64," & Convert.ToBase64String(MessageResult.Data.Rows(0)("Attachment"))
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub gvBuildings_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gvBuildings.PageIndexChanging
        gvBuildings.PageIndex = e.NewPageIndex
        gvBuildings.DataSource = BlackListBuildings
        gvBuildings.DataBind()
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "HideModalBackground(); ShowBuildings();", True)
    End Sub
End Class
