
Imports System.Threading
Imports System.Globalization
Imports SmartV.UTILITIES

Public Class MySettings

    Shared conString As String
    'Shared objDecrypt As New Decryption

    'Public Shared ReadOnly Property ConnectionString() As String
    '    Get
    '        ConnectionString = objDecrypt.decrypt_connstring(System.Configuration.ConfigurationSettings.AppSettings("ConnectionString").ToString)
    '    End Get
    'End Property


    Public Shared ReadOnly Property SigFormsPath() As String
        Get
            If ConfigurationManager.AppSettings("UploadPathSigForms").ToString.EndsWith("\") Then
                SigFormsPath = ConfigurationManager.AppSettings("UploadPathSigForms").ToString
            Else
                SigFormsPath = ConfigurationManager.AppSettings("UploadPathSigForms").ToString & "\"
            End If
        End Get
    End Property



    Public Shared ReadOnly Property DocumentPath() As String
        Get
            If ConfigurationManager.AppSettings("DocumentPath").ToString.EndsWith("\") Then
                DocumentPath = ConfigurationManager.AppSettings("DocumentPath").ToString
            Else
                DocumentPath = ConfigurationManager.AppSettings("DocumentPath").ToString & "\"
            End If
        End Get
    End Property

    Public Shared ReadOnly Property DocFolderName() As String
        Get
            If ConfigurationManager.AppSettings("DocFolderName").ToString.EndsWith("\") Then
                DocFolderName = ConfigurationManager.AppSettings("DocFolderName").ToString
            Else
                DocFolderName = ConfigurationManager.AppSettings("DocFolderName").ToString & "\"
            End If
        End Get
    End Property


#Region "Methods"

    'Public Shared Sub SetCulture(ByRef CurrentThrd As Thread)

    '    CurrentThrd.CurrentCulture = New CultureInfo(SessionVariables.CultureInfo.Value)
    '    CurrentThrd.CurrentUICulture = New CultureInfo(SessionVariables.CultureInfo.Value)

    'End Sub

    Public Shared Function getCulture() As String

        Return SessionVariables.CultureInfo.Value.Substring(0, 2).ToUpper()

    End Function

#End Region

    Public Function CookieCreate(Lang As String) As HttpCookie
        Dim cookieText As Byte() = Encoding.UTF8.GetBytes(Lang)
        Dim encryptedValue As String = MachineKey.Encode(cookieText, MachineKeyProtection.All)

        Dim DofVmsCookies As New HttpCookie("DofVmsCookies")
        DofVmsCookies.Values.Add("DofLang", encryptedValue)
        'DofVmsCookies.Expires = DateTime.MaxValue
        HttpContext.Current.Response.Cookies.Add(DofVmsCookies)
        Return DofVmsCookies
    End Function
    Public Sub CookieRead()
        Dim DofVmsCookies As HttpCookie = HttpContext.Current.Request.Cookies("DofVmsCookies")

        Try
            If DofVmsCookies Is Nothing Then
                DofVmsCookies = CookieCreate("en-US")
            End If

        Catch ex As Exception
            DofVmsCookies = CookieCreate("en-US")

        Finally
            If SessionVariables.CultureInfo Is Nothing Then
                Try
                    Dim Lang As String = Encoding.UTF8.GetString(MachineKey.Decode(DofVmsCookies.Values("DofLang").ToString, MachineKeyProtection.All))
                    SessionVariables.CultureInfo = New KeyValue(Of String, String)("CultureInfo", Lang)
                Catch ex As Exception

                End Try

            End If
        End Try

    End Sub
End Class
