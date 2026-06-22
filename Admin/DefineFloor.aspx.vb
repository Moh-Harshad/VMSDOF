
Imports System.Data
Imports SmartV.UTILITIES

Imports System.Reflection
Imports CipherSecurity

Partial Class Admin_Definefloor
    Inherits BilingualPage


    Public Property Lang() As Integer
        Get
            Return ViewState("Lang")
        End Get
        Set(ByVal value As Integer)
            ViewState("Lang") = value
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

    Private Property Data() As DataTable
        Get
            Return ViewState("Data")
        End Get
        Set(ByVal value As DataTable)
            ViewState("Data") = value
        End Set
    End Property

    Private Sub LoadFloors()
        Dim active As Integer = 0
        If chkSearchActive.Checked = True Then
            active = 1
        End If

        Dim obj As New LookupService.LookupServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As LookupService.MessageResultOfLkpFloors = obj.GetAllFloorForGrid(Lang, txtNameAr.Text, txtNameEn.Text, active, ddlsearchBuilding.SelectedValue, ddlGroup.SelectedValue, 0)
        Data = MessageResult.Data
        gvFloors.PageSize = PageSize
        gvFloors.DataSource = MessageResult.Data
        gvFloors.DataBind()

    End Sub

    Private Sub ClearAll()
        ddlGroup.SelectedValue = -1
        ddlsearchBuilding.SelectedValue = -1
        txtNameAr.Text = ""
        txtNameEn.Text = ""
        chkSearchActive.Checked = True
    End Sub


    Public Sub LoadBuilding()
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpBuildings = obj.GetBuildingsByCompanyGroupID(Lang, ddlGroup.SelectedValue)
            ddlsearchBuilding.Items.Clear()
            ddlsearchBuilding.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlsearchBuilding.DataTextField = "BuildingName"
            ddlsearchBuilding.DataValueField = "BuildingID"
            ddlsearchBuilding.DataSource = MessageResult.Data
            ddlsearchBuilding.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim formID As String = "8"
        If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
            Response.Redirect("~/default/Logout.aspx")
        End If

        If Not Page.IsPostBack Then

            If SessionVariables.CultureInfo.Value = "en-US" Then
                Lang = 0
                PageHeader1.HeaderText = "Define Floor"
            Else
                Lang = 1
                PageHeader1.HeaderText = "تعريف الطوابق"
            End If

            LoadCompanyGroup()
            LoadBuilding()

            Try
                PageSize = ConfigurationManager.AppSettings.Get("GridViewPageSize")
            Catch ex As Exception
                PageSize = 10
            End Try

            SortBy = "DescEn"
            SortDirection = "ASC"
            LoadFloors()

            btnDelete.Attributes.Add("onclick", "javascript:return confirmDelete('" & gvFloors.ClientID & "');")
        End If
    End Sub

    Private Sub SetArrowDirection()
        Dim img As System.Web.UI.WebControls.Image = New System.Web.UI.WebControls.Image()
        If Not SortDirection = Nothing AndAlso Not SortDirection = String.Empty Then
            If SortDirection = "ASC" Then
                img.ImageUrl = "~/Images/DesignImgs/Asc.png"
            Else
                img.ImageUrl = "~/Images/DesignImgs/Desc.png"
            End If
            Select Case SortBy
                Case "AdnocGroup"
                    gvFloors.HeaderRow.Cells(2).Controls.Add(New LiteralControl(" "))
                    gvFloors.HeaderRow.Cells(2).Controls.Add(img)
                Case "DescEn"
                    gvFloors.HeaderRow.Cells(3).Controls.Add(New LiteralControl(" "))
                    gvFloors.HeaderRow.Cells(3).Controls.Add(img)
                Case "DescAr"
                    gvFloors.HeaderRow.Cells(4).Controls.Add(New LiteralControl(" "))
                    gvFloors.HeaderRow.Cells(4).Controls.Add(img)

            End Select
        End If
    End Sub

    Protected Sub gvFloors_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvFloors.DataBound
        SetArrowDirection()
    End Sub
    Protected Sub gvFloors_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvFloors.PageIndexChanging
        gvFloors.PageIndex = e.NewPageIndex
        LoadFloors()
    End Sub
    Protected Sub gvFloors_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvFloors.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim imgDelete As ImageButton = DirectCast(e.Row.FindControl("imgDelete"), ImageButton)
            imgDelete.OnClientClick = "return confirm(' " & GetResourceValue("DeleteConfirm") & "');"
        End If
    End Sub
    Protected Sub gvFloors_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvFloors.Sorting
        If SortDirection = "ASC" Then
            SortDirection = "DESC"
        Else
            SortDirection = "ASC"
        End If
        SortBy = e.SortExpression
        Dim dv As New DataView(Data)
        dv.Sort = e.SortExpression & Space(1) & SortDirection
        gvFloors.DataSource = dv
        gvFloors.DataBind()
    End Sub

    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try

            Dim dt As New DataTable("Table")
            dt.Columns.Add("ID", GetType(Integer))

            For Each row As GridViewRow In gvFloors.Rows
                Dim chkMofa As CheckBox = CType(row.FindControl("chkMofa"), CheckBox)
                If chkMofa.Checked Then
                    dt.Rows.Add(CType(row.FindControl("hfFloorID"), HiddenField).Value)
                End If
            Next

            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpFloors = obj.DeleteFloors(dt)
            If MessageResult.ErrorCode = 0 Then
                LoadFloors()
                Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteSuccessEn, Messages.DeleteSuccessAr), Messages.success, Page)

            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorAr), Messages.err, Page)

            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorAr), Messages.err, Page)
        End Try
    End Sub
    Private Sub LoadCompanyGroup()
        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSGroups = obj.CompanyGroup_GetAll(Lang)
            ddlGroup.Items.Clear()

            ddlGroup.DataTextField = "CompanyGroupName"
            ddlGroup.DataValueField = "CompanyGroupID"
            ddlGroup.DataSource = MessageResult.Data
            ddlGroup.DataBind()
            ddlGroup.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlGroup.SelectedValue = SessionVariables.LoginUser.CompanyGrpID
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Protected Sub ddlGroup_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlGroup.SelectedIndexChanged
        LoadBuilding()
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadFloors()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearAll()
        LoadFloors()
    End Sub

    Private Sub gvFloors_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvFloors.RowCommand

        ' Fix: validate CommandArgument is numeric (FloorID is always an integer)
        Dim rawFloorID As String = CStr(If(e.CommandArgument, ""))
        If String.IsNullOrEmpty(rawFloorID) OrElse Not Regex.IsMatch(rawFloorID, "^\d+$") Then
            Exit Sub
        End If

        If e.CommandName = "Upd" Then
            Dim strLink As String = "~/admin/AddFloor.aspx?FloorID=" & SafeEncode(rawFloorID) & "&Mode=U"
            Response.Redirect(New SecureUrl(strLink).ToString)

        ElseIf e.CommandName = "View" Then
            Dim strLink As String = "~/admin/AddFloor.aspx?FloorID=" & SafeEncode(rawFloorID) & "&Mode=V"
            Response.Redirect(New SecureUrl(strLink).ToString)

        ElseIf e.CommandName = "Del" Then
            Dim dt As New DataTable("Table")
            dt.Columns.Add("ID", GetType(Integer))
            ' Fix: parse to Integer since column type is Integer
            dt.Rows.Add(Integer.Parse(rawFloorID))

            Dim obj As New LookupService.LookupServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpFloors = obj.DeleteFloors(dt)
            If MessageResult.ErrorCode = 0 Then
                LoadFloors()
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
