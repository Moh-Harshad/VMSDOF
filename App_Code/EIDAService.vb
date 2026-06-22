Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Web.Script.Serialization
Imports System.Data
Imports System.IO
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq
Imports SmartV.UTILITIES

' To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line.
<System.Web.Script.Services.ScriptService()>
<WebService(Namespace:="http://tempuri.org/")>
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)>
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Public Class EIDAService
    Inherits System.Web.Services.WebService



    <WebMethod()>
    Public Function GatNationalityByNatCode(NatCode As String) As String
        Dim obj As New LookupService.LookupServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageReult As LookupService.MessageResultOfLkpNationality = obj.Nationality_GetByNatCode(NatCode)
        Dim dt As DataTable = MessageReult.Data
        Dim Nat As String = JsonConvert.SerializeObject(dt)
        Return Nat
    End Function

    <WebMethod()>
    Public Sub SaveEIDAData(obj As String)
        ' Dim eida As EIDAData = JsonConvert.DeserializeObject(Of EIDAData)(obj)

        Dim obj1 As New VisitorService.VisitorServiceSoapClient()

        obj1.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj1.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageReult As VisitorService.MessageResultOfEIDAData = obj1.Visitors_EidaSave2(obj, 1)

    End Sub
End Class