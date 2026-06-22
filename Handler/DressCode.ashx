<%@ WebHandler Language="VB" Class="DressCode" %>

Imports CipherSecurity
Imports System.Data
Imports SmartV.UTILITIES

Public Class DressCode : Implements IHttpHandler

    Public Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest
        If Not String.IsNullOrEmpty(context.Request.QueryString("param")) Then

            Dim securl As SecureUrl = New SecureUrl(context.Request.Url.PathAndQuery)
            If Not String.IsNullOrEmpty(securl("BuildingID").ToString) Then
                Dim BuildingID As Integer = securl("BuildingID").ToString
                Dim FileID As Integer = securl("FileID").ToString

                Dim obj As New LookupService.LookupServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As LookupService.MessageResultOfLkpBuildings = obj.GetBuildingById(BuildingID)
                If MessageResult.ds IsNot Nothing AndAlso MessageResult.ds.Tables.Count > 0 Then
                    Dim dt As DataTable = MessageResult.ds.Tables(0)
                    Dim FileByte As Byte()
                    Dim FileName As String


                    context.Response.Clear()
                    context.Response.Buffer = True
                    context.Response.Charset = ""
                    context.Response.Cache.SetCacheability(HttpCacheability.NoCache)

                    If FileID = 1 Then
                        FileByte = CType(dt(0)("DressCode"), Byte())
                        FileName = "DressCode.pdf"
                        context.Response.ContentType = "pdf"
                    ElseIf FileID = 2 Then
                        FileByte = CType(dt(0)("HeaderImage"), Byte())
                        FileName = "HeaderImage.jpeg"
                        context.Response.ContentType = "image/jpeg"
                    ElseIf FileID = 3 Then
                        FileByte = CType(dt(0)("FooterImage"), Byte())
                        FileName = "FooterImage.jpeg"
                        context.Response.ContentType = "image/jpeg"
                    ElseIf FileID = 4 Then
                        FileByte = CType(dt(0)("GoogleImage"), Byte())
                        FileName = "GoogleImage.jpeg"
                        context.Response.ContentType = "image/jpeg"
                    ElseIf FileID = 5 Then
                        FileByte = CType(dt(0)("BulidingLogo"), Byte())
                        FileName = "BulidingLogo.jpeg"
                        context.Response.ContentType = "image/jpeg"
                    ElseIf FileID = 6 Then
                        FileByte = CType(dt(0)("WalletLogo"), Byte())
                        FileName = "WalletLogo.jpeg"
                        context.Response.ContentType = "image/jpeg"

                    ElseIf FileID = 7 Then
                        FileByte = CType(dt(0)("WalletLockScreenLogo"), Byte())
                        FileName = "WalletLockScreenLogo.jpeg"
                        context.Response.ContentType = "image/jpeg"
                    End If

                    context.Response.AppendHeader("Content-Disposition", "attachment; filename=" & FileName)
                    context.Response.BinaryWrite(FileByte)
                    context.Response.Flush()
                    context.Response.End()

                End If
            Else
                Throw New ArgumentException("No parameter specified")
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

End Class