
Imports System.Data
Imports System.Reflection
Imports CipherSecurity
Imports SmartV.UTILITIES

Partial Class VIP_Dashboard
    Inherits BilingualPage

    Property VisitorID() As Int64
        Get
            Return ViewState("VisitorID")
        End Get
        Set(ByVal value As Int64)
            ViewState("VisitorID") = value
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
    Private Sub VIP_Dashboard_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim formID As String = "262"

            If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
                Response.Redirect("~/default/Logout.aspx", False)
            End If

            If SessionVariables.CultureInfo.Value = "en-US" Then
                Lang = 0
                VisitsTitle.HeaderText = "Dashboard - VIP"
            Else
                Lang = 1
                VisitsTitle.HeaderText = "لوحة القيادة- كبار الزوار"
            End If

            Try
                PageSize = ConfigurationManager.AppSettings.Get("GridViewPageSize")
            Catch ex As Exception
                PageSize = 10
            End Try

            SortBy = "ArrivalDate"
            SortDirection = "ASC"
            PageIndex = 1

            'LoadBuildings()
            'If SessionVariables.LoginUser.CompanyGrpID > 0 Then
            '    ddlBuildings.SelectedValue = SessionVariables.LoginUser.CompanyGrpID
            'End If

            'txtVisitDateFrom.DbSelectedDate = DateTime.Now
            'txtVisitDateTo.DbSelectedDate = DateTime.Now

            DashBoardBind()

        End If
    End Sub
    'Public Sub LoadBuildings()
    '    Try

    '        ddlBuildings.Items.Clear()
    '        ddlBuildings.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
    '        Dim MessageResult As LookupService.MessageResultOfLkpBuildings = New LookupService.LookupServiceSoapClient().GetBuildingsByCompanyGroupID(Lang, SessionVariables.LoginUser.CompanyGrpID)
    '        ddlBuildings.DataTextField = "BuildingName"
    '        ddlBuildings.DataValueField = "BuildingID"
    '        ddlBuildings.DataSource = MessageResult.Data
    '        ddlBuildings.DataBind()
    '    Catch ex As Exception
    '        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
    '    End Try

    'End Sub
    Public Sub DashBoardBind()
        Dim QRID As Integer = 0
        'Try
        If Not String.IsNullOrEmpty(txtQRID.Text) Then
            QRID = txtQRID.Text
        End If
        'Catch ex As Exception
        '    Messages.ShowMessage(IIf(Lang = 0, Messages.WrongQrEn, Messages.WrongQrAr), Messages.err, Page)
        'End Try
        Dim obj As New DashboardService.DashboardServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As DashboardService.MessageResultOfDashboard = obj.VIP_Dashboard_Search(1, SessionVariables.LoginUser.BuildingID, hfHostID.Value, DateTime.Now, DateTime.Now, "", txtVisitorName.Text, txtCompany.Text, txtPhoneNo.Text, SessionVariables.LoginUser.ID, PageIndex, PageSize, SortBy, SortDirection, RecordCount, Lang, QRID, txtAccessCardNo.Text)
        gvDashBoard.DataSource = MessageResult.Data
        gvDashBoard.DataBind()
        lblLastRefresh.Text = Date.Now.ToString("dd/MM/yyyy")

        PopulatePager(RecordCount)
    End Sub

    Private Sub PopulatePager(ByVal recordCount As Integer)
        rptPager.DataSource = New Helper().PopulatePager(recordCount, PageSize, PageIndex)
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
    Protected Sub gvDashBoard_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvDashBoard.Sorting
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
                Case "Name"
                    gvDashBoard.HeaderRow.Cells(0).Controls.Add(New LiteralControl(" "))
                    gvDashBoard.HeaderRow.Cells(0).Controls.Add(img)

                Case "HostFullName"
                    gvDashBoard.HeaderRow.Cells(1).Controls.Add(New LiteralControl(" "))
                    gvDashBoard.HeaderRow.Cells(1).Controls.Add(img)

                Case "FocalPointName"
                    gvDashBoard.HeaderRow.Cells(2).Controls.Add(New LiteralControl(" "))
                    gvDashBoard.HeaderRow.Cells(2).Controls.Add(img)

                Case "BuildingName"
                    gvDashBoard.HeaderRow.Cells(3).Controls.Add(New LiteralControl(" "))
                    gvDashBoard.HeaderRow.Cells(3).Controls.Add(img)

                Case "EntryPointName"
                    gvDashBoard.HeaderRow.Cells(4).Controls.Add(New LiteralControl(" "))
                    gvDashBoard.HeaderRow.Cells(4).Controls.Add(img)

                Case "ArrivalDate"
                    gvDashBoard.HeaderRow.Cells(5).Controls.Add(New LiteralControl(" "))
                    gvDashBoard.HeaderRow.Cells(5).Controls.Add(img)

                Case "NumberOfGuest"
                    gvDashBoard.HeaderRow.Cells(6).Controls.Add(New LiteralControl(" "))
                    gvDashBoard.HeaderRow.Cells(6).Controls.Add(img)
            End Select
        End If
    End Sub

    Private Sub gvDashBoard_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvDashBoard.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Try
                Dim Status As Integer = DataBinder.Eval(e.Row.DataItem, "StatusID").ToString

                If Status = 0 Then
                    e.Row.BackColor = Drawing.Color.White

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

            Catch ex As Exception
                CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            End Try

        End If
    End Sub
    Public Sub LoadVisitors(gvVisitors As GridView, AppNo As String)
        Try
            Dim obj As New VisitorService.VisitorServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As VisitorService.MessageResultOfVipVisitor = obj.VIP_Visitors_GetByAppNo(AppNo, Lang)
            gvVisitors.DataSource = MessageResult.Data
            gvVisitors.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        PageIndex = 1
        DashBoardBind()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Clear()
    End Sub
    Public Sub Clear()
        'ddlBuildings.SelectedValue = -1
        txtHost.Text = ""
        hfHostID.Value = 0
        'txtVisitDateFrom.SelectedDate = DateTime.Now
        'txtVisitDateTo.SelectedDate = DateTime.Now
        'txtReqNo.Text = ""
        txtVisitorName.Text = ""
        txtCompany.Text = ""
        txtPhoneNo.Text = ""
        txtQRID.Text = ""
        txtAccessCardNo.Text = ""
        PageIndex = 1
        DashBoardBind()
    End Sub
    Public Sub gvVisitors_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim IsFocalPoint As Integer = DataBinder.Eval(e.Row.DataItem, "IsFocalPoint")
            If IsFocalPoint = 1 Then
                e.Row.ForeColor = GetColor("#1986ba")
            End If
        End If
    End Sub
    Public Function GetColor(Hex As String) As Drawing.Color
        Return Drawing.ColorTranslator.FromHtml(Hex)
    End Function

    Private Sub gvDashBoard_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvDashBoard.RowCommand
        Try
            If e.CommandName = "CheckIn" Then
                Dim row As GridViewRow = CType(CType(e.CommandSource, ImageButton).NamingContainer, GridViewRow)
                Dim VisitDate As DateTime = CDate(CType(row.FindControl("hfArrivalDate"), HiddenField).Value)
                Dim TimeFrom As String = CType(row.FindControl("hfArrivalTime"), HiddenField).Value
                Dim TimeTo As String = CType(row.FindControl("hfDepartureTime"), HiddenField).Value
                Dim IsVisitorCardUsed As Integer = CType(row.FindControl("hfIsVisitorCardUsed"), HiddenField).Value
                'Dim IsVisitorCardPrint As Integer = CType(row.FindControl("hfIsVisitorCardPrint"), HiddenField).Value
                VisitorID = e.CommandArgument

                Dim VisitCheckIn As DateTime = New DateTime(VisitDate.Year, VisitDate.Month, VisitDate.Day, CDate(TimeFrom).Hour, CDate(TimeFrom).Minute, 0)
                Dim CurrentTime As DateTime = New DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, 0)

                If VisitCheckIn.Ticks > CurrentTime.Ticks Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.CheckInNotAllowEn, Messages.CheckInNotAllowAr), Messages.info, Page)
                Else
                    Dim url As String = New SecureUrl("../Vip/DashboardCheckIn.aspx?VisitorID=" & VisitorID & "&IsVisitorCardUsed=" & IsVisitorCardUsed).ToString
                    Response.Redirect(url, False)
                End If

                'Dim MessageResult As DashboardService.MessageResultOfDashboard = New DashboardService.DashboardServiceSoapClient().VipVisitorCheckIn(VisitorID, SessionVariables.LoginUser.UsrID)
                'If MessageResult.ErrorCode = 0 Then

                '    Dim helper As New Helper()
                '    helper.AccessControlIntegration(0, "", 1, VisitorID, 1)

                '    If IsVisitorCardPrint = 1 Then
                '        Dim MessageResultPrint As VisitorService.MessageResultOfVisitorsDetails = New VisitorService.VisitorServiceSoapClient().VisitorPrint(VisitorID)
                '        Visitor_GetDataForPrint()
                '    End If
                '    DashBoardBind()

                'Else
                '    Messages.ShowMessage(IIf(Lang = 0, Messages.CheckInErrorEn, Messages.CheckInErrorAr), Messages.err, Me.Page)
                'End If

            ElseIf e.CommandName = "CheckOut" Then
                Dim row As GridViewRow = CType(CType(e.CommandSource, ImageButton).NamingContainer, GridViewRow)
                Dim TransID As Integer = CInt(CType(row.FindControl("hfTransID"), HiddenField).Value)
                VisitorID = e.CommandArgument

                Dim obj As New DashboardService.DashboardServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As DashboardService.MessageResultOfDashboard = obj.VipVisitorCheckOut(TransID, VisitorID, SessionVariables.LoginUser.UsrID)
                If MessageResult.ErrorCode = 0 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.CheckOutSuccessEn, Messages.CheckOutSuccessAr), Messages.success, Page)
                    DashBoardBind()

                Else
                    Messages.ShowMessage(IIf(Lang = 0, Messages.CheckOutErrorEn, Messages.CheckOutErrorAr), Messages.err, Page)
                End If

            ElseIf e.CommandName = "Print" Then
                VisitorID = e.CommandArgument
                Visitor_GetDataForPrint()
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf(" \ ") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            Messages.ShowMessage(IIf(Lang = 0, Messages.CheckInErrorEn, Messages.CheckInErrorAr), Messages.err, Me.Page)
        End Try
    End Sub

    Public Sub Visitor_GetDataForPrint()
        Try
            Dim obj As New VisitorService.VisitorServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResultPrint As VisitorService.MessageResultOfVisitorsDetails = obj.VipVisitorPrint(VisitorID)
            If MessageResultPrint.Data IsNot Nothing AndAlso MessageResultPrint.Data.Rows.Count > 0 Then
                Dim dt As DataTable = MessageResultPrint.Data
                lblPrintVisitorName.Text = dt(0)("Title").ToString & " " & dt(0)("VisitorName").ToString
                lblPrintHost.Text = dt(0)("HostFullName").ToString
                lblPrintFloor.Text = dt(0)("FloorName").ToString
                lblPrintVisitDate.Text = CDate(dt(0)("ArrivalDate").ToString).ToString("dd-MM-yyyy")
                lblPrintVisitTimeFrom.Text = CDate(dt(0)("ArrivalTime").ToString).ToString("HH:mm")
                lblPrintVisitTimeTo.Text = CDate(dt(0)("DepartureTime").ToString).ToString("HH:mm")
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

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        Dim url As String = New SecureUrl("../Vip/CardPrint.aspx?VisitorID=" & VisitorID).ToString
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "PrintCard('" & url & "');", True)
    End Sub
End Class
