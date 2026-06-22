Imports System
Imports System.Configuration
Imports System.Threading.Tasks
Imports Microsoft.Owin
Imports Microsoft.Owin.Security.WsFederation
Imports Owin
Imports System.IO
Imports System.Reflection
Imports System.Threading
Imports System.Net
Imports Microsoft.Owin.Extensions
Imports Microsoft.Owin.Security
Imports Microsoft.Owin.Security.Cookies
Imports SmartV.UTILITIES

Namespace ADFSUAT452
    Partial Class Startup
        Private Shared m_exePath As String = String.Empty

        Public Sub Configuration(ByVal app As IAppBuilder)
            Try
                CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), "Startup class start", MethodBase.GetCurrentMethod.Name)
                CertificatePolicy()
                ConfigureAuth(app)
            Catch ex As Exception
                CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.ToString, MethodBase.GetCurrentMethod.Name)
            End Try
        End Sub

        Private Shared Sub CertificatePolicy()
            ServicePointManager.Expect100Continue = True
            ServicePointManager.DefaultConnectionLimit = 9999
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls Or SecurityProtocolType.Tls11 Or SecurityProtocolType.Tls12 Or SecurityProtocolType.Ssl3
        End Sub

        Private Function ValidateRemoteCertificate(ByVal sender As Object, ByVal certificate As System.Security.Cryptography.X509Certificates.X509Certificate, ByVal chain As System.Security.Cryptography.X509Certificates.X509Chain, ByVal PolicyErrors As SslPolicyErrors) As Boolean
            Return True
        End Function


    End Class
End Namespace
