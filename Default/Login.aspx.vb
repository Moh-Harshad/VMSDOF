Imports SmartV.UTILITIES
Imports SmartV.Security
Imports System.Data
Imports System.Reflection
Imports System.Security.Claims
Imports CipherSecurity

Partial Class Default_Login
    Inherits System.Web.UI.Page

    Protected Sub Login_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim License As New SVLicense.License()
        'If License.IsValid(ConfigurationManager.AppSettings("LicenseKey").ToString, "VMS-Dof") = True Then
        If Not Page.IsPostBack Then

                Dim settings As New MySettings()
                settings.CookieRead()

                If ConfigurationManager.AppSettings("DeactivePortal").ToString = "0" Then
                If ConfigurationManager.AppSettings("AuthenticationType").ToString = "Domain" Then
                    Try
                        'ValidateLoginByLoginName(GetUserLoginName)
                        If Not Request.IsAuthenticated Then
                            CtlCommon.ShowMessage(Me.Page, "You do not have access to the system, please contact IT help desk for more information")
                            'Try
                            '    HttpContext.Current.GetOwinContext().Authentication.Challenge(New AuthenticationProperties With {
                            '        .RedirectUri = "default.aspx"
                            '    }, WsFederationAuthenticationDefaults.AuthenticationType)
                            'Catch __unusedException1__ As Exception
                            'End Try
                        ElseIf Request.IsAuthenticated Then

                            Dim user = HttpContext.Current.GetOwinContext().Authentication.User
                            Dim identity = CType(user.Identity, ClaimsIdentity)
                            Dim claims As IEnumerable(Of Claim) = identity.Claims
                            Dim ClaimValues As New StringBuilder
                            Dim Emails As New List(Of String)

                            ClaimValues.Append("----------------------------------------------------" & Environment.NewLine)

                            For Each claim In claims

                                If claim.Type = ClaimTypes.Email Then
                                    Emails.Add(claim.Value)
                                End If
                                Dim ClaimName = claim.Type.Substring(claim.Type.LastIndexOf("/"c) + 1, claim.Type.Length - claim.Type.LastIndexOf("/"c) - 1)
                                Dim ClaimValue = claim.Value.ToString()
                                ClaimValues.Append(ClaimName & ": " & ClaimValue & Environment.NewLine)

                            Next
                            ClaimValues.Append("----------------------------------------------------" & Environment.NewLine)
                            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ClaimValues.ToString, MethodBase.GetCurrentMethod.Name)

                            If Emails.Count > 0 Then
                                ValidateLoginByEmail(Emails)
                            Else
                                CtlCommon.ShowMessage(Me.Page, "You do not have access to the system, please contact IT help desk for more information")
                            End If

                        End If
                    Catch ex As Exception
                        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
                    End Try

                ElseIf ConfigurationManager.AppSettings("AuthenticationType").ToString = "SSO" Then
                    Try
                        ValidateLoginByLoginName(GetUserLoginName)
                    Catch ex As Exception
                        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
                    End Try

                    ' Fix: validate and sanitize all URL params before building redirect
                    Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)

                    Dim rawAppNo As String = If(securl("AppNo"), "")
                    Dim rawStatusName As String = If(securl("StatusName"), "")
                    Dim rawAllowFormID As String = If(securl("AllowFormID"), "")
                    Dim rawVisitType As String = If(securl("VisitType"), "")

                    ' AppNo: alphanumeric like V00000004010523 or numeric only
                    If Not String.IsNullOrEmpty(rawAppNo) AndAlso Not Regex.IsMatch(rawAppNo, "^[A-Za-z]?\d+$") Then
                        rawAppNo = ""
                    End If

                    ' VisitType: numeric only
                    If Not String.IsNullOrEmpty(rawVisitType) AndAlso Not Regex.IsMatch(rawVisitType, "^\d+$") Then
                        rawVisitType = ""
                    End If

                    ' AllowFormID: numeric only
                    If Not String.IsNullOrEmpty(rawAllowFormID) AndAlso Not Regex.IsMatch(rawAllowFormID, "^\d+$") Then
                        rawAllowFormID = ""
                    End If

                    ' StatusName: whitelist allowed values only
                    If rawStatusName <> "ViewApp" AndAlso rawStatusName <> "ViewVip" Then
                        rawStatusName = ""
                    End If

                    Response.Redirect(New SecureUrl(
        "NormalLogin.aspx?AppNo=" & SafeEncode(rawAppNo) &
        "&StatusName=" & SafeEncode(rawStatusName) &
        "&AllowFormID=" & SafeEncode(rawAllowFormID) &
        "&VisitType=" & SafeEncode(rawVisitType)).ToString, False)

                ElseIf ConfigurationManager.AppSettings("AuthenticationType").ToString = "User" Then

                    ' Fix: validate and sanitize all URL params before building redirect
                    Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)

                    Dim rawAppNo As String = If(securl("AppNo"), "")
                    Dim rawStatusName As String = If(securl("StatusName"), "")
                    Dim rawAllowFormID As String = If(securl("AllowFormID"), "")
                    Dim rawVisitType As String = If(securl("VisitType"), "")

                    ' AppNo: alphanumeric like V00000004010523 or numeric only
                    If Not String.IsNullOrEmpty(rawAppNo) AndAlso Not Regex.IsMatch(rawAppNo, "^[A-Za-z]?\d+$") Then
                        rawAppNo = ""
                    End If

                    ' VisitType: numeric only
                    If Not String.IsNullOrEmpty(rawVisitType) AndAlso Not Regex.IsMatch(rawVisitType, "^\d+$") Then
                        rawVisitType = ""
                    End If

                    ' AllowFormID: numeric only
                    If Not String.IsNullOrEmpty(rawAllowFormID) AndAlso Not Regex.IsMatch(rawAllowFormID, "^\d+$") Then
                        rawAllowFormID = ""
                    End If

                    ' StatusName: whitelist allowed values only
                    If rawStatusName <> "ViewApp" AndAlso rawStatusName <> "ViewVip" Then
                        rawStatusName = ""
                    End If

                    Response.Redirect(New SecureUrl(
                        "NormalLogin.aspx?AppNo=" & SafeEncode(rawAppNo) &
                        "&StatusName=" & SafeEncode(rawStatusName) &
                        "&AllowFormID=" & SafeEncode(rawAllowFormID) &
                        "&VisitType=" & SafeEncode(rawVisitType)).ToString, False)

                End If

            Else

                    Response.Redirect(ConfigurationManager.AppSettings("DeactiveUrl").ToString, False)

                End If
            End If
        'Else
        '    Response.Redirect("../License/License.html", False)
        'End If




    End Sub

    Private Sub ValidateLoginByLoginName(LoginName As String)
        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), "ValidateLoginByLoginName", MethodBase.GetCurrentMethod.Name)

        Dim obj As New SysUsersService.SysUsersServiceSoapClient
        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.ValidateLoginByLoginName(LoginName)

        If MessageResult.ErrorCode = 0 Then
            If MessageResult.Data IsNot Nothing AndAlso MessageResult.Data.Rows.Count > 0 Then
                CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), "found data login", MethodBase.GetCurrentMethod.Name)

                Dim AppSetupMessage As SysUsersService.MessageResultOfSetupApp = obj.GetAppDetails()
                PubulateUserSession(MessageResult.Data)

                If SessionVariables.LoginUser.Active = 0 Then
                    CtlCommon.ShowMessage(Me.Page, "User is not Active please refere to System Adminstrator")
                Else
                    Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)

                    ' Fix: validate and sanitize all URL params once
                    Dim rawAppNo As String = If(securl("AppNo"), "")
                    Dim rawVisitType As String = If(securl("VisitType"), "")
                    Dim rawStatusName As String = If(securl("StatusName"), "")
                    Dim rawAllowFormID As String = If(securl("AllowFormID"), "")

                    ' AppNo: alphanumeric like V00000004010523 or numeric only
                    Dim isValidAppNo As Boolean = Not String.IsNullOrEmpty(rawAppNo) AndAlso
                                              Regex.IsMatch(rawAppNo, "^[A-Za-z]?\d+$")

                    ' VisitType: numeric only
                    Dim isValidVisitType As Boolean = Not String.IsNullOrEmpty(rawVisitType) AndAlso
                                                  Regex.IsMatch(rawVisitType, "^\d+$")

                    ' AllowFormID: numeric only
                    Dim isValidAllowFormID As Boolean = Not String.IsNullOrEmpty(rawAllowFormID) AndAlso
                                                    Regex.IsMatch(rawAllowFormID, "^\d+$")

                    ' StatusName: whitelist allowed values only
                    Dim isViewApp As Boolean = (rawStatusName = "ViewApp")
                    Dim isViewVip As Boolean = (rawStatusName = "ViewVip")

                    ' Apply AllowFormID to session once if valid
                    If isValidAllowFormID Then
                        SessionVariables.LoginUser.AllowedFormsIDs = rawAllowFormID
                    End If

                    ' Build safe redirect URLs once — reused across all UserType branches
                    Dim safeVisitRequestUrl As String = ""
                    Dim safeVipFollowupUrl As String = ""

                    If isViewApp AndAlso isValidAppNo AndAlso isValidVisitType Then
                        safeVisitRequestUrl = New SecureUrl(
                        "../Visits/VisitRequest.aspx?Type=U" &
                        "&AppNo=" & SafeEncode(rawAppNo) &
                        "&VisitType=" & SafeEncode(rawVisitType)).ToString
                    End If

                    If isViewVip AndAlso isValidAppNo Then
                        safeVipFollowupUrl = New SecureUrl(
                        "../Vip/VisitsFollowup.aspx?AppNo=" & SafeEncode(rawAppNo)).ToString
                    End If

                    If SessionVariables.LoginUser.UserType = 2 Then
                        If Not String.IsNullOrEmpty(safeVisitRequestUrl) Then
                            Response.Redirect(safeVisitRequestUrl, False)
                        Else
                            Response.Redirect("../Visits/DashBoard.aspx", False)
                        End If

                    ElseIf SessionVariables.LoginUser.UserType = 4 Then
                        If Not String.IsNullOrEmpty(safeVisitRequestUrl) Then
                            Response.Redirect(safeVisitRequestUrl, False)
                        Else
                            Response.Redirect("../Visits/security.aspx")
                        End If

                    ElseIf SessionVariables.LoginUser.UserType = 8 Or
                       SessionVariables.LoginUser.UserType = 9 Or
                       SessionVariables.LoginUser.UserType = 10 Or
                       SessionVariables.LoginUser.UserType = 11 Then
                        If Not String.IsNullOrEmpty(safeVipFollowupUrl) Then
                            Response.Redirect(safeVipFollowupUrl, False)
                        Else
                            Response.Redirect("Default.aspx", False)
                        End If

                    Else
                        If Not String.IsNullOrEmpty(safeVisitRequestUrl) Then
                            Response.Redirect(safeVisitRequestUrl, False)
                        Else
                            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), "if statement default", MethodBase.GetCurrentMethod.Name)
                            Response.Redirect("Default.aspx", False)
                        End If
                    End If
                End If

            Else
                CtlCommon.ShowMessage(Me.Page, "You do not have access to the system, please contact IT help desk for more information")
            End If

        ElseIf MessageResult.ErrorCode = -1 Then
            CtlCommon.ShowMessage(Me.Page, Server.HtmlEncode(MessageResult.ErrorMessage))

        ElseIf MessageResult.ErrorCode = -2 Then
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), Server.HtmlEncode(LoginName) & ": do not have access to the system, please contact IT help desk for more information", MethodBase.GetCurrentMethod.Name)

        ElseIf MessageResult.ErrorCode = -11 Then
            CtlCommon.ShowMessage(Me.Page, "Failed to connect to the database")

        End If

    End Sub
    Private Sub ValidateLoginByEmail(Emails As List(Of String))
        Dim obj As New SysUsersService.SysUsersServiceSoapClient
        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.ValidateLoginByEmail(Emails.FirstOrDefault)
        Dim Message As New StringBuilder

        If MessageResult.ErrorCode = 0 Then
            If MessageResult.Data IsNot Nothing AndAlso MessageResult.Data.Rows.Count > 0 Then

                Dim AppSetupMessage As SysUsersService.MessageResultOfSetupApp = obj.GetAppDetails()
                PubulateUserSession(MessageResult.Data)

                If SessionVariables.LoginUser.Active = 0 Then
                    Message.Append("User is not Active please refere to System Adminstrator </br>")
                    For Each email As String In Emails
                        Message.Append(Server.HtmlEncode(email) & "</br>")
                    Next
                    CtlCommon.ShowMessage(Me.Page, Message.ToString)

                Else
                    Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)

                    ' Fix: validate and sanitize all URL params once
                    Dim rawAppNo As String = If(securl("AppNo"), "")
                    Dim rawVisitType As String = If(securl("VisitType"), "")
                    Dim rawStatusName As String = If(securl("StatusName"), "")
                    Dim rawAllowFormID As String = If(securl("AllowFormID"), "")

                    ' AppNo: alphanumeric like V00000004010523 or numeric only
                    Dim isValidAppNo As Boolean = Not String.IsNullOrEmpty(rawAppNo) AndAlso
                                              Regex.IsMatch(rawAppNo, "^[A-Za-z]?\d+$")

                    ' VisitType: numeric only
                    Dim isValidVisitType As Boolean = Not String.IsNullOrEmpty(rawVisitType) AndAlso
                                                  Regex.IsMatch(rawVisitType, "^\d+$")

                    ' AllowFormID: numeric only
                    Dim isValidAllowFormID As Boolean = Not String.IsNullOrEmpty(rawAllowFormID) AndAlso
                                                    Regex.IsMatch(rawAllowFormID, "^\d+$")

                    ' StatusName: whitelist allowed values only
                    Dim isViewApp As Boolean = (rawStatusName = "ViewApp")
                    Dim isViewVip As Boolean = (rawStatusName = "ViewVip")

                    ' Build safe redirect URLs once — reused across all UserType branches
                    Dim safeVisitRequestUrl As String = ""
                    Dim safeVipFollowupUrl As String = ""

                    If isViewApp AndAlso isValidAppNo AndAlso isValidVisitType Then
                        safeVisitRequestUrl = New SecureUrl(
                        "../Visits/VisitRequest.aspx?Type=U" &
                        "&AppNo=" & SafeEncode(rawAppNo) &
                        "&VisitType=" & SafeEncode(rawVisitType)).ToString
                    End If

                    If isViewVip AndAlso isValidAppNo Then
                        safeVipFollowupUrl = New SecureUrl(
                        "../Vip/VisitsFollowup.aspx?AppNo=" & SafeEncode(rawAppNo)).ToString
                    End If

                    ' Helper to apply AllowFormID to session safely
                    If isValidAllowFormID Then
                        SessionVariables.LoginUser.AllowedFormsIDs = rawAllowFormID
                    End If

                    If SessionVariables.LoginUser.UserType = 2 Then
                        If Not String.IsNullOrEmpty(safeVisitRequestUrl) Then
                            Response.Redirect(safeVisitRequestUrl, False)
                        Else
                            Response.Redirect("../Visits/DashBoard.aspx", False)
                        End If

                    ElseIf SessionVariables.LoginUser.UserType = 4 Then
                        If Not String.IsNullOrEmpty(safeVisitRequestUrl) Then
                            Response.Redirect(safeVisitRequestUrl, False)
                        Else
                            Response.Redirect("../Visits/security.aspx")
                        End If

                    ElseIf SessionVariables.LoginUser.UserType = 8 Or
                       SessionVariables.LoginUser.UserType = 9 Or
                       SessionVariables.LoginUser.UserType = 10 Or
                       SessionVariables.LoginUser.UserType = 11 Then
                        If Not String.IsNullOrEmpty(safeVipFollowupUrl) Then
                            Response.Redirect(safeVipFollowupUrl, False)
                        Else
                            Response.Redirect("Default.aspx", False)
                        End If

                    Else
                        If Not String.IsNullOrEmpty(safeVisitRequestUrl) Then
                            Response.Redirect(safeVisitRequestUrl, False)
                        Else
                            Response.Redirect("Default.aspx", False)
                        End If
                    End If
                End If

            Else
                Message.Append("You do not have access to the system, please contact IT help desk for more information </br>")
                For Each email As String In Emails
                    Message.Append(Server.HtmlEncode(email) & "</br>")
                Next
                CtlCommon.ShowMessage(Me.Page, Message.ToString)
            End If

        ElseIf MessageResult.ErrorCode = -1 Then
            CtlCommon.ShowMessage(Me.Page, Server.HtmlEncode(MessageResult.ErrorMessage))

        ElseIf MessageResult.ErrorCode = -2 Then
            Message.Append("You do not have access to the system, please contact IT help desk for more information </br>")
            For Each email As String In Emails
                Message.Append(Server.HtmlEncode(email) & "</br>")
            Next
            CtlCommon.ShowMessage(Me.Page, Message.ToString)

        ElseIf MessageResult.ErrorCode = -11 Then
            Message.Append("Failed to connect to the database </br>")
            For Each email As String In Emails
                Message.Append(Server.HtmlEncode(email) & "</br>")
            Next
            CtlCommon.ShowMessage(Me.Page, Message.ToString)

        End If

    End Sub

    ' Helper: null-safe URL encode — accepts Object to handle Nothing, Date, Integer etc.
    Private Function SafeEncode(value As Object) As String
        Return Server.UrlEncode(CStr(If(value, "")))
    End Function
    'Public Function AuthenticateUser(ByVal strDomain As String, ByVal strLoginName As String, ByVal strPassword As String) As Boolean
    '    Dim blnAuthenticated As Boolean = False

    '    Try
    '        Dim dsDirectoryEntry As New DirectoryEntry("LDAP://" & strDomain, strLoginName, strPassword)
    '        Dim dsSearch As DirectorySearcher = New DirectorySearcher(dsDirectoryEntry)
    '        Dim dsResults As SearchResult
    '        dsResults = dsSearch.FindOne
    '        blnAuthenticated = True
    '    Catch ex As Exception
    '        blnAuthenticated = False
    '    End Try
    '    Return blnAuthenticated
    'End Function
    Private Function GetUserDomainName() As String
        Dim strDomain As String
        strDomain = Request.ServerVariables("LOGON_USER")
        strDomain = Mid(strDomain, 1, InStr(strDomain, "\") - 1)
        Return strDomain
    End Function

    Private Function GetUserLoginName() As String
        Dim strDomain As String = ""
        Try
            strDomain = Request.ServerVariables("LOGON_USER")
            If Not String.IsNullOrEmpty(strDomain) AndAlso strDomain.Contains("\") Then
                strDomain = strDomain.Split("\")(1)
            End If
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), "inside sso try", MethodBase.GetCurrentMethod.Name)
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), "strDomain: " & strDomain, MethodBase.GetCurrentMethod.Name)
        Return strDomain
    End Function


    Public Sub PubulateUserSession(data As DataTable)
        If data IsNot Nothing AndAlso data.Rows.Count > 0 Then

            With data.Rows(0)
                Dim user As New SYSUsers
                user.ID = .Item("ID")
                user.UsrID = (.Item("UserID"))
                user.GroupId = CInt(.Item("GroupID"))
                user.fullName = .Item("User_FullName").ToString
                user.fullNameAR = .Item("User_FullNameAr").ToString
                user.UserType = .Item("UserType")
                user.UserTypeName = .Item("UserTypeAr")
                user.UserTypeNameEn = .Item("UserTypeEn")
                user.Division = .Item("DivisionID").ToString
                user.Section = .Item("SectionID").ToString
                user.CompanyUserTypeNameEn = .Item("CompanyUserTypeEn").ToString
                user.CompanyUserTypeNameAr = .Item("CompanyUserTypeAr").ToString
                user.Division_Desc_Ar = .Item("DivisionAr").ToString
                user.Division_Desc_en = .Item("DivisionEn").ToString
                user.GroupAr = .Item("GroupAr").ToString
                user.GroupEn = .Item("GroupEn").ToString
                user.Section_Desc_Ar = .Item("SectionAr").ToString
                user.Section_Desc_en = .Item("SectionEn").ToString
                user.BuildingAr = .Item("BuildingAr").ToString
                user.BuildingEn = .Item("BuildingEn").ToString
                user.IsRbsIntegration = .Item("IsRbsIntegration").ToString
                user.IsMoiIntegration = .Item("IsMoiIntegration").ToString
                user.EnableOtherDocuments = .Item("EnableOtherDocuments").ToString

                If CBool(.Item("IsAdmin")) = True Then
                    user.Isadmin = 1
                Else
                    user.Isadmin = 0
                End If

                If IsDBNull(.Item("BulidingLogo")) = False Then
                    user.BuildingLogo = Convert.ToBase64String(.Item("BulidingLogo"))
                End If

                user.Gate = .Item("Gateid").ToString
                user.BuildingID = .Item("BuildingID").ToString
                user.FloorID = .Item("FloorID").ToString
                user.RoomID = .Item("RoomID").ToString
                user.CardNo = .Item("CardNo").ToString
                user.Active = .Item("UserStatus").ToString
                user.GroupId = .Item("GroupID").ToString
                user.TransYear = Now.DayOfYear
                user.LoginTime = Date.Now.ToString("dd/MM/yyyy hh:mm tt")
                user.CompanyGrpID = .Item("Company_GroupID").ToString
                user.UserEmail = .Item("UserEmail").ToString
                user.CompanyUserTypeID = .Item("Company_UserTypeID").ToString
                user.Extension = .Item("Extension").ToString
                user.PhoneNumber = .Item("PhoneNumber").ToString
                user.IsWatchListGlobal = .Item("IsWatchListGlobal").ToString
                user.AllowWatchListDelete = .Item("AllowWatchListDelete").ToString
                user.VipVisitType = .Item("VipVisitType").ToString
                user.Mobile = .Item("UserMobileNo").ToString
                user.UserPin = .Item("UserPin").ToString
                user.IsEvs = .Item("IsEvs").ToString
                Dim LoginToken As String = Guid.NewGuid().ToString()
                SessionVariables.LoginUser = user
                SessionVariables.LoginToken = New KeyValue(Of String, String)("LoginToken", LoginToken)
                Response.Cookies.Add(New HttpCookie("LoginToken", LoginToken))

                GetAppDetails(.Item("Company_GroupID").ToString)
            End With
        End If
    End Sub
    'Public Sub PubulateAppSetupSession(dt As DataTable)

    '    If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then


    '        With dt.Rows(0)
    '            Dim s As New SetupApp
    '            s.RecID = dt.Rows(0)("RecID").ToString
    '            s.OrgArbName = dt.Rows(0)("OrgArbName").ToString
    '            s.OrgEngName = dt.Rows(0)("OrgEngName").ToString
    '            If IsDBNull(dt.Rows(0)("OrgLogo")) = False Then
    '                s.OrgLogo = dt.Rows(0)("OrgLogo")
    '            Else
    '                s.OrgLogo = New Byte() {}
    '            End If

    '            s.DefaultVisitInterval = dt.Rows(0)("DefaultVisitInterval").ToString
    '            s.DefaultVisitTime = dt.Rows(0)("DefaultVisitTime").ToString
    '            s.DefaultGracePeriod = dt.Rows(0)("DefaultGracePeriod").ToString
    '            s.AutoCloseUnClosedVisits = dt.Rows(0)("AutoCloseUnClosedVisits").ToString
    '            s.AutoCloseTimeVisits = dt.Rows(0)("AutoCloseTimeVisits").ToString
    '            s.IntegrationWithAccessApp = dt.Rows(0)("IntegrationWithAccessApp").ToString
    '            s.UpateDateTime = dt.Rows(0)("Upate_DateTime").ToString
    '            s.UpdateUserID = dt.Rows(0)("Update_UserID").ToString
    '            s.UpdateUserFullName = dt.Rows(0)("Update_UserFullName").ToString
    '            s.StartVisitTime = dt.Rows(0)("StartVisitTime").ToString
    '            s.EndVisitTime = dt.Rows(0)("EndVisitTime").ToString

    '            SessionVariables.setupApp = s
    '        End With
    '    End If
    'End Sub

    Public Sub GetAppDetails(CompanyID As Integer)
        Try
            Dim obj As New AppSetupService.AppSetupServiceSoapClient
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As AppSetupService.MessageResultOfDataTable = obj.SetupApp_GetByCompanyID(CompanyID)
            Dim dt As DataTable = MessageResult.Data

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then


                With dt.Rows(0)
                    Dim s As New SetupApp
                    s.RecID = dt.Rows(0)("RecID").ToString
                    s.OrgArbName = dt.Rows(0)("OrgArbName").ToString
                    s.OrgEngName = dt.Rows(0)("OrgEngName").ToString
                    If IsDBNull(dt.Rows(0)("OrgLogo")) = False Then
                        s.OrgLogo = dt.Rows(0)("OrgLogo")
                    Else
                        s.OrgLogo = New Byte() {}
                    End If

                    s.DefaultVisitInterval = dt.Rows(0)("DefaultVisitInterval").ToString
                    s.DefaultVisitTime = dt.Rows(0)("DefaultVisitTime").ToString
                    s.DefaultGracePeriod = dt.Rows(0)("DefaultGracePeriod").ToString
                    s.AutoCloseUnClosedVisits = dt.Rows(0)("AutoCloseUnClosedVisits").ToString
                    s.AutoCloseTimeVisits = dt.Rows(0)("AutoCloseTimeVisits").ToString
                    s.IntegrationWithAccessApp = dt.Rows(0)("IntegrationWithAccessApp").ToString
                    s.UpateDateTime = dt.Rows(0)("Upate_DateTime").ToString
                    s.UpdateUserID = dt.Rows(0)("Update_UserID").ToString
                    s.UpdateUserFullName = dt.Rows(0)("Update_UserFullName").ToString
                    s.StartVisitTime = dt.Rows(0)("StartVisitTime").ToString
                    s.EndVisitTime = dt.Rows(0)("EndVisitTime").ToString
                    s.CutOfTime = dt.Rows(0)("CutOfTime").ToString
                    s.MultiVisit = dt.Rows(0)("MultiVisit").ToString
                    SessionVariables.setupApp = s
                End With
            End If

            'If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            '    'txtCompanyArabName.Text = dt.Rows(0)("OrgArbName").ToString
            '    'txtCompanyName.Text = dt.Rows(0)("OrgEngName").ToString
            '    txtVisitInterval.Text = dt.Rows(0)("DefaultVisitInterval").ToString
            '    txtVisitTime.Text = dt.Rows(0)("DefaultVisitTime").ToString
            '    txtGP.Text = dt.Rows(0)("DefaultGracePeriod").ToString
            '    rblAutoClose.SelectedValue = IIf(SessionVariables.setupApp.AutoCloseUnClosedVisits.ToString = "", False, SessionVariables.setupApp.AutoCloseUnClosedVisits.ToString)
            '    cvAutoClose.Enabled = IIf(SessionVariables.setupApp.AutoCloseUnClosedVisits.ToString = "", False, SessionVariables.setupApp.AutoCloseUnClosedVisits.ToString)
            '    time.DbSelectedDate = SessionVariables.setupApp.AutoCloseTimeVisits
            '    txtStartVisitHour.Text = dt.Rows(0)("StartVisitTime").ToString
            '    txtEndVisitHour.Text = dt.Rows(0)("EndVisitTime").ToString
            '    ' txtVideoPath.Text = dt.Rows(0)("OnlineVideo").ToString
            '    txtVehGraceFrom.Text = dt.Rows(0)("VECHILE_GRACE_START_TIME").ToString
            '    txtVehGraceTo.Text = dt.Rows(0)("VECHILE_GRACE_END_TIME").ToString
            '    txtCutOfTime.Text = dt.Rows(0)("CutOfTime").ToString
            'End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

End Class
