Imports SmartV.UTILITIES
Imports System.Reflection
Imports System.Data
Imports CipherSecurity

Partial Class UserControls_visitfollowup
    Inherits System.Web.UI.UserControl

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

    Property GVAppNo() As String
        Get
            Return ViewState("GVAppNo")
        End Get
        Set(ByVal value As String)
            ViewState("GVAppNo") = value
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

    Private Property VisitList() As List(Of Object)
        Get
            Return ViewState("VisitList")
        End Get
        Set(ByVal value As List(Of Object))
            ViewState("VisitList") = value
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

    Public Sub LoadHostByDivision()
        Try
            ddlHost.Items.Clear()
            ddlHost.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))

            Dim obj As New SysUsersService.SysUsersServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.GetHostsByCompanyGrp(SessionVariables.LoginUser.CompanyGrpID, ddlDivisions.SelectedValue, 1, Lang)
            ddlHost.DataTextField = "User_FullName"
            ddlHost.DataValueField = "ID"
            ddlHost.DataSource = MessageResult.Data
            ddlHost.DataBind()

            'If SessionVariables.LoginUser.UserType = 1 Or SessionVariables.LoginUser.UserType = 4 Or SessionVariables.LoginUser.UserType = 8 Then 'Host, Security
            '    ddlHost.SelectedValue = SessionVariables.LoginUser.ID

            'End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Public Sub LoadSections()
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpSections = obj.GetSectionsByCompanyGroupID(SessionVariables.LoginUser.CompanyGrpID, Lang)
            ddlSection.Items.Clear()
            ddlSection.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlSection.DataTextField = "SectionName"
            ddlSection.DataValueField = "SectionID"
            ddlSection.DataSource = MessageResult.Data
            ddlSection.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Public Sub LoadDivisions()
        Try
            ddlDivisions.Items.Clear()
            ddlDivisions.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            If ddlSection.SelectedIndex <> 0 Then
                Dim obj As New LookupService.LookupServiceSoapClient()
                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As LookupService.MessageResultOfLkpDivisions = obj.GetBySectionID(ddlSection.SelectedValue, 1)
                ddlDivisions.DataTextField = Desc
                ddlDivisions.DataValueField = "DivisionID"
                ddlDivisions.DataSource = MessageResult.list
                ddlDivisions.DataBind()
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Protected Sub ddlSection_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlSection.SelectedIndexChanged
        LoadDivisions()
        LoadHostByDivision()
    End Sub



    Protected Sub ddlDivisions_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlDivisions.SelectedIndexChanged
        LoadHostByDivision()
    End Sub


    Public Function UrlEncrypt(url As String) As String
        Return New SecureUrl(url).ToString
    End Function

    Public Sub SetTitle()
        If Lang = 0 Then
            PageHeader1.HeaderText = "Visits Search"
        Else
            PageHeader1.HeaderText = "متابعة الزيارات"
        End If
    End Sub

    Public Sub Settings()
        'txtDocYear.Text = Date.Now.Year
        'txtFromDate.DbSelectedDate = Date.Now
        'txtTodate.DbSelectedDate = Date.Now
        Page.Form.Attributes.Add("enctype", "multipart/form-data")
        If SessionVariables.CultureInfo.Value = "en-US" Then
            Lang = 0
            Desc = "DescEn"
        Else
            Lang = 1
            Desc = "DescAr"
        End If
    End Sub


    Public Function GetColor(Hex As String) As Drawing.Color
        Return Drawing.ColorTranslator.FromHtml(Hex)
    End Function


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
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

            If Not String.IsNullOrEmpty(securl("FunctionID")) Then
                ddlSection.SelectedValue = securl("FunctionID")
            End If

            If Not String.IsNullOrEmpty(securl("DivisionID")) Then
                ddlDivisions.SelectedValue = securl("DivisionID")
            End If

            If Not String.IsNullOrEmpty(securl("HostID")) Then
                ddlHost.SelectedValue = securl("HostID")
            End If

            If Not String.IsNullOrEmpty(securl("VisitNo")) Then
                txtVisitNo.Text = securl("VisitNo")
            End If

            If Not String.IsNullOrEmpty(securl("VisitNo")) Then
                txtVisitNo.Text = securl("VisitNo")
            End If


            ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "CollapseOnload();", True)
            Settings()
            SetTitle()

            LoadSections()
            If SessionVariables.LoginUser.UserType = 1 Or SessionVariables.LoginUser.UserType = 4 Or SessionVariables.LoginUser.UserType = 8 Then 'Host, Security

                'ddlSection.SelectedValue = SessionVariables.LoginUser.Section
                'ddlSection.Enabled = False

                LoadDivisions()
                'ddlDivisions.SelectedValue = SessionVariables.LoginUser.Division
                'ddlDivisions.Enabled = False

                LoadHostByDivision()
                ddlHost.SelectedValue = SessionVariables.LoginUser.ID
                ddlHost.Enabled = False
                pnlSection.Visible = False

            ElseIf SessionVariables.LoginUser.UserType = 2 Then 'Receptionist
                LoadDivisions()
                LoadHostByDivision()

            ElseIf SessionVariables.LoginUser.UserType = 6 Then 'Secretary
                ddlSection.SelectedValue = SessionVariables.LoginUser.Section
                ddlSection.Enabled = False

                LoadDivisions()
                ddlDivisions.SelectedValue = SessionVariables.LoginUser.Division
                ddlDivisions.Enabled = False

                LoadHostByDivision()

            End If

            Try
                PageSize = ConfigurationManager.AppSettings.Get("GridViewPageSize")
            Catch ex As Exception
                PageSize = 10
            End Try

            SortBy = "Schedule_From_Date"
            SortDirection = "DESC"
            PageIndex = 1
            gvSearchBind()
        End If

    End Sub

    Protected Sub gvVisit_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvVisit.PageIndexChanging
        PageIndex = e.NewPageIndex
        gvSearchBind()
    End Sub

    Protected Sub gvVisit_RowCommand(sender As Object, e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvVisit.RowCommand

        ' Helper pattern: AppNo format is like V00000004010523 or numeric only
        Dim appNoPattern As String = "^[A-Za-z]?\d+$"

        If e.CommandName = "Upd" Then

            ' Fix: validate CommandArgument before using as AppNo
            Dim rawAppNo As String = CStr(If(e.CommandArgument, ""))
            If String.IsNullOrEmpty(rawAppNo) OrElse Not Text.RegularExpressions.Regex.IsMatch(rawAppNo, appNoPattern) Then
                Exit Sub
            End If

            Dim v As New VisitService.VisitorsTrans
            Dim row As GridViewRow = CType(CType(e.CommandSource, ImageButton).NamingContainer, GridViewRow)
            Dim VisitType As Integer = CType(row.FindControl("hfVisitType"), HiddenField).Value

            v.AppNo = rawAppNo
            v.ActorID = SessionVariables.LoginUser.UserType
            v.Comments = ""
            v.StatusID = 0
            v.TransUserID = SessionVariables.LoginUser.ID
            v.SysUserFullName = SessionVariables.LoginUser.fullName

            Dim obj As New VisitService.VisitServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As VisitService.MessageResultOfVisitorsTrans = obj.UpdateStatus(v)

            If MessageResult.ErrorCode = 0 Then
                ' Fix: SafeEncode all params in redirect URL
                Dim RedirectUrl As String = "VisitRequest.aspx?AppNo=" & SafeEncode(v.AppNo) &
                "&Redirect=VisitFollowup" &
                "&FunctionID=" & SafeEncode(ddlSection.SelectedValue) &
                "&DivisionID=" & SafeEncode(ddlDivisions.SelectedValue) &
                "&HostID=" & SafeEncode(ddlHost.SelectedValue) &
                "&VisitStatusID=" & SafeEncode(MapStatusID) &
                "&RequestNo=" & SafeEncode(txtAppNo.Text) &
                "&VisitNo=" & SafeEncode(txtVisitNo.Text) &
                "&FromDate=" & SafeEncode(txtFromDate.SelectedDate) &
                "&ToDate=" & SafeEncode(txtTodate.SelectedDate) &
                "&FromTime=" & SafeEncode(txtVisitTime.Text) &
                "&ToTime=" & SafeEncode(txtLeaveTime.Text) &
                "&VisitType=" & SafeEncode(VisitType)
                Response.Redirect(New SecureUrl(RedirectUrl).ToString)

            ElseIf MessageResult.ErrorCode = -3 Then
                gvSearchBind()
                Messages.ShowMessage(IIf(Lang = 0, Messages.AppUnderProcessEn, Messages.AppUnderProcessAr), Messages.info, Page)

            ElseIf MessageResult.ErrorCode = -4 Then
                gvSearchBind()
                Messages.ShowMessage(IIf(Lang = 0, Messages.AppApprovedEn, Messages.AppApprovedAr), Messages.info, Page)

            ElseIf MessageResult.ErrorCode = -5 Then
                gvSearchBind()
                Messages.ShowMessage(IIf(Lang = 0, Messages.AppRejectedEn, Messages.AppRejectedAr), Messages.info, Page)

            ElseIf MessageResult.ErrorCode = 12 Then
                gvSearchBind()
                Messages.ShowMessage(IIf(Lang = 0, Messages.VisitorCheckedInEn, Messages.VisitorCheckedInAr), Messages.info, Page)

            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.AppProcessErrorEn, Messages.AppProcessErrorAr), Messages.err, Page)
            End If

        ElseIf e.CommandName = "Del" Then

            ' Fix: validate CommandArgument before passing to Delete service
            Dim rawDel As String = CStr(If(e.CommandArgument, ""))
            If String.IsNullOrEmpty(rawDel) OrElse Not Text.RegularExpressions.Regex.IsMatch(rawDel, appNoPattern) Then
                Exit Sub
            End If

            Dim obj As New VisitService.VisitServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As VisitService.MessageResultOfVisitorsMaster = obj.Delete(rawDel, SessionVariables.LoginUser.UserEmail, SessionVariables.LoginUser.ID)

            If MessageResult.ErrorCode = 0 Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteSuccessEn, Messages.DeleteSuccessAr), Messages.success, Page)
                gvSearchBind()

            ElseIf MessageResult.ErrorCode = -3 Then
                gvSearchBind()
                Messages.ShowMessage(IIf(Lang = 0, Messages.AppUnderProcessEn, Messages.AppUnderProcessAr), Messages.info, Page)

            ElseIf MessageResult.ErrorCode = -4 Then
                gvSearchBind()
                Messages.ShowMessage(IIf(Lang = 0, Messages.AppApprovedEn, Messages.AppApprovedAr), Messages.info, Page)

            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorAr), Messages.err, Page)
            End If

        ElseIf e.CommandName = "CancelApp" Then

            ' Fix: validate CommandArgument before adding to DataTable
            Dim rawCancel As String = CStr(If(e.CommandArgument, ""))
            If String.IsNullOrEmpty(rawCancel) OrElse Not Text.RegularExpressions.Regex.IsMatch(rawCancel, appNoPattern) Then
                Exit Sub
            End If

            Dim dt As New DataTable("AppsNo")
            dt.Columns.Add("AppNo", GetType(String))
            dt.Rows.Add(rawCancel)

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then

                Dim obj As New VisitService.VisitServiceSoapClient()
                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As VisitService.MessageResultOfVisitorsMaster = obj.CancelApp(dt, SessionVariables.LoginUser.ID)

                If MessageResult.ErrorCode = 0 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.CancelAppEn, Messages.CancelAppAr), Messages.success, Page)
                    gvSearchBind()

                ElseIf MessageResult.ErrorCode = -3 Then
                    gvSearchBind()
                    Messages.ShowMessage(IIf(Lang = 0, Messages.AppUnderProcessEn, Messages.AppUnderProcessEn), Messages.info, Page)

                ElseIf MessageResult.ErrorCode = 12 Then
                    gvSearchBind()
                    Messages.ShowMessage(IIf(Lang = 0, Messages.VisitorCheckedInEn, Messages.VisitorCheckedInAr), Messages.info, Page)

                Else
                    Messages.ShowMessage(IIf(Lang = 0, Messages.AppProcessErrorEn, Messages.AppProcessErrorAr), Messages.err, Page)
                End If
            End If

        ElseIf e.CommandName = "AppNo" Then

            ' Fix: validate CommandArgument
            Dim rawAppNoLink As String = CStr(If(e.CommandArgument, ""))
            If String.IsNullOrEmpty(rawAppNoLink) OrElse Not Text.RegularExpressions.Regex.IsMatch(rawAppNoLink, appNoPattern) Then
                Exit Sub
            End If

            Dim row As GridViewRow = CType(CType(e.CommandSource, LinkButton).NamingContainer, GridViewRow)
            Dim VisitType As Integer = CType(row.FindControl("hfVisitType"), HiddenField).Value

            Dim RedirectUrl As String = "VisitRequest.aspx?AppNo=" & SafeEncode(rawAppNoLink) &
            "&Redirect=VisitFollowup" &
            "&FunctionID=" & SafeEncode(ddlSection.SelectedValue) &
            "&DivisionID=" & SafeEncode(ddlDivisions.SelectedValue) &
            "&HostID=" & SafeEncode(ddlHost.SelectedValue) &
            "&VisitStatusID=" & SafeEncode(MapStatusID) &
            "&RequestNo=" & SafeEncode(txtAppNo.Text) &
            "&VisitNo=" & SafeEncode(txtVisitNo.Text) &
            "&FromDate=" & SafeEncode(txtFromDate.SelectedDate) &
            "&ToDate=" & SafeEncode(txtTodate.SelectedDate) &
            "&FromTime=" & SafeEncode(txtVisitTime.Text) &
            "&ToTime=" & SafeEncode(txtLeaveTime.Text) &
            "&VisitType=" & SafeEncode(VisitType) &
            "&Type=V"
            Response.Redirect(New SecureUrl(RedirectUrl).ToString)

        ElseIf e.CommandName = "ViewVisitors" Then

            ' Fix: validate CommandArgument before passing to SubGv
            Dim rawViewVisitors As String = CStr(If(e.CommandArgument, ""))
            If String.IsNullOrEmpty(rawViewVisitors) OrElse Not Text.RegularExpressions.Regex.IsMatch(rawViewVisitors, appNoPattern) Then
                Exit Sub
            End If

            SubGv(rawViewVisitors)
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "openNav();", True)

        ElseIf e.CommandName = "View" Then

            ' Fix: validate CommandArgument
            Dim rawView As String = CStr(If(e.CommandArgument, ""))
            If String.IsNullOrEmpty(rawView) OrElse Not Text.RegularExpressions.Regex.IsMatch(rawView, appNoPattern) Then
                Exit Sub
            End If

            Dim row As GridViewRow = CType(CType(e.CommandSource, ImageButton).NamingContainer, GridViewRow)
            Dim VisitType As Integer = CType(row.FindControl("hfVisitType"), HiddenField).Value

            Dim RedirectUrl As String = "VisitRequest.aspx?AppNo=" & SafeEncode(rawView) &
            "&Redirect=VisitFollowup" &
            "&FunctionID=" & SafeEncode(ddlSection.SelectedValue) &
            "&DivisionID=" & SafeEncode(ddlDivisions.SelectedValue) &
            "&HostID=" & SafeEncode(ddlHost.SelectedValue) &
            "&VisitStatusID=" & SafeEncode(MapStatusID) &
            "&RequestNo=" & SafeEncode(txtAppNo.Text) &
            "&VisitNo=" & SafeEncode(txtVisitNo.Text) &
            "&FromDate=" & SafeEncode(txtFromDate.SelectedDate) &
            "&ToDate=" & SafeEncode(txtTodate.SelectedDate) &
            "&FromTime=" & SafeEncode(txtVisitTime.Text) &
            "&ToTime=" & SafeEncode(txtLeaveTime.Text) &
            "&VisitType=" & SafeEncode(VisitType) &
            "&Type=V"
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
            Dim lblGStatus As Label = CType(e.Row.FindControl("lblGStatus"), Label)

            If AppSourceID = 2 Then
                CType(e.Row.FindControl("btnEdit"), ImageButton).Visible = False
                CType(e.Row.FindControl("imgDelete"), ImageButton).Visible = False
                CType(e.Row.FindControl("btnCancelConfirm"), ImageButton).Visible = False

            Else
                If MapStatus = 2 Then
                    Dim TransUserID As Integer = CInt(DataBinder.Eval(e.Row.DataItem, "Trans_UserID"))
                    If TransUserID <> SessionVariables.LoginUser.ID Then
                        CType(e.Row.FindControl("btnEdit"), ImageButton).Visible = False
                        CType(e.Row.FindControl("imgDelete"), ImageButton).Visible = False

                    End If

                    If Not String.IsNullOrEmpty(DataBinder.Eval(e.Row.DataItem, "Visit_No").ToString) AndAlso CDec(DataBinder.Eval(e.Row.DataItem, "Visit_No")) > 0 Then
                        CType(e.Row.FindControl("imgDelete"), ImageButton).Visible = False
                    End If


                ElseIf MapStatus = 4 Then
                    CType(e.Row.FindControl("btnEdit"), ImageButton).Visible = False
                    CType(e.Row.FindControl("imgDelete"), ImageButton).Visible = False


                ElseIf MapStatus = 9 Then

                    CType(e.Row.FindControl("imgDelete"), ImageButton).Visible = False

                    Dim VisitDate As DateTime = DataBinder.Eval(e.Row.DataItem, "Schedule_To_Date")
                    Dim CheckInCount As Integer = DataBinder.Eval(e.Row.DataItem, "CheckInCount")
                    Dim VisitDateNew As DateTime
                    Dim m As String = VisitDate.ToString("MM")
                    Dim d As String = VisitDate.ToString("dd")
                    Dim y As String = VisitDate.ToString("yyyy")

                    Try
                        VisitDateNew = DateTime.ParseExact(d & "/" & m & "/" & y, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("MM/dd/yyyy")
                    Catch ex As Exception
                        VisitDateNew = VisitDate
                    End Try

                    'If CheckInCount > 0 Then
                    '    CType(e.Row.FindControl("btnEdit"), ImageButton).Visible = False
                    '    CType(e.Row.FindControl("imgDelete"), ImageButton).Visible = False
                    '    CType(e.Row.FindControl("btnCancelConfirm"), ImageButton).Visible = False
                    'Else
                    '    If VisitDateNew >= DateTime.Now.ToShortDateString Then
                    '        Dim iHost_UserID As Integer = CType(e.Row.FindControl("hfHost_UserID"), HiddenField).Value
                    '        Dim iCreatedUserID As Integer = CType(e.Row.FindControl("hfCreatedUserID"), HiddenField).Value
                    '        Dim btnCancel As ImageButton = CType(e.Row.FindControl("btnCancelConfirm"), ImageButton)
                    '        If SessionVariables.LoginUser.ID = iHost_UserID Or SessionVariables.LoginUser.ID = iCreatedUserID Then
                    '            btnCancel.Visible = True
                    '        End If
                    '    Else
                    '        CType(e.Row.FindControl("btnEdit"), ImageButton).Visible = False
                    '    End If
                    'End If

                    If CheckInCount > 0 Then
                        CType(e.Row.FindControl("btnEdit"), ImageButton).Visible = False
                        CType(e.Row.FindControl("imgDelete"), ImageButton).Visible = False
                    End If

                    If VisitDateNew.ToShortDateString >= DateTime.Now.ToShortDateString Then
                        Dim iHost_UserID As Integer = CType(e.Row.FindControl("hfHost_UserID"), HiddenField).Value
                        Dim iCreatedUserID As Integer = CType(e.Row.FindControl("hfCreatedUserID"), HiddenField).Value
                        Dim btnCancel As ImageButton = CType(e.Row.FindControl("btnCancelConfirm"), ImageButton)
                        If SessionVariables.LoginUser.ID = iHost_UserID Or SessionVariables.LoginUser.ID = iCreatedUserID Then
                            btnCancel.Visible = True
                        End If
                    Else
                        CType(e.Row.FindControl("btnEdit"), ImageButton).Visible = False
                    End If

                ElseIf MapStatus = 22 Then 'Cancelled App
                    CType(e.Row.FindControl("btnEdit"), ImageButton).Visible = False
                    CType(e.Row.FindControl("imgDelete"), ImageButton).Visible = False

                End If

            End If


        End If
    End Sub



    Public Sub gvSearchBind()
        Try

            Dim v As New VisitService.VisitorsMaster
            v.AppNo = txtAppNo.Text
            If txtVisitNo.Text = "" Then
                v.VisitNo = 0
            Else
                v.VisitNo = txtVisitNo.Text
            End If
            v.Schedule_FromDate = txtFromDate.DbSelectedDate
            v.Schedule_To_Date = txtTodate.DbSelectedDate
            v.VisitYear = 0
            v.SectionID = ddlSection.SelectedValue
            v.DivisionID = ddlDivisions.SelectedValue
            v.VisitStatus = MapStatusID

            If SessionVariables.LoginUser.UserType = 1 Or SessionVariables.LoginUser.UserType = 4 Or SessionVariables.LoginUser.UserType = 8 Or SessionVariables.LoginUser.UserType = 9 Or SessionVariables.LoginUser.UserType = 10 Or SessionVariables.LoginUser.UserType = 11 Then
                v.HostUserID = SessionVariables.LoginUser.ID

            ElseIf SessionVariables.LoginUser.UserType = 2 Then
                v.HostUserID = ddlHost.SelectedValue

            ElseIf SessionVariables.LoginUser.UserType = 6 Then
                'If ddlHost.SelectedValue = -1 Then
                '    v.HostUserID = SessionVariables.LoginUser.ID
                'Else
                v.HostUserID = ddlHost.SelectedValue
                'End If
            End If


            v.CreatedUserID = SessionVariables.LoginUser.ID

            If txtVisitTime.Text <> "" Then
                v.Appt_ArrivalDateTime = txtVisitTime.Text
            Else
                v.Appt_ArrivalDateTime = Nothing
            End If
            If txtLeaveTime.Text <> "" Then
                v.Appt_DepartureDateTime = txtLeaveTime.Text
            Else
                v.Appt_DepartureDateTime = Nothing
            End If

            Dim obj As New VisitService.VisitServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As VisitService.MessageResultOfVisitorsMaster = obj.Search(v, 0, SessionVariables.LoginUser.UserType, Lang, SessionVariables.LoginUser.CompanyGrpID, PageIndex, PageSize, SortBy, SortDirection, RecordCount)

            gvVisit.DataSource = MessageResult.Data
            gvVisit.DataBind()
            visitsCount()
            PopulatePager(RecordCount)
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
                    Case "SectionName"
                        gvVisit.HeaderRow.Cells(3).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(3).Controls.Add(img)
                    Case "MeetingReason"
                        gvVisit.HeaderRow.Cells(4).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(4).Controls.Add(img)
                    Case "Visit_No"
                        gvVisit.HeaderRow.Cells(5).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(5).Controls.Add(img)
                    Case "Schedule_From_Date"
                        gvVisit.HeaderRow.Cells(6).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(6).Controls.Add(img)
                    Case "VisitTime"
                        gvVisit.HeaderRow.Cells(7).Controls.Add(New LiteralControl(" "))
                        gvVisit.HeaderRow.Cells(7).Controls.Add(img)

                End Select
            End If
        End If
    End Sub
    Public Sub SubGv(GVAppNo As String)
        Try
            ' Fix: validate AppNo format before passing to service
            ' Already validated in RowCommand, but defensive check here too
            If String.IsNullOrEmpty(GVAppNo) OrElse
           Not Text.RegularExpressions.Regex.IsMatch(GVAppNo, "^[A-Za-z]?\d+$") Then
                Exit Sub
            End If

            Dim obj As New VisitorService.VisitorServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As VisitorService.MessageResultOfVisitorsDetails = obj.VisitorDetails(GVAppNo, Lang)

            ' Fix: check service result is not null before binding
            If MessageResult IsNot Nothing AndAlso MessageResult.Data IsNot Nothing Then
                dl_Sub.DataSource = MessageResult.Data
                dl_Sub.DataBind()
            Else
                dl_Sub.DataSource = Nothing
                dl_Sub.DataBind()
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

        Dim v As New VisitService.VisitorsMaster
        v.AppNo = txtAppNo.Text
        If txtVisitNo.Text = "" Then
            v.VisitNo = 0
        Else
            v.VisitNo = txtVisitNo.Text
        End If
        v.Schedule_FromDate = txtFromDate.DbSelectedDate
        v.Schedule_To_Date = txtTodate.DbSelectedDate
        v.VisitYear = 0
        v.SectionID = ddlSection.SelectedValue
        v.DivisionID = ddlDivisions.SelectedValue
        v.VisitStatus = MapStatusID

        If SessionVariables.LoginUser.UserType = 1 Or SessionVariables.LoginUser.UserType = 4 Or SessionVariables.LoginUser.UserType = 8 Or SessionVariables.LoginUser.UserType = 9 Or SessionVariables.LoginUser.UserType = 10 Or SessionVariables.LoginUser.UserType = 11 Then
            v.HostUserID = SessionVariables.LoginUser.ID

        ElseIf SessionVariables.LoginUser.UserType = 2 Then
            v.HostUserID = ddlHost.SelectedValue

        ElseIf SessionVariables.LoginUser.UserType = 6 Then
            'If ddlHost.SelectedValue = -1 Then
            '    v.HostUserID = SessionVariables.LoginUser.ID
            'Else
            v.HostUserID = ddlHost.SelectedValue
            ' End If
        End If

        v.CreatedUserID = SessionVariables.LoginUser.ID
        If txtVisitTime.Text <> "" Then
            v.Appt_ArrivalDateTime = txtVisitTime.Text
        Else
            v.Appt_ArrivalDateTime = Nothing
        End If
        If txtLeaveTime.Text <> "" Then
            v.Appt_DepartureDateTime = txtLeaveTime.Text
        Else
            v.Appt_DepartureDateTime = Nothing
        End If

        Dim obj As New VisitService.VisitServiceSoapClient()
        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As VisitService.MessageResultOfVisitorsMaster = obj.Search_Visit_Count(v, 0, SessionVariables.LoginUser.UserType, Lang, SessionVariables.LoginUser.CompanyGrpID)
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

    Protected Sub dl_Sub_ItemDataBound(sender As Object, e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dl_Sub.ItemDataBound
        If e.Item.ItemType = ListItemType.AlternatingItem Or e.Item.ItemType = ListItemType.Item Then
            Try
                If IsDBNull(DataBinder.Eval(e.Item.DataItem, "OrginalImage")) = True Then
                    CType(e.Item.FindControl("imgVisitor"), Image).ImageUrl = "../Assets/img/profileImg.jpg"
                Else
                    CType(e.Item.FindControl("imgVisitor"), Image).ImageUrl = "data:image/jpeg;base64," & Convert.ToBase64String(DataBinder.Eval(e.Item.DataItem, "OrginalImage"))
                End If

                e.Item.CssClass = DataBinder.Eval(e.Item.DataItem, "ClassName")
            Catch ex As Exception
                CType(e.Item.FindControl("imgVisitor"), Image).ImageUrl = "../Assets/img/profileImg.jpg"
                CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            End Try
        End If
    End Sub

    Public Sub VisitSearch()
        If SessionVariables.LoginUser.UserType = 1 Or SessionVariables.LoginUser.UserType = 4 Or SessionVariables.LoginUser.UserType = 8 Or SessionVariables.LoginUser.UserType = 9 Or SessionVariables.LoginUser.UserType = 10 Or SessionVariables.LoginUser.UserType = 11 Then

            txtLeaveTime.Text = ""
            txtVisitTime.Text = ""
            txtFromDate.Clear()
            txtTodate.Clear()
            txtAppNo.Text = ""
            txtVisitNo.Text = ""

        ElseIf SessionVariables.LoginUser.UserType = 2 Then

            txtLeaveTime.Text = ""
            txtVisitTime.Text = ""
            ddlHost.SelectedValue = -1
            ddlSection.SelectedValue = -1
            ddlDivisions.SelectedValue = -1
            txtFromDate.Clear()
            txtTodate.Clear()
            txtAppNo.Text = ""
            txtVisitNo.Text = ""

        ElseIf SessionVariables.LoginUser.UserType = 6 Then
            txtLeaveTime.Text = ""
            txtVisitTime.Text = ""
            ddlHost.SelectedValue = -1
            txtFromDate.Clear()
            txtTodate.Clear()
            txtAppNo.Text = ""
            txtVisitNo.Text = ""

        End If
        gvSearchBind()
    End Sub

    'Private Sub PopulatePager(ByVal currentPage As Integer)
    '    Dim dblPageCount As Double = CType((CType(RecordCount, Decimal) / Decimal.Parse(PageSize)), Double)
    '    Dim pageCount As Integer = CType(Math.Ceiling(dblPageCount), Integer)
    '    Dim pages As New List(Of ListItem)
    '    If (pageCount > 1) And (pageCount <= 5) Then
    '        'pages.Add(New ListItem("First", "1", (currentPage > 1)))
    '        Dim i As Integer = 1
    '        Do While (i <= pageCount)
    '            pages.Add(New ListItem(i.ToString, i.ToString, (i <> currentPage)))
    '            i = (i + 1)
    '        Loop
    '        'pages.Add(New ListItem("Last", pageCount.ToString, (currentPage < pageCount)))

    '    Else
    '        'pages.Add(New ListItem("First", "1", (currentPage > 1)))
    '        Dim i As Integer = 1
    '        Do While (i <= pageCount)
    '            pages.Add(New ListItem(i.ToString, i.ToString, (i <> currentPage)))
    '            i = (i + 1)
    '        Loop
    '        'pages.Add(New ListItem("Last", pageCount.ToString, (currentPage < pageCount)))
    '    End If

    '    rptPager.DataSource = pages
    '    rptPager.DataBind()
    'End Sub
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
            Dim scriptMan As ScriptManager = ScriptManager.GetCurrent(Me.Parent.Page)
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
