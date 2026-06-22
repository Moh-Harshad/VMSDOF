
Imports SmartV.UTILITIES
Imports System.Data
Imports System.Reflection

Partial Class Admin_ApplicationSetup
    Inherits BilingualPage


    Public Property Lang As Integer
        Set(value As Integer)
            ViewState("Lang") = value
        End Set
        Get
            Return ViewState("Lang")
        End Get
    End Property
    Public Property ActorsTable As DataTable
        Set(value As DataTable)
            ViewState("ActorsTable") = value
        End Set
        Get
            Return ViewState("ActorsTable")
        End Get
    End Property
    Public Property TransType As Integer
        Set(value As Integer)
            ViewState("TransType") = value
        End Set
        Get
            Return ViewState("TransType")
        End Get
    End Property
    Public Property NotificationSetupTable As DataTable
        Set(value As DataTable)
            ViewState("NotificationSetupTable") = value
        End Set
        Get
            Return ViewState("NotificationSetupTable")
        End Get
    End Property
    Private Sub LoadCompanyGroup()
        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSGroups = obj.CompanyGroup_GetAll(Lang)
            ddlGroup.Items.Clear()
            ' ddlGroup.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlGroup.DataTextField = "CompanyGroupName"
            ddlGroup.DataValueField = "CompanyGroupID"
            ddlGroup.DataSource = MessageResult.Data
            ddlGroup.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub LoadCompanyByID()
        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSGroups = obj.CompanyGroup_GetByID(Lang, ddlGroup.SelectedValue)
            Dim dt As DataTable = MessageResult.Data
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                txtCompanyArabName.Text = dt.Rows(0)("DescAr").ToString
                txtCompanyName.Text = dt.Rows(0)("DescEn").ToString
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            If SessionVariables.CultureInfo.Value = "en-US" Then
                PageHeader1.HeaderText = "Application Setup"
                Lang = 0

            Else
                PageHeader1.HeaderText = "إعدادات البرنامج"
                Lang = 1

            End If

            LoadCompanyGroup()
            LoadCompanyByID()
            GetAppDetails()

            LoadNotifications()
        End If
    End Sub
    Public Sub LoadActors()
        Dim obj As New AppSetupService.AppSetupServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As AppSetupService.MessageResultOfDataTable = obj.GetAllActors(Lang)
        ActorsTable = MessageResult.Data
    End Sub
    Public Sub LoadTransType()
        Try
            Dim obj As New AppSetupService.AppSetupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As AppSetupService.MessageResultOfDataTable = obj.GetAllTransType(Lang)
            rpTransType.DataSource = MessageResult.Data
            rpTransType.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    Public Sub GetAppDetails()

        Try
            Dim obj As New AppSetupService.AppSetupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As AppSetupService.MessageResultOfDataTable = obj.SetupApp_GetByCompanyID(ddlGroup.SelectedValue)
            Dim dt As DataTable = MessageResult.Data

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                'txtCompanyArabName.Text = dt.Rows(0)("OrgArbName").ToString
                'txtCompanyName.Text = dt.Rows(0)("OrgEngName").ToString
                txtVisitInterval.Text = dt.Rows(0)("DefaultVisitInterval").ToString
                txtVisitTime.Text = dt.Rows(0)("DefaultVisitTime").ToString
                txtGP.Text = dt.Rows(0)("DefaultGracePeriod").ToString
                rblAutoClose.SelectedValue = IIf(SessionVariables.setupApp.AutoCloseUnClosedVisits.ToString = "", False, SessionVariables.setupApp.AutoCloseUnClosedVisits.ToString)
                cvAutoClose.Enabled = IIf(SessionVariables.setupApp.AutoCloseUnClosedVisits.ToString = "", False, SessionVariables.setupApp.AutoCloseUnClosedVisits.ToString)
                time.DbSelectedDate = SessionVariables.setupApp.AutoCloseTimeVisits
                txtStartVisitHour.Text = dt.Rows(0)("StartVisitTime").ToString
                txtEndVisitHour.Text = dt.Rows(0)("EndVisitTime").ToString
                ' txtVideoPath.Text = dt.Rows(0)("OnlineVideo").ToString
                txtVehGraceFrom.Text = dt.Rows(0)("VECHILE_GRACE_START_TIME").ToString
                txtVehGraceTo.Text = dt.Rows(0)("VECHILE_GRACE_END_TIME").ToString
                txtCutOfTime.Text = dt.Rows(0)("CutOfTime").ToString
                ddlMultiVisit.SelectedValue = dt.Rows(0)("MultiVisit").ToString
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    Protected Sub btnSaveCompanyDetails_Click(sender As Object, e As System.EventArgs) Handles btnSaveCompanyDetails.Click
        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSGroups = obj.CompanyGroup_Save(ddlGroup.SelectedValue, txtCompanyArabName.Text, txtCompanyName.Text)
            If MessageResult.ErrorCode = 0 Then
                SessionVariables.setupApp.OrgArbName = txtCompanyArabName.Text
                SessionVariables.setupApp.OrgEngName = txtCompanyName.Text
                Messages.ShowMessage(IIf(Lang = 0, Messages.SavingSuccessEn, Messages.SavingSuccessAr), Messages.success, Page)

            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.SavingErrorEn, Messages.SavingErrorAr), Messages.err, Page)
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    Protected Sub btnSaveTimeSettings_Click(sender As Object, e As System.EventArgs) Handles btnSaveTimeSettings.Click
        Try
            Dim obj As New AppSetupService.AppSetupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As AppSetupService.MessageResultOfSetupApp = obj.SaveTimeDetails(txtVisitInterval.Text, txtVisitTime.Text, Convert.ToInt32(txtGP.Text), rblAutoClose.SelectedValue,
                                                         time.DbSelectedDate, 0, 0, SessionVariables.LoginUser.ID, SessionVariables.LoginUser.fullName, txtStartVisitHour.Text, txtEndVisitHour.Text, txtVehGraceFrom.Text, txtVehGraceTo.Text, txtCutOfTime.Text, ddlGroup.SelectedValue, ddlMultiVisit.SelectedValue)
            If MessageResult.ErrorCode = 0 Then
                SessionVariables.setupApp.DefaultVisitInterval = txtVisitInterval.Text
                SessionVariables.setupApp.DefaultVisitTime = txtVisitTime.Text
                SessionVariables.setupApp.AutoCloseUnClosedVisits = rblAutoClose.SelectedValue
                SessionVariables.setupApp.AutoCloseTimeVisits = time.DbSelectedDate
                SessionVariables.setupApp.StartVisitTime = txtStartVisitHour.Text
                SessionVariables.setupApp.EndVisitTime = txtEndVisitHour.Text
                SessionVariables.setupApp.VehicleGraceFrom = txtVehGraceFrom.Text
                SessionVariables.setupApp.VehicleGraceTo = txtVehGraceTo.Text
                SessionVariables.setupApp.CutOfTime = txtCutOfTime.Text
                Messages.ShowMessage(IIf(Lang = 0, Messages.SavingSuccessEn, Messages.SavingSuccessAr), Messages.success, Page)
            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.SavingErrorEn, Messages.SavingErrorAr), Messages.err, Page)
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
    Protected Sub btnSaveNotifications_Click(sender As Object, e As System.EventArgs) Handles btnSaveNotifications.Click
        Dim dt As New DataTable("Notifications")
        dt.Columns.Add("ActorID", System.Type.GetType("System.Int32"))
        dt.Columns.Add("TransType", System.Type.GetType("System.Int32"))
        dt.Columns.Add("SendEmail", System.Type.GetType("System.Int32"))
        dt.Columns.Add("SendSMS", System.Type.GetType("System.Int32"))

        For Each item As RepeaterItem In rpTransType.Items
            Dim rpActors As Repeater = CType(item.FindControl("rpActors"), Repeater)
            For Each row As RepeaterItem In rpActors.Items
                Dim chkSms As CheckBox = CType(row.FindControl("chkSms"), CheckBox)
                Dim chkEmail As CheckBox = CType(row.FindControl("chkEmail"), CheckBox)
                Dim ActorID As Integer = CType(row.FindControl("hfActorID"), HiddenField).Value
                'If chkEmail.Checked Or chkSms.Checked Then
                Dim newRow As DataRow = dt.NewRow()
                newRow("ActorID") = ActorID
                newRow("TransType") = CType(item.FindControl("hfTransType"), HiddenField).Value
                newRow("SendEmail") = IIf(chkEmail.Checked, 1, 0)
                newRow("SendSMS") = IIf(chkSms.Checked, 1, 0)
                dt.Rows.Add(newRow)
                ' End If
            Next

        Next

        If dt.Rows.Count > 0 Then
            Dim obj As New AppSetupService.AppSetupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As AppSetupService.MessageResultOfSetupApp = obj.Save_Notification(dt, ddlGroup.SelectedValue)
            If MessageResult.ErrorCode = 0 Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.SavingSuccessEn, Messages.SavingSuccessAr), Messages.success, Page)
            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.SavingErrorEn, Messages.SavingErrorAr), Messages.err, Page)
            End If
        End If

    End Sub
    Protected Sub rpTransType_ItemDataBound(sender As Object, e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rpTransType.ItemDataBound
        If e.Item.ItemType = ListItemType.AlternatingItem Or e.Item.ItemType = ListItemType.Item Then
            Dim rpActors As Repeater = CType(e.Item.FindControl("rpActors"), Repeater)
            TransType = CInt(DataBinder.Eval(e.Item.DataItem, "TransType"))
            Dim dt As New DataTable

            If TransType = 1 Then
                dt = ActorsTable.Copy
                dt.Rows.Add(5, GetGlobalResourceObject("Strings", "Visitors"))

            ElseIf TransType = 7 Then
                dt.Columns.Add("ActorID", GetType(System.Int16))
                dt.Columns.Add("Name", GetType(System.String))
                dt.Rows.Add(5, GetGlobalResourceObject("Strings", "Visitors"))

            ElseIf TransType = 8 Then
                dt.Columns.Add("ActorID", GetType(System.Int16))
                dt.Columns.Add("Name", GetType(System.String))
                dt.Rows.Add(5, GetGlobalResourceObject("Strings", "Visitors"))

            ElseIf TransType = 9 Then
                dt.Columns.Add("ActorID", GetType(System.Int16))
                dt.Columns.Add("Name", GetType(System.String))
                dt.Rows.Add(5, GetGlobalResourceObject("Strings", "Visitors"))

            ElseIf TransType = 10 Then
                dt.Columns.Add("ActorID", GetType(System.Int16))
                dt.Columns.Add("Name", GetType(System.String))
                'dt.Rows.Add(1, GetGlobalResourceObject("Strings", "Host"))
                dt.Rows.Add(8, GetGlobalResourceObject("Strings", "FocalPoint-EVS"))

            ElseIf TransType = 11 Then
                dt.Columns.Add("ActorID", GetType(System.Int16))
                dt.Columns.Add("Name", GetType(System.String))
                dt.Rows.Add(13, GetGlobalResourceObject("Strings", "ControlCenter"))

            ElseIf TransType = 12 Then
                dt.Columns.Add("ActorID", GetType(System.Int16))
                dt.Columns.Add("Name", GetType(System.String))
                dt.Rows.Add(12, GetGlobalResourceObject("Strings", "VIPParking"))

            ElseIf TransType = 13 Then
                dt.Columns.Add("ActorID", GetType(System.Int16))
                dt.Columns.Add("Name", GetType(System.String))
                dt.Rows.Add(1, GetGlobalResourceObject("Strings", "Host"))

            ElseIf TransType = 15 Then
                dt.Columns.Add("ActorID", GetType(System.Int16))
                dt.Columns.Add("Name", GetType(System.String))
                dt.Rows.Add(8, GetGlobalResourceObject("Strings", "evs"))

            ElseIf TransType = 16 Then
                dt.Columns.Add("ActorID", GetType(System.Int16))
                dt.Columns.Add("Name", GetType(System.String))
                dt.Rows.Add(4, GetGlobalResourceObject("Strings", "Security"))

            ElseIf TransType = 17 Then
                dt.Columns.Add("ActorID", GetType(System.Int16))
                dt.Columns.Add("Name", GetType(System.String))
                dt.Rows.Add(5, GetGlobalResourceObject("Strings", "Visitors"))
                dt.Rows.Add(1, GetGlobalResourceObject("Strings", "Host"))

            ElseIf TransType = 18 Then
                dt.Columns.Add("ActorID", GetType(System.Int16))
                dt.Columns.Add("Name", GetType(System.String))
                dt.Rows.Add(1, GetGlobalResourceObject("Strings", "Host"))

            Else
                dt = ActorsTable.Copy
            End If

            'If TransType = 10 Then
            '    Dim dt As New DataTable
            '    dt = ActorsTable.Copy
            '    dt.Rows.Add(2, GetGlobalResourceObject("Strings", "Receptionist"))
            '    dt.Rows.Add(6, GetGlobalResourceObject("Strings", "Secretary"))
            '    dt.Rows.Add(10, GetGlobalResourceObject("Strings", "FocalPoint-EVS"))
            '    dt.Rows.Add(11, GetGlobalResourceObject("Strings", "FocalPoint-VS"))
            '    rpActors.DataSource = dt
            '    rpActors.DataBind()
            'ElseIf TransType = 11 Or TransType = 12 Then
            '    e.Item.Visible = False

            'ElseIf TransType = 13 Then
            '    Dim dt As New DataTable
            '    dt = ActorsTable.Copy
            '    dt.Rows.Add(6, GetGlobalResourceObject("Strings", "Secretary"))
            '    rpActors.DataSource = dt
            '    rpActors.DataBind()

            'ElseIf TransType = 15 Then
            '    Dim dt As New DataTable
            '    dt.Columns.Add("ActorID", GetType(Integer))
            '    dt.Columns.Add("Name", GetType(String))
            '    dt.Rows.Add(8, GetGlobalResourceObject("Strings", "EVS"))
            '    dt.Rows.Add(9, GetGlobalResourceObject("Strings", "VS"))
            '    dt.Rows.Add(10, GetGlobalResourceObject("Strings", "FocalPoint-EVS"))
            '    dt.Rows.Add(11, GetGlobalResourceObject("Strings", "FocalPoint-VS"))
            '    rpActors.DataSource = dt
            '    rpActors.DataBind()

            'Else
            '    rpActors.DataSource = ActorsTable
            '    rpActors.DataBind()
            'End If

            rpActors.DataSource = dt
            rpActors.DataBind()

        End If
    End Sub
    Protected Sub rpActors_ItemDataBound(sender As Object, e As System.Web.UI.WebControls.RepeaterItemEventArgs)
        If e.Item.ItemType = ListItemType.AlternatingItem Or e.Item.ItemType = ListItemType.Item Then
            Dim ActorID As Integer = CInt(DataBinder.Eval(e.Item.DataItem, "ActorID"))
            Dim filteredRows As DataRow() = NotificationSetupTable.Select("ActorID=" & ActorID & " and TransType=" & TransType)
            If filteredRows.Length > 0 Then
                If filteredRows(0)("SendSMS") = 1 Then
                    CType(e.Item.FindControl("chkSms"), CheckBox).Checked = True
                End If
                If filteredRows(0)("SendEmail") = 1 Then
                    CType(e.Item.FindControl("chkEmail"), CheckBox).Checked = True
                End If
            End If

        End If
    End Sub
    Protected Sub rblAutoClose_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles rblAutoClose.SelectedIndexChanged
        If rblAutoClose.SelectedValue = True Then
            pnlAutoClose.Visible = True
            cvAutoClose.Enabled = True
        Else
            pnlAutoClose.Visible = False
            cvAutoClose.Enabled = False
        End If
    End Sub
    Public Sub NotificationSetup()
        Dim obj As New AppSetupService.AppSetupServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As AppSetupService.MessageResultOfDataTable = obj.SetupNotification_GetByCompanyID(ddlGroup.SelectedValue)
        NotificationSetupTable = MessageResult.Data
    End Sub

    Private Sub ddlGroup_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlGroup.SelectedIndexChanged
        LoadCompanyByID()
        GetAppDetails()
        LoadNotifications()
    End Sub

    Public Sub LoadNotifications()

        LoadActors()
        NotificationSetup()
        LoadTransType()
    End Sub
End Class
