<%@ WebHandler Language="VB" Class="VisitorCard" %>


Imports System.Data
Imports CipherSecurity
Imports QRCoder
Imports System.IO
Imports SmartV.UTILITIES

Public Class VisitorCard : Implements IHttpHandler

    Public Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest

        If Not String.IsNullOrEmpty(context.Request.QueryString("param")) Then

            Dim securl As SecureUrl = New SecureUrl(context.Request.Url.PathAndQuery)
            If Not String.IsNullOrEmpty(securl("VisitorID").ToString) Then
                Dim VisitorID As Long = securl("VisitorID").ToString

                Dim obj As New VisitorService.VisitorServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResultPrint As VisitorService.MessageResultOfVisitorsDetails = obj.VisitorPrint(VisitorID)
                If MessageResultPrint.Data IsNot Nothing AndAlso MessageResultPrint.Data.Rows.Count > 0 Then
                    Dim dt As DataTable = MessageResultPrint.Data
                    PrintVisitorCard(dt(0)("VisitorCardTemplate").ToString, dt(0)("VisitorName").ToString, dt(0)("HostName").ToString, dt(0)("CompanyName").ToString, dt(0)("FloorName").ToString, CDate(dt(0)("VisitDate").ToString).ToString("dd-MM-yyyy"), CDate(dt(0)("Appt_ArrivalTime").ToString).ToString("HH:mm"), CDate(dt(0)("Appt_DepartureTime").ToString).ToString("HH:mm"), dt(0)("QRID").ToString, context)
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

    Public Sub PrintVisitorCard(Content As String, VisitorName As String, HostName As String, CompanyName As String, FloorName As String, VisitDate As String, FromTime As String, ToTime As String, QRID As String, context As HttpContext)
        'If Not String.IsNullOrEmpty(Content) Then
        '    Content = Content.Replace("[VisitorName]", VisitorName)
        '    Content = Content.Replace("[CompanyName]", CompanyName)
        '    Content = Content.Replace("[HostName]", HostName)
        '    Content = Content.Replace("[FloorName]", FloorName)
        '    Content = Content.Replace("[FromTime]", FromTime)
        '    Content = Content.Replace("[ToTime]", ToTime)
        '    Content = Content.Replace("[VisitorQR]", QRID)
        '    Content = Content.Replace("[VisitDate]", VisitDate)
        '    Content = Content.Replace("[QRImage]", "data:image/png;base64," + GenerateQr(QRID))

        '    Dim converter As New HtmlToPdf()
        '    converter.Options.ViewerPreferences.CenterWindow = False
        '    converter.Options.ViewerPreferences.DisplayDocTitle = False
        '    converter.Options.ViewerPreferences.FitWindow = True
        '    converter.Options.ViewerPreferences.HideMenuBar = True
        '    converter.Options.ViewerPreferences.HideToolbar = True
        '    converter.Options.ViewerPreferences.HideWindowUI = True
        '    converter.Options.ExternalLinksEnabled = False

        '    converter.Options.ViewerPreferences.PageLayout = PdfViewerPageLayout.OneColumn
        '    converter.Options.ViewerPreferences.PageMode = PdfViewerPageMode.FullScreen
        '    converter.Options.ViewerPreferences.NonFullScreenPageMode = PdfViewerFullScreenExitMode.UseNone

        '    converter.Options.PdfPageSize = PdfPageSize.Custom
        '    converter.Options.PdfStandard = PdfStandard.Full
        '    converter.Options.WebPageWidth = 250
        '    converter.Options.WebPageHeight = 300
        '    converter.Options.WebPageFixedSize = True
        '    converter.Options.MarginLeft = 0
        '    converter.Options.MarginRight = 0
        '    converter.Options.MarginTop = 0
        '    converter.Options.MarginBottom = 0
        '    converter.Options.DisplayHeader = False
        '    converter.Options.DisplayFooter = False
        '    converter.Options.PdfPageCustomSize = New Drawing.SizeF(180, 250)

        '    Dim Doc As PdfDocument = converter.ConvertHtmlString(Content)

        '    'Doc.Save(context.Response, True, QRID & ".pdf")

        '    context.Current.Response.Clear()
        '    Using MS As New MemoryStream(Doc.Save())
        '        context.Current.Response.ContentType = "application/pdf"
        '        context.Current.Response.AddHeader("content-disposition", "attachment;filename=" & QRID & ".pdf")
        '        context.Current.Response.Buffer = True
        '        MS.WriteTo(context.Current.Response.OutputStream)
        '        context.Current.Response.End()
        '    End Using

        'End If
    End Sub

    Public Function GenerateQr(QRID As Integer) As String
        Dim base64Data As String = ""
        Using ms As New MemoryStream
            Using qrGenerator As New QRCodeGenerator
                Dim qrCodeData As QRCodeData = qrGenerator.CreateQrCode("A_CD:#" & QRID & "#", QRCodeGenerator.ECCLevel.Q)
                Using qrCode As New QRCoder.QRCode(qrCodeData)
                    Dim qrCodeImage As Drawing.Bitmap = qrCode.GetGraphic(5)
                    qrCodeImage.Save(ms, Drawing.Imaging.ImageFormat.Png)
                    base64Data = Convert.ToBase64String(ms.ToArray())
                End Using
            End Using
        End Using
        Return base64Data

    End Function
End Class