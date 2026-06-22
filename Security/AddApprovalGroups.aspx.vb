Imports SmartV.Security
Imports System.Data
Imports SmartV.Security.UI
Imports SmartV.UTILITIES

Imports System.Reflection
Imports CipherSecurity

Partial Class Security_AddDefineGroups
    '  Inherits System.Web.UI.Page
    Inherits BilingualPage


    Private _sysGroup As SYSGroups
    Private _sysPrivilege As SysUsersService.SYSPrivilege
    Public lang As Integer = Nothing
    Private moduleTabs As List(Of SmartV.Security.UI.AISTabPanel) = New List(Of SmartV.Security.UI.AISTabPanel)



#Region "P R O P E R I T I E S"
    ''' <summary>
    ''' User Type ID
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property UTypeId() As String
        Get
            Return ViewState("UTypeId") 'hdnid.Value
        End Get
        Set(ByVal value As String)
            'hdnid.Value = value
            ViewState("UTypeId") = value
        End Set
    End Property

    ''' <summary>
    ''' Group ID
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property Group_Id() As Integer
        Get
            Return ViewState("ID") 'hdnid.Value
        End Get
        Set(ByVal value As Integer)
            'hdnid.Value = value
            ViewState("ID") = value
        End Set
    End Property
    ''' <summary>
    ''' Group 
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property Group() As Integer
        Get
            Return ViewState("Group") 'hdnid.Value
        End Get
        Set(ByVal value As Integer)
            'hdnid.Value = value
            ViewState("Group") = value
        End Set
    End Property
    ''' <summary>
    ''' Data
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Property data() As DataTable
        Get
            Return ViewState("dt")
        End Get
        Set(ByVal value As DataTable)
            ViewState("dt") = value
        End Set
    End Property
    Private Property dataUType() As DataTable
        Get
            Return ViewState("dtUType")
        End Get
        Set(ByVal value As DataTable)
            ViewState("dtUType") = value
        End Set
    End Property
    ''' <summary>
    ''' Data Auth Type
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Property dataAUtpye() As DataTable
        Get
            Return ViewState("dtAUtpye")
        End Get
        Set(ByVal value As DataTable)
            ViewState("dtAUtpye") = value
        End Set
    End Property
    ''' <summary>
    ''' Old Privilages
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Property OldPrivilages() As DataTable
        Get
            Return ViewState("OldPrivilages")
        End Get
        Set(ByVal value As DataTable)
            ViewState("OldPrivilages") = value
        End Set
    End Property
    ''' <summary>
    ''' New Privilages
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Property NewPrivilages() As DataTable
        Get
            Return ViewState("NewPrivilages")
        End Get
        Set(ByVal value As DataTable)
            ViewState("NewPrivilages") = value
        End Set
    End Property
    ''' <summary>
    ''' P User ID
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property pUserID() As Integer
        Get
            Return ViewState("pUserID")
        End Get
        Set(ByVal value As Integer)
            ViewState("pUserID") = value
        End Set
    End Property
    ''' <summary>
    ''' Status
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property Status() As Integer
        Get
            Return ViewState("Status")
        End Get
        Set(ByVal value As Integer)
            ViewState("Status") = value
        End Set
    End Property
    ''' <summary>
    ''' Type
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property Type() As String
        Get
            Return ViewState("Type")
        End Get
        Set(ByVal value As String)
            ViewState("Type") = value
        End Set
    End Property
    ''' <summary>
    ''' Description Arabic
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property Desc_Ar() As String
        Get
            Return ViewState("Desc_Ar")
        End Get
        Set(ByVal value As String)
            ViewState("Desc_Ar") = value
        End Set
    End Property
    ''' <summary>
    ''' Description English
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property Desc_En() As String
        Get
            Return ViewState("Desc_En")
        End Get
        Set(ByVal value As String)
            ViewState("Desc_En") = value
        End Set
    End Property

#End Region


