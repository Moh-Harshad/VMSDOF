<%@ WebHandler Language="VB" Class="FileDownload" %>

Imports CipherSecurity
Public Class FileDownload : Implements IHttpHandler

    Public Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest
        If Not String.IsNullOrEmpty(context.Request.QueryString("param")) Then

            Dim securl As SecureUrl = New SecureUrl(context.Request.Url.PathAndQuery)
            Dim FileType As Integer
            Dim FileName, FilePath As String

            If Not String.IsNullOrEmpty(securl("FileType").ToString) Then
                FileType = securl("FileType").ToString
            Else
                Throw New ArgumentException("No parameter specified")
                Exit Sub
            End If

            If Not String.IsNullOrEmpty(securl("FileName").ToString) Then
                FileName = securl("FileName").ToString
            End If

            If Not String.IsNullOrEmpty(securl("FilePath").ToString) Then
                FilePath = securl("FilePath").ToString
            End If


            If FileType = 1 Then
                DownloadPhisicalFile(context, FileName, FilePath)
            End If

        Else
            Throw New ArgumentException("No parameter specified")
        End If

    End Sub

    Public ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property

    Public Sub DownloadPhisicalFile(context As HttpContext, FileName As String, FilePath As String)
        context.Response.Clear()
        context.Response.Buffer = True
        context.Response.Charset = ""
        context.Response.Cache.SetCacheability(HttpCacheability.NoCache)
        context.Response.ContentType = "application/octet-stream"
        context.Response.AppendHeader("Content-Disposition", ("attachment; filename=" + FileName))
        context.Response.WriteFile(FilePath + FileName)
        context.Response.End()
    End Sub

End Class