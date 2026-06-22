
Imports System.Data
Imports SmartV.UTILITIES

Imports System.Reflection
Imports CipherSecurity

Partial Class Admin_DefineBuildings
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
    Public Property PageSize() As Integer
        Get
            Return ViewState("PageSize")
        End Get
        Set(ByVal value As Integer)
            ViewState("PageSize") = value
        End Set
    End Property
    Private Property Data() As DataTable
        Get
            Return ViewState("dt")
        End Get
        Set(ByVal value As DataTable)
            ViewState("dt") = value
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
    Private Property SortDir() As String
        Get
            Return ViewState("SortDirection")
        End Get
        Set(ByVal value As String)
            ViewState("SortDirection") = value
        End Set
    End Property
    Private Sub LoadBuildings()
        Dim Status As Integer = 0
        If chkSearchActive.Checked Then
            Status = 1
        End If

        Dim obj As New LookupService.LookupServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As LookupService.MessageResultOfLkpBuildings = obj.GetAllBuildingForGrid(Lang, txtNameAr.Text, txtSearchNameEn.Text, Status, ddlCompanyGroup.SelectedValue)
        ViewState("dt") = MessageResult.Data
        gvBuildings.PageSize = PageSize
        gvBuildings.DataSource = MessageResult.Data
        gvBuildings.DataBind()
    End Sub
    Private Sub ClearAll()
        txtSearchNameEn.Text = ""
        txtNameAr.Text = ""
        ddlCompanyGroup.SelectedValue = -1
        chkSearchActive.Checked = True
    End Sub

    Protected Sub LnkDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnkDelete.Click
        Try

            Dim dt As New DataTable("Table")
            dt.Columns.Add("ID", GetType(Integer))


            For Each row As GridViewRow In gvBuildings.Rows
                Dim chkBuilding As CheckBox = CType(row.FindControl("chkBuilding"), CheckBox)
                If chkBuilding.Checked Then
                    dt.Rows.Add(CType(row.FindControl("hfBuildingID"), HiddenField).Value)
                End If
            Next

            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpBuildings = obj.DeleteBuidling2(dt)
            If MessageResult.ErrorCode = 0 Then
                LoadBuildings()
                Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteSuccessEn, Messages.DeleteSuccessAr), Messages.success, Page)

            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorAr), Messages.err, Page)

            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorEn), Messages.err, Page)
        End Try
    End Sub
    Private Sub SetArrowDirection()
        If gvBuildings.Rows.Count > 0 Then
            Dim img As System.Web.UI.WebControls.Image = New System.Web.UI.WebControls.Image()
            If Not SortDirection = Nothing AndAlso Not SortDirection = String.Empty Then
                If SortDirection = "ASC" Then
                    img.ImageUrl = "~/Images/DesignImgs/Asc.png"
                Else
                    img.ImageUrl = "~/Images/DesignImgs/Desc.png"
                End If
                Select Case SortBy
                    Case "CompanyGroupName"
                        gvBuildings.HeaderRow.Cells(3).Controls.Add(New LiteralControl(" "))
                        gvBuildings.HeaderRow.Cells(3).Controls.Add(img)
                    Case "DescEn"
                        gvBuildings.HeaderRow.Cells(4).Controls.Add(New LiteralControl(" "))
                        gvBuildings.HeaderRow.Cells(4).Controls.Add(img)
                    Case "DescAr"
                        gvBuildings.HeaderRow.Cells(5).Controls.Add(New LiteralControl(" "))
                        gvBuildings.HeaderRow.Cells(5).Controls.Add(img)
                    Case "statusEn"
                        gvBuildings.HeaderRow.Cells(6).Controls.Add(New LiteralControl(" "))
                        gvBuildings.HeaderRow.Cells(6).Controls.Add(img)
                End Select
            End If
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
        Dim formID As String = "2"
        If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
            Response.Redirect("~/default/Logout.aspx")
        End If

        If Not Page.IsPostBack Then
            If SessionVariables.CultureInfo.Value = "en-US" Then
                PageHeader1.HeaderText = "Define Buildings"
            Else
                PageHeader1.HeaderText = "تعريف المباني"
            End If
            LoadCompanyGroup()
            Try
                PageSize = ConfigurationManager.AppSettings.Get("GridViewPageSize")
            Catch ex As Exception
                PageSize = 10
            End Try

            SortBy = "DescEn"
            SortDirection = "ASC"
            LoadBuildings()
        End If
        lnkDelete.Attributes.Add("onclick", "javascript:return confirmDelete('" & gvBuildings.ClientID & "');")
    End Sub

    Protected Sub imgClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        ClearAll()
        LoadBuildings()
    End Sub
    Protected Sub imgSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        LoadBuildings()
    End Sub

    Protected Sub gvBuildings_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvBuildings.DataBound
        SetArrowDirection()
    End Sub
    Protected Sub gvBuildings_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvBuildings.PageIndexChanging
        gvBuildings.PageIndex = e.NewPageIndex
        LoadBuildings()
    End Sub
    Protected Sub gvBuildings_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvBuildings.RowDataBound
        Dim gridView As GridView = DirectCast(sender, GridView)
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim imgDelete As ImageButton = DirectCast(e.Row.FindControl("imgDelete"), ImageButton)
            imgDelete.OnClientClick = "return confirm(' " & GetResourceValue("DeleteConfirm") & "');"
        End If
    End Sub
    Protected Sub gvBuildings_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvBuildings.Sorting
        If SortDirection = "ASC" Then
            SortDirection = "DESC"
        Else
            SortDirection = "ASC"
        End If
        SortExepression = e.SortExpression & Space(1) & SortDir
        Dim dv As New DataView((ViewState("dt")))
        dv.Sort = SortExepression
        ViewState("SortBy") = e.SortExpression
        SortBy = ViewState("SortBy")
        gvBuildings.DataSource = dv
        gvBuildings.DataBind()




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

    Private Sub gvBuildings_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvBuildings.RowCommand

        ' Fix: validate CommandArgument is numeric (BuildingID is always an integer)
        Dim rawBuildingID As String = CStr(If(e.CommandArgument, ""))
        If String.IsNullOrEmpty(rawBuildingID) OrElse Not Regex.IsMatch(rawBuildingID, "^\d+$") Then
            Exit Sub
        End If

        If e.CommandName = "Upd" Then
            Dim strLink As String = "~/admin/AddBuildings.aspx?BuildingID=" & SafeEncode(rawBuildingID) & "&Mode=U"
            Response.Redirect(New SecureUrl(strLink).ToString)

        ElseIf e.CommandName = "View" Then
            Dim strLink As String = "~/admin/AddBuildings.aspx?BuildingID=" & SafeEncode(rawBuildingID) & "&Mode=V"
            Response.Redirect(New SecureUrl(strLink).ToString)

        ElseIf e.CommandName = "Del" Then
            Dim dt As New DataTable("Table")
            dt.Columns.Add("ID", GetType(Integer))
            ' Fix: parse to Integer since column type is Integer
            dt.Rows.Add(Integer.Parse(rawBuildingID))

            Dim obj As New LookupService.LookupServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpBuildings = obj.DeleteBuidling2(dt)
            If MessageResult.ErrorCode = 0 Then
                LoadBuildings()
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
