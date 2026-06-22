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
    Private _sysModules As SYSModules
    Private chkList As CheckBoxList
    Public lang As Integer = Nothing
    Dim tabcontainer As AjaxControlToolkit.TabContainer
    Private moduleTabs As List(Of SmartV.Security.UI.AISTabPanel) = New List(Of SmartV.Security.UI.AISTabPanel)



    Public Property UTypeId() As String
        Get
            Return ViewState("UTypeId") 'hdnid.Value
        End Get
        Set(ByVal value As String)
            'hdnid.Value = value
            ViewState("UTypeId") = value
        End Set
    End Property


    Public Property Group_Id() As Integer
        Get
            Return ViewState("ID") 'hdnid.Value
        End Get
        Set(ByVal value As Integer)
            'hdnid.Value = value
            ViewState("ID") = value
        End Set
    End Property

    Public Property Group() As Integer
        Get
            Return ViewState("Group") 'hdnid.Value
        End Get
        Set(ByVal value As Integer)
            'hdnid.Value = value
            ViewState("Group") = value
        End Set
    End Property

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

    Private Property dataAUtpye() As DataTable
        Get
            Return ViewState("dtAUtpye")
        End Get
        Set(ByVal value As DataTable)
            ViewState("dtAUtpye") = value
        End Set
    End Property

    Private Property OldPrivilages() As DataTable
        Get
            Return ViewState("OldPrivilages")
        End Get
        Set(ByVal value As DataTable)
            ViewState("OldPrivilages") = value
        End Set
    End Property

    Private Property NewPrivilages() As DataTable
        Get
            Return ViewState("NewPrivilages")
        End Get
        Set(ByVal value As DataTable)
            ViewState("NewPrivilages") = value
        End Set
    End Property

    Public Property pUserID() As Integer
        Get
            Return ViewState("pUserID")
        End Get
        Set(ByVal value As Integer)
            ViewState("pUserID") = value
        End Set
    End Property

    Public Property Status() As Integer
        Get
            Return ViewState("Status")
        End Get
        Set(ByVal value As Integer)
            ViewState("Status") = value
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

    Public Property Desc_Ar() As String
        Get
            Return ViewState("Desc_Ar")
        End Get
        Set(ByVal value As String)
            ViewState("Desc_Ar") = value
        End Set
    End Property

    Public Property Desc_En() As String
        Get
            Return ViewState("Desc_En")
        End Get
        Set(ByVal value As String)
            ViewState("Desc_En") = value
        End Set
    End Property





    Protected Overrides Sub OnInit(ByVal e As EventArgs)
        'loadTabs()
        MyBase.OnInit(e)
        Me.Page.RegisterRequiresControlState(Me)
    End Sub

    Protected Sub Page_PreInit(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreInit
        loadTabs()
    End Sub


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If SessionVariables.CultureInfo.Value = "en-US" Then
            lang = 0
        Else
            lang = 1
        End If
        Dim formID As String = "18"
        If SessionVariables.LoginUser Is Nothing Or Not SmartV.Security.SYSForms.IsAccessible(formID) Then
            Response.Redirect("~/default/Logout.aspx")
        End If
        CtlTab.Controls.Add(tabcontainer)
        chkList.CssClass = "ui-checkbox"
        pUserID = SessionVariables.LoginUser.ID
        If Not Me.Page.IsPostBack Then
            Desc_Ar = ""
            Desc_En = ""
            Group_Id = 0
            Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
            If securl("GroupID") <> "" Then
                Group_Id = securl("GroupID")
            End If
            If securl("Type") <> "" Then
                Type = securl("Type")
                If Type = "U" Then
                    LoadData()
                ElseIf Type = "V" Then
                    imgClear.Visible = False
                    imgSave.Visible = False
                    LoadData()
                    DisableControls(Type)
                Else
                    ClearAll()
                End If
            End If
        End If
    End Sub

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        _sysGroup = New SYSGroups
        _sysPrivilege = New SysUsersService.SYSPrivilege
        Dim errNo As Integer = Nothing
        'For i As Integer = 0 To gvGroups.Rows.Count - 1
        '    If CType(gvGroups.Rows(i).FindControl("chkGroup"), CheckBox).Checked Then
        '        _sysPrivilege.GroupId = CInt(CType(gvGroups.Rows(i).FindControl("lblGroupID"), Label).Text)
        '        dac.beginTransaction()
        '        errNo = _sysPrivilege.Delete()
        '        If errNo <> 0 Then
        '            dac.rollBackTransaction()
        '            If SessionVariables.CultureInfo.Value = "en-US" Then
        '                CtlCommon.ShowMessage(Me.Page, "Failed to delete privileges :- " & CType(gvGroups.Rows(i).FindControl("lnkGroupEnName"), LinkButton).Text)
        '            Else
        '                CtlCommon.ShowMessage(Me.Page, "خطأ أثناء حذف الصلاحية :- " & CType(gvGroups.Rows(i).FindControl("lnkGroupEnName"), LinkButton).Text)
        '            End If
        '            Exit Sub
        '        End If
        '        _sysGroup.GroupId = CInt(CType(gvGroups.Rows(i).FindControl("lblGroupID"), Label).Text)
        '        errNo = _sysGroup.delete
        '        If errNo <> 0 Then
        '            dac.rollBackTransaction()
        '            If SessionVariables.CultureInfo.Value = "en-US" Then
        '                CtlCommon.ShowMessage(Me.Page, "Failed to delete group :- " & CType(gvGroups.Rows(i).FindControl("lnkGroupEnName"), LinkButton).Text)
        '            Else
        '                CtlCommon.ShowMessage(Me.Page, "خطأ أثناء حذف المجموعة :- " & CType(gvGroups.Rows(i).FindControl("lnkGroupEnName"), LinkButton).Text)
        '            End If
        '            Exit Sub
        '        Else
        '            dac.commitTransaction()
        '            'objEventLogBLL = New EventTypeBLL
        '            'objEventLogDAL = New EventTypeDAL
        '            'With objEventLogBLL
        '            '    .ArabicName = "Successfully delete user " & CType(gvGroups.Rows(i).FindControl("lnkGroupEnName"), LinkButton).Text
        '            '    .EnglishName = "تم حذف البعثة " & CType(gvGroups.Rows(i).FindControl("lnkGroupEnName"), LinkButton).Text
        '            '    .UserID = pUserID
        '            '    .ActionType = 4
        '            'End With
        '            'objEventLogDAL.InsertEventLog(objEventLogBLL)
        '            If SessionVariables.CultureInfo.Value = "en-US" Then
        '                CtlCommon.ShowMessage(Me.Page, "Successfully delete user group :- " & CType(gvGroups.Rows(i).FindControl("lnkGroupEnName"), LinkButton).Text)
        '            Else
        '                CtlCommon.ShowMessage(Me.Page, "تم حذف البعثة  :- " & CType(gvGroups.Rows(i).FindControl("lnkGroupEnName"), LinkButton).Text)
        '            End If
        '        End If
        '    End If
        'Next
        ClearAll()
    End Sub


    Protected Sub imgSave_Click(sender As Object, e As System.EventArgs) Handles imgSave.Click
        Dim obj As New SysUsersService.SysUsersServiceSoapClient
        _sysGroup = New SYSGroups
        _sysPrivilege = New SysUsersService.SYSPrivilege
        Dim icounter As Integer = 0
        Dim iUType As String = Nothing
        Dim uType As String = Nothing
        Dim errNo As Integer
        With _sysPrivilege
            .EnglishName = txtGroupEnName.Text
            .ArabicName = txtGroupArName.Text
            .GroupType = 1 'Minitry User 2 Embassys users
            .iUtype = iUType
            .Utype = uType
            .Icounter = icounter
            If chkActive.Checked = True Then
                .Status = 1
            Else
                .Status = 0
            End If
            .SavePerv = 1
            .DeletePerv = 1
            .ApprovePerv = 1
            .PrintPerv = 1
            .EmbId = -1
            If chkAdmin.Checked = True Then
                .Isadmin = 1
            Else
                .Isadmin = 0
            End If

            If chkWatchListDelete.Checked = True Then
                .AllowWatchListDelete = 1
            Else
                .AllowWatchListDelete = 0
            End If

            If chkWatchListGlobal.Checked = True Then
                .IsWatchListGlobal = 1
            Else
                .IsWatchListGlobal = 0
            End If

            Dim qryString As String = String.Empty
            Dim counter As Integer = 0
            Dim formIdGrp As String = ""
            For Each myTab As AISTabPanel In moduleTabs
                For Each chkBox As AISListItem In myTab.items
                    If chkBox.myItem.Selected Then
                        .FormId = chkBox.formID
                        counter = counter + 1
                        formIdGrp = formIdGrp + chkBox.formID.ToString() + ","
                    End If
                Next
            Next
            .FormIDGrp = formIdGrp
            .Counter = counter
            .VipVisitType = 1 ' ddlVisitType.SelectedValue
            'If counter > 0 Then
            If Group_Id = 0 Then
                Dim MessageResult As SysUsersService.MessageResultOfSYSPrivilege = obj.SaveUserGroup(_sysPrivilege, lang)
                errNo = MessageResult.ErrorCode
            Else
                _sysPrivilege.GroupId = Group_Id
                Dim MessageResult As SysUsersService.MessageResultOfSYSPrivilege = obj.SaveUserGroup(_sysPrivilege, lang)
                errNo = MessageResult.ErrorCode
            End If
            'Else

            '    Messages.ShowMessage(GetGlobalResourceObject("Strings", "SelectPrivileges"), Messages.info, Me)
            '    Exit Sub
            'End If
        End With
        If errNo = 0 Then
            Dim strEnglish, strArabic As String
            Dim Etype As Integer
            If Group_Id = 0 Then
                Etype = 2
                strArabic = "New user group " & Me.txtGroupArName.Text & " add to the system"
                strEnglish = "New user group " & Me.txtGroupEnName.Text & " add to the system"
            Else
                Etype = 3
                strArabic = "User group " & Me.txtGroupArName.Text & " updated to the system"
                strEnglish = "User group " & Me.txtGroupEnName.Text & " updated to the system"
            End If
            'objEventLogBLL = New EventTypeBLL
            'objEventLogDAL = New EventTypeDAL
            'With objEventLogBLL
            '    .ArabicName = strArabic
            '    .EnglishName = strEnglish
            '    .UserID = pUserID
            '    .ActionType = Etype
            'End With
            'objEventLogDAL.InsertEventLog(objEventLogBLL)
            If SessionVariables.CultureInfo.Value = "en-US" Then

                Messages.ShowMessage("Saved successfully", Messages.success, Me)
                SaveToHistory()
            Else

                Messages.ShowMessage("تم الحفظ بنجاح", Messages.success, Me)
                SaveToHistory()
            End If
            LoadData()
        ElseIf errNo = -1 Then
            If SessionVariables.CultureInfo.Value = "en-US" Then

                Messages.ShowMessage("Privileges already exists", Messages.info, Me)
            Else
                Messages.ShowMessage("الصلاحيات موجودة", Messages.info, Me)
            End If
        ElseIf errNo = -11 Then
            If SessionVariables.CultureInfo.Value = "en-US" Then

                Messages.ShowMessage("Group already exists", Messages.info, Me)
            Else
                Messages.ShowMessage("المجموعة موجودة مسبقا", Messages.info, Me)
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

    Private Sub LoadData()
        Dim objPrivilage As New SysUsersService.SysUsersServiceSoapClient
        objPrivilage.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        objPrivilage.ClientCredentials.UserName.Password = CtlCommon.ServicePassword
        'Dim MessageResult As SysUsersService.MessageResultOfSYSGroups = New SysUsersService.SysUsersServiceSoapClient().GetGroupByID(Group_Id)
        Dim MessageResult As SysUsersService.MessageResultOfSYSGroups = objPrivilage.GetGroupByID(Group_Id)
        data = MessageResult.Data
        ViewState("dt") = data
        If (Not data Is Nothing) Then
            If (data.Rows.Count > 0) Then
                ClearAll()
                _sysGroup = New SYSGroups
                Dim chkd As Boolean = True
                Dim dt As DataTable
                _sysGroup.GroupId = Group_Id
                Dim MessageResultPrivileges As SysUsersService.MessageResultOfSYSGroups = objPrivilage.GetGroupPrivileges(Group_Id)
                dt = MessageResultPrivileges.Data
                OldPrivilages = dt
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    For Each dRow As DataRow In dt.Rows
                        Dim formID As Integer = dRow.Item(1)
                        Dim moduleID As Integer = dRow.Item(2)
                        If Not checkForm(moduleID, formID) Then
                            chkd = False
                        End If
                    Next
                End If
                For Each myTab As AISTabPanel In moduleTabs
                    For Each chkBox As AISListItem In myTab.items
                        If chkBox.myItem.Selected Then
                            chkd = True
                        Else
                            chkd = False
                            Exit For
                        End If
                    Next
                Next
                If (Not IsDBNull(data.Rows(0)("Desc_Ar"))) Then
                    txtGroupArName.Text = data.Rows(0)("Desc_Ar")
                End If
                If (Not IsDBNull(data.Rows(0)("Desc_En"))) Then
                    txtGroupEnName.Text = data.Rows(0)("Desc_En")
                End If
                If (Not IsDBNull(data.Rows(0)("Status"))) Then
                    Dim status As Integer = data.Rows(0)("Status")
                    If status = 1 Then
                        chkActive.Checked = True
                    Else
                        chkActive.Checked = False
                    End If
                End If
                chkAdmin.Checked = data.Rows(0)("IsAdmin")

                If data.Rows(0)("IsWatchListGlobal").ToString = 1 Then
                    chkWatchListGlobal.Checked = 1
                Else
                    chkWatchListGlobal.Checked = 0
                End If

                If data.Rows(0)("AllowWatchListDelete").ToString = 1 Then
                    chkWatchListDelete.Checked = 1
                Else
                    chkWatchListDelete.Checked = 0
                End If

                'If data.Rows(0)("VipVisitType").ToString > 0 Then
                '    ddlVisitType.SelectedValue = data.Rows(0)("VipVisitType").ToString
                'End If
            End If
        End If
    End Sub

    Private Sub loadTabs()
        tabcontainer = New AjaxControlToolkit.TabContainer
        If SessionVariables.CultureInfo.Value = "en-US" Then
            lang = 0
        Else
            lang = 1
        End If
        Dim countZones As Integer = 0

        _sysModules = New SYSModules
        _sysPrivilege = New SysUsersService.SYSPrivilege
        Dim dt As DataTable
        Dim dtPaivilege As DataTable = Nothing
        Dim objModule As New SysUsersService.SysUsersServiceSoapClient

        objModule.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        objModule.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As SysUsersService.MessageResultOfSYSModules = objModule.GetLoadModules(lang)
        dt = MessageResult.Data
        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            For i As Integer = 0 To dt.Rows.Count - 1
                Dim tab As AISTabPanel = New AISTabPanel
                tab.Visible = True
                tab.moduleID = dt.Rows(i).Item(0)
                'If tab.moduleID <> 3 Then
                chkList = New CheckBoxList
                If SessionVariables.CultureInfo.Value = "en-US" Then
                    Dim objPrivilage As New SysUsersService.SysUsersServiceSoapClient

                    objPrivilage.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                    objPrivilage.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                    Dim MessageResultPrivilage As SysUsersService.MessageResultOfSYSPrivilege = objPrivilage.GetFormsBelongModule(1, dt.Rows(i).Item(0), CtlCommon.Lang.EN)
                    dtPaivilege = MessageResultPrivilage.Data
                Else
                    Dim objPrivilage As New SysUsersService.SysUsersServiceSoapClient

                    objPrivilage.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                    objPrivilage.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                    Dim MessageResultPrivilage As SysUsersService.MessageResultOfSYSPrivilege = objPrivilage.GetFormsBelongModule(1, dt.Rows(i).Item(0), CtlCommon.Lang.AR)
                    dtPaivilege = MessageResultPrivilage.Data
                End If
                If dtPaivilege IsNot Nothing AndAlso dtPaivilege.Rows.Count > 0 Then
                    For j As Integer = 0 To dtPaivilege.Rows.Count - 1
                        Dim list As New AISListItem
                        'countZones = _sysPrivilege.GetZonesCount(dtPaivilege.Rows(j).Item(0))
                        'If countZones > 0 Then
                        '    'list.myItem.Text = dtPaivilege.Rows(j).Item(1).ToString & " <a href='#' onclick='return javascript:windowOO('" & dtPaivilege.Rows(j).Item(0) & "') target='_blank'  > ..Zones.. </a>"
                        '    If SessionVariables.CultureInfo.Value = "en-US" Then
                        '        list.myItem.Text = dtPaivilege.Rows(j).Item(1).ToString & " <a OnClick='javascript:newwindow(" & dtPaivilege.Rows(j).Item(0) & ")' style='text-decoration:underline;cursor:hand;' target='_blank'  > ..Zones.. </a>"
                        '    Else
                        '        list.myItem.Text = dtPaivilege.Rows(j).Item(1).ToString & " <a OnClick='javascript:newwindow(" & dtPaivilege.Rows(j).Item(0) & ")' style='text-decoration:underline;cursor:hand;' target='_blank'  > ..أقسام الصفحة.. </a>"
                        '    End If

                        '    'list.myItem.Text = dtPaivilege.Rows(j).Item(1).ToString & " <input id='1' type='button' onclick='javascript:window.open('Zones.aspx','popup','width=370,height=230,left=175,top=175,resizable=no');' value='..Zones..' /> "
                        'Else
                        list.myItem.Text = dtPaivilege.Rows(j).Item(1).ToString
                        ' End If
                        list.myItem.Value = dtPaivilege.Rows(j).Item(0)

                        list.formID = dtPaivilege.Rows(j).Item(0)
                        tab.items.Add(list)

                        chkList.Items.Add(list.myItem)

                        list = Nothing
                    Next

                    countZones = 0
                    chkList.RepeatDirection = RepeatDirection.Vertical
                    chkList.RepeatColumns = 4
                    chkList.RepeatLayout = RepeatLayout.Table
                    chkList.AutoPostBack = False
                    chkList.Visible = True
                    chkList.CssClass = "ui-checkbox"

                    ' AddHandler chkList.SelectedIndexChanged, AddressOf chkList_SelectedIndexChanged
                    chkList.ID = "cbl" & dt.Rows(i).Item(1).ToString & i
                    tab.Controls.Add(chkList)
                    'End If
                    'tab.HeaderTemplate = New AISTabHeader(i, dt.Rows(i).Item(2).ToString)
                    tab.HeaderText = dt.Rows(i).Item(1).ToString
                    tabcontainer.Tabs.Add(tab)
                    moduleTabs.Add(tab)
                    Dim objTabHeader As New AISTabHeader
                    'tab.CssClass = "tabBackcont"
                    'chkList.CssClass = "titletxtblacktabNormal"
                End If
            Next
        End If
        tabcontainer.Width = Unit.Percentage(100)
    End Sub



    Private Sub ClearAll()
        txtGroupArName.Text = String.Empty
        txtGroupEnName.Text = String.Empty
        ClearTabs()
        chkActive.Checked = True
        If Type = "U" Then
            txtGroupArName.Enabled = True
            txtGroupEnName.Enabled = True
            chkActive.Enabled = True
            pnlPermissions.Enabled = True
            imgSave.Enabled = True
            imgClear.Enabled = True
        ElseIf Type = "V" Then
            txtGroupArName.Enabled = False
            txtGroupEnName.Enabled = False
            chkActive.Enabled = False
            pnlPermissions.Enabled = True
            imgSave.Enabled = False
            imgClear.Enabled = False
        Else
            imgSave.Enabled = True
            imgClear.Enabled = True
        End If
    End Sub


    Private Sub DisableControls(type As String)
        If type = "V" Then
            txtGroupArName.Enabled = False
            txtGroupEnName.Enabled = False
            chkActive.Enabled = False
            chkAdmin.Enabled = False
            imgSave.Enabled = False
            imgClear.Enabled = False
            Dim tabHeader As AISTabHeader = New AISTabHeader
            Dim myTab As AISTabPanel = Nothing
            For Each myTab In moduleTabs
                For Each chkBox As AISListItem In myTab.items
                    chkBox.myItem.Enabled = False
                Next
            Next
        End If

    End Sub

    Private Sub ClearTabs()
        Dim tabHeader As AISTabHeader = New AISTabHeader
        Dim myTab As New AISTabPanel
        For Each myTab In moduleTabs
            For Each chkBox As AISListItem In myTab.items
                chkBox.myItem.Selected = False
            Next
        Next
        DirectCast(DirectCast(myTab.Parent, System.Web.UI.Control), AjaxControlToolkit.TabContainer).ActiveTab = DirectCast(DirectCast(myTab.Parent, System.Web.UI.Control), AjaxControlToolkit.TabContainer).Tabs(0)
    End Sub

    Private Sub SaveToHistory()
        Try
            Dim MessageResult As SysUsersService.MessageResultOfSYSPrivilege = New SysUsersService.SysUsersServiceSoapClient().GetAllFormsGroups()
            _sysGroup = New SYSGroups
            _sysPrivilege = New SysUsersService.SYSPrivilege 'SaveHistoryRecord
            _sysGroup.GroupId = Group_Id
            ' NewPrivilages = _sysGroup.GetPrivileges()
            Dim dtForms As New DataTable()
            dtForms = MessageResult.Data
            Dim OldFormID As String = ""
            Dim NewFormId As String = ""
            Dim isThere As Boolean = False
            For Each Nrow As DataRow In NewPrivilages.Rows
                isThere = False
                For i As Integer = 0 To OldPrivilages.Rows.Count - 1
                    If OldPrivilages.Rows(i)("FormID").ToString() = Nrow("FormID").ToString() Then
                        isThere = True
                    End If
                    NewFormId = Nrow("FormID").ToString()
                Next
                If isThere = False Then
                    Dim Expre As String = "formId = " & NewFormId
                    Dim foundRows As DataRow() = dtForms.Select(Expre)
                    _sysPrivilege.PrivDescAr = foundRows(0)("Module_Desc_Ar").ToString() & " - " & foundRows(0)("Desc_Ar").ToString()
                    _sysPrivilege.PrivDescEn = foundRows(0)("Module_Desc_En").ToString() & " - " & foundRows(0)("Desc_En").ToString()
                    _sysPrivilege.PrivType = "إضافة"
                    _sysPrivilege.Affected = txtGroupArName.Text
                    _sysPrivilege.PrevValue = "لا يوجد"
                    _sysPrivilege.NewValue = "يوجد"
                    Dim objPrivilage As New SysUsersService.SysUsersServiceSoapClient

                    objPrivilage.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                    objPrivilage.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                    Dim MsgrsltPrivilageH As SysUsersService.MessageResultOfSYSPrivilege = objPrivilage.SaveFormsHistoryRecord(_sysPrivilege, txtGroupArName.Text, "إضافة", "لا يوجد", "يوجد")
                End If
            Next
            isThere = False
            For Each Nrow As DataRow In OldPrivilages.Rows
                isThere = False
                For i As Integer = 0 To NewPrivilages.Rows.Count - 1
                    If NewPrivilages.Rows(i)("FormID").ToString() = Nrow("FormID").ToString() Then
                        isThere = True
                    End If
                    OldFormID = Nrow("FormID").ToString()
                Next
                If isThere = False Then
                    Dim Expre As String = "formId = " & OldFormID
                    Dim foundRows As DataRow() = dtForms.Select(Expre)
                    _sysPrivilege.PrivDescAr = foundRows(0)("Module_Desc_Ar").ToString() & " - " & foundRows(0)("Desc_Ar").ToString()
                    _sysPrivilege.PrivDescEn = foundRows(0)("Module_Desc_En").ToString() & " - " & foundRows(0)("Desc_En").ToString()
                    _sysPrivilege.PrivType = "حذف"
                    _sysPrivilege.Affected = txtGroupArName.Text
                    _sysPrivilege.PrevValue = "يوجد"
                    _sysPrivilege.NewValue = "لا يوجد"

                    Dim objPrivilage As New SysUsersService.SysUsersServiceSoapClient

                    objPrivilage.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                    objPrivilage.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                    Dim MsgrsltPrivilageH As SysUsersService.MessageResultOfSYSPrivilege = objPrivilage.SaveFormsHistoryRecord(_sysPrivilege, txtGroupArName.Text, "إضافة", "لا يوجد", "يوجد")
                End If
            Next
        Catch ex As Exception
            Dim pagePath(1) As String
            Dim i As Integer = ex.StackTrace.IndexOf(" in ")
            Dim lasti As Integer = ex.StackTrace.IndexOf(":line ")
            pagePath(0) = ex.StackTrace
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name & " --Page:" & pagePath(0))
        End Try
    End Sub


    Protected Function CheckNullEmb(ByVal objGrid As Object) As String
        If Object.ReferenceEquals(objGrid, DBNull.Value) Then
            If lang = 1 Then
                Return "No Embassy"
            Else
                Return ""
            End If
        Else
            Return objGrid
        End If
    End Function
    Protected Function CheckNullCountry(ByVal objGrid As Object) As String
        If Object.ReferenceEquals(objGrid, DBNull.Value) Then
            If lang = 1 Then
                Return "No Country"
            Else
                Return ""
            End If
        Else
            Return objGrid
        End If
    End Function
    Protected Function CheckNullCard(ByVal objGrid As Object) As String
        If Object.ReferenceEquals(objGrid, DBNull.Value) Then
            If lang = 1 Then
                Return "NoCardAssign"
            Else
                Return ""
            End If
        Else
            Return objGrid
        End If
    End Function

End Class
