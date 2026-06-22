Imports System.Data

Imports SmartV.UTILITIES

Imports System.Reflection
Imports CipherSecurity

Partial Class Admin_AddSections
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
    Public Property SectionID() As Integer
        Get
            Return ViewState("SectionID")
        End Get
        Set(ByVal value As Integer)
            ViewState("SectionID") = value
        End Set
    End Property

    Private Sub Clear()
        ddlCompanyGroup.SelectedValue = -1
        txtNameAr.Text = ""
        txtNameEn.Text = ""
        SectionID = 0
    End Sub

    Private Sub LoadDataDetails()
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpBuildings = obj.Section_SelectWID(SectionID)
            Dim dt As DataTable = MessageResult.Data
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then

                If dt.Rows(0)("CompanyGroupID") > 0 Then
                    ddlCompanyGroup.SelectedValue = dt.Rows(0)("CompanyGroupID")
                End If

                txtNameEn.Text = dt.Rows(0)("DescEn").ToString
                txtNameAr.Text = dt.Rows(0)("DescAr").ToString
                If dt.Rows(0)("Status") = 1 Then
                    chkSaveActive.Checked = True

                End If
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim formID As String = "125"
        If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
            Response.Redirect("~/default/Logout.aspx")
        End If

        If Not Me.Page.IsPostBack Then
            If SessionVariables.CultureInfo.Value = "en-US" Then
                PageHeader1.HeaderText = "Define Function-View/Add"
                Lang = 0
            Else
                PageHeader1.HeaderText = "تعريف القطاعات - عرض/إضافة"
                Lang = 1
            End If
            LoadCompanyGroup()

            Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
            If securl("id") <> "" Then
                SectionID = securl("id")
                LoadDataDetails()
            End If

            If securl("Type") <> "" Then
                Type = securl("Type")
                If Type = "U" Then
                    imgClear.Visible = False

                ElseIf Type = "V" Then
                    imgClear.Visible = False
                    imgSave.Visible = False
                    ddlCompanyGroup.Enabled = False
                    txtNameAr.Enabled = False
                    txtNameEn.Enabled = False
                    chkSaveActive.Enabled = False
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
            ddlCompanyGroup.SelectedValue = SessionVariables.LoginUser.CompanyGrpID
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Protected Sub imgClear_Click(sender As Object, e As System.EventArgs) Handles imgClear.Click
        Clear()
    End Sub

    Protected Sub imgSave_Click(sender As Object, e As System.EventArgs) Handles imgSave.Click
        Try

            Dim Active As Integer = 0
            If chkSaveActive.Checked = True Then
                Active = 1
            End If

            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpBuildings = obj.Sections_Save(SessionVariables.LoginUser.UsrID, txtNameAr.Text, txtNameEn.Text, Active, ddlCompanyGroup.SelectedValue, SectionID)
            Dim errNo As Integer = MessageResult.ErrorCode
            If errNo = 0 Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.SavingSuccessEn, Messages.SavingSuccessAr), Messages.success, Me)

            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.SavingErrorEn, Messages.SavingErrorAr), Messages.err, Me)
            End If
        Catch ex As Exception

        End Try
    End Sub
End Class
