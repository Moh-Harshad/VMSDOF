<%@ WebHandler Language="VB" Class="VisitorAttach" %>

Imports System.IO
Imports CipherSecurity

Public Class VisitorAttach : Implements IHttpHandler

    Public Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest
        Dim securl As SecureUrl = New SecureUrl(context.Request.Url.PathAndQuery)
        Dim filename As String = securl("FileName")
        Dim filepath As String = securl("FilePath")
        Dim Lang As String = securl("Lang")

        Dim file As New FileInfo(String.Concat(filepath)) '& filename
        If file.Exists Then
            context.Response.ClearContent()
            context.Response.AddHeader("Content-Disposition", "attachment; filename=" & file.Name)
            context.Response.AddHeader("Content-Length", file.Length.ToString())
            Dim extension As String() = filename.Split(New Char() {"."})
            Dim ext As String = extension(1)
            context.Response.ContentType = ext
            context.Response.TransmitFile(file.FullName)
            HttpContext.Current.ApplicationInstance.CompleteRequest()
        Else
            HttpContext.Current.Response.ContentType = "text/plain"
            If Lang = "en-US" Then
                context.Response.Write("The File does not exist")
            Else
                context.Response.Write("الملف غير موجود")
            End If
        End If
    End Sub

    Public ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property

End Class