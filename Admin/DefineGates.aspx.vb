
Imports System.Data
Imports System.Reflection
Imports CipherSecurity
Imports SmartV.UTILITIES

Partial Class Admin_DefineGates

    Inherits BilingualPage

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

    Public Sub LoadBuildings()
        Try
            ddlBuilding.Items.Clear()
            ddlBuilding.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            If ddlCompanyGroup.SelectedIndex > 0 Then

                Dim obj As New LookupService.LookupServiceSoapClient()
                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword


                Dim MessageResult As LookupService.MessageResultOfLkpBuildings = obj.GetBuildingsByCompanyGroupID(Lang, ddlCompanyGroup.SelectedValue)
                ddlBuilding.DataTextField = "BuildingName"
                ddlBuilding.DataValueField = "BuildingID"
                ddlBuilding.DataSource = MessageResult.Data
                ddlBuilding.DataBind()
            End If

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub ddlCompanyGroup_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCompanyGroup.SelectedIndexChanged
        LoadBuildings()
    End Sub

    Private Sub Admin_DefineGates_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If SessionVariables.CultureInfo.Value = "en-US" Then
                PageHeader1.HeaderText = "Define Entry Points"
                Lang = 0
            Else
                Lang = 1
                PageHeader1.HeaderText = "تعريف البوابات"
            End If

            LoadCompanyGroup()
            LoadBuildings()

            Try
                PageSize = ConfigurationManager.AppSettings.Get("GridViewPageSize")
            Catch ex As Exception
                PageSize = 10
            End Try

            SortBy = "GateName"
            SortDirection = "ASC"
            PageIndex = 1

            LoadGates()

            btnMultiDelete.Attributes.Add("onclick", "javascript:return confirmDelete('" & gvGates.ClientID & "');")

        End If
    End Sub
    Public Sub LoadGates()

        Try
            Dim obj As New LookupService.LookupServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpGates = obj.Gates_Search(txtEntryPoint.Text, ddlCompanyGroup.SelectedValue, ddlBuilding.SelectedValue, PageIndex, PageSize, SortBy, SortDirection, RecordCount)
            gvGates.DataSource = MessageResult.Data
            gvGates.DataBind()

            PopulatePager(PageIndex)
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorEn), Messages.err, Page)
        End Try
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
        LoadGates()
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


    Protected Sub btnMultiDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnMultiDelete.Click
        If gvGates.Rows.Count > 0 Then
            Dim dt As New DataTable("IDs")
            dt.Columns.Add("ID", GetType(Integer))

            For Each row As GridViewRow In gvGates.Rows
                Dim chkGateID As CheckBox = CType(row.FindControl("chkGateID"), CheckBox)
                If chkGateID.Checked = True Then
                    dt.Rows.Add(CType(row.FindControl("hfGateID"), HiddenField).Value)
                End If
            Next

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Gate_Delete(dt)
            End If
        End If
    End Sub
    Public Sub Gate_Delete(dtGates As DataTable)

        Try
            Dim obj As New LookupService.LookupServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpGates
            MessageResult = obj.Gates_Delete(dtGates)
            If MessageResult.ErrorCode = 0 Then

                SortBy = "GateName"
                SortDirection = "ASC"
                PageIndex = 1
                LoadGates()

                Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteSuccessEn, Messages.DeleteSuccessAr), Messages.success, Page)
            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorEn), Messages.err, Page)
            End If

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorEn), Messages.err, Page)
        End Try

    End Sub

    Private Sub gvGates_Sorting(sender As Object, e As GridViewSortEventArgs) Handles gvGates.Sorting
        If SortDirection = "ASC" Then
            SortDirection = "DESC"
        Else
            SortDirection = "ASC"
        End If
        SortBy = e.SortExpression
        LoadGates()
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
                Case "GateName"
                    gvGates.HeaderRow.Cells(2).Controls.Add(New LiteralControl(" "))
                    gvGates.HeaderRow.Cells(2).Controls.Add(img)
                Case "CompanyGroupName"
                    gvGates.HeaderRow.Cells(3).Controls.Add(New LiteralControl(" "))
                    gvGates.HeaderRow.Cells(3).Controls.Add(img)
                Case "BuildingName"
                    gvGates.HeaderRow.Cells(4).Controls.Add(New LiteralControl(" "))
                    gvGates.HeaderRow.Cells(4).Controls.Add(img)


            End Select
        End If
    End Sub

    Private Sub gvGates_DataBound(sender As Object, e As EventArgs) Handles gvGates.DataBound
        If gvGates.Rows.Count > 0 Then
            SetArrowDirection()
        End If
    End Sub

    Private Sub gvGates_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvGates.RowCommand
        Try
            ' Fix: validate CommandArgument is numeric (GateID is always an integer)
            Dim rawGateID As String = CStr(If(e.CommandArgument, ""))
            If String.IsNullOrEmpty(rawGateID) OrElse Not Regex.IsMatch(rawGateID, "^\d+$") Then
                Exit Sub
            End If

            If e.CommandName = "View" Then
                Response.Redirect(New SecureUrl("~/admin/AddGates.aspx?GateID=" & SafeEncode(rawGateID) & "&Mode=V").ToString)

            ElseIf e.CommandName = "Upd" Then
                Response.Redirect(New SecureUrl("~/admin/AddGates.aspx?GateID=" & SafeEncode(rawGateID) & "&Mode=U").ToString)

            ElseIf e.CommandName = "Del" Then
                Dim row As GridViewRow = CType(CType(e.CommandSource, ImageButton).NamingContainer, GridViewRow)
                Dim dt As New DataTable("IDs")
                dt.Columns.Add("ID", GetType(Long))
                ' Fix: parse to Long since column type is Long
                dt.Rows.Add(Long.Parse(rawGateID))
                Gate_Delete(dt)
            End If

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    ' Helper: null-safe URL encode — accepts Object to handle Nothing, Date, Integer etc.
    Private Function SafeEncode(value As Object) As String
        Return Server.UrlEncode(CStr(If(value, "")))
    End Function
    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        LoadGates()
    End Sub

    Private Sub gvGates_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvGates.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim imgDelete As ImageButton = DirectCast(e.Row.FindControl("btnDel"), ImageButton)
            imgDelete.OnClientClick = "return confirm(' " & GetResourceValue("DeleteConfirm") & "');"
        End If

    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click

        ddlCompanyGroup.SelectedValue = SessionVariables.LoginUser.CompanyGrpID
        txtEntryPoint.Text = ""

        LoadGates()
    End Sub
End Class
