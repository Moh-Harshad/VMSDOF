Imports System.Data
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.IO
Imports System.Reflection
Imports System.Web.Script.Serialization
Imports Microsoft.VisualBasic
Imports QRCoder
Imports Saplin.Controls
Imports SmartV.UTILITIES
Imports Telerik.Web.UI

Public Class Helper
    Public Shared Sub EmptyControls(parent As Control)
        For Each c As Control In parent.Controls
            If c.[GetType]() = GetType(TextBox) Then
                DirectCast(c, TextBox).Text = String.Empty

            ElseIf c.[GetType]() = GetType(CheckBox) Then
                DirectCast(c, CheckBox).Checked = False

            ElseIf c.[GetType]() = GetType(DropDownList) Then
                DirectCast(c, DropDownList).SelectedIndex = 0

            ElseIf c.[GetType]() = GetType(HiddenField) Then
                DirectCast(c, HiddenField).Value = ""

            ElseIf c.[GetType]() = GetType(RadDatePicker) Then
                DirectCast(c, RadDatePicker).DbSelectedDate = ""

            ElseIf c.HasControls() Then
                EmptyControls(c)
            End If
        Next
    End Sub

    Public Shared Sub EnableControls(parent As Control, enable As Boolean)
        For Each c As Control In parent.Controls
            If c.[GetType]() = GetType(TextBox) Then
                DirectCast(c, TextBox).Enabled = enable

            ElseIf c.[GetType]() = GetType(CheckBox) Then
                DirectCast(c, CheckBox).Enabled = enable

            ElseIf c.[GetType]() = GetType(DropDownList) Then
                DirectCast(c, DropDownList).Enabled = enable


            ElseIf c.[GetType]() = GetType(RadDatePicker) Then
                DirectCast(c, RadDatePicker).Enabled = enable

            ElseIf c.[GetType]() = GetType(Button) Then
                DirectCast(c, Button).Enabled = enable

            ElseIf c.[GetType]() = GetType(ImageButton) Then
                DirectCast(c, ImageButton).Enabled = enable

            ElseIf c.[GetType]() = GetType(DropDownCheckBoxes) Then
                DirectCast(c, DropDownCheckBoxes).Enabled = enable

            ElseIf c.HasControls() Then
                EnableControls(c, enable)
            End If
        Next
    End Sub

    Public Shared Sub ClearContents(control As Control)
        For i As Integer = 0 To HttpContext.Current.Session.Keys.Count - 1
            If HttpContext.Current.Session.Keys(i).Contains(control.ClientID) Then
                HttpContext.Current.Session.Remove(HttpContext.Current.Session.Keys(i))
                Exit For
            End If
        Next
    End Sub

    Shared Function GetDataTableFromStoredProc(PlateCategory_All As String, parameters As Dictionary(Of String, Object)) As Data.DataTable
        Throw New NotImplementedException
    End Function


    Public Sub AccessControlIntegration(IsIntegrationByAppNo As Integer, AppNo As String, AppSourceID As Integer, VisitorID As Int64, IsVipVisit As Integer)
        Try

            Dim obj As New VisitorService.VisitorServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            If IsVipVisit = 1 Then
                Dim MessageResult As VisitorService.MessageResultOfVisitorsDetails = obj.VipAccessControlIntegrationSVC_ByVisitorID(VisitorID, AppSourceID)
            Else
                If IsIntegrationByAppNo = 1 Then
                    Dim MessageResult As VisitorService.MessageResultOfVisitorsDetails = obj.AccessControlIntegrationSVC_Save(AppNo, AppSourceID)
                Else
                    Dim MessageResult As VisitorService.MessageResultOfVisitorsDetails = obj.AccessControlIntegrationSVC_ByVisitorID(VisitorID, AppSourceID)
                End If
            End If


        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

        'Insert to dna
    End Sub

    Public Function PopulatePager(ByVal recordCount As Integer, PageSize As Integer, PageIndex As Integer) As List(Of ListItem)
        Dim dblPageCount As Double = CDbl((CDec(recordCount) / CDec(PageSize)))
        Dim pageCount As Integer = CInt(Math.Ceiling(dblPageCount))
        Dim pages As List(Of ListItem) = New List(Of ListItem)()

        If pageCount > 0 Then
            pages.Add(New ListItem(Resources.Strings.First, "1", PageIndex > 1))

            If PageIndex <> 1 Then
                pages.Add(New ListItem(Resources.Strings.Previous, (PageIndex - 1).ToString()))
            End If

            If pageCount < 4 Then

                For i As Integer = 1 To pageCount
                    pages.Add(New ListItem(i.ToString(), i.ToString(), i <> PageIndex))
                Next
            ElseIf PageIndex < 4 Then

                For i As Integer = 1 To 4
                    pages.Add(New ListItem(i.ToString(), i.ToString(), i <> PageIndex))
                Next

                pages.Add(New ListItem("...", (PageIndex).ToString(), False))
            ElseIf PageIndex > pageCount - 4 Then
                pages.Add(New ListItem("...", (PageIndex).ToString(), False))

                For i As Integer = PageIndex - 1 To pageCount
                    pages.Add(New ListItem(i.ToString(), i.ToString(), i <> PageIndex))
                Next
            Else
                pages.Add(New ListItem("...", (PageIndex).ToString(), False))

                For i As Integer = PageIndex - 2 To PageIndex + 2
                    pages.Add(New ListItem(i.ToString(), i.ToString(), i <> PageIndex))
                Next

                pages.Add(New ListItem("...", (PageIndex).ToString(), False))
            End If

            If PageIndex <> pageCount Then
                pages.Add(New ListItem(Resources.Strings.Next, (PageIndex + 1).ToString()))
            End If

            pages.Add(New ListItem(Resources.Strings.Last, pageCount.ToString(), PageIndex < pageCount))
        End If

        'rptPager.DataSource = pages
        'rptPager.DataBind()

        Return pages
    End Function

    Public Function GenerateQr(VisitorID As Integer, QRID As Integer) As String
        Dim NewQr As Long = QRID
        Dim qrGenerator As QRCodeGenerator = New QRCodeGenerator
        Dim qrCodeData As QRCodeData = qrGenerator.CreateQrCode(NewQr, QRCodeGenerator.ECCLevel.Q)
        Dim qrCode As QRCoder.QRCode = New QRCoder.QRCode(qrCodeData)
        Dim qrCodeImage As Bitmap = qrCode.GetGraphic(20, Color.Black, Color.White, False)
        'Dim cropped As Bitmap = CropWhiteSpace(qrCodeImage)
        Dim ms As New MemoryStream
        qrCodeImage.Save(ms, ImageFormat.Png)
        Dim base64Data As String = Convert.ToBase64String(ms.ToArray())
        Return base64Data
    End Function

    Public Function ConvertToLong(ByVal value As Long) As Long
        Dim hex As String = String.Format("{0:x}", value)

        If hex.Length Mod 2 = 1 Then
            hex = "0" & hex
        End If

        If hex.Length > 8 Then
            hex = hex.Substring(0, 8)
        End If

        hex = inverse(hex)
        Dim answer2 As Long = Convert.ToInt64(hex, 16)
        Return answer2
    End Function

    Public Function inverse(ByVal num As String) As String
        Dim list As List(Of String) = New List(Of String)(num.Length / 2)

        While num.Length <> 0
            Dim part As String = num.Substring(0, 2)
            list.Add(part)
            num = num.Substring(2)
        End While

        Dim result As String = ""

        For Each item In list
            result = item & result
        Next

        Return result
    End Function

    Public Function CheckHostAvailability(HostUniqueID As String, VisitStartDate As DateTime, VisitEndDate As DateTime) As DataTable
        Dim dt As DataTable = Nothing
        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.Host_CheckAvailability(HostUniqueID, VisitStartDate, VisitEndDate)
            dt = MessageResult.Data
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
        Return dt
    End Function

    Public Function CropWhiteSpace(ByVal bmp As Bitmap) As Bitmap
        Dim w As Integer = bmp.Width
        Dim h As Integer = bmp.Height
        Dim white As Integer = &HFFFFFF
        Dim allWhiteRow As Func(Of Integer, Boolean) = Function(r)

                                                           For i As Integer = 0 To w - 1
                                                               If (bmp.GetPixel(i, r).ToArgb() And white) <> white Then Return False
                                                           Next

                                                           Return True
                                                       End Function

        Dim allWhiteColumn As Func(Of Integer, Boolean) = Function(c)

                                                              For i As Integer = 0 To h - 1
                                                                  If (bmp.GetPixel(c, i).ToArgb() And white) <> white Then Return False
                                                              Next

                                                              Return True
                                                          End Function

        Dim topmost As Integer = 0

        For row As Integer = 0 To h - 1
            If Not allWhiteRow(row) Then Exit For
            topmost = row
        Next

        Dim bottommost As Integer = 0

        For row As Integer = h - 1 To 0
            If Not allWhiteRow(row) Then Exit For
            bottommost = row
        Next

        Dim leftmost As Integer = 0, rightmost As Integer = 0

        For col As Integer = 0 To w - 1
            If Not allWhiteColumn(col) Then Exit For
            leftmost = col
        Next

        For col As Integer = w - 1 To 0
            If Not allWhiteColumn(col) Then Exit For
            rightmost = col
        Next

        If rightmost = 0 Then rightmost = w
        If bottommost = 0 Then bottommost = h
        Dim croppedWidth As Integer = rightmost - leftmost
        Dim croppedHeight As Integer = bottommost - topmost

        If croppedWidth = 0 Then
            leftmost = 0
            croppedWidth = w
        End If

        If croppedHeight = 0 Then
            topmost = 0
            croppedHeight = h
        End If

        Try
            Dim target = New Bitmap(croppedWidth, croppedHeight)

            Using g As Graphics = Graphics.FromImage(target)
                g.DrawImage(bmp, New RectangleF(0, 0, croppedWidth, croppedHeight), New RectangleF(leftmost, topmost, croppedWidth, croppedHeight), GraphicsUnit.Pixel)
            End Using

            Return target
        Catch ex As Exception
            Throw New Exception(String.Format("Values are topmost={0} btm={1} left={2} right={3} croppedWidth={4} croppedHeight={5}", topmost, bottommost, leftmost, rightmost, croppedWidth, croppedHeight), ex)
        End Try
    End Function
End Class
