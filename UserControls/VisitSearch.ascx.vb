Imports SmartV.UTILITIES
Imports System.Drawing
Imports System.Reflection
Imports System.Data
Imports CipherSecurity
Imports System.Text.RegularExpressions

Partial Class UserControls_VisitSearch
    Inherits System.Web.UI.UserControl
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
    Private Property SortExepression() As String
        Get
            Return ViewState("sortExepression")
        End Get
        Set(ByVal value As String)
            ViewState("sortExepression") = value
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

    Private Property SortDir() As String
        Get
            Return ViewState("SortDirection")
        End Get
        Set(ByVal value As String)
            ViewState("SortDirection") = value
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


    Public Sub GetStatusByActor()
        Dim obj As New VisitService.VisitServiceSoapClient()
        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        ddlStatus.Items.Clear()
        ddlStatus.Items.Insert(0, New ListItem(IIf(Lang = 0, "All", "الكل"), "-1"))
        ddlStatus.DataTextField = Desc
        ddlStatus.DataValueField = "MapStatusID"
        Dim MessageResult As VisitService.MessageResultOfLkpVisitStatusMap = obj.GetStatusByActor(SessionVariables.LoginUser.UserType)
        ddlStatus.DataSource = MessageResult.list
        ddlStatus.DataBind()
    End Sub

    Public Sub LoadHostByDivision()
        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            ddlHost.Items.Clear()
            ddlHost.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))

            Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.GetHostsByCompanyGrp(SessionVariables.LoginUser.CompanyGrpID, ddlDivisions.SelectedValue, 1, Lang)
            ddlHost.DataTextField = "User_FullName"
            ddlHost.DataValueField = "ID"
            ddlHost.DataSource = MessageResult.Data
            ddlHost.DataBind()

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
        txtDocYear.Text = Date.Now.Year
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


    Public Function GetColor(Hex As String) As Color
        Return ColorTranslator.FromHtml(Hex)
    End Function


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
            'txtFromDate.DbSelectedDate = DateTime.Now
            'txtTodate.DbSelectedDate = DateTime.Now
            If securl("FromDate") <> "" Then
                txtFromDate.DbSelectedDate = securl("FromDate")
            End If
            If securl("ToDate") <> "" Then
                txtTodate.DbSelectedDate = securl("ToDate")

            End If


            ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "CollapseOnload();", True)
            Settings()
            SetTitle()

            LoadSections()
            If SessionVariables.LoginUser.UserType = 1 Then

                ddlSection.SelectedValue = SessionVariables.LoginUser.Section
                ddlSection.Enabled = False

                LoadDivisions()
                ddlDivisions.SelectedValue = SessionVariables.LoginUser.Division
                ddlDivisions.Enabled = False

                LoadHostByDivision()
                ddlHost.SelectedValue = SessionVariables.LoginUser.ID
                ddlHost.Enabled = False

            Else
                LoadDivisions()
                LoadHostByDivision()
            End If


            GetStatusByActor()
            If securl("VisitStatus") <> "" Then
                ddlStatus.SelectedValue = securl("VisitStatus")
            End If
            search()
        End If
    End Sub

    Protected Sub gvVisit_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvVisit.PageIndexChanging
        gvVisit.PageIndex = e.NewPageIndex
        gvSearchBind()
    End Sub

    Protected Sub gvVisit_RowCommand(sender As Object, e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvVisit.RowCommand

        Dim appNoPattern As String = "^[A-Za-z]?\d+$"

        If e.CommandName = "Upd" Then

            ' Fix: validate CommandArgument before using as AppNo
            Dim rawAppNo As String = CStr(If(e.CommandArgument, ""))
            If String.IsNullOrEmpty(rawAppNo) OrElse Not Regex.IsMatch(rawAppNo, appNoPattern) Then
                Exit Sub
            End If

            Dim v As New VisitService.VisitorsTrans
            Dim row As GridViewRow = CType(CType(e.CommandSource, ImageButton).NamingContainer, GridViewRow)
            Dim VisitType As Integer = CType(row.FindControl("hfVisitType"), HiddenField).Value

            v.AppNo = rawAppNo

            If SessionVariables.LoginUser.UserType = 2 Then
                v.ActorID = 2
            ElseIf SessionVariables.LoginUser.UserType = 6 Then
                v.ActorID = 6
            Else
                v.ActorID = 1
            End If

            v.Comments = ""
            v.StatusID = 0
            v.TransUserID = SessionVariables.LoginUser.ID
            v.SysUserFullName = SessionVariables.LoginUser.fullName

            Dim obj As New VisitService.VisitServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As VisitService.MessageResultOfVisitorsTrans = obj.UpdateStatus(v)

            If MessageResult.ErrorCode = 0 Then
                ' Fix: SafeEncode all params before passing to UrlEncrypt
                Dim RedirectUrl As String = "VisitRequest.aspx?Type=U" &
                "&AppNo=" & SafeEncode(v.AppNo) &
                "&VisitType=" & SafeEncode(VisitType) &
                "&Year=" & SafeEncode(txtDocYear.Text) &
                "&VisitStatus=" & SafeEncode(ddlStatus.SelectedValue) &
                "&SectionID=" & SafeEncode(ddlSection.SelectedValue) &
                "&DivitionID=" & SafeEncode(ddlDivisions.SelectedValue) &
                "&Search=0" &
                "&txtAppNo=" & SafeEncode(txtAppNo.Text) &
                "&VisitNo=" & SafeEncode(txtVisitNo.Text) &
                "&FromDate=" & SafeEncode(txtFromDate.DbSelectedDate) &
                "&ToDate=" & SafeEncode(txtTodate.DbSelectedDate) &
                "&Actor=" & SafeEncode(SessionVariables.LoginUser.UserType) &
                "&Mode=Search"
                Response.Redirect(UrlEncrypt(RedirectUrl))

            ElseIf MessageResult.ErrorCode = -3 Then
                gvSearchBind()
                Messages.ShowMessage(IIf(Lang = 0, Messages.AppUnderProcessEn, Messages.AppUnderProcessAr), Messages.info, Page)

            ElseIf MessageResult.ErrorCode = -4 Then
                gvSearchBind()
                Messages.ShowMessage(IIf(Lang = 0, Messages.AppApprovedEn, Messages.AppApprovedAr), Messages.info, Page)

            ElseIf MessageResult.ErrorCode = -5 Then
                gvSearchBind()
                Messages.ShowMessage(IIf(Lang = 0, Messages.AppRejectedEn, Messages.AppRejectedAr), Messages.info, Page)

            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.AppProcessErrorEn, Messages.AppProcessErrorAr), Messages.err, Page)
            End If

        ElseIf e.CommandName = "Del" Then

            ' Fix: validate CommandArgument before passing to Delete service
            Dim rawDel As String = CStr(If(e.CommandArgument, ""))
            If String.IsNullOrEmpty(rawDel) OrElse Not Regex.IsMatch(rawDel, appNoPattern) Then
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

        ElseIf e.CommandName = "AppNo" Then

            ' Fix: validate CommandArgument before using as AppNo
            Dim rawAppNoLink As String = CStr(If(e.CommandArgument, ""))
            If String.IsNullOrEmpty(rawAppNoLink) OrElse Not Regex.IsMatch(rawAppNoLink, appNoPattern) Then
                Exit Sub
            End If

            Dim row As GridViewRow = CType(CType(e.CommandSource, LinkButton).NamingContainer, GridViewRow)
            Dim MapStatusID As Integer = CType(row.FindControl("hfMapStatusID"), HiddenField).Value
            Dim VisitType As Integer = CType(row.FindControl("hfVisitType"), HiddenField).Value

            If MapStatusID = 9 Or MapStatusID = 4 Then
                ' Fix: SafeEncode params in SecureUrl redirect
                Dim simpleRedirect As String = "VisitRequest.aspx?AppNo=" & SafeEncode(rawAppNoLink) &
                "&VisitType=" & SafeEncode(VisitType) &
                "&Mode=Search"
                Response.Redirect(New CipherSecurity.SecureUrl(simpleRedirect).ToString)

            Else
                Dim v As New VisitService.VisitorsTrans
                v.AppNo = rawAppNoLink

                If SessionVariables.LoginUser.UserType = 2 Then
                    v.ActorID = 2
                ElseIf SessionVariables.LoginUser.UserType = 6 Then
                    v.ActorID = 6
                Else
                    v.ActorID = 1
                End If

                v.Comments = ""
                v.StatusID = 0
                v.TransUserID = SessionVariables.LoginUser.ID
                v.SysUserFullName = SessionVariables.LoginUser.fullName

                Dim obj As New VisitService.VisitServiceSoapClient()
                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As VisitService.MessageResultOfVisitorsTrans = obj.UpdateStatus(v)

                If MessageResult.ErrorCode = 0 Then
                    ' Fix: SafeEncode all params before passing to UrlEncrypt
                    Dim RedirectUrl As String = "VisitRequest.aspx?Type=U" &
                    "&AppNo=" & SafeEncode(v.AppNo) &
                    "&VisitType=" & SafeEncode(VisitType) &
                    "&Year=" & SafeEncode(txtDocYear.Text) &
                    "&VisitStatus=" & SafeEncode(ddlStatus.SelectedValue) &
                    "&SectionID=" & SafeEncode(ddlSection.SelectedValue) &
                    "&DivitionID=" & SafeEncode(ddlDivisions.SelectedValue) &
                    "&Search=0" &
                    "&txtAppNo=" & SafeEncode(txtAppNo.Text) &
                    "&VisitNo=" & SafeEncode(txtVisitNo.Text) &
                    "&FromDate=" & SafeEncode(txtFromDate.DbSelectedDate) &
                    "&ToDate=" & SafeEncode(txtTodate.DbSelectedDate) &
                    "&Actor=" & SafeEncode(SessionVariables.LoginUser.UserType) &
                    "&Mode=Search"
                    Response.Redirect(UrlEncrypt(RedirectUrl))

                ElseIf MessageResult.ErrorCode = -3 Then
                    gvSearchBind()
                    Messages.ShowMessage(IIf(Lang = 0, Messages.AppUnderProcessEn, Messages.AppUnderProcessAr), Messages.info, Page)

                ElseIf MessageResult.ErrorCode = -4 Then
                    gvSearchBind()
                    Messages.ShowMessage(IIf(Lang = 0, Messages.AppApprovedEn, Messages.AppApprovedAr), Messages.info, Page)

                ElseIf MessageResult.ErrorCode = -5 Then
                    gvSearchBind()
                    Messages.ShowMessage(IIf(Lang = 0, Messages.AppRejectedEn, Messages.AppRejectedAr), Messages.info, Page)

                Else
                    Messages.ShowMessage(IIf(Lang = 0, Messages.AppProcessErrorEn, Messages.AppProcessErrorAr), Messages.err, Page)
                End If
            End If
        End If

    End Sub

    ' Helper: null-safe URL encode — accepts Object to handle Nothing, Date, Integer etc.
    Private Function SafeEncode(value As Object) As String
        Return Server.UrlEncode(CStr(If(value, "")))
    End Function

    Protected Sub gvVisit_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvVisit.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then


            Dim MapStatus As Integer = CInt(DataBinder.Eval(e.Row.DataItem, "MapStatusID"))

            If MapStatus = 2 Then
                Dim TransUserID As Integer = CInt(DataBinder.Eval(e.Row.DataItem, "Trans_UserID"))
                If TransUserID <> SessionVariables.LoginUser.ID Then
                    CType(e.Row.FindControl("btnEdit"), ImageButton).Visible = False
                    CType(e.Row.FindControl("imgDelete"), ImageButton).Visible = False

                End If

            ElseIf MapStatus = 4 Then
                CType(e.Row.FindControl("btnEdit"), ImageButton).Visible = False
                CType(e.Row.FindControl("imgDelete"), ImageButton).Visible = False

                e.Row.BackColor = GetColor("#E8A9A9")

            ElseIf MapStatus = 9 Then
                CType(e.Row.FindControl("btnEdit"), ImageButton).Visible = False
                CType(e.Row.FindControl("imgDelete"), ImageButton).Visible = False
                e.Row.BackColor = GetColor("#BBDBA1")

            ElseIf MapStatus = 22 Then 'Rejected App
                CType(e.Row.FindControl("btnEdit"), ImageButton).Visible = False
                CType(e.Row.FindControl("imgDelete"), ImageButton).Visible = False

                e.Row.BackColor = GetColor("#E8A9A9")
            End If


            Dim gvVisitors As GridView = CType(e.Row.FindControl("gvVisitors"), GridView)

            Dim obj As New VisitorService.VisitorServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As VisitorService.MessageResultOfVisitorsDetails = obj.VisitorDetails(DataBinder.Eval(e.Row.DataItem, "AppNo"), Lang)
            gvVisitors.DataSource = MessageResult.list
            gvVisitors.DataBind()
        End If
    End Sub


    Public Sub search()
        Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
        'Dim MapStatus As Integer = securl("VisitStatus").ToString
        If Not String.IsNullOrEmpty(securl("Mode")) Then
            Dim v As New VisitService.VisitorsMaster
            v.AppNo = IIf(securl("txtAppNo").ToString = "", Nothing, securl("txtAppNo").ToString)
            If securl("VisitNo").ToString = "" Then
                v.VisitNo = Nothing
            Else
                v.VisitNo = CInt(securl("VisitNo").ToString)
            End If

            If securl("FromDate").ToString = "" Then
                v.Schedule_FromDate = Nothing
            Else
                v.Schedule_FromDate = securl("FromDate").ToString
            End If

            If securl("ToDate").ToString = "" Then
                v.Schedule_To_Date = Nothing
            Else
                v.Schedule_To_Date = securl("ToDate").ToString
            End If

            If securl("VisitStatus").ToString = "-1" Or securl("VisitStatus").ToString = "" Then
                v.VisitStatus = Nothing
            Else
                v.VisitStatus = securl("VisitStatus").ToString
            End If

            v.VisitYear = txtDocYear.Text

            If securl("SectionID").ToString = "-1" Or securl("SectionID").ToString = "" Then
                v.SectionID = Nothing
            Else
                v.SectionID = securl("SectionID").ToString
            End If

            If securl("DivitionID").ToString = "-1" Or securl("DivitionID").ToString = "" Then
                v.DivisionID = Nothing
            Else
                v.DivisionID = securl("DivitionID").ToString
            End If

            If securl("ddlVisitType").ToString = "-1" Or securl("ddlVisitType").ToString = "" Then
                v.VTypeid = Nothing
            Else
                v.VTypeid = securl("ddlVisitType").ToString
            End If

            'ddlVisitType.SelectedValue = securl("ddlVisitType").ToString
            ddlStatus.SelectedValue = securl("VisitStatus").ToString
            If (securl("Actor") = "2") Or (securl("Actor") = "7") Then
                v.HostUserID = SessionVariables.LoginUser.ID
            Else
                v.HostUserID = Me.ddlHost.SelectedValue
            End If
            'gvVisit.DataSource = VisitorsMasterBll.Search(v, 0, AppUser_type, Lang)
            'gvVisit.DataBind()
            gvSearchBind()
        Else
            'If Not String.IsNullOrEmpty(securl("VisitStatus")) Then
            '    ddlStatus.SelectedValue = securl("VisitStatus")
            'End If
            gvSearchBind()
        End If

    End Sub

    Public Sub gvSearchBind()

        Dim v As New VisitService.VisitorsMaster
        v.AppNo = txtAppNo.Text
        If txtVisitNo.Text = "" Then
            v.VisitNo = 0
        Else
            v.VisitNo = txtVisitNo.Text
        End If
        v.Schedule_FromDate = txtFromDate.DbSelectedDate
        v.Schedule_To_Date = txtTodate.DbSelectedDate
        v.VisitYear = txtDocYear.Text
        v.SectionID = ddlSection.SelectedValue
        v.DivisionID = ddlDivisions.SelectedValue
        v.VisitStatus = ddlStatus.SelectedValue
        v.HostUserID = ddlHost.SelectedValue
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

        Dim MessageResult As VisitService.MessageResultOfVisitorsMaster = obj.Search(v, 0, SessionVariables.LoginUser.UserType, Lang, SessionVariables.LoginUser.CompanyGrpID, 0, 0, "", "", 0)
        Data = MessageResult.Data
        gvVisit.DataSource = Data
        gvVisit.DataBind()

    End Sub



    Protected Sub gvVisit_Sorting(sender As Object, e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvVisit.Sorting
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
        gvVisit.DataSource = dv
        gvVisit.DataBind()

    End Sub

    Protected Sub imgSearch_Click(sender As Object, e As System.EventArgs) Handles imgSearch.Click


        gvSearchBind()
        ' collapse11.Attributes.Add("Class", "panel-collapse")
    End Sub

    Sub gvVisitors_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            If CType(DataBinder.Eval(e.Row.DataItem, "IsBlackList"), Boolean) = True Then
                e.Row.ForeColor = GetColor("#e80131")
                e.Row.Font.Bold = True
            End If
        End If
    End Sub


    'Protected Sub gvVisit_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvVisit.Sorting
    '    If SortDir = "ASC" Then
    '        SortDir = "DESC"
    '    Else
    '        SortDir = "ASC"
    '    End If
    '    SortExepression = e.SortExpression & Space(1) & SortDir
    '    Dim dv As New DataView((ViewState("Data")))
    '    dv.Sort = SortExepression
    '    ViewState("SortExp") = e.SortExpression
    '    SortExep = ViewState("SortExp")
    '    gvVisit.DataSource = dv
    '    gvVisit.DataBind()
    'End Sub
    Protected Sub gvVisit_DataBound(sender As Object, e As System.EventArgs) Handles gvVisit.DataBound
        SetArrowDirection()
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
                Case "Appt_ArrivalTime"
                    gvVisit.HeaderRow.Cells(7).Controls.Add(New LiteralControl(" "))
                    gvVisit.HeaderRow.Cells(7).Controls.Add(img)
                Case "Appt_DepartureTime"
                    gvVisit.HeaderRow.Cells(8).Controls.Add(New LiteralControl(" "))
                    gvVisit.HeaderRow.Cells(8).Controls.Add(img)
            End Select
        End If
    End Sub


End Class
