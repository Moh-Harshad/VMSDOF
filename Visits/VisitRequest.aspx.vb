
Imports System.Data
Imports System.Net
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Reflection
Imports System.Security.Cryptography
Imports CipherSecurity
Imports ClosedXML.Excel
Imports Newtonsoft.Json
Imports SmartV.UTILITIES

Partial Class Visits_VisitRequest
    Inherits BilingualPage

    Property Lang() As Integer
        Get
            Return ViewState("Lang")
        End Get
        Set(ByVal value As Integer)
            ViewState("Lang") = value
        End Set
    End Property
    Property Type() As String
        Get
            Return ViewState("Type")
        End Get
        Set(ByVal value As String)
            ViewState("Type") = value
        End Set
    End Property

    Private Property CheckAvailability As Integer
        Get
            Return ViewState("CheckAvailability")
        End Get
        Set(ByVal value As Integer)
            ViewState("CheckAvailability") = value
        End Set
    End Property

    Private Property VisitType As Integer
        Get
            Return ViewState("VisitType")
        End Get
        Set(ByVal value As Integer)
            ViewState("VisitType") = value
        End Set
    End Property

    Private Property AppNo As String
        Get
            Return ViewState("AppNo")
        End Get
        Set(ByVal value As String)
            ViewState("AppNo") = value
        End Set
    End Property

    Private Property VisitRequestStatus As Integer
        Get
            Return ViewState("VisitRequestStatus")
        End Get
        Set(ByVal value As Integer)
            ViewState("VisitRequestStatus") = value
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

    Private Property Visitors As DataTable
        Set(value As DataTable)
            ViewState("Visitors") = value
        End Set
        Get
            Return ViewState("Visitors")
        End Get
    End Property

    Private Property VisitorsRowIsSelected As Boolean
        Set(value As Boolean)
            ViewState("VisitorsRowIsSelected") = value
        End Set
        Get
            Return ViewState("VisitorsRowIsSelected")
        End Get
    End Property

    Private Property VisitorsRowIndex As Integer
        Set(value As Integer)
            ViewState("VisitorsRowIndex") = value
        End Set
        Get
            Return ViewState("VisitorsRowIndex")
        End Get
    End Property

    Private Sub LoadCompanyGroup()
        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSGroups = obj.CompanyGroup_GetAll(Lang)
            ddlGroup.Items.Clear()
            ddlGroup.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlGroup.DataTextField = "CompanyGroupName"
            ddlGroup.DataValueField = "CompanyGroupID"
            ddlGroup.DataSource = MessageResult.Data
            ddlGroup.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    Public Sub LoadSections()
        Try

            ddlSection.Items.Clear()
            ddlSection.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            If ddlGroup.SelectedValue > 0 Then
                Dim obj As New LookupService.LookupServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As LookupService.MessageResultOfLkpSections = obj.GetSectionsByCompanyGroupID(ddlGroup.SelectedValue, Lang)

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
                ddlDivisions.DataTextField = Desc
                ddlDivisions.DataValueField = "DivisionID"
                ddlDivisions.DataSource = MessageResult.list
                ddlDivisions.DataBind()
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    Public Sub LoadBuildings()
        Try

            ddlBuildings.Items.Clear()
            ddlBuildings.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            If ddlGroup.SelectedValue > 0 Then
                Dim obj As New LookupService.LookupServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As LookupService.MessageResultOfLkpBuildings = obj.GetBuildingsByCompanyGroupID(Lang, ddlGroup.SelectedValue)
                ddlBuildings.DataTextField = "BuildingName"
                ddlBuildings.DataValueField = "BuildingID"
                ddlBuildings.DataSource = MessageResult.Data
                ddlBuildings.DataBind()
            End If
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

    Public Sub LoadMeetingLocation()
        Try
            ddlRooms.Items.Clear()
            ddlRooms.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "Other"), 0))
            ddlRooms.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            If ddlFloor.SelectedValue > 0 AndAlso SessionVariables.LoginUser.IsRbsIntegration = 0 Then
                Dim obj As New LookupService.LookupServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As LookupService.MessageResultOfLkpRooms = obj.MeetingLocation_GetByFloorID(ddlFloor.SelectedValue, 1, Lang)
                ddlRooms.DataTextField = "RoomName"
                ddlRooms.DataValueField = "RoomID"
                ddlRooms.DataSource = MessageResult.Data
                ddlRooms.DataBind()
            End If

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Public Sub LoadBuildingDetails()
        Try
            If SessionVariables.LoginUser.UserType = 2 Then
                Dim obj As New LookupService.LookupServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As LookupService.MessageResultOfLkpBuildings = obj.Buildings_GetByBuildingID(ddlBuildings.SelectedValue, Lang)
                Dim dt As DataTable = MessageResult.Data
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    Dim IsVisitorCardUsed As Integer = dt.Rows(0)("IsVisitorCardUsed").ToString
                    If IsVisitorCardUsed = 1 Then
                        pnlAccessCardNo.Visible = True
                    Else
                        pnlAccessCardNo.Visible = False
                    End If
                Else
                    pnlAccessCardNo.Visible = False
                End If
            End If

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    Public Sub LoadRbsAvailableRooms()
        Try
            ddlRooms.Items.Clear()
            ddlRooms.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            If ddlFloor.SelectedValue > 0 Then
                Dim obj As New LookupService.LookupServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As LookupService.MessageResultOfLkpRooms = obj.MeetingLocation_GetByFloorID(ddlFloor.SelectedValue, 1, Lang)
                ddlRooms.DataTextField = Desc
                ddlRooms.DataValueField = "RoomID"
                ddlRooms.DataSource = MessageResult.Data
                ddlRooms.DataBind()
            End If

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
            ddlNatinality.Items.Clear()
            ddlNatinality.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlNatinality.DataTextField = Desc
            ddlNatinality.DataValueField = "NationalityID"
            ddlNatinality.DataSource = MessageReult.list
            ddlNatinality.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub LoadDocumentType()
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As LookupService.MessageResultOfLkpDocumentType = obj.GetDocumentType(Lang)
            ddlEvidenceType.Items.Clear()
            ddlEvidenceType.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlEvidenceType.DataTextField = "DocName"
            ddlEvidenceType.DataValueField = "Doc_ID"
            ddlEvidenceType.DataSource = MessageReult.Data
            ddlEvidenceType.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    'Private Sub FillEvidenceType()
    '    Try

    '        'Dim MessageReult As LookupService.MessageResultOfLkpEvidence = New LookupService.LookupServiceSoapClient().GetAllEvidence(Lang)
    '        ddlEvidenceType.Items.Clear()
    '        ddlEvidenceType.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
    '        ddlEvidenceType.Items.Insert(1, New ListItem(IIf(Lang = 0, "Emirates ID", "الهوية الإماراتية"), "1"))
    '        ddlEvidenceType.Items.Insert(2, New ListItem(IIf(Lang = 0, "Passport", "جواز السفر"), "2"))
    '        ddlEvidenceType.Items.Insert(3, New ListItem(IIf(Lang = 0, "Other", "غير ذلك"), "3"))
    '        'ddlEvidenceType.DataTextField = IIf(SessionVariables.CultureInfo.Value = "en-US", "Desc_En", "Desc_Ar")
    '        'ddlEvidenceType.DataValueField = "ID"
    '        'ddlEvidenceType.DataSource = MessageReult.Data
    '        'ddlEvidenceType.DataBind()
    '    Catch ex As Exception
    '        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
    '    End Try
    'End Sub

    Public Sub LoadVisitReason()
        Try

            ddlVisitReason.Items.Clear()
            ddlVisitReason.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))

            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpVisitReasons = obj.GetAllReason(1)
            ddlVisitReason.DataTextField = Desc
            ddlVisitReason.DataValueField = "ResID"
            ddlVisitReason.DataSource = MessageResult.list
            ddlVisitReason.DataBind()

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Public Sub LoadSupplier()
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As LookupService.MessageResultOfSupplier = obj.Supplier_GetAll(Lang, 1)
            ddlCompany.Items.Clear()
            ddlCompany.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlCompany.DataTextField = Desc
            ddlCompany.DataValueField = "SAccNo"
            ddlCompany.DataSource = MessageReult.list
            ddlCompany.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub Visits_VisitRequest_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then

            Dim formID As String = "24,126"
            If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
                Response.Redirect("~/default/Logout.aspx", False)
            End If

            Try
                btnMoi.Visible = SessionVariables.LoginUser.IsMoiIntegration

                dtpVisitDate.DbSelectedDate = Date.Now
                rdpEndVisitDate.DbSelectedDate = Date.Now
                'rdpEndVisitDate.Enabled = False

                hfVisitInterval.Value = SessionVariables.setupApp.DefaultVisitInterval
                hfVisitTime.Value = SessionVariables.setupApp.DefaultVisitTime
                hfStartVisitHour.Value = SessionVariables.setupApp.StartVisitTime
                hfEndVisitHour.Value = SessionVariables.setupApp.EndVisitTime
                hfLoginUserID.Value = SessionVariables.LoginUser.ID
                hfDocSize.Value = ConfigurationManager.AppSettings("DocUploadSize")
                hfEnableOtherDocuments.Value = SessionVariables.LoginUser.EnableOtherDocuments

                If SessionVariables.setupApp.MultiVisit = 1 Then
                    rdpEndVisitDate.Enabled = True
                    rdpEndVisitDate.DatePopupButton.Visible = True
                Else
                    rdpEndVisitDate.Enabled = False
                    rdpEndVisitDate.DatePopupButton.Visible = False
                End If

                Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)

                If String.IsNullOrEmpty(securl("VisitType").ToString) AndAlso Not IsNumeric(securl("VisitType").ToString) Then
                    Response.Redirect("../Default/Logout.aspx", False)
                End If

                'VisitType = securl("VisitType").ToString
                'Type = securl("Type").ToString


                ' Fix: VisitType must be numeric — redirect if missing or invalid
                Dim rawVisitType As String = If(securl("VisitType"), "")
                If String.IsNullOrEmpty(rawVisitType) OrElse Not Text.RegularExpressions.Regex.IsMatch(rawVisitType, "^\d+$") Then
                    Response.Redirect("../Default/Logout.aspx", False)
                End If
                VisitType = rawVisitType

                ' Fix: Type must be short alpha only
                Dim rawType As String = If(securl("Type"), "")
                If Text.RegularExpressions.Regex.IsMatch(rawType, "^[A-Za-z]{0,10}$") Then
                    Type = rawType
                End If

                If Type = "V" Then
                    Helper.EnableControls(pnlVisitDetails, False)
                    pnlVisitors.Visible = False
                    pnlAction.Visible = False
                    gvVisitors.Columns(6).Visible = False
                End If

                If SessionVariables.CultureInfo.Value = "en-US" Then
                    Lang = 0
                    Desc = "DescEn"
                    If VisitType = 2 Then
                        lblHeader.Text = "Visit Request - Normal"

                    ElseIf VisitType = 3 Then
                        lblHeader.Text = "Visit Request - Contractors"
                        pnlContractor.Visible = True
                    End If
                Else
                    Lang = 1
                    Desc = "DescAr"
                    If VisitType = 2 Then
                        lblHeader.Text = "طلب زيارة- عادي"

                    ElseIf VisitType = 3 Then
                        lblHeader.Text = "طلب زيارة- شركات"
                        pnlContractor.Visible = True
                    End If
                End If

                LoadNationality()
                LoadDocumentType()
                LoadVisitReason()
                LoadSupplier()

                If Not String.IsNullOrEmpty(securl("AppNo")) Then
                    AppNo = securl("AppNo")
                    SetHeaderBack(securl)
                    GetHeaderData()
                    GetAppDetails()
                    VisitTrans1.AppNo = AppNo
                    gvVisitorsBind()
                Else

                    dtpVisitDate.MinDate = DateTime.Now

                    If DateTime.Parse(SessionVariables.setupApp.StartVisitTime) > DateTime.Parse(Date.Now.ToShortTimeString) Then
                        txtVisitTime.Text = SessionVariables.setupApp.StartVisitTime
                    Else
                        txtVisitTime.Text = DateTime.Now.ToString("hh:mm tt")
                    End If

                    If DateTime.Parse(DateTime.Parse(txtVisitTime.Text).AddMinutes(SessionVariables.setupApp.DefaultVisitTime)) > DateTime.Parse(SessionVariables.setupApp.EndVisitTime) Then
                        txtLeaveTime.Text = SessionVariables.setupApp.EndVisitTime
                    Else
                        txtLeaveTime.Text = DateTime.Parse(txtVisitTime.Text).AddMinutes(SessionVariables.setupApp.DefaultVisitTime).ToString("hh:mm tt")
                    End If

                    LoadCompanyGroup()
                    If SessionVariables.LoginUser.CompanyGrpID > 0 Then
                        ddlGroup.SelectedValue = SessionVariables.LoginUser.CompanyGrpID
                    End If
                    ddlGroup.Enabled = False

                    LoadSections()

                    LoadBuildings()
                    If SessionVariables.LoginUser.BuildingID > 0 Then
                        ddlBuildings.SelectedValue = SessionVariables.LoginUser.BuildingID
                    Else
                        ddlBuildings.SelectedIndex = -1
                    End If
                    LoadBuildingDetails()
                    LoadFloors()


                    If SessionVariables.LoginUser.UserType = 2 Then 'Receptionist
                        LoadDivisions()
                        SetReceptionistControls(True)

                    ElseIf SessionVariables.LoginUser.UserType = 6 Then 'Secretary
                        If SessionVariables.LoginUser.Section > 0 Then
                            ddlSection.SelectedValue = SessionVariables.LoginUser.Section
                            ddlSection.Enabled = False
                        End If

                        LoadDivisions()
                        If SessionVariables.LoginUser.Division > 0 Then
                            ddlDivisions.SelectedValue = SessionVariables.LoginUser.Division
                            ddlDivisions.Enabled = False
                        End If

                        If SessionVariables.LoginUser.FloorID > 0 Then
                            ddlFloor.SelectedValue = SessionVariables.LoginUser.FloorID
                        End If

                        SetSecretaryControls(True)
                    Else
                        If SessionVariables.LoginUser.Section > 0 Then
                            ddlSection.SelectedValue = SessionVariables.LoginUser.Section
                        End If
                        ddlSection.Enabled = False

                        LoadDivisions()
                        If SessionVariables.LoginUser.Division > 0 Then
                            ddlDivisions.SelectedValue = SessionVariables.LoginUser.Division
                        End If
                        ddlDivisions.Enabled = False

                        txtExtension.Text = SessionVariables.LoginUser.Extension
                        txtPhoneNumber.Text = SessionVariables.LoginUser.Mobile

                        txtHost.Text = IIf(String.IsNullOrEmpty(SessionVariables.LoginUser.fullName), SessionVariables.LoginUser.fullNameAR, SessionVariables.LoginUser.fullName)
                        hfHostID.Value = SessionVariables.LoginUser.ID
                        txtHost.Enabled = False

                        If SessionVariables.LoginUser.FloorID > 0 Then
                            ddlFloor.SelectedValue = SessionVariables.LoginUser.FloorID
                        End If
                        hlTemplate.NavigateUrl = New SecureUrl("../Handler/FileDownload.ashx?FileType=1&FilePath=" & ConfigurationManager.AppSettings("VisitorsFile") & "&FileName=Host.xlsx").ToString

                    End If

                    If SessionVariables.LoginUser.IsRbsIntegration = 0 Then
                        LoadMeetingLocation()
                    Else
                        ddlRooms.Items.Clear()
                        ddlRooms.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
                        ddlRooms.Enabled = False
                        pnlRbsRooms.Visible = True
                    End If

                End If

                StatusBind()

                pnlCompany.Enabled = True
                pnlCompany.Visible = True


            Catch ex As Exception
                CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            End Try
        End If
    End Sub

    Public Sub StatusBind()
        Try
            Dim obj As New VisitService.VisitServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As VisitService.MessageResultOfLkpVisitStatus = obj.GetVisitStatusByActorID(SessionVariables.LoginUser.UserType, Lang, AppNo, SessionVariables.LoginUser.ID, VisitType)
            dlStatus.DataSource = MessageReult.list
            dlStatus.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Protected Sub btnSaveVisitor_Click(sender As Object, e As System.EventArgs) Handles btnSaveVisitor.Click

        If ddlEvidenceType.SelectedValue = 1 AndAlso EIDA.isValidUAE_IDN(txtIDNo.Text.Trim) = False Then
            Messages.ShowMessage(IIf(Lang = 0, Messages.IDNoEn, Messages.IDNoAr), Messages.info, Page)
            Exit Sub
        End If

        If SessionVariables.LoginUser.UserType = 2 Then
            If ddlEvidenceType.SelectedValue = 1 AndAlso ddlNatinality.SelectedValue = 397 Then
                Messages.ShowMessage("Please, select Nationality", Messages.info, Page)
                Exit Sub
            End If

            'Dim DateNow As DateTime
            'Try
            '    DateNow = DateTime.ParseExact(DateTime.Now.ToString("dd/MM/yyyy"), "dd/MM/yyyy", New System.Globalization.CultureInfo(SessionVariables.CultureInfo.Value))

            'Catch ex As Exception
            '    DateNow = DateTime.ParseExact(DateTime.Now.ToString("dd/MM/yyyy"), "MM/dd/yyyy", New System.Globalization.CultureInfo(SessionVariables.CultureInfo.Value))
            'End Try
            If Not String.IsNullOrEmpty(txtDocExpiryDate.DbSelectedDate) AndAlso Convert.ToDateTime(txtDocExpiryDate.DbSelectedDate) < DateTime.Now Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.VisitorDocExpiredEn, Messages.VisitorDocExpiredAr), Messages.info, Page)
                Exit Sub
            End If
        End If

        Dim CompanyName, CompanyID As String
        Dim Photo As Byte() = Nothing

        If rbContractor.SelectedValue = 1 Then
            CompanyName = ddlCompany.SelectedItem.Text
            CompanyID = ddlCompany.SelectedValue
        Else
            CompanyName = txtSupplier.Text
            CompanyID = -1
        End If

        Dim NatID As Integer
        Dim NatName As String

        If ddlNatinality.SelectedValue = -1 Then
            NatID = 397
            NatName = Nothing
        Else
            NatID = ddlNatinality.SelectedValue
            NatName = ddlNatinality.SelectedItem.Text
        End If

        If String.IsNullOrEmpty(AppNo) Then
            If Visitors Is Nothing Then
                Try

                    Visitors = New DataTable("Visitors")
                    Visitors.Columns.Add("AppNo", GetType(String))
                    Visitors.Columns.Add("Email", GetType(String))
                    Visitors.Columns.Add("MobileNo", GetType(String))
                    Visitors.Columns.Add("VisitorName", GetType(String))
                    Visitors.Columns.Add("CompanyName", GetType(String))
                    Visitors.Columns.Add("NatID", GetType(Integer))
                    Visitors.Columns.Add("DocumentType", GetType(Integer))
                    Visitors.Columns.Add("DocumentNo", GetType(String))
                    Visitors.Columns.Add("DocumentExpiryDate", GetType(String))
                    Visitors.Columns.Add("CompanyID", GetType(Integer))
                    Visitors.Columns.Add("Image", GetType(Byte()))
                    Visitors.Columns.Add("GatePassNo", GetType(String))
                    Visitors.Columns.Add("VisitorID", GetType(Long))
                    Visitors.Columns.Add("IsBlackList", GetType(Integer))
                    Visitors.Columns.Add("UpdateUserID", GetType(String))
                    Visitors.Columns.Add("UpdateFullName", GetType(String))
                    Visitors.Columns.Add("Nationality", GetType(String))

                Catch ex As Exception
                    Messages.ShowMessage(IIf(Lang = 0, Messages.SavingErrorEn, Messages.SavingErrorAr), Messages.err, Page)
                    CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
                    Exit Sub
                End Try
            End If

            Try

                If VisitorsRowIsSelected = True Then

                    Dim VisitorCurrentEmail As String = Visitors.Rows(VisitorsRowIndex)("Email").ToString
                    If VisitorCurrentEmail <> txtEmail.Text Then
                        Dim foundAuthors As DataRow() = Visitors.Select("Email = '" + txtEmail.Text + "'")
                        If foundAuthors.Length > 0 Then
                            Messages.ShowMessage(IIf(Lang = 0, Messages.EmailExistEn, Messages.EmailExistAr), Messages.info, Page)
                            Exit Sub
                        End If
                    End If
                    Visitors.Rows(VisitorsRowIndex)("Email") = txtEmail.Text
                    Visitors.Rows(VisitorsRowIndex)("MobileNo") = txtMobileNumber.Text
                    Visitors.Rows(VisitorsRowIndex)("VisitorName") = txtFullName.Text
                    Visitors.Rows(VisitorsRowIndex)("CompanyName") = CompanyName
                    Visitors.Rows(VisitorsRowIndex)("NatID") = NatID
                    Visitors.Rows(VisitorsRowIndex)("DocumentType") = ddlEvidenceType.SelectedValue
                    Visitors.Rows(VisitorsRowIndex)("DocumentNo") = txtIDNo.Text
                    Visitors.Rows(VisitorsRowIndex)("DocumentExpiryDate") = txtDocExpiryDate.DbSelectedDate
                    Visitors.Rows(VisitorsRowIndex)("CompanyID") = CompanyID
                    Visitors.Rows(VisitorsRowIndex)("GatePassNo") = txtAccessCardNo.Text
                    Visitors.Rows(VisitorsRowIndex)("Nationality") = NatName

                    If Not String.IsNullOrEmpty(hfPhoto.Value) Then
                        Photo = Convert.FromBase64String(hfPhoto.Value)
                        Visitors.Rows(VisitorsRowIndex)("Image") = Photo
                    End If

                Else
                    Dim foundAuthors As DataRow() = Visitors.Select("Email = '" + txtEmail.Text + "'")
                    If foundAuthors.Length > 0 Then
                        Messages.ShowMessage(IIf(Lang = 0, Messages.EmailExistEn, Messages.EmailExistAr), Messages.info, Page)
                        Exit Sub
                    End If

                    If Not String.IsNullOrEmpty(hfPhoto.Value) Then
                        Photo = Convert.FromBase64String(hfPhoto.Value)
                    End If

                    Dim obj As New VisitorService.VisitorServiceSoapClient()

                    obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                    obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                    Dim MessageReult As VisitorService.MessageResultOfVisitorsDetails = obj.Visitor_CheckBlackList(0, txtEmail.Text, txtIDNo.Text, txtMobileNumber.Text, NatID)

                    Visitors.Rows.Add("", txtEmail.Text, txtMobileNumber.Text, txtFullName.Text, CompanyName, NatID, ddlEvidenceType.SelectedValue, txtIDNo.Text, IIf(Not txtDocExpiryDate.DbSelectedDate Is Nothing, Convert.ToDateTime(txtDocExpiryDate.DbSelectedDate).ToString("MM/dd/yyyy"), txtDocExpiryDate.DbSelectedDate), CompanyID, Photo, txtAccessCardNo.Text, 0, MessageReult.ErrorCode, SessionVariables.LoginUser.UsrID, SessionVariables.LoginUser.fullName, NatName)
                    Messages.ShowMessage(IIf(Lang = 0, Messages.SavingSuccessEn, Messages.SavingSuccessAr), Messages.success, Page)
                End If

            Catch ex As Exception
                Messages.ShowMessage(IIf(Lang = 0, Messages.SavingErrorEn, Messages.SavingErrorAr), Messages.err, Page)
                CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
                Exit Sub
            End Try

        Else

            'Dim DateNow As DateTime
            'Try
            '    DateNow = DateTime.ParseExact(DateTime.Now.ToString("dd/MM/yyyy"), "dd/MM/yyyy", New System.Globalization.CultureInfo(SessionVariables.CultureInfo.Value))

            'Catch ex As Exception
            '    DateNow = DateTime.ParseExact(DateTime.Now.ToString("dd/MM/yyyy"), "MM/dd/yyyy", New System.Globalization.CultureInfo(SessionVariables.CultureInfo.Value))
            'End Try
            'If Not String.IsNullOrEmpty(txtDocExpiryDate.DbSelectedDate) AndAlso txtDocExpiryDate.DbSelectedDate < DateNow Then
            '    Messages.ShowMessage(IIf(Lang = 0, Messages.VisitorDocExpiredEn, Messages.VisitorDocExpiredAr), Messages.info, Page)
            '    Exit Sub
            'End If

            Dim v As New VisitorService.VisitorsDetails()
            v.ArName1 = txtFullName.Text
            v.BookID = IIf(Not String.IsNullOrEmpty(hfBookID.Value), hfBookID.Value, Nothing)
            v.Comments = txtVisitorNotes.Text
            v.CompanyId = CompanyID
            v.Email = txtEmail.Text
            v.AppNo = AppNo
            v.MobileNo = txtMobileNumber.Text
            v.Nationality = NatID
            v.NationalityName = NatName
            v.EIDACardNo = txtIDNo.Text
            v.DocumentNo = txtIDNo.Text
            v.DocumentType = ddlEvidenceType.SelectedValue
            v.CompanyName = txtSupplier.Text
            v.IDExpiryDate = txtDocExpiryDate.DbSelectedDate
            v.UpdateUserID = SessionVariables.LoginUser.UsrID
            v.UpdateUserFullName = SessionVariables.LoginUser.fullName
            v.GateNo = txtAccessCardNo.Text

            If Not String.IsNullOrEmpty(hfPhoto.Value) Then
                v.Image = Convert.FromBase64String(hfPhoto.Value)
            End If

            If String.IsNullOrEmpty(hfVisitorID.Value) Then
                Dim obj As New VisitorService.VisitorServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageReult As VisitorService.MessageResultOfVisitorsDetails = obj.InsertVisitor(v)
                If MessageReult.ErrorCode = 0 Then

                    'Helper.EmptyControls(pnlVisitorsDetails)
                    'ddlSupplier.SelectedValue = CompanyID
                    txtIDNo.ReadOnly = False
                    imgVisitor.ImageUrl = "~/assets/img/profileImg.jpg"
                    ' gvVisitorsBind()

                    Messages.ShowMessage(IIf(Lang = 0, Messages.SavingSuccessEn, Messages.SavingSuccessAr), Messages.success, Page)

                ElseIf MessageReult.ErrorCode = -2 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.VisitorsSameDocNoEn, Messages.VisitorsSameDocNoAr), Messages.info, Page)

                ElseIf MessageReult.ErrorCode = -3 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.EmailExistEn, Messages.EmailExistAr), Messages.info, Page)

                ElseIf MessageReult.ErrorCode = -4 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.WatchListExistEn, Messages.WatchListExistAr), Messages.info, Page)

                ElseIf MessageReult.ErrorCode = -5 Then
                    Messages.ShowMessage("Can not complete this action, Please review the administrator", Messages.info, Page)

                ElseIf MessageReult.ErrorCode = -6 Then
                    Messages.ShowMessage("Please, Insert Access Card No.", Messages.info, Page)

                ElseIf MessageReult.ErrorCode = -7 Then
                    Messages.ShowMessage("Access Card No already in use, please use different one.", Messages.info, Page)

                ElseIf MessageReult.ErrorCode = -8 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.CantAddVisitorFromSameGroupEn, Messages.CantAddVisitorFromSameGroupAr), Messages.info, Page)

                ElseIf MessageReult.ErrorCode = -100 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.MaxVisitorsEn, Messages.MaxVisitorsAr), Messages.info, Page)

                ElseIf MessageReult.ErrorCode = -102 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.MaxVisitorsPerRequestEn, Messages.MaxVisitorsPerRequestAr), Messages.info, Page)

                Else
                    Messages.ShowMessage(IIf(Lang = 0, Messages.SavingErrorEn, Messages.SavingErrorAr), Messages.err, Page)

                End If
            Else
                v.VisitorID = hfVisitorID.Value
                Dim obj As New VisitorService.VisitorServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageReult As VisitorService.MessageResultOfVisitorsDetails = obj.UpdateVisitor(v)
                If MessageReult.ErrorCode = 0 Then
                    'Helper.EmptyControls(pnlVisitorsDetails)
                    txtIDNo.ReadOnly = False
                    imgVisitor.ImageUrl = "~/assets/img/profileImg.jpg"
                    'gvVisitorsBind()
                    Messages.ShowMessage(IIf(Lang = 0, Messages.UpdateSuccessEn, Messages.UpdateSuccessAr), Messages.success, Page)

                ElseIf MessageReult.ErrorCode = -2 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.VisitorsSameDocNoEn, Messages.VisitorsSameDocNoAr), Messages.info, Page)

                ElseIf MessageReult.ErrorCode = -3 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.EmailExistEn, Messages.EmailExistAr), Messages.info, Page)

                ElseIf MessageReult.ErrorCode = -4 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.WatchListExistEn, Messages.WatchListExistAr), Messages.info, Page)

                Else
                    Messages.ShowMessage(IIf(Lang = 0, Messages.UpdateErrorEn, Messages.UpdateErrorAr), Messages.err, Page)
                End If
            End If
        End If

        gvVisitorsBind()

        ClearVisitor()

    End Sub

    Protected Sub gvVisitors_RowCommand(sender As Object, e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvVisitors.RowCommand

        Dim idPattern As String = "^[A-Za-z]?\d+$"

        If e.CommandName = "Del" Then
            Try
                If String.IsNullOrEmpty(AppNo) Then
                    Dim row As GridViewRow = CType(CType(e.CommandSource, Button).NamingContainer, GridViewRow)
                    Dim index As Integer = row.RowIndex
                    Visitors.Rows(index).Delete()
                    ClearVisitor()
                    Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteSuccessEn, Messages.DeleteSuccessAr), Messages.success, Page)
                Else
                    Dim rawDel As String = CStr(If(e.CommandArgument, ""))
                    If String.IsNullOrEmpty(rawDel) OrElse Not Text.RegularExpressions.Regex.IsMatch(rawDel, idPattern) Then
                        Exit Sub
                    End If

                    Dim obj As New VisitorService.VisitorServiceSoapClient()
                    obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                    obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                    Dim MessageReult As VisitorService.MessageResultOfVisitorsDetails = obj.DeleteVisitor(rawDel)
                    If MessageReult.ErrorCode = 0 Then
                        Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteSuccessEn, Messages.DeleteSuccessAr), Messages.success, Page)
                    Else
                        Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorAr), Messages.err, Page)
                    End If
                End If

            Catch ex As Exception
                Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorAr), Messages.err, Page)
                Exit Sub
            End Try

            gvVisitorsBind()

        ElseIf e.CommandName = "Upd" Then
            ClearVisitor()
            Try
                If String.IsNullOrEmpty(AppNo) Then
                    Dim row As GridViewRow = CType(CType(e.CommandSource, ImageButton).NamingContainer, GridViewRow)
                    VisitorsRowIndex = row.RowIndex
                    VisitorsRowIsSelected = True

                    txtFullName.Text = Server.HtmlEncode(Visitors.Rows(VisitorsRowIndex)("VisitorName").ToString)
                    txtSupplier.Text = Server.HtmlEncode(Visitors.Rows(VisitorsRowIndex)("CompanyName").ToString)
                    txtMobileNumber.Text = Server.HtmlEncode(Visitors.Rows(VisitorsRowIndex)("MobileNo").ToString)
                    txtEmail.Text = Server.HtmlEncode(Visitors.Rows(VisitorsRowIndex)("Email").ToString)
                    txtIDNo.Text = Server.HtmlEncode(Visitors.Rows(VisitorsRowIndex)("DocumentNo").ToString)
                    txtDocExpiryDate.DbSelectedDate = Visitors.Rows(VisitorsRowIndex)("DocumentExpiryDate").ToString
                    txtAccessCardNo.Text = Server.HtmlEncode(Visitors.Rows(VisitorsRowIndex)("GatePassNo").ToString)

                    If Not String.IsNullOrEmpty(Visitors.Rows(VisitorsRowIndex)("DocumentType").ToString) AndAlso
                   Visitors.Rows(VisitorsRowIndex)("DocumentType").ToString > 0 Then
                        ddlEvidenceType.SelectedValue = Visitors.Rows(VisitorsRowIndex)("DocumentType").ToString
                    End If

                    If Not String.IsNullOrEmpty(Visitors.Rows(VisitorsRowIndex)("NatID").ToString) AndAlso
                   Visitors.Rows(VisitorsRowIndex)("NatID").ToString > 0 Then
                        ddlNatinality.SelectedValue = Visitors.Rows(VisitorsRowIndex)("NatID").ToString
                    End If

                    If Not String.IsNullOrEmpty(Visitors.Rows(VisitorsRowIndex)("CompanyID").ToString) AndAlso
                   Visitors.Rows(VisitorsRowIndex)("CompanyID").ToString > 0 Then
                        ddlCompany.SelectedValue = Visitors.Rows(VisitorsRowIndex)("CompanyID").ToString
                    End If

                    If Visitors.Rows(VisitorsRowIndex).IsNull("DocumentExpiryDate") Then
                        txtDocExpiryDate.MinDate = Date.Now
                    Else
                        Dim DocumentExpiryDate As Nullable(Of DateTime) = CDate(Visitors.Rows(VisitorsRowIndex)("DocumentExpiryDate"))
                        If DocumentExpiryDate >= Date.Now Then
                            txtDocExpiryDate.MinDate = Date.Now
                        Else
                            txtDocExpiryDate.MinDate = DocumentExpiryDate
                        End If
                    End If

                    If Not IsDBNull(Visitors.Rows(VisitorsRowIndex)("Image")) Then
                        Dim imageBytes As Byte() = TryCast(Visitors.Rows(VisitorsRowIndex)("Image"), Byte())
                        If imageBytes IsNot Nothing AndAlso imageBytes.Length > 0 Then
                            Dim base64Image As String = Convert.ToBase64String(imageBytes)
                            hfPhoto.Value = base64Image
                            imgVisitor.ImageUrl = "data:image/jpeg;base64," & base64Image
                        End If
                    End If

                Else
                    Dim rawUpd As String = CStr(If(e.CommandArgument, ""))
                    If String.IsNullOrEmpty(rawUpd) OrElse Not Text.RegularExpressions.Regex.IsMatch(rawUpd, idPattern) Then
                        Exit Sub
                    End If

                    Dim obj As New VisitorService.VisitorServiceSoapClient()
                    obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                    obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                    Dim MessageReult As VisitorService.MessageResultOfVisitorsDetails = obj.GetVisitorByID(rawUpd)
                    Dim v As VisitorService.VisitorsDetails = MessageReult.Entity

                    If v IsNot Nothing Then
                        txtFullName.Text = Server.HtmlEncode(If(v.ArName1, ""))
                        txtSupplier.Text = Server.HtmlEncode(If(v.CompanyName, ""))
                        txtMobileNumber.Text = Server.HtmlEncode(If(v.MobileNo, ""))
                        txtEmail.Text = Server.HtmlEncode(If(v.Email, ""))
                        txtVisitorNotes.Text = Server.HtmlEncode(If(v.Comments, ""))
                        txtIDNo.Text = Server.HtmlEncode(If(v.DocumentNo, ""))
                        txtAccessCardNo.Text = Server.HtmlEncode(If(v.GateNo, ""))
                        hfVisitorID.Value = Server.HtmlEncode(If(v.VisitorID, ""))
                        hfBookID.Value = Server.HtmlEncode(If(v.BookID.ToString(), ""))

                        ddlNatinality.SelectedValue = IIf(v.Nationality = 0, "-1", v.Nationality)
                        ddlCompany.SelectedValue = IIf(v.CompanyId = 0, "-1", v.CompanyId)
                        ddlEvidenceType.SelectedValue = IIf(v.DocumentType Is Nothing, "-1", v.DocumentType)
                        txtDocExpiryDate.DbSelectedDate = v.IDExpiryDate

                        If v.IDExpiryDate Is Nothing Then
                            txtDocExpiryDate.MinDate = Date.Now
                        Else
                            If v.IDExpiryDate >= Date.Now Then
                                txtDocExpiryDate.MinDate = Date.Now
                            Else
                                txtDocExpiryDate.MinDate = v.IDExpiryDate
                            End If
                        End If

                        If v.Image IsNot Nothing AndAlso v.Image.Length > 0 Then
                            Dim base64Image As String = Convert.ToBase64String(v.Image)
                            hfPhoto.Value = base64Image
                            imgVisitor.ImageUrl = "data:image/jpeg;base64," & base64Image
                        End If

                        txtIDNo.ReadOnly = True
                    End If
                End If

            Catch ex As Exception
                CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
                Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorAr), Messages.err, Page)
            End Try
        End If

    End Sub

    Public Sub gvVisitorsBind()

        Try
            If String.IsNullOrEmpty(AppNo) Then
                gvVisitors.DataSource = Visitors
            Else
                Dim obj As New VisitorService.VisitorServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageReult As VisitorService.MessageResultOfVisitorsDetails = obj.GetVisitorsByAppNo(Lang, AppNo)
                Dim dt As DataTable = MessageReult.Data
                gvVisitors.DataSource = dt
            End If
            gvVisitors.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Protected Sub gvVisitors_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvVisitors.PageIndexChanging
        gvVisitors.PageIndex = e.NewPageIndex
        gvVisitorsBind()
    End Sub


    Protected Sub gvVisitors_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvVisitors.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            If CBool(DataBinder.Eval(e.Row.DataItem, "IsBlackList").ToString) = True Then
                e.Row.CssClass = "blacklist-block"
                ' e.Row.BackColor = GetColor("#f42a3f")
                'e.Row.ForeColor = GetColor("#f42a3f")
            End If

            Dim arr() As Byte = Nothing
            Dim img As Image = CType(e.Row.FindControl("imgPhoto"), Image)
            If Not IsDBNull(DataBinder.Eval(e.Row.DataItem, "Image")) Then
                arr = CType(DataBinder.Eval(e.Row.DataItem, "Image"), Byte())
            End If

            Try
                If arr IsNot Nothing Then
                    Dim url As String = "data:image/jpeg;base64," + Convert.ToBase64String(arr)
                    img.ImageUrl = url
                Else
                    img.ImageUrl = "../assets/img/profileImg.jpg"
                End If
            Catch ex As Exception
                img.ImageUrl = "../assets/img/profileImg.jpg"
            End Try

        End If
    End Sub
    Public Function GetColor(Hex As String) As Drawing.Color
        Return Drawing.ColorTranslator.FromHtml(Hex)
    End Function

    Private Sub btnHost_Click(sender As Object, e As EventArgs) Handles btnHost.Click
        Try


            If String.IsNullOrEmpty(hfHostID.Value) Then
                ddlBuildings.SelectedValue = -1
                LoadBuildingDetails()
                LoadFloors()
                LoadMeetingLocation()
            Else
                'Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = New SysUsersService.SysUsersServiceSoapClient().GetActiveWID(hfHostID.Value)
                Dim obj As New SysUsersService.SysUsersServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.GetActiveWID(hfHostID.Value)
                Dim data As DataTable = MessageResult.Data

                If data IsNot Nothing AndAlso data.Rows.Count > 0 Then

                    CheckAvailability = data.Rows(0)("CheckAvailability").ToString
                    'If CheckAvailability = 1 Then
                    '    btnHostAvailability.Visible = True
                    '    hfHostAvailableStatus.Value = 0
                    'End If
                    CheckHostAvailability()

                    If Not String.IsNullOrEmpty(data.Rows(0)("Company_GroupID").ToString) Then
                        ddlGroup.SelectedValue = data.Rows(0)("Company_GroupID").ToString
                    End If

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

                    LoadBuildingDetails()

                    LoadFloors()
                    Try
                        If Not String.IsNullOrEmpty(data.Rows(0)("Def_FloorID").ToString) Then
                            ddlFloor.SelectedValue = data.Rows(0)("Def_FloorID").ToString
                        End If
                    Catch ex As Exception
                        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
                    End Try


                    LoadMeetingLocation()
                    'If Not String.IsNullOrEmpty(data.Rows(0)("Def_RoomID").ToString) Then
                    '    ddlRoom.SelectedValue = data.Rows(0)("Def_RoomID").ToString
                    'End If

                    LoadSections()
                    Try
                        If Not String.IsNullOrEmpty(data.Rows(0)("SectionID").ToString) Then
                            ddlSection.SelectedValue = data.Rows(0)("SectionID").ToString
                        End If
                    Catch ex As Exception
                        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
                    End Try


                    LoadDivisions()
                    Try
                        If Not String.IsNullOrEmpty(data.Rows(0)("DivisionID").ToString) Then
                            ddlDivisions.SelectedValue = data.Rows(0)("DivisionID").ToString
                        End If

                        txtExtension.Text = data.Rows(0)("Extension").ToString
                        txtPhoneNumber.Text = data.Rows(0)("UserMobileNo").ToString
                        hfUserPin.Value = data.Rows(0)("UserPin").ToString
                    Catch ex As Exception
                        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
                    End Try

                    StatusBind()

                Else

                    SetHostMsg(-1, "", "")
                    'Messages.ShowMessage(IIf(Lang = 0, Messages.HostNotAvailableEn, Messages.HostNotAvailableAr), Messages.info, Me.Parent)
                End If

            End If

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "SetFocus();", True)

        Catch ex As Exception
            ClearHost()
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub



    Public Sub SetHostMsg(HostAvailable As Integer, StatusMessageAr As String, StatusMessageEn As String)

        Dim StatusMessage As String = IIf(Lang = 0, StatusMessageEn, StatusMessageAr)
        If HostAvailable = 0 Then
            lblMsg.Text = StatusMessage
            divMsg.Attributes.Add("class", "hightlitelabelred")
            lblMsg.Visible = True
            hfHostAvailableStatus.Value = 0
        ElseIf HostAvailable = 1 Then
            lblMsg.Text = StatusMessage
            divMsg.Attributes.Add("class", "hightlitelabelgreen")
            lblMsg.Visible = True
            hfHostAvailableStatus.Value = 1
        Else
            lblMsg.Text = Resources.Strings.NoData
            divMsg.Attributes.Add("class", "hightlitelabelred")
            lblMsg.Visible = True
            hfHostAvailableStatus.Value = 0
        End If

    End Sub

    Private Shared Function ComputeSha256Hash(ByVal value As String) As String
        ' Create a SHA256   
        Dim sha256Hash As SHA256 = SHA256.Create
        ' ComputeHash - returns byte array  
        Dim arrHash() As Byte = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(value))
        Return Convert.ToBase64String(arrHash)
    End Function

    Private Sub btnClearHost_Click(sender As Object, e As EventArgs) Handles btnClearHost.Click
        ClearHost()
    End Sub

    Private Sub ddlFloor_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlFloor.SelectedIndexChanged
        LoadMeetingLocation()
        txtMeetingLocation.Text = ""
        pnlRooms.Style.Add("display", "none")
    End Sub

    Private Sub ddlSection_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlSection.SelectedIndexChanged
        LoadDivisions()
        txtHost.Text = ""
        hfHostID.Value = ""
        txtExtension.Text = ""
    End Sub

    Private Sub ddlGroup_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlGroup.SelectedIndexChanged
        LoadSections()
        LoadDivisions()
        LoadBuildings()
        LoadBuildingDetails()
        LoadFloors()
        LoadMeetingLocation()
        txtMeetingLocation.Text = ""
        pnlRooms.Style.Add("display", "none")
        txtHost.Text = ""
        hfHostID.Value = ""
        txtExtension.Text = ""
    End Sub

    Private Sub ddlDivisions_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlDivisions.SelectedIndexChanged
        txtHost.Text = ""
        hfHostID.Value = ""
        txtExtension.Text = ""
    End Sub

    Private Sub ddlBuildings_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlBuildings.SelectedIndexChanged
        LoadBuildingDetails()
        LoadFloors()
        LoadMeetingLocation()
        txtMeetingLocation.Text = ""
        pnlRooms.Style.Add("display", "none")
    End Sub

    Public Sub SetReceptionistControls(controlVisible As Boolean)
        Dim display As String = "none"
        If controlVisible = True Then
            display = "block"
        End If
        pnlHost.Style.Add("display", display)
        pnlGroup.Style.Add("display", display)
        pnlMobile.Style.Add("display", display)
        pnlEida.Style.Add("display", display)

        pnlData.Visible = controlVisible

        rfNat.Enabled = controlVisible
        rfMobile.Enabled = controlVisible
        cvMobile.Enabled = controlVisible
        rfDocType.Enabled = controlVisible
        rfIDNo.Enabled = controlVisible
        rfDocExpiryDate.Enabled = controlVisible

        hlTemplate.NavigateUrl = New SecureUrl("../Handler/FileDownload.ashx?FileType=1&FilePath=" & ConfigurationManager.AppSettings("VisitorsFile") & "&FileName=Rec.xlsx").ToString

        'gvVisitors.Columns(5).Visible = controlVisible
        'gvVisitors.Columns(4).Visible = controlVisible
    End Sub

    Public Sub SetSecretaryControls(controlVisible As Boolean)
        Dim display As String = "none"
        If controlVisible = True Then
            display = "block"
        End If
        pnlHost.Style.Add("display", display)
        pnlGroup.Style.Add("display", display)

        hlTemplate.NavigateUrl = New SecureUrl("../Handler/FileDownload.ashx?FileType=1&FilePath=" & ConfigurationManager.AppSettings("VisitorsFile") & "&FileName=Host.xlsx").ToString
    End Sub

    Private Sub rbContractor_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbContractor.SelectedIndexChanged
        If rbContractor.SelectedValue = 0 Then
            pnlCompany.Enabled = True
            pnlCompany.Visible = True

            pnlCompanyList.Enabled = False
            pnlCompanyList.Visible = False
        Else
            pnlCompany.Enabled = False
            pnlCompany.Visible = False

            pnlCompanyList.Enabled = True
            pnlCompanyList.Visible = True
        End If
    End Sub

    Public Sub ClearVisitor()
        txtEmail.Text = ""
        txtMobileNumber.Text = ""
        txtFullName.Text = ""
        txtSupplier.Text = ""
        ddlCompany.SelectedValue = -1
        ddlNatinality.SelectedValue = -1
        ddlEvidenceType.SelectedValue = -1
        txtIDNo.Text = ""
        txtDocExpiryDate.DbSelectedDate = ""
        txtVisitorNotes.Text = ""
        imgVisitor.ImageUrl = "~/assets/img/profileImg.jpg"
        hfPhoto.Value = ""
        hfSignature.Value = ""
        hfBookID.Value = ""
        hfVisitorID.Value = ""
        txtAccessCardNo.Text = ""
        VisitorsRowIndex = 0
        VisitorsRowIsSelected = False
    End Sub

    Private Sub btnDraftSave_Click(sender As Object, e As EventArgs) Handles btnDraftSave.Click
        Dim status As Integer = SaveVisit()
        If status = 0 Then

            If Visitors IsNot Nothing AndAlso Visitors.Rows.Count > 0 Then
                Dim obj As New VisitorService.VisitorServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageReult As VisitorService.MessageResultOfVisitorsDetails = obj.Visitors_BulkInsert(Visitors, AppNo)
                If MessageReult.ErrorCode = 0 Then
                    Visitors = Nothing
                    gvVisitorsBind()
                    Messages.ShowMessage(IIf(Lang = 0, Messages.SavingSuccessEn, Messages.SavingSuccessAr), Messages.success, Me)

                Else
                    Messages.ShowMessage(IIf(Lang = 0, Messages.SavingErrorEn, Messages.SavingErrorAr), Messages.err, Me)
                End If
            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.SavingSuccessEn, Messages.SavingSuccessAr), Messages.success, Me)
            End If

        ElseIf status = -1 Then
            Messages.ShowMessage(IIf(Lang = 0, Messages.SavingErrorEn, Messages.SavingErrorAr), Messages.err, Me)

        ElseIf status = -2 Then
            Messages.ShowMessage(IIf(Lang = 0, Messages.CurrentEndVisitDateEn, Messages.CurrentEndVisitDateAr), Messages.info, Me)

        ElseIf status = -3 Then
            Messages.ShowMessage(IIf(Lang = 0, Messages.VisitEndTimeBiggerStartTimeEn, Messages.VisitEndTimeBiggerStartTimeAr), Messages.info, Me)
        End If
    End Sub
    Public Function SaveVisit() As Integer
        Dim CurrentDate As DateTime = New DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, 0)
        Dim VisitStartDate As DateTime = dtpVisitDate.DbSelectedDate
        Dim VisitEndDate As DateTime = IIf(SessionVariables.setupApp.MultiVisit = 1, rdpEndVisitDate.DbSelectedDate, VisitStartDate)

        Dim VisitStartDateNew As DateTime
        Dim VisitEndDateNew As DateTime

        'Try
        '    VisitStartDateNew = DateTime.ParseExact(VisitStartDate.ToString("dd") & "/" & VisitStartDate.ToString("MM") & "/" & VisitStartDate.ToString("yyyy"), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)

        'Catch ex As Exception
        '    VisitStartDateNew = VisitStartDate
        'End Try

        'Try
        '    VisitEndDateNew = DateTime.ParseExact(VisitEndDate.ToString("dd") & "/" & VisitEndDate.ToString("MM") & "/" & VisitEndDate.ToString("yyyy"), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("MM/dd/yyyy")
        'Catch ex As Exception
        '    VisitEndDateNew = VisitEndDate
        'End Try

        'Try
        '    CurrentDate = DateTime.ParseExact(CurrentDate.ToString("dd") & "/" & CurrentDate.ToString("MM") & "/" & CurrentDate.ToString("yyyy"), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("MM/dd/yyyy")
        'Catch ex As Exception
        'End Try

        VisitStartDateNew = New DateTime(VisitStartDate.Year, VisitStartDate.Month, VisitStartDate.Day, CDate(txtVisitTime.Text).Hour, CDate(txtVisitTime.Text).Minute, 0)
        VisitEndDateNew = New DateTime(VisitEndDate.Year, VisitEndDate.Month, VisitEndDate.Day, CDate(txtLeaveTime.Text).Hour, CDate(txtLeaveTime.Text).Minute, 0)
        If CurrentDate.Ticks > VisitEndDateNew.Ticks Then
            Return -2
        End If

        If VisitEndDateNew < CurrentDate Then
            Return -2
        End If

        Dim result As Integer = DateTime.Compare(CDate(txtVisitTime.Text), CDate(txtLeaveTime.Text))

        If result > 0 Then
            Return -3
        End If

        Dim vm As New VisitService.VisitorsMaster()
        vm.HostUserID = hfHostID.Value
        vm.HostUserName = txtHost.Text
        vm.HostPlaceOfUserID = Nothing
        vm.HostPlaceOfUserName = Nothing
        vm.VisitYear = Date.Now.Year
        vm.VTypeid = VisitType
        vm.SectionID = ddlSection.SelectedValue
        vm.DivisionID = ddlDivisions.SelectedValue
        vm.ReasonID = ddlVisitReason.SelectedValue
        vm.Gateid = 0
        vm.BuildingID = ddlBuildings.SelectedValue
        vm.FloorID = ddlFloor.SelectedValue
        vm.isGroupVisit = 0
        vm.isSingleDayVisit = 0 ' ddlVisitMulti.SelectedValue
        vm.WithVehicle = 0
        vm.WithAsset = 0
        vm.CheckIn_DateTime = Nothing
        vm.CheckOut_DateTime = Nothing
        vm.Appt_ArrivalDateTime = txtVisitTime.Text
        vm.Appt_DepartureDateTime = txtLeaveTime.Text
        vm.Schedule_FromDate = dtpVisitDate.DbSelectedDate
        vm.Schedule_To_Date = IIf(SessionVariables.setupApp.MultiVisit = 1, rdpEndVisitDate.DbSelectedDate, dtpVisitDate.DbSelectedDate)
        vm.VisitStatus = 0
        vm.Notes = txtNotes.Text
        vm.AppSourceID = 1
        vm.ActorID = SessionVariables.LoginUser.UserType
        vm.CreatedUserID = SessionVariables.LoginUser.ID
        vm.RbsID = 0
        vm.ReasonName = ddlVisitReason.SelectedItem.Text
        vm.CompanyGroupID = ddlGroup.SelectedValue
        vm.Extension = txtExtension.Text
        vm.PhoneNumber = txtPhoneNumber.Text

        If ddlRooms.SelectedValue = 0 Then
            vm.RoomID = 0
            vm.RoomName = txtMeetingLocation.Text
        Else
            vm.RoomID = ddlRooms.SelectedValue
            vm.RoomName = ddlRooms.SelectedItem.Text
        End If
        vm.Notes = txtVisitNotes.Text

        Dim MessageReult As VisitService.MessageResultOfVisitorsMaster
        Dim obj As New VisitService.VisitServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        If AppNo = "" Then
            MessageReult = obj.InsertVisit(vm)
            AppNo = MessageReult.Entity.AppNo
            VisitTrans1.AppNo = AppNo
            VisitTrans1.gvTransLogBind()
            VisitTrans1.LoadDiagram()
            'vm.AppNo = AppNo

            If MessageReult.ErrorCode = 0 Then
                btnBack.Visible = False
                GetHeaderData()
            End If
        Else
            vm.AppNo = AppNo
            MessageReult = obj.UpdateVisit(vm)

        End If

        If ddlRooms.SelectedValue > 0 Then
            pnlRooms.Style.Add("display", "none")
        Else
            pnlRooms.Style.Add("display", "block")
        End If

        Return MessageReult.ErrorCode
    End Function

    Public Sub GetHeaderData()
        If Not String.IsNullOrEmpty(AppNo) Then
            Dim obj As New VisitService.VisitServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As VisitService.MessageResultOfVisitorsMaster = obj.GetVisitHeader(Lang, AppNo, VisitType)

            Dim vm As VisitService.VisitorsMaster = MessageReult.Entity
            lblAppDateHeader.Text = DateTime.Parse(vm.SysDateTime).ToString("dd/MM/yyyy")
            lblAppStatusHeader.Text = vm.VisitStatusName
            lblSectionHeader.Text = vm.SectionName
            lblAppNoHeader.Text = vm.AppNo
            lblHostHeader.Text = vm.HostUserName
            lblDepartmentHeader.Text = vm.DivisionName
            lblBuildingHeader.Text = vm.BuildingName
            lblFloorHeader.Text = vm.FloorName
            lblRoomHeader.Text = vm.RoomName
            pnlHeader.Visible = True
        End If
    End Sub

    'Public Sub SetHeaderBack(securl As SecureUrl)

    '    Dim RequestNo, pageRedirect, AdnocGroupID, FunctionId, DivisionID, HostID, VisitStatusID, VisitNo, FromDate, ToDate, FromTime, ToTime, BookID, NameAr, NameEn, MobileNo, DocumentNo, Company, Email As String

    '    If Not String.IsNullOrEmpty(securl("RequestNo")) Then
    '        RequestNo = securl("RequestNo")
    '    End If

    '    If Not String.IsNullOrEmpty(securl("AdnocGroupID")) Then
    '        AdnocGroupID = securl("AdnocGroupID")
    '    End If

    '    If Not String.IsNullOrEmpty(securl("FunctionID")) Then
    '        FunctionId = securl("FunctionID")
    '    End If

    '    If Not String.IsNullOrEmpty(securl("DivisionID")) Then
    '        DivisionID = securl("DivisionID")
    '    End If

    '    If Not String.IsNullOrEmpty(securl("HostID")) Then
    '        HostID = securl("HostID")
    '    End If

    '    If Not String.IsNullOrEmpty(securl("VisitStatusID")) Then
    '        VisitStatusID = securl("VisitStatusID")
    '    End If

    '    If Not String.IsNullOrEmpty(securl("VisitNo")) Then
    '        VisitNo = securl("VisitNo")
    '    End If

    '    If Not String.IsNullOrEmpty(securl("VisitNo")) Then
    '        VisitNo = securl("VisitNo")
    '    End If

    '    If Not String.IsNullOrEmpty(securl("FromDate")) Then
    '        FromDate = securl("FromDate")
    '    End If

    '    If Not String.IsNullOrEmpty(securl("ToDate")) Then
    '        ToDate = securl("ToDate")
    '    End If

    '    If Not String.IsNullOrEmpty(securl("FromTime")) Then
    '        FromTime = securl("FromTime")
    '    End If

    '    If Not String.IsNullOrEmpty(securl("ToTime")) Then
    '        ToTime = securl("ToTime")
    '    End If

    '    If Not String.IsNullOrEmpty(securl("BookID")) Then
    '        BookID = securl("BookID")
    '    End If

    '    If Not String.IsNullOrEmpty(securl("NameAr")) Then
    '        NameAr = securl("NameAr")
    '    End If

    '    If Not String.IsNullOrEmpty(securl("NameEn")) Then
    '        NameEn = securl("NameEn")
    '    End If

    '    If Not String.IsNullOrEmpty(securl("MobileNo")) Then
    '        MobileNo = securl("MobileNo")
    '    End If

    '    If Not String.IsNullOrEmpty(securl("DocumentNo")) Then
    '        DocumentNo = securl("DocumentNo")
    '    End If

    '    If Not String.IsNullOrEmpty(securl("Company")) Then
    '        Company = securl("Company")
    '    End If

    '    If Not String.IsNullOrEmpty(securl("Email")) Then
    '        Email = securl("Email")
    '    End If

    '    If securl("Redirect") = "PreviousVisitDetails" Then
    '        pageRedirect = "../Visits/PreviousVisitDetails.aspx?BookID=" & BookID & "& NameAr=" & NameAr & "&NameEn=" & NameEn & "&MobileNo=" & MobileNo & "&DocumentNo=" & DocumentNo & "&Company=" & Company & "&Email=" & Email

    '    ElseIf securl("Redirect") = "VisitTransaction" Then
    '        pageRedirect = "../Visits/VisitTransaction.aspx?AdnocGroupID=" & AdnocGroupID & "&FunctionID=" & FunctionId & "&DivisionID=" & DivisionID & "&HostID=" & HostID & "&VisitStatusID=" & VisitStatusID & "&RequestNo=" & RequestNo & "&VisitNo=" & VisitNo & "&FromDate=" & FromDate & "&ToDate=" & ToDate & "&FromTime=" & FromTime & "&ToTime=" & ToTime

    '    ElseIf securl("Redirect") = "VisitFollowup" Then
    '        pageRedirect = "../Visits/HostSearch.aspx?FunctionID=" & FunctionId & "&DivisionID=" & DivisionID & "&HostID=" & HostID & "&VisitStatusID=" & VisitStatusID & "&RequestNo=" & RequestNo & "&VisitNo=" & VisitNo & "&FromDate=" & FromDate & "&ToDate=" & ToDate & "&FromTime=" & FromTime & "&ToTime=" & ToTime

    '    ElseIf securl("Redirect") = "VipVisitsFollowup" Then
    '        pageRedirect = "../Vip/VisitsFollowup.aspx?HostID=" & HostID & "&VisitStatusID=" & VisitStatusID & "&RequestNo=" & RequestNo & "&FromDate=" & FromDate & "&ToDate=" & ToDate & "&FromTime=" & FromTime & "&ToTime=" & ToTime
    '    End If

    '    If Not String.IsNullOrEmpty(pageRedirect) Then
    '        btnBack.NavigateUrl = New SecureUrl(pageRedirect).ToString
    '    End If
    'End Sub

    Public Sub SetHeaderBack(securl As SecureUrl)

        Dim RequestNo, pageRedirect, AdnocGroupID, FunctionId, DivisionID, HostID, VisitStatusID, VisitNo, FromDate, ToDate, FromTime, ToTime, BookID, NameAr, NameEn, MobileNo, DocumentNo, Company, Email As String

        ' Fix: HtmlEncode all values read from URL params
        If Not String.IsNullOrEmpty(securl("RequestNo")) Then RequestNo = Server.HtmlEncode(securl("RequestNo"))
        If Not String.IsNullOrEmpty(securl("AdnocGroupID")) Then AdnocGroupID = Server.HtmlEncode(securl("AdnocGroupID"))
        If Not String.IsNullOrEmpty(securl("FunctionID")) Then FunctionId = Server.HtmlEncode(securl("FunctionID"))
        If Not String.IsNullOrEmpty(securl("DivisionID")) Then DivisionID = Server.HtmlEncode(securl("DivisionID"))
        If Not String.IsNullOrEmpty(securl("HostID")) Then HostID = Server.HtmlEncode(securl("HostID"))
        If Not String.IsNullOrEmpty(securl("VisitStatusID")) Then VisitStatusID = Server.HtmlEncode(securl("VisitStatusID"))
        If Not String.IsNullOrEmpty(securl("VisitNo")) Then VisitNo = Server.HtmlEncode(securl("VisitNo"))
        If Not String.IsNullOrEmpty(securl("FromDate")) Then FromDate = Server.HtmlEncode(securl("FromDate"))
        If Not String.IsNullOrEmpty(securl("ToDate")) Then ToDate = Server.HtmlEncode(securl("ToDate"))
        If Not String.IsNullOrEmpty(securl("FromTime")) Then FromTime = Server.HtmlEncode(securl("FromTime"))
        If Not String.IsNullOrEmpty(securl("ToTime")) Then ToTime = Server.HtmlEncode(securl("ToTime"))
        If Not String.IsNullOrEmpty(securl("BookID")) Then BookID = Server.HtmlEncode(securl("BookID"))
        If Not String.IsNullOrEmpty(securl("NameAr")) Then NameAr = Server.HtmlEncode(securl("NameAr"))
        If Not String.IsNullOrEmpty(securl("NameEn")) Then NameEn = Server.HtmlEncode(securl("NameEn"))
        If Not String.IsNullOrEmpty(securl("MobileNo")) Then MobileNo = Server.HtmlEncode(securl("MobileNo"))
        If Not String.IsNullOrEmpty(securl("DocumentNo")) Then DocumentNo = Server.HtmlEncode(securl("DocumentNo"))
        If Not String.IsNullOrEmpty(securl("Company")) Then Company = Server.HtmlEncode(securl("Company"))
        If Not String.IsNullOrEmpty(securl("Email")) Then Email = Server.HtmlEncode(securl("Email"))

        ' Fix: SafeEncode (UrlEncode) all params when building redirect URLs
        ' Note: local SafeEncode helper defined below since this is a different class
        If securl("Redirect") = "PreviousVisitDetails" Then
            pageRedirect = "../Visits/PreviousVisitDetails.aspx?BookID=" & SafeEncode(BookID) &
                       "&NameAr=" & SafeEncode(NameAr) &
                       "&NameEn=" & SafeEncode(NameEn) &
                       "&MobileNo=" & SafeEncode(MobileNo) &
                       "&DocumentNo=" & SafeEncode(DocumentNo) &
                       "&Company=" & SafeEncode(Company) &
                       "&Email=" & SafeEncode(Email)

        ElseIf securl("Redirect") = "VisitTransaction" Then
            pageRedirect = "../Visits/VisitTransaction.aspx?AdnocGroupID=" & SafeEncode(AdnocGroupID) &
                       "&FunctionID=" & SafeEncode(FunctionId) &
                       "&DivisionID=" & SafeEncode(DivisionID) &
                       "&HostID=" & SafeEncode(HostID) &
                       "&VisitStatusID=" & SafeEncode(VisitStatusID) &
                       "&RequestNo=" & SafeEncode(RequestNo) &
                       "&VisitNo=" & SafeEncode(VisitNo) &
                       "&FromDate=" & SafeEncode(FromDate) &
                       "&ToDate=" & SafeEncode(ToDate) &
                       "&FromTime=" & SafeEncode(FromTime) &
                       "&ToTime=" & SafeEncode(ToTime)

        ElseIf securl("Redirect") = "VisitFollowup" Then
            pageRedirect = "../Visits/HostSearch.aspx?FunctionID=" & SafeEncode(FunctionId) &
                       "&DivisionID=" & SafeEncode(DivisionID) &
                       "&HostID=" & SafeEncode(HostID) &
                       "&VisitStatusID=" & SafeEncode(VisitStatusID) &
                       "&RequestNo=" & SafeEncode(RequestNo) &
                       "&VisitNo=" & SafeEncode(VisitNo) &
                       "&FromDate=" & SafeEncode(FromDate) &
                       "&ToDate=" & SafeEncode(ToDate) &
                       "&FromTime=" & SafeEncode(FromTime) &
                       "&ToTime=" & SafeEncode(ToTime)

        ElseIf securl("Redirect") = "VipVisitsFollowup" Then
            pageRedirect = "../Vip/VisitsFollowup.aspx?HostID=" & SafeEncode(HostID) &
                       "&VisitStatusID=" & SafeEncode(VisitStatusID) &
                       "&RequestNo=" & SafeEncode(RequestNo) &
                       "&FromDate=" & SafeEncode(FromDate) &
                       "&ToDate=" & SafeEncode(ToDate) &
                       "&FromTime=" & SafeEncode(FromTime) &
                       "&ToTime=" & SafeEncode(ToTime)
        End If

        If Not String.IsNullOrEmpty(pageRedirect) Then
            btnBack.NavigateUrl = New SecureUrl(pageRedirect).ToString
        End If
    End Sub

    ' Helper: null-safe URL encode — accepts Object to handle Nothing, Date, Integer etc.
    Private Function SafeEncode(value As Object) As String
        Return Server.UrlEncode(CStr(If(value, "")))
    End Function

    Public Sub GetAppDetails()
        Dim obj As New VisitService.VisitServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As VisitService.MessageResultOfVisitorsMaster = obj.GetVisitByAppNo(Lang, AppNo)
        Dim vm As VisitService.VisitorsMaster = MessageResult.Entity

        hfHostID.Value = vm.HostUserID
        txtHost.Text = vm.HostUserName
        ddlVisitReason.SelectedValue = vm.ReasonID
        'ddlVisitMulti.SelectedValue = vm.isSingleDayVisit
        txtVisitTime.Text = vm.Appt_ArrivalDateTime
        txtLeaveTime.Text = vm.Appt_DepartureDateTime
        dtpVisitDate.DbSelectedDate = vm.Schedule_FromDate
        rdpEndVisitDate.DbSelectedDate = vm.Schedule_To_Date
        txtVisitNotes.Text = vm.Notes
        txtExtension.Text = vm.Extension
        txtPhoneNumber.Text = vm.PhoneNumber
        txtMeetingLocation.Text = vm.RoomName

        LoadCompanyGroup()
        If vm.CompanyGroupID > 0 Then
            ddlGroup.SelectedValue = vm.CompanyGroupID
            ddlGroup.Enabled = False
        End If

        LoadSections()
        If vm.SectionID > 0 Then
            ddlSection.SelectedValue = vm.SectionID
        End If

        LoadDivisions()
        If vm.DivisionID > 0 Then
            ddlDivisions.SelectedValue = vm.DivisionID
        End If

        LoadBuildings()
        If vm.BuildingID > 0 Then
            ddlBuildings.SelectedValue = vm.BuildingID
        End If

        LoadBuildingDetails()

        LoadFloors()
        If vm.FloorID > 0 Then
            ddlFloor.SelectedValue = vm.FloorID
        End If

        LoadMeetingLocation()
        If SessionVariables.LoginUser.IsRbsIntegration = 0 Then

            If vm.RoomID > 0 Then
                ddlRooms.SelectedValue = vm.RoomID
            Else
                ddlRooms.SelectedValue = 0
                pnlRooms.Style.Add("display", "block")
                rfMeetingLocation.Enabled = True
            End If
        Else
            If vm.RoomID > 0 Then
                ddlRooms.SelectedValue = vm.RoomID
            End If

            ddlRooms.Enabled = False
            pnlRbsRooms.Visible = True
        End If

        'If vm.isSingleDayVisit = 0 Then
        '    rdpEndVisitDate.Enabled = True
        'Else
        '    rdpEndVisitDate.Enabled = False
        'End If

        If SessionVariables.LoginUser.UserType = 2 Then
            SetReceptionistControls(True)

        ElseIf SessionVariables.LoginUser.UserType = 6 Then
            SetSecretaryControls(True)
        End If
    End Sub

    Private Sub btnRbs_Click(sender As Object, e As EventArgs) Handles btnRbs.Click
        LoadRbsAvailableRooms()
        ddlRooms.Enabled = True
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        gvBookBind()
        'ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "OpenVisitSearch();", True)
        ModalPopupExtender1.Show()
    End Sub
    Public Sub gvBookBind()
        Dim obj As New VisitorService.VisitorServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageReult As VisitorService.MessageResultOfVisitorsBook = obj.VisitorBookSearch(txtNameAr.Text, 0, -1, SessionVariables.LoginUser.ID)

        gvBook.DataSource = MessageReult.Data
        gvBook.DataBind()
    End Sub

    Protected Sub gvBook_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvBook.PageIndexChanging
        gvBook.PageIndex = e.NewPageIndex
        gvBookBind()
        ModalPopupExtender1.Show()
    End Sub


    Protected Sub gvBook_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvBook.RowDataBound

        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim img As Image = CType(e.Row.FindControl("imgVisitor"), Image)
            Try
                Dim arr() As Byte = CType(DataBinder.Eval(e.Row.DataItem, "Photo"), Byte())

                If arr IsNot Nothing Then
                    Dim url As String = "data:image/jpeg;base64," + Convert.ToBase64String(arr)
                    img.ImageUrl = url
                Else
                    img.ImageUrl = "../assets/img/profileImg.jpg"
                End If
            Catch ex As Exception
                img.ImageUrl = "../assets/img/profileImg.jpg"
            End Try

        End If
    End Sub
    Protected Sub gvBook_RowCommand(sender As Object, e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvBook.RowCommand
        Try

            If e.CommandName = "SelectVisitor" Then
                GetVisitorByBookID(e.CommandArgument)
                ModalPopupExtender1.Hide()
                txtNameAr.Text = ""
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
    Public Sub GetVisitorByBookID(BookID As Long)
        Dim obj As New VisitorService.VisitorServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageReult As VisitorService.MessageResultOfVisitorsBook = obj.GetVisitorBookByID(BookID)
        Dim dt As DataTable = MessageReult.Data
        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            txtEmail.Text = dt.Rows(0)("Sys_Email").ToString
            txtMobileNumber.Text = dt.Rows(0)("Sys_MobileNo").ToString
            txtFullName.Text = dt.Rows(0)("NameEN").ToString
            txtSupplier.Text = dt.Rows(0)("SponsorName").ToString
            txtIDNo.Text = dt.Rows(0)("IDN").ToString
            txtDocExpiryDate.DbSelectedDate = dt.Rows(0)("ExpiryDate").ToString
            hfBookID.Value = dt.Rows(0)("BookID").ToString

            If String.IsNullOrEmpty(dt.Rows(0)("Sys_NATIONALITY").ToString) Then
                ddlNatinality.SelectedValue = -1
            Else
                ddlNatinality.SelectedValue = dt.Rows(0)("Sys_NATIONALITY").ToString
            End If

            If String.IsNullOrEmpty(dt.Rows(0)("DocumentType").ToString) Then
                ddlEvidenceType.SelectedValue = -1
            Else
                ddlEvidenceType.SelectedValue = dt.Rows(0)("DocumentType").ToString
            End If

            If txtDocExpiryDate.MinDate > dt.Rows(0)("ExpiryDate").ToString Then
                txtDocExpiryDate.MinDate = dt.Rows(0)("ExpiryDate").ToString
            End If

            If VisitType = 3 Then
                If dt.Rows(0)("IsContractor").ToString = 1 Then
                    If dt.Rows(0)("Sys_CompanyId").ToString > 0 Then
                        ddlCompany.SelectedValue = dt.Rows(0)("Sys_CompanyId").ToString
                    Else
                        ddlCompany.SelectedValue = -1
                    End If
                    pnlCompanyList.Enabled = True
                    pnlCompanyList.Visible = True

                    pnlCompany.Enabled = False
                    pnlCompany.Visible = False
                Else
                    pnlCompanyList.Enabled = False
                    pnlCompanyList.Visible = False

                    pnlCompany.Enabled = True
                    pnlCompany.Visible = True
                End If
            Else
                pnlCompanyList.Enabled = False
                pnlCompanyList.Visible = False

                pnlCompany.Enabled = True
                pnlCompany.Visible = True
            End If

            Try
                imgVisitor.ImageUrl = "data:image/jpeg;base64," + Convert.ToBase64String(dt.Rows(0)("Photo"))
                hfPhoto.Value = Convert.ToBase64String(dt.Rows(0)("Photo"))
            Catch ex As Exception
                imgVisitor.ImageUrl = "../assets/img/profileImg.jpg"
                hfPhoto.Value = ""
            End Try
            'ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), " SetDropDownListLabels();", True)
        End If
    End Sub

    Private Sub btnSaveBulk_Click(sender As Object, e As EventArgs) Handles btnSaveBulk.Click
        If FileVisitorBulk.HasFile Then
            Try

                Dim CompanyNameValidation As New Regex("^[a-zA-Z0-9]*[^!@%~?:#$%^&*()0']{3,}$")
                Dim EmailValidation As New Regex("^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$")

                'Dim FilePath As String = ConfigurationManager.AppSettings.Get("VisitorsFile")
                'If Not IO.Directory.Exists(FilePath) Then
                '    IO.Directory.CreateDirectory(FilePath)
                'End If



                ' Dim FileName As String = DateTime.Now.Ticks.ToString() & IO.Path.GetExtension(FileVisitorBulk.FileName)
                ' FileVisitorBulk.SaveAs(FilePath & FileName)
                If Visitors Is Nothing Then
                    Visitors = New DataTable("Visitors")
                    Visitors.Columns.Add("AppNo", GetType(String))
                    Visitors.Columns.Add("Email", GetType(String))
                    Visitors.Columns.Add("MobileNo", GetType(String))
                    Visitors.Columns.Add("VisitorName", GetType(String))
                    Visitors.Columns.Add("CompanyName", GetType(String))
                    Visitors.Columns.Add("NatID", GetType(Integer))
                    Visitors.Columns.Add("DocumentType", GetType(Integer))
                    Visitors.Columns.Add("DocumentNo", GetType(String))
                    Visitors.Columns.Add("DocumentExpiryDate", GetType(String))
                    Visitors.Columns.Add("CompanyID", GetType(Integer))
                    Visitors.Columns.Add("Image", GetType(Byte()))
                    Visitors.Columns.Add("GatePassNo", GetType(String))
                    Visitors.Columns.Add("VisitorID", GetType(Long))
                    Visitors.Columns.Add("IsBlackList", GetType(Integer))
                    Visitors.Columns.Add("UpdateUserID", GetType(String))
                    Visitors.Columns.Add("UpdateFullName", GetType(String))
                    Visitors.Columns.Add("Nationality", GetType(String))
                End If


                Using wb As New XLWorkbook(FileVisitorBulk.PostedFile.InputStream)

                    Dim Email, MobileNo, VisitorName, CompanyName, DocumentNo, Nationality, DocumentType As String
                    Dim DocumentID As Integer = 0

                    Dim DocumentExpiryDate As DateTime = Nothing

                    Dim nonEmptyDataRows As IXLRows = wb.Worksheet(1).RowsUsed

                    Dim RowCount As Integer = nonEmptyDataRows.Count

                    If RowCount <= 1 Then
                        'ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), " HideModalBackground();", True)
                        Messages.ShowMessage(IIf(Lang = 0, Messages.VisitorsSheetEmptyEn, Messages.VisitorsSheetEmptyAr), Messages.info, Page)
                        Exit Sub

                    ElseIf RowCount = 2 Then

                        Email = wb.Worksheet(1).Row(2).Cell("B").Value
                        MobileNo = wb.Worksheet(1).Row(2).Cell("D").Value
                        VisitorName = wb.Worksheet(1).Row(2).Cell("A").Value
                        CompanyName = wb.Worksheet(1).Row(2).Cell("C").Value.ToString.Trim
                        Nationality = wb.Worksheet(1).Row(2).Cell("E").Value
                        DocumentType = wb.Worksheet(1).Row(2).Cell("F").Value
                        DocumentNo = wb.Worksheet(1).Row(2).Cell("G").Value

                        Try
                            If String.IsNullOrEmpty(wb.Worksheet(1).Row(2).Cell("H").Value) Then
                                DocumentExpiryDate = Nothing
                            Else
                                DocumentExpiryDate = DateTime.ParseExact(wb.Worksheet(1).Row(2).Cell("H").Value, "dd/MM/yyyy", New System.Globalization.CultureInfo(SessionVariables.CultureInfo.Value))
                            End If

                        Catch ex As Exception
                            DocumentExpiryDate = DateTime.ParseExact(wb.Worksheet(1).Row(2).Cell("H").Value, "MM/dd/yyyy", New System.Globalization.CultureInfo(SessionVariables.CultureInfo.Value))
                        End Try


                        If String.IsNullOrEmpty(Email) Then
                            'ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), " HideModalBackground();", True)
                            Messages.ShowMessage(IIf(Lang = 0, Messages.EmailReuiredEn, Messages.EmailReuiredAr), Messages.info, Page)
                            Exit Sub
                        Else
                            If Visitors IsNot Nothing AndAlso Visitors.Rows.Count > 0 Then
                                Dim foundAuthors As DataRow() = Visitors.Select("Email = '" + Email + "'")
                                If foundAuthors.Length > 0 Then
                                    Messages.ShowMessage(IIf(Lang = 0, Messages.EmailExistEn, Messages.EmailExistAr), Messages.info, Page)
                                    Exit Sub
                                End If
                            End If
                        End If

                        If EmailValidation.IsMatch(Email) = False Then
                            'ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), " HideModalBackground();", True)
                            Messages.ShowMessage(IIf(Lang = 0, Messages.EmailWrongFormatEn, Messages.EmailWrongFormatAr), Messages.info, Page)
                            Exit Sub

                        End If
                        If String.IsNullOrEmpty(VisitorName) Then
                            'ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), " HideModalBackground();", True)
                            Messages.ShowMessage(IIf(Lang = 0, Messages.VisitorNameReuiredEn, Messages.VisitorNameReuiredAr), Messages.info, Page)
                            Exit Sub
                        End If

                        If String.IsNullOrEmpty(CompanyName) Then
                            ' ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), " HideModalBackground();", True)
                            Messages.ShowMessage(IIf(Lang = 0, Messages.CompanyNameReuiredEn, Messages.CompanyNameReuiredAr), Messages.info, Page)
                            Exit Sub
                        End If

                        If CompanyName.Length < 3 Then
                            'ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), " HideModalBackground();", True)
                            Messages.ShowMessage(IIf(Lang = 0, Messages.CompanyNameLengthEn, Messages.CompanyNameLengthAr), Messages.info, Page)
                            Exit Sub
                        End If

                        If CompanyNameValidation.IsMatch(CompanyName) = False Then
                            Messages.ShowMessage(IIf(Lang = 0, Messages.CompanyNameSpecialCharEn, Messages.CompanyNameSpecialCharAr), Messages.info, Page)
                            Exit Sub
                        End If

                        If SessionVariables.LoginUser.UserType = 2 Then

                            If String.IsNullOrEmpty(MobileNo) Then
                                ' ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), " HideModalBackground();", True)
                                Messages.ShowMessage(IIf(Lang = 0, Messages.MobileNoReuiredEn, Messages.MobileNoReuiredAr), Messages.info, Page)
                                Exit Sub
                            End If

                            If String.IsNullOrEmpty(Nationality) Then
                                ' ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), " HideModalBackground();", True)
                                Messages.ShowMessage(IIf(Lang = 0, Messages.NationalityReuiredEn, Messages.NationalityReuiredAr), Messages.info, Page)
                                Exit Sub
                            End If

                            If String.IsNullOrEmpty(DocumentType) Then
                                ' ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), " HideModalBackground();", True)
                                Messages.ShowMessage(IIf(Lang = 0, Messages.DocumentTypeReuiredEn, Messages.DocumentTypeReuiredAr), Messages.info, Page)
                                Exit Sub
                            Else
                                If DocumentType = "Emirates ID" Then
                                    DocumentID = 1

                                ElseIf DocumentType = "Passport" Then
                                    DocumentID = 2

                                ElseIf DocumentType = "Other" Then
                                    DocumentID = 3

                                End If
                            End If

                            If String.IsNullOrEmpty(DocumentNo) Then
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "Then HideModalBackground();", True)
                                Messages.ShowMessage(IIf(Lang = 0, Messages.DocNoRequiredEn, Messages.DocNoRequiredAr), Messages.info, Page)
                                Exit Sub
                            Else
                                If Visitors IsNot Nothing AndAlso Visitors.Rows.Count > 0 Then
                                    Dim foundAuthors As DataRow() = Visitors.Select("DocumentNo = '" + DocumentNo + "'")
                                    If foundAuthors.Length > 0 Then
                                        Messages.ShowMessage(IIf(Lang = 0, Messages.DocNoRequiredEn, Messages.DocNoRequiredAr), Messages.info, Page)
                                        Exit Sub
                                    End If
                                End If
                            End If

                            If IsDBNull(DocumentExpiryDate) = True Then
                                'ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), " HideModalBackground();", True)
                                Messages.ShowMessage(IIf(Lang = 0, Messages.DocExpiryDateRequiredEn, Messages.DocExpiryDateRequiredAr), Messages.info, Page)
                                Exit Sub

                            Else
                                'Dim DateNow As DateTime
                                'Try
                                '    DateNow = DateTime.ParseExact(DateTime.Now.ToString("dd/MM/yyyy"), "dd/MM/yyyy", New System.Globalization.CultureInfo(SessionVariables.CultureInfo.Value))

                                'Catch ex As Exception
                                '    DateNow = DateTime.ParseExact(DateTime.Now.ToString("dd/MM/yyyy"), "MM/dd/yyyy", New System.Globalization.CultureInfo(SessionVariables.CultureInfo.Value))
                                'End Try
                                If Convert.ToDateTime(DocumentExpiryDate) < DateTime.Now Then
                                    ' ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), " HideModalBackground();", True)
                                    Messages.ShowMessage(IIf(Lang = 0, Messages.VisitorDocExpiredEn, Messages.VisitorDocExpiredAr), Messages.info, Page)
                                    Exit Sub
                                End If
                            End If

                            Visitors.Rows.Add(AppNo, Email, MobileNo, VisitorName, CompanyName, 0, DocumentID, DocumentNo, DocumentExpiryDate, 0, DBNull.Value, Nothing, 0, 0, SessionVariables.LoginUser.UsrID, SessionVariables.LoginUser.fullName, Nationality)

                        Else
                            Visitors.Rows.Add(AppNo, Email, Nothing, VisitorName, CompanyName, 0, 0, Nothing, Nothing, 0, DBNull.Value, Nothing, 0, 0, SessionVariables.LoginUser.UsrID, SessionVariables.LoginUser.fullName, Nothing)

                        End If

                    Else
                        For Each dataRow As IXLRow In nonEmptyDataRows
                            If dataRow.RowNumber() > 1 Then
                                Email = dataRow.Cell("B").Value
                                MobileNo = dataRow.Cell("D").Value
                                VisitorName = dataRow.Cell("A").Value
                                CompanyName = dataRow.Cell("C").Value.ToString.Trim
                                Nationality = dataRow.Cell("E").Value
                                DocumentType = dataRow.Cell("F").Value
                                DocumentNo = dataRow.Cell("G").Value
                                Try
                                    If String.IsNullOrEmpty(dataRow.Cell("H").Value) Then
                                        DocumentExpiryDate = Nothing
                                    Else
                                        DocumentExpiryDate = DateTime.ParseExact(dataRow.Cell("H").Value, "dd/MM/yyyy", New System.Globalization.CultureInfo(SessionVariables.CultureInfo.Value))
                                    End If

                                Catch ex As Exception
                                    DocumentExpiryDate = DateTime.ParseExact(dataRow.Cell("H").Value, "MM/dd/yyyy", New System.Globalization.CultureInfo(SessionVariables.CultureInfo.Value))
                                End Try

                                If String.IsNullOrEmpty(Email) Then
                                    Continue For
                                Else
                                    If Visitors IsNot Nothing AndAlso Visitors.Rows.Count > 0 Then
                                        Dim foundAuthors As DataRow() = Visitors.Select("Email = '" + Email + "'")
                                        If foundAuthors.Length > 0 Then
                                            Continue For
                                        End If
                                    End If
                                End If

                                If EmailValidation.IsMatch(Email) = False Then
                                    Continue For
                                End If

                                If String.IsNullOrEmpty(VisitorName) Then
                                    Continue For
                                End If

                                If String.IsNullOrEmpty(CompanyName) Then
                                    Continue For
                                End If

                                If CompanyName.Length < 3 Then
                                    Continue For
                                End If

                                If CompanyNameValidation.IsMatch(CompanyName) = False Then
                                    Continue For
                                End If

                                If SessionVariables.LoginUser.UserType = 2 Then

                                    If String.IsNullOrEmpty(MobileNo) Then
                                        Continue For
                                    End If

                                    If String.IsNullOrEmpty(Nationality) Then
                                        Continue For
                                    End If

                                    If String.IsNullOrEmpty(DocumentType) Then
                                        Continue For
                                    Else

                                        If DocumentType = "Emirates ID" Then
                                            DocumentID = 1

                                        ElseIf DocumentType = "Passport" Then
                                            DocumentID = 2

                                        ElseIf DocumentType = "Other" Then
                                            DocumentID = 3

                                        End If
                                    End If

                                    If String.IsNullOrEmpty(DocumentNo) Then
                                        Continue For
                                    Else
                                        If Visitors IsNot Nothing AndAlso Visitors.Rows.Count > 0 Then
                                            Dim foundAuthors As DataRow() = Visitors.Select("DocumentNo = '" + DocumentNo + "'")
                                            If foundAuthors.Length > 0 Then
                                                Continue For
                                            End If
                                        End If
                                    End If

                                    If IsDBNull(DocumentExpiryDate) = True Then
                                        Continue For

                                    Else
                                        'Dim DateNow As DateTime
                                        'Try
                                        '    DateNow = DateTime.ParseExact(DateTime.Now.ToString("dd/MM/yyyy"), "dd/MM/yyyy", New System.Globalization.CultureInfo(SessionVariables.CultureInfo.Value))

                                        'Catch ex As Exception
                                        '    DateNow = DateTime.ParseExact(DateTime.Now.ToString("dd/MM/yyyy"), "MM/dd/yyyy", New System.Globalization.CultureInfo(SessionVariables.CultureInfo.Value))
                                        'End Try
                                        If Convert.ToDateTime(DocumentExpiryDate) < DateTime.Now Then
                                            Continue For
                                        End If
                                    End If

                                    Visitors.Rows.Add(AppNo, Email, MobileNo, VisitorName, CompanyName, 0, DocumentID, DocumentNo, DocumentExpiryDate, 0, DBNull.Value, Nothing, 0, 0, SessionVariables.LoginUser.UsrID, SessionVariables.LoginUser.fullName, Nationality)

                                Else
                                    Visitors.Rows.Add(AppNo, Email, Nothing, VisitorName, CompanyName, 0, 0, Nothing, Nothing, 0, DBNull.Value, Nothing, 0, 0, SessionVariables.LoginUser.UsrID, SessionVariables.LoginUser.fullName, Nothing)

                                End If

                            End If
                        Next
                    End If


                    If Visitors.Rows.Count > 0 Then
                        If Not String.IsNullOrEmpty(AppNo) Then
                            Dim obj As New VisitorService.VisitorServiceSoapClient()

                            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                            Dim MessageReult As VisitorService.MessageResultOfVisitorsDetails = obj.Visitors_BulkInsert(Visitors, AppNo)


                            If MessageReult.ErrorCode = 0 Then
                                Messages.ShowMessage(IIf(Lang = 0, Messages.SavingSuccessEn, Messages.SavingSuccessAr), Messages.success, Page)

                            ElseIf MessageReult.ErrorCode = -2 Then
                                Messages.ShowMessage(IIf(Lang = 0, Messages.VisitorsSameDocNoEn, Messages.VisitorsSameDocNoAr), Messages.info, Page)

                            ElseIf MessageReult.ErrorCode = -3 Then
                                Messages.ShowMessage(IIf(Lang = 0, Messages.EmailExistEn, Messages.EmailExistAr), Messages.info, Page)

                            ElseIf MessageReult.ErrorCode = -4 Then
                                Messages.ShowMessage(IIf(Lang = 0, Messages.WatchListExistEn, Messages.WatchListExistAr), Messages.info, Page)

                            ElseIf MessageReult.ErrorCode = -5 Then
                                Messages.ShowMessage("Can not complete this action, Please review the administrator", Messages.info, Page)

                            ElseIf MessageReult.ErrorCode = -6 Then
                                Messages.ShowMessage("Please, Insert Access Card No.", Messages.info, Page)

                            ElseIf MessageReult.ErrorCode = -7 Then
                                Messages.ShowMessage("Access Card No already in use, please use different one.", Messages.info, Page)

                            ElseIf MessageReult.ErrorCode = -8 Then
                                Messages.ShowMessage(IIf(Lang = 0, Messages.CantAddVisitorFromSameGroupEn, Messages.CantAddVisitorFromSameGroupAr), Messages.info, Page)

                            ElseIf MessageReult.ErrorCode = -100 Then
                                Messages.ShowMessage(IIf(Lang = 0, Messages.MaxVisitorsEn, Messages.MaxVisitorsAr), Messages.info, Page)

                            ElseIf MessageReult.ErrorCode = -102 Then
                                Messages.ShowMessage(IIf(Lang = 0, Messages.MaxVisitorsPerRequestEn, Messages.MaxVisitorsPerRequestAr), Messages.info, Page)

                            Else
                                Messages.ShowMessage(IIf(Lang = 0, Messages.SavingErrorEn, Messages.SavingErrorAr), Messages.err, Page)

                            End If
                        End If
                        gvVisitorsBind()
                        If Not String.IsNullOrEmpty(AppNo) Then
                            Visitors = Nothing
                        End If
                    End If

                End Using


                'IO.File.Delete(FilePath & FileName)
                'ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), " HideModalBackground();", True)
            Catch ex As Exception
                CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
                'ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), " HideModalBackground();", True)
                Messages.ShowMessage(IIf(Lang = 0, Messages.AppProcessErrorEn, Messages.AppProcessErrorAr), Messages.err, Page)
            End Try
        Else
            'ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), " HideModalBackground();", True)
            Messages.ShowMessage(IIf(Lang = 0, Messages.AttachmentReuiredEn, Messages.AttachmentReuiredAr), Messages.info, Page)
        End If
    End Sub
    Public Sub ClearHost()
        txtHost.Text = ""
        hfHostID.Value = ""
        txtExtension.Text = ""
        ddlSection.SelectedValue = -1
        ddlDivisions.SelectedValue = -1
        ddlBuildings.SelectedValue = -1
        ddlFloor.SelectedValue = -1
        txtMeetingLocation.Text = ""
        pnlRooms.Style.Add("display", "none")
        txtPhoneNumber.Text = ""
        hfUserPin.Value = ""
    End Sub

    Private Sub dlStatus_ItemCommand(source As Object, e As DataListCommandEventArgs) Handles dlStatus.ItemCommand
        If e.CommandName = "FinishStatus" Then
            Try
                VisitRequestStatus = e.CommandArgument
                'Dim MessageReult As VisitorService.MessageResultOfVisitorsDetails = New VisitorService.VisitorServiceSoapClient().Visit_CheckBlackList(AppNo)

                ' If MessageReult.ErrorCode = 0 Then
                FinishStatus()

                'ElseIf MessageReult.ErrorCode = 1 Then 'BlackList

                '    If SessionVariables.LoginUser.UserType = 2 Then
                '        ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "ShowBlackListConfirm('You have watch list visitors, continue?');", True)
                '    Else
                '        Messages.ShowMessage(IIf(Lang = 0, Messages.WatchListExistEn, Messages.WatchListExistAr), Messages.info, Page)
                '    End If

                'End If


            Catch ex As Exception
                CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            End Try
        End If
    End Sub
    Public Sub FinishStatus()
        Try
            Dim status As Integer = SaveVisit()
            If status = 0 Then
                If Visitors IsNot Nothing AndAlso Visitors.Rows.Count > 0 Then
                    Dim obj As New VisitorService.VisitorServiceSoapClient()

                    obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                    obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                    Dim MessageResultVisitor As VisitorService.MessageResultOfVisitorsDetails = obj.Visitors_BulkInsert(Visitors, AppNo)

                    If MessageResultVisitor.ErrorCode = 0 Then
                        Visitors = Nothing

                    ElseIf MessageResultVisitor.ErrorCode = -8 Then
                        Messages.ShowMessage(IIf(Lang = 0, Messages.CantAddVisitorFromSameGroupEn, Messages.CantAddVisitorFromSameGroupAr), Messages.info, Page)

                    Else
                        Messages.ShowMessage(IIf(Lang = 0, Messages.SavingErrorEn, Messages.SavingErrorAr), Messages.err, Me)
                        Exit Sub
                    End If
                End If

                Dim obj1 As New VisitService.VisitServiceSoapClient()

                obj1.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj1.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageReult As VisitService.MessageResultOfLkpVisitStatus = obj1.UpdateVisitStatus(AppNo, SessionVariables.LoginUser.UserType, SessionVariables.LoginUser.ID, SessionVariables.LoginUser.fullName, VisitRequestStatus, txtNotes.Text)
                If MessageReult.ErrorCode = 0 Then
                    Response.Redirect("../Visits/HostSearch.aspx", False)

                ElseIf MessageReult.ErrorCode = 1 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.VisitorsRequiredEn, Messages.VisitorsRequiredAr), Messages.info, Page)

                ElseIf MessageReult.ErrorCode = 2 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.WatchListExistEn, Messages.WatchListExistAr), Messages.info, Page)

                ElseIf MessageReult.ErrorCode = 4 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.HostRequiredEn, Messages.HostRequiredAr), Messages.info, Page)

                ElseIf MessageReult.ErrorCode = 5 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.BuildingRequiredEn, Messages.BuildingRequiredAr), Messages.info, Page)

                ElseIf MessageReult.ErrorCode = 6 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.FloorRequiredEn, Messages.FloorRequiredAr), Messages.info, Page)

                ElseIf MessageReult.ErrorCode = 7 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.DivisionRequiredEn, Messages.DivisionRequiredAr), Messages.info, Page)

                ElseIf MessageReult.ErrorCode = 8 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.SectionRequiredEn, Messages.SectionRequiredAr), Messages.info, Page)

                ElseIf MessageReult.ErrorCode = 9 Then

                    Dim VisitNo As Long = 0
                    Dim obj2 As New VisitorService.VisitorServiceSoapClient()

                    obj2.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                    obj2.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                    Dim AccessMessageReult As VisitorService.MessageResultOfVisitorsDetails = obj2.Visitors_GetForAccessControl(AppNo)
                    Dim dt As DataTable = AccessMessageReult.Data
                    If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                        VisitNo = dt.Rows(0)("Visit_No")
                    End If

                    Dim helper As New Helper()
                    helper.AccessControlIntegration(1, AppNo, 1, 0, 0)



                    If SessionVariables.LoginUser.UserType = 2 Then

                        If VisitNo > 0 Then
                            Response.Redirect(New SecureUrl("../Visits/Dashboard.aspx?VisitNo=" & VisitNo).ToString, False)
                        Else
                            Response.Redirect("../Visits/HostSearch.aspx", False)
                        End If
                    Else
                        Response.Redirect("../Visits/HostSearch.aspx", False)
                    End If

                ElseIf MessageReult.ErrorCode = 10 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.CantAddVisitorFromSameGroupEn, Messages.CantAddVisitorFromSameGroupAr), Messages.info, Page)

                ElseIf MessageReult.ErrorCode = 11 Then
                    If SessionVariables.LoginUser.UserType = 2 Then
                        Dim obj3 As New VisitService.VisitServiceSoapClient()

                        obj3.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                        obj3.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                        Dim MessageResult As VisitService.MessageResultOfVisitorsMaster = obj3.GetVisitByAppNo(Lang, AppNo)

                        Dim vm As VisitService.VisitorsMaster = MessageResult.Entity
                        If vm IsNot Nothing Then

                            If vm.VisitNo > 0 Then
                                Response.Redirect(New SecureUrl("../Visits/Dashboard.aspx?VisitNo=" & vm.VisitNo).ToString, False)
                            Else
                                Response.Redirect("../Visits/HostSearch.aspx", False)
                            End If
                        Else
                            Response.Redirect("../Visits/HostSearch.aspx", False)
                        End If
                    Else
                        Response.Redirect("../Visits/HostSearch.aspx", False)
                    End If

                ElseIf MessageReult.ErrorCode = -100 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.MaxVisitorsEn, Messages.MaxVisitorsAr), Messages.info, Page)

                ElseIf MessageReult.ErrorCode = -101 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.MaxVisitRequestEn, Messages.MaxVisitRequestAr), Messages.info, Page)

                Else
                    Messages.ShowMessage(IIf(Lang = 0, Messages.AppProcessErrorEn, Messages.AppProcessErrorAr), Messages.err, Page)
                End If

            ElseIf status = -1 Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.SavingErrorEn, Messages.SavingErrorAr), Messages.err, Me)

            ElseIf status = -2 Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.CurrentEndVisitDateEn, Messages.CurrentEndVisitDateAr), Messages.info, Me)

            ElseIf status = -3 Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.VisitEndTimeBiggerStartTimeEn, Messages.VisitEndTimeBiggerStartTimeAr), Messages.info, Me)
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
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

    'Private Sub btnHostAvailability_Click(sender As Object, e As EventArgs) Handles btnHostAvailability.Click
    '    If CheckAvailability = 1 AndAlso SessionVariables.LoginUser.UserType = 2 Then
    '        Dim dtAvailability As DataTable = New Helper().CheckHostAvailability(hfHostID.Value, dtpVisitDate.DbSelectedDate, rdpEndVisitDate.DbSelectedDate)
    '        If dtAvailability IsNot Nothing AndAlso dtAvailability.Rows.Count > 0 Then

    '            SetHostMsg(dtAvailability.Rows(0)("EmpStatus").ToString, dtAvailability.Rows(0)("RemarksAr").ToString, dtAvailability.Rows(0)("RemarksEn").ToString)
    '        Else
    '            SetHostMsg(-1, "", "")

    '        End If
    '    Else

    '        hfHostAvailableStatus.Value = 1
    '        lblMsg.Visible = False
    '    End If

    'End Sub
    Public Sub CheckHostAvailability()
        If CheckAvailability = 1 AndAlso (SessionVariables.LoginUser.UserType = 2 Or SessionVariables.LoginUser.UserType = 6) Then 'Rec, Seretary 
            Dim dtAvailability As DataTable = New Helper().CheckHostAvailability(hfHostID.Value, dtpVisitDate.DbSelectedDate, rdpEndVisitDate.DbSelectedDate)
            If dtAvailability IsNot Nothing AndAlso dtAvailability.Rows.Count > 0 Then

                SetHostMsg(dtAvailability.Rows(0)("EmpStatus").ToString, dtAvailability.Rows(0)("RemarksAr").ToString, dtAvailability.Rows(0)("RemarksEn").ToString)
            Else
                SetHostMsg(-1, "", "")

            End If
        Else

            hfHostAvailableStatus.Value = 1
            lblMsg.Visible = False
        End If
    End Sub
End Class
