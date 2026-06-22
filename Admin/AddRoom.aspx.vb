Imports System.Data
Imports System.Reflection
Imports CipherSecurity
Imports SmartV.UTILITIES

Partial Class Admin_AddRoom
    Inherits BilingualPage

    Public Property Lang() As Integer
        Get
            Return ViewState("Lang")
        End Get
        Set(ByVal value As Integer)
            ViewState("Lang") = value
        End Set
    End Property

    Public Property Mode() As String
        Get
            Return ViewState("Mode")
        End Get
        Set(ByVal value As String)
            ViewState("Mode") = value
        End Set
    End Property

    Public Property MainID() As Integer
        Get
            Return ViewState("MainID")
        End Get
        Set(ByVal value As Integer)
            ViewState("MainID") = value
        End Set
    End Property

    Private Sub Clear()
        ddlbuildings.SelectedValue = -1
        ddlfloor.SelectedValue = -1
        txtNameEn.Text = ""
        txtNameAr.Text = ""
        chkActive.Checked = True
        MainID = 0
    End Sub

    Public Sub LoadBuildings()
        Try
            ddlbuildings.Items.Clear()
            ddlbuildings.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))

            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.Buildings_GetAll()
            ddlbuildings.DataTextField = IIf(Lang = 0, "DescEn", "DescAr")
            ddlbuildings.DataValueField = "BuildingID"
            ddlbuildings.DataSource = MessageResult.Data
            ddlbuildings.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    Private Sub LoadFloor()
        Try
            ddlfloor.Items.Clear()
            ddlfloor.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            If ddlbuildings.SelectedValue > 0 Then

                Dim obj As New LookupService.LookupServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As LookupService.MessageResultOfLkpRooms = obj.GetfloortobuildingFor(Lang, ddlbuildings.SelectedValue)
                ddlfloor.DataTextField = "Descr"
                ddlfloor.DataValueField = "FloorID"
                ddlfloor.DataSource = MessageResult.Data
                ddlfloor.DataBind()
                ddlfloor.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            End If

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
    Private Sub LoadDataDetails()
        Dim obj As New LookupService.LookupServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As LookupService.MessageResultOfLkpRooms = obj.GetDefineRoomByID(MainID)
        If MessageResult.Data IsNot Nothing AndAlso MessageResult.Data.Rows.Count > 0 Then

            txtNameEn.Text = MessageResult.Data.Rows(0)("DescEn").ToString
            txtNameAr.Text = MessageResult.Data.Rows(0)("DescAr").ToString
            Dim status As Integer = MessageResult.Data.Rows(0)("Status")
            If status = 1 Then
                chkActive.Checked = True
            Else
                chkActive.Checked = False
            End If
        End If
        If MessageResult.Data.Rows(0)("build").ToString > 0 Then
            ddlbuildings.SelectedValue = MessageResult.Data.Rows(0)("build").ToString
        End If

        LoadFloor()
        If MessageResult.Data.Rows(0)("FloorID").ToString > 0 Then
            ddlfloor.SelectedValue = MessageResult.Data.Rows(0)("FloorID").ToString
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim formID As String = "7"

        If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
            Response.Redirect("~/default/Logout.aspx")
        End If

        If Not Me.Page.IsPostBack Then

            If SessionVariables.CultureInfo.Value = "en-US" Then
                PageHeader1.HeaderText = "Define Meeting Room - Add/View"
                Lang = 0
            Else
                Lang = 1
                PageHeader1.HeaderText = "تعريف الغرف - إضافة/تعديل"
            End If

            LoadBuildings()

            Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
            If Not String.IsNullOrEmpty(securl("RoomID").ToString) AndAlso securl("RoomID").ToString > 0 Then
                MainID = securl("RoomID")
                Mode = securl("Mode")
                LoadDataDetails()
            End If

            If Mode = "V" Then
                ddlbuildings.Enabled = False
                ddlfloor.Enabled = False
                txtNameEn.Enabled = False
                txtNameAr.Enabled = False
                chkActive.Enabled = False
                btnSave.Visible = False
                btnClear.Visible = False

            Else
                LoadFloor()

            End If
        End If
    End Sub

    Protected Sub ddlbuildings_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlbuildings.SelectedIndexChanged
        LoadFloor()
    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            Dim objRoomBll As New LookupService.RoomBll

            objRoomBll.MainId = MainID
            objRoomBll.EnglishName = txtNameEn.Text
            objRoomBll.ArabicName = txtNameAr.Text
            objRoomBll.Floorid = ddlfloor.SelectedValue
            objRoomBll.UserID = SessionVariables.LoginUser.UsrID
            objRoomBll.UserFullName = SessionVariables.LoginUser.fullName
            If chkActive.Checked = True Then
                objRoomBll.Active = 1
            Else
                objRoomBll.Active = 0
            End If

            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpRooms = obj.Room_Save(objRoomBll)
            If MessageResult.ErrorCode = 0 Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.SavingSuccessEn, Messages.SavingSuccessAr), Messages.success, Me)
                MainID = objRoomBll.MainId

            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.SavingErrorEn, Messages.SavingErrorAr), Messages.err, Me)
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Protected Sub btnClear_Click(sender As Object, e As System.EventArgs) Handles btnClear.Click
        Clear()
    End Sub
End Class
