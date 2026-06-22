Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports SmartV.UTILITIES
Imports System.Reflection
Imports System.Xml

' To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line.
<System.Web.Script.Services.ScriptService()> _
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Public Class AutoComplete
    Inherits System.Web.Services.WebService

    <WebMethod()>
    Public Function HostSearch(HostName As String, ByVal AdnocGroupID As Integer, SectionID As Integer, DivisionID As Integer, UserID As Integer, Lang As Integer) As String
        Dim Result As String = ""
        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfKeyValue = obj.HostSearch(HostName, AdnocGroupID, SectionID, DivisionID, UserID, Lang)
            Result = Newtonsoft.Json.JsonConvert.SerializeObject(MessageResult.list.ToArray)

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
        Return Result

    End Function

    <WebMethod()>
    Public Function EmployeeSearch(HostName As String, ByVal AdnocGroupID As Integer, SectionID As Integer, DivisionID As Integer) As String
        Dim Result As String = ""
        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfKeyValue = obj.EmployeeSearch(HostName, AdnocGroupID, SectionID, DivisionID)
            Result = Newtonsoft.Json.JsonConvert.SerializeObject(MessageResult.list.ToArray)

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
        Return Result

    End Function

    <WebMethod()>
    Public Function VisitorSearch(VisitorEmail As String, ByVal LangID As Integer, ByVal VisitorType As Integer, MobileNo As String, HostID As Integer, AdnocGroupID As Integer, UserType As Integer) As String
        Dim Result As String = ""
        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfVisitorsBook = obj.VisitorSearch(VisitorEmail, LangID, VisitorType, MobileNo, HostID, AdnocGroupID, UserType)

            Result = Newtonsoft.Json.JsonConvert.SerializeObject(MessageResult.list.ToArray, Formatting.Indented,
                                                            New Newtonsoft.Json.JsonSerializerSettings With
                                                            {.DateFormatHandling = Newtonsoft.Json.DateFormatHandling.IsoDateFormat,
                                                            .DateFormatString = "yyyy-MM-dd hh:mm:ss"
                                                            })

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
        Return Result

    End Function

    <WebMethod(EnableSession:=True)>
    Public Function VisitorSearchByEmail(VisitorEmail As String, Lang As Integer) As String
        Dim UserID As Integer = SessionVariables.LoginUser.ID

        Dim Result As String = ""
        Try
            Dim obj As New VisitorService.VisitorServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As VisitorService.MessageResultOfVisitorsBook = obj.VisitorSearchByEmail(VisitorEmail, UserID, Lang)

            Result = Newtonsoft.Json.JsonConvert.SerializeObject(MessageReult.list, Formatting.Indented,
                                                            New Newtonsoft.Json.JsonSerializerSettings With
                                                            {.DateFormatHandling = Newtonsoft.Json.DateFormatHandling.IsoDateFormat,
                                                            .DateFormatString = "yyyy-MM-dd hh:mm:ss"
                                                            })

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
        Return Result

    End Function

    <WebMethod()>
    Public Function TemporaryAccess_EmployeeSearch(EmployeeName As String, AdnocGroupID As Integer) As String
        Dim Result As String = ""
        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfKeyValue = obj.TemporaryAccess_EmployeeSearch(EmployeeName, AdnocGroupID)
            Result = Newtonsoft.Json.JsonConvert.SerializeObject(MessageResult.Data)

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
        Return Result

    End Function
    <WebMethod()>
    Public Function TemporaryAccess_EmployeeSearchByEmpID(EmployeeID As String, AdnocGroupID As Integer) As String
        Dim Result As String = ""
        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfKeyValue = obj.TemporaryAccess_EmployeeSearchByEmpID(EmployeeID, AdnocGroupID)
            Result = Newtonsoft.Json.JsonConvert.SerializeObject(MessageResult.Data)

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
        Return Result

    End Function
End Class