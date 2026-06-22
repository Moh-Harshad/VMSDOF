Imports SmartV.UTILITIES
Imports System.Data
Imports QRCoder
Imports System.Drawing
Imports System.IO
Imports System.Drawing.Imaging
Imports System.Reflection
Imports CipherSecurity

Partial Class Visits_CardPrint
    Inherits System.Web.UI.Page
    Public Property VisitorID As Long
        Set(value As Long)
            ViewState("VisitorID") = value
        End Set
        Get
            Return ViewState("VisitorID")
        End Get
    End Property

    Protected Sub Visits_CardPrint_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Try

                Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
                If Not String.IsNullOrEmpty(securl("VisitorID")) Then
                    VisitorID = securl("VisitorID")
                    Visitor_GetDataForPrint()
                End If

            Catch ex As Exception
                CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            End Try
        End If

    End Sub


    Public Sub Visitor_GetDataForPrint()
        Try
            Dim obj As New VisitorService.VisitorServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResultPrint As VisitorService.MessageResultOfVisitorsDetails = obj.VisitorPrint(VisitorID)
            If MessageResultPrint.Data IsNot Nothing AndAlso MessageResultPrint.Data.Rows.Count > 0 Then
                Dim dt As DataTable = MessageResultPrint.Data
                lblPrintVisitorName.Text = dt(0)("VisitorName").ToString
                lblPrintHost.Text = dt(0)("HostName").ToString
                lblPrintCompany.Text = dt(0)("CompanyName").ToString
                lblPrintFloor.Text = dt(0)("FloorName").ToString
                lblPrintVisitDate.Text = CDate(dt(0)("VisitDate").ToString).ToString("dd-MM-yyyy")
                lblPrintVisitTimeFrom.Text = CDate(dt(0)("Appt_ArrivalTime").ToString).ToString("HH:mm")
                lblPrintVisitTimeTo.Text = CDate(dt(0)("Appt_DepartureTime").ToString).ToString("HH:mm")
                'lblPrintVisitorID.Text = dt(0)("QRID").ToString
                imgQR.ImageUrl = "data:image/png;base64," + New Helper().GenerateQr(VisitorID, dt(0)("QRID").ToString)
                lblGroupNameAr.Text = dt(0)("GroupNameAr").ToString
                lblGroupNameEn.Text = dt(0)("GroupNameEn").ToString
                If Not IsDBNull(dt(0)("HeaderImage")) Then
                    imgClient.ImageUrl = "data:image/jpeg;base64," & Convert.ToBase64String(dt(0)("HeaderImage"))
                End If
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
End Class
