Imports SmartV.UTILITIES
Imports System.Data
Imports System.Reflection
Imports CipherSecurity

Partial Class Visits_DashboardCheckIn
    Inherits BilingualPage


    Public Property EnableOtherDocuments() As Integer
        Get
            Return ViewState("EnableOtherDocuments")
        End Get
        Set(ByVal value As Integer)
            ViewState("EnableOtherDocuments") = value
        End Set
    End Property

    Public Property IsSecurityApprove() As Integer
        Get
            Return ViewState("IsSecurityApprove")
        End Get
        Set(ByVal value As Integer)
            ViewState("IsSecurityApprove") = value
        End Set
    End Property

    Public Property Email() As String
        Get
            Return ViewState("Email")
        End Get
        Set(ByVal value As String)
            ViewState("Email") = value
        End Set
    End Property

    Public Property MobileNo() As String
        Get
            Return ViewState("MobileNo")
        End Get
        Set(ByVal value As String)
            ViewState("MobileNo") = value
        End Set
    End Property

    Public Property DocumentNo() As String
        Get
            Return ViewState("DocumentNo")
        End Get
        Set(ByVal value As String)
            ViewState("DocumentNo") = value
        End Set
    End Property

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

    Public Property BookID() As Long
        Get
            Return ViewState("BookID")
        End Get
        Set(ByVal value As Long)
            ViewState("BookID") = value
        End Set
    End Property


    Public Property TimeFrom() As String
        Get
            Return ViewState("TimeFrom")
        End Get
        Set(ByVal value As String)
            ViewState("TimeFrom") = value
        End Set
    End Property
    Public Property TimeTo() As String
        Get
            Return ViewState("TimeTo")
        End Get
        Set(ByVal value As String)
            ViewState("TimeTo") = value
        End Set
    End Property


    Public Property QRID() As String
        Get
            Return ViewState("QRID")
        End Get
        Set(ByVal value As String)
            ViewState("QRID") = value
        End Set
    End Property

    Public Property BuildingID() As Integer
        Get
            Return ViewState("BuildingID")
        End Get
        Set(ByVal value As Integer)
            ViewState("BuildingID") = value
        End Set
    End Property

    Private Sub LoadDocumentType()
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As LookupService.MessageResultOfLkpDocumentType = obj.GetDocumentType(Lang)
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
    Protected Sub Visits_DashboardCheckIn_Load(sender As Object, e As System.EventArgs) Handles Me.Load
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
                LoadVisitors()
                GetVisitorBookByVisitorID()
            End If

            If securl("BookID") <> "" Then
                BookID = securl("BookID")
            End If


            If securl("TimeFrom") <> "" Then
                TimeFrom = securl("TimeFrom")
            End If

            If securl("TimeTo") <> "" Then
                TimeTo = securl("TimeTo")
            End If

            If securl("QRID") <> "" Then
                QRID = securl("QRID")
            End If

            If securl("BuildingID") <> "" Then
                BuildingID = securl("BuildingID")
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

    Public Sub LoadVisitors()
        Dim obj As New DashboardService.DashboardServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As DashboardService.MessageResultOfVisitorsDetails = obj.GetNotCheckIn(Lang, VisitorID)
        Dim dt As DataTable = MessageResult.Data
        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            Email = dt(0)("Email").ToString
            txtEmail.Text = dt(0)("Email").ToString
            txtMobileNo.Text = dt(0)("MobileNo").ToString
            txtCompany.Text = dt(0)("CompanyName").ToString
            DocumentNo = dt(0)("DocumentNo").ToString
            IsSecurityApprove = dt(0)("IsSecurityApprove").ToString
            EnableOtherDocuments = dt(0)("EnableOtherDocuments").ToString
            gvVisitors.DataSource = dt
            gvVisitors.DataBind()
        End If
    End Sub

    Public Sub GetVisitorBookByVisitorID()
        Dim obj As New DashboardService.DashboardServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As DashboardService.MessageResultOfDashboard = obj.GetVisitBookByVisitorID(VisitorID)
        Dim dt As DataTable = MessageResult.Data
        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            ddlDocType.SelectedValue = dt(0)("DocumentType").ToString
            txtDocNo.Text = dt(0)("IDN").ToString
            txtCardNo.Text = dt(0)("CardNumber").ToString
            txtResidencyNumber.Text = dt(0)("ResidencyNumber").ToString
            txtCompany.Text = dt(0)("SponsorName").ToString
            txtIssueDate.DbSelectedDate = dt(0)("IssueDate").ToString
            txtExpiryDate.DbSelectedDate = dt(0)("ExpiryDate").ToString
            txtNameAr.Text = dt(0)("NameAr").ToString
            txtNameEn.Text = dt(0)("NameEN").ToString
            txtEmail.Text = dt(0)("Email").ToString
            txtMobileNo.Text = dt(0)("MobileNo").ToString
            ddlNationality.SelectedValue = dt(0)("Sys_Nationality").ToString
            ddlGender.SelectedValue = dt(0)("Sex").ToString
            txtDob.DbSelectedDate = dt(0)("DOB").ToString

            If IsDBNull(dt(0)("Photo")) = False Then
                hfPhoto.Value = Convert.ToBase64String(dt(0)("Photo"))
                imgPhoto.ImageUrl = "data:image/jpeg;base64," & Convert.ToBase64String(dt(0)("Photo"))
            End If
        End If
    End Sub

    Protected Sub gvVisitors_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvVisitors.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            If IsDBNull(DataBinder.Eval(e.Row.DataItem, "Image")) Then
                CType(e.Row.FindControl("imgPhoto"), Image).ImageUrl = "../Assets/img/profileImg.jpg"
            Else
                CType(e.Row.FindControl("imgPhoto"), Image).ImageUrl = "data:image/jpeg;base64," & Convert.ToBase64String(DataBinder.Eval(e.Row.DataItem, "Image"))
            End If
        End If
    End Sub

    Protected Sub btnSaveNew_Click(sender As Object, e As System.EventArgs) Handles btnSaveNew.Click
        Try

            ' Fix: validate base64 content before assigning to ImageUrl
            If String.IsNullOrEmpty(hfPhoto.Value) Then
                imgPhoto.ImageUrl = "~/assets/img/profileImg.jpg"
            Else
                ' Base64 only contains A-Za-z0-9+/= — validate before use
                Dim rawPhoto As String = hfPhoto.Value
                If Regex.IsMatch(rawPhoto, "^[A-Za-z0-9+/=]+$") Then
                    imgPhoto.ImageUrl = "data:image/jpeg;base64," & rawPhoto
                Else
                    ' Invalid base64 — fall back to default image
                    imgPhoto.ImageUrl = "~/assets/img/profileImg.jpg"
                    hfPhoto.Value = ""
                End If
            End If

            If String.IsNullOrEmpty(txtDocNo.Text) Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.DocNoRequiredEn, Messages.DocNoRequiredAr), Messages.info, Page)
                Exit Sub
            End If

            If txtEmail.Text.ToLower <> Email.ToLower Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.VisitorEmailNotMatchEn, Messages.VisitorEmailNotMatchAr), Messages.info, Page)
                Exit Sub

            End If

            If ddlDocType.SelectedValue = 1 AndAlso EIDA.isValidUAE_IDN(txtDocNo.Text.Trim) = False Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.IDNoEn, Messages.IDNoAr), Messages.info, Page)
                Exit Sub
            End If

            If SessionVariables.LoginUser.UserType = 2 AndAlso ddlDocType.SelectedValue = 1 AndAlso ddlNationality.SelectedValue = 397 Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.NationalityReuiredEn, Messages.NationalityReuiredAr), Messages.info, Page)
                Exit Sub
            End If

            Dim obj As New VisitorService.VisitorServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As VisitorService.MessageResultOfVisitorsDetails = obj.Visitor_CheckBlackList(VisitorID, txtEmail.Text, txtDocNo.Text, txtMobileNo.Text, ddlNationality.SelectedValue)
            If MessageReult.ErrorCode = 0 Then
                CheckIn()

            ElseIf MessageReult.ErrorCode = 1 Then 'BlackList

                If SessionVariables.LoginUser.UserType = 2 Then
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "ShowBlackListConfirm('" & IIf(Lang = 0, Messages.WatchListExistWarningEn, Messages.WatchListExistWarningAr) & "');", True)
                Else
                    Messages.ShowMessage(IIf(Lang = 0, Messages.WatchListExistEn, Messages.WatchListExistAr), Messages.info, Page)
                End If

            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            Messages.ShowMessage(IIf(Lang = 0, Messages.CheckInErrorEn, Messages.CheckInErrorAr), Messages.err, Page)
        End Try
        'ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "prClose();", True)
    End Sub

    Public Sub CheckIn()
        Try

            Dim DateNow As DateTime
            Try
                DateNow = DateTime.ParseExact(DateTime.Now.ToString("dd/MM/yyyy"), "dd/MM/yyyy", New System.Globalization.CultureInfo(SessionVariables.CultureInfo.Value))

            Catch ex As Exception
                CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, "Date now")
                DateNow = DateTime.ParseExact(DateTime.Now.ToString("dd/MM/yyyy"), "MM/dd/yyyy", New System.Globalization.CultureInfo(SessionVariables.CultureInfo.Value))
            End Try
            If txtExpiryDate.DbSelectedDate < DateNow Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.VisitorEIDANoExpiredEn, Messages.VisitorEIDANoExpiredAr), Messages.info, Page)
                Exit Sub
            End If


            Dim v As New DashboardService.Dashboard
            v.DocumentType = ddlDocType.SelectedValue
            v.DocumentNo = txtDocNo.Text
            v.CardNo = txtCardNo.Text
            v.ResidencyNo = txtResidencyNumber.Text
            v.CompanyName = txtCompany.Text
            If String.IsNullOrEmpty(txtIssueDate.DbSelectedDate) Then
                v.DocumentIssueDate = "01/01/1900"
            Else
                v.DocumentIssueDate = txtIssueDate.DbSelectedDate
            End If

            If String.IsNullOrEmpty(txtDob.DbSelectedDate) Then
                v.DOB = "01/01/1900"
            Else
                v.DOB = txtDob.DbSelectedDate
            End If

            v.DocumentExpiryDate = txtExpiryDate.DbSelectedDate
            v.ArName1 = txtNameAr.Text
            v.EnName1 = txtNameEn.Text
            v.Email = txtEmail.Text
            v.Phone = txtMobileNo.Text
            v.NatID = ddlNationality.SelectedValue
            v.BuildingID = BuildingID
            v.VisitorID = VisitorID
            v.BookID = BookID
            v.BuildingID = BuildingID
            v.AccessCardNo = txtAccessCardNo.Text

            If ddlGender.SelectedValue = "-1" Then
                v.SEX = Nothing
            Else
                v.SEX = ddlGender.SelectedValue
            End If

            If Not String.IsNullOrEmpty(hfPhoto.Value) Then
                v.Photo = Convert.FromBase64String(hfPhoto.Value)
            End If

            If EnableOtherDocuments = 0 And IsSecurityApprove = 0 And ddlDocType.SelectedValue >= 3 Then

                Dim obj As New DashboardService.DashboardServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As DashboardService.MessageResultOfDashboard = obj.VisitorBook_Save(v, SessionVariables.LoginUser.UsrID, IsVisitorCardUsed)
                If MessageResult.ErrorCode = 0 Then

                    Dim obj1 As New VisitorService.VisitorServiceSoapClient()

                    obj1.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                    obj1.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                    Dim MessageReult As VisitorService.MessageResultOfVisitorPendingRequest = obj1.Visitor_ChangeStatusRequestApproval(VisitorID, SessionVariables.LoginUser.ID, CtlCommon.VisitorPendingStatus, "", SessionVariables.LoginUser.fullName)
                    If MessageReult.ErrorCode = 0 Then
                        '  Messages.ShowMessage(IIf(Lang = 0, Messages.WaitingSecurityApproveEn, Messages.WaitingSecurityApproveAr), Messages.info, Page)
                        Response.Redirect("../Visits/DashBoard.aspx", False)

                    Else
                        Messages.ShowMessage(IIf(Lang = 0, Messages.SecurityApproveSaveErrorEn, Messages.SecurityApproveSaveErrorAr), Messages.err, Page)
                    End If
                Else
                    Messages.ShowMessage(IIf(Lang = 0, Messages.VisitorBookSaveErrorEn, Messages.VisitorBookSaveErrorAr), Messages.err, Page)
                End If

            Else
                Dim obj As New DashboardService.DashboardServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As DashboardService.MessageResultOfDashboard = obj.VisitorCheckIn(v, SessionVariables.LoginUser.UsrID, IsVisitorCardUsed)
                If MessageResult.ErrorCode = 0 Then

                    Dim helper As New Helper()
                    helper.AccessControlIntegration(0, "", 1, VisitorID, 0)

                    If IsVisitorCardPrint = 1 Then
                        'Dim MessageResultPrint As VisitorService.MessageResultOfVisitorsDetails = New VisitorService.VisitorServiceSoapClient().VisitorPrint(VisitorID)
                        'Visitor_GetDataForPrint()

                        Dim url As String = New SecureUrl("../Visits/CardPrint.aspx?VisitorID=" & v.VisitorID).ToString
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "PrintCard('" & url & "','" & IsVisitorCardPrint & "');", True)
                    End If



                    'Dim url As String = New SecureUrl("../Handler/VisitorCard.ashx?VisitorID=" & v.VisitorID).ToString
                    'ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "PrintCard('" & url & "');", True)

                ElseIf MessageResult.ErrorCode = -2 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.VisitorDocExpiredEn, Messages.VisitorDocExpiredAr), Messages.err, Page)

                ElseIf MessageResult.ErrorCode = -3 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.ActionErrorEn, Messages.ActionErrorAr), Messages.info, Page)

                ElseIf MessageResult.ErrorCode = -4 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.CardAlreadyIsUsedEn, Messages.CardAlreadyIsUsedAr), Messages.info, Page)

                ElseIf MessageResult.ErrorCode = -5 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.AccessCardRequiredEn, Messages.AccessCardRequiredAr), Messages.info, Page)

                ElseIf MessageResult.ErrorCode = -6 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.WatchListExistEn, Messages.WatchListExistAr), Messages.info, Page)

                Else
                    Messages.ShowMessage(IIf(Lang = 0, Messages.CheckInErrorEn, Messages.CheckInErrorAr), Messages.err, Page)
                End If
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            Messages.ShowMessage(IIf(Lang = 0, Messages.CheckInErrorEn, Messages.CheckInErrorAr), Messages.err, Page)
        End Try

    End Sub

    Private Sub btnCheckIn_Click(sender As Object, e As EventArgs) Handles btnCheckIn.Click
        CheckIn()
    End Sub
End Class
