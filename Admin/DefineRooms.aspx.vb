
Imports System.Data
Imports SmartV.UTILITIES

Imports System.Reflection
Imports CipherSecurity

Partial Class Admin_DefineRooms
    Inherits BilingualPage

    Public Property Lang() As String
        Get
            Return ViewState("Lang")
        End Get
        Set(ByVal value As String)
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

    Private Property Data() As DataTable
        Get
            Return ViewState("Data")
        End Get
        Set(ByVal value As DataTable)
            ViewState("Data") = value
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

    Private Property SortDir() As String
        Get
            Return ViewState("SortDirection")
        End Get
        Set(ByVal value As String)
            ViewState("SortDirection") = value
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

    Private Sub LoadGrid()
        Dim active As Integer = 0
        If chkSearchActive.Checked = True Then
            active = 1
        End If
        Dim obj As New LookupService.LookupServiceSoapClient()
        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As LookupService.MessageResultOfLkpRooms = obj.GetAllRoomsForGrid(Lang, txtNameAr.Text, txtNameEn.Text, active, ddlFloor.SelectedValue, ddlBuilding.SelectedValue, ddlCompanyGroup.SelectedValue)
        Data = MessageResult.Data
        gvRooms.DataSource = MessageResult.Data
        gvRooms.DataBind()
    End Sub

    Private Sub Clear()
        ddlBuilding.SelectedValue = -1
        ddlFloor.SelectedValue = -1
        txtNameEn.Text = ""
        txtNameAr.Text = ""
        chkSearchActive.Checked = True
    End Sub

    Public Sub LoadBuildings()
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpBuildings = obj.GetBuildingsByCompanyGroupID(Lang, ddlCompanyGroup.SelectedValue)
            ddlBuilding.Items.Clear()
            ddlBuilding.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlBuilding.DataTextField = "BuildingName"
            ddlBuilding.DataValueField = "BuildingID"
            ddlBuilding.DataSource = MessageResult.Data
            ddlBuilding.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Private Sub LoadFloor()
        Try
            ddlFloor.Items.Clear()
            ddlFloor.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            If ddlBuilding.SelectedValue > 0 Then
                Dim obj As New LookupService.LookupServiceSoapClient()
                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As LookupService.MessageResultOfLkpRooms = obj.GetfloortobuildingFor(Lang, ddlBuilding.SelectedValue)
                ddlFloor.DataTextField = "Descr"
                ddlFloor.DataValueField = "FloorID"
                ddlFloor.DataSource = MessageResult.Data
                ddlFloor.DataBind()
                ddlFloor.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            End If

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim formID As String = "7"
        If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
            Response.Redirect("~/default/Logout.aspx")
        End If

        If Not Page.IsPostBack Then
            If SessionVariables.CultureInfo.Value = "en-US" Then
                Lang = 0
            Else
                Lang = 1
            End If
            LoadCompanyGroup()
            LoadBuildings()
            LoadFloor()
            LoadGrid()
            If SessionVariables.CultureInfo.Value = "en-US" Then
                PageHeader1.HeaderText = "Define Meeting Room"
            Else
                PageHeader1.HeaderText = "تعريف الغرف"
            End If
        End If
        btnDel.Attributes.Add("onclick", "javascript:return confirmDelete('" & gvRooms.ClientID & "');")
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
                Case "GroupDesc"
                    gvRooms.HeaderRow.Cells(3).Controls.Add(New LiteralControl(" "))
                    gvRooms.HeaderRow.Cells(3).Controls.Add(img)
                Case "bd"
                    gvRooms.HeaderRow.Cells(4).Controls.Add(New LiteralControl(" "))
                    gvRooms.HeaderRow.Cells(4).Controls.Add(img)
                Case "DescAr"
                    gvRooms.HeaderRow.Cells(5).Controls.Add(New LiteralControl(" "))
                    gvRooms.HeaderRow.Cells(5).Controls.Add(img)
                Case "DescEn"
                    gvRooms.HeaderRow.Cells(6).Controls.Add(New LiteralControl(" "))
                    gvRooms.HeaderRow.Cells(6).Controls.Add(img)
                Case "Seq"
                    gvRooms.HeaderRow.Cells(7).Controls.Add(New LiteralControl(" "))
                    gvRooms.HeaderRow.Cells(7).Controls.Add(img)
                Case "statusEn"
                    gvRooms.HeaderRow.Cells(8).Controls.Add(New LiteralControl(" "))
                    gvRooms.HeaderRow.Cells(8).Controls.Add(img)

            End Select
        End If
    End Sub

    Protected Sub gvRooms_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvRooms.DataBound
        SetArrowDirection()
    End Sub

    Protected Sub gvRooms_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvRooms.PageIndexChanging
        gvRooms.PageIndex = e.NewPageIndex
        gvRooms.DataSource = Data
        gvRooms.DataBind()
    End Sub

    Protected Sub gvRooms_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvRooms.RowDataBound
        Dim gridView As GridView = DirectCast(sender, GridView)
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim btnDel As ImageButton = DirectCast(e.Row.FindControl("btnDel"), ImageButton)
            btnDel.OnClientClick = "return confirm(' " & GetResourceValue("DeleteConfirm") & "');"
        End If
    End Sub

    Protected Sub gvRooms_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvRooms.Sorting
        If SortDir = "ASC" Then
            SortDir = "DESC"
        Else
            SortDir = "ASC"
        End If
        SortExepression = e.SortExpression & Space(1) & SortDir
        Dim dv As New DataView(Data)
        dv.Sort = SortExepression
        ViewState("SortExp") = e.SortExpression
        SortExep = ViewState("SortExp")
        gvRooms.DataSource = dv
        gvRooms.DataBind()
    End Sub

    Protected Sub ddlBuilding_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlBuilding.SelectedIndexChanged
        LoadFloor()
    End Sub

    Private Sub LoadCompanyGroup()
        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSGroups = obj.CompanyGroup_GetAll(Lang)
            ddlCompanyGroup.Items.Clear()

            ddlCompanyGroup.DataTextField = "CompanyGroupName"
            ddlCompanyGroup.DataValueField = "CompanyGroupID"
            ddlCompanyGroup.DataSource = MessageResult.Data
            ddlCompanyGroup.DataBind()
            ddlCompanyGroup.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlCompanyGroup.SelectedValue = SessionVariables.LoginUser.CompanyGrpID
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Protected Sub ddlCompanyGroup_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCompanyGroup.SelectedIndexChanged
        LoadBuildings()
        LoadFloor()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Clear()
        LoadGrid()
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadGrid()
    End Sub

    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        Try

            Dim dt As New DataTable("Table")
            dt.Columns.Add("ID", GetType(Integer))

            For Each row As GridViewRow In gvRooms.Rows
                Dim chkRoom As CheckBox = CType(row.FindControl("chkRoom"), CheckBox)
                If chkRoom.Checked Then
                    dt.Rows.Add(CType(row.FindControl("hfRoomID"), HiddenField).Value)
                End If
            Next

            Dim obj As New LookupService.LookupServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpRooms = obj.DeleteRoom(dt)
            If MessageResult.ErrorCode = 0 Then
                LoadGrid()
                Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteSuccessEn, Messages.DeleteSuccessAr), Messages.success, Page)

            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorAr), Messages.err, Page)

            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorAr), Messages.err, Page)
        End Try
    End Sub

    Private Sub gvRooms_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvRooms.RowCommand

        ' Fix: validate CommandArgument is numeric (RoomID is always an integer)
        Dim rawRoomID As String = CStr(If(e.CommandArgument, ""))
        If String.IsNullOrEmpty(rawRoomID) OrElse Not Regex.IsMatch(rawRoomID, "^\d+$") Then
            Exit Sub
        End If

        If e.CommandName = "Upd" Then
            Dim strLink As String = "~/admin/AddRoom.aspx?RoomID=" & SafeEncode(rawRoomID) & "&Mode=U"
            Response.Redirect(New SecureUrl(strLink).ToString)

        ElseIf e.CommandName = "View" Then
            Dim strLink As String = "~/admin/AddRoom.aspx?RoomID=" & SafeEncode(rawRoomID) & "&Mode=V"
            Response.Redirect(New SecureUrl(strLink).ToString)

        ElseIf e.CommandName = "Del" Then
            Dim dt As New DataTable("Table")
            dt.Columns.Add("ID", GetType(Integer))
            ' Fix: parse to Integer since column type is Integer
            dt.Rows.Add(Integer.Parse(rawRoomID))

            Dim obj As New LookupService.LookupServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpRooms = obj.DeleteRoom(dt)
            If MessageResult.ErrorCode = 0 Then
                LoadGrid()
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
End Class
