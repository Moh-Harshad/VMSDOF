
Imports System.Data
Imports CipherSecurity
Imports SmartV.UTILITIES

Partial Class Admin_DefineNationality

    Inherits BilingualPage
#Region "Declaration"

    Dim lang As Integer
#End Region
#Region "PROPERTIES"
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
    Public Property PUserID() As Integer
        Get
            Return ViewState("pUserID")
        End Get
        Set(ByVal value As Integer)
            ViewState("pUserID") = value
        End Set
    End Property
    Public Property Type() As Integer
        Get
            Return ViewState("Type")
        End Get
        Set(ByVal value As Integer)
            ViewState("Type") = value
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
    Public Property IStatus() As Integer
        Get
            Return ViewState("IStatus")
        End Get
        Set(ByVal value As Integer)
            ViewState("IStatus") = value
        End Set
    End Property
    Public Property Isecurity() As Integer
        Get
            Return ViewState("Isecurity")
        End Get
        Set(ByVal value As Integer)
            ViewState("Isecurity") = value
        End Set
    End Property
    Private Property ArDesc() As String
        Get
            Return ViewState("ArDesc")
        End Get
        Set(ByVal value As String)
            ViewState("ArDesc") = value
        End Set
    End Property
    Private Property Security() As String
        Get
            Return ViewState("Security")
        End Get
        Set(ByVal value As String)
            ViewState("Security") = value
        End Set
    End Property
    Private Property EnDesc() As String
        Get
            Return ViewState("EnDesc")
        End Get
        Set(ByVal value As String)
            ViewState("EnDesc") = value
        End Set
    End Property
    Public Property Active() As Integer
        Get
            Return ViewState("Active")
        End Get
        Set(ByVal value As Integer)
            ViewState("Active") = value
        End Set
    End Property
#End Region
#Region "Methods & Functions"
    Private Sub LoadGrid()

        If txtSearchArName.Text = "" Then
            ArDesc = ""
        Else
            ArDesc = txtSearchArName.Text.Trim
        End If
        If txtSearchNameEn.Text = "" Then
            EnDesc = ""
        Else
            EnDesc = txtSearchNameEn.Text.Trim
        End If
        'If chkSearchActive.Checked = True Then
        '    Active = 1
        'Else
        '    Active = 0
        'End If
        If IStatus = 1 Then
            Active = -1
        Else
            If chkSearchActive.Checked = True Then
                Active = 1
            Else
                Active = 0
            End If
        End If
        If Isecurity = 1 Then
            Security = -1

        Else
            If (chk_Security.Checked = True) Then
                Security = 1
            Else
                Security = 0
            End If

        End If

        Dim obj As New LookupService.LookupServiceSoapClient()
        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As LookupService.MessageResultOfLkpNationality = obj.GetAllNationalityForGrid(lang, ArDesc, EnDesc, Active, Security)
        ViewState("dt") = MessageResult.Data
        CtlCommon.FillGridView(gvMofa, MessageResult.Data)
        If gvMofa.Rows.Count > 0 Then
            ddlPageSize.Enabled = True
        Else
            ddlPageSize.Enabled = False
        End If
        If Not Data Is Nothing Then
            If Data.Rows.Count >= 25 Then
                lblSearchResult.Visible = True
            Else
                lblSearchResult.Visible = False
            End If
        Else
            lblSearchResult.Visible = False
        End If
    End Sub
    Private Sub ClearAll()
        SortDir = Nothing
        txtSearchArName.Text = ""
        txtSearchNameEn.Text = ""
        IStatus = 1
        Isecurity = 1
        SortDir = "ASC"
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
                Case "Desc_Ar"
                    gvMofa.HeaderRow.Cells(3).Controls.Add(New LiteralControl(" "))
                    gvMofa.HeaderRow.Cells(3).Controls.Add(img)
                Case "Desc_En"
                    gvMofa.HeaderRow.Cells(4).Controls.Add(New LiteralControl(" "))
                    gvMofa.HeaderRow.Cells(4).Controls.Add(img)
                Case "statusEn"
                    gvMofa.HeaderRow.Cells(5).Controls.Add(New LiteralControl(" "))
                    gvMofa.HeaderRow.Cells(5).Controls.Add(img)
                Case "Securitycheck"
                    gvMofa.HeaderRow.Cells(6).Controls.Add(New LiteralControl(" "))
                    gvMofa.HeaderRow.Cells(6).Controls.Add(img)
            End Select
        End If
    End Sub
#End Region
#Region "Page Events"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim formID As String = "227"
        If SessionVariables.CultureInfo.Value = "en-US" Then
            lang = 0
        Else
            lang = 1
        End If
        If SessionVariables.LoginUser Is Nothing Then
            Response.Redirect("~/default/Logout.aspx")
        End If
        If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
            Response.Redirect("~/default/Logout.aspx")
        End If

        If Not Page.IsPostBack Then
            If SessionVariables.CultureInfo.Value = "en-US" Then
                PageHeader1.HeaderText = "Define Nationalities"
            Else
                PageHeader1.HeaderText = "تعريف الجنسيات"
            End If
            ClearAll()
            LoadGrid()
        End If
        lnkDelete.Attributes.Add("onclick", "javascript:return confirmDelete('" & gvMofa.ClientID & "');")
    End Sub
