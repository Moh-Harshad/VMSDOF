Imports System.Data
Imports SmartV.UTILITIES
Imports System.Reflection
Imports AjaxControlToolkit
Imports CipherSecurity

Partial Class Admin_AddBuildings
    Inherits BilingualPage
    Public Property Mode As String
        Set(value As String)
            ViewState("Mode") = value
        End Set
        Get
            Return ViewState("Mode")
        End Get
    End Property

    Public Property Lang As Integer
        Set(value As Integer)
            ViewState("Lang") = value
        End Set
        Get
            Return ViewState("Lang")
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

    Private Sub LoadDataDetails()

        If BuildingID > 0 Then

            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpBuildings = obj.GetBuildingById(BuildingID)
            If MessageResult.ds IsNot Nothing AndAlso MessageResult.ds.Tables.Count > 0 Then

                Dim dtBuilding As DataTable = MessageResult.ds.Tables(0)
                Dim dtNotification As DataTable = MessageResult.ds.Tables(1)

                If dtBuilding IsNot Nothing AndAlso dtBuilding.Rows.Count > 0 Then
                    txtNameEn.Text = dtBuilding.Rows(0)("DescEn").ToString
                    txtNameAr.Text = dtBuilding.Rows(0)("DescAr").ToString
                    txtMapUrl.Text = dtBuilding.Rows(0)("MapURL").ToString
                    txtLat.Text = dtBuilding.Rows(0)("Latitude").ToString
                    txtLong.Text = dtBuilding.Rows(0)("Longitude").ToString
                    txtAddress.Content = dtBuilding.Rows(0)("Address").ToString
                    txtAccessControlServiceURL.Text = dtBuilding.Rows(0)("AccessControlServiceURL").ToString
                    txtControlCenter.Text = dtBuilding.Rows(0)("ControlCenterEmail").ToString
                    txtMaxVisitors.Text = dtBuilding.Rows(0)("MaxVisitors").ToString
                    txtMaxVisitRequest.Text = dtBuilding.Rows(0)("MaxVisitRequestByHost").ToString
                    txtMaxVisitorByRequest.Text = dtBuilding.Rows(0)("MaxVisitorByVisitRequest").ToString
                    txtWifi.Text = dtBuilding.Rows(0)("WifiApiService").ToString
                    txtSecurityEmail.Text = dtBuilding.Rows(0)("SecurityEmail").ToString

                    If IsDBNull(dtBuilding.Rows(0)("DressCode")) Then 'FileID=1
                        hlDressCode.Visible = False
                        SessionVariables.DressCode = Nothing
                    Else
                        hlDressCode.NavigateUrl = New SecureUrl("../Handler/DressCode.ashx?BuildingID=" & BuildingID & "&FileID=1").ToString
                        hlDressCode.Visible = True
                        SessionVariables.DressCode = New KeyValue(Of String, Byte())("DressCode", dtBuilding.Rows(0)("DressCode"))
                    End If

                    If dtBuilding.Rows(0)("IsWifiIntegration") = 1 Then
                        chkWifi.Checked = True
                    Else
                        chkWifi.Checked = False
                    End If

                    If dtBuilding.Rows(0)("IsEvs") = 1 Then
                        chkIsEvs.Checked = True
                    Else
                        chkIsEvs.Checked = False
                    End If

                    If dtBuilding.Rows(0)("IsVs") = 1 Then
                        chkIsVs.Checked = True
                    Else
                        chkIsVs.Checked = False
                    End If

                    If dtBuilding.Rows(0)("IsVipParking") = 1 Then
                        chkVipParking.Checked = True
                        txtVipParkingEmail.Text = dtBuilding.Rows(0)("VipParkingEmail").ToString
                        txtVipParkingEmail.Attributes.Remove("disabled")
                    Else
                        chkVipParking.Checked = False
                        txtVipParkingEmail.Attributes.Add("disabled", "disabled")
                    End If

                    If dtBuilding.Rows(0)("IsCeoParking") = 1 Then
                        chkCeoParking.Checked = True
                        txtCeoParkingEmail.Text = dtBuilding.Rows(0)("CeoParkingEmail").ToString
                        txtCeoParkingEmail.Attributes.Remove("disabled")
                    Else
                        chkCeoParking.Checked = False
                        txtCeoParkingEmail.Attributes.Add("disabled", "disabled")
                    End If

                    If dtBuilding.Rows(0)("Status") = 1 Then
                        chkActive.Checked = True
                    Else
                        chkActive.Checked = False
                    End If

                    If dtBuilding.Rows(0)("IsVisitorCardUsed") = 1 Then
                        chkAccessCards.Checked = True
                    Else
                        chkAccessCards.Checked = False
                    End If

                    If dtBuilding.Rows(0)("IsCheckOutIntegration") = 1 Then
                        chkCheckOut.Checked = True
                    Else
                        chkCheckOut.Checked = False
                    End If

                    If dtBuilding.Rows(0)("IsVisitorCardPrint") = 1 Then
                        chkPrint.Checked = True
                    Else
                        chkPrint.Checked = False
                    End If

                    If dtBuilding.Rows(0)("IsNormalVisitPolicy") = 1 Then
                        chkNormalVisit.Checked = True
                    Else
                        chkNormalVisit.Checked = False
                    End If

                    If dtBuilding.Rows(0)("IsVipVisitPolicy") = 1 Then
                        chkVipVisit.Checked = True
                    Else
                        chkVipVisit.Checked = False
                    End If

                    If dtBuilding.Rows(0)("IsRbsIntegration") = 1 Then
                        chkRBS.Checked = True
                    Else
                        chkRBS.Checked = False
                    End If

                    If dtBuilding.Rows(0)("IsMoiIntegration") = 1 Then
                        chkMoi.Checked = True
                    Else
                        chkMoi.Checked = False
                    End If

                    If Not String.IsNullOrEmpty(dtBuilding.Rows(0)("CompanyGroupID").ToString) Then
                        ddlCompanyGroup.SelectedValue = dtBuilding.Rows(0)("CompanyGroupID").ToString
                    End If

                    If IsDBNull(dtBuilding.Rows(0)("HeaderImage")) Then 'FileID=2
                        HLHeaderImage.Visible = False
                        SessionVariables.HeaderImage = Nothing
                    Else
                        HLHeaderImage.Visible = True
                        HLHeaderImage.NavigateUrl = New SecureUrl("../Handler/DressCode.ashx?BuildingID=" & BuildingID & "&FileID=2").ToString
                        SessionVariables.HeaderImage = New KeyValue(Of String, Byte())("HeaderImage", dtBuilding.Rows(0)("HeaderImage"))

                    End If
                    If IsDBNull(dtBuilding.Rows(0)("FooterImage")) Then 'FileID=3
                        HLFooterImage.Visible = False
                        SessionVariables.FooterImage = Nothing
                    Else
                        HLFooterImage.Visible = True
                        HLFooterImage.NavigateUrl = New SecureUrl("../Handler/DressCode.ashx?BuildingID=" & BuildingID & "&FileID=3").ToString
                        SessionVariables.FooterImage = New KeyValue(Of String, Byte())("FooterImage", dtBuilding.Rows(0)("FooterImage"))
                    End If
                    If IsDBNull(dtBuilding.Rows(0)("GoogleImage")) Then 'FileID=4
                        HLGoogleImage.Visible = False
                        SessionVariables.GoogleImage = Nothing
                    Else
                        HLGoogleImage.Visible = True
                        HLGoogleImage.NavigateUrl = New SecureUrl("../Handler/DressCode.ashx?BuildingID=" & BuildingID & "&FileID=4").ToString
                        SessionVariables.GoogleImage = New KeyValue(Of String, Byte())("GoogleImage", dtBuilding.Rows(0)("GoogleImage"))
                    End If
                    If IsDBNull(dtBuilding.Rows(0)("BulidingLogo")) Then 'FileID=5
                        HLBulidingLogo.Visible = False
                        SessionVariables.BulidingLogo = Nothing
                    Else
                        HLBulidingLogo.Visible = True
                        HLBulidingLogo.NavigateUrl = New SecureUrl("../Handler/DressCode.ashx?BuildingID=" & BuildingID & "&FileID=5").ToString
                        SessionVariables.BulidingLogo = New KeyValue(Of String, Byte())("BulidingLogo", dtBuilding.Rows(0)("BulidingLogo"))
                    End If
                    If IsDBNull(dtBuilding.Rows(0)("WalletLogo")) Then 'FileID=6
                        HLWalletLogo.Visible = False
                        SessionVariables.WalletLogo = Nothing
                    Else
                        HLWalletLogo.Visible = True
                        HLWalletLogo.NavigateUrl = New SecureUrl("../Handler/DressCode.ashx?BuildingID=" & BuildingID & "&FileID=6").ToString
                        SessionVariables.WalletLogo = New KeyValue(Of String, Byte())("WalletLogo", dtBuilding.Rows(0)("WalletLogo"))
                    End If

                    If IsDBNull(dtBuilding.Rows(0)("WalletLockScreenLogo")) Then 'FileID=7
                        hlWalletLockScreen.Visible = False
                        SessionVariables.WalletLockScreenLogo = Nothing
                    Else
                        hlWalletLockScreen.Visible = True
                        hlWalletLockScreen.NavigateUrl = New SecureUrl("../Handler/DressCode.ashx?BuildingID=" & BuildingID & "&FileID=7").ToString
                        SessionVariables.WalletLockScreenLogo = New KeyValue(Of String, Byte())("WalletLockScreenLogo", dtBuilding.Rows(0)("WalletLockScreenLogo"))
                    End If

                    txtCompanyURL.Text = dtBuilding.Rows(0)("CompanyURL").ToString


                    If dtBuilding.Rows(0)("IsAccessControlIntegration") = 1 Then
                        chkAccessControl.Checked = True
                    Else
                        chkAccessControl.Checked = False
                    End If



                End If

                For Each item As ListItem In ddlNotificationTemplate.Items
                    item.Selected = False
                Next
                If dtNotification IsNot Nothing AndAlso dtNotification.Rows.Count > 0 Then
                    For Each item As ListItem In ddlNotificationTemplate.Items
                        For Each row As DataRow In dtNotification.Rows
                            If item.Value = row("NotificationID") Then
                                item.Selected = True
                            End If
                        Next
                    Next
                End If

            End If
        End If
    End Sub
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
    Private Sub LoadEmailDetails()
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfDataTable = obj.EmailDetails_GetAll()
            ddlNotificationTemplate.DataTextField = "Subject_En"
            ddlNotificationTemplate.DataValueField = "EmailID"
            ddlNotificationTemplate.DataSource = MessageResult.Data
            ddlNotificationTemplate.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not Me.Page.IsPostBack Then
            Dim formID As String = "2"
            If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
                Response.Redirect("~/default/Logout.aspx")
            End If

            If SessionVariables.CultureInfo.Value = "en-US" Then
                PageHeader1.HeaderText = "Define Buildings - View/Add"
                Lang = 0
            Else
                PageHeader1.HeaderText = "تعريف المباني -عرض/إضافة/تعديل"
                Lang = 1
            End If

            Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
            If Not String.IsNullOrEmpty(securl("BuildingID").ToString) Then
                BuildingID = securl("BuildingID").ToString
            End If

            If Not String.IsNullOrEmpty(securl("Mode").ToString) Then
                Mode = securl("Mode").ToString
            End If

            LoadCompanyGroup()
            LoadEmailDetails()
            LoadDataDetails()

            If Mode = "V" Then
                Helper.EnableControls(upBuilding, False)
                txtAddress.EditModes = Telerik.Web.UI.EditModes.Preview

            ElseIf Mode = "I" Then
                txtVipParkingEmail.Attributes.Add("disabled", "disabled")
                txtCeoParkingEmail.Attributes.Add("disabled", "disabled")
                hlDressCode.Visible = False
                HLHeaderImage.Visible = False
                HLFooterImage.Visible = False
                HLGoogleImage.Visible = False
                HLBulidingLogo.Visible = False
                HLWalletLogo.Visible = False
                hlWalletLockScreen.Visible = False
            End If

            'Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
            'If Not String.IsNullOrEmpty(securl("BuildingID")) Then
            '    BuildingID = securl("BuildingID")

            '    If securl("Type").ToString <> "" Then
            '        Type = securl("Type").ToString
            '        If Type = "V" Then
            '            ddlCompanyGroup.Enabled = False
            '            txtName.Enabled = False
            '            ddlNotificationTemplate.Enabled = False
            '            txtMapUrl.Enabled = False
            '            txtLat.Enabled = False
            '            txtLong.Enabled = False
            '            txtAddress.EditModes = Telerik.Web.UI.EditModes.Preview
            '            chkActive.Enabled = False
            '            chkCheckOut.Enabled = False
            '            chkAccessCards.Enabled = False
            '            chkPrint.Enabled = False
            '            txtAccessControlServiceURL.Enabled = False
            '            btnSave.Enabled = False
            '            btnClear.Enabled = False
            '            txtCompanyURL.Enabled = False
            '            chkAccessControl.Enabled = False
            '        ElseIf Type = "U" Then
            '            btnClear.Visible = False
            '        End If
            '    End If
            'Else
            '    hlDressCode.Visible = False
            '    HLHeaderImage.Visible = False
            '    HLFooterImage.Visible = False
            '    HLGoogleImage.Visible = False
            '    HLBulidingLogo.Visible = False
            '    HLWalletLogo.Visible = False
            '    hlWalletLockScreen.Visible = False
            'End If


        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            Dim objBuilding As New LookupService.LkpBuildings
            With objBuilding
                .BuildingID = BuildingID
                .DescAr = txtNameAr.Text
                .DescEn = txtNameEn.Text
                .CompanyGroupID = ddlCompanyGroup.SelectedValue
                .MapUrl = txtMapUrl.Text
                .Latitude = txtLat.Text
                .Longitude = txtLong.Text
                .WifiApiService = txtWifi.Text

                If chkWifi.Checked = True Then
                    .IsWifiIntegration = 1
                Else
                    .IsWifiIntegration = 0
                End If

                .IsEvs = 1
                .IsVs = 0
                .IsVipVisitPolicy = 1
                .IsNormalVisitPolicy = 1
                .MaxVisitors = 0
                .MaxVisitRequestByHost = 0
                .MaxVisitorByVisitRequest = 0
                .IsVisitorCardUsed = 0

                .ControlCenterEmail = txtControlCenter.Text
                .SecurityEmail = txtSecurityEmail.Text
                'If chkIsEvs.Checked = True Then
                '    .IsEvs = 1
                'Else
                '    .IsEvs = 0
                'End If

                'If chkIsVs.Checked = True Then
                '    .IsVs = 1
                'Else
                '    .IsVs = 0
                'End If

                If chkVipParking.Checked = True Then
                    .IsVipParking = 1
                    .VipParkingEmail = txtVipParkingEmail.Text
                Else
                    .IsVipParking = 0
                    .VipParkingEmail = Nothing
                End If

                If chkCeoParking.Checked = True Then
                    .IsCeoParking = 1
                    .CeoParkingEmail = txtCeoParkingEmail.Text
                Else
                    .IsCeoParking = 0
                    .CeoParkingEmail = Nothing
                End If

                If chkActive.Checked = True Then
                    .Status = 1
                Else
                    .Status = 0
                End If

                If chkAccessCards.Checked = True Then
                    .IsVisitorCardUsed = 1
                Else
                    .IsVisitorCardUsed = 0
                End If

                If chkCheckOut.Checked = True Then
                    .IsCheckOutIntegration = 1
                Else
                    .IsCheckOutIntegration = 0
                End If

                If chkPrint.Checked = True Then
                    .IsVisitorCardPrint = 1
                Else
                    .IsVisitorCardPrint = 0
                End If

                If chkAccessControl.Checked = True Then
                    .IsAccessControlIntegration = 1
                Else
                    .IsAccessControlIntegration = 0
                End If

                If chkRBS.Checked = True Then
                    .IsRbsIntegration = 1
                Else
                    .IsRbsIntegration = 0
                End If

                If chkMoi.Checked = True Then
                    .IsMoiIntegration = 1
                Else
                    .IsMoiIntegration = 0
                End If

                'If chkNormalVisit.Checked = True Then
                '    .IsNormalVisitPolicy = 1
                'Else
                '    .IsNormalVisitPolicy = 0
                'End If

                'If chkVipVisit.Checked = True Then
                '    .IsVipVisitPolicy = 1
                'Else
                '    .IsVipVisitPolicy = 0
                'End If

                'If String.IsNullOrEmpty(txtMaxVisitors.Text) Then
                '    .MaxVisitors = 0
                'Else
                '    .MaxVisitors = txtMaxVisitors.Text
                'End If

                'If String.IsNullOrEmpty(txtMaxVisitRequest.Text) Then
                '    .MaxVisitRequestByHost = 0
                'Else
                '    .MaxVisitRequestByHost = txtMaxVisitRequest.Text
                'End If

                'If String.IsNullOrEmpty(txtMaxVisitorByRequest.Text) Then
                '    .MaxVisitorByVisitRequest = 0
                'Else
                '    .MaxVisitorByVisitRequest = txtMaxVisitorByRequest.Text
                'End If

                '.Address = txtAddress.Content
                '.AccessControlServiceURL = txtAccessControlServiceURL.Text
                '.CompanyURL = txtCompanyURL.Text
                '.ControlCenterEmail = txtControlCenter.Text

                If SessionVariables.DressCode IsNot Nothing AndAlso SessionVariables.DressCode.Value IsNot Nothing Then
                    .DressCode = SessionVariables.DressCode.Value
                Else
                    .DressCode = Nothing
                End If

                If SessionVariables.HeaderImage IsNot Nothing AndAlso SessionVariables.HeaderImage.Value IsNot Nothing Then
                    .HeaderImage = SessionVariables.HeaderImage.Value
                Else
                    .HeaderImage = Nothing
                End If

                If SessionVariables.FooterImage IsNot Nothing AndAlso SessionVariables.FooterImage.Value IsNot Nothing Then
                    .FooterImage = SessionVariables.FooterImage.Value
                Else
                    .FooterImage = Nothing
                End If

                If SessionVariables.GoogleImage IsNot Nothing AndAlso SessionVariables.GoogleImage.Value IsNot Nothing Then
                    .GoogleImage = SessionVariables.GoogleImage.Value
                Else
                    .GoogleImage = Nothing
                End If

                If SessionVariables.BulidingLogo IsNot Nothing AndAlso SessionVariables.BulidingLogo.Value IsNot Nothing Then
                    .BulidingLogo = SessionVariables.BulidingLogo.Value
                Else
                    .BulidingLogo = Nothing
                End If

                If SessionVariables.WalletLogo IsNot Nothing AndAlso SessionVariables.WalletLogo.Value IsNot Nothing Then
                    .WalletLogo = SessionVariables.WalletLogo.Value
                Else
                    .WalletLogo = Nothing
                End If

                If SessionVariables.WalletLockScreenLogo IsNot Nothing AndAlso SessionVariables.WalletLockScreenLogo.Value IsNot Nothing Then
                    .WalletLockScreenLogo = SessionVariables.WalletLockScreenLogo.Value
                Else
                    .WalletLockScreenLogo = Nothing
                End If

            End With

            Dim dtNotifications As New DataTable("NotificationsTemplateIDs")
            dtNotifications.Columns.Add("ID", GetType(Integer))

            For Each item As ListItem In ddlNotificationTemplate.Items
                If item.Selected = True Then
                    dtNotifications.Rows.Add(item.Value)
                End If
            Next

            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpBuildings = obj.SaveBuilding(objBuilding, dtNotifications)
            If MessageResult.ErrorCode = 0 Then
                If BuildingID > 0 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.UpdateSuccessEn, Messages.UpdateSuccessAr), Messages.success, Me)

                Else
                    ClearData()
                    Messages.ShowMessage(IIf(Lang = 0, Messages.SavingSuccessEn, Messages.SavingSuccessAr), Messages.success, Me)
                End If


            Else
                If BuildingID > 0 Then
                    Messages.ShowMessage(Messages.UpdateErrorEn, Messages.err, Me)
                Else
                    Messages.ShowMessage(Messages.SavingErrorEn, Messages.err, Me)
                End If
            End If

            SessionVariables.DressCode = Nothing
            SessionVariables.HeaderImage = Nothing
            SessionVariables.FooterImage = Nothing
            SessionVariables.GoogleImage = Nothing
            SessionVariables.BulidingLogo = Nothing
            SessionVariables.WalletLogo = Nothing
            SessionVariables.WalletLockScreenLogo = Nothing

            'If Type = "V" Then
            '    ddlCompanyGroup.Enabled = False
            '    txtName.Enabled = False
            '    ddlNotificationTemplate.Enabled = False
            '    txtMapUrl.Enabled = False
            '    txtLat.Enabled = False
            '    txtLong.Enabled = False
            '    txtAddress.EditModes = Telerik.Web.UI.EditModes.Preview
            '    chkActive.Enabled = False
            '    chkCheckOut.Enabled = False
            '    chkAccessCards.Enabled = False
            '    chkPrint.Enabled = False
            '    txtAccessControlServiceURL.Enabled = False
            '    btnSave.Enabled = False
            '    btnClear.Enabled = False
            '    txtCompanyURL.Enabled = False
            '    chkAccessControl.Enabled = False
            '    LoadDataDetails()
            'ElseIf Type = "U" Then
            '    btnClear.Visible = False
            '    LoadDataDetails()
            'End If
        Catch ex As Exception
            Messages.ShowMessage(IIf(Lang = 0, Messages.SavingErrorEn, Messages.SavingErrorAr), Messages.err, Me)
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Public Sub ClearData()
        BuildingID = 0
        ddlCompanyGroup.SelectedValue = -1
        txtNameEn.Text = ""
        txtNameAr.Text = ""
        For Each item As ListItem In ddlNotificationTemplate.Items
            item.Selected = False
        Next
        txtMapUrl.Text = ""
        txtLat.Text = ""
        txtLong.Text = ""
        chkActive.Checked = True
        chkAccessCards.Checked = False
        chkCheckOut.Checked = False
        chkPrint.Checked = False
        chkAccessControl.Checked = False
        chkWifi.Checked = False
        txtAddress.Content = ""
        txtAccessControlServiceURL.Text = ""
        txtCompanyURL.Text = ""
        txtWifi.Text = ""
        txtSecurityEmail.Text = ""

        SessionVariables.DressCode = Nothing
        SessionVariables.HeaderImage = Nothing
        SessionVariables.FooterImage = Nothing
        SessionVariables.GoogleImage = Nothing
        SessionVariables.BulidingLogo = Nothing
        SessionVariables.WalletLogo = Nothing
        SessionVariables.WalletLockScreenLogo = Nothing

        hlDressCode.Visible = False
        HLHeaderImage.Visible = False
        HLFooterImage.Visible = False
        HLGoogleImage.Visible = False
        HLBulidingLogo.Visible = False
        HLWalletLogo.Visible = False
        hlWalletLockScreen.Visible = False

        chkIsEvs.Checked = False
        chkIsVs.Checked = False
        chkVipParking.Checked = False
        chkCeoParking.Checked = False
        chkNormalVisit.Checked = False
        chkVipVisit.Checked = False
        chkRBS.Checked = False
        chkMoi.Checked = False
        txtVipParkingEmail.Text = ""
        txtVipParkingEmail.Attributes.Add("disabled", "disabled")
        txtCeoParkingEmail.Text = ""
        txtCeoParkingEmail.Attributes.Add("disabled", "disabled")

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearData()
    End Sub

    Private Sub FileUpload_UploadedComplete(sender As Object, e As AsyncFileUploadEventArgs) Handles FileUpload.UploadedComplete
        If FileUpload.HasFile Then
            SessionVariables.DressCode = New KeyValue(Of String, Byte())("DressCode", FileUpload.FileBytes)
        End If
    End Sub

    Protected Sub FileHeaderImage_UploadedComplete(sender As Object, e As AsyncFileUploadEventArgs) Handles FileHeaderImage.UploadedComplete
        If FileHeaderImage.HasFile Then
            SessionVariables.HeaderImage = New KeyValue(Of String, Byte())("HeaderImage", FileHeaderImage.FileBytes)

        End If
    End Sub

    Protected Sub FileFooterImage_UploadedComplete(sender As Object, e As AsyncFileUploadEventArgs) Handles FileFooterImage.UploadedComplete
        If FileFooterImage.HasFile Then
            SessionVariables.FooterImage = New KeyValue(Of String, Byte())("FooterImage", FileFooterImage.FileBytes)

        End If
    End Sub

    Protected Sub FileBulidingLogo_UploadedComplete(sender As Object, e As AsyncFileUploadEventArgs) Handles FileBulidingLogo.UploadedComplete
        If FileBulidingLogo.HasFile Then
            SessionVariables.BulidingLogo = New KeyValue(Of String, Byte())("BulidingLogo", FileBulidingLogo.FileBytes)

        End If
    End Sub

    Protected Sub FileGoogleImage_UploadedComplete(sender As Object, e As AsyncFileUploadEventArgs) Handles FileGoogleImage.UploadedComplete
        If FileGoogleImage.HasFile Then
            SessionVariables.GoogleImage = New KeyValue(Of String, Byte())("GoogleImage", FileGoogleImage.FileBytes)

        End If
    End Sub

    Protected Sub FileWalletLogo_UploadedComplete(sender As Object, e As AsyncFileUploadEventArgs) Handles FileWalletLogo.UploadedComplete
        If FileWalletLogo.HasFile Then
            SessionVariables.WalletLogo = New KeyValue(Of String, Byte())("WalletLogo", FileWalletLogo.FileBytes)

        End If
    End Sub

    Private Sub FileWalletLockScreen_UploadedComplete(sender As Object, e As AsyncFileUploadEventArgs) Handles FileWalletLockScreen.UploadedComplete
        If FileWalletLockScreen.HasFile Then
            SessionVariables.WalletLockScreenLogo = New KeyValue(Of String, Byte())("WalletLockScreenLogo", FileWalletLockScreen.FileBytes)

        End If
    End Sub
End Class
