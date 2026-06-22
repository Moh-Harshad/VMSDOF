
Imports System.Reflection
Imports CipherSecurity
Imports SmartV.UTILITIES

Partial Class Admin_AddGates
    Inherits BilingualPage


    Public Property Lang As Integer
        Set(value As Integer)
            ViewState("Lang") = value
        End Set
        Get
            Return ViewState("Lang")
        End Get
    End Property
    Public Property Mode As String
        Set(value As String)
            ViewState("Mode") = value
        End Set
        Get
            Return ViewState("Mode")
        End Get
    End Property
    Public Property GateID() As Integer
        Get
            Return ViewState("GateID")
        End Get
        Set(ByVal value As Integer)
            ViewState("GateID") = value
        End Set
    End Property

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

    Public Sub LoadBuildings()
        Try
            ddlBuilding.Items.Clear()
            ddlBuilding.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            If ddlCompanyGroup.SelectedIndex > 0 Then
                Dim obj As New LookupService.LookupServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As LookupService.MessageResultOfLkpBuildings = obj.GetBuildingsByCompanyGroupID(Lang, ddlCompanyGroup.SelectedValue)
                ddlBuilding.DataTextField = "BuildingName"
                ddlBuilding.DataValueField = "BuildingID"
                ddlBuilding.DataSource = MessageResult.Data
                ddlBuilding.DataBind()
            End If

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim formID As String = "33"
        If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
            Response.Redirect("~/default/Logout.aspx")
        End If

        If Not Me.Page.IsPostBack Then
            If SessionVariables.CultureInfo.Value = "en-US" Then
                PageHeader1.HeaderText = "Define Entry Point"
                Lang = 0
            Else
                PageHeader1.HeaderText = "تعريف البوبات-عرض/إضافة"
                Lang = 1
            End If

            Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
            If Not String.IsNullOrEmpty(securl("GateID").ToString) Then
                GateID = securl("GateID").ToString
            End If

            If Not String.IsNullOrEmpty(securl("Mode").ToString) Then
                Mode = securl("Mode").ToString
            End If

            LoadCompanyGroup()
            If GateID > 0 Then
                LoadGateDetails()
            Else
                LoadBuildings()
            End If

            If Mode = "V" Then
                Helper.EnableControls(upEntryPoint, False)

            End If
        End If
    End Sub


    Private Sub LoadGateDetails()
        Dim obj As New LookupService.LookupServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As LookupService.MessageResultOfLkpGates = obj.GetGateByID(GateID)
        If MessageResult.Data IsNot Nothing AndAlso MessageResult.Data.Rows.Count > 0 Then
            txtNameEn.Text = MessageResult.Data.Rows(0)("DESC_EN").ToString
            txtNameAr.Text = MessageResult.Data.Rows(0)("DESC_Ar").ToString
            ddlCompanyGroup.SelectedValue = MessageResult.Data.Rows(0)("CompanyGroupID").ToString
            LoadBuildings()
            ddlBuilding.SelectedValue = MessageResult.Data.Rows(0)("BuildingID").ToString
        End If
    End Sub
    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearData()
    End Sub
    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try

            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpGates = obj.Gate_Save(GateID, txtNameAr.Text, txtNameEn.Text, ddlCompanyGroup.SelectedValue, ddlBuilding.SelectedValue, 1, SessionVariables.LoginUser.ID)
            If MessageResult.ErrorCode = 0 Then

                If GateID = 0 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.SavingSuccessEn, Messages.SavingSuccessAr), Messages.success, Page)
                    ClearData()
                Else
                    Messages.ShowMessage(IIf(Lang = 0, Messages.UpdateSuccessEn, Messages.UpdateSuccessAr), Messages.success, Page)
                End If

            Else
                If GateID = 0 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.SavingErrorEn, Messages.SavingErrorAr), Messages.err, Page)
                Else
                    Messages.ShowMessage(IIf(Lang = 0, Messages.UpdateErrorEn, Messages.UpdateErrorAr), Messages.err, Page)
                End If
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
    Public Sub ClearData()
        GateID = 0
        ddlCompanyGroup.SelectedValue = -1
        LoadBuildings()
        txtNameEn.Text = ""
        txtNameAr.Text = ""
    End Sub

    Private Sub ddlCompanyGroup_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCompanyGroup.SelectedIndexChanged
        LoadBuildings()
    End Sub
End Class
