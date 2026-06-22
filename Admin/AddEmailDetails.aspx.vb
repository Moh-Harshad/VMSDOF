Imports System.Data
Imports System.Reflection
Imports CipherSecurity
Imports SmartV.UTILITIES

Partial Class Admin_EmailDetails
    Inherits BilingualPage


    Public Property Type() As String
        Get
            Return ViewState("Type")
        End Get
        Set(ByVal value As String)
            ViewState("Type") = value
        End Set
    End Property
    Public Property MainId() As Integer
        Get
            Return ViewState("MainId")
        End Get
        Set(ByVal value As Integer)
            ViewState("MainId") = value
        End Set
    End Property
    Public Property Lang() As Integer
        Get
            Return ViewState("Lang")
        End Get
        Set(ByVal value As Integer)
            ViewState("Lang") = value
        End Set
    End Property
    Private Sub ClearAll()
        txtEmailFrom.Text = ""
        txtEmailCC.Text = ""
        txtEmailSenderNameAr.Text = ""
        txtEmailSubjectEn.Text = ""
        ddlEmailTemplate.SelectedValue = -1
        ddlUsedFor.SelectedValue = -1
        ChkbxStatus.Checked = True
        MainId = 0
    End Sub

    Private Sub LoadDataDetails()

        Dim obj As New LookupService.LookupServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As LookupService.MessageResultOfDataTable = obj.GetEmailDetailsById(MainId)
        Dim Data As DataTable = MessageResult.Data

        If Data IsNot Nothing AndAlso Data.Rows.Count > 0 Then

            ddlEmailTemplate.SelectedValue = Data.Rows(0)("TransType").ToString
            'ddlEmailTemplate.Enabled = False

            ddlUsedFor.SelectedValue = Data.Rows(0)("UsedFor").ToString
            txtEmailSenderNameAr.Text = Data.Rows(0)("SenderName_EN").ToString
            txtEmailSubjectEn.Text = Data.Rows(0)("Subject_En")
            txtEmailFrom.Text = Data.Rows(0)("EmailFrom").ToString
            txtEmailCC.Text = Data.Rows(0)("EmailCc").ToString
            rdEdrEmailBody.Content = Data.Rows(0)("Body_EN").ToString
            If Data.Rows(0)("Status") = 1 Then
                ChkbxStatus.Checked = True
            Else
                ChkbxStatus.Checked = False
            End If

        End If
    End Sub

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If SessionVariables.CultureInfo.Value = "en-US" Then
            Lang = 0
        Else
            Lang = 1
        End If
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim formID As String = "29"

        If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
            Response.Redirect("~/default/Logout.aspx")
        End If

        If Not Page.IsPostBack Then
            If SessionVariables.CultureInfo.Value = "en-US" Then
                PageHeader1.HeaderText = "Define Email Deatils-View/Add"
            Else
                PageHeader1.HeaderText = "تعريف نص البريد الإلكتروني - تعديل/إضافة"
            End If

            LoadEmailTemplate()
            Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
            If securl("id") <> "" Then
                MainId = securl("id")
                LoadDataDetails()
            End If

            If securl("Type") = "V" Then
                ddlUsedFor.Enabled = False
                ddlEmailTemplate.Enabled = False
                txtEmailFrom.Enabled = False
                txtEmailCC.Enabled = False
                txtEmailSenderNameAr.Enabled = False
                txtEmailSubjectEn.Enabled = False
                ChkbxStatus.Enabled = False
                imgSave.Visible = False
            End If

        End If
    End Sub


    Public Sub SaveClick()
        Try

            Dim objEmailDetailsBLL As New LookupService.EmailDetailsBLL

            With objEmailDetailsBLL
                .EMAILID = MainId
                .EMAILFROM = txtEmailFrom.Text.Trim
                .EMAILCC = txtEmailCC.Text.Trim
                .BODY_EN = rdEdrEmailBody.Content.ToString
                .BODY_AR = rdEdrEmailBody.Content.ToString
                .SENDERNAME_EN = txtEmailSenderNameAr.Text.Trim
                .SUBJECT_EN = txtEmailSubjectEn.Text.Trim
                .SENDERNAME_AR = txtEmailSenderNameAr.Text.Trim
                .SUBJECT_AR = txtEmailSubjectEn.Text.Trim
                .TemplateName = ddlEmailTemplate.SelectedItem.Text
                .Transtype = ddlEmailTemplate.SelectedValue
                .Usedfor = ddlUsedFor.SelectedValue

                If ChkbxStatus.Checked = True Then
                    .Status = 1
                Else
                    .Status = 0
                End If


                If MainId = 0 Then
                    .IsNew = True
                Else
                    .IsNew = False
                End If
            End With

            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfDataTable = obj.NotificationTemplateSave(objEmailDetailsBLL)
            If MessageResult.ErrorCode = 0 Then
                If MainId = 0 Then
                    ClearAll()
                    Messages.ShowMessage(GetLocalResourceObject("MsgSuccssAdd"), Messages.success, Me)
                Else

                    Messages.ShowMessage(GetLocalResourceObject("MsgSuccssupdate"), Messages.success, Me)
                End If

            Else
                If MainId = 0 Then
                    Messages.ShowMessage(GetLocalResourceObject("MsgErrSaving"), Messages.err, Me)
                Else

                    Messages.ShowMessage(GetLocalResourceObject("MsgErrupdate"), Messages.err, Me)
                End If
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Protected Sub imgSave_Click(sender As Object, e As System.EventArgs) Handles imgSave.Click
        SaveClick()
    End Sub
    Private Sub LoadEmailTemplate()
        Try

            Dim obj As New AppSetupService.AppSetupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As AppSetupService.MessageResultOfDataTable = obj.GetAllTransType(Lang)
            ddlEmailTemplate.Items.Clear()
            ddlEmailTemplate.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlEmailTemplate.DataTextField = "Title"
            ddlEmailTemplate.DataValueField = "TransType"
            ddlEmailTemplate.DataSource = MessageResult.Data
            ddlEmailTemplate.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

End Class
