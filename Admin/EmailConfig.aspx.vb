Imports System.Data

Imports SmartV.UTILITIES

Partial Class Admin_AddColor
    Inherits BilingualPage
#Region "Declrations"
    Private objEmailconfigBLL As LookupService.EmailconfigBLL
    Dim lang As Integer
#End Region
#Region "Properties"
    Private Property Data() As DataTable
        Get
            Return ViewState("dt")
        End Get
        Set(ByVal value As DataTable)
            ViewState("dt") = value
        End Set
    End Property
#End Region
#Region "Methods & Functions"
    Private Sub LoadDataDetails()
        Dim obj As New LookupService.LookupServiceSoapClient()
        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As LookupService.MessageResultOfDataTable = obj.GetEmailConfig()
        Data = MessageResult.Data
        If Not MessageResult Is Nothing Then
            MessageResult = Nothing
        End If
        Dim pass As String = ""
        If (Not Data Is Nothing) Then
            If (Data.Rows.Count > 0) Then

                If (Not IsDBNull(Data.Rows(0)("SMTPServer"))) Then
                    txtsmtpserver.Text = Data.Rows(0)("SMTPServer")
                End If
                If (Not IsDBNull(Data.Rows(0)("ServerPort"))) Then
                    txtserverport.Text = Data.Rows(0)("ServerPort")
                End If
                If (Not IsDBNull(Data.Rows(0)("SMTPServerUserName"))) Then
                    txtsmtpusername.Text = Data.Rows(0)("SMTPServerUserName")
                End If
                If (Not IsDBNull(Data.Rows(0)("Password"))) Then
                    pass = Data.Rows(0)("Password").ToString
                    txtpassword.Attributes.Add("value", pass)
                End If
                If (Not IsDBNull(Data.Rows(0)("Email"))) Then
                    txtEmail.Text = Data.Rows(0)("Email")
                End If
            End If
        End If
    End Sub
#End Region
#Region "Page Events"
    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If SessionVariables.CultureInfo.Value = "en-US" Then
            lang = 1
        Else
            lang = 0
        End If
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim formID As String = "233"
        If SessionVariables.LoginUser Is Nothing Then
            Response.Redirect("~/default/Logout.aspx")
        End If
        If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
            Response.Redirect("~/default/Logout.aspx")
        End If
        'If SessionVariables.LoginUser.IsFirstLogin = 1 Then
        '    Response.Redirect("../Security/ChangePassword.aspx?Change=True", False)
        'End If
        If Not Me.Page.IsPostBack Then
            If SessionVariables.CultureInfo.Value = "en-US" Then
                PageHeader1.HeaderText = "Email Configuration"
            Else
                PageHeader1.HeaderText = "اعدادات البريد الالكتروني"
            End If
            LoadDataDetails()
        End If
    End Sub
#End Region
#Region "Image Events"
    Public Sub SaveClick()
        Try

            objEmailconfigBLL = New LookupService.EmailconfigBLL
            Dim errNo As Integer
            With objEmailconfigBLL
                .SMTPServer = txtsmtpserver.Text
                .ServerPort = txtserverport.Text
                .UserName = txtsmtpusername.Text
                .Password = txtpassword.Text
                .Email = txtEmail.Text
            End With

            Dim obj As New LookupService.LookupServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfDataTable = obj.SaveEmailConfig(objEmailconfigBLL, SessionVariables.LoginUser.ID)
            errNo = MessageResult.ErrorCode

            If Not MessageResult Is Nothing Then
                MessageResult = Nothing
            End If

            If Not objEmailconfigBLL Is Nothing Then
                objEmailconfigBLL = Nothing
            End If

            If errNo = 0 Then
                Messages.ShowMessage(GetLocalResourceObject("MsgSuccssupdate"), Messages.success, Me)
            Else

                Messages.ShowMessage(GetLocalResourceObject("MsgErrupdate"), Messages.err, Me)
            End If
                  Catch ex As Exception
        End Try
    End Sub
#End Region

    Protected Sub imgSave_Click(sender As Object, e As System.EventArgs) Handles imgSave.Click
        SaveClick()
    End Sub

End Class
