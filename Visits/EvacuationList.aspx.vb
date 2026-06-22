
Imports System.Data
Imports System.IO
Imports System.Reflection
Imports ClosedXML.Excel
Imports SmartV.UTILITIES

Partial Class Visits_EvacuationList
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
    Public Property Lang() As Integer
        Get
            Return ViewState("Lang")
        End Get
        Set(ByVal value As Integer)
            ViewState("Lang") = value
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

    Private Sub LoadBuildings()
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpBuildings = obj.GetBuildingsByCompanyGroupID(Lang, ddlCompanyGroup.SelectedValue)
            ddlBuilding.Items.Clear()
            ddlBuilding.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            If ddlCompanyGroup.SelectedValue > 0 Then
                ddlBuilding.DataTextField = "BuildingName"
                ddlBuilding.DataValueField = "BuildingID"
                ddlBuilding.DataSource = MessageResult.Data
                ddlBuilding.DataBind()
            End If


        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Public Sub LoadFloors()
        Try
            ddlFloor.Items.Clear()
            ddlFloor.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            If ddlBuilding.SelectedValue > 0 Then
                Dim obj As New LookupService.LookupServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As LookupService.MessageResultOfLkpFloors = obj.GetFloorByBuildingID(ddlBuilding.SelectedValue, 1, SessionVariables.LoginUser.ID, Lang)
                ddlFloor.DataTextField = "FloorName"
                ddlFloor.DataValueField = "FloorID"
                ddlFloor.DataSource = MessageResult.list
                ddlFloor.DataBind()
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
    Public Sub LoadSections()
        Try

            ddlSection.Items.Clear()
            ddlSection.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            If ddlCompanyGroup.SelectedValue > 0 Then
                Dim obj As New LookupService.LookupServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As LookupService.MessageResultOfLkpSections = obj.GetSectionsByCompanyGroupID(ddlCompanyGroup.SelectedValue, Lang)

                ddlSection.DataTextField = "SectionName"
                ddlSection.DataValueField = "SectionID"
                ddlSection.DataSource = MessageResult.Data
                ddlSection.DataBind()
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    Public Sub LoadDivisions()
        Try
            ddlDivisions.Items.Clear()
            ddlDivisions.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            If ddlSection.SelectedValue > 0 Then
                Dim obj As New LookupService.LookupServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As LookupService.MessageResultOfLkpDivisions = obj.GetBySectionID(ddlSection.SelectedValue, 1)
                ddlDivisions.DataTextField = "DescEn"
                ddlDivisions.DataValueField = "DivisionID"
                ddlDivisions.DataSource = MessageResult.list
                ddlDivisions.DataBind()
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Visits_EvacuationList_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim formID As String = "259"

            If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
                Response.Redirect("~/default/Logout.aspx", False)
            End If

            If SessionVariables.CultureInfo.Value = "en-US" Then
                Lang = 0
                PageHeader1.HeaderText = "Evacuation list for Today: " + Get_day()

            Else
                Lang = 1
                PageHeader1.HeaderText = "قائمة الاخلاء لليوم: " + Get_day()

            End If

            Try
                PageSize = ConfigurationManager.AppSettings.Get("GridViewPageSize")
            Catch ex As Exception
                PageSize = 10
            End Try

            LoadCompanyGroup()
            LoadBuildings()
            LoadFloors()
            LoadSections()
            LoadDivisions()

            PageIndex = 1
            DashBoardBind()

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

    Private Sub ddlCompanyGroup_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCompanyGroup.SelectedIndexChanged
        LoadBuildings()
        LoadFloors()
        LoadSections()
        LoadDivisions()
        txtHost.Text = ""
        hfHostID.Value = "0"
    End Sub

    Private Sub ddlBuilding_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlBuilding.SelectedIndexChanged
        LoadFloors()
        txtHost.Text = ""
        hfHostID.Value = "0"
    End Sub

    Private Sub ddlSection_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlSection.SelectedIndexChanged
        LoadDivisions()
        txtHost.Text = ""
        hfHostID.Value = "0"
    End Sub

    Private Sub ddlDivisions_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlDivisions.SelectedIndexChanged
        txtHost.Text = ""
        hfHostID.Value = "0"
    End Sub
    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        DashBoardBind()
    End Sub

    Public Sub DashBoardBind()
        Try
            Dim obj As New DashboardService.DashboardServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As DashboardService.MessageResultOfDashboard = obj.GetEvacuationList(ddlVisitorStatus.SelectedValue, ddlCompanyGroup.SelectedValue, ddlBuilding.SelectedValue, ddlFloor.SelectedValue, ddlSection.SelectedValue, ddlDivisions.SelectedValue, CInt(hfHostID.Value), txtVisitorName.Text, txtVisitorEmail.Text, txtIDNo.Text, txtCardNo.Text, IIf(String.IsNullOrEmpty(txtVisitNo.Text), 0, txtVisitNo), txtAccessCardNo.Text, PageIndex, PageSize, SortBy, SortDirection, Lang, RecordCount)
            gvEvacuation.DataSource = MessageResult.Data
            gvEvacuation.DataBind()

            PopulatePager(PageIndex)
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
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

    Private Sub gvEvacuation_Sorting(sender As Object, e As GridViewSortEventArgs) Handles gvEvacuation.Sorting
        If SortDirection = "ASC" Then
            SortDirection = "DESC"
        Else
            SortDirection = "ASC"
        End If
        SortBy = e.SortExpression
        DashBoardBind()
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
                Case "Visit_No"
                    gvEvacuation.HeaderRow.Cells(0).Controls.Add(New LiteralControl(" "))
                    gvEvacuation.HeaderRow.Cells(0).Controls.Add(img)
                Case "VisitorName"
                    gvEvacuation.HeaderRow.Cells(1).Controls.Add(New LiteralControl(" "))
                    gvEvacuation.HeaderRow.Cells(1).Controls.Add(img)
                Case "Email"
                    gvEvacuation.HeaderRow.Cells(2).Controls.Add(New LiteralControl(" "))
                    gvEvacuation.HeaderRow.Cells(2).Controls.Add(img)
                Case "MobileNo"
                    gvEvacuation.HeaderRow.Cells(3).Controls.Add(New LiteralControl(" "))
                    gvEvacuation.HeaderRow.Cells(3).Controls.Add(img)
                Case "DocumentNo"
                    gvEvacuation.HeaderRow.Cells(4).Controls.Add(New LiteralControl(" "))
                    gvEvacuation.HeaderRow.Cells(4).Controls.Add(img)
                Case "CompanyName"
                    gvEvacuation.HeaderRow.Cells(5).Controls.Add(New LiteralControl(" "))
                    gvEvacuation.HeaderRow.Cells(5).Controls.Add(img)
                Case "Host_UserName"
                    gvEvacuation.HeaderRow.Cells(6).Controls.Add(New LiteralControl(" "))
                    gvEvacuation.HeaderRow.Cells(6).Controls.Add(img)
                Case "FloorName"
                    gvEvacuation.HeaderRow.Cells(7).Controls.Add(New LiteralControl(" "))
                    gvEvacuation.HeaderRow.Cells(7).Controls.Add(img)
                Case "AdnocGroupName"
                    gvEvacuation.HeaderRow.Cells(8).Controls.Add(New LiteralControl(" "))
                    gvEvacuation.HeaderRow.Cells(8).Controls.Add(img)
                Case "Schedule_From_Date"
                    gvEvacuation.HeaderRow.Cells(9).Controls.Add(New LiteralControl(" "))
                    gvEvacuation.HeaderRow.Cells(9).Controls.Add(img)
                Case "Appt_ArrivalTime"
                    gvEvacuation.HeaderRow.Cells(10).Controls.Add(New LiteralControl(" "))
                    gvEvacuation.HeaderRow.Cells(10).Controls.Add(img)
                Case "Appt_DepartureTime"
                    gvEvacuation.HeaderRow.Cells(11).Controls.Add(New LiteralControl(" "))
                    gvEvacuation.HeaderRow.Cells(11).Controls.Add(img)
                Case "CheckIn_DateTime"
                    gvEvacuation.HeaderRow.Cells(12).Controls.Add(New LiteralControl(" "))
                    gvEvacuation.HeaderRow.Cells(12).Controls.Add(img)
                Case "CheckOut_DateTime"
                    gvEvacuation.HeaderRow.Cells(13).Controls.Add(New LiteralControl(" "))
                    gvEvacuation.HeaderRow.Cells(13).Controls.Add(img)
            End Select
        End If
    End Sub

    Private Sub gvEvacuation_DataBound(sender As Object, e As EventArgs) Handles gvEvacuation.DataBound
        SetArrowDirection()
    End Sub

    Private Sub gvEvacuation_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvEvacuation.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Try

                Dim Status As Integer = DataBinder.Eval(e.Row.DataItem, "StatusID").ToString
                Dim ScheduleFromDate As DateTime = DataBinder.Eval(e.Row.DataItem, "Schedule_From_Date").ToString

                If Status = 0 Then
                    If ScheduleFromDate < DateTime.Now Then
                        e.Row.BackColor = GetColor("#e0ecfc")
                    Else
                        e.Row.BackColor = Drawing.Color.White
                    End If

                ElseIf Status = 1 Then
                    e.Row.BackColor = GetColor("#ffeeed")

                ElseIf Status = 2 Then
                    e.Row.BackColor = GetColor("#f3ffee")

                End If

                If IsDBNull(DataBinder.Eval(e.Row.DataItem, "OrginalImage")) Then
                    CType(e.Row.FindControl("imgVisitor"), Image).ImageUrl = "../Assets/img/profileImg.jpg"
                Else
                    CType(e.Row.FindControl("imgVisitor"), Image).ImageUrl = "data:image/jpeg;base64," & Convert.ToBase64String(DataBinder.Eval(e.Row.DataItem, "OrginalImage"))
                End If

            Catch ex As Exception
                CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            End Try

        End If
    End Sub
    Public Function GetColor(Hex As String) As Drawing.Color
        Return Drawing.ColorTranslator.FromHtml(Hex)
    End Function

    Private Sub btnExcel_Click(sender As Object, e As EventArgs) Handles btnExcel.Click
        Try
            Dim obj As New DashboardService.DashboardServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As DashboardService.MessageResultOfDashboard = obj.PrintEvacuationList(ddlVisitorStatus.SelectedValue, ddlCompanyGroup.SelectedValue, ddlBuilding.SelectedValue, ddlFloor.SelectedValue, ddlSection.SelectedValue, ddlDivisions.SelectedValue, CInt(hfHostID.Value), txtVisitorName.Text, txtVisitorEmail.Text, txtIDNo.Text, txtCardNo.Text, IIf(String.IsNullOrEmpty(txtVisitNo.Text), 0, txtVisitNo), txtAccessCardNo.Text, Lang)
            If MessageResult.Data IsNot Nothing AndAlso MessageResult.Data.Rows.Count > 0 Then
                Dim dt As DataTable = MessageResult.Data
                dt.Columns.Remove("VisitorID")
                dt.Columns.Remove("BuildingID")

                Using wb As New XLWorkbook()
                    Using fs As New MemoryStream

                        wb.Worksheets.Add(dt, "DataTable")
                        fs.Position = 0
                        wb.SaveAs(fs)
                        Response.Clear()
                        Response.Buffer = True
                        Response.AddHeader("content-disposition", "attachment; filename=EvacuationList" & DateTime.Now.ToShortDateString & ".xlsx")
                        Response.ContentType = "application/vnd.ms-excel"
                        Response.BinaryWrite(fs.ToArray())
                        Response.Flush()
                        Response.SuppressContent = True
                        ApplicationInstance.CompleteRequest()

                    End Using

                End Using
            Else
                Messages.ShowMessage(Resources.Strings.NoData, Messages.info, Page)
            End If


        Catch ex As Exception
            Messages.ShowMessage(IIf(Lang = 0, Messages.AppProcessErrorEn, Messages.AppProcessErrorAr), Messages.err, Page)
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub btnNotification_Click(sender As Object, e As EventArgs) Handles btnNotification.Click
        Try
            Dim obj As New DashboardService.DashboardServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As DashboardService.MessageResultOfDashboard = obj.EvacuationNotificationSend(ddlVisitorStatus.SelectedValue, ddlCompanyGroup.SelectedValue, ddlBuilding.SelectedValue, ddlFloor.SelectedValue, ddlSection.SelectedValue, ddlDivisions.SelectedValue, CInt(hfHostID.Value), txtVisitorName.Text, txtVisitorEmail.Text, txtIDNo.Text, txtCardNo.Text, IIf(String.IsNullOrEmpty(txtVisitNo.Text), 0, txtVisitNo), txtAccessCardNo.Text, 9, 1)
            If MessageResult.ErrorCode = 0 Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.EvacuationNotificationEn, Messages.EvacuationNotificationAr), Messages.success, Page)

                'ElseIf MessageResult.ErrorCode = 1 Then
                '    Messages.ShowMessage(IIf(Lang = 0, Messages.EvacuationNotificationEn, Messages.EvacuationNotificationAr), Messages.info, Page)

            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.AppProcessErrorEn, Messages.AppProcessErrorAr), Messages.err, Page)
            End If

        Catch ex As Exception
            Messages.ShowMessage(IIf(Lang = 0, Messages.AppProcessErrorEn, Messages.AppProcessErrorAr), Messages.err, Page)
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
End Class
