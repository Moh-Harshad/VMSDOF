
Imports System.Data
Imports System.Reflection
Imports CipherSecurity
Imports SmartV.UTILITIES

Partial Class VIP_VisitsFollowup
    Inherits BilingualPage

    Private Property DataVisitCount() As DataTable
        Get
            Return ViewState("DataVisitCount")
        End Get
        Set(ByVal value As DataTable)
            ViewState("DataVisitCount") = value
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
    Private Property MapStatusID() As Integer
        Get
            Return ViewState("MapStatusID")
        End Get
        Set(ByVal value As Integer)
            ViewState("MapStatusID") = value
        End Set
    End Property
    Public Sub LoadHost(DepartmentID As Integer)
        Try
            ddlHost.Items.Clear()
            ddlHost.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))

            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.GetHostsByCompanyGrp(SessionVariables.LoginUser.CompanyGrpID, DepartmentID, 1, Lang)
            ddlHost.DataTextField = "User_FullName"
            ddlHost.DataValueField = "ID"
            ddlHost.DataSource = MessageResult.Data
            ddlHost.DataBind()

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
    Public Function UrlEncrypt(url As String) As String
        Return New SecureUrl(url).ToString
    End Function
    Public Function GetColor(Hex As String) As Drawing.Color
        Return Drawing.ColorTranslator.FromHtml(Hex)
    End Function
    Private Sub VIP_VisitsFollowup_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim formID As String = "261"
            If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
                Response.Redirect("~/default/Logout.aspx")
            End If

            If SessionVariables.CultureInfo.Value = "en-US" Then
                Lang = 0
                Desc = "DescEn"
                PageHeader1.HeaderText = "VIP - Visits Followup"
            Else
                Lang = 1
                Desc = "DescAr"
                PageHeader1.HeaderText = "متابعة زيارات كبارالزوار"
            End If

            Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)

            If Not String.IsNullOrEmpty(securl("FromDate")) Then
                txtFromDate.DbSelectedDate = securl("FromDate")
            End If

            If Not String.IsNullOrEmpty(securl("ToDate")) Then
                txtTodate.DbSelectedDate = securl("ToDate")

            End If

            Try
                If Not String.IsNullOrEmpty(securl("VisitStatusID")) Then
                    MapStatusID = securl("VisitStatusID")
                Else
                    MapStatusID = -1
                End If

            Catch ex As Exception
                MapStatusID = -1
                CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            End Try


            If Not String.IsNullOrEmpty(securl("RequestNo")) Then
                txtAppNo.Text = securl("RequestNo")
            End If

            If Not String.IsNullOrEmpty(securl("HostID")) Then
                ddlHost.SelectedValue = securl("HostID")
            End If

            If SessionVariables.LoginUser.UserType = 2 Or SessionVariables.LoginUser.UserType = 6 Or SessionVariables.LoginUser.UserType = 8 Then 'Receptionist, Secretary, EVS
                LoadHost(-1)

            Else
                LoadHost(SessionVariables.LoginUser.Division)
                ddlHost.SelectedValue = SessionVariables.LoginUser.ID
                ddlHost.Enabled = False

            End If

            Try
                PageSize = ConfigurationManager.AppSettings.Get("GridViewPageSize")
            Catch ex As Exception
                PageSize = 10
            End Try

            SortBy = "ArrivalDate"
            SortDirection = "DESC"
            PageIndex = 1
            gvSearchBind()
        End If
    End Sub
    Protected Sub gvVisit_RowCommand(sender As Object, e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvVisit.RowCommand
        If e.CommandName = "Upd" Then

            Dim v As New VisitService.VisitorsTrans

            ' Fix: validate CommandArgument is numeric before using as AppNo
            Dim rawAppNo As String = CStr(If(e.CommandArgument, ""))
            If String.IsNullOrEmpty(rawAppNo) OrElse Not Text.RegularExpressions.Regex.IsMatch(rawAppNo, "^[A-Za-z]\d+$") Then
                Exit Sub
            End If

            v.AppNo = rawAppNo
            v.ActorID = SessionVariables.LoginUser.UserType
            v.TransUserID = SessionVariables.LoginUser.ID
            v.SysUserFullName = SessionVariables.LoginUser.fullName

            Dim obj As New VisitService.VisitServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As VisitService.MessageResultOfVisitorsTrans = obj.VIP_Visit_UnderProcess(v)


            If MessageResult.ErrorCode = 0 Then

                Dim RedirectUrl As String = "VisitRequest.aspx?Mode=U" &
                "&AppNo=" & SafeEncode(v.AppNo) &
                "&Redirect=VipVisitsFollowup" &
                "&HostID=" & SafeEncode(ddlHost.SelectedValue) &
                "&VisitStatusID=" & SafeEncode(MapStatusID) &
                "&RequestNo=" & SafeEncode(txtAppNo.Text) &
                "&FromDate=" & SafeEncode(txtFromDate.SelectedDate) &
                "&ToDate=" & SafeEncode(txtTodate.SelectedDate) &
                "&FromTime=" & SafeEncode(txtVisitTime.Text) &
                "&ToTime=" & SafeEncode(txtLeaveTime.Text)

                Response.Redirect(New SecureUrl(RedirectUrl).ToString)


            ElseIf MessageResult.ErrorCode = -2 Then
                gvSearchBind()
                Messages.ShowMessage(IIf(Lang = 0, Messages.AppUnderProcessEn, Messages.AppUnderProcessAr), Messages.info, Page)

            ElseIf MessageResult.ErrorCode = -3 Then
                gvSearchBind()
                Messages.ShowMessage(IIf(Lang = 0, Messages.AppRejectedEn, Messages.AppRejectedAr), Messages.info, Page)

            ElseIf MessageResult.ErrorCode = -4 Then
                gvSearchBind()
                Messages.ShowMessage(IIf(Lang = 0, Messages.AppCanceledEn, Messages.AppCanceledAr), Messages.info, Page)

            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.AppProcessErrorEn, Messages.AppProcessErrorAr), Messages.err, Page)
            End If

        ElseIf e.CommandName = "Del" Then

            ' Fix: validate CommandArgument is numeric
            Dim rawDel As String = CStr(If(e.CommandArgument, ""))
            If String.IsNullOrEmpty(rawDel) OrElse Not Text.RegularExpressions.Regex.IsMatch(rawDel, "^[A-Za-z]\d+$") Then
                Exit Sub
            End If

            Dim obj As New VisitService.VisitServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As VisitService.MessageResultOfVipVisit = obj.VIP_Visit_Delete(rawDel, SessionVariables.LoginUser.ID)

            If MessageResult.ErrorCode = 0 Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteSuccessEn, Messages.DeleteSuccessAr), Messages.success, Page)
                gvSearchBind()

            ElseIf MessageResult.ErrorCode = -3 Then
                gvSearchBind()
                Messages.ShowMessage(IIf(Lang = 0, Messages.AppUnderProcessEn, Messages.AppUnderProcessAr), Messages.info, Page)

            ElseIf MessageResult.ErrorCode = -4 Then
                gvSearchBind()
                Messages.ShowMessage(IIf(Lang = 0, Messages.AppCanceledEn, Messages.AppCanceledAr), Messages.info, Page)

            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorAr), Messages.err, Page)
            End If

        ElseIf e.CommandName = "CancelApp" Then

            ' Fix: validate CommandArgument is numeric
            Dim rawCancel As String = CStr(If(e.CommandArgument, ""))
            If String.IsNullOrEmpty(rawCancel) OrElse Not Text.RegularExpressions.Regex.IsMatch(rawCancel, "^[A-Za-z]\d+$") Then
                Exit Sub
            End If

            Dim obj As New VisitService.VisitServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As VisitService.MessageResultOfVipVisit = obj.VIP_Visit_Cancel(rawCancel, SessionVariables.LoginUser.ID)
            If MessageResult.ErrorCode = 0 Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.CancelAppEn, Messages.CancelAppAr), Messages.success, Page)
                gvSearchBind()

            ElseIf MessageResult.ErrorCode = -3 Then
                gvSearchBind()
                Messages.ShowMessage(IIf(Lang = 0, Messages.AppUnderProcessEn, Messages.AppUnderProcessAr), Messages.info, Page)

            ElseIf MessageResult.ErrorCode = 12 Then
                gvSearchBind()
                Messages.ShowMessage(IIf(Lang = 0, Messages.VisitorCheckedInEn, Messages.VisitorCheckedInAr), Messages.info, Page)
            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.AppProcessErrorEn, Messages.AppProcessErrorAr), Messages.err, Page)

            End If


        ElseIf e.CommandName = "AppNo" Then

            ' Fix: validate CommandArgument is numeric
            Dim rawView As String = CStr(If(e.CommandArgument, ""))
            If String.IsNullOrEmpty(rawView) OrElse Not Text.RegularExpressions.Regex.IsMatch(rawView, "^[A-Za-z]\d+$") Then
                Exit Sub
            End If

            Dim RedirectUrl As String = "VisitRequest.aspx?Mode=V" &
            "&AppNo=" & SafeEncode(rawView) &
            "&Redirect=VipVisitsFollowup" &
            "&HostID=" & SafeEncode(ddlHost.SelectedValue) &
            "&VisitStatusID=" & SafeEncode(MapStatusID) &
            "&RequestNo=" & SafeEncode(txtAppNo.Text) &
            "&FromDate=" & SafeEncode(txtFromDate.SelectedDate) &
            "&ToDate=" & SafeEncode(txtTodate.SelectedDate) &
            "&FromTime=" & SafeEncode(txtVisitTime.Text) &
            "&ToTime=" & SafeEncode(txtLeaveTime.Text)

            Response.Redirect(New SecureUrl(RedirectUrl).ToString)



        ElseIf e.CommandName = "ViewVisitors" Then
            Dim rawViewVisitors As String = CStr(If(e.CommandArgument, ""))
            If String.IsNullOrEmpty(rawViewVisitors) OrElse Not Regex.IsMatch(rawViewVisitors, "^[A-Za-z]?\d+$") Then
                Exit Sub
            End If

            LoadVisitors(rawViewVisitors)
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "openNav();", True)

        ElseIf e.CommandName = "View" Then
            ' Fix: validate CommandArgument is numeric
            Dim rawViewCmd As String = CStr(If(e.CommandArgument, ""))
            If String.IsNullOrEmpty(rawViewCmd) OrElse Not Text.RegularExpressions.Regex.IsMatch(rawViewCmd, "^[A-Za-z]\d+$") Then
                Exit Sub
            End If

            Dim RedirectUrl As String = "VisitRequest.aspx?Mode=V" &
            "&AppNo=" & SafeEncode(rawViewCmd) &
            "&Redirect=VipVisitsFollowup" &
            "&HostID=" & SafeEncode(ddlHost.SelectedValue) &
            "&VisitStatusID=" & SafeEncode(MapStatusID) &
            "&RequestNo=" & SafeEncode(txtAppNo.Text) &
            "&FromDate=" & SafeEncode(txtFromDate.SelectedDate) &
            "&ToDate=" & SafeEncode(txtTodate.SelectedDate) &
            "&FromTime=" & SafeEncode(txtVisitTime.Text) &
            "&ToTime=" & SafeEncode(txtLeaveTime.Text)
            Response.Redirect(New SecureUrl(RedirectUrl).ToString)

        End If

    End Sub

    ' Helper: null-safe URL encode — accepts Object to handle Nothing, Date, Integer etc.
    Private Function SafeEncode(value As Object) As String
        Return Server.UrlEncode(CStr(If(value, "")))
    End Function

    Protected Sub gvVisit_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvVisit.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim MapStatus As Integer = CInt(DataBinder.Eval(e.Row.DataItem, "MapStatusID"))
            Dim AppSourceID As Integer = CInt(DataBinder.Eval(e.Row.DataItem, "AppSourceID"))
            Dim btnEdit As ImageButton = CType(e.Row.FindControl("btnEdit"), ImageButton)
            Dim btnDelete As ImageButton = CType(e.Row.FindControl("imgDelete"), ImageButton)
            Dim btnCancelConfirm As ImageButton = CType(e.Row.FindControl("btnCancelConfirm"), ImageButton)
            Dim lblVisitStatus As Label = CType(e.Row.FindControl("lblVisitStatus"), Label)
            Dim TransUserID As Long = CLng(DataBinder.Eval(e.Row.DataItem, "Trans_UserID"))
            Dim VisitNo As Long = CLng(DataBinder.Eval(e.Row.DataItem, "VisitNo"))

            If MapStatus = 1 Then
                btnCancelConfirm.Visible = False


            ElseIf MapStatus = 2 Then
                If TransUserID <> SessionVariables.LoginUser.ID Then
                    btnEdit.Visible = False
                    btnDelete.Visible = False
                    btnCancelConfirm.Visible = False
                Else
                    If VisitNo = 0 Then
                        btnCancelConfirm.Visible = False
                    Else
                        btnDelete.Visible = False
                    End If
                End If


            ElseIf MapStatus = 3 Then
                If VisitNo = 0 Then
                    btnCancelConfirm.Visible = False
                Else
                    btnDelete.Visible = False
                End If


            ElseIf MapStatus = 4 Then
                btnEdit.Visible = False
                btnDelete.Visible = False
                btnCancelConfirm.Visible = False


            ElseIf MapStatus = 9 Then


                Dim VisitDate As DateTime = DataBinder.Eval(e.Row.DataItem, "ArrivalDate")

                Dim VisitDateNew As DateTime
                Dim m As String = VisitDate.ToString("MM")
                Dim d As String = VisitDate.ToString("dd")
                Dim y As String = VisitDate.ToString("yyyy")

                Try
                    VisitDateNew = DateTime.ParseExact(d & "/" & m & "/" & y, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("MM/dd/yyyy")
                Catch ex As Exception
                    VisitDateNew = VisitDate
                End Try

                If VisitDateNew < DateTime.Now.ToShortDateString Then
                    btnEdit.Visible = False
                    btnDelete.Visible = False
                    btnCancelConfirm.Visible = False
                Else
                    If TransUserID <> SessionVariables.LoginUser.ID Then
                        btnEdit.Visible = False
                        btnDelete.Visible = False
                        btnCancelConfirm.Visible = False
                    Else
                        If VisitNo > 0 Then
                            btnDelete.Visible = False
                        End If
                    End If
                End If


            ElseIf MapStatus = 22 Then 'Cancelled App
                btnEdit.Visible = False
                btnDelete.Visible = False
                btnCancelConfirm.Visible = False


            End If

        End If



    End Sub
    Public Sub gvSearchBind()
        Try

            Dim v As New VisitService.VipVisit
            v.AppNo = txtAppNo.Text
            v.VisitStatusID = MapStatusID
            v.HostID = ddlHost.SelectedValue
            v.CreatedID = SessionVariables.LoginUser.ID
            v.ArrivalDate = txtFromDate.SelectedDate
            v.DepartureDate = txtTodate.SelectedDate

            If Not String.IsNullOrEmpty(txtVisitTime.Text) Then
                v.ArrivalTime = Convert.ToDateTime(txtVisitTime.Text)
            End If

            If Not String.IsNullOrEmpty(txtLeaveTime.Text) Then
                v.DepartureTime = Convert.ToDateTime(txtLeaveTime.Text)
            End If

            Dim obj As New VisitService.VisitServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As VisitService.MessageResultOfVipVisit = obj.VIP_VisitMaster_Search(v, PageIndex, PageSize, SortBy, SortDirection, RecordCount, Lang)

            gvVisit.DataSource = MessageResult.Data
            gvVisit.DataBind()
            PopulatePager(RecordCount)

            visitsCount()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
    Protected Sub gvVisit_Sorting(sender As Object, e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvVisit.Sorting
        If SortDirection = "ASC" Then
            SortDirection = "DESC"
        Else
            SortDirection = "ASC"
        End If
        SortBy = e.SortExpression
        gvSearchBind()

    End Sub
    Protected Sub imgSearch_Click(sender As Object, e As System.EventArgs) Handles imgSearch.Click
        MapStatusID = -1
        PageIndex = 1
        gvSearchBind()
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
                    Case "AppNo"
                        gvVisit.HeaderRow.Cells(1).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(1).Controls.Add(img)
                    Case "VisitStatusName"
                        gvVisit.HeaderRow.Cells(2).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(2).Controls.Add(img)
                    Case "MeetingReason"
                        gvVisit.HeaderRow.Cells(3).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(3).Controls.Add(img)
                    Case "ArrivalDate"
                        gvVisit.HeaderRow.Cells(4).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(4).Controls.Add(img)
                    Case "ArrivalTime"
                        gvVisit.HeaderRow.Cells(5).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(5).Controls.Add(img)
                    Case "HostFullName"
                        gvVisit.HeaderRow.Cells(6).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(6).Controls.Add(img)
                    Case "FocalPointName"
                        gvVisit.HeaderRow.Cells(7).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(7).Controls.Add(img)
                End Select
            End If
        End If
    End Sub
    Public Sub LoadVisitors(AppNo As String)
        Try
            ' Defense-in-depth: validate AppNo format even if caller already validated
            If String.IsNullOrEmpty(AppNo) OrElse Not Regex.IsMatch(AppNo, "^[A-Za-z]?\d+$") Then
                Exit Sub
            End If

            Dim obj As New VisitorService.VisitorServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As VisitorService.MessageResultOfVipVisitor = obj.VIP_Visitors_GetByAppNo(AppNo, Lang)

            ' Fix: null check before binding to DataList
            If MessageResult IsNot Nothing AndAlso MessageResult.Data IsNot Nothing Then
                dlVisitors.DataSource = MessageResult.Data
                dlVisitors.DataBind()
            Else
                dlVisitors.DataSource = Nothing
                dlVisitors.DataBind()
            End If

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
    Protected Sub lnkInboxNewApplication_Click(sender As Object, e As System.EventArgs) Handles lnkInboxNewApplication.Click
        PageIndex = 1
        MapStatusID = 1
        VisitSearch()
        ChangeStatusBackground()
    End Sub
    Protected Sub lnkApprovalPending_Click(sender As Object, e As System.EventArgs) Handles lnkApprovalPending.Click
        PageIndex = 1
        MapStatusID = 3
        VisitSearch()
        ChangeStatusBackground()
    End Sub
    Protected Sub lnkRejected_Click(sender As Object, e As System.EventArgs) Handles lnkRejected.Click
        PageIndex = 1
        MapStatusID = 4
        VisitSearch()
        ChangeStatusBackground()
    End Sub
    Protected Sub lnkApproved_Click(sender As Object, e As System.EventArgs) Handles lnkApproved.Click
        PageIndex = 1
        MapStatusID = 9
        VisitSearch()
        ChangeStatusBackground()
    End Sub
    Protected Sub lnkCancelled_Click(sender As Object, e As System.EventArgs) Handles lnkCancelled.Click
        PageIndex = 1
        MapStatusID = 22
        VisitSearch()
        ChangeStatusBackground()
    End Sub
    Protected Sub btnRefresh_Click(sender As Object, e As System.EventArgs) Handles btnRefresh.Click
        PageIndex = 1
        MapStatusID = -1
        VisitSearch()
        ChangeStatusBackground()
    End Sub
    Public Sub visitsCount()

        Dim v As New VisitService.VipVisit
        v.AppNo = txtAppNo.Text
        v.VisitStatusID = MapStatusID
        v.HostID = ddlHost.SelectedValue
        v.CreatedID = SessionVariables.LoginUser.ID
        v.ArrivalDate = txtFromDate.SelectedDate
        v.DepartureDate = txtTodate.SelectedDate

        If Not String.IsNullOrEmpty(txtVisitTime.Text) Then
            v.ArrivalTime = Convert.ToDateTime(txtVisitTime.Text)
        End If

        If Not String.IsNullOrEmpty(txtLeaveTime.Text) Then
            v.DepartureTime = Convert.ToDateTime(txtLeaveTime.Text)
        End If

        Dim obj As New VisitService.VisitServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As VisitService.MessageResultOfVipVisit = obj.VIP_VisitMaster_Count(v)
        DataVisitCount = MessageResult.Data
        If DataVisitCount IsNot Nothing AndAlso DataVisitCount.Rows.Count > 0 Then
            If Not String.IsNullOrEmpty(DataVisitCount.Rows(0)("NewApplicationTotal").ToString) Then
                lblInboxNewApplicationCount.Text = DataVisitCount.Rows(0)("NewApplicationTotal").ToString
            Else
                lblInboxNewApplicationCount.Text = "0"
            End If

            If Not String.IsNullOrEmpty(DataVisitCount.Rows(0)("ApprovalPendingTotal").ToString) Then
                lblApprovalPendingCount.Text = DataVisitCount.Rows(0)("ApprovalPendingTotal").ToString
            Else
                lblApprovalPendingCount.Text = "0"
            End If

            If Not String.IsNullOrEmpty(DataVisitCount.Rows(0)("ApplicationRejectedTotal").ToString) Then
                lblRejectedCount.Text = DataVisitCount.Rows(0)("ApplicationRejectedTotal").ToString
            Else
                lblRejectedCount.Text = "0"
            End If

            If Not String.IsNullOrEmpty(DataVisitCount.Rows(0)("ApplicationApprovedTotal").ToString) Then
                lblApprovedCount.Text = DataVisitCount.Rows(0)("ApplicationApprovedTotal").ToString
            Else
                lblApprovedCount.Text = "0"
            End If

            If Not String.IsNullOrEmpty(DataVisitCount.Rows(0)("ApplicationCanceledTotal").ToString) Then
                lblCancelledCount.Text = DataVisitCount.Rows(0)("ApplicationCanceledTotal").ToString
            Else
                lblCancelledCount.Text = "0"
            End If

            lblInboxCount.Text = Convert.ToInt32(lblInboxNewApplicationCount.Text) + Convert.ToInt32(lblApprovalPendingCount.Text)
            lblNewRequestCount.Text = Convert.ToInt32(lblRejectedCount.Text) + Convert.ToInt32(lblApprovedCount.Text) + Convert.ToInt32(lblCancelledCount.Text)

            If MapStatusID = -1 Then
                lblAppCount.Text = CInt(lblInboxCount.Text) + CInt(lblNewRequestCount.Text)

            ElseIf MapStatusID = 1 Then
                lblAppCount.Text = DataVisitCount.Rows(0)("NewApplicationTotal").ToString

            ElseIf MapStatusID = 3 Then
                lblAppCount.Text = DataVisitCount.Rows(0)("ApprovalPendingTotal").ToString

            ElseIf MapStatusID = 4 Then
                lblAppCount.Text = DataVisitCount.Rows(0)("ApplicationRejectedTotal").ToString

            ElseIf MapStatusID = 9 Then
                lblAppCount.Text = DataVisitCount.Rows(0)("ApplicationApprovedTotal").ToString

            ElseIf MapStatusID = 22 Then
                lblAppCount.Text = DataVisitCount.Rows(0)("ApplicationCanceledTotal").ToString

            End If

        End If


    End Sub
    Public Sub VisitSearch()
        txtLeaveTime.Text = ""
        txtVisitTime.Text = ""
        txtFromDate.Clear()
        txtTodate.Clear()
        txtAppNo.Text = ""
        If SessionVariables.LoginUser.UserType = 2 Or SessionVariables.LoginUser.UserType = 6 Or SessionVariables.LoginUser.UserType = 8 Or SessionVariables.LoginUser.UserType = 9 Or SessionVariables.LoginUser.UserType = 10 Or SessionVariables.LoginUser.UserType = 11 Then 'Secretary, EVS, VS
            ddlHost.SelectedValue = -1
        End If
        gvSearchBind()
    End Sub
    Private Sub PopulatePager(ByVal recordCount As Integer)
        rptPager.DataSource = New Helper().PopulatePager(recordCount, PageSize, PageIndex)
        rptPager.DataBind()
    End Sub
    Private Sub rptPager_ItemCommand(source As Object, e As RepeaterCommandEventArgs) Handles rptPager.ItemCommand
        If e.CommandName = "Paging" Then
            PageIndex = Integer.Parse(e.CommandArgument)
            gvSearchBind()
        End If
    End Sub
    Private Sub rptPager_ItemDataBound(sender As Object, e As RepeaterItemEventArgs) Handles rptPager.ItemDataBound
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim scriptMan As ScriptManager = ScriptManager.GetCurrent(Page)
            Dim btn As LinkButton = CType(e.Item.FindControl("lnkPage"), LinkButton)
            If btn IsNot Nothing Then
                '            {
                'btn.Click += LinkButton1_Click;
                scriptMan.RegisterAsyncPostBackControl(btn)

            End If
        End If
    End Sub

    Public Sub ChangeStatusBackground()
        divNew.Style.Add("background-color", "#ffffff")
        divPending.Style.Add("background-color", "#ffffff")
        divApproved.Style.Add("background-color", "#ffffff")
        divReject.Style.Add("background-color", "#ffffff")
        divCancelled.Style.Add("background-color", "#ffffff")

        If MapStatusID = 1 Then
            divNew.Style.Add("background-color", "#e9e9f3")

        ElseIf MapStatusID = 3 Then
            divPending.Style.Add("background-color", "#e9e9f3")

        ElseIf MapStatusID = 4 Then
            divReject.Style.Add("background-color", "#e9e9f3")

        ElseIf MapStatusID = 9 Then
            divApproved.Style.Add("background-color", "#e9e9f3")

        ElseIf MapStatusID = 22 Then
            divCancelled.Style.Add("background-color", "#e9e9f3")
        End If
    End Sub
End Class