#End Region
#Region "Link Button Events"
    Protected Sub lnkAddNew_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnkAddNew.Click
        Dim strLink As String
        strLink = "~/admin/AddNationality.aspx?id=" & 0 & "&Type=I"
        Dim securl As New SecureUrl(strLink)
        Response.Redirect(securl.ToString)
    End Sub
    Protected Sub View_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim gvr As GridViewRow = CType(sender, ImageButton).Parent.Parent
        Dim grpId As Integer
        grpId = CType(gvMofa.Rows(gvr.RowIndex).FindControl("lblID"), Label).Text()
        Dim strLink As String
        strLink = "~/admin/AddNationality.aspx?id=" & grpId & "&Type=V"
        Dim securl As New SecureUrl(strLink)
        Response.Redirect(securl.ToString)
    End Sub
    Protected Sub Update_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim gvr As GridViewRow = CType(sender, ImageButton).Parent.Parent
        Dim grpId As Integer
        grpId = CType(gvMofa.Rows(gvr.RowIndex).FindControl("lblID"), Label).Text()
        Dim strLink As String
        strLink = "~/admin/AddNationality.aspx?id=" & grpId & "&Type=U"
        Dim securl As New SecureUrl(strLink)
        Response.Redirect(securl.ToString)
    End Sub
    Protected Sub Delete_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim gvr As GridViewRow = CType(sender, ImageButton).Parent.Parent
        Dim errNo As Integer = 0
        Dim counter As Integer = 1
        Dim grpId As String
        grpId = CType(gvMofa.Rows(gvr.RowIndex).FindControl("lblID"), Label).Text()
        grpId = grpId & ","

        Dim obj As New LookupService.LookupServiceSoapClient()
        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As LookupService.MessageResultOfLkpNationality = obj.DeleteNationality(grpId, counter, SessionVariables.LoginUser.ID)
        If MessageResult.ErrorCode <> 0 Then

            Messages.ShowMessage(GetLocalResourceObject("MsgDelFailed"), Messages.err, Me)
        Else

            Messages.ShowMessage(GetLocalResourceObject("MsgDelSuccess"), Messages.success, Me)
            IStatus = 1
            Isecurity = 1
            LoadGrid()
        End If
    End Sub
    Protected Sub LnkDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnkDelete.Click

        Dim qryString As String = String.Empty
        Dim counter As Integer = 0
        Dim ids As String
        For i As Integer = 0 To gvMofa.Rows.Count - 1
            If CType(gvMofa.Rows(i).FindControl("chkMofa"), CheckBox).Checked = True Then
                ids = ((CType(gvMofa.Rows(i).FindControl("lblID"), Label).Text))
                If (qryString = String.Empty) Then
                    qryString = ids + ","
                Else
                    qryString = qryString + ids + ","
                End If
                counter = counter + 1
            End If
        Next
        If qryString = String.Empty Then
            CtlCommon.ShowMessage(Me.Page, GetGlobalResourceObject("Strings", "DeleteSelectOne"))
            Exit Sub
        Else
            Dim obj As New LookupService.LookupServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpNationality = obj.DeleteNationality(qryString, counter, SessionVariables.LoginUser.ID)
            If MessageResult.ErrorCode <> 0 Then

                Messages.ShowMessage(GetLocalResourceObject("MsgDelFailed"), Messages.err, Me)
                Exit Sub
            Else

                Messages.ShowMessage(GetLocalResourceObject("MsgDelSuccess"), Messages.success, Me)
                IStatus = 1
                Isecurity = 1
                LoadGrid()
            End If
        End If
    End Sub
#End Region
#Region "Image Events"
    Protected Sub imgClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        IStatus = 1
        Isecurity = 1
        txtSearchArName.Text = ""
        txtSearchNameEn.Text = ""
        LoadGrid()
    End Sub
    Protected Sub imgSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        IStatus = 0
        Isecurity = 0
        LoadGrid()
    End Sub
#End Region
#Region "Grid View Events"
    Protected Sub gvMofa_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvMofa.DataBound
        SetArrowDirection()
    End Sub
    Protected Sub gvMofa_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvMofa.PageIndexChanging
        gvMofa.SelectedIndex = -1
        gvMofa.PageIndex = e.NewPageIndex
        Dim dv As New DataView(ViewState("dt"))
        dv.Sort = SortExepression
        gvMofa.DataSource = dv
        gvMofa.DataBind()
    End Sub
    Protected Sub gvMofa_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvMofa.RowDataBound
        Dim gridView As GridView = DirectCast(sender, GridView)
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim imgDelete As ImageButton = DirectCast(e.Row.FindControl("imgDelete"), ImageButton)
            imgDelete.OnClientClick = "return confirm(' " & GetResourceValue("DeleteConfirm") & "');"
        End If
    End Sub
    Protected Sub gvMofa_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvMofa.Sorting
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
        gvMofa.DataSource = dv
        gvMofa.DataBind()
    End Sub
#End Region
#Region "Drop Down Events"
    Protected Sub ddlPageSize_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlPageSize.SelectedIndexChanged
        If ddlPageSize.SelectedValue = "0" Then
            gvMofa.AllowPaging = False
        ElseIf ddlPageSize.SelectedValue = "-1" Then
            gvMofa.AllowPaging = True
            gvMofa.PageSize = 15
        Else
            gvMofa.AllowPaging = True
            Dim size As Int32
            size = Integer.Parse(ddlPageSize.SelectedValue)
            gvMofa.PageSize = size
        End If
        Dim dv As New DataView(ViewState("dt"))
        dv.Sort = SortExepression
        gvMofa.DataSource = dv
        gvMofa.DataBind()
    End Sub
#End Region

End Class
