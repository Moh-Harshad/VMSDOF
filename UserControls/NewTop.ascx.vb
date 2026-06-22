Imports System.Data
Imports CipherSecurity
Imports SmartV.UTILITIES
Imports Telerik.Web.UI

Partial Class UserControls_NewTop
    Inherits System.Web.UI.UserControl

    Dim ModuleRadPanelItem_Home As New Telerik.Web.UI.RadMenuItem
    Dim ModuleRadPanelItem As New Telerik.Web.UI.RadMenuItem
    Dim FormRadPanelItem As New Telerik.Web.UI.RadMenuItem
    Dim SubFormRadPanelItem As New Telerik.Web.UI.RadMenuItem


#Region "Methods"

    Public Sub BuildMenu()
        Dim moduleDT As DataTable
        Dim moduleName As String

        Dim moduleID As Integer
        Dim formID As Integer
        Dim subFormID As Integer
        Dim allowedPages As String = ","
        Dim modHome As New Telerik.Web.UI.RadMenuItem

        If SessionVariables.CultureInfo.Value = "en-US" Then
            modHome.Text = "<span class='icon-homeicon icontxt'>" & "<span class='iconlabel'>Home</span>" & "</span>"
        Else
            modHome.Text = "<span class='icon-homeicon icontxt'>" & "<span class='iconlabel'>الصفحة الرئيسيـة</span>" & "</span>"
        End If
        modHome.NavigateUrl = "../Default/Default.aspx"

        ' modHome.ImageUrl = "../Images/Icons/Home.png"
        rpbMenu.Items.Add(modHome)

        If SessionVariables.LoginUser.UserType = 2 Then
            Dim DashboardMenu As New Telerik.Web.UI.RadMenuItem
            With DashboardMenu
                If SessionVariables.CultureInfo.Value = "en-US" Then
                    .Text = "<span class='icon-dashboardicon icontxt'>" & "<span class='iconlabel'>Dashboard</span>" & "</span>"
                Else
                    .Text = "<span class='icon-dashboardicon icontxt'>" & "<span class='iconlabel'>لوحة القيادة</span>" & "</span>"
                End If
                .NavigateUrl = "../Visits/Dashboard.aspx"
                '.ImageUrl = "../Images/Icons/LinkAddo.png"
            End With
            rpbMenu.Items.Add(DashboardMenu)
        End If





        'If SessionVariables.LoginUser.UserType = 6 Then
        '    Dim QuickCheckIn As New Telerik.Web.UI.RadMenuItem
        '    With QuickCheckIn
        '        If SessionVariables.CultureInfo.Value = "en-US" Then
        '            .Text = "Quick Check In"
        '        Else
        '            .Text = "الدخول السريع"
        '        End If
        '        .NavigateUrl = "../Visits/QuickCheckIn.aspx"
        '        .ImageUrl = "../Images/Icons/LinkAddnew.png"


        '    End With

        '    rpbMenu.Items.Add(QuickCheckIn)
        'End If

        Dim ModClass As String




        Dim ds As DataSet

        If Session("ModuleDT") Is Nothing Then
            Dim obj As New SysUsersService.SysUsersServiceSoapClient
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResultOfSYSUsers As SysUsersService.MessageResultOfSYSUsers = obj.GetMenueByGroupID(SessionVariables.LoginUser.GroupId)

            ds = MessageResultOfSYSUsers.ds
            Session("ModuleDT") = ds
        Else
            ds = Session("ModuleDT")
        End If

        moduleDT = ds.Tables(0)
        Dim datatable_All As DataTable = ds.Tables(1)
        Dim formsDT() As DataRow
        Dim subFormsDT() As DataRow
        Dim i As Integer
        Dim j, k As Integer
        j = 0
        For Each row In moduleDT.Rows
            Dim moduleRadPanelItem As New Telerik.Web.UI.RadMenuItem
            moduleID = moduleDT.Rows(j)("ModuleID")

            If SessionVariables.CultureInfo.Value = "en-US" Then
                moduleName = Server.HtmlEncode(moduleDT.Rows(j)("Module_En").ToString)
            Else
                moduleName = Server.HtmlEncode(moduleDT.Rows(j)("Module_Ar").ToString)
            End If

            If Not IsDBNull(moduleDT.Rows(j)("icon")) AndAlso Not IsNothing(moduleDT.Rows(j)("icon")) Then
                ' Fix: HtmlEncode icon class from DB — used inside HTML attribute
                ModClass = Server.HtmlEncode(moduleDT.Rows(j)("icon").ToString)
                moduleRadPanelItem.Text = "<span class='" & ModClass & " icontxt'><span class='iconlabel'>" & moduleName & "</span></span>"
            Else
                moduleRadPanelItem.Text = moduleName
            End If
            formsDT = datatable_All.Select("ModuleID=" & moduleID & " and ParentID=0 ", "FormOrder asc")
            i = 0
            For Each row2 In formsDT
                Dim formRadPanelItem As New Telerik.Web.UI.RadMenuItem
                ' Fix: HtmlEncode form name from DB before rendering in HTML
                If SessionVariables.CultureInfo.Value = "en-US" Then
                    formRadPanelItem.Text = Server.HtmlEncode(formsDT(i)("Form_En").ToString)
                Else
                    formRadPanelItem.Text = Server.HtmlEncode(formsDT(i)("Form_Ar").ToString)
                End If

                'Done By Mohammad Daher ===> 10/1/2016
                'to encrypt the visit type url
                If formsDT(i)("FormPath").ToString.Contains("?") Then
                    If formsDT(i)("FormID").ToString <> "247" Then
                        Dim secure As New SecureUrl(formsDT(i)("FormPath").ToString)
                        formRadPanelItem.NavigateUrl = secure.ToString
                    Else
                        formRadPanelItem.NavigateUrl = formsDT(i)("FormPath")
                    End If

                Else
                    formRadPanelItem.NavigateUrl = formsDT(i)("FormPath")
                End If

                '  formRadPanelItem.Target = "right"
                ' Fix: HtmlEncode icon URL from DB before assigning to ImageUrl
                If Not IsDBNull(formsDT(i)("icon")) AndAlso Not IsNothing(formsDT(i)("icon")) Then
                    formRadPanelItem.ImageUrl = Server.HtmlEncode(formsDT(i)("icon").ToString)
                End If
                formID = formsDT(i)("FormID")
                If Not allowedPages.Contains("," & formID & ",") Then
                    allowedPages = allowedPages & formID & ","
                End If
                subFormsDT = datatable_All.Select("ModuleID=" & moduleID & " and ParentID=" & formID, "FormOrder asc")
                k = 0
                If subFormsDT.Length > 0 Then
                    For Each row3 In subFormsDT
                        Dim subFormRadPanelItem As New Telerik.Web.UI.RadMenuItem

                        ' Fix: HtmlEncode sub form name from DB before rendering in HTML
                        If SessionVariables.CultureInfo.Value = "en-US" Then
                            subFormRadPanelItem.Text = Server.HtmlEncode(Trim(subFormsDT(k)("Form_En").ToString))
                        Else
                            subFormRadPanelItem.Text = Server.HtmlEncode(Trim(subFormsDT(k)("Form_Ar").ToString))
                        End If
                        subFormRadPanelItem.NavigateUrl = Trim(subFormsDT(k)("FormPath"))

                        ' subFormRadPanelItem.Target = "right"                       
                        subFormID = subFormsDT(k)("FormID")
                        If Not allowedPages.Contains("," & subFormID & ",") Then
                            allowedPages = allowedPages & subFormID & ","
                        End If
                        formRadPanelItem.Items.Add(subFormRadPanelItem)
                        k = k + 1
                    Next
                End If

                'If moduleID = 13 Then
                '    moduleRadPanelItem.NavigateUrl = New SecureUrl("../Visits/NewVisit.aspx?VisitType=2").ToString()

                'Else
                If moduleID = 15 Then
                    moduleRadPanelItem.NavigateUrl = "../Visits/HostSearch.aspx"

                Else
                    moduleRadPanelItem.Items.Add(formRadPanelItem)
                End If

                i = i + 1
            Next
            rpbMenu.Items.Add(moduleRadPanelItem)
            j = j + 1
        Next



        'Dim moduleRadPanelItemPassword As New Telerik.Web.UI.RadMenuItem
        'With moduleRadPanelItemPassword
        '    If SessionVariables.CultureInfo.Value = "en-US" Then
        '        .Text = "<span class='icon-profileico icontxt'><span class='path1'></span><span class='path2'></span><span class='path3'></span><span class='path4'></span>" & _
        '                "<span class='path5'></span><span class='path6'></span><span class='path7'></span><span class='path8'></span><span class='path9'></span>" & _
        '                "<span class='iconlabel'>My profile</span>" & "</span>"
        '    Else 
        '        .Text = "<span class='icon-profileico icontxt'><span class='path1'></span><span class='path2'></span><span class='path3'></span><span class='path4'></span>" & _
        '                "<span class='path5'></span><span class='path6'></span><span class='path7'></span><span class='path8'></span><span class='path9'></span>" & _
        '                "<span class='iconlabel'>ملفي الشخصي</span>" & "</span>"

        '    End If
        '    .NavigateUrl = "../Security/MyProfile.aspx"
        '    '.ImageUrl = "../Images/Icons/password.png"
        'End With



        'rpbMenu.Items.Add(moduleRadPanelItemPassword)

        'Dim moduleRadPanelItemSignOut As New Telerik.Web.UI.RadMenuItem
        'moduleRadPanelItemSignOut.Value = 1201
        'With moduleRadPanelItemSignOut
        '    If SessionVariables.CultureInfo.Value = "en-US" Then
        '        .Text = "<span class='icon-signout icontxt'>" & "<span class='iconlabel'>Sign out</span>" & "</span>"
        '    Else
        '        .Text = "<span class='icon-signout icontxt'>" & "<span class='iconlabel'>تسجيل الخروج</span>" & "</span>"
        '    End If
        '    .NavigateUrl = "~/Default/Logout.aspx"
        '    ' .ImageUrl = "../Images/Icons/Logout.png"

        'End With
        'rpbMenu.Items.Add(moduleRadPanelItemSignOut)
        SessionVariables.LoginUser.AllowedFormsIDs = allowedPages
    End Sub

#End Region
#Region "PageControlEvents"
#End Region

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then

            BuildMenu()

        End If
    End Sub

    Private Sub rpbMenu_ItemDataBound(sender As Object, e As RadMenuEventArgs) Handles rpbMenu.ItemDataBound

    End Sub
    'Protected Sub RadMenu1_ItemClick(sender As Object, e As Telerik.Web.UI.RadMenuEventArgs) Handles rpbMenu.ItemClick
    '    If (e.Item.Items.Count > 0) Then
    '        Dim Menu = sender
    '        Dim menuClientID = Menu.ClientID
    '        Dim menuItemText As String = e.Item.Text.Replace("<span class='icon-listicon icontxt'><span class='iconlabel'>", "").Replace("</span></span>", "")
    '        Dim Script As String = "tiger('" & menuClientID & "', '" & menuItemText & "');"
    '        ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), Script, True)
    '    End If
    'End Sub
End Class
