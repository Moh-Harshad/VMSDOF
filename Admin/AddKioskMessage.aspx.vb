
Imports System.Data
Imports System.Reflection
Imports CipherSecurity
Imports SmartV.UTILITIES

Partial Class Admin_AddKioskMessage
    Inherits BilingualPage


    Public Property MainId() As Integer
        Get
            Return ViewState("MainId")
        End Get
        Set(ByVal value As Integer)
            ViewState("MainId") = value
        End Set
    End Property

    Public Property CompanyID() As Integer
        Get
            Return ViewState("CompanyID")
        End Get
        Set(ByVal value As Integer)
            ViewState("CompanyID") = value
        End Set
    End Property

    Public Property Lang As Integer
        Set(value As Integer)
            ViewState("Lang") = value
        End Set
        Get
            Return ViewState("Lang")
        End Get
    End Property

    Private Sub LoadDataDetails()
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfKioskMessage = obj.KioskMessages_GetByMessageID(MainId, CompanyID)
            Dim dt As DataTable = MessageResult.Data
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then


                txtTitleEn.Text = dt.Rows(0)("TitleEn").ToString
                txtTitleAr.Text = dt.Rows(0)("TitleAr").ToString
                txtContentEn.Content = dt.Rows(0)("ContentEn").ToString
                txtContentAr.Content = dt.Rows(0)("ContentAr").ToString

            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim formID As String = "270"

            If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
                Response.Redirect("~/default/Logout.aspx")
            End If

            If SessionVariables.CultureInfo.Value = "en-US" Then
                PageHeader1.HeaderText = "Define Kiosk Messages-Add/View"
                Lang = 0
            Else
                Lang = 1
                PageHeader1.HeaderText = "تعريف رسائل الخدمة الذاتية-إضافة/تعديل"
            End If

            Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
            If securl("MessageID") <> "" Then
                MainId = securl("MessageID")
                CompanyID = securl("CompanyID")

                LoadDataDetails()
            End If
        End If
    End Sub



    Protected Sub imgSave_Click(sender As Object, e As System.EventArgs) Handles imgSave.Click
        Try
            Dim obj As New LookupService.KioskMessage
            With obj
                .KioskMessageID = MainId
                .CompanyID = CompanyID
                .TitleEn = txtTitleEn.Text
                .TitleAr = txtTitleAr.Text
                .ContentEn = txtContentEn.Text
                .ContentAr = txtContentAr.Text
            End With

            Dim obj1 As New LookupService.LookupServiceSoapClient()

            obj1.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj1.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfKioskMessage = obj1.KioskMessages_Save(obj)
            If MessageResult.ErrorCode = 0 Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.SavingSuccessEn, Messages.SavingSuccessAr), Messages.success, Me)

            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.SavingErrorEn, Messages.SavingErrorAr), Messages.err, Me)
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

End Class
