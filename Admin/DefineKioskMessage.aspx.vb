
Imports System.Data
Imports System.Reflection
Imports CipherSecurity
Imports SmartV.UTILITIES

Partial Class Admin_DefineKioskMessage
    Inherits BilingualPage

    Public Property Lang() As Integer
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

    Public Property PageSize() As Integer
        Get
            Return ViewState("PageSize")
        End Get
        Set(ByVal value As Integer)
            ViewState("PageSize") = value
        End Set
    End Property

    Private Sub LoadCompanyGroup()
        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSGroups = obj.CompanyGroup_GetAll(Lang)
            ddlCompanyGroup.Items.Clear()
            ddlCompanyGroup.DataTextField = "CompanyGroupName"
            ddlCompanyGroup.DataValueField = "CompanyGroupID"
            ddlCompanyGroup.DataSource = MessageResult.Data
            ddlCompanyGroup.DataBind()
            ddlCompanyGroup.SelectedValue = SessionVariables.LoginUser.CompanyGrpID
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub LoadMessage()
        Dim obj As New LookupService.LookupServiceSoapClient()
        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As LookupService.MessageResultOfKioskMessage = obj.KiosMessage_GetByCompanyID(ddlCompanyGroup.SelectedValue, Lang)
        Data = MessageResult.Data
        gvMessage.DataSource = MessageResult.Data
        gvMessage.DataBind()

    End Sub

    Private Sub Admin_DefineKioskMessage_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim formID As String = "270"
            If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
                Response.Redirect("~/default/Logout.aspx")
            End If

            If Not Page.IsPostBack Then

                If SessionVariables.CultureInfo.Value = "en-US" Then
                    Lang = 0
                    PageHeader1.HeaderText = "Define Kiosk Messages"
                Else
                    Lang = 1
                    PageHeader1.HeaderText = "تعريف رسائل الخدمة الذاتية"
                End If

                Try
                    PageSize = ConfigurationManager.AppSettings.Get("GridViewPageSize")
                Catch ex As Exception
                    PageSize = 10
                End Try

                gvMessage.PageSize = PageSize
                LoadCompanyGroup()
                LoadMessage()
            End If
        End If
    End Sub

    Private Sub gvMessage_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gvMessage.PageIndexChanging
        gvMessage.PageIndex = e.NewPageIndex
        LoadMessage()
    End Sub

    Private Sub gvMessage_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvMessage.RowCommand
        If e.CommandName = "Upd" Then

            ' Fix: validate CommandArgument is numeric (MessageID is always an integer)
            Dim rawMessageID As String = CStr(If(e.CommandArgument, ""))
            If String.IsNullOrEmpty(rawMessageID) OrElse Not Regex.IsMatch(rawMessageID, "^\d+$") Then
                Exit Sub
            End If

            ' Fix: SafeEncode all params in redirect URL
            Dim strLink As String = "~/admin/AddKioskMessage.aspx?MessageID=" & SafeEncode(rawMessageID) &
            "&CompanyID=" & SafeEncode(ddlCompanyGroup.SelectedValue) &
            "&Mode=U"
            Response.Redirect(New SecureUrl(strLink).ToString)
        End If
    End Sub

    ' Helper: null-safe URL encode — accepts Object to handle Nothing, Date, Integer etc.
    Private Function SafeEncode(value As Object) As String
        Return Server.UrlEncode(CStr(If(value, "")))
    End Function

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadMessage()
    End Sub
End Class
