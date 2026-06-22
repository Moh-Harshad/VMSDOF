Imports CipherSecurity
Imports SmartV.UTILITIES

Partial Class UserControls_searchvisitBook
    Inherits System.Web.UI.UserControl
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

    Property Lang() As Integer
        Get
            Return ViewState("Lang")
        End Get
        Set(ByVal value As Integer)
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

    Public Sub Settings()
        If SessionVariables.CultureInfo.Value = "en-US" Then
            Lang = 0
            Desc = "DescEn"
            PageHeader1.HeaderText = "Visitors Book"
        Else
            Lang = 1
            Desc = "DescAr"
            PageHeader1.HeaderText = "دليل الزوار"
        End If

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            'Page.RegisterStartupScript("CollapseOnload1", "<script>CollapseOnload()</script>")
            'troption1.Attributes.Add("style", "Display:none;")
            'troption2.Attributes.Add("style", "Display:none;")
            'troption3.Attributes.Add("style", "Display:none;")
            'troption4.Attributes.Add("style", "Display:none;")
            Settings()

            Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
            If Not String.IsNullOrEmpty(securl("NameAr")) Then
                txtArName.Text = securl("NameAr")
            End If

            If Not String.IsNullOrEmpty(securl("NameEn")) Then
                txtEnName.Text = securl("NameEn")
            End If

            If Not String.IsNullOrEmpty(securl("MobileNo")) Then
                txtmobileno.Text = securl("MobileNo")
            End If

            If Not String.IsNullOrEmpty(securl("DocumentNo")) Then
                txtcardno.Text = securl("DocumentNo")
            End If

            If Not String.IsNullOrEmpty(securl("Company")) Then
                txtCompany.Text = securl("Company")
            End If

            If Not String.IsNullOrEmpty(securl("Email")) Then
                txtEmail.Text = securl("Email")
            End If

            Try
                PageSize = ConfigurationManager.AppSettings.Get("GridViewPageSize")
            Catch ex As Exception
                PageSize = 10
            End Try

            SortBy = "NameEn"
            SortDirection = "DESC"
            PageIndex = 1
            LoadGrid()

        End If
    End Sub

    Protected Sub imgSave_Click(sender As Object, e As System.EventArgs) Handles imgSave.Click
        PageIndex = 1
        LoadGrid()
    End Sub

    Private Sub LoadGrid()

        Dim obj As New VisitService.VisitServiceSoapClient()
        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageReult As VisitService.MessageResultOfVisitorsMaster = obj.VisitorBook_Search(Lang, txtArName.Text, txtEnName.Text, txtmobileno.Text, txtcardno.Text, txtEmail.Text, txtCompany.Text, PageIndex, PageSize, SortBy, SortDirection, RecordCount)
        gvVisit.DataSource = MessageReult.Data
        gvVisit.DataBind()

        PopulatePager(RecordCount)
    End Sub

    Protected Sub gvVisit_RowCommand(sender As Object, e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvVisit.RowCommand
        If e.CommandName = "ViewVisits" Then

            ' Fix: validate CommandArgument is numeric (BookID is always an integer)
            Dim rawBookID As String = CStr(If(e.CommandArgument, ""))
            If String.IsNullOrEmpty(rawBookID) OrElse Not Regex.IsMatch(rawBookID, "^\d+$") Then
                Exit Sub
            End If

            ' Fix: SafeEncode all params in redirect URL
            Dim RedirectUrl As String = "PreviousVisitDetails.aspx?BookID=" & SafeEncode(rawBookID) &
            "&Redirect=VisitorBook" &
            "&NameAr=" & SafeEncode(txtArName.Text) &
            "&NameEn=" & SafeEncode(txtEnName.Text) &
            "&MobileNo=" & SafeEncode(txtmobileno.Text) &
            "&DocumentNo=" & SafeEncode(txtcardno.Text) &
            "&Company=" & SafeEncode(txtCompany.Text) &
            "&Email=" & SafeEncode(txtEmail.Text)
            Response.Redirect(New SecureUrl(RedirectUrl).ToString)
        End If
    End Sub

    ' Helper: null-safe URL encode — accepts Object to handle Nothing, Date, Integer etc.
    Private Function SafeEncode(value As Object) As String
        Return Server.UrlEncode(CStr(If(value, "")))
    End Function


    Protected Sub gvVisit_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvVisit.RowDataBound

        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim img As Image = CType(e.Row.FindControl("imgPhoto"), Image)

            Try
                Dim arr() As Byte = CType(DataBinder.Eval(e.Row.DataItem, "Photo"), Byte())
                If arr IsNot Nothing Then
                    Dim url As String = "data:image/jpeg;base64," + Convert.ToBase64String(arr)
                    img.ImageUrl = url
                Else
                    img.ImageUrl = "../assets/img/profileImg.jpg"
                End If
            Catch ex As Exception
                img.ImageUrl = "../assets/img/profileImg.jpg"
            End Try

        End If
    End Sub

    Protected Sub gvVisit_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvVisit.PageIndexChanging
        PageIndex = e.NewPageIndex
        LoadGrid()
    End Sub



    Protected Sub gvVisit_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvVisit.Sorting
        If SortDirection = "ASC" Then
            SortDirection = "DESC"
        Else
            SortDirection = "ASC"
        End If
        SortBy = e.SortExpression
        LoadGrid()
    End Sub
    Protected Sub gvVisit_DataBound(sender As Object, e As System.EventArgs) Handles gvVisit.DataBound
        SetArrowDirection()
    End Sub
    Private Sub SetArrowDirection()

        If gvVisit.Rows.Count > 0 Then

            Dim img As System.Web.UI.WebControls.Image = New System.Web.UI.WebControls.Image()
            If Not String.IsNullOrEmpty(SortBy) Then
                If SortDirection = "ASC" Then
                    img.ImageUrl = "~/Images/DesignImgs/Asc.png"
                Else
                    img.ImageUrl = "~/Images/DesignImgs/Desc.png"
                End If
                Select Case SortBy
                    Case "NameAr"
                        gvVisit.HeaderRow.Cells(1).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(1).Controls.Add(img)
                    Case "NameEN"
                        gvVisit.HeaderRow.Cells(2).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(2).Controls.Add(img)
                    Case "Sys_Email"
                        gvVisit.HeaderRow.Cells(3).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(3).Controls.Add(img)
                    Case "Sys_MobileNo"
                        gvVisit.HeaderRow.Cells(4).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(4).Controls.Add(img)
                    Case "IDN"
                        gvVisit.HeaderRow.Cells(5).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(5).Controls.Add(img)
                    Case "SponsorName"
                        gvVisit.HeaderRow.Cells(6).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(6).Controls.Add(img)
                End Select
            End If
        End If
    End Sub

    Private Sub PopulatePager(ByVal recordCount As Integer)
        rptPager.DataSource = New Helper().PopulatePager(recordCount, PageSize, PageIndex)
        rptPager.DataBind()
    End Sub

    Private Sub rptPager_ItemCommand(source As Object, e As RepeaterCommandEventArgs) Handles rptPager.ItemCommand
        If e.CommandName = "Paging" Then
            PageIndex = Integer.Parse(e.CommandArgument)
            LoadGrid()
        End If
    End Sub

    Private Sub rptPager_ItemDataBound(sender As Object, e As RepeaterItemEventArgs) Handles rptPager.ItemDataBound
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim scriptMan As ScriptManager = ScriptManager.GetCurrent(Me.Parent.Page)
            Dim btn As LinkButton = CType(e.Item.FindControl("lnkPage"), LinkButton)
            If btn IsNot Nothing Then
                '            {
                'btn.Click += LinkButton1_Click;
                scriptMan.RegisterAsyncPostBackControl(btn)

            End If
        End If
    End Sub

End Class
