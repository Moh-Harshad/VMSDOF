Imports SmartV.UTILITIES
Imports SmartV.Security

Imports System.Data
Imports System.Reflection
Imports CipherSecurity

Partial Class Security_AddUsers
    Inherits BilingualPage

    Public Property Lang() As Integer
        Get
            Return ViewState("Lang")
        End Get
        Set(ByVal value As Integer)

            ViewState("Lang") = value
        End Set
    End Property

    Public Property Type() As String
        Get
            Return ViewState("Type")
        End Get
        Set(ByVal value As String)

            ViewState("Type") = value
        End Set
    End Property

    Public Property MainId() As Integer
        Get
            Return ViewState("MainId")
        End Get
        Set(ByVal value As Integer)

            ViewState("MainId") = value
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

    Private Sub LoadDivision()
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

    '  Public Sub LoadGates()
    '    Try
    '        Dim MessageResult As LookupService.MessageResultOfLkpGates = New LookupService.LookupServiceSoapClient().GetAllGates(1)
    '        ddlGates.Items.Clear()
    '        ddlGates.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
    '        ddlGates.DataTextField = Desc
    '        ddlGates.DataValueField = "GateID"
    '        ddlGates.DataSource = MessageResult.list
    '        ddlGates.DataBind()
    '    Catch ex As Exception
    '        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
    '    End Try

    'End Sub
    Public Sub LoadSections()
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpSections = obj.GetSectionsByCompanyGroupID(ddlCompanyGroups.SelectedValue, Lang)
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

    Private Sub LoadGroup()
        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSGroups = obj.GetAllAGroups(Lang)
            ddlGroupType.Items.Clear()
            ddlGroupType.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlGroupType.DataTextField = "GroupName"
            ddlGroupType.DataValueField = "GroupID"
            ddlGroupType.DataSource = MessageResult.Data
            ddlGroupType.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
    'Private Sub LoadAdnocUserType()
    '    Try
    '        Dim MessageResult As SysUsersService.MessageResultOfSYSGroups = New SysUsersService.SysUsersServiceSoapClient().AdnocUserType_GetAll(lang)
    '        ddlAdnocUserType.Items.Clear()
    '        ddlAdnocUserType.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
    '        ddlAdnocUserType.DataTextField = "UserType"
    '        ddlAdnocUserType.DataValueField = "ID"
    '        ddlAdnocUserType.DataSource = MessageResult.Data
    '        ddlAdnocUserType.DataBind()
    '    Catch ex As Exception
    '        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
    '    End Try

    'End Sub

    Private Sub LoadCompanyGroup()
        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSGroups = obj.CompanyGroup_GetAll(Lang)
            ddlCompanyGroups.Items.Clear()
            ddlCompanyGroups.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlCompanyGroups.DataTextField = "CompanyGroupName"
            ddlCompanyGroups.DataValueField = "CompanyGroupID"
            ddlCompanyGroups.DataSource = MessageResult.Data
            ddlCompanyGroups.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub LoadApprovalGroup()
        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSApprovalGroup = obj.ApprovalGroup_GetAll(Lang, 1)
            ddlApprovalGroup.Items.Clear()
            ddlApprovalGroup.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlApprovalGroup.DataTextField = "ApprovalGroupName"
            ddlApprovalGroup.DataValueField = "ApprovalGroupID"
            ddlApprovalGroup.DataSource = MessageResult.Data
            ddlApprovalGroup.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Private Sub LoadUserType()
        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.GetAllUserType(Lang)
            ddlUserType.Items.Clear()
            ddlUserType.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlUserType.DataTextField = "UserType"
            ddlUserType.DataValueField = "ID"
            ddlUserType.DataSource = MessageResult.Data
            ddlUserType.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub LoadDataDetails()
        Dim obj As New SysUsersService.SysUsersServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.GetActiveWID(MainId)
        Dim data As DataTable = MessageResult.Data
        If data IsNot Nothing AndAlso data.Rows.Count > 0 Then

            ddlUserType.SelectedValue = data.Rows(0)("UserType").ToString
            txtUserID.Text = data.Rows(0)("UserID").ToString
            txtUserID.Enabled = False
            txtFullNameEn.Text = data.Rows(0)("User_FullName").ToString
            txtFullNameAr.Text = data.Rows(0)("User_FullNameAr").ToString
            txtemail.Text = data.Rows(0)("UserEmail").ToString
            txtmobile.Text = data.Rows(0)("UserMobileNo").ToString
            txtExtension.Text = data.Rows(0)("Extension").ToString
            txtUserPin.Text = data.Rows(0)("UserPin").ToString
            hfHostID.Value = data.Rows(0)("DirectManagerID").ToString
            txtDirectManager.Text = data.Rows(0)("DirectManagerName").ToString

            If data.Rows(0)("ApprovalGroupID").ToString > 0 Then
                ddlApprovalGroup.SelectedValue = data.Rows(0)("ApprovalGroupID").ToString
            End If

            If data.Rows(0)("Company_GroupID").ToString > 0 Then
                ddlCompanyGroups.SelectedValue = data.Rows(0)("Company_GroupID").ToString
            End If

            LoadSections()
            If data.Rows(0)("SectionID").ToString > 0 Then
                ddlSection.SelectedValue = data.Rows(0)("SectionID").ToString
            End If

            LoadDivision()
            If data.Rows(0)("DivisionID").ToString > 0 Then
                ddlDivisions.SelectedValue = data.Rows(0)("DivisionID").ToString
            End If

            LoadBuilding()
            If data.Rows(0)("Def_BuildingID").ToString > 0 Then
                ddlbuilding.SelectedValue = data.Rows(0)("Def_BuildingID").ToString
            End If

            LoadFloor()
            If data.Rows(0)("Def_FloorID").ToString > 0 Then
                ddlFloor.SelectedValue = data.Rows(0)("Def_FloorID").ToString
            End If

            If data.Rows(0)("GroupID").ToString > 0 Then
                ddlGroupType.SelectedValue = data.Rows(0)("GroupID").ToString
            End If

            Dim status As Integer = data.Rows(0)("UserStatus").ToString
            If status = 1 Then
                chkActive.Checked = True
            Else
                chkActive.Checked = False
            End If

            Dim CheckAvailability As Integer = data.Rows(0)("CheckAvailability").ToString
            If CheckAvailability = 1 Then
                chkAvailability.Checked = True
            Else
                chkAvailability.Checked = False
            End If

            Dim IsFocalPoint As Integer = data.Rows(0)("IsFocalPoint").ToString
            If IsFocalPoint = 1 Then
                chkIsFocalPoint.Checked = True
            Else
                chkIsFocalPoint.Checked = False
            End If

            Dim IsEvs As Integer = data.Rows(0)("IsEvs").ToString
            If IsEvs = 1 Then
                chkIsEvs.Checked = True
            Else
                chkIsEvs.Checked = False
            End If
        End If
    End Sub

    Private Sub Clear()
        ddlUserType.SelectedValue = -1
        ddlGroupType.SelectedValue = -1
        ddlApprovalGroup.SelectedValue = -1
        ddlCompanyGroups.SelectedValue = -1
        LoadSections()
        LoadDivision()
        txtUserID.Text = ""
        txtUserID.Enabled = True
        txtFullNameAr.Text = ""
        txtFullNameEn.Text = ""
        txtemail.Text = ""
        txtmobile.Text = ""
        txtExtension.Text = ""
        txtUserPin.Text = ""
        ddlbuilding.SelectedValue = -1
        LoadFloor()
        txtDirectManager.Text = ""
        hfHostID.Value = 0
        chkActive.Checked = True
        chkAvailability.Checked = True
        chkIsFocalPoint.Checked = False

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim formID As String = "218"
        If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
            Response.Redirect("~/default/Logout.aspx")
        End If

        If Not Me.Page.IsPostBack Then
            If SessionVariables.CultureInfo.Value = "en-US" Then
                PageHeader1.HeaderText = "Define User-Add/View"
                lang = 0
                Desc = "DescEn"
            Else
                PageHeader1.HeaderText = "تعريف المستخدمين - عرض/إضافة"
                lang = 1
                Desc = "DescAr"
            End If

            Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
            If Not String.IsNullOrEmpty(securl("id").ToString) Then
                MainId = securl("id")
            End If
            If Not String.IsNullOrEmpty(securl("Type").ToString) Then
                Type = securl("Type")
            End If

            LoadUserType()
            LoadGroup()
            LoadApprovalGroup()
            LoadCompanyGroup()

            If MainId > 0 Then
                LoadDataDetails()

                If Type = "U" Then
                    btnClear.Visible = False

                ElseIf Type = "V" Then
                    pnlAction.Visible = False
                    Helper.EnableControls(UpdatePanel1, False)
                End If

            Else
                LoadSections()
                LoadDivision()
                LoadBuilding()
                LoadFloor()

            End If
        End If

    End Sub

    Protected Sub ddlSection_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlSection.SelectedIndexChanged
        LoadDivision()
        txtDirectManager.Text = ""
        hfHostID.Value = 0
    End Sub

    Protected Sub btnSave_Click(sender As Object, e As System.EventArgs) Handles btnSave.Click
        Dim User As New SysUsersService.SYSUsers
        User.ID = MainId
        User.UserType = ddlUserType.SelectedValue
        User.GroupId = ddlGroupType.SelectedValue
        User.ApprovalGroupID = ddlApprovalGroup.SelectedValue
        User.CompanyGrp = ddlCompanyGroups.SelectedValue
        User.Section = ddlSection.SelectedValue
        User.Division = ddlDivisions.SelectedValue
        User.UsrID = txtUserID.Text.Trim
        User.fullName = txtFullNameEn.Text.Trim
        User.fullNameAR = txtFullNameAr.Text
        User.Email = txtemail.Text
        User.Mobile = txtmobile.Text
        User.Extension = txtExtension.Text
        User.userpin = txtUserPin.Text
        User.BuildingID = ddlbuilding.SelectedValue
        User.FloorID = ddlFloor.SelectedValue
        User.LoginName = txtUserID.Text.Trim

        If Not String.IsNullOrEmpty(hfHostID.Value) AndAlso Not String.IsNullOrEmpty(txtDirectManager.Text) Then
            User.DirectManagerID = hfHostID.Value
            User.DirectManagerName = txtDirectManager.Text
        End If

        If chkActive.Checked Then
            User.Active = 1
        Else
            User.Active = 0
        End If

        If chkAvailability.Checked Then
            User.CheckAvailability = 1
        Else
            User.CheckAvailability = 0
        End If

        If chkIsFocalPoint.Checked Then
            User.IsFocalPoint = 1
        Else
            User.IsFocalPoint = 0
        End If

        If chkIsEvs.Checked Then
            User.IsEvs = 1
        Else
            User.IsEvs = 0
        End If

        Dim obj As New SysUsersService.SysUsersServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.SaveUser(User)

        If MessageResult.ErrorCode = 0 Then
            MainId = User.ID
            Messages.ShowMessage(IIf(Lang = 0, Messages.SavingSuccessEn, Messages.SavingSuccessAr), Messages.success, Page)

        ElseIf MessageResult.ErrorCode = -2 Then
            Messages.ShowMessage(IIf(Lang = 0, Messages.UserIDExistEn, Messages.UserIDExistAr), Messages.info, Page)

        Else
            Messages.ShowMessage(IIf(Lang = 0, Messages.SavingErrorEn, Messages.SavingErrorAr), Messages.err, Page)

        End If

    End Sub

    Protected Sub btnClear_Click(sender As Object, e As System.EventArgs) Handles btnClear.Click
        Clear()
    End Sub

    Private Sub LoadBuilding()
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpBuildings = obj.GetBuildingsByCompanyGroupID(Lang, ddlCompanyGroups.SelectedValue)
            ddlbuilding.Items.Clear()
            ddlbuilding.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlbuilding.DataTextField = "BuildingName"
            ddlbuilding.DataValueField = "BuildingID"
            ddlbuilding.DataSource = MessageResult.Data
            ddlbuilding.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
    Private Sub LoadFloor()
        Try
            Dim buildid As Integer
            buildid = Convert.ToInt32(ddlbuilding.SelectedValue)
            ddlFloor.Items.Clear()

            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpRooms = obj.GetfloortobuildingFor(Lang, buildid)

            ddlFloor.DataTextField = "Descr"
            ddlFloor.DataValueField = "FloorID"
            ddlFloor.DataSource = MessageResult.Data
            ddlFloor.DataBind()
            ddlFloor.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    'Protected Sub ddlbuilding_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlbuilding.SelectedIndexChanged
    '    For Each item As ListItem In ddlBuildingsAll.Items
    '        item.Selected = False
    '    Next
    '    If Not ddlbuilding.SelectedValue = -1 Then
    '        For Each item As ListItem In ddlBuildingsAll.Items

    '            If item.Value = ddlbuilding.SelectedValue Then
    '                item.Selected = True
    '            End If
    '        Next

    '    End If
    '    LoadFloor()

    'End Sub


    Protected Sub ddlGroups_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCompanyGroups.SelectedIndexChanged
        LoadSections()
        LoadDivision()
        LoadBuilding()
        LoadFloor()
        txtDirectManager.Text = ""
        hfHostID.Value = 0
    End Sub

    Private Sub ddlbuilding_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlbuilding.SelectedIndexChanged
        LoadFloor()
    End Sub

    Private Sub ddlDivisions_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlDivisions.SelectedIndexChanged
        txtDirectManager.Text = ""
        hfHostID.Value = 0
    End Sub
    'Public Sub LoadBuildings()
    '    Try
    '        Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = New SysUsersService.SysUsersServiceSoapClient().Buildings_GetAll()
    '        ddlBuildingsAll.DataTextField = "DescEn"
    '        ddlBuildingsAll.DataValueField = "BuildingID"
    '        ddlBuildingsAll.DataSource = MessageResult.Data
    '        ddlBuildingsAll.DataBind()
    '    Catch ex As Exception
    '        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
    '    End Try

    'End Sub
End Class
