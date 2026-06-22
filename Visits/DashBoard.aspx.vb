Imports SmartV.UTILITIES
Imports System.Data
Imports System.IO
Imports System.Reflection
Imports QRCoder
Imports CipherSecurity

Partial Class Visits_DashBoard
    Inherits BilingualPage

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
    Public Property CreatedUserType() As Integer
        Get
            Return ViewState("CreatedUserType")
        End Get
        Set(ByVal value As Integer)
            ViewState("CreatedUserType") = value
        End Set
    End Property
    Public Property VisitorStatus() As Integer
        Get
            Return ViewState("VisitorStatus")
        End Get
        Set(ByVal value As Integer)
            ViewState("VisitorStatus") = value
        End Set
    End Property

    Public Property IsCompanyEmployee() As Integer
        Get
            Return ViewState("IsCompanyEmployee")
        End Get
        Set(ByVal value As Integer)
            ViewState("IsCompanyEmployee") = value
        End Set
    End Property
    Public Property Lang() As Integer
        Get
            Return ViewState("Lang")
        End Get
        Set(ByVal value As Integer)
            ViewState("Lang") = value
        End Set
    End Property
    Private Property Desc() As String
        Get
            Return ViewState("Desc")
        End Get
        Set(ByVal value As String)
            ViewState("Desc") = value
        End Set
    End Property

    Private Property TimeFrom() As String
        Get
            Return ViewState("TimeFrom")
        End Get
        Set(ByVal value As String)
            ViewState("TimeFrom") = value
        End Set
    End Property
    Private Property TimeTo() As String
        Get
            Return ViewState("TimeTo")
        End Get
        Set(ByVal value As String)
            ViewState("TimeTo") = value
        End Set
    End Property
    Private Property VisitorName() As String
        Get
            Return ViewState("VisitorName")
        End Get
        Set(ByVal value As String)
            ViewState("VisitorName") = value
        End Set
    End Property
    Private Property EmpCardNo() As String
        Get
            Return ViewState("EmpCardNo")
        End Get
        Set(ByVal value As String)
            ViewState("EmpCardNo") = value
        End Set
    End Property
    Public Property VisitorID As Long
        Set(value As Long)
            ViewState("VisitorID") = value
        End Set
        Get
            Return ViewState("VisitorID")
        End Get
    End Property
    Public Property BookID As Long
        Set(value As Long)
            ViewState("BookID") = value
        End Set
        Get
            Return ViewState("BookID")
        End Get
    End Property

    Public Property BuildingID As Integer
        Set(value As Integer)
            ViewState("BuildingID") = value
        End Set
        Get
            Return ViewState("BuildingID")
        End Get
    End Property

    Public Property IsVisitorCardPrint As Integer
        Set(value As Integer)
            ViewState("IsVisitorCardPrint") = value
        End Set
        Get
            Return ViewState("IsVisitorCardPrint")
        End Get
    End Property
    Public Property IsVisitorCardUsed As Integer
        Set(value As Integer)
            ViewState("IsVisitorCardUsed") = value
        End Set
        Get
            Return ViewState("IsVisitorCardUsed")
        End Get
    End Property
    Public Property RecordCount() As Integer
        Get
            Return ViewState("RecordCount")
        End Get
        Set(ByVal value As Integer)
            ViewState("RecordCount") = value
        End Set
    End Property
    Public Property QRID() As Integer
        Get
            Return ViewState("QRID")
        End Get
        Set(ByVal value As Integer)
            ViewState("QRID") = value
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
    Public Property VisitDate() As DateTime
        Get
            Return ViewState("VisitDate")
        End Get
        Set(ByVal value As DateTime)
            ViewState("VisitDate") = value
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
    Private Property Email() As String
        Get
            Return ViewState("Email")
        End Get
        Set(ByVal value As String)
            ViewState("Email") = value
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
    Private Property NatID() As Integer
        Get
            Return ViewState("NatID")
        End Get
        Set(ByVal value As Integer)
            ViewState("NatID") = value
        End Set
    End Property

    Public Property IsSecurityApprove() As Integer
        Get
            Return ViewState("IsSecurityApprove")
        End Get
        Set(ByVal value As Integer)
            ViewState("IsSecurityApprove") = value
        End Set
    End Property

    Public Property EnableOtherDocuments() As Integer
        Get
            Return ViewState("EnableOtherDocuments")
        End Get
        Set(ByVal value As Integer)
            ViewState("EnableOtherDocuments") = value
        End Set
    End Property

    Public Property DocumentType() As Integer
        Get
            Return ViewState("DocumentType")
        End Get
        Set(ByVal value As Integer)
            ViewState("DocumentType") = value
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
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Protected Sub Visits_DashBoard_Init(sender As Object, e As System.EventArgs) Handles Me.Init
        If (Not (btnPrint) Is Nothing) Then
            Dim scriptMan As ScriptManager = ScriptManager.GetCurrent(Me)
            scriptMan.RegisterAsyncPostBackControl(btnPrint)
        End If
    End Sub

    Protected Sub Visits_DashBoard_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If SessionVariables.LoginUser.UserType <> 2 Then
                Response.Redirect("~/default/Logout.aspx")
            End If

            Try
                PageSize = ConfigurationManager.AppSettings.Get("GridViewPageSize")
            Catch ex As Exception
                PageSize = 10
            End Try



            If SessionVariables.CultureInfo.Value = "en-US" Then
                Lang = 0
                Desc = "DescEn"
                PageHeader1.HeaderText = "Dashboard for Today : " + Get_day()

                lblPrintTitle.Text = "Visitor Badge"
                lblPrintMsg.Text = "Check In done successfully, Do you want to print Visitor Badge?"
            Else
                Lang = 1
                Desc = "DescAr"
                PageHeader1.HeaderText = "لوحة القيادة لليوم: " + Get_day()

                lblPrintTitle.Text = "بطاقة الزائر"
                lblPrintMsg.Text = "تمت العملية بنجاح, طباعة بطاقة الزائر؟"
            End If

            LoadInfo()

            LoadCompanyGroup()
            ddlCompanyGroup.SelectedValue = SessionVariables.LoginUser.CompanyGrpID
            ddlCompanyGroup.Enabled = False

            GetDashboardRefresh()

            SortBy = "ScheduleFromDate"
            SortDirection = "ASC"
            PageIndex = 1

            Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
            If Not String.IsNullOrEmpty(securl("VisitNo").ToString) Then
                txtVisitNo.Text = securl("VisitNo").ToString
                rblStatus.SelectedValue = -1
            End If

            DashBoardBind()
            txtCardNo.Focus()
        End If
    End Sub
    Function Get_day() As String
        Dim theDate As Date
        theDate = Date.Today
        Dim Day As String
        Day = theDate.DayOfWeek
        If SessionVariables.CultureInfo.Value = "en-US" Then
            If (Day = "0") Then
                Day = "Sunday"
            End If
            If (Day = "1") Then
                Day = "Monday"
            End If
            If (Day = "2") Then
                Day = "Tuesday"
            End If
            If (Day = "3") Then
                Day = "Wednesday"
            End If
            If (Day = "4") Then
                Day = "Thursday"
            End If
            If (Day = "5") Then
                Day = "Friday"
            End If
            If (Day = "6") Then
                Day = "Saturday"
            End If
        Else
            If (Day = "0") Then
                Day = "الأحد"
            End If
            If (Day = "1") Then
                Day = "الإثنين"
            End If
            If (Day = "2") Then
                Day = "الثلاثاء"
            End If
            If (Day = "3") Then
                Day = "الأربعاء"
            End If
            If (Day = "4") Then
                Day = "الخميس"
            End If
            If (Day = "5") Then
                Day = "الجمعة"
            End If
            If (Day = "6") Then
                Day = "السبت"
            End If
        End If


        Get_day = Day + " " + theDate.ToString("dd/MM/yyyy")
    End Function

    Public Sub DashBoardBind()
        Try
            Dim obj As New DashboardService.DashboardServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As DashboardService.MessageResultOfDashboard = obj.GetDashBoardList(txtCardNo.Text, IIf(String.IsNullOrEmpty(txtVisitNo.Text), 0, txtVisitNo.Text), txtIDNo.Text, rblStatus.SelectedValue, txtVisitorName.Text.Trim, txtVisitorEmail.Text.Trim, ddlCompanyGroup.SelectedValue, SessionVariables.LoginUser.ID, Lang, PageIndex, PageSize, SortBy, SortDirection, RecordCount, txtAccessCardNo.Text)
            gvDashBoard.DataSource = MessageResult.Data
            gvDashBoard.DataBind()
            lblLastRefresh.Text = Date.Now.ToString("dd/MM/yyyy")

            PopulatePager(PageIndex)
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "SetCursor();", True)
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf(" \ ") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As System.EventArgs) Handles btnSearch.Click
        DashBoardBind()
    End Sub

    Protected Sub btnSearch2_Click(sender As Object, e As System.EventArgs) Handles btnSearch2.Click
        DashBoardBind()
    End Sub

    Protected Sub gvDashBoard_RowCommand(sender As Object, e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvDashBoard.RowCommand

        Try
            If e.CommandName = "CheckIn" Then
                Dim row As GridViewRow = CType(CType(e.CommandSource, ImageButton).NamingContainer, GridViewRow)
                VisitorID = e.CommandArgument

                IsCompanyEmployee = CInt(CType(row.FindControl("hfIsCompanyEmp"), HiddenField).Value)
                VisitDate = CDate(CType(row.FindControl("hfScheduleFromDate"), HiddenField).Value)
                ' Dim VisitToDate As DateTime = CDate(CType(row.FindControl("hfScheduleToDate"), HiddenField).Value)
                VisitorName = CType(row.FindControl("hfVisitorName"), HiddenField).Value
                QRID = CType(row.FindControl("hfQRID"), HiddenField).Value
                TimeFrom = CType(row.FindControl("hfTimeFrom"), HiddenField).Value
                TimeTo = CType(row.FindControl("hfTimeTo"), HiddenField).Value

                IsVisitorCardPrint = CType(row.FindControl("hfIsVisitorCardPrint"), HiddenField).Value
                IsVisitorCardUsed = CType(row.FindControl("hfIsVisitorCardUsed"), HiddenField).Value
                BuildingID = CType(row.FindControl("hfBuildingID"), HiddenField).Value
                EmpCardNo = CType(row.FindControl("hfEmpCardNo"), HiddenField).Value
                VisitorStatus = CInt(CType(row.FindControl("hfVisitorStatus"), HiddenField).Value)
                BookID = Long.Parse((CType(row.FindControl("hfBookID"), HiddenField).Value))
                CreatedUserType = CInt(CType(row.FindControl("hfCreatedUserType"), HiddenField).Value)

                DocumentNo = CType(row.FindControl("hfDocumentNo"), HiddenField).Value
                Email = CType(row.FindControl("hfEmail"), HiddenField).Value
                MobileNo = CType(row.FindControl("hfMobileNo"), HiddenField).Value
                NatID = CType(row.FindControl("hfNatID"), HiddenField).Value
                IsSecurityApprove = CType(row.FindControl("hfIsSecurityApprove"), HiddenField).Value
                DocumentType = CType(row.FindControl("hfDocumentType"), HiddenField).Value
                EnableOtherDocuments = CType(row.FindControl("hfEnableOtherDocuments"), HiddenField).Value

                Dim VisitCheckIn As DateTime = New DateTime(VisitDate.Year, VisitDate.Month, VisitDate.Day, CDate(TimeFrom).Hour, CDate(TimeFrom).Minute, 0)
                Dim CurrentTime As DateTime = New DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, 0)

                If VisitCheckIn.Ticks > CurrentTime.Ticks Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.CheckInNotAllowEn, Messages.CheckInNotAllowAr), Messages.info, Page)
                    Exit Sub
                End If

                Dim obj As New VisitorService.VisitorServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageReult As VisitorService.MessageResultOfVisitorsDetails = obj.Visitor_CheckBlackList(VisitorID, Email, DocumentNo, MobileNo, NatID)
                If MessageReult.ErrorCode = 0 Then
                    CheckIn()

                ElseIf MessageReult.ErrorCode = 1 Then 'BlackList

                    If SessionVariables.LoginUser.UserType = 2 Then
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "ShowBlackListConfirm('You have watch list visitors, continue?');", True)
                    Else
                        Messages.ShowMessage(IIf(Lang = 0, Messages.WatchListExistEn, Messages.WatchListExistAr), Messages.info, Page)
                    End If

                End If

            ElseIf e.CommandName = "CheckOut" Then
                Dim row As GridViewRow = CType(CType(e.CommandSource, ImageButton).NamingContainer, GridViewRow)
                Dim TransID As Integer = CInt(CType(row.FindControl("hfTransID"), HiddenField).Value)

                Dim obj As New DashboardService.DashboardServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As DashboardService.MessageResultOfDashboard = obj.VisitorCheckOut(TransID, e.CommandArgument, SessionVariables.LoginUser.UsrID)
                If MessageResult.ErrorCode = 0 Then
                    DashBoardBind()
                    Messages.ShowMessage("Check-out done", Messages.success, Me)
                Else
                    Messages.ShowMessage("Error in check-out", Messages.err, Me)
                End If

            ElseIf e.CommandName = "Print" Then
                'Dim MessageResultPrint As VisitorService.MessageResultOfVisitorsDetails = New VisitorService.VisitorServiceSoapClient().VisitorPrint(e.CommandArgument)
                'If MessageResultPrint.Data IsNot Nothing AndAlso MessageResultPrint.Data.Rows.Count > 0 Then
                '    VisitorID = e.CommandArgument
                '    Visitor_GetDataForPrint()
                'End If

                Dim url As String = New SecureUrl("../Visits/CardPrint.aspx?VisitorID=" & e.CommandArgument).ToString
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "PrintCard('" & url & "');", True)

            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf(" \ ") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Protected Sub gvDashBoard_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvDashBoard.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Try
                If CBool(DataBinder.Eval(e.Row.DataItem, "IsBlackList").ToString) = True Then
                    e.Row.CssClass = "blacklist-block"
                End If
                ' Dim IsCompanyEmployee As Integer = DataBinder.Eval(e.Row.DataItem, "IsCompanyEmployee").ToString


                Dim Status As Integer = DataBinder.Eval(e.Row.DataItem, "Status").ToString
                Dim ScheduleFromDate As DateTime = DataBinder.Eval(e.Row.DataItem, "ScheduleFromDate").ToString

                If Status = 0 Then
                    If ScheduleFromDate < DateTime.Now Then
                        e.Row.BackColor = GetColor("#e0ecfc")
                    Else
                        e.Row.BackColor = Drawing.Color.White
                    End If

                ElseIf Status = 1 Then
                    e.Row.BackColor = GetColor("#ffeeed")
                    CType(e.Row.FindControl("btnCheckIn"), ImageButton).Visible = False

                    Dim IsCheckOutIntegration As Integer = DataBinder.Eval(e.Row.DataItem, "IsCheckOutIntegration").ToString
                    If IsCheckOutIntegration = 1 Then
                        CType(e.Row.FindControl("btnCheckOut"), ImageButton).Visible = True
                    End If

                    Dim VisitorCardPrint As Integer = DataBinder.Eval(e.Row.DataItem, "IsVisitorCardPrint").ToString
                    If VisitorCardPrint = 1 Then
                        CType(e.Row.FindControl("btnPrint"), ImageButton).Visible = True
                    End If

                ElseIf Status = 2 Then
                    e.Row.BackColor = GetColor("#f3ffee")
                    CType(e.Row.FindControl("btnCheckIn"), ImageButton).Visible = False
                    CType(e.Row.FindControl("btnCheckOut"), ImageButton).Visible = False
                End If

                If IsDBNull(DataBinder.Eval(e.Row.DataItem, "Photo")) Then
                    CType(e.Row.FindControl("imgVisitor"), Image).ImageUrl = "../Assets/img/profileImg.jpg"
                Else
                    CType(e.Row.FindControl("imgVisitor"), Image).ImageUrl = "data:image/jpeg;base64," & Convert.ToBase64String(DataBinder.Eval(e.Row.DataItem, "Photo"))
                End If

            Catch ex As Exception
                CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            End Try

        End If
    End Sub
    Public Function GetColor(Hex As String) As Drawing.Color
        Return Drawing.ColorTranslator.FromHtml(Hex)
    End Function

    Protected Sub rblRefreshTime_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles rblRefreshTime.SelectedIndexChanged
        Dim DashboardRefresh As New HttpCookie("ADNOCDashboardRefresh")
        DashboardRefresh.Value = rblRefreshTime.SelectedItem.Value
        'DashboardRefresh.Expires = DateTime.Now.AddYears(1)
        Response.Cookies.Add(DashboardRefresh)
        'ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "PageRefresh();", True)
    End Sub
    Public Sub GetDashboardRefresh()
        If Not Request.Cookies("ADNOCDashboardRefresh") Is Nothing Then
            rblRefreshTime.SelectedValue = Request.Cookies("ADNOCDashboardRefresh").Value
        Else
            rblRefreshTime.SelectedValue = 10
        End If

    End Sub


    Protected Sub btnRefresh_Click(sender As Object, e As System.Web.UI.ImageClickEventArgs) Handles btnRefresh.Click
        DashBoardBind()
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
        DashBoardBind()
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

    Protected Sub btnPrint_Click(sender As Object, e As System.EventArgs) Handles btnPrint.Click
        Dim url As String = New SecureUrl("../Visits/CardPrint.aspx?VisitorID=" & VisitorID).ToString
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "PrintCard('" & url & "');", True)
    End Sub

    Protected Sub gvDashBoard_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvDashBoard.Sorting
        If SortDirection = "ASC" Then
            SortDirection = "DESC"
        Else
            SortDirection = "ASC"
        End If
        SortBy = e.SortExpression
        DashBoardBind()
    End Sub
    'Protected Sub gvDashBoard_DataBound(sender As Object, e As System.EventArgs) Handles gvDashBoard.DataBound
    '    SetArrowDirection()
    'End Sub
    Private Sub SetArrowDirection()
        Dim img As System.Web.UI.WebControls.Image = New System.Web.UI.WebControls.Image()
        If Not String.IsNullOrEmpty(SortBy) Then
            If SortDirection = "ASC" Then
                img.ImageUrl = "~/Images/DesignImgs/Asc.png"
            Else
                img.ImageUrl = "~/Images/DesignImgs/Desc.png"
            End If
            Select Case SortBy
                Case "Visit_No"
                    gvDashBoard.HeaderRow.Cells(1).Controls.Add(New LiteralControl(" "))
                    gvDashBoard.HeaderRow.Cells(1).Controls.Add(img)
                Case "VisitorName"
                    gvDashBoard.HeaderRow.Cells(2).Controls.Add(New LiteralControl(" "))
                    gvDashBoard.HeaderRow.Cells(2).Controls.Add(img)
                Case "Email"
                    gvDashBoard.HeaderRow.Cells(3).Controls.Add(New LiteralControl(" "))
                    gvDashBoard.HeaderRow.Cells(3).Controls.Add(img)
                Case "DocumentNo"
                    gvDashBoard.HeaderRow.Cells(4).Controls.Add(New LiteralControl(" "))
                    gvDashBoard.HeaderRow.Cells(4).Controls.Add(img)
                Case "ScheduleFromDate"
                    gvDashBoard.HeaderRow.Cells(5).Controls.Add(New LiteralControl(" "))
                    gvDashBoard.HeaderRow.Cells(5).Controls.Add(img)
                Case "VisitStartTime"
                    gvDashBoard.HeaderRow.Cells(6).Controls.Add(New LiteralControl(" "))
                    gvDashBoard.HeaderRow.Cells(6).Controls.Add(img)
                Case "VisitEndTime"
                    gvDashBoard.HeaderRow.Cells(7).Controls.Add(New LiteralControl(" "))
                    gvDashBoard.HeaderRow.Cells(7).Controls.Add(img)
                Case "CheckIn"
                    gvDashBoard.HeaderRow.Cells(8).Controls.Add(New LiteralControl(" "))
                    gvDashBoard.HeaderRow.Cells(8).Controls.Add(img)
                Case "CheckOut"
                    gvDashBoard.HeaderRow.Cells(9).Controls.Add(New LiteralControl(" "))
                    gvDashBoard.HeaderRow.Cells(9).Controls.Add(img)
            End Select
        End If
    End Sub


    Public Sub EmployeeCheckIn()
        Try
            Dim obj As New DashboardService.DashboardServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As DashboardService.MessageResultOfDashboard = obj.EmployeeCheckIn(VisitorID, EmpCardNo, VisitDate, SessionVariables.LoginUser.UsrID, IsVisitorCardUsed, txtAccessCardNoInsert.Text, BuildingID)
            If MessageResult.ErrorCode = 0 Then
                Dim helper As New Helper()
                helper.AccessControlIntegration(0, "", 1, VisitorID, 0)

                If IsVisitorCardPrint = 1 Then
                    Visitor_GetDataForPrint()
                End If



                DashBoardBind()
                'Dim url As String = New SecureUrl("../Handler/VisitorCard.ashx?VisitorID=" & e.CommandArgument).ToString
                'ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "PrintCard('" & url & "');", True)

            ElseIf MessageResult.ErrorCode = -2 Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.CheckInAlreadyDoneEn, Messages.CheckInAlreadyDoneAr), Messages.info, Me)

            ElseIf MessageResult.ErrorCode = -4 Then
                Messages.ShowMessage("Access Card No is used by other visitor, please use different Access Card No", Messages.info, Me.Page)

            ElseIf MessageResult.ErrorCode = -5 Then
                Messages.ShowMessage("Access Card No Is Required", Messages.info, Me.Page)

            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.CheckInErrorEn, Messages.CheckInErrorAr), Messages.err, Me)
            End If

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            Messages.ShowMessage(IIf(Lang = 0, Messages.CheckInErrorEn, Messages.CheckInErrorAr), Messages.err, Me)
        End Try
    End Sub

    Public Sub PrevisitorCheckIn()
        Try
            Dim obj As New DashboardService.DashboardServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As DashboardService.MessageResultOfDashboard = obj.PreVisitorCheckIn(VisitorID, BookID, SessionVariables.LoginUser.UsrID, BuildingID, txtAccessCardNoInsert.Text)
            If MessageResult.ErrorCode = 0 Then

                Dim helper As New Helper()
                helper.AccessControlIntegration(0, "", 1, VisitorID, 0)

                If IsVisitorCardPrint = 1 Then
                    'Dim MessageResultPrint As VisitorService.MessageResultOfVisitorsDetails = New VisitorService.VisitorServiceSoapClient().VisitorPrint(VisitorID)
                    'Visitor_GetDataForPrint()

                    Dim url As String = New SecureUrl("../Visits/CardPrint.aspx?VisitorID=" & VisitorID).ToString
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "PrintCard('" & url & "');", True)
                End If


                'Dim url As String = New SecureUrl("../Handler/VisitorCard.ashx?VisitorID=" & e.CommandArgument).ToString
                'ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "PrintCard('" & url & "');", True)
                DashBoardBind()


            ElseIf MessageResult.ErrorCode = -2 Then
                Response.Redirect(New SecureUrl("../Visits/DashboardCheckIn.aspx?VisitorID=" & VisitorID & "&BookID=" & BookID & "&TimeFrom=" & TimeFrom & "&TimeTo=" & TimeTo & "&QRID=" & QRID & "&IsVisitorCardPrint=" & IsVisitorCardPrint & "&IsVisitorCardUsed=" & IsVisitorCardUsed & "&BuildingID=" & BuildingID).ToString, False)

            ElseIf MessageResult.ErrorCode = -3 Then
                Messages.ShowMessage("Can not complete this action, Please review the administrator", Messages.info, Me.Page)

            ElseIf MessageResult.ErrorCode = -4 Then
                Messages.ShowMessage("Access Card No is used by other visitor, please use different Access Card No", Messages.info, Me.Page)

            ElseIf MessageResult.ErrorCode = -5 Then
                Messages.ShowMessage("Access Card No Is Required", Messages.info, Me.Page)

            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.CheckInErrorEn, Messages.CheckInErrorAr), Messages.err, Me.Page)
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            Messages.ShowMessage(IIf(Lang = 0, Messages.CheckInErrorEn, Messages.CheckInErrorAr), Messages.err, Me.Page)
        End Try
    End Sub

    Private Sub btnAccessCardNo_Click(sender As Object, e As EventArgs) Handles btnAccessCardNo.Click
        If hfCheckInType.Value = 1 Then
            EmployeeCheckIn()

        ElseIf hfCheckInType.Value = 2 Then
            PrevisitorCheckIn()

        End If
        txtAccessCardNoInsert.Text = ""
        hfCheckInType.Value = ""
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "HideAccessCardDialog();", True)
    End Sub

    Public Sub CheckIn()
        Try


            'If IsCompanyEmployee = 1 Then

            '    If IsVisitorCardUsed = 1 Then
            '        hfCheckInType.Value = 1
            '        ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "OpenAccessCardDialog();", True)
            '    Else
            '        EmployeeCheckIn()
            '    End If


            'Else


            If VisitorStatus = 1 Then
                If BookID > 0 Then
                    If EnableOtherDocuments = 0 And DocumentType >= 3 And IsSecurityApprove = 0 Then
                        Response.Redirect(New SecureUrl("../Visits/DashboardCheckIn.aspx?VisitorID=" & VisitorID & "&BookID=" & BookID & "&TimeFrom=" & TimeFrom & "&TimeTo=" & TimeTo & "&QRID=" & QRID & "&IsVisitorCardPrint=" & IsVisitorCardPrint & "&IsVisitorCardUsed=" & IsVisitorCardUsed & "&BuildingID=" & BuildingID).ToString, False)
                    Else
                        If IsVisitorCardUsed = 1 Then
                            hfCheckInType.Value = 2
                            'ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "OpenAccessCardDialog();", True)
                            Response.Redirect(New SecureUrl("../Visits/DashboardCheckIn.aspx?VisitorID=" & VisitorID & "&BookID=" & BookID & "&TimeFrom=" & TimeFrom & "&TimeTo=" & TimeTo & "&QRID=" & QRID & "&IsVisitorCardPrint=" & IsVisitorCardPrint & "&IsVisitorCardUsed=" & IsVisitorCardUsed & "&BuildingID=" & BuildingID).ToString, False)
                        Else
                            PrevisitorCheckIn()

                        End If
                    End If
                Else

                    'If CreatedUserType = 2 And BookID > 0 Then
                    '    hfCheckInType.Value = 2
                    '    ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "OpenAccessCardDialog();", True)

                    'Else
                    Response.Redirect(New SecureUrl("../Visits/DashboardCheckIn.aspx?VisitorID=" & VisitorID & "&BookID=" & BookID & "&TimeFrom=" + TimeFrom + "&TimeTo=" & TimeTo & "&QRID=" & QRID & "&IsVisitorCardPrint=" & IsVisitorCardPrint & "&IsVisitorCardUsed=" & IsVisitorCardUsed & "&BuildingID=" & BuildingID).ToString, False)

                    'End If
                End If

            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.VisitorNotActiveEn, Messages.VisitorNotActiveAr), Messages.info, Me.Page)
            End If
            ' End If

            LoadInfo()

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Private Sub btnCheckIn_Click(sender As Object, e As EventArgs) Handles btnCheckIn.Click
        CheckIn()
    End Sub
    Public Sub Visitor_GetDataForPrint()
        Try
            Dim obj As New VisitorService.VisitorServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResultPrint As VisitorService.MessageResultOfVisitorsDetails = obj.VisitorPrint(VisitorID)
            If MessageResultPrint.Data IsNot Nothing AndAlso MessageResultPrint.Data.Rows.Count > 0 Then
                Dim dt As DataTable = MessageResultPrint.Data
                lblPrintVisitorName.Text = dt(0)("VisitorName").ToString
                lblPrintHost.Text = dt(0)("HostName").ToString
                lblPrintCompany.Text = dt(0)("CompanyName").ToString
                lblPrintFloor.Text = dt(0)("FloorName").ToString
                lblPrintVisitDate.Text = CDate(dt(0)("VisitDate").ToString).ToString("dd-MM-yyyy")
                lblPrintVisitTimeFrom.Text = CDate(dt(0)("Appt_ArrivalTime").ToString).ToString("HH:mm")
                lblPrintVisitTimeTo.Text = CDate(dt(0)("Appt_DepartureTime").ToString).ToString("HH:mm")
                lblPrintVisitorID.Text = dt(0)("QRID").ToString
                imgQR.ImageUrl = "data:image/png;base64," & New Helper().GenerateQr(VisitorID, dt(0)("QRID").ToString)
                lblGroupNameAr.Text = dt(0)("GroupNameAr").ToString
                lblGroupNameEn.Text = dt(0)("GroupNameEn").ToString
                If Not IsDBNull(dt(0)("HeaderImage")) Then
                    imgClient.ImageUrl = "data:image/jpeg;base64," & Convert.ToBase64String(dt(0)("HeaderImage"))
                End If
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "OpenPrintDialog();", True)
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Protected Sub LoadInfo()
        lblExpected.Text = 0
        lblCheckIn.Text = 0
        lblCheckOut.Text = 0
        lblVip.Text = 0
        lblTotalVisitor.Text = 0
        ' Dim MessageReult As SysUsersService.MessageResultOfSYSUsers = New SysUsersService.SysUsersServiceSoapClient().GetVisitSummary(SessionVariables.LoginUser.ID)
        Try

            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As SysUsersService.MessageResultOfSYSUsers = obj.GetVisitSummaryWLocation(SessionVariables.LoginUser.ID, SessionVariables.LoginUser.BuildingID)
            Dim Data As DataTable = MessageReult.Data
            If Data IsNot Nothing AndAlso Data.Rows.Count > 0 Then
                lblExpected.Text = Data.Rows(0)("Expected")
                lblCheckIn.Text = Data.Rows(0)("CheckedIn")
                lblCheckOut.Text = Data.Rows(0)("CheckedOut")
            End If
            lblTotalVisitor.Text = Convert.ToInt32(lblExpected.Text) + Convert.ToInt32(lblCheckIn.Text) + Convert.ToInt32(lblCheckOut.Text)
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As SysUsersService.MessageResultOfSYSUsers = obj.VipVisitSummary(SessionVariables.LoginUser.ID, SessionVariables.LoginUser.BuildingID)
            Dim Data As DataTable = MessageReult.Data
            If Data IsNot Nothing AndAlso Data.Rows.Count > 0 Then
                lblVip.Text = Data.Rows(0)("VipTotal")
            End If
            lblTotalVisitor.Text = Convert.ToInt32(lblTotalVisitor.Text) + Convert.ToInt32(lblVip.Text)
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

End Class
