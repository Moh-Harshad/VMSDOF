
Imports System.Data
Imports System.Reflection
Imports CipherSecurity
Imports SmartV.UTILITIES

Partial Class VIP_DashboardCheckIn
    Inherits BilingualPage

    Public Property IsVisitorCardPrint() As Integer
        Get
            Return ViewState("IsVisitorCardPrint")
        End Get
        Set(ByVal value As Integer)
            ViewState("IsVisitorCardPrint") = value
        End Set
    End Property
    Public Property IsVisitorCardUsed() As Integer
        Get
            Return ViewState("IsVisitorCardUsed")
        End Get
        Set(ByVal value As Integer)
            ViewState("IsVisitorCardUsed") = value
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

    Public Property VisitorID() As Long
        Get
            Return ViewState("VisitorID")
        End Get
        Set(ByVal value As Long)
            ViewState("VisitorID") = value
        End Set
    End Property


    Private Sub LoadDocumentType()
        Try

            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As LookupService.MessageResultOfLkpDocumentType = obj.DocumentsType_GetActiveForVip(Lang)
            ddlDocType.Items.Clear()
            ddlDocType.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlDocType.DataTextField = "DocName"
            ddlDocType.DataValueField = "Doc_ID"
            ddlDocType.DataSource = MessageReult.Data
            ddlDocType.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub LoadGender()
        Try

            ddlGender.Items.Clear()
            ddlGender.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlGender.Items.Insert(1, New ListItem(IIf(Lang = 0, "Male", "ذكر"), "M"))
            ddlGender.Items.Insert(2, New ListItem(IIf(Lang = 0, "Female", "أنثى"), "F"))
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Public Sub LoadNationality()
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As LookupService.MessageResultOfLkpNationality = obj.GetAllNationalities(Lang, 1)
            ddlNationality.Items.Clear()
            ddlNationality.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlNationality.DataTextField = IIf(Lang = 0, "DescEn", "DescAr")
            ddlNationality.DataValueField = "NationalityID"
            ddlNationality.DataSource = MessageReult.list
            ddlNationality.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Protected Sub btnSaveNew_Click(sender As Object, e As System.EventArgs) Handles btnSaveNew.Click
        Try


            If ddlDocType.SelectedValue > 0 AndAlso String.IsNullOrEmpty(txtDocNo.Text) Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.DocNoRequiredEn, Messages.DocNoRequiredAr), Messages.info, Page)
                Exit Sub
            End If


            If ddlDocType.SelectedValue = 1 AndAlso EIDA.isValidUAE_IDN(txtDocNo.Text.Trim) = False Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.IDNoEn, Messages.IDNoAr), Messages.info, Page)
                Exit Sub
            End If

            Dim obj As New DashboardService.DashboardServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As DashboardService.MessageResultOfDashboard = obj.VipVisitorCheckIn(VisitorID, SessionVariables.LoginUser.UsrID, ddlDocType.SelectedValue, txtDocNo.Text, txtAccessCardNo.Text)
            If MessageResult.ErrorCode = 0 Then

                Dim helper As New Helper()
                helper.AccessControlIntegration(0, "", 1, VisitorID, 1)

                'If IsVisitorCardPrint = 1 Then
                'Dim MessageResultPrint As VisitorService.MessageResultOfVisitorsDetails = New VisitorService.VisitorServiceSoapClient().VisitorPrint(VisitorID)
                IsVisitorCardPrint = 1
                Dim url As String = New SecureUrl("../VIP/CardPrint.aspx?VisitorID=" & VisitorID).ToString
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "PrintCard('" & url & "','" & IsVisitorCardPrint & "');", True)
                'Response.Redirect("../VIP/Dashboard.aspx")
                'End If


            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.CheckInErrorEn, Messages.CheckInErrorAr), Messages.err, Me.Page)
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            Messages.ShowMessage(IIf(Lang = 0, Messages.CheckInErrorEn, Messages.CheckInErrorAr), Messages.err, Page)
        End Try
        'ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "prClose();", True)
    End Sub


    Private Sub VIP_DashboardCheckIn_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If SessionVariables.LoginUser.UserType <> 2 Then
                Response.Redirect("~/default/Logout.aspx")
            End If

            If SessionVariables.CultureInfo.Value = "en-US" Then
                PageHeader1.HeaderText = "Dashboard"
                Lang = 0
            Else
                PageHeader1.HeaderText = "لوحة القيادة"
                Lang = 1
            End If
            hfEnableOtherDocuments.Value = SessionVariables.LoginUser.EnableOtherDocuments

            LoadDocumentType()
            LoadNationality()
            LoadGender()
            Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)

            If securl("VisitorID") <> "" Then
                VisitorID = securl("VisitorID")

            End If

            If securl("IsVisitorCardPrint") <> "" Then
                IsVisitorCardPrint = securl("IsVisitorCardPrint")
            End If

            If securl("IsVisitorCardUsed") <> "" Then
                IsVisitorCardUsed = securl("IsVisitorCardUsed")

                If IsVisitorCardUsed = 1 Then
                    pnlAccessCardNo.Visible = True
                    'rfAccessCardNo.Enabled = True
                End If
            End If

            'lblExpiryDate.MinDate = Date.Now
            'ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "prInit();", True)
        End If
    End Sub
End Class
