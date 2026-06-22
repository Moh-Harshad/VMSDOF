Imports CipherSecurity
Imports SmartV.UTILITIES
Imports System.Data
Imports System.Reflection

Partial Class Visits_PreviousVisitDetails
    Inherits BilingualPage


    Property BookID() As Integer
        Get
            Return ViewState("BookID")
        End Get
        Set(ByVal value As Integer)
            ViewState("BookID") = value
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

    Private Property NameAr() As String
        Get
            Return ViewState("NameAr")
        End Get
        Set(ByVal value As String)
            ViewState("NameAr") = value
        End Set
    End Property

    Private Property NameEn() As String
        Get
            Return ViewState("NameEn")
        End Get
        Set(ByVal value As String)
            ViewState("NameEn") = value
        End Set
    End Property

    Private Property MobileNo() As String
        Get
            Return ViewState("MobileNo")
        End Get
        Set(ByVal value As String)
            ViewState("MobileNo") = value
        End Set
    End Property

    Private Property DocumentNo() As String
        Get
            Return ViewState("DocumentNo")
        End Get
        Set(ByVal value As String)
            ViewState("DocumentNo") = value
        End Set
    End Property

    Private Property Company() As String
        Get
            Return ViewState("Company")
        End Get
        Set(ByVal value As String)
            ViewState("Company") = value
        End Set
    End Property

    Private Property Email() As String
        Get
            Return ViewState("Email")
        End Get
        Set(ByVal value As String)
            ViewState("Email") = value
        End Set
    End Property
    Public Sub LoadData()
        Dim obj As New VisitService.VisitServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageReult As VisitService.MessageResultOfVisitorsBook = obj.GetAllPreviousVisitsForGrid(Lang, BookID, PageIndex, PageSize, SortBy, SortDirection, RecordCount)
        gvVisit.DataSource = MessageReult.Data
        gvVisit.DataBind()

        PopulatePager(RecordCount)

    End Sub

    Protected Sub Visits_PreviousVisitDetails_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        If Not Me.Page.IsPostBack Then
            Dim formID As String = "231"
            If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
                Response.Redirect("~/default/Logout.aspx")
            End If

            If SessionVariables.CultureInfo.Value = "en-US" Then
                Lang = 0
                PageHeader1.HeaderText = "Previous Visit details"
            Else
                Lang = 1
                PageHeader1.HeaderText = "عرض الزيارات السابقة"
            End If

            Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
            If securl("BookID") <> "" Then
                BookID = securl("BookID")
                GetVisitorByBookID(BookID)

                If Not String.IsNullOrEmpty(securl("NameAr")) Then
                    NameAr = securl("NameAr")
                End If

                If Not String.IsNullOrEmpty(securl("NameEn")) Then
                    NameEn = securl("NameEn")
                End If

                If Not String.IsNullOrEmpty(securl("MobileNo")) Then
                    MobileNo = securl("MobileNo")
                End If

                If Not String.IsNullOrEmpty(securl("DocumentNo")) Then
                    DocumentNo = securl("DocumentNo")
                End If

                If Not String.IsNullOrEmpty(securl("Company")) Then
                    Company = securl("Company")
                End If

                If Not String.IsNullOrEmpty(securl("Email")) Then
                    Email = securl("Email")
                End If

                Try
                    PageSize = ConfigurationManager.AppSettings.Get("GridViewPageSize")
                Catch ex As Exception
                    PageSize = 10
                End Try

                SortBy = "Visit_Date"
                SortDirection = "DESC"
                PageIndex = 1
                LoadData()

            End If

            lnkBack.NavigateUrl = New SecureUrl("~/Visits/SearchVisitorsBook.aspx?NameAr=" & NameAr & "&NameEn=" & NameEn & "&MobileNo=" & MobileNo & "&DocumentNo=" & DocumentNo & "&Company=" & Company & "&Email=" & Email).ToString


        End If
    End Sub

    Protected Sub gvVisit_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvVisit.PageIndexChanging
        PageIndex = e.NewPageIndex
        LoadData()
    End Sub

    Protected Sub gvVisit_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvVisit.Sorting
        If SortDirection = "ASC" Then
            SortDirection = "DESC"
        Else
            SortDirection = "ASC"
        End If
        SortBy = e.SortExpression
        LoadData()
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
                    Case "DayName"
                        gvVisit.HeaderRow.Cells(0).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(0).Controls.Add(img)
                    Case "Visit_Date"
                        gvVisit.HeaderRow.Cells(1).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(1).Controls.Add(img)
                    Case "CheckinTime"
                        gvVisit.HeaderRow.Cells(2).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(2).Controls.Add(img)
                    Case "checkoutTime"
                        gvVisit.HeaderRow.Cells(3).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(3).Controls.Add(img)
                    Case "Visit_No"
                        gvVisit.HeaderRow.Cells(4).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(4).Controls.Add(img)
                    Case "Host_UserName"
                        gvVisit.HeaderRow.Cells(5).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(5).Controls.Add(img)
                    Case "SectionName"
                        gvVisit.HeaderRow.Cells(6).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(6).Controls.Add(img)
                    Case "DivisionName"
                        gvVisit.HeaderRow.Cells(7).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(7).Controls.Add(img)
                    Case "BuildingName"
                        gvVisit.HeaderRow.Cells(8).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(8).Controls.Add(img)
                    Case "FloorName"
                        gvVisit.HeaderRow.Cells(9).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(9).Controls.Add(img)
                    Case "RoomName"
                        gvVisit.HeaderRow.Cells(10).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(10).Controls.Add(img)

                End Select
            End If
        End If
    End Sub

    Public Sub GetVisitorByBookID(BookID As Integer)
        Try
            Dim obj As New VisitorService.VisitorServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As VisitorService.MessageResultOfVisitorsBook = obj.GetVisitorBookByID(BookID)
            Dim dt As DataTable = MessageReult.Data
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                lblEnglishName.Text = dt.Rows(0)("NameEN").ToString
                lblArabicName.Text = dt.Rows(0)("NameAr").ToString
                lblEmail.Text = dt.Rows(0)("Sys_Email").ToString
                lblMobNo.Text = dt.Rows(0)("Sys_MobileNo").ToString
                lblCompany.Text = dt.Rows(0)("SponsorName").ToString
                lblDocNo.Text = dt.Rows(0)("IDN").ToString
                lblResidencyNumber.Text = dt.Rows(0)("ResidencyNumber").ToString

                If Lang = 0 Then
                    lblNationality.Text = dt.Rows(0)("NationalityEn").ToString
                    lblDocType.Text = dt.Rows(0)("DocTypeEn").ToString
                Else
                    lblNationality.Text = dt.Rows(0)("NationalityAr").ToString
                    lblDocType.Text = dt.Rows(0)("DocTypeAr").ToString
                End If
                'lblCardNumber.Text = dt.Rows(0)("CardNumber").ToString
                Dim Gender As String = dt.Rows(0)("Sex").ToString
                If Gender.ToLower = "m" Then
                    lblGender.Text = Resources.Strings.Male
                ElseIf Gender.ToLower = "f" Then
                    lblGender.Text = Resources.Strings.Female
                End If

                If Not String.IsNullOrEmpty(dt.Rows(0)("DOB").ToString) Then
                    lblDob.Text = CDate(dt.Rows(0)("DOB").ToString).ToString("dd/MM/yyyy")
                End If

                If Not String.IsNullOrEmpty(dt.Rows(0)("IssueDate").ToString) Then
                    lblDocIssueDate.Text = CDate(dt.Rows(0)("IssueDate").ToString).ToString("dd/MM/yyyy")
                End If

                If Not String.IsNullOrEmpty(dt.Rows(0)("ExpiryDate").ToString) Then
                    lblDocExpiryDate.Text = CDate(dt.Rows(0)("ExpiryDate").ToString).ToString("dd/MM/yyyy")
                End If

                If IsDBNull(dt.Rows(0)("photo")) = False Then
                    imgVisitor.ImageUrl = "data:image/jpeg;base64," + Convert.ToBase64String(dt.Rows(0)("Photo"))
                End If


            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub PopulatePager(ByVal recordCount As Integer)
        rptPager.DataSource = New Helper().PopulatePager(recordCount, PageSize, PageIndex)
        rptPager.DataBind()
    End Sub

    Private Sub rptPager_ItemCommand(source As Object, e As RepeaterCommandEventArgs) Handles rptPager.ItemCommand
        If e.CommandName = "Paging" Then
            PageIndex = Integer.Parse(e.CommandArgument)
            LoadData()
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

    Private Sub gvVisit_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvVisit.RowCommand

        ' Fix: validate CommandArgument before using as AppNo
        Dim rawAppNo As String = CStr(If(e.CommandArgument, ""))
        If String.IsNullOrEmpty(rawAppNo) OrElse Not Regex.IsMatch(rawAppNo, "^[A-Za-z]?\d+$") Then
            Exit Sub
        End If

        If e.CommandName = "Transaction" Then
            LoadVisitorTransactions(rawAppNo)

        ElseIf e.CommandName = "View" Then
            Dim row As GridViewRow = CType(CType(e.CommandSource, ImageButton).NamingContainer, GridViewRow)
            Dim VisitType As Integer = CType(row.FindControl("hfVisitType"), HiddenField).Value

            ' Fix: SafeEncode all params in redirect URL
            Dim RedirectUrl As String = "VisitRequest.aspx?AppNo=" & SafeEncode(rawAppNo) &
            "&Redirect=PreviousVisitDetails" &
            "&BookID=" & SafeEncode(BookID) &
            "&NameAr=" & SafeEncode(NameAr) &
            "&NameEn=" & SafeEncode(NameEn) &
            "&MobileNo=" & SafeEncode(MobileNo) &
            "&DocumentNo=" & SafeEncode(DocumentNo) &
            "&Company=" & SafeEncode(Company) &
            "&Email=" & SafeEncode(Email) &
            "&VisitType=" & SafeEncode(VisitType) &
            "&Type=V"
            Response.Redirect(New SecureUrl(RedirectUrl).ToString)
        End If
    End Sub

    ' Helper: null-safe URL encode — accepts Object to handle Nothing, Date, Integer etc.
    Private Function SafeEncode(value As Object) As String
        Return Server.UrlEncode(CStr(If(value, "")))
    End Function

    Public Sub LoadVisitorTransactions(VisitorID As Long)
        Dim obj As New DashboardService.DashboardServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword


        Dim MessageResult As DashboardService.MessageResultOfDashboard = obj.Visitor_GetTransactions(VisitorID, Lang)
        gvTransaction.DataSource = MessageResult.Data
        gvTransaction.DataBind()
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "VisitorTransactions();", True)
    End Sub


End Class