#Region "P A G E E V E N T S"

    ''' <summary>
    ''' ON INT
    ''' </summary>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Protected Overrides Sub OnInit(ByVal e As EventArgs)
        MyBase.OnInit(e)
        Me.Page.RegisterRequiresControlState(Me)
    End Sub
    ''' <summary>
    ''' Page Pre inti
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Protected Sub Page_PreInit(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreInit
    End Sub

    ''' <summary>
    ''' Page Load
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If SessionVariables.CultureInfo.Value = "en-US" Then
            lang = 0
        Else
            lang = 1
        End If
        Dim formID As String = "267"
        If SessionVariables.LoginUser Is Nothing Or Not SmartV.Security.SYSForms.IsAccessible(formID) Then
            Response.Redirect("~/default/Logout.aspx")
        End If

        pUserID = SessionVariables.LoginUser.ID
        If Not Me.Page.IsPostBack Then
            Desc_Ar = ""
            Desc_En = ""
            Group_Id = 0
            Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
            If securl("id") <> "" Then
                Group_Id = securl("id")
                LoadData()

            End If

            If securl("Type") <> "" Then
                Type = securl("Type")
                If Type = "I" Then
                    ClearAll()
                ElseIf (Type = "V") Then
                    DisableControls("V")
                End If
            End If
        End If
    End Sub
    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        _sysGroup = New SYSGroups
        _sysPrivilege = New SysUsersService.SYSPrivilege
        Dim errNo As Integer = Nothing

        ClearAll()
    End Sub

    Protected Sub imgSave_Click(sender As Object, e As System.EventArgs) Handles imgSave.Click


        Dim service As New SysUsersService.SysUsersServiceSoapClient
        service.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        service.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim _obj As New SysUsersService.SYSApprovalGroup
        Dim errNo As Integer
        With _obj
            .ArabicName = txtGroupArName.Text
            .EnglishName = txtGroupEnName.Text
            .UserID = SessionVariables.LoginUser.ID
            .ApprovalGroupId = Group_Id

            Dim MessageResult As SysUsersService.MessageResultOfSYSApprovalGroup = service.SaveApprovalGroup(_obj)
            errNo = MessageResult.ErrorCode
        End With
        If errNo > 0 Then
            Dim strEnglish, strArabic As String
            Dim Etype As Integer
            'If Group_Id = 0 Then
            '    Etype = 2
            strArabic = "New approval group " & Me.txtGroupArName.Text & " add to the system"
            strEnglish = "New approval group " & Me.txtGroupEnName.Text & " add to the system"
            If SessionVariables.CultureInfo.Value = "en-US" Then
                Messages.ShowMessage(strEnglish, Messages.success, Me)

            Else
                Messages.ShowMessage(strArabic, Messages.success, Me)
            End If
        Else
            If SessionVariables.CultureInfo.Value = "en-US" Then
                Messages.ShowMessage("Operation failed", Messages.err, Me)

            Else
                Messages.ShowMessage("فشلت العملية", Messages.err, Me)
            End If
        End If
    End Sub

    ''' <summary>
    ''' Clear Data
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Protected Sub imgClear_Click(sender As Object, e As System.EventArgs) Handles imgClear.Click
        ClearAll()
    End Sub
#End Region

    Private Function checkForm(ByVal moduleID As Integer, ByVal formID As Integer) As Boolean
        Dim ltabHeader As AISTabHeader = New AISTabHeader
        For Each myTab As AISTabPanel In moduleTabs
            If (myTab.moduleID = moduleID) Then
                For Each chkBox As AISListItem In myTab.items
                    If (chkBox.formID = formID) Then
                        chkBox.myItem.Selected = True
                    End If
                Next
            End If
        Next
    End Function
    Private Sub ClearAll()
        txtGroupArName.Text = String.Empty
        txtGroupEnName.Text = String.Empty
        If Type = "I" Then
            imgSave.Enabled = True
            imgClear.Enabled = True
        ElseIf Type = "U" Then
            txtGroupArName.Enabled = True
            txtGroupEnName.Enabled = True
            pnlPermissions.Enabled = True
            imgSave.Enabled = True
            imgClear.Enabled = True
        ElseIf Type = "V" Then
            txtGroupArName.Enabled = False
            txtGroupEnName.Enabled = False
            pnlPermissions.Enabled = True
            imgSave.Enabled = False
            imgClear.Enabled = False
        End If
    End Sub

    ''' <summary>
    ''' Status of controls
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub DisableControls(type As String)
        If type = "V" Then
            txtGroupArName.Enabled = False
            txtGroupEnName.Enabled = False
            imgSave.Enabled = False
            imgClear.Enabled = False
        End If

    End Sub
    Private Sub LoadData()
        Dim obj As New SysUsersService.SysUsersServiceSoapClient

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As SysUsersService.MessageResultOfSYSApprovalGroup = obj.GetApprovalGroupByID(Group_Id)
        data = MessageResult.Data
        ViewState("dt") = data
        If (Not data Is Nothing) Then
            If (data.Rows.Count > 0) Then
                ClearAll()
                If (Not IsDBNull(data.Rows(0)("ApprovalGroupID"))) Then
                    Group_Id = data.Rows(0)("ApprovalGroupID")
                End If
                If (Not IsDBNull(data.Rows(0)("Desc_Ar"))) Then
                    txtGroupArName.Text = data.Rows(0)("Desc_Ar")
                End If
                If (Not IsDBNull(data.Rows(0)("Desc_En"))) Then
                    txtGroupEnName.Text = data.Rows(0)("Desc_En")
                End If
            End If
        End If
    End Sub
End Class
