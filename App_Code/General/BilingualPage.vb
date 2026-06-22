Imports Microsoft.VisualBasic
Imports System.Threading
Imports SmartV.UTILITIES
Imports System.Globalization

Public Class BilingualPage
    Inherits System.Web.UI.Page

    Private Const AntiXsrfTokenKey As String = "__AntiXsrfToken"
    Private Const AntiXsrfUserNameKey As String = "__AntiXsrfUserName"
    Private _antiXsrfTokenValue As String
    Protected gResourceManager As System.Resources.ResourceManager = New System.Resources.ResourceManager("Resources.Strings", System.Reflection.Assembly.Load("App_GlobalResources"))
    Dim CultureInfo As CultureInfo

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init

        If SessionVariables.LoginUser IsNot Nothing AndAlso SessionVariables.LoginToken IsNot Nothing AndAlso Request.Cookies("LoginToken") IsNot Nothing Then

            If Not SessionVariables.LoginToken.Value.Equals(Request.Cookies("LoginToken").Value) Then
                Response.Redirect("~/default/Logout.aspx")
            End If
        Else
            Response.Redirect("~/default/Logout.aspx")
        End If

        If SessionVariables.CultureInfo Is Nothing Then
            SessionVariables.CultureInfo = New KeyValue(Of String, String)("CultureInfo", "en-US")
            Return
        End If

        SetLayout()

        Dim requestCookie As HttpCookie = Request.Cookies(AntiXsrfTokenKey)
        Dim requestCookieGuidValue As Guid

        'If the CSRF cookie Is found, parse the token from the cookie.
        'Then, set the global page variable And view state user
        'key. The global variable will be used to validate that it matches in the view state form field in the Page.PreLoad
        'method.

        If requestCookie IsNot Nothing AndAlso Guid.TryParse(requestCookie.Value, requestCookieGuidValue) Then

            'Set the global token variable so the cookie value can be
            'validated against the value in the view state form field in
            'the Page.PreLoad method.
            _antiXsrfTokenValue = requestCookie.Value

            'Set the view state user key, which will be validated by the
            'framework during each request

            Page.ViewStateUserKey = _antiXsrfTokenValue

        Else
            'Generate a New Anti-XSRF token
            _antiXsrfTokenValue = Guid.NewGuid().ToString("N")

            'Set the view state user key, which will be validated by the
            'framework during each request
            Page.ViewStateUserKey = _antiXsrfTokenValue

            'Create the non-persistent CSRF cookie
            Dim responseCookie = New HttpCookie(AntiXsrfTokenKey) With {
                .HttpOnly = True,
                .Value = _antiXsrfTokenValue
            }

            'If we are using SSL, the cookie should be set to secure to
            'prevent it from being sent over HTTP connections

            If FormsAuthentication.RequireSSL AndAlso Request.IsSecureConnection Then
                responseCookie.Secure = True
            End If

            'Add the CSRF cookie to the response
            Response.Cookies.[Set](responseCookie)
        End If

    End Sub

    Protected Overloads Overrides Sub InitializeCulture()
        If SessionVariables.CultureInfo Is Nothing Then
            SessionVariables.CultureInfo = New KeyValue(Of String, String)("CultureInfo", "en-US")
            Return
        End If
        CultureInfo = New CultureInfo((SessionVariables.CultureInfo.Value))
        gResourceManager = New System.Resources.ResourceManager("Resources.Strings", System.Reflection.Assembly.Load("App_GlobalResources"))
        Thread.CurrentThread.CurrentCulture = New CultureInfo(SessionVariables.CultureInfo.Value)
        Thread.CurrentThread.CurrentUICulture = New CultureInfo(SessionVariables.CultureInfo.Value)
    End Sub


    Protected Function GetResourceValue(ByVal key As String) As String
        Return gResourceManager.GetString(key, CultureInfo)
    End Function

    Private Sub BilingualPage_PreLoad(sender As Object, e As EventArgs) Handles Me.PreLoad
        'During the initial page load, add the Anti-XSRF token And user
        'name to the ViewState

        If Not IsPostBack Then
            'Set Anti-XSRF token
            ViewState(AntiXsrfTokenKey) = Page.ViewStateUserKey

            'If a user name Is assigned, set the user name
            ViewState(AntiXsrfUserNameKey) = If(Context.User.Identity.Name, String.Empty)

            'During all subsequent post backs to the page, the token value from
            'the cookie should be validated against the token in the view state
            'form field. Additionally user name should be compared to the
            'authenticated users name
        Else

            'Validate the Anti-XSRF token
            If CStr(ViewState(AntiXsrfTokenKey)) <> _antiXsrfTokenValue OrElse CStr(ViewState(AntiXsrfUserNameKey)) <> (If(Context.User.Identity.Name, String.Empty)) Then
                Throw New InvalidOperationException("Validation of Anti - XSRF, token, failed")
            End If
        End If
    End Sub
    Protected Sub SetLayout()
        ' Me.Page.Form.Attributes.Add("dir", gResourceManager.GetString("PageDir", CultureInfo))
        'Dim body As HtmlControl = Me.Page.FindControl("body")
        'body.Attributes.Add("class", gResourceManager.GetString("PageCulture", CultureInfo))
        Dim cssFile = New HtmlLink()
        With cssFile
            .Href = "../assets/css/" & gResourceManager.GetString("CssFileName", CultureInfo)

            ' cssFile.Href = "../css/" & ResourceManager.GetString("CssFileName", CultureInfo)
            .Attributes("rel") = "stylesheet"
            .Attributes("type") = "text/css"
            .Attributes("media") = "all"
        End With

        Me.Page.Header.Controls.Add(cssFile)
        MyBase.InitializeCulture()
    End Sub
End Class
