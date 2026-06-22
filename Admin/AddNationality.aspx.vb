Imports System.Data
Imports CipherSecurity
Imports SmartV.UTILITIES

Partial Class Admin_AddNationality
    Inherits BilingualPage
#Region "Declrations"

    Private objNationalityBLL As LookupService.NationalityBLL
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
#End Region
#Region "Methods & Functions"
    Private Sub ClearAll()
        If Type = "I" Then
            txtArName.Text = ""
            txtEngName.Text = ""
            txtNatPrifix.Text = ""
            chk_Security.Checked = True
            chksave.Checked = True
            MainId = 0
        ElseIf Type = "U" Then
            txtArName.Text = ""
            txtEngName.Text = ""
            txtNatPrifix.Text = ""
            LoadData()
        ElseIf Type = "V" Then
            txtArName.Text = ""
            txtEngName.Text = ""
            LoadData()
            txtArName.Enabled = False
            txtEngName.Enabled = False
            imgClear.Enabled = False
            imgSave.Enabled = False
            chksave.Enabled = False
            chk_Security.Enabled = False
            txtNatPrifix.Enabled = False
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

        Dim MessageResult As LookupService.MessageResultOfLkpNationality = obj.GetNationalityByID(MainId)
        If (Not MessageResult.Data Is Nothing) Then
            If (MessageResult.Data.Rows.Count > 0) Then
                If (Not IsDBNull(MessageResult.Data.Rows(0)("DESC_AR"))) Then
                    txtArName.Text = MessageResult.Data.Rows(0)("DESC_AR")
                End If
                If (Not IsDBNull(MessageResult.Data.Rows(0)("DESC_EN"))) Then
                    txtEngName.Text = MessageResult.Data.Rows(0)("DESC_EN")
                End If
                If (Not IsDBNull(MessageResult.Data.Rows(0)("Status"))) Then
                    If MessageResult.Data.Rows(0)("Status") = 1 Then
                        chksave.Checked = True
                    Else
                        chksave.Checked = False
                    End If
                End If
                If (Not IsDBNull(MessageResult.Data.Rows(0)("Req_Chek"))) Then
                    If MessageResult.Data.Rows(0)("Req_Chek") = 1 Then
                        chk_Security.Checked = True
                    Else
                        chk_Security.Checked = False
                    End If
                Else
                    chk_Security.Checked = False

                End If
                If (Not IsDBNull(MessageResult.Data.Rows(0)("Nat_Code"))) Then
                    txtNatPrifix.Text = MessageResult.Data.Rows(0)("Nat_Code")
                End If

            End If
        End If
    End Sub
#End Region
#Region "Page Events"
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim formID As String = "227"
        If SessionVariables.CultureInfo.Value = "en-US" Then
            lang = 1
        Else
            lang = 0
        End If
        If SessionVariables.LoginUser Is Nothing Then
            Response.Redirect("~/default/Logout.aspx")
        End If
        If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
            Response.Redirect("~/default/Logout.aspx")
        End If

        If Not Me.Page.IsPostBack Then
            If SessionVariables.CultureInfo.Value = "en-US" Then
                PageHeader1.HeaderText = "Define Nationality-View/Add"
            Else
                PageHeader1.HeaderText = "تعريف الجنسيات-عرض/إضافة"
            End If
            MainId = 0
            Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
            If securl("id") <> "" Then
                MainId = securl("id")
            End If
            If securl("Type") <> "" Then
                Type = securl("Type")
                If Type = "U" Then
                    ClearAll()
                    LoadData()
                ElseIf Type = "V" Then
                    ClearAll()
                    LoadData()
                ElseIf Type = "I" Then
                    ClearAll()
                    LoadData()
                End If
            End If
        End If
    End Sub
#End Region
#Region "Image Events"
    Public Sub SaveClick()
        Try
            objNationalityBLL = New LookupService.NationalityBLL
            With objNationalityBLL
                .NatID = MainId
                .ArabicName = txtArName.Text
                .EnglishName = txtEngName.Text
                If (chksave.Checked = True) Then
                    .Status = 1
                Else
                    .Status = 0
                End If
                If MainId = 0 Then
                    .IsNew = 1
                Else
                    .IsNew = 0
                End If
                If (chk_Security.Checked = True) Then
                    .Security = 1
                Else
                    .Security = 0
                End If
                .Prefix = txtNatPrifix.Text
            End With

            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpNationality = obj.AddNationlity(objNationalityBLL, lang, SessionVariables.LoginUser.ID)
            If MessageResult.ErrorCode = 0 Then
                If MainId = 0 Then
                    Messages.ShowMessage(GetLocalResourceObject("MsgSuccssAdd"), Messages.success, Me)
                Else
                    Messages.ShowMessage(GetLocalResourceObject("MsgSuccssupdate"), Messages.success, Me)
                End If
                ClearAll()
            ElseIf MessageResult.ErrorCode = -10 Then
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
