
Imports System.Data
Imports CipherSecurity
Imports SmartV.UTILITIES

Partial Class Admin_AddSMSDetails
    Inherits BilingualPage
#Region "Declrations"
    Private objSMSDetailsBLL As LookupService.SMSDetailsBLL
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
    Public Property PUserID() As Integer
        Get
            Return ViewState("pUserID")
        End Get
        Set(ByVal value As Integer)
            ViewState("pUserID") = value
        End Set
    End Property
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
    Private Property PUserName() As String
        Get
            Return ViewState("PUserName")
        End Get
        Set(ByVal value As String)
            ViewState("PUserName") = value
        End Set
    End Property

    Private Property PUserFName() As String
        Get
            Return ViewState("PUserFName")
        End Get
        Set(ByVal value As String)
            ViewState("PUserFName") = value
        End Set
    End Property
#End Region
#Region "Methods & Functions"
    Private Sub ClearAll()
        If Type = "I" Then
            chkActive.Checked = True
            txtBody_Ar.Text = ""
            txtBody_EN.Text = ""
            txtTemplateName.Text = ""
            MainId = 0
        ElseIf Type = "U" Then
            chkActive.Checked = True
            txtTemplateName.Text = ""
            txtBody_Ar.Text = ""
            txtBody_EN.Text = ""
            LoadData()
        ElseIf Type = "V" Then
            chkActive.Checked = True
            txtBody_Ar.Text = ""
            txtBody_EN.Text = ""
            txtTemplateName.Text = ""
            LoadData()
            chkActive.Enabled = False
            txtBody_Ar.Enabled = False
            txtBody_EN.Enabled = False
            imgClear.Enabled = False
            txtTemplateName.Enabled = False
            imgSave.Enabled = False
        End If
    End Sub
    Private Sub LoadData()
        If Type = "I" Then

        Else
            LoadDataDetails()
        End If
    End Sub
    Private Sub LoadDataDetails()
        Dim obj As New LookupService.LookupServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As LookupService.MessageResultOfDataTable = obj.GetSMSDetailsById(MainId)
        Data = MessageResult.Data
        If (Not Data Is Nothing) Then
            If (Data.Rows.Count > 0) Then
                If (Not IsDBNull(Data.Rows(0)("TemplateName"))) Then
                    txtTemplateName.Text = Data.Rows(0)("TemplateName")
                End If

                'Saed 11-10-2016
                If lang = 1 Then
                    If (Not IsDBNull(Data.Rows(0)("TemplateName_en"))) Then
                        txtTemplateName.Text = Data.Rows(0)("TemplateName_en")
                    End If
                End If


                txtTemplateName.Enabled = False




                If (Not IsDBNull(Data.Rows(0)("Body_EN"))) Then
                    txtBody_EN.Text = Data.Rows(0)("Body_EN")
                End If
                If (Not IsDBNull(Data.Rows(0)("Body_Ar"))) Then
                    txtBody_Ar.Text = Data.Rows(0)("Body_Ar")
                End If
                If (Not IsDBNull(Data.Rows(0)("Status"))) Then
                    Dim status As Integer = Data.Rows(0)("Status")
                    If status = 1 Then
                        chkActive.Checked = True
                    Else
                        chkActive.Checked = False
                    End If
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
        Dim formID As String = "144"
        If SessionVariables.LoginUser Is Nothing Then
            Response.Redirect("~/default/Logout.aspx")
        End If
        If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
            Response.Redirect("~/default/Logout.aspx")
        End If

        If Not Me.Page.IsPostBack Then
            If SessionVariables.CultureInfo.Value = "en-US" Then
                PageHeader1.HeaderText = "SMS Details-View/Add"
            Else
                PageHeader1.HeaderText = "تعريف الرسائل النصية القصيرة SMS  - عرض/إضافة"
            End If
            PUserID = SessionVariables.LoginUser.ID
            PUserName = SessionVariables.LoginUser.UsrID
            PUserFName = SessionVariables.LoginUser.fullName
            MainId = 0
            Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
            If securl("id") <> "" Then
                MainId = securl("id")
            End If
            If securl("Type") <> "" Then
                Type = securl("Type")
                If Type = "U" Then
                    ClearAll()
                ElseIf Type = "V" Then
                    ClearAll()
                    LoadData()
                ElseIf Type = "I" Then
                    ClearAll()
                End If
            End If
        End If
    End Sub
#End Region
#Region "Image Events"
    Public Sub SaveClick()
        Try

            objSMSDetailsBLL = New LookupService.SMSDetailsBLL
            Dim errNo As Integer
            With objSMSDetailsBLL
                .SCatNO = MainId
                .EnglishName = txtBody_EN.Text
                .ArabicName = txtBody_Ar.Text
                .Template = txtTemplateName.Text
                If chkActive.Checked = True Then
                    .Active = 1
                Else
                    .Active = 0
                End If
                If MainId = 0 Then
                    .IsNew = 1
                Else
                    .IsNew = 0
                End If
                .UserID = PUserID
                .UserName = PUserName
                .UserFullName = PUserName
            End With

            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfDataTable = obj.AddUpdateSMSDetails(objSMSDetailsBLL, SessionVariables.LoginUser.ID)
            errNo = MessageResult.ErrorCode

            If Not MessageResult Is Nothing Then
                MessageResult = Nothing
            End If
            If Not objSMSDetailsBLL Is Nothing Then
                objSMSDetailsBLL = Nothing
            End If

            If errNo = 0 Then
                If MainId = 0 Then

                    Messages.ShowMessage(GetLocalResourceObject("MsgSuccssAdd"), Messages.success, Me)
                Else
                    Messages.ShowMessage(GetLocalResourceObject("MsgSuccssupdate"), Messages.success, Me)
                End If
                ClearAll()
            ElseIf errNo = -10 Then

                Messages.ShowMessage(GetLocalResourceObject("MsgErrExists"), Messages.info, Me)
            Else
                If MainId = 0 Then

                    Messages.ShowMessage(GetLocalResourceObject("MsgErrSaving"), Messages.err, Me)
                Else
                    Messages.ShowMessage(GetLocalResourceObject("MsgErrupdate"), Messages.err, Me)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

#End Region

    Protected Sub imgSave_Click(sender As Object, e As System.EventArgs) Handles imgSave.Click
        SaveClick()
    End Sub

    Protected Sub imgClear_Click(sender As Object, e As System.EventArgs) Handles imgClear.Click
        ClearAll()
    End Sub
End Class
