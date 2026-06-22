Imports System.Data

Imports SmartV.UTILITIES

Imports System.Reflection
Imports CipherSecurity

Partial Class Admin_AddDivision
    Inherits BilingualPage
#Region "Declrations"


#End Region
#Region "Properties"
    Public Property lang() As Integer
        Get
            Return ViewState("lang")
        End Get
        Set(ByVal value As Integer)
            ViewState("lang") = value
        End Set
    End Property
    Private Property Data() As DataTable
        Get
            Return ViewState("dt")
        End Get
        Set(ByVal value As DataTable)
            ViewState("dt") = value
        End Set
    End Property
    Public Property PUserID() As Integer
        Get
            Return ViewState("pUserID")
        End Get
        Set(ByVal value As Integer)
            ViewState("pUserID") = value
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
    Private Property PUserName() As String
        Get
            Return ViewState("PUserName")
        End Get
        Set(ByVal value As String)
            ViewState("PUserName") = value
        End Set
    End Property
#End Region
#Region "Methods & Functions"
    Private Sub ClearAll()
        If Type = "I" Then
            ddlCompanyGroup.SelectedValue = SessionVariables.LoginUser.CompanyGrpID
            ddlSection.SelectedValue = "-1"
            chkActive.Checked = True
            txtNameAr.Text = ""
            txtNameEn.Text = ""
            MainId = 0
        ElseIf Type = "U" Then

            ddlCompanyGroup.SelectedValue = SessionVariables.LoginUser.CompanyGrpID
            ddlSection.SelectedValue = "-1"
            chkActive.Checked = True
            txtNameEn.Text = ""
            txtNameAr.Text = ""
            LoadData()
        ElseIf Type = "V" Then

            chkActive.Checked = True
            ddlCompanyGroup.SelectedValue = SessionVariables.LoginUser.CompanyGrpID
            ddlSection.SelectedValue = "-1"
            txtNameAr.Text = ""
            txtNameEn.Text = ""
            LoadData()

            ddlCompanyGroup.Enabled = False
            ddlSection.Enabled = False
            chkActive.Enabled = False
            txtNameAr.Enabled = False
            txtNameEn.Enabled = False
            imgClear.Enabled = False
            imgSave.Enabled = False
        End If
    End Sub
    Private Sub LoadData()
        If Type = "I" Then

        Else
            LoadDataDetails()
        End If
    End Sub

    Private Sub LoadDataDetails()
        Dim obj As New LookupService.LookupServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As LookupService.MessageResultOfLkpBuildings = obj.Division_SelectWID(MainId)
        Data = MessageResult.Data
        If (Not Data Is Nothing) Then
            If (Data.Rows.Count > 0) Then
                If (Not IsDBNull(Data.Rows(0)("CompanyGroupID"))) Then
                    ddlCompanyGroup.SelectedValue = Data.Rows(0)("CompanyGroupID")
                End If
                If (Not IsDBNull(Data.Rows(0)("DescEn"))) Then
                    txtNameEn.Text = Data.Rows(0)("DescEn")
                End If
                If (Not IsDBNull(Data.Rows(0)("DescAr"))) Then
                    txtNameAr.Text = Data.Rows(0)("DescAr")
                End If
                If (Not IsDBNull(Data.Rows(0)("Status"))) Then
                    Dim status As Integer = Data.Rows(0)("Status")
                    If status = 1 Then
                        chkActive.Checked = True
                    Else
                        chkActive.Checked = False
                    End If
                End If
                LoadSections()
                If (Not (Data.Rows(0)("SectionID")) = 0) Then
                    ddlSection.SelectedValue = Data.Rows(0)("SectionID")
                Else
                    ddlSection.SelectedValue = "-1"
                End If
            End If
        End If
    End Sub
#End Region
#Region "Page Events"
    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If SessionVariables.CultureInfo.Value = "en-US" Then
            PageHeader1.HeaderText = "Define Divisions-Add/View"
            lang = 0
        Else
            lang = 1
            PageHeader1.HeaderText = "تعريف الإدارات-إضافة/عرض"
        End If
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim formID As String = "9"
        If SessionVariables.LoginUser Is Nothing Then
            Response.Redirect("~/default/Logout.aspx")
        End If
        If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
            Response.Redirect("~/default/Logout.aspx")
        End If
        PUserID = SessionVariables.LoginUser.ID
        PUserName = SessionVariables.LoginUser.fullName
        If Not Me.Page.IsPostBack Then
            MainId = 0
            Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
            If securl("id") <> "" Then
                MainId = securl("id")
                LoadCompanyGroup()
                LoadSections()
            End If
            If securl("Type") <> "" Then
                Type = securl("Type")
                If Type = "U" Then
                    ClearAll()
                    imgClear.Visible = False
                ElseIf Type = "V" Then
                    ClearAll()
                    LoadData()
                    imgClear.Visible = False
                ElseIf Type = "I" Then
                    ClearAll()

                End If
            End If
        End If
    End Sub
#End Region
#Region "Image Events"

    Public Sub Buttonclick()

        Try

            Dim errNo As Integer

            Dim iActive As Integer
            Dim iIsNew As Boolean
            If chkActive.Checked = True Then
                iActive = 1
            Else
                iActive = 0
            End If
            If MainId = 0 Then
                iIsNew = 1
            Else
                iIsNew = 0
            End If
            Dim MessageResult As LookupService.MessageResultOfLkpBuildings = New LookupService.LookupServiceSoapClient().SaveDivision(MainId, txtNameAr.Text, txtNameEn.Text, iActive, iIsNew, 1, ddlSection.SelectedValue, SessionVariables.LoginUser.LoginName, SessionVariables.LoginUser.fullName)
            errNo = MessageResult.ErrorCode
            If errNo = 0 Then
                If MainId = 0 Then

                    Messages.ShowMessage(GetLocalResourceObject("MsgSuccssAdd"), Messages.success, Me)
                Else

                    Messages.ShowMessage(GetLocalResourceObject("MsgSuccssupdate"), Messages.success, Me)
                End If
                ClearAll()
            ElseIf errNo = -10 Then
                Messages.ShowMessage(GetLocalResourceObject("MsgErrExists"), Messages.info, Me)
            Else
                If MainId = 0 Then

                    Messages.ShowMessage(GetLocalResourceObject("MsgErrSaving"), Messages.err, Me)
                Else
                    Messages.ShowMessage(GetLocalResourceObject("MsgErrupdate"), Messages.err, Me)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

#End Region

    Protected Sub imgSave_Click(sender As Object, e As System.EventArgs) Handles imgSave.Click
        Buttonclick()
    End Sub

    Protected Sub imgClear_Click(sender As Object, e As System.EventArgs) Handles imgClear.Click
        ClearAll()
    End Sub

    Public Sub LoadSections()
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpSections = obj.GetSectionsByCompanyGroupID(ddlCompanyGroup.SelectedValue, lang)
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
    Private Sub LoadCompanyGroup()
        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSGroups = obj.CompanyGroup_GetAll(lang)
            ddlCompanyGroup.Items.Clear()
            ddlCompanyGroup.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlCompanyGroup.DataTextField = "CompanyGroupName"
            ddlCompanyGroup.DataValueField = "CompanyGroupID"
            ddlCompanyGroup.DataSource = MessageResult.Data
            ddlCompanyGroup.DataBind()
            ddlCompanyGroup.SelectedValue = SessionVariables.LoginUser.CompanyGrpID
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Protected Sub ddlCompanyGroup_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCompanyGroup.SelectedIndexChanged
        LoadSections()
    End Sub
End Class
