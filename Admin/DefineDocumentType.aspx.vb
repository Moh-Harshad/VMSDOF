
Imports System.Data
Imports System.Reflection
Imports CipherSecurity
Imports SmartV.UTILITIES

Partial Class Admin_DefineDocumentType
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

    Private Property SortExep() As String
        Get
            Return ViewState("SortExep")
        End Get
        Set(ByVal value As String)
            ViewState("SortExep") = value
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

    Public Property Data() As DataTable
        Get
            Return ViewState("Data")
        End Get
        Set(ByVal value As DataTable)
            ViewState("Data") = value
        End Set
    End Property

    Private Sub LoadDoc()
        Dim Active As Integer = 0
        If chkSearchActive.Checked = True Then
            Active = 1
        End If

        Try
            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpDocumentType = obj.GetAllDefineDocumentTypeForGrid(Lang, txtArabicName.Text, txtEnglishName.Text, Active, 0)
            Data = MessageResult.Data
            gvDoc.DataSource = MessageResult.Data
            gvDoc.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorEn), Messages.err, Page)
        End Try

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If SessionVariables.CultureInfo.Value = "en-US" Then
                Lang = 0
                PageHeader1.HeaderText = "Define Documents Types"

            Else
                Lang = 1
                PageHeader1.HeaderText = "تعريف الوثائق"

            End If

            Try
                PageSize = ConfigurationManager.AppSettings.Get("GridViewPageSize")
            Catch ex As Exception
                PageSize = 10
            End Try

            SortBy = "DocumentNameAr"
            SortDirection = "ASC"
            PageIndex = 1
            LoadDoc()
            lnkDelete.Attributes.Add("onclick", "javascript:return confirmDelete('" & gvDoc.ClientID & "');")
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
            Select Case SortExep
                Case "DocumentNameAr"
                    gvDoc.HeaderRow.Cells(3).Controls.Add(New LiteralControl(" "))
                    gvDoc.HeaderRow.Cells(3).Controls.Add(img)

                Case "DocumentNameEn"
                    gvDoc.HeaderRow.Cells(4).Controls.Add(New LiteralControl(" "))
                    gvDoc.HeaderRow.Cells(4).Controls.Add(img)

                Case "Active"
                    gvDoc.HeaderRow.Cells(5).Controls.Add(New LiteralControl(" "))
                    gvDoc.HeaderRow.Cells(5).Controls.Add(img)

            End Select
        End If
    End Sub

    Protected Sub LnkDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnkDelete.Click
        Try

            Dim dt As New DataTable("Table")
            dt.Columns.Add("ID", GetType(Integer))


            For Each row As GridViewRow In gvDoc.Rows
                Dim chkDoc As CheckBox = CType(row.FindControl("chkDoc"), CheckBox)
                If chkDoc.Checked Then
                    dt.Rows.Add(CType(row.FindControl("hfDocID"), HiddenField).Value)
                End If
            Next

            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpDocumentType = obj.DocumentType_Delete(dt)
            If MessageResult.ErrorCode = 0 Then
                LoadDoc()
                Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteSuccessEn, Messages.DeleteSuccessAr), Messages.success, Page)

            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorAr), Messages.err, Page)

            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorEn), Messages.err, Page)
        End Try
    End Sub

    Private Sub gvDoc_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvDoc.RowCommand

        ' Fix: validate CommandArgument is numeric (DocID is always an integer)
        Dim rawDocID As String = CStr(If(e.CommandArgument, ""))
        If String.IsNullOrEmpty(rawDocID) OrElse Not Regex.IsMatch(rawDocID, "^\d+$") Then
            Exit Sub
        End If

        If e.CommandName = "Upd" Then
            Dim strLink As String = "~/admin/AddDocumentType.aspx?DocID=" & SafeEncode(rawDocID) & "&Mode=U"
            Response.Redirect(New SecureUrl(strLink).ToString)

        ElseIf e.CommandName = "View" Then
            Dim strLink As String = "~/admin/AddDocumentType.aspx?DocID=" & SafeEncode(rawDocID) & "&Mode=V"
            Response.Redirect(New SecureUrl(strLink).ToString)

        ElseIf e.CommandName = "Del" Then
            Dim dt As New DataTable("Table")
            dt.Columns.Add("ID", GetType(Integer))
            ' Fix: parse to Integer since column type is Integer
            dt.Rows.Add(Integer.Parse(rawDocID))

            Dim obj As New LookupService.LookupServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpDocumentType = obj.DocumentType_Delete(dt)
            If MessageResult.ErrorCode = 0 Then
                LoadDoc()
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

    Private Sub gvDoc_Sorting(sender As Object, e As GridViewSortEventArgs) Handles gvDoc.Sorting
        If SortDirection = "ASC" Then
            SortDirection = "DESC"
        Else
            SortDirection = "ASC"
        End If
        SortExep = e.SortExpression
        SortBy = e.SortExpression & Space(1) & SortDirection
        Dim dv As New DataView(Data)
        dv.Sort = SortBy
        gvDoc.DataSource = dv
        gvDoc.DataBind()
    End Sub

    Private Sub gvDoc_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvDoc.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim imgDelete As ImageButton = DirectCast(e.Row.FindControl("btnDel"), ImageButton)
            Dim btnUpd As ImageButton = DirectCast(e.Row.FindControl("btnUpd"), ImageButton)
            Dim btnView As ImageButton = DirectCast(e.Row.FindControl("btnView"), ImageButton)
            Dim chkDoc As CheckBox = DirectCast(e.Row.FindControl("chkDoc"), CheckBox)
            Dim DocID As Integer = CInt(DataBinder.Eval(e.Row.DataItem, "Doc_ID"))

            If DocID = 1 Or DocID = 2 Then
                imgDelete.Visible = False
                btnUpd.Visible = False
                'btnView.Visible = False
                chkDoc.Visible = False
            Else
                imgDelete.OnClientClick = "return confirm(' " & GetResourceValue("DeleteConfirm") & "');"
            End If


        End If
    End Sub

    Private Sub gvDoc_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gvDoc.PageIndexChanging
        gvDoc.PageIndex = e.NewPageIndex
        LoadDoc()
    End Sub

    Private Sub gvDoc_DataBound(sender As Object, e As EventArgs) Handles gvDoc.DataBound
        SetArrowDirection()
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadDoc()
    End Sub

    Public Sub Clear()
        txtArabicName.Text = ""
        txtEnglishName.Text = ""
        chkSearchActive.Checked = True
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Clear()
        LoadDoc()
    End Sub
End Class
