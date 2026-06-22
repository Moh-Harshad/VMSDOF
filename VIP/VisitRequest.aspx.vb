
Imports System.Data
Imports System.Reflection
Imports CipherSecurity
Imports SmartV.UTILITIES

Partial Class VIP_VisitRequest
    Inherits BilingualPage

    Property Lang() As Integer
        Get
            Return ViewState("Lang")
        End Get
        Set(ByVal value As Integer)
            ViewState("Lang") = value
        End Set
    End Property

    Public Property Mode As String
        Get
            Return ViewState("Mode")

        End Get
        Set(ByVal value As String)
            ViewState("Mode") = value
        End Set
    End Property

    Private Property AppNo() As String
        Get
            If String.IsNullOrEmpty(ViewState("AppNo")) Then
                Return ""
            Else
                Return ViewState("AppNo")
            End If

        End Get
        Set(ByVal value As String)
            ViewState("AppNo") = value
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
    Property VisitorID() As Long
        Get
            Return ViewState("VisitorID")
        End Get
        Set(ByVal value As Long)
            ViewState("VisitorID") = value
        End Set
    End Property
    Property VehicleID() As Long
        Get
            Return ViewState("VehicleID")
        End Get
        Set(ByVal value As Long)
            ViewState("VehicleID") = value
        End Set
    End Property

    Public Property DtVisitors() As DataTable
        Get
            Return ViewState("DtVisitors")
        End Get
        Set(ByVal value As DataTable)
            ViewState("DtVisitors") = value
        End Set
    End Property
    Public Property DtVehicles() As DataTable
        Get
            Return ViewState("DtVehicles")
        End Get
        Set(ByVal value As DataTable)
            ViewState("DtVehicles") = value
        End Set
    End Property

    Public Sub LoadEmirates()
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword


            ddlEmirates.Items.Clear()
            ddlEmirates.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            Dim MessageResult As LookupService.MessageResultOfEmirates = obj.Emirates_GetActive(Lang)
            ddlEmirates.DataTextField = "EmiratesName"
            ddlEmirates.DataValueField = "EmiratesID"
            ddlEmirates.DataSource = MessageResult.Data
            ddlEmirates.DataBind()

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Public Sub LoadBuildings()
        Try

            ddlBuildings.Items.Clear()
            ddlBuildings.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))

            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpBuildings = obj.GetBuildingsByCompanyGroupID(Lang, SessionVariables.LoginUser.CompanyGrpID)
            ddlBuildings.DataTextField = "BuildingName"
            ddlBuildings.DataValueField = "BuildingID"
            ddlBuildings.DataSource = MessageResult.Data
            ddlBuildings.DataBind()

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    Public Sub LoadNationality()
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As LookupService.MessageResultOfLkpNationality = obj.GetAllNationalities(Lang, 1)
            ddlVisitorNationality.Items.Clear()
            ddlVisitorNationality.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlVisitorNationality.DataTextField = IIf(Lang = 0, "DescEn", "DescAr")
            ddlVisitorNationality.DataValueField = "NationalityID"
            ddlVisitorNationality.DataSource = MessageReult.list
            ddlVisitorNationality.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    Public Sub LoadFloors()
        Try
            ddlFloor.Items.Clear()
            ddlFloor.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            If ddlBuildings.SelectedValue > 0 Then

                Dim obj As New LookupService.LookupServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As LookupService.MessageResultOfLkpFloors = obj.GetFloorByBuildingID(ddlBuildings.SelectedValue, 1, SessionVariables.LoginUser.ID, Lang)
                ddlFloor.DataTextField = "FloorName"
                ddlFloor.DataValueField = "FloorID"
                ddlFloor.DataSource = MessageResult.list
                ddlFloor.DataBind()
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
    Public Sub LoadVisitReason()
        Try
            ddlVisitSubject.Items.Clear()
            ddlVisitSubject.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))

            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpVisitReasons = obj.GetAllReason(1)
            ddlVisitSubject.DataTextField = Desc
            ddlVisitSubject.DataValueField = "ResID"
            ddlVisitSubject.DataSource = MessageResult.list
            ddlVisitSubject.DataBind()

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    Public Sub LoadMeetingLocations()
        Try
            ddlMeetingLocation.Items.Clear()
            ddlMeetingLocation.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "Other"), 0))
            ddlMeetingLocation.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            If ddlFloor.SelectedValue > 0 Then
                Dim obj As New LookupService.LookupServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As LookupService.MessageResultOfLkpRooms = obj.MeetingLocation_GetByFloorID(ddlFloor.SelectedValue, 1, Lang)
                ddlMeetingLocation.DataTextField = "RoomName"
                ddlMeetingLocation.DataValueField = "RoomID"
                ddlMeetingLocation.DataSource = MessageResult.Data
                ddlMeetingLocation.DataBind()
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
    Public Sub LoadBuildingDetails()
        Try
            ddlParkingType.Items.Clear()
            ' ddlVisitType.Items.Clear()

            If ddlBuildings.SelectedValue > 0 Then
                Dim obj As New LookupService.LookupServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As LookupService.MessageResultOfLkpBuildings = obj.GetBuildingById(ddlBuildings.SelectedValue)
                Dim ds As DataSet = MessageResult.ds
                If ds.Tables.Count > 0 Then
                    Dim dtBuilding As DataTable = ds.Tables(0)
                    If dtBuilding IsNot Nothing AndAlso dtBuilding.Rows.Count > 0 Then
                        If dtBuilding(0)("IsVipParking").ToString = 1 Then
                            ddlParkingType.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "VIPParking"), "1"))
                        End If

                        If dtBuilding(0)("IsCeoParking").ToString = 1 Then
                            ddlParkingType.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "CEOVIPParking"), "2"))
                        End If

                        'If dtBuilding(0)("IsVs").ToString = 1 Then
                        '    ddlVisitType.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "VisitorsService"), "2"))
                        'End If

                        'If dtBuilding(0)("IsEvs").ToString = 1 Then
                        '    ddlVisitType.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ExecutiveVisitorsService"), "1"))
                        '    If (CtlCommon.VIP_EnableVisitType) Then
                        '        ddlVisitType.SelectedValue = "1"
                        '        ddlVisitType.Enabled = False
                        '    End If

                        'End If
                    End If
                End If

                'ElseIf ddlBuildings.SelectedValue = 0 Then

                '    If SessionVariables.LoginUser.UserType = 8 Or SessionVariables.LoginUser.UserType = 10 Then
                '        ddlVisitType.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ExecutiveVisitorsService"), "1"))

                '    ElseIf SessionVariables.LoginUser.UserType = 9 Or SessionVariables.LoginUser.UserType = 11 Then
                '        ddlVisitType.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "VisitorsService"), "2"))

                '    ElseIf SessionVariables.LoginUser.UserType = 2 Then
                '        ddlVisitType.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "VisitorsService"), "2"))

                '    End If
            End If
            ddlParkingType.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            'If (Not CtlCommon.VIP_EnableVisitType) Then
            '    ddlVisitType.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            'End If

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
    Public Sub LoadEntryPoints()
        Try
            ddlEntryPoint.Items.Clear()
            ddlEntryPoint.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "Other"), 0))
            ddlEntryPoint.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))

            If ddlBuildings.SelectedValue > 0 Then
                Dim obj As New LookupService.LookupServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As LookupService.MessageResultOfLkpGates = obj.Gates_GetByBuildingID(ddlBuildings.SelectedValue, Lang)
                ddlEntryPoint.DataTextField = "GateName"
                ddlEntryPoint.DataValueField = "GateID"
                ddlEntryPoint.DataSource = MessageResult.Data
                ddlEntryPoint.DataBind()
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
    Public Sub LoadFocalPoint(UserType As Integer)
        Try
            ddlFocalPoint.Items.Clear()
            ddlFocalPoint.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))

            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.VIP_SysUsers_GetFocalPoint(UserType, SessionVariables.LoginUser.ID)
            ddlFocalPoint.DataTextField = "User_FullName"
            ddlFocalPoint.DataValueField = "ID"
            ddlFocalPoint.DataSource = MessageResult.Data
            ddlFocalPoint.DataBind()

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
    Private Sub VIP_VisitRequest_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then

            Dim formID As String = "260"

            If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
                Response.Redirect("~/default/Logout.aspx", False)
            End If

            If SessionVariables.CultureInfo.Value = "en-US" Then
                Lang = 0
                Desc = "DescEn"
                VisitsTitle.HeaderText = "Visit Request - VIP"
            Else
                Lang = 1
                Desc = "DescAr"
                VisitsTitle.HeaderText = "طلب زيارة- كبار الزوار"
            End If

            txtStartDateFrom.MinDate = DateTime.Now
            txtStartDateFrom.DbSelectedDate = DateTime.Now

            txtEndDateFrom.MinDate = DateTime.Now
            txtEndDateFrom.DbSelectedDate = DateTime.Now

            If SessionVariables.setupApp.MultiVisit = 1 Then
                txtEndDateFrom.Enabled = True
                txtEndDateFrom.DatePopupButton.Visible = True
            Else
                txtEndDateFrom.Enabled = False
                txtEndDateFrom.DatePopupButton.Visible = False
            End If

            txtTimeFrom.Text = DateTime.Now.ToString("hh:mm tt")
            txtTimeTo.Text = DateTime.Now.AddHours(1).ToString("hh:mm tt")
            InitDataTables()
            LoadNationality()
            LoadEmirates()

            LoadFocalPoint(SessionVariables.LoginUser.UserType)
            Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
            If Not String.IsNullOrEmpty(securl("Mode")) Then
                Mode = securl("Mode")
            End If

            If Not String.IsNullOrEmpty(securl("AppNo")) Then
                AppNo = securl("AppNo")
                VisitHeader1.VisitType = 1
                VisitHeader1.GetData(AppNo)
                VisitHeader1.Visible = True

                'VisitTrans1.AppNo = AppNo
                'VisitTrans1.Lang = Lang

                VisitDetails()
                LoadVisitors()
                LoadVehicles()

                '' btnSaveVisit.Visible = False


                'pnlAction.Visible = True

                If Mode = "V" Then
                    Helper.EnableControls(UpdatePanel1, False)
                    hidenFieldHideButtons.Value = "V"
                    'pnlVisitors.Visible = False
                    'pnlVehicle.Visible = False

                    gvVisitors.Columns(8).Visible = False
                    gvVehicle.Columns(7).Visible = False

                    ' pnlActionHeader.Visible = False
                    'pnlActionButtons.Visible = False
                    'divTrans.Attributes("class") = ""
                End If

            Else
                LoadVisitReason()
                LoadBuildings()
                If SessionVariables.LoginUser.BuildingID > 0 Then
                    ddlBuildings.SelectedValue = SessionVariables.LoginUser.BuildingID
                End If
                LoadFloors()
                LoadMeetingLocations()
                LoadBuildingDetails()
                LoadEntryPoints()

                ''  btnSaveVisit.Visible = True
                'pnlActionHeader.Visible = False
                'pnlActionButtons.Visible = False
                'pnlActionTrans.Visible = False
            End If

            'If SessionVariables.LoginUser.UserType = 2 Or SessionVariables.LoginUser.UserType = 6 Or SessionVariables.LoginUser.UserType = 8 Then
            '    ddlVisitType.AutoPostBack = True
            'Else
            '    ddlVisitType.AutoPostBack = False
            'End If

            'If SessionVariables.LoginUser.UserType = 2 Or SessionVariables.LoginUser.UserType = 8 Then
            '    ddlEntryPoint.AutoPostBack = True
            '    'pnlRequestBy.Visible = True
            'Else
            '    ddlEntryPoint.AutoPostBack = False
            '    'pnlRequestBy.Visible = False
            'End If
            If SessionVariables.LoginUser.UserType = 8 Or SessionVariables.LoginUser.IsEvs = 1 Then
                pnlFocalPoint.Enabled = True
                pnlFocalPoint.Visible = True
            End If
            LoadStatus()

        End If
    End Sub
    Public Sub VisitDetails()
        Try
            If Not String.IsNullOrEmpty(AppNo) Then
                Dim obj As New VisitService.VisitServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As VisitService.MessageResultOfVipVisit = obj.VIP_Visit_GetByAppNo(AppNo, Lang)
                Dim dt As DataTable = MessageResult.Data
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    txtTimeFrom.Text = dt.Rows(0)("ArrivalTime").ToString
                    txtTimeTo.Text = dt.Rows(0)("DepartureTime").ToString
                    txtHost.Text = dt.Rows(0)("HostFullName").ToString
                    hfHostID.Value = dt.Rows(0)("HostID").ToString
                    txtExtension.Text = dt.Rows(0)("HostExtension").ToString
                    txtRequestBy.Text = dt.Rows(0)("RequestedBy").ToString
                    txtGuestTotal.Text = dt.Rows(0)("NumberOfGuest").ToString
                    txtVisitNotes.Text = dt.Rows(0)("Notes").ToString
                    'chkSameDate.Checked = dt.Rows(0)("isSingleDayVisit")
                    If Not String.IsNullOrEmpty(dt.Rows(0)("ArrivalDate").ToString) Then
                        Dim VisitDate As Date = CDate(dt.Rows(0)("ArrivalDate").ToString)

                        If VisitDate >= Date.Now Then
                            txtStartDateFrom.MinDate = Date.Now
                        Else
                            txtStartDateFrom.MinDate = VisitDate
                        End If
                    End If
                    txtStartDateFrom.SelectedDate = dt.Rows(0)("ArrivalDate").ToString

                    If Not String.IsNullOrEmpty(dt.Rows(0)("DepartureDate").ToString) Then
                        Dim VisitEndDate As Date = CDate(dt.Rows(0)("DepartureDate").ToString)

                        If VisitEndDate >= Date.Now Then
                            txtEndDateFrom.MinDate = Date.Now
                        Else
                            txtEndDateFrom.MinDate = VisitEndDate
                        End If
                    End If
                    txtEndDateFrom.SelectedDate = dt.Rows(0)("DepartureDate").ToString


                    LoadBuildings()
                    If CInt(dt.Rows(0)("BuildingID").ToString) > 0 Then
                        ddlBuildings.SelectedValue = dt.Rows(0)("BuildingID").ToString
                    End If

                    LoadFloors()
                    If CInt(dt.Rows(0)("FloorID").ToString) > 0 Then
                        ddlFloor.SelectedValue = dt.Rows(0)("FloorID").ToString
                    End If

                    'MeetingLocationSettings()
                    LoadMeetingLocations()
                    txtMeetingLocation.Text = dt.Rows(0)("MeetingLocationName").ToString

                    If CInt(dt.Rows(0)("MeetingLocationID").ToString) > 0 Then
                        ddlMeetingLocation.SelectedValue = dt.Rows(0)("MeetingLocationID").ToString
                        pnltxtMeetingLocation.Enabled = False
                        pnltxtMeetingLocation.Visible = False
                    Else
                        ddlMeetingLocation.SelectedValue = 0
                        pnltxtMeetingLocation.Enabled = True
                        pnltxtMeetingLocation.Visible = True
                    End If

                    LoadBuildingDetails()

                    'If CInt(dt.Rows(0)("VipVisitTypeID").ToString) > 0 Then
                    '    ddlVisitType.SelectedValue = dt.Rows(0)("VipVisitTypeID").ToString
                    'End If

                    If CInt(dt.Rows(0)("ParkingTypeID").ToString) > 0 Then
                        ddlParkingType.SelectedValue = dt.Rows(0)("ParkingTypeID").ToString
                    End If

                    'ddlVisitType.SelectedValue = -1
                    'VisitTypeSettings()

                    If CInt(dt.Rows(0)("FocalPointID").ToString) > 0 Then
                        ddlFocalPoint.SelectedValue = dt.Rows(0)("FocalPointID").ToString
                    End If

                    LoadEntryPoints()
                    If CInt(dt.Rows(0)("EntryPointID").ToString) > 0 Then
                        ddlEntryPoint.SelectedValue = dt.Rows(0)("EntryPointID").ToString
                        txtEntryPoint.Text = dt.Rows(0)("EntryPointName").ToString
                        pnltxtEntryPoint.Enabled = False
                        pnltxtEntryPoint.Visible = False
                    Else
                        ddlEntryPoint.SelectedValue = 0
                        txtEntryPoint.Text = dt.Rows(0)("EntryPointName").ToString
                        pnltxtEntryPoint.Enabled = True
                        pnltxtEntryPoint.Visible = True
                    End If


                    LoadVisitReason()
                    If CInt(dt.Rows(0)("VisitSubjectID").ToString) > 0 Then
                        ddlVisitSubject.SelectedValue = dt.Rows(0)("VisitSubjectID").ToString
                    End If

                End If
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    Private Sub ddlBuildings_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlBuildings.SelectedIndexChanged
        'If ddlBuildings.SelectedValue = 0 Then
        '    rfBuildings.Enabled = False

        '    pnlBuilding.Enabled = True
        '    pnlBuilding.Visible = True

        'Else
        '    rfBuildings.Enabled = True

        '    pnlBuilding.Enabled = False
        '    pnlBuilding.Visible = False
        'End If
        'txtBuildingName.Text = ""

        'FloorSettings()
        LoadFloors()

        'MeetingLocationSettings()
        LoadMeetingLocations()

        LoadEntryPoints()
        EntryPointSettings()

        LoadBuildingDetails()
        'VisitTypeSettings()
    End Sub

    Protected Sub btnHost_Click(sender As Object, e As System.EventArgs) Handles btnHost.Click
        Try
            If String.IsNullOrEmpty(hfHostID.Value) Then
                ddlBuildings.SelectedValue = -1

                'FloorSettings()
                LoadFloors()

                ' MeetingLocationSettings()
                LoadMeetingLocations()


                LoadEntryPoints()
                EntryPointSettings()

                LoadBuildingDetails()
                'VisitTypeSettings()

            Else
                Dim obj As New SysUsersService.SysUsersServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.GetActiveWID(hfHostID.Value)
                Dim data As DataTable = MessageResult.Data

                If data IsNot Nothing AndAlso data.Rows.Count > 0 Then
                    txtExtension.Text = data.Rows(0)("Extension").ToString

                    LoadBuildings()
                    Try
                        If Not String.IsNullOrEmpty(data.Rows(0)("Def_BuildingID").ToString) Then
                            ddlBuildings.SelectedValue = data.Rows(0)("Def_BuildingID").ToString
                        Else
                            If ddlBuildings.Items.Count >= 2 Then
                                ddlBuildings.SelectedIndex = 1
                            End If
                        End If
                    Catch ex As Exception
                        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
                    End Try

                    'FloorSettings()
                    LoadFloors()
                    Try
                        If Not String.IsNullOrEmpty(data.Rows(0)("Def_FloorID").ToString) Then
                            ddlFloor.SelectedValue = data.Rows(0)("Def_FloorID").ToString
                        End If
                    Catch ex As Exception
                        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
                    End Try

                    'MeetingLocationSettings()
                    LoadMeetingLocations()

                    LoadEntryPoints()
                    EntryPointSettings()

                    LoadBuildingDetails()

                    'VisitTypeSettings()

                Else
                    Messages.ShowMessage(IIf(Lang = 0, Messages.AppProcessErrorEn, Messages.AppProcessErrorAr), Messages.err, Page)
                End If

            End If

            'rfBuildings.Enabled = True
            'txtBuildingName.Text = ""
            'pnlBuilding.Enabled = False
            'pnlBuilding.Visible = False

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
    'Public Sub FloorSettings()
    '    If ddlBuildings.SelectedValue = 0 Then
    '        pnlDDLFloor.Enabled = False
    '        pnlDDLFloor.Visible = False
    '        txtFloor.Text = ""
    '        pnltxtFloor.Enabled = True
    '        pnltxtFloor.Visible = True
    '    Else
    '        pnlDDLFloor.Enabled = True
    '        pnlDDLFloor.Visible = True
    '        txtFloor.Text = ""
    '        pnltxtFloor.Enabled = False
    '        pnltxtFloor.Visible = False
    '    End If
    'End Sub
    'Public Sub MeetingLocationSettings()
    '    If ddlBuildings.SelectedValue = 0 Then
    '        pnlDDLMeetingLocation.Enabled = False
    '        pnlDDLMeetingLocation.Visible = False
    '        txtMeetingLocation.Text = ""
    '        pnltxtMeetingLocation.Enabled = True
    '        pnltxtMeetingLocation.Visible = True
    '    Else
    '        pnlDDLMeetingLocation.Enabled = True
    '        pnlDDLMeetingLocation.Visible = True
    '        txtMeetingLocation.Text = ""
    '        pnltxtMeetingLocation.Enabled = False
    '        pnltxtMeetingLocation.Visible = False
    '    End If
    'End Sub
    Public Sub EntryPointSettings()
        If ddlEntryPoint.SelectedValue = 0 Then

            txtEntryPoint.Text = ""
            pnltxtEntryPoint.Enabled = True
            pnltxtEntryPoint.Visible = True
        Else

            txtEntryPoint.Text = ""
            pnltxtEntryPoint.Enabled = False
            pnltxtEntryPoint.Visible = False
        End If
    End Sub
    'Public Sub VisitTypeSettings()
    '    Dim FocalPointType As Integer = 0
    '    If ddlVisitType.SelectedValue IsNot "" And ddlVisitType.SelectedValue = 1 And (SessionVariables.LoginUser.UserType = 8 Or SessionVariables.LoginUser.UserType = 10) Then 'EVS & UserType = EVS
    '        FocalPointType = 10 'UserType: EVS focal point

    '        pnlFocalPoint.Enabled = True
    '        pnlFocalPoint.Visible = True

    '    ElseIf ddlVisitType.SelectedValue IsNot "" And ddlVisitType.SelectedValue = 2 And (SessionVariables.LoginUser.UserType = 2 Or SessionVariables.LoginUser.UserType = 9 Or SessionVariables.LoginUser.UserType = 11) Then 'VS & UserType = VS
    '        FocalPointType = 11 'UserType: VS focal point

    '        pnlFocalPoint.Enabled = True
    '        pnlFocalPoint.Visible = True

    '    Else
    '        pnlFocalPoint.Enabled = False
    '        pnlFocalPoint.Visible = False
    '    End If
    '    LoadFocalPoint(FocalPointType)
    'End Sub
    Private Sub ddlEntryPoint_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlEntryPoint.SelectedIndexChanged
        EntryPointSettings()
    End Sub
    'Private Sub ddlVisitType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlVisitType.SelectedIndexChanged
    '    VisitTypeSettings()
    '    If Not String.IsNullOrEmpty(AppNo) Then
    '        LoadStatus()
    '    End If
    'End Sub
    Public Sub SaveVisit()


        Try
            Dim VisitDate As DateTime = txtStartDateFrom.DbSelectedDate
            Dim VisitEndDate As DateTime = IIf(SessionVariables.setupApp.MultiVisit = 1, txtEndDateFrom.DbSelectedDate, VisitDate)
            Dim VisitEndDateNew As DateTime
            Dim m As String = VisitDate.ToString("MM")
            Dim d As String = VisitDate.ToString("dd")
            Dim y As String = VisitDate.ToString("yyyy")

            'Try
            '    VisitDateNew = DateTime.ParseExact(d & "/" & m & "/" & y, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("MM/dd/yyyy")
            'Catch ex As Exception
            '    VisitDateNew = VisitDate
            'End Try

            'Try
            '    VisitDateNew = DateTime.ParseExact(d & "/" & m & "/" & y, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("MM/dd/yyyy")
            'Catch ex As Exception
            '    VisitDateNew = VisitEndDate
            'End Try

            'Dim DateNow As DateTime
            'Try
            '    DateNow = DateTime.ParseExact(DateTime.Now.ToString("dd") & "/" & DateTime.Now.ToString("MM") & "/" & DateTime.Now.ToString("yyyy"), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("MM/dd/yyyy")

            'Catch ex As Exception
            '    DateNow = DateTime.Now
            'End Try
            VisitEndDateNew = New DateTime(VisitEndDate.Year, VisitEndDate.Month, VisitEndDate.Day, CDate(txtTimeTo.Text).Hour, CDate(txtTimeTo.Text).Minute, 0)

            If VisitEndDateNew.Ticks < DateTime.Now.Ticks Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.CurrentStartVisitDateEn, Messages.CurrentStartVisitDateAr), Messages.info, Me)
                Exit Sub
            End If




            Dim vm As New VisitService.VipVisit

            vm.AppNo = AppNo
            vm.HostID = hfHostID.Value
            vm.HostFullName = txtHost.Text

            vm.EntryPointID = ddlEntryPoint.SelectedValue
            If ddlEntryPoint.SelectedValue = 0 Then
                vm.EntryPointName = txtEntryPoint.Text
            Else
                vm.EntryPointName = ddlEntryPoint.SelectedItem.Text
            End If


            vm.BuildingID = ddlBuildings.SelectedValue
            vm.BuildingName = ddlBuildings.SelectedItem.Text

            vm.FloorID = ddlFloor.SelectedValue
            vm.FloorName = ddlFloor.SelectedItem.Text

            If ddlMeetingLocation.SelectedValue = 0 Then
                vm.MeetingLocationID = 0
                vm.MeetingLocationName = txtMeetingLocation.Text
            Else
                vm.MeetingLocationID = ddlMeetingLocation.SelectedValue
                vm.MeetingLocationName = ddlMeetingLocation.SelectedItem.Text
            End If


            If (ddlFocalPoint.SelectedIndex > -1) Then
                vm.FocalPointID = ddlFocalPoint.SelectedValue
            End If

            If ddlFocalPoint.SelectedIndex > -1 Then
                vm.FocalPointName = ddlFocalPoint.SelectedItem.Text
            End If

            If Not String.IsNullOrEmpty(txtTimeFrom.Text) Then
                vm.ArrivalTime = Convert.ToDateTime(txtTimeFrom.Text)
            End If

            If Not String.IsNullOrEmpty(txtTimeTo.Text) Then
                vm.DepartureTime = Convert.ToDateTime(txtTimeTo.Text)
            End If

            vm.ArrivalDate = txtStartDateFrom.SelectedDate
            vm.DepartureDate = IIf(SessionVariables.setupApp.MultiVisit = 1, txtEndDateFrom.SelectedDate, txtStartDateFrom.SelectedDate)
            vm.EndDate = txtEndDateFrom.SelectedDate
            If (ddlVisitSubject.SelectedIndex > 0) Then
                vm.VisitSubject = ddlVisitSubject.SelectedValue
                vm.MeetingReason = ddlVisitSubject.SelectedItem.Text
            End If
            vm.isSingleDayVisit = 0
            vm.Notes = txtVisitNotes.Text
            vm.AppSourceID = 1
            vm.HostExtension = txtExtension.Text
            vm.RequestedBy = txtRequestBy.Text
            vm.CreatedID = SessionVariables.LoginUser.ID
            vm.CreatedFullName = SessionVariables.LoginUser.fullName

            If String.IsNullOrEmpty(txtGuestTotal.Text) Then
                vm.NumberOfGuest = 0
            Else
                vm.NumberOfGuest = txtGuestTotal.Text
            End If
            vm.ParkingTypeID = ddlParkingType.SelectedValue
            vm.VipVisitTypeID = ddlVisitType.SelectedValue

            '' Update the datatables Before Save
            Dim visitorDt As DataTable = New DataTable
            Dim vehiclesDt As DataTable = New DataTable


            visitorDt.Columns.Add("VisitorID", Type.GetType("System.Int64"))
            visitorDt.Columns.Add("Title", Type.GetType("System.String"))
            visitorDt.Columns.Add("Name", Type.GetType("System.String"))
            visitorDt.Columns.Add("Company", Type.GetType("System.String"))
            visitorDt.Columns.Add("Phone", Type.GetType("System.String"))
            visitorDt.Columns.Add("IsFocalPoint", Type.GetType("System.Int32"))
            visitorDt.Columns.Add("Email", Type.GetType("System.String"))
            visitorDt.Columns.Add("NationalityID", Type.GetType("System.Int32"))

            vehiclesDt.Columns.Add("VehicleID", Type.GetType("System.Int64"))
            vehiclesDt.Columns.Add("PlateNo", Type.GetType("System.String"))
            vehiclesDt.Columns.Add("PlateColor", Type.GetType("System.String"))
            vehiclesDt.Columns.Add("CategoryNo", Type.GetType("System.String"))
            vehiclesDt.Columns.Add("VehicleType", Type.GetType("System.String"))
            vehiclesDt.Columns.Add("DriverName", Type.GetType("System.String"))
            vehiclesDt.Columns.Add("Mobile", Type.GetType("System.String"))
            vehiclesDt.Columns.Add("EmiratesID", Type.GetType("System.Int32"))

            For Each drVisit As DataRow In DtVisitors.Rows
                Dim dr As DataRow = visitorDt.NewRow
                dr("VisitorID") = If((Convert.ToBoolean(drVisit("NewVisitor")) = False), Convert.ToInt64(drVisit("VisitorID")), 0)
                dr("Title") = drVisit("Title")
                dr("Name") = drVisit("Name")
                dr("Company") = drVisit("Company")
                dr("IsFocalPoint") = Convert.ToInt32(drVisit("IsFocalPoint"))
                dr("Phone") = drVisit("Phone")
                dr("Email") = drVisit("Email")
                dr("NationalityID") = Convert.ToInt32(drVisit("NationalityID"))
                visitorDt.Rows.Add(dr)
                visitorDt.AcceptChanges()

            Next
            For Each drVehicles As DataRow In DtVehicles.Rows
                Dim dr As DataRow = vehiclesDt.NewRow
                dr("VehicleID") = If((Convert.ToBoolean(drVehicles("NewVehicle")) = False), Convert.ToInt64(drVehicles("VehicleID")), 0)
                dr("PlateNo") = drVehicles("PlateNo")
                dr("PlateColor") = drVehicles("PlateColor")
                dr("CategoryNo") = drVehicles("CategoryNo")
                dr("VehicleType") = drVehicles("VehicleType")
                dr("DriverName") = drVehicles("DriverName")
                dr("Mobile") = drVehicles("Mobile")
                dr("EmiratesID") = drVehicles("EmiratesID")
                vehiclesDt.Rows.Add(dr)
                vehiclesDt.AcceptChanges()
            Next

            vehiclesDt.TableName = "VehiclesDataTable"
            visitorDt.TableName = "VisitorDataTable"
            ''End Update After Save

            Dim obj As New VisitService.VisitServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As VisitService.MessageResultOfVipVisit = obj.VIP_VisitMaster_Save(vm, visitorDt, vehiclesDt)

            If MessageReult.ErrorCode = 0 Then

                If String.IsNullOrEmpty(AppNo) Then
                    LoadStatus()

                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "VipActiveTab();", True)

                    'VisitTrans1.AppNo = MessageReult.Entity.AppNo
                    'VisitTrans1.gvTransLogBind()
                    'VisitTrans1.LoadDiagram()
                    'pnlActionHeader.Visible = True
                    'pnlActionButtons.Visible = True
                    'pnlActionTrans.Visible = True
                End If

                AppNo = MessageReult.Entity.AppNo
                VisitHeader1.VisitType = 1
                VisitHeader1.GetData(AppNo)
                VisitHeader1.Visible = True

                'StatusBind()
                '' btnSaveVisit.Visible = False
                'pnlAction.Visible = True

                Messages.ShowMessage(IIf(Lang = 0, Messages.SavingSuccessEn, Messages.SavingSuccessAr), Messages.success, Me)
            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.SavingErrorEn, Messages.SavingErrorAr), Messages.err, Me)

            End If

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            Messages.ShowMessage(IIf(Lang = 0, Messages.SavingErrorEn, Messages.SavingErrorAr), Messages.err, Me)
        End Try

    End Sub
    Private Sub btnDraftSave_Click(sender As Object, e As EventArgs) Handles btnDraftSave.Click
        SaveVisit()
    End Sub

    Private Sub btnSaveVisitor_Click(sender As Object, e As EventArgs) Handles btnSaveVisitor.Click
        SaveVisitors()
    End Sub
    Public Sub SaveVisitors()
        If String.IsNullOrEmpty(AppNo) Then
            ''  Messages.ShowMessage(IIf(Lang = 0, Messages.AppNoEn, Messages.AppNoAr), Messages.info, Page)
            '' AppNo = Guid.NewGuid().ToString()
        End If

        Dim v As New VisitorService.VipVisitor()
        v.IsFocalPoint = ddlVisitorType.SelectedValue
        v.Name = txtVisitorName.Text
        v.Title = txtVisitorTitle.Text
        v.Company = txtVisitorCompany.Text
        v.Phone = txtVisitorContactNo.Text
        v.VisitorID = VisitorID

        v.AppNo = AppNo
        v.CreatedID = SessionVariables.LoginUser.ID
        v.CreatedFullName = SessionVariables.LoginUser.fullName
        If (ddlVisitorNationality.SelectedIndex > 0) Then
            v.NationalityID = ddlVisitorNationality.SelectedValue
            v.NationalityName = ddlVisitorNationality.SelectedItem.Text
        Else
            v.NationalityID = 0
            v.NationalityName = ""
        End If

        v.Email = txtVisitorEmail.Text

        AddVisitors(v)
        'Dim MessageReult As VisitorService.MessageResultOfVipVisitor = New VisitorService.VisitorServiceSoapClient().VIP_Visitor_Save(v)

        'If MessageReult.ErrorCode = 0 Then
        '    ClearVisitor()
        '    LoadVisitors()
        '    Messages.ShowMessage(IIf(Lang = 0, Messages.SavingSuccessEn, Messages.SavingSuccessAr), Messages.success, Page)

        'ElseIf MessageReult.ErrorCode = -100 Then
        '    Messages.ShowMessage(IIf(Lang = 0, Messages.MaxVisitorsEn, Messages.MaxVisitorsAr), Messages.info, Page)

        'ElseIf MessageReult.ErrorCode = -102 Then
        '    Messages.ShowMessage(IIf(Lang = 0, Messages.MaxVisitorsPerRequestEn, Messages.MaxVisitorsPerRequestAr), Messages.info, Page)

        'Else
        '    Messages.ShowMessage(IIf(Lang = 0, Messages.SavingErrorEn, Messages.SavingErrorAr), Messages.err, Page)

        'End If

    End Sub
    Public Sub ClearVisitor()
        VisitorID = 0
        ddlVisitorType.SelectedValue = 0
        txtVisitorTitle.Text = ""
        txtVisitorName.Text = ""
        txtVisitorCompany.Text = ""
        txtVisitorContactNo.Text = ""
        txtVisitorEmail.Text = ""
        ddlVisitorNationality.SelectedIndex = -1
    End Sub
    Public Sub AddVisitors(ByVal visistor As VisitorService.VipVisitor)
        Try

            If visistor IsNot Nothing And visistor.VisitorID > 0 Then
                Dim myRow As Data.DataRow = Me.DtVisitors.Rows.Find(visistor.VisitorID)
                myRow("AppNo") = visistor.AppNo
                myRow("Title") = visistor.Title
                myRow("Name") = visistor.Name
                myRow("Company") = visistor.Company
                myRow("IsFocalPoint") = visistor.IsFocalPoint
                myRow("CreatedID") = visistor.CreatedID
                myRow("CreatedFullName") = visistor.CreatedFullName
                myRow("Phone") = visistor.Phone
                myRow("Email") = visistor.Email
                myRow("NationalityID") = visistor.NationalityID
                myRow("Nationality") = visistor.NationalityName


            ElseIf (Not visistor Is Nothing) Then
                Dim dr As DataRow = Me.DtVisitors.NewRow
                Dim ticks As Long = (Date.Parse(DateTime.Now)).Ticks
                dr("VisitorID") = If(Not (VisitorID = 0), VisitorID, ticks)
                dr("AppNo") = visistor.AppNo
                dr("Title") = visistor.Title
                dr("Name") = visistor.Name
                dr("Company") = visistor.Company
                dr("IsFocalPoint") = visistor.IsFocalPoint
                dr("CreatedID") = visistor.CreatedID
                dr("CreatedFullName") = visistor.CreatedFullName
                dr("Phone") = visistor.Phone
                dr("NewVisitor") = If(Not (VisitorID = 0), False, True)
                dr("Email") = visistor.Email
                dr("NationalityID") = visistor.NationalityID
                dr("Nationality") = visistor.NationalityName
                Me.DtVisitors.Rows.Add(dr)
            End If
            gvVisitors.DataSource = Me.DtVisitors
            gvVisitors.DataBind()

            ClearVisitor()

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
    Public Sub InitDataTables()
        If Me.DtVehicles Is Nothing Then
            Me.DtVehicles = New DataTable
            Me.DtVehicles.Columns.Add("VehicleID", Type.GetType("System.Int64"))
            Dim primaryKey(0) As DataColumn
            primaryKey(0) = Me.DtVehicles.Columns("VehicleID")
            Me.DtVehicles.PrimaryKey = primaryKey
            Me.DtVehicles.Columns.Add("AppNo", Type.GetType("System.String"))
            Me.DtVehicles.Columns.Add("PlateNo", Type.GetType("System.String"))
            Me.DtVehicles.Columns.Add("PlateColor", Type.GetType("System.String"))
            Me.DtVehicles.Columns.Add("CategoryNo", Type.GetType("System.String"))
            Me.DtVehicles.Columns.Add("VehicleType", Type.GetType("System.String"))
            Me.DtVehicles.Columns.Add("DriverName", Type.GetType("System.String"))
            Me.DtVehicles.Columns.Add("CreatedUserID", Type.GetType("System.Int32"))
            Me.DtVehicles.Columns.Add("CreatedFullName", Type.GetType("System.String"))
            Me.DtVehicles.Columns.Add("CreatedDate", Type.GetType("System.DateTime"))
            Me.DtVehicles.Columns.Add("Mobile", Type.GetType("System.String"))
            Me.DtVehicles.Columns.Add("NewVehicle", Type.GetType("System.Boolean"))
            Me.DtVehicles.Columns.Add("EmiratesID", Type.GetType("System.Int32"))
        End If

        If Me.DtVisitors Is Nothing Then
            Me.DtVisitors = New DataTable
            Me.DtVisitors.Columns.Add("VisitorID", Type.GetType("System.Int64"))
            Dim primaryKey(0) As DataColumn
            primaryKey(0) = Me.DtVisitors.Columns("VisitorID")
            Me.DtVisitors.PrimaryKey = primaryKey
            Me.DtVisitors.Columns.Add("AppNo", Type.GetType("System.String"))
            Me.DtVisitors.Columns.Add("Title", Type.GetType("System.String"))
            Me.DtVisitors.Columns.Add("Name", Type.GetType("System.String"))
            Me.DtVisitors.Columns.Add("Company", Type.GetType("System.String"))
            Me.DtVisitors.Columns.Add("Phone", Type.GetType("System.String"))
            Me.DtVisitors.Columns.Add("IsFocalPoint", Type.GetType("System.Int32"))
            Me.DtVisitors.Columns.Add("CreatedID", Type.GetType("System.Int32"))
            Me.DtVisitors.Columns.Add("CreatedFullName", Type.GetType("System.String"))
            Me.DtVisitors.Columns.Add("NewVisitor", Type.GetType("System.Boolean"))
            Dim dcNationality As DataColumn = New DataColumn("NationalityID", Type.GetType("System.Int32"))
            dcNationality.AllowDBNull = True
            Me.DtVisitors.Columns.Add(dcNationality)

            Me.DtVisitors.Columns.Add("Nationality", Type.GetType("System.String"))
            Me.DtVisitors.Columns.Add("Email", Type.GetType("System.String"))
        End If
    End Sub

    Public Sub AddVehicles(ByVal vehicle As VisitorService.VipVehicle)
        Try

            If vehicle IsNot Nothing And vehicle.VehicleID > 0 Then
                Dim myRow As Data.DataRow = Me.DtVehicles.Rows.Find(vehicle.VehicleID)
                myRow("AppNo") = vehicle.AppNo
                myRow("PlateNo") = vehicle.PlateNo
                myRow("PlateColor") = vehicle.PlateColor
                myRow("CategoryNo") = vehicle.CategoryNo
                myRow("VehicleType") = vehicle.VehicleType
                myRow("DriverName") = vehicle.DriverName
                myRow("CreatedUserID") = vehicle.CreatedID
                myRow("CreatedFullName") = vehicle.CreatedFullName
                myRow("CreatedDate") = DateTime.Now
                myRow("Mobile") = vehicle.Mobile
                myRow("EmiratesID") = vehicle.EmiratesID
            ElseIf vehicle IsNot Nothing Then
                Dim dr As DataRow = Me.DtVehicles.NewRow
                Dim ticks As Long = (Date.Parse(DateTime.Now)).Ticks
                dr("VehicleID") = If(Not (VehicleID = 0), VehicleID, ticks)
                dr("AppNo") = vehicle.AppNo
                dr("PlateNo") = vehicle.PlateNo
                dr("PlateColor") = vehicle.PlateColor
                dr("CategoryNo") = vehicle.CategoryNo
                dr("VehicleType") = vehicle.VehicleType
                dr("DriverName") = vehicle.DriverName
                dr("CreatedUserID") = vehicle.CreatedID
                dr("CreatedFullName") = vehicle.CreatedFullName
                dr("CreatedDate") = DateTime.Now
                dr("Mobile") = vehicle.Mobile
                dr("NewVehicle") = If(Not (VehicleID = 0), False, True)
                dr("EmiratesID") = vehicle.EmiratesID
                Me.DtVehicles.Rows.Add(dr)
            End If
            gvVehicle.DataSource = Me.DtVehicles
            gvVehicle.DataBind()

            ClearVehicle()

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Public Sub LoadVisitors()
        Try
            Dim obj As New VisitorService.VisitorServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As VisitorService.MessageResultOfVipVisitor = obj.VIP_Visitors_GetByAppNo(AppNo, Lang)
            For Each drVisit As DataRow In MessageResult.Data.Rows
                Dim dr As DataRow = Me.DtVisitors.NewRow
                dr("VisitorID") = drVisit("VisitorID")
                dr("AppNo") = drVisit("AppNo")
                dr("Title") = drVisit("Title")
                dr("Name") = drVisit("Name")
                dr("IsFocalPoint") = Convert.ToInt32(drVisit("IsFocalPoint"))
                dr("Company") = drVisit("Company")
                dr("CreatedID") = Convert.ToInt32(drVisit("CreatedID"))
                dr("Phone") = drVisit("Phone")
                dr("CreatedFullName") = drVisit("CreatedFullName")
                dr("NewVisitor") = False
                dr("Email") = drVisit("Email")
                dr("NationalityID") = drVisit("NationalityID")
                dr("Nationality") = drVisit("NationalityName")
                Me.DtVisitors.Rows.Add(dr)
                Me.DtVisitors.AcceptChanges()

            Next
            gvVisitors.DataSource = Me.DtVisitors
            gvVisitors.DataBind()


        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Private Sub gvVisitors_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvVisitors.RowCommand
        Try
            Dim drSelected As DataRow = Nothing
            For Each drVisit As DataRow In DtVisitors.Rows
                If (drVisit.Item("VisitorID") = e.CommandArgument) Then
                    drSelected = drVisit
                End If

            Next
            If e.CommandName = "Del" And (Not drSelected Is Nothing) Then
                ''Dim MessageReult As VisitorService.MessageResultOfVipVisitor = New VisitorService.VisitorServiceSoapClient().VIP_Visitor_Delete(e.CommandArgument)
                If (Not drSelected Is Nothing) Then
                    Me.DtVisitors.Rows.Remove(drSelected)
                    Me.DtVisitors.AcceptChanges()
                    gvVisitors.DataSource = Me.DtVisitors
                    gvVisitors.DataBind()
                End If

                ClearVisitor()
                'If MessageReult.ErrorCode = 0 Then
                '    LoadVisitors()
                '    Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteSuccessEn, Messages.DeleteSuccessAr), Messages.success, Page)

                'Else
                '    Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorAr), Messages.err, Page)
                'End If
            ElseIf e.CommandName = "Upd" And (Not drSelected Is Nothing) Then
                '' Dim MessageReult As VisitorService.MessageResultOfVipVisitor = New VisitorService.VisitorServiceSoapClient().VIP_Visitor_GetByVisitorID(e.CommandArgument)
                '' Dim dtVisitors As DataTable = MessageReult.Data
                If DtVisitors IsNot Nothing AndAlso DtVisitors.Rows.Count > 0 Then
                    VisitorID = drSelected("VisitorID").ToString
                    ddlVisitorType.SelectedValue = drSelected("IsFocalPoint").ToString
                    txtVisitorTitle.Text = drSelected("Title").ToString
                    txtVisitorName.Text = drSelected("Name").ToString
                    txtVisitorCompany.Text = drSelected("Company").ToString
                    txtVisitorContactNo.Text = drSelected("Phone").ToString
                    txtVisitorEmail.Text = drSelected("Email").ToString
                    ddlVisitorNationality.SelectedValue = If(drSelected("NationalityID") Is Nothing, 0, drSelected("NationalityID"))
                End If

                ClearVisitor()

            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    Private Sub gvVisitors_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gvVisitors.PageIndexChanging
        gvVisitors.PageIndex = e.NewPageIndex
        LoadVisitors()
    End Sub

    Private Sub btnSaveVechile_Click(sender As Object, e As EventArgs) Handles btnSaveVechile.Click
        SaveVehicle()
    End Sub
    Public Sub SaveVehicle()
        If String.IsNullOrEmpty(AppNo) Then
            '' AppNo = Guid.NewGuid().ToString()
            'Messages.ShowMessage(IIf(Lang = 0, Messages.AppNoEn, Messages.AppNoAr), Messages.info, Page)
            'Exit Sub
        End If
        Dim v As New VisitorService.VipVehicle()
        v.PlateNo = txtPlateNo.Text
        v.PlateColor = txtPlateColor.Text
        v.CategoryNo = txtCategoryNo.Text
        v.VehicleType = txtVehicleType.Text
        v.DriverName = txtDriverName.Text
        v.Mobile = txtMobile.Text
        v.VehicleID = VehicleID
        v.AppNo = AppNo
        v.EmiratesID = ddlEmirates.SelectedValue
        v.CreatedID = SessionVariables.LoginUser.ID
        v.CreatedFullName = SessionVariables.LoginUser.fullName

        AddVehicles(v)


    End Sub
    Public Sub ClearVehicle()
        txtPlateNo.Text = ""
        txtPlateColor.Text = ""
        txtCategoryNo.Text = ""
        txtVehicleType.Text = ""
        txtDriverName.Text = ""
        txtMobile.Text = ""
        VehicleID = 0
        ddlEmirates.SelectedValue = -1
    End Sub
    Public Sub LoadVehicles()
        Try
            Dim obj As New VisitorService.VisitorServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As VisitorService.MessageResultOfVipVehicle = obj.VIP_Vehicle_GetByAppNo(AppNo, Lang)

            For Each drVehicles As DataRow In MessageResult.Data.Rows
                Dim dr As DataRow = Me.DtVehicles.NewRow
                dr("VehicleID") = drVehicles("VehicleID")
                dr("PlateNo") = drVehicles("PlateNo")
                dr("PlateColor") = drVehicles("PlateColor")
                dr("CategoryNo") = drVehicles("CategoryNo")
                dr("VehicleType") = drVehicles("VehicleType")
                dr("DriverName") = drVehicles("DriverName")
                dr("Mobile") = drVehicles("Mobile")
                dr("AppNo") = drVehicles("AppNo")
                dr("NewVehicle") = False
                dr("CreatedUserID") = drVehicles("CreatedID")
                dr("CreatedFullName") = drVehicles("CreatedFullName")
                dr("CreatedDate") = drVehicles("CreatedDate")
                dr("EmiratesID") = drVehicles("EmiratesID")
                Me.DtVehicles.Rows.Add(dr)
                Me.DtVehicles.AcceptChanges()
            Next

            gvVehicle.DataSource = Me.DtVehicles
            gvVehicle.DataBind()


        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Private Sub gvVehicle_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvVehicle.RowCommand
        Try
            Dim drSelected As DataRow = Nothing
            For Each drVehicle As DataRow In DtVehicles.Rows
                If (drVehicle.Item("VehicleID") = e.CommandArgument) Then
                    drSelected = drVehicle
                End If
            Next
            If e.CommandName = "Del" And (Not drSelected Is Nothing) Then
                Me.DtVehicles.Rows.Remove(drSelected)
                Me.DtVehicles.AcceptChanges()
                gvVehicle.DataSource = Me.DtVehicles
                gvVehicle.DataBind()

                ClearVehicle()
            ElseIf e.CommandName = "Upd" And (Not drSelected Is Nothing) Then
                'Dim MessageReult As VisitorService.MessageResultOfVipVehicle = New VisitorService.VisitorServiceSoapClient().VIP_Vehicle_GetByVehicleID(e.CommandArgument)
                'Dim dtVehicle As DataTable = MessageReult.Data
                'If dtVehicle IsNot Nothing AndAlso dtVehicle.Rows.Count > 0 Then
                VehicleID = drSelected("VehicleID").ToString
                txtPlateNo.Text = drSelected("PlateNo").ToString
                txtPlateColor.Text = drSelected("PlateColor").ToString
                txtCategoryNo.Text = drSelected("CategoryNo").ToString
                txtVehicleType.Text = drSelected("VehicleType").ToString
                txtDriverName.Text = drSelected("DriverName").ToString
                txtMobile.Text = drSelected("Mobile").ToString
                ddlEmirates.SelectedValue = drSelected("EmiratesID").ToString
                'End If
                'ClearVehicle()
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub gvVehicle_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gvVehicle.PageIndexChanging
        gvVehicle.PageIndex = e.NewPageIndex
        LoadVehicles()
    End Sub
    Public Sub LoadStatus()
        Try
            ' Fix: validate AppNo before passing to service
            If Not String.IsNullOrEmpty(AppNo) AndAlso Not Regex.IsMatch(AppNo, "^[A-Za-z]?\d+$") Then
                Exit Sub
            End If

            Dim obj As New VisitService.VisitServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As VisitService.MessageResultOfLkpVisitStatus = obj.VIP_Visit_GetStatusByUserID(AppNo, SessionVariables.LoginUser.ID, ddlVisitType.SelectedValue)

            ' Fix: null check before binding
            If MessageReult IsNot Nothing AndAlso MessageReult.Data IsNot Nothing Then
                dlStatus.DataSource = MessageReult.Data
                dlStatus.DataBind()
            Else
                dlStatus.DataSource = Nothing
                dlStatus.DataBind()
            End If

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Private Sub dlStatus_ItemCommand(source As Object, e As DataListCommandEventArgs) Handles dlStatus.ItemCommand
        If e.CommandName = "FinishStatus" Then
            Try
                Dim DataTitem As DataListItem = CType(CType(e.CommandSource, Button).NamingContainer, DataListItem)
                Dim MapStatusID As Integer = CType(DataTitem.FindControl("hdMapStatusID"), HiddenField).Value
                If DataValidation(MapStatusID) = True Then
                    SaveVisit()

                    Dim obj As New VisitService.VisitServiceSoapClient()

                    obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                    obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                    Dim MessageReult As VisitService.MessageResultOfLkpVisitStatus = obj.VIP_Visit_Finish(AppNo, SessionVariables.LoginUser.UserType, SessionVariables.LoginUser.ID, SessionVariables.LoginUser.fullName, e.CommandArgument, txtNotes.Text)
                    If MessageReult.ErrorCode = 0 Then
                        Response.Redirect("../Vip/VisitsFollowup.aspx", False)

                    ElseIf MessageReult.ErrorCode = -2 Then
                        Messages.ShowMessage(IIf(Lang = 0, Messages.AppUnderProcessEn, Messages.AppUnderProcessAr), Messages.info, Page)

                    ElseIf MessageReult.ErrorCode = -3 Then
                        Messages.ShowMessage(IIf(Lang = 0, Messages.AlreadyRejectAppEn, Messages.AlreadyRejectAppAr), Messages.info, Page)

                    ElseIf MessageReult.ErrorCode = -4 Then
                        Messages.ShowMessage(IIf(Lang = 0, Messages.AppCanceledEn, Messages.AppCanceledAr), Messages.info, Page)

                    ElseIf MessageReult.ErrorCode = -5 Then
                        Messages.ShowMessage(IIf(Lang = 0, Messages.VisitorsRequiredEn, Messages.VisitorsRequiredAr), Messages.info, Page)

                    ElseIf MessageReult.ErrorCode = -100 Then
                        Messages.ShowMessage(IIf(Lang = 0, Messages.MaxVisitorsEn, Messages.MaxVisitorsAr), Messages.info, Page)

                    ElseIf MessageReult.ErrorCode = -101 Then
                        Messages.ShowMessage(IIf(Lang = 0, Messages.MaxVisitRequestEn, Messages.MaxVisitRequestAr), Messages.info, Page)

                    Else
                        Messages.ShowMessage(IIf(Lang = 0, Messages.AppProcessErrorEn, Messages.AppProcessErrorAr), Messages.err, Page)
                    End If
                End If

            Catch ex As Exception
                Messages.ShowMessage(IIf(Lang = 0, Messages.AppProcessErrorEn, Messages.AppProcessErrorAr), Messages.err, Page)
                CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            End Try
        End If
    End Sub

    Public Function DataValidation(MapStatusID As Integer) As Boolean
        If ddlVisitSubject.SelectedIndex <= 0 Then
            Messages.ShowMessage(Resources.Strings.rfMeetingReason, Messages.info, Page)
            Return False
        End If
        'Dim DateNow As DateTime
        'Try
        '    DateNow = DateTime.ParseExact(DateTime.Now.ToString("dd") & "/" & DateTime.Now.ToString("MM") & "/" & DateTime.Now.ToString("yyyy"), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("MM/dd/yyyy")

        'Catch ex As Exception
        '    DateNow = DateTime.Now
        'End Try

        If String.IsNullOrEmpty(txtStartDateFrom.SelectedDate) Then
            Messages.ShowMessage(Resources.Strings.rfVisitStartDate, Messages.info, Page)
            Return False
        Else

            'Dim VisitDateNew As DateTime
            'Dim m As String = VisitDate.ToString("MM")
            'Dim d As String = VisitDate.ToString("dd")
            'Dim y As String = VisitDate.ToString("yyyy")

            'Try
            '    VisitDateNew = DateTime.ParseExact(d & "/" & m & "/" & y, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("MM/dd/yyyy")
            'Catch ex As Exception
            '    VisitDateNew = VisitDate
            'End Try


            Dim EndVisitDate As DateTime = New DateTime(txtEndDateFrom.DbSelectedDate.Year, txtEndDateFrom.DbSelectedDate.Month, txtEndDateFrom.DbSelectedDate.Day, CDate(txtTimeTo.Text).Hour, CDate(txtTimeTo.Text).Minute, 0)

            If EndVisitDate.Ticks < DateTime.Now.Ticks Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.CurrentStartVisitDateEn, Messages.CurrentStartVisitDateAr), Messages.info, Me)
                Return False
            End If
        End If
        If String.IsNullOrEmpty(txtEndDateFrom.SelectedDate) Then
            Messages.ShowMessage(GetLocalResourceObject("SelectEndVisitDate").ToString, Messages.info, Page)
            Return False
        Else
            Dim VisitEndDate As DateTime = txtEndDateFrom.DbSelectedDate
            Dim VisitEndDateNew As DateTime
            'Dim m As String = VisitEndDate.ToString("MM")
            'Dim d As String = VisitEndDate.ToString("dd")
            'Dim y As String = VisitEndDate.ToString("yyyy")
            Try
                VisitEndDateNew = New DateTime(VisitEndDate.Year, VisitEndDate.Month, VisitEndDate.Day, CDate(txtTimeTo.Text).Hour, CDate(txtTimeTo.Text).Minute, 0)
            Catch ex As Exception
                VisitEndDateNew = VisitEndDate
            End Try

            If VisitEndDateNew.Ticks < DateTime.Now.Ticks Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.CurrentEndVisitDateEn, Messages.CurrentEndVisitDateAr), Messages.info, Me)
                Return False
            End If


            If txtEndDateFrom.DbSelectedDate < txtStartDateFrom.DbSelectedDate Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.VisitEndTimeBiggerStartTimeEn, Messages.VisitEndTimeBiggerStartTimeAr), Messages.info, Me)
                Return False
            End If

        End If
        If txtTimeFrom.Text = "" Then
            Messages.ShowMessage(GetLocalResourceObject("SelectVisitStartTime").ToString, Messages.info, Page)
            Return False
        End If
        If txtTimeTo.Text = "" Then
            Messages.ShowMessage(GetLocalResourceObject("SelectVisitEndTime").ToString, Messages.info, Page)
            Return False
        End If
        If hfHostID.Value = "" Or hfHostID.Value = 0 Then
            Messages.ShowMessage(GetLocalResourceObject("SelectVisitEndTime").ToString, Messages.info, Page)
            Return False
        End If

        If ddlBuildings.SelectedValue = -1 Then
            Messages.ShowMessage(GetLocalResourceObject("SelectBuilding").ToString, Messages.info, Page)
            Return False

        ElseIf ddlBuildings.SelectedValue = 0 Then

            If txtMeetingLocation.Text = "" Then
                Messages.ShowMessage(GetLocalResourceObject("InsertMeetingLocation").ToString, Messages.info, Page)
                Return False
            End If
        Else
            If ddlFloor.SelectedValue = -1 Then
                Messages.ShowMessage(GetLocalResourceObject("SelectFloor").ToString, Messages.info, Page)
                Return False
            End If
            If ddlMeetingLocation.SelectedValue = -1 Then
                Messages.ShowMessage(GetLocalResourceObject("SelectMeetingLocation").ToString, Messages.info, Page)
                Return False

            ElseIf ddlMeetingLocation.SelectedValue = 0 Then
                If txtMeetingLocation.Text = "" Then
                    Messages.ShowMessage(GetLocalResourceObject("InsertMeetingLocation").ToString, Messages.info, Page)
                    Return False
                End If
            End If
        End If

        If MapStatusID <> 4 Then
            If SessionVariables.LoginUser.UserType = 8 AndAlso ddlFocalPoint.SelectedValue <= 0 Then 'EVS
                Messages.ShowMessage(GetLocalResourceObject("SelectFocalPoint").ToString, Messages.info, Page)
                Return False
            End If
        End If


        If ddlEntryPoint.SelectedValue = -1 Then
            Messages.ShowMessage(GetLocalResourceObject("SelectEntryPoint").ToString, Messages.info, Page)
            Return False

        ElseIf ddlEntryPoint.SelectedValue = 0 Then
            If txtEntryPoint.Text = "" Then
                Messages.ShowMessage(GetLocalResourceObject("InsertEntryPoint").ToString, Messages.info, Page)
                Return False
            End If
        End If
        Return True
    End Function

    Private Sub ddlMeetingLocation_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlMeetingLocation.SelectedIndexChanged
        If ddlMeetingLocation.SelectedValue = 0 Then
            txtMeetingLocation.Text = ""
            pnltxtMeetingLocation.Enabled = True
            pnltxtMeetingLocation.Visible = True
        Else
            txtMeetingLocation.Text = ""
            pnltxtMeetingLocation.Enabled = False
            pnltxtMeetingLocation.Visible = False
        End If
    End Sub

    Private Sub ddlFloor_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlFloor.SelectedIndexChanged
        LoadMeetingLocations()
    End Sub

    Private Sub dlStatus_ItemDataBound(sender As Object, e As DataListItemEventArgs) Handles dlStatus.ItemDataBound
        If e.Item.ItemType = ListItemType.Item Then
            Dim MapStatusID As Integer = DataBinder.Eval(e.Item.DataItem, "MapStatusID")
            Dim btnVisitFnish As Button = CType(e.Item.FindControl("btnVisitFnish"), Button)
            If MapStatusID = 3 Then
                If Not String.IsNullOrEmpty(hfHostID.Value) AndAlso SessionVariables.LoginUser.ID = hfHostID.Value Then
                    btnVisitFnish.Visible = False
                Else
                    btnVisitFnish.ValidationGroup = "SaveVisit"
                End If

            ElseIf MapStatusID = 9 Then
                btnVisitFnish.ValidationGroup = "SaveVisit"
            End If
        End If
    End Sub
End Class



