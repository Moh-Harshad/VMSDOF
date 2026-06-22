Imports SmartV.UTILITIES
Imports System.Data
Imports SmartV.Security
Imports System.Reflection
Imports CipherSecurity

Partial Class Default_DefaultMaster
    Inherits System.Web.UI.MasterPage
    Public Property Lang As Integer
        Set(value As Integer)
            ViewState("Lang") = value
        End Set
        Get
            Return ViewState("Lang")
        End Get
    End Property
    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            If SessionVariables.LoginUser IsNot Nothing Then
                If Not String.IsNullOrEmpty(SessionVariables.LoginUser.BuildingLogo) Then
                    imgBuildingLogo.ImageUrl = "data:image/jpg;base64," & SessionVariables.LoginUser.BuildingLogo
                End If
                If SessionVariables.CultureInfo.Value = "en-US" Then
                    lblLoginName.Text = SessionVariables.LoginUser.fullName
                Else
                    lblLoginName.Text = SessionVariables.LoginUser.fullNameAR
                End If
            Else
                Response.Redirect("~/default/Logout.aspx")
            End If

            Dim VersionNo As String = ConfigurationManager.AppSettings.Get("Version").ToString

            If SessionVariables.CultureInfo.Value = "en-US" Then
                lblVMS.Text = "Visitor Management Portal"
                Lbversion.Text = "Version " & " " & VersionNo
                Me.Page.Title = ":: Visitor Management Portal::"
                hfMasterLang.Value = 0
                Lang = 0
            Else
                lblVMS.Text = "نظام إدارة الزوَار"
                Lbversion.Text = " الإصدار" & " " & VersionNo
                Me.Page.Title = ":: نظام إدارة الزوَار::"
                hfMasterLang.Value = 1
                Lang = 1
            End If
            hfDeleteMsg.Value = IIf(Lang = 0, Messages.DeleteConfirmEn, Messages.DeleteConfirmAr)
            LoadLang()
            LoadTotalCount()

            hlNotification.NavigateUrl = New SecureUrl("~/Visits/HostSearch.aspx?FromDate=" & Date.Now.ToShortDateString & "&ToDate=" & Date.Now.ToShortDateString).ToString
        End If
    End Sub

    Public Sub LoadLang()
        Try
            ddlLang.Items.Clear()
            ddlLang.Items.Insert(0, New ListItem("English", "en-US"))
            ddlLang.Items.Insert(1, New ListItem("عربي", "ar-AE"))

            ddlLang.SelectedValue = SessionVariables.CultureInfo.Value
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Private Sub ddlLang_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlLang.SelectedIndexChanged

        ' Fix: whitelist allowed language values only
        Dim rawLang As String = If(ddlLang.SelectedValue, "")
        If rawLang <> "en-US" AndAlso rawLang <> "ar-AE" Then
            Exit Sub
        End If

        SessionVariables.CultureInfo = New KeyValue(Of String, String)("CultureInfo", rawLang)
        Dim settings As New MySettings()
        settings.CookieCreate(rawLang)

        ' Fix: do not redirect to raw Request.Url.PathAndQuery — sanitize first
        Dim rawPath As String = Request.Url.AbsolutePath
        Dim safeRedirect As String = rawPath

        ' Only redirect to relative paths on the same application
        ' Reject anything that looks like an absolute URL or protocol injection
        If Not rawPath.StartsWith("/") OrElse
       rawPath.Contains("//") OrElse
       rawPath.Contains(":") Then
            safeRedirect = "~/Default/Default.aspx"
        End If

        Response.Redirect(safeRedirect, False)
    End Sub

    Public Sub LoadTotalCount()
        Dim AppCount As Integer = 0
        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.Applications_NotificationCount(SessionVariables.LoginUser.ID, SessionVariables.LoginUser.CompanyGrpID)
            Dim dt As DataTable = MessageResult.Data
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                AppCount = dt.Rows(0)("AppCount").ToString
            End If
            spanNotification.InnerText = AppCount
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
End Class

