Imports SmartV.Security
Imports System.Data
Imports SmartV.UTILITIES
Imports CipherSecurity
Imports System.Reflection

Partial Class Security_UserGroups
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

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim formID As String = "18"
        If SessionVariables.LoginUser Is Nothing Or Not SmartV.Security.SYSForms.IsAccessible(formID) Then
            Response.Redirect("~/default/Logout.aspx")
        End If
        If Not Me.Page.IsPostBack Then
            If SessionVariables.CultureInfo.Value = "en-US" Then
                PageHeader1.HeaderText = "Define Approval Group"
                Lang = 0
            Else
                PageHeader1.HeaderText = "تعريف مجموعات الموافقة"
                Lang = 1
            End If

            Try
                PageSize = ConfigurationManager.AppSettings.Get("GridViewPageSize")
            Catch ex As Exception
                PageSize = 10
            End Try

            SortBy = "Desc_En"
            SortDirection = "ASC"
            LoadGrid()
            btnDel.Attributes.Add("onclick", "javascript:return confirmDelete('" & gvGroups.ClientID & "');")
        End If

    End Sub
    Private Sub LoadGrid()
        Dim obj As New SysUsersService.SysUsersServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As SysUsersService.MessageResultOfSYSApprovalGroup = obj.GetAllApprovalGroup(Lang, txtSearchArName.Text, txtSearchNameEn.Text)
        Data = MessageResult.Data
        gvGroups.PageSize = PageSize
        gvGroups.DataSource = MessageResult.Data
        gvGroups.DataBind()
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
                Case "Desc_En"
                    gvGroups.HeaderRow.Cells(3).Controls.Add(New LiteralControl(" "))
                    gvGroups.HeaderRow.Cells(3).Controls.Add(img)
                Case "Desc_Ar"
                    gvGroups.HeaderRow.Cells(4).Controls.Add(New LiteralControl(" "))
                    gvGroups.HeaderRow.Cells(4).Controls.Add(img)
            End Select
        End If
    End Sub
    Protected Sub gvRoles_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvGroups.DataBound
        SetArrowDirection()
    End Sub

    Protected Sub gvGroups_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvGroups.PageIndexChanging
        gvGroups.PageIndex = e.NewPageIndex
        LoadGrid()
    End Sub

    Protected Sub gvGroups_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvGroups.Sorting
        If SortDirection = "ASC" Then
            SortDirection = "DESC"
        Else
            SortDirection = "ASC"
        End If
        SortBy = e.SortExpression
        Dim dv As New DataView(Data)
        dv.Sort = e.SortExpression & Space(1) & SortDirection
        gvGroups.DataSource = dv
        gvGroups.DataBind()
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        LoadGrid()
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Clear()
        LoadGrid()
    End Sub

    Public Sub Clear()
        txtSearchNameEn.Text = ""
        txtSearchArName.Text = ""
    End Sub

    Private Sub gvGroups_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvGroups.RowCommand

        ' Fix: validate CommandArgument is numeric (ID is always an integer)
        Dim rawID As String = CStr(If(e.CommandArgument, ""))
        If String.IsNullOrEmpty(rawID) OrElse Not Regex.IsMatch(rawID, "^\d+$") Then
            Exit Sub
        End If

        If e.CommandName = "View" Then
            Dim strLink As String = "~/Security/AddApprovalGroups.aspx?id=" & SafeEncode(rawID) & "&Type=V"
            Response.Redirect(New SecureUrl(strLink).ToString)

        ElseIf e.CommandName = "Upd" Then
            Dim strLink As String = "~/Security/AddApprovalGroups.aspx?id=" & SafeEncode(rawID) & "&Type=U"
            Response.Redirect(New SecureUrl(strLink).ToString)

        ElseIf e.CommandName = "Del" Then
            Dim dt As New DataTable("Table")
            dt.Columns.Add("ID", GetType(Integer))
            ' Fix: parse to Integer since column type is Integer
            dt.Rows.Add(Integer.Parse(rawID))

            Dim obj As New SysUsersService.SysUsersServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSApprovalGroup = obj.ApprovalGroup_Delete(dt)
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

    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        Try

            Dim dt As New DataTable("Table")
            dt.Columns.Add("ID", GetType(Integer))

            For Each row As GridViewRow In gvGroups.Rows
                Dim chkGroup As CheckBox = CType(row.FindControl("chkGroup"), CheckBox)
                If chkGroup.Checked Then
                    dt.Rows.Add(CType(row.FindControl("hfApprovalGroupID"), HiddenField).Value)
                End If
            Next

            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSApprovalGroup = obj.ApprovalGroup_Delete(dt)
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

    Private Sub gvGroups_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvGroups.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim imgDelete As ImageButton = DirectCast(e.Row.FindControl("imgDelete"), ImageButton)
            imgDelete.OnClientClick = "return confirm(' " & GetResourceValue("DeleteConfirm") & "');"
        End If
    End Sub
End Class