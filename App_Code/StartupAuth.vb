Imports System
Imports System.Collections.Generic
Imports System.Configuration
Imports System.Globalization
Imports System.Linq
Imports System.Web
Imports Owin
Imports Microsoft.Owin.Security
Imports Microsoft.Owin.Security.Cookies
Imports Microsoft.Owin.Security.WsFederation
Imports Microsoft.Owin.Extensions

Namespace ADFSUAT452
    Partial Public Class Startup
        Private Shared realm As String = ConfigurationManager.AppSettings("ida:Wtrealm")
        Private Shared adfsMetadata As String = ConfigurationManager.AppSettings("ida:ADFSMetadata")

        Public Sub ConfigureAuth(ByVal app As IAppBuilder)
            app.SetDefaultSignInAsAuthenticationType(CookieAuthenticationDefaults.AuthenticationType)
            app.UseCookieAuthentication(New CookieAuthenticationOptions())
            app.UseWsFederationAuthentication(New WsFederationAuthenticationOptions With {
                .Wtrealm = realm,
                .MetadataAddress = adfsMetadata
            })
            app.UseStageMarker(PipelineStage.Authenticate)
        End Sub
    End Class
End Namespace
