
Imports System.Runtime.Serialization
Imports SmartV.Security

Namespace SmartV.UTILITIES

    <Serializable>
    Public NotInheritable Class SessionVariables
        Implements ISerializable
#Region "Properties"

        Dim GlobName As String
        Dim GlobValue As String
        Public Shared Property CultureInfo() As KeyValue(Of String, String)
            Get
                Return System.Web.HttpContext.Current.Session("CultureInfo")
            End Get
            Set(ByVal value As KeyValue(Of String, String))
                System.Web.HttpContext.Current.Session("CultureInfo") = value

            End Set
        End Property

        Public Shared Property LoginUser() As SYSUsers
            Get
                Return System.Web.HttpContext.Current.Session("LoginUser")
            End Get
            Set(ByVal value As SYSUsers)
                System.Web.HttpContext.Current.Session("LoginUser") = value
            End Set
        End Property

        Public Shared Property setupApp() As SetupApp
            Get
                Return System.Web.HttpContext.Current.Session("SetupApp")
            End Get
            Set(ByVal value As SetupApp)
                System.Web.HttpContext.Current.Session("SetupApp") = value
            End Set
        End Property

        Public Shared Property DressCode() As KeyValue(Of String, Byte())
            Get
                Return System.Web.HttpContext.Current.Session("DressCode")
            End Get
            Set(ByVal value As KeyValue(Of String, Byte()))
                System.Web.HttpContext.Current.Session("DressCode") = value
            End Set
        End Property

        Public Shared Property LoginToken() As KeyValue(Of String, String)
            Get
                Return System.Web.HttpContext.Current.Session("LoginToken")
            End Get
            Set(ByVal value As KeyValue(Of String, String))
                System.Web.HttpContext.Current.Session("LoginToken") = value

            End Set
        End Property
        Public Shared Property HeaderImage() As KeyValue(Of String, Byte())
            Get
                Return System.Web.HttpContext.Current.Session("HeaderImage")
            End Get
            Set(ByVal value As KeyValue(Of String, Byte()))
                System.Web.HttpContext.Current.Session("HeaderImage") = value
            End Set
        End Property
        Public Shared Property FooterImage() As KeyValue(Of String, Byte())
            Get
                Return System.Web.HttpContext.Current.Session("FooterImage")
            End Get
            Set(ByVal value As KeyValue(Of String, Byte()))
                System.Web.HttpContext.Current.Session("FooterImage") = value
            End Set
        End Property
        Public Shared Property GoogleImage() As KeyValue(Of String, Byte())
            Get
                Return System.Web.HttpContext.Current.Session("GoogleImage")
            End Get
            Set(ByVal value As KeyValue(Of String, Byte()))
                System.Web.HttpContext.Current.Session("GoogleImage") = value
            End Set
        End Property
        Public Shared Property BulidingLogo() As KeyValue(Of String, Byte())
            Get
                Return System.Web.HttpContext.Current.Session("BulidingLogo")
            End Get
            Set(ByVal value As KeyValue(Of String, Byte()))
                System.Web.HttpContext.Current.Session("BulidingLogo") = value
            End Set
        End Property
        Public Shared Property WalletLogo() As KeyValue(Of String, Byte())
            Get
                Return System.Web.HttpContext.Current.Session("WalletLogo")
            End Get
            Set(ByVal value As KeyValue(Of String, Byte()))
                System.Web.HttpContext.Current.Session("WalletLogo") = value
            End Set
        End Property

        Public Shared Property WalletLockScreenLogo() As KeyValue(Of String, Byte())
            Get
                Return System.Web.HttpContext.Current.Session("WalletLockScreenLogo")
            End Get
            Set(ByVal value As KeyValue(Of String, Byte()))
                System.Web.HttpContext.Current.Session("WalletLockScreenLogo") = value
            End Set
        End Property

        Public Shared Property WatchListAttachment() As KeyValue(Of String, Byte())
            Get
                Return System.Web.HttpContext.Current.Session("WatchListAttachment")
            End Get
            Set(ByVal value As KeyValue(Of String, Byte()))
                System.Web.HttpContext.Current.Session("WatchListAttachment") = value
            End Set
        End Property

#End Region

        Shared Property LoginTime As Object

        Public Sub GetObjectData(info As SerializationInfo, context As StreamingContext) Implements ISerializable.GetObjectData
            Throw New NotImplementedException()
        End Sub
    End Class
End Namespace

