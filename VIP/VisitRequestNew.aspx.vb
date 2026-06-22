
Imports System.Data
Imports System.Reflection
Imports CipherSecurity
Imports SmartV.UTILITIES
Partial Class VIP_VisitRequestNew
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
    Public Sub LoadBuildings()
        Try

            ddlBuildings.Items.Clear()
            If SessionVariables.LoginUser.UserType = 2 Or SessionVariables.LoginUser.UserType = 8 Or SessionVariables.LoginUser.UserType = 9 Or SessionVariables.LoginUser.UserType = 10 Or SessionVariables.LoginUser.UserType = 11 Then
                ddlBuildings.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "Other"), 0))
            End If

            ddlBuildings.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))

            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpBuildings = obj.GetBuildingsByAssignedBuilding(SessionVariables.LoginUser.ID, SessionVariables.LoginUser.UserType, SessionVariables.LoginUser.CompanyGrpID, Lang)

            ddlBuildings.DataTextField = "BuildingName"
            ddlBuildings.DataValueField = "BuildingID"
            ddlBuildings.DataSource = MessageResult.Data
            ddlBuildings.DataBind()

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
    Public Sub LoadMeetingLocations()
        Try
            ddlMeetingLocation.Items.Clear()

            'If SessionVariables.LoginUser.UserType = 2 Or SessionVariables.LoginUser.UserType = 8 Or SessionVariables.LoginUser.UserType = 9 Or SessionVariables.LoginUser.UserType = 10 Or SessionVariables.LoginUser.UserType = 11 Then
            ddlMeetingLocation.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "Other"), 0))
            'End If

            ddlMeetingLocation.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            If ddlBuildings.SelectedValue > 0 Then
                Dim obj As New LookupService.LookupServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As LookupService.MessageResultOfMeetingLocation = obj.MeetingLocation_GetByBuildingID(ddlBuildings.SelectedValue, Lang, 1)
                ddlMeetingLocation.DataTextField = "MeetingLocation"
                ddlMeetingLocation.DataValueField = "MeetingLocationID"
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
            ddlVisitType.Items.Clear()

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
                            ddlParkingType.Items.Insert(0, New ListItem("VIP Parking", "1"))
                        End If

                        If dtBuilding(0)("IsCeoParking").ToString = 1 Then
                            ddlParkingType.Items.Insert(0, New ListItem("CEO-VIP Parking", "2"))
                        End If

                        If dtBuilding(0)("IsVs").ToString = 1 Then
                            ddlVisitType.Items.Insert(0, New ListItem("Visitors Service", "2"))
                        End If

                        If dtBuilding(0)("IsEvs").ToString = 1 Then
                            ddlVisitType.Items.Insert(0, New ListItem("Executive Visitors Service", "1"))
                        End If
                    End If
                End If

            ElseIf ddlBuildings.SelectedValue = 0 Then

                If SessionVariables.LoginUser.UserType = 8 Or SessionVariables.LoginUser.UserType = 10 Then
                    ddlVisitType.Items.Insert(0, New ListItem("Executive Visitors Service", "1"))

                ElseIf SessionVariables.LoginUser.UserType = 9 Or SessionVariables.LoginUser.UserType = 11 Then
                    ddlVisitType.Items.Insert(0, New ListItem("Visitors Service", "2"))

                ElseIf SessionVariables.LoginUser.UserType = 2 Then
                    ddlVisitType.Items.Insert(0, New ListItem("Visitors Service", "2"))

                End If
            End If
            ddlParkingType.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlVisitType.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
    Public Sub LoadEntryPoints()
        Try
            ddlEntryPoint.Items.Clear()
            If SessionVariables.LoginUser.UserType = 2 Or SessionVariables.LoginUser.UserType = 8 Or SessionVariables.LoginUser.UserType = 9 Or SessionVariables.LoginUser.UserType = 10 Or SessionVariables.LoginUser.UserType = 11 Then
                ddlEntryPoint.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "Other"), 0))
            End If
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

            If ddlVisitType.SelectedValue > 0 Then
                Dim obj As New SysUsersService.SysUsersServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.VIP_SysUsers_GetFocalPoint(UserType, SessionVariables.LoginUser.ID)
                ddlFocalPoint.DataTextField = "User_FullName"
                ddlFocalPoint.DataValueField = "ID"
                ddlFocalPoint.DataSource = MessageResult.Data
                ddlFocalPoint.DataBind()
            End If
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

            txtDateFrom.MinDate = DateTime.Now
            txtDateFrom.DbSelectedDate = DateTime.Now
            txtTimeFrom.Text = DateTime.Now.ToString("hh:mm tt")
            txtTimeTo.Text = DateTime.Now.AddHours(1).ToString("hh:mm tt")

            Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
            If Not String.IsNullOrEmpty(securl("Mode")) Then
                Mode = securl("Mode")
            End If

            If Not String.IsNullOrEmpty(securl("AppNo")) Then
                hfVisit.Value = 1
                AppNo = securl("AppNo")
                VisitHeader1.VisitType = 1
                VisitHeader1.GetData(AppNo)
                VisitHeader1.Visible = True

                VisitTrans1.AppNo = AppNo
                VisitTrans1.Lang = Lang

                VisitDetails()
                LoadVisitors()
                LoadVehicles()

                btnSaveVisit.Visible = False

                LoadStatus()
                'pnlAction.Visible = True

                If Mode = "V" Then
                    Helper.EnableControls(pnlVisit, False)
                    pnlVisitors.Visible = False
                    pnlVehicle.Visible = False

                    gvVisitors.Columns(6).Visible = False
                    gvVehicle.Columns(7).Visible = False

                    pnlActionHeader.Visible = False
                    pnlActionButtons.Visible = False
                    divTrans.Attributes("class") = ""
                End If

            Else
                LoadBuildings()
                LoadFloors()
                LoadMeetingLocations()
                LoadBuildingDetails()
                LoadEntryPoints()

                btnSaveVisit.Visible = True
                pnlActionHeader.Visible = False
                pnlActionButtons.Visible = False
                pnlActionTrans.Visible = False
            End If

            If SessionVariables.LoginUser.UserType = 2 Or SessionVariables.LoginUser.UserType = 6 Or SessionVariables.LoginUser.UserType = 8 Or SessionVariables.LoginUser.UserType = 9 Or SessionVariables.LoginUser.UserType = 10 Or SessionVariables.LoginUser.UserType = 11 Then
                ddlVisitType.AutoPostBack = True
            Else
                ddlVisitType.AutoPostBack = False
            End If

            If SessionVariables.LoginUser.UserType = 2 Or SessionVariables.LoginUser.UserType = 8 Or SessionVariables.LoginUser.UserType = 9 Or SessionVariables.LoginUser.UserType = 10 Or SessionVariables.LoginUser.UserType = 11 Then
                ddlEntryPoint.AutoPostBack = True
                pnlRequestBy.Visible = True
            Else
                ddlEntryPoint.AutoPostBack = False
                pnlRequestBy.Visible = False
            End If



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
                    txtVisitReason.Text = dt.Rows(0)("MeetingReason").ToString
                    txtTimeFrom.Text = dt.Rows(0)("ArrivalTime").ToString
                    txtTimeTo.Text = dt.Rows(0)("DepartureTime").ToString
                    txtHost.Text = dt.Rows(0)("HostFullName").ToString
                    hfHostID.Value = dt.Rows(0)("HostID").ToString
                    txtExtension.Text = dt.Rows(0)("HostExtension").ToString
                    txtRequestBy.Text = dt.Rows(0)("RequestedBy").ToString
                    txtGuestTotal.Text = dt.Rows(0)("NumberOfGuest").ToString
                    txtNotes.Text = dt.Rows(0)("Notes").ToString

                    If Not String.IsNullOrEmpty(dt.Rows(0)("ArrivalDate").ToString) Then
                        Dim VisitDate As Date = CDate(dt.Rows(0)("ArrivalDate").ToString)

                        If VisitDate >= Date.Now Then
                            txtDateFrom.MinDate = Date.Now
                        Else
                            txtDateFrom.MinDate = VisitDate
                        End If
                    End If
                    txtDateFrom.SelectedDate = dt.Rows(0)("ArrivalDate").ToString

                    LoadBuildings()
                    ddlBuildings.SelectedValue = dt.Rows(0)("BuildingID").ToString
                    txtBuildingName.Text = dt.Rows(0)("BuildingName").ToString

                    If CInt(dt.Rows(0)("BuildingID").ToString) = 0 Then
                        pnlBuilding.Enabled = True
                        pnlBuilding.Visible = True
                    Else
                        pnlBuilding.Enabled = False
                        pnlBuilding.Visible = False
                    End If

                    FloorSettings()
                    LoadFloors()
                    If CInt(dt.Rows(0)("FloorID").ToString) = 0 Then
                        txtFloor.Text = dt.Rows(0)("FloorName").ToString
                    Else
                        ddlFloor.SelectedValue = dt.Rows(0)("FloorID").ToString
                        txtFloor.Text = ""
                    End If

                    MeetingLocationSettings()
                    LoadMeetingLocations()
                    ddlMeetingLocation.SelectedValue = dt.Rows(0)("MeetingLocationID").ToString
                    txtMeetingLocation.Text = dt.Rows(0)("MeetingLocationName").ToString

                    If CInt(dt.Rows(0)("MeetingLocationID").ToString) = 0 Then
                        pnltxtMeetingLocation.Enabled = True
                        pnltxtMeetingLocation.Visible = True
                    Else
                        pnltxtMeetingLocation.Enabled = False
                        pnltxtMeetingLocation.Visible = False
                    End If

                    LoadBuildingDetails()

                    If CInt(dt.Rows(0)("VipVisitTypeID").ToString) > 0 Then
                        ddlVisitType.SelectedValue = dt.Rows(0)("VipVisitTypeID").ToString
                    End If

                    If CInt(dt.Rows(0)("ParkingTypeID").ToString) > 0 Then
                        ddlParkingType.SelectedValue = dt.Rows(0)("ParkingTypeID").ToString
                    End If

                    VisitTypeSettings()
                    If CInt(dt.Rows(0)("FocalPointID").ToString) > 0 Then
                        ddlFocalPoint.SelectedValue = dt.Rows(0)("FocalPointID").ToString
                    End If

                    LoadEntryPoints()
                    ddlEntryPoint.SelectedValue = dt.Rows(0)("EntryPointID").ToString
                    EntryPointSettings()

                    If CInt(dt.Rows(0)("EntryPointID").ToString) = 0 Then
                        txtEntryPoint.Text = dt.Rows(0)("EntryPointName").ToString
                    Else
                        txtEntryPoint.Text = ""
                    End If



                End If
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
        'hfVisit.Value = 1

        'LoadFloors()
        'LoadMeetingLocations()
        'LoadEntryPoints()
    End Sub
    Private Sub ddlBuildings_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlBuildings.SelectedIndexChanged
        If ddlBuildings.SelectedValue = 0 Then
            rfBuildings.Enabled = False

            pnlBuilding.Enabled = True
            pnlBuilding.Visible = True

        Else
            rfBuildings.Enabled = True

            pnlBuilding.Enabled = False
            pnlBuilding.Visible = False
        End If
        txtBuildingName.Text = ""

        FloorSettings()
        LoadFloors()

        MeetingLocationSettings()
        LoadMeetingLocations()

        LoadEntryPoints()
        EntryPointSettings()

        LoadBuildingDetails()
        VisitTypeSettings()
    End Sub
    Private Sub btnSaveVisit_Click(sender As Object, e As EventArgs) Handles btnSaveVisit.Click
        SaveVisit()
    End Sub
    Protected Sub btnHost_Click(sender As Object, e As System.EventArgs) Handles btnHost.Click
        Try
            If String.IsNullOrEmpty(hfHostID.Value) Then
                ddlBuildings.SelectedValue = -1

                FloorSettings()
                LoadFloors()

                MeetingLocationSettings()
                LoadMeetingLocations()


                LoadEntryPoints()
                EntryPointSettings()

                LoadBuildingDetails()
                VisitTypeSettings()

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

                    FloorSettings()
                    LoadFloors()
                    Try
                        If Not String.IsNullOrEmpty(data.Rows(0)("Def_FloorID").ToString) Then
                            ddlFloor.SelectedValue = data.Rows(0)("Def_FloorID").ToString
                        End If
                    Catch ex As Exception
                        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
                    End Try

                    MeetingLocationSettings()
                    LoadMeetingLocations()

                    LoadEntryPoints()
                    EntryPointSettings()

                    LoadBuildingDetails()
                    VisitTypeSettings()
                    'Try
                    '    If Not String.IsNullOrEmpty(data.Rows(0)("Def_FloorID").ToString) Then
                    '        ddlMeetingLocation.SelectedValue = data.Rows(0)("Def_FloorID").ToString
                    '    End If
                    'Catch ex As Exception
                    '    CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
                    'End Try


                Else
                    Messages.ShowMessage(IIf(Lang = 0, Messages.AppProcessErrorEn, Messages.AppProcessErrorAr), Messages.err, Page)
                End If

            End If

            rfBuildings.Enabled = True
            txtBuildingName.Text = ""
            pnlBuilding.Enabled = False
            pnlBuilding.Visible = False

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
    Public Sub FloorSettings()
        If ddlBuildings.SelectedValue = 0 Then
            pnlDDLFloor.Enabled = False
            pnlDDLFloor.Visible = False
            txtFloor.Text = ""
            pnltxtFloor.Enabled = True
            pnltxtFloor.Visible = True
        Else
            pnlDDLFloor.Enabled = True
            pnlDDLFloor.Visible = True
            txtFloor.Text = ""
            pnltxtFloor.Enabled = False
            pnltxtFloor.Visible = False
        End If
    End Sub
    Public Sub MeetingLocationSettings()
        If ddlBuildings.SelectedValue = 0 Then
            pnlDDLMeetingLocation.Enabled = False
            pnlDDLMeetingLocation.Visible = False
            txtMeetingLocation.Text = ""
            pnltxtMeetingLocation.Enabled = True
            pnltxtMeetingLocation.Visible = True
        Else
            pnlDDLMeetingLocation.Enabled = True
            pnlDDLMeetingLocation.Visible = True
            txtMeetingLocation.Text = ""
            pnltxtMeetingLocation.Enabled = False
            pnltxtMeetingLocation.Visible = False
        End If
    End Sub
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
    Public Sub VisitTypeSettings()
        Dim FocalPointType As Integer = 0
        If ddlVisitType.SelectedValue = 1 And (SessionVariables.LoginUser.UserType = 8 Or SessionVariables.LoginUser.UserType = 10) Then 'EVS & UserType = EVS
            FocalPointType = 10 'UserType: EVS focal point

            pnlFocalPoint.Enabled = True
            pnlFocalPoint.Visible = True

        ElseIf ddlVisitType.SelectedValue = 2 And (SessionVariables.LoginUser.UserType = 2 Or SessionVariables.LoginUser.UserType = 9 Or SessionVariables.LoginUser.UserType = 11) Then 'VS & UserType = VS
            FocalPointType = 11 'UserType: VS focal point

            pnlFocalPoint.Enabled = True
            pnlFocalPoint.Visible = True

        Else
            pnlFocalPoint.Enabled = False
            pnlFocalPoint.Visible = False
        End If
        LoadFocalPoint(FocalPointType)
    End Sub
    Private Sub ddlEntryPoint_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlEntryPoint.SelectedIndexChanged
        EntryPointSettings()
    End Sub
    Private Sub ddlVisitType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlVisitType.SelectedIndexChanged
        VisitTypeSettings()
        If Not String.IsNullOrEmpty(AppNo) Then
            LoadStatus()
        End If
    End Sub
    Public Sub SaveVisit()


        Try
            Dim VisitDate As DateTime = txtDateFrom.DbSelectedDate
            Dim VisitDateNew As DateTime
            Dim m As String = VisitDate.ToString("MM")
            Dim d As String = VisitDate.ToString("dd")
            Dim y As String = VisitDate.ToString("yyyy")

            Try
                VisitDateNew = DateTime.ParseExact(d & "/" & m & "/" & y, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("MM/dd/yyyy")
            Catch ex As Exception
                VisitDateNew = VisitDate
            End Try


            If VisitDateNew < Date.Now.ToShortDateString Then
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

            If ddlBuildings.SelectedValue = 0 Then

                vm.BuildingID = ddlBuildings.SelectedValue
                vm.BuildingName = txtBuildingName.Text

                vm.FloorID = 0
                vm.FloorName = txtFloor.Text

                vm.MeetingLocationID = 0
                vm.MeetingLocationName = txtMeetingLocation.Text

            Else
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

            End If

            vm.FocalPointID = ddlFocalPoint.SelectedValue
            If ddlFocalPoint.SelectedValue > 0 Then
                vm.FocalPointName = ddlFocalPoint.SelectedItem.Text
            End If

            If Not String.IsNullOrEmpty(txtTimeFrom.Text) Then
                vm.ArrivalTime = Convert.ToDateTime(txtTimeFrom.Text)
            End If

            If Not String.IsNullOrEmpty(txtTimeTo.Text) Then
                vm.DepartureTime = Convert.ToDateTime(txtTimeTo.Text)
            End If

            vm.ArrivalDate = txtDateFrom.SelectedDate
            vm.DepartureDate = txtDateFrom.SelectedDate

            vm.isSingleDayVisit = 1
            vm.Notes = txtVisitNotes.Text
            vm.AppSourceID = 1
            vm.MeetingReason = txtVisitReason.Text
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

            Dim obj As New VisitService.VisitServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As VisitService.MessageResultOfVipVisit = obj.VIP_VisitMaster_Save(vm, New DataTable(), New DataTable())

            If MessageReult.ErrorCode = 0 Then

                If String.IsNullOrEmpty(AppNo) Then
                    LoadStatus()
                    hfVipTab.Value = 2
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "VipActiveTab();", True)

                    VisitTrans1.AppNo = MessageReult.Entity.AppNo
                    VisitTrans1.gvTransLogBind()
                    VisitTrans1.LoadDiagram()
                    pnlActionHeader.Visible = True
                    pnlActionButtons.Visible = True
                    pnlActionTrans.Visible = True
                End If

                AppNo = MessageReult.Entity.AppNo
                VisitHeader1.VisitType = 1
                VisitHeader1.GetData(AppNo)
                VisitHeader1.Visible = True
                hfVisit.Value = 1
                'StatusBind()
                btnSaveVisit.Visible = False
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
            Messages.ShowMessage(IIf(Lang = 0, Messages.AppNoEn, Messages.AppNoAr), Messages.info, Page)
            Exit Sub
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

        Dim obj As New VisitorService.VisitorServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageReult As VisitorService.MessageResultOfVipVisitor = obj.VIP_Visitor_Save(v)

        If MessageReult.ErrorCode = 0 Then
            ClearVisitor()
            LoadVisitors()
            Messages.ShowMessage(IIf(Lang = 0, Messages.SavingSuccessEn, Messages.SavingSuccessAr), Messages.success, Page)

        ElseIf MessageReult.ErrorCode = -100 Then
            Messages.ShowMessage(IIf(Lang = 0, Messages.MaxVisitorsEn, Messages.MaxVisitorsAr), Messages.info, Page)

        ElseIf MessageReult.ErrorCode = -102 Then
            Messages.ShowMessage(IIf(Lang = 0, Messages.MaxVisitorsPerRequestEn, Messages.MaxVisitorsPerRequestAr), Messages.info, Page)

        Else
            Messages.ShowMessage(IIf(Lang = 0, Messages.SavingErrorEn, Messages.SavingErrorAr), Messages.err, Page)

        End If

    End Sub
    Public Sub ClearVisitor()
        VisitorID = 0
        ddlVisitorType.SelectedValue = 0
        txtVisitorTitle.Text = ""
        txtVisitorName.Text = ""
        txtVisitorCompany.Text = ""
        txtVisitorContactNo.Text = ""
    End Sub
    Public Sub LoadVisitors()
        Try
            Dim obj As New VisitorService.VisitorServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As VisitorService.MessageResultOfVipVisitor = obj.VIP_Visitors_GetByAppNo(AppNo, Lang)
            gvVisitors.DataSource = MessageResult.Data
            gvVisitors.DataBind()

            hfVisitorCount.Value = MessageResult.Data.Rows.Count

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Private Sub gvVisitors_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvVisitors.RowCommand
        If e.CommandName = "Del" Then
            Dim obj As New VisitorService.VisitorServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As VisitorService.MessageResultOfVipVisitor = obj.VIP_Visitor_Delete(e.CommandArgument)
            If MessageReult.ErrorCode = 0 Then
                LoadVisitors()
                Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteSuccessEn, Messages.DeleteSuccessAr), Messages.success, Page)

            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorAr), Messages.err, Page)
            End If
        ElseIf e.CommandName = "Upd" Then
            Dim obj As New VisitorService.VisitorServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As VisitorService.MessageResultOfVipVisitor = obj.VIP_Visitor_GetByVisitorID(e.CommandArgument)
            Dim dtVisitors As DataTable = MessageReult.Data
            If dtVisitors IsNot Nothing AndAlso dtVisitors.Rows.Count > 0 Then
                VisitorID = dtVisitors.Rows(0)("VisitorID").ToString
                ddlVisitorType.SelectedValue = dtVisitors.Rows(0)("IsFocalPoint").ToString
                txtVisitorTitle.Text = dtVisitors.Rows(0)("Title").ToString
                txtVisitorName.Text = dtVisitors.Rows(0)("Name").ToString
                txtVisitorCompany.Text = dtVisitors.Rows(0)("Company").ToString
                txtVisitorContactNo.Text = dtVisitors.Rows(0)("Phone").ToString
            End If
        End If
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
            Messages.ShowMessage(IIf(Lang = 0, Messages.AppNoEn, Messages.AppNoAr), Messages.info, Page)
            Exit Sub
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
        v.CreatedID = SessionVariables.LoginUser.ID
        v.CreatedFullName = SessionVariables.LoginUser.fullName

        Dim obj As New VisitorService.VisitorServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageReult As VisitorService.MessageResultOfVipVehicle = obj.VIP_Vehicle_Save(v)

        If MessageReult.ErrorCode = 0 Then
            ClearVehicle()
            LoadVehicles()
            Messages.ShowMessage(IIf(Lang = 0, Messages.SavingSuccessEn, Messages.SavingSuccessAr), Messages.success, Page)

        Else
            Messages.ShowMessage(IIf(Lang = 0, Messages.SavingErrorEn, Messages.SavingErrorAr), Messages.err, Page)

        End If

    End Sub
    Public Sub ClearVehicle()
        txtPlateNo.Text = ""
        txtPlateColor.Text = ""
        txtCategoryNo.Text = ""
        txtVehicleType.Text = ""
        txtDriverName.Text = ""
        txtMobile.Text = ""
        VehicleID = 0
    End Sub
    Public Sub LoadVehicles()
        Try
            Dim obj As New VisitorService.VisitorServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As VisitorService.MessageResultOfVipVehicle = obj.VIP_Vehicle_GetByAppNo(AppNo, Lang)
            gvVehicle.DataSource = MessageResult.Data
            gvVehicle.DataBind()

            hfVehicleCount.Value = MessageResult.Data.Rows.Count

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Private Sub gvVehicle_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvVehicle.RowCommand
        If e.CommandName = "Del" Then
            Dim obj As New VisitorService.VisitorServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As VisitorService.MessageResultOfVipVehicle = obj.VIP_Vehicle_Delete(e.CommandArgument)
            If MessageReult.ErrorCode = 0 Then
                LoadVehicles()
                Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteSuccessEn, Messages.DeleteSuccessAr), Messages.success, Page)

            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorAr), Messages.err, Page)
            End If
        ElseIf e.CommandName = "Upd" Then
            Dim obj As New VisitorService.VisitorServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As VisitorService.MessageResultOfVipVehicle = obj.VIP_Vehicle_GetByVehicleID(e.CommandArgument)
            Dim dtVehicle As DataTable = MessageReult.Data
            If dtVehicle IsNot Nothing AndAlso dtVehicle.Rows.Count > 0 Then
                VehicleID = dtVehicle.Rows(0)("VehicleID").ToString
                txtPlateNo.Text = dtVehicle.Rows(0)("PlateNo").ToString
                txtPlateColor.Text = dtVehicle.Rows(0)("PlateColor").ToString
                txtCategoryNo.Text = dtVehicle.Rows(0)("CategoryNo").ToString
                txtVehicleType.Text = dtVehicle.Rows(0)("VehicleType").ToString
                txtDriverName.Text = dtVehicle.Rows(0)("DriverName").ToString
                txtMobile.Text = dtVehicle.Rows(0)("Mobile").ToString
            End If
        End If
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
        If txtVisitReason.Text = "" Then
            Messages.ShowMessage("Insert Visit Subject", Messages.info, Page)
            Return False
        End If

        If String.IsNullOrEmpty(txtDateFrom.SelectedDate) Then
            Messages.ShowMessage("Select Visit Date", Messages.info, Page)
            Return False
        Else
            Dim VisitDate As DateTime = txtDateFrom.DbSelectedDate
            Dim VisitDateNew As DateTime
            Dim m As String = VisitDate.ToString("MM")
            Dim d As String = VisitDate.ToString("dd")
            Dim y As String = VisitDate.ToString("yyyy")

            Try
                VisitDateNew = DateTime.ParseExact(d & "/" & m & "/" & y, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("MM/dd/yyyy")
            Catch ex As Exception
                VisitDateNew = VisitDate
            End Try


            If VisitDateNew < Date.Now.ToShortDateString Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.CurrentStartVisitDateEn, Messages.CurrentStartVisitDateAr), Messages.info, Me)
                Return False
            End If
        End If

        If txtTimeFrom.Text = "" Then
            Messages.ShowMessage("Select Visit Start Time", Messages.info, Page)
            Return False
        End If
        If txtTimeTo.Text = "" Then
            Messages.ShowMessage("Select Visit End Time", Messages.info, Page)
            Return False
        End If
        If hfHostID.Value = "" Or hfHostID.Value = 0 Then
            Messages.ShowMessage("Select Visit End Time", Messages.info, Page)
            Return False
        End If

        If ddlBuildings.SelectedValue = -1 Then
            Messages.ShowMessage("Select Building", Messages.info, Page)
            Return False

        ElseIf ddlBuildings.SelectedValue = 0 Then
            If txtBuildingName.Text = "" Then
                Messages.ShowMessage("Insert Building", Messages.info, Page)
                Return False
            End If
            If txtFloor.Text = "" Then
                Messages.ShowMessage("Insert Floor", Messages.info, Page)
                Return False
            End If
            If txtMeetingLocation.Text = "" Then
                Messages.ShowMessage("Insert Meeting Location", Messages.info, Page)
                Return False
            End If
        Else
            If ddlFloor.SelectedValue = -1 Then
                Messages.ShowMessage("Select Floor", Messages.info, Page)
                Return False
            End If
            If ddlMeetingLocation.SelectedValue = -1 Then
                Messages.ShowMessage("Select Meeting Location", Messages.info, Page)
                Return False

            ElseIf ddlMeetingLocation.SelectedValue = 0 Then
                If txtMeetingLocation.Text = "" Then
                    Messages.ShowMessage("Insert Meeting Location", Messages.info, Page)
                    Return False
                End If
            End If
        End If

        If MapStatusID <> 4 Then
            If ddlVisitType.SelectedValue = 1 Then 'EVS
                If (SessionVariables.LoginUser.UserType = 8 Or SessionVariables.LoginUser.UserType = 10) And ddlFocalPoint.SelectedValue <= 0 Then 'EVS
                    Messages.ShowMessage("Select Focal Point", Messages.info, Page)
                    Return False
                End If
            ElseIf ddlVisitType.SelectedValue = 2 Then 'VS
                If (SessionVariables.LoginUser.UserType = 2 Or SessionVariables.LoginUser.UserType = 9 Or SessionVariables.LoginUser.UserType = 11) And ddlFocalPoint.SelectedValue <= 0 Then 'VS
                    Messages.ShowMessage("Select Focal Point", Messages.info, Page)
                    Return False
                End If

            Else
                Messages.ShowMessage("Select Visit Type", Messages.info, Page)
                Return False

            End If
        End If


        If ddlEntryPoint.SelectedValue = -1 Then
            Messages.ShowMessage("Select Entry Point", Messages.info, Page)
            Return False

        ElseIf ddlEntryPoint.SelectedValue = 0 Then
            If txtEntryPoint.Text = "" Then
                Messages.ShowMessage("Insert Entry Point", Messages.info, Page)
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
End Class
