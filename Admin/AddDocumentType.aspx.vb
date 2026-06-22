Imports System.Data
Imports System.Reflection
Imports CipherSecurity
Imports SmartV.UTILITIES

Partial Class Admin_AddDocumentType
    Inherits BilingualPage

    Public Property Lang() As Integer
        Get
            Return ViewState("Lang")
        End Get
        Set(ByVal value As Integer)
            ViewState("Lang") = value
        End Set
    End Property
    Public Property Mode() As String
        Get
            Return ViewState("Mode")
        End Get
        Set(ByVal value As String)
            ViewState("Mode") = value
        End Set
    End Property
    Public Property DocID() As Integer
        Get
            Return ViewState("DocID")
        End Get
        Set(ByVal value As Integer)
            ViewState("DocID") = value
        End Set
    End Property

    Private Sub LoadDocumentDetails()
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpDocumentType = obj.GetDefineDocumentById(DocID)
            If MessageResult.Data IsNot Nothing AndAlso MessageResult.Data.Rows.Count > 0 Then
                txtNameAr.Text = MessageResult.Data.Rows(0)("Desc_Ar")
                txtNameEn.Text = MessageResult.Data.Rows(0)("Desc_En")

                Dim Active As Integer = MessageResult.Data.Rows(0)("Active")
                If Active = 1 Then
                    chkActive.Checked = True
                Else
                    chkActive.Checked = False
                End If

            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim formID As String = "64"
        If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
            Response.Redirect("~/default/Logout.aspx")
        End If

        If Not Me.Page.IsPostBack Then
            If SessionVariables.CultureInfo.Value = "en-US" Then
                PageHeader1.HeaderText = "Define Attachment Type-Add/View"
                Lang = 1
            Else
                Lang = 0
                PageHeader1.HeaderText = "أنواع المرفقات - عرض/إضافة"
            End If

            Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
            If Not String.IsNullOrEmpty(securl("DocID").ToString) Then
                DocID = securl("DocID").ToString
            End If

            If Not String.IsNullOrEmpty(securl("Mode").ToString) Then
                Mode = securl("Mode").ToString
            End If

            If DocID > 0 Then
                LoadDocumentDetails()

                If Mode = "V" Then
                    txtNameEn.Enabled = False
                    txtNameAr.Enabled = False
                    chkActive.Enabled = False
                    btnClear.Visible = False
                    btnSave.Visible = False
                End If

            End If
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            Dim objDocumentTypeBll As LookupService.DocumentTypeBll = New LookupService.DocumentTypeBll

            Dim Active As Integer = 0
            If chkActive.Checked = True Then
                Active = 1
            End If

            objDocumentTypeBll.DocumentId = DocID
            objDocumentTypeBll.ArabicName = txtNameAr.Text
            objDocumentTypeBll.EnglishName = txtNameEn.Text
            objDocumentTypeBll.Active = Active

            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpDocumentType = obj.AddUpdateDocumentType(objDocumentTypeBll)
            If MessageResult.ErrorCode = 0 Then

                If DocID = 0 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.SavingSuccessEn, Messages.SavingSuccessAr), Messages.success, Page)
                    ClearData()
                Else
                    Messages.ShowMessage(IIf(Lang = 0, Messages.UpdateSuccessEn, Messages.UpdateSuccessAr), Messages.success, Page)
                End If

            Else
                If DocID = 0 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.SavingErrorEn, Messages.SavingErrorAr), Messages.err, Page)
                Else
                    Messages.ShowMessage(IIf(Lang = 0, Messages.UpdateErrorEn, Messages.UpdateErrorAr), Messages.err, Page)
                End If
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
    Public Sub ClearData()
        DocID = 0
        txtNameEn.Text = ""
        txtNameAr.Text = ""
        chkActive.Checked = True
    End Sub
End Class
