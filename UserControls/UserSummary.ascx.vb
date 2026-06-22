
Imports System.Data.SqlClient
Imports System.Reflection
Imports SmartV.UTILITIES
Imports System.Data
Imports Telerik.Web.UI.Calendar

Partial Class UserControls_UserSummary
    Inherits System.Web.UI.UserControl



    Protected Sub UserControls_UserSummary_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            raddateSearch.SelectedDate = DateTime.Now
            GenerateDateLabel(DateTime.Now)
        End If

    End Sub

    Protected Sub RadDateTimePicker1_SelectedDateChanged(ByVal sender As Object, ByVal e As SelectedDateChangedEventArgs) Handles raddateSearch.SelectedDateChanged

        If (e.NewDate = Nothing) Then
            GenerateDateLabel(DateTime.Now)
        Else

            GenerateDateLabel(e.NewDate)
        End If
    End Sub

    Public Sub GenerateDateLabel(ByVal theDate As Date)
        Dim Day As String
        Dim Resorce As String
        Day = theDate.DayOfWeek
        If SessionVariables.CultureInfo.Value = "en-US" Then
            If (Day = "0") Then
                Day = "Sunday"
            End If
            If (Day = "1") Then
                Day = "Monday"
            End If
            If (Day = "2") Then
                Day = "Tuesday"
            End If
            If (Day = "3") Then
                Day = "Wednesday"
            End If
            If (Day = "4") Then
                Day = "Thursday"
            End If
            If (Day = "5") Then
                Day = "Friday"
            End If
            If (Day = "6") Then
                Day = "Saturday"
            End If
        Else
            If (Day = "0") Then
                Day = "الأحد"
            End If
            If (Day = "1") Then
                Day = "الإثنين"
            End If
            If (Day = "2") Then
                Day = "الثلاثاء"
            End If
            If (Day = "3") Then
                Day = "الأربعاء"
            End If
            If (Day = "4") Then
                Day = "الخميس"
            End If
            If (Day = "5") Then
                Day = "الجمعة"
            End If
            If (Day = "6") Then
                Day = "السبت"
            End If
        End If

        Resorce = GetLocalResourceObject("lblvisit").ToString()
        lblvisit0.Text = Resorce.Replace("###", Day) + " : "
        lblvisit.Text = Day + " " + theDate.ToString("dd/MM/yyyy")

        'LoadBuildingsForSummery()
        LoadInfo(theDate)
    End Sub

    'Public Sub LoadBuildingsForSummery()
    '    Try

    '        ddlLocation.Items.Clear()
    '        ddlLocation.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))

    '        Dim MessageResult As LookupService.MessageResultOfLkpBuildings = New LookupService.LookupServiceSoapClient().GetBuildingsForSummery(SessionVariables.LoginUser.ID, SessionVariables.LoginUser.UserType)
    '        If MessageResult.Data IsNot Nothing AndAlso MessageResult.Data.Rows.Count > 0 Then
    '            ddlLocation.DataTextField = "DescEn"
    '            ddlLocation.DataValueField = "BuildingID"
    '            ddlLocation.DataSource = MessageResult.Data
    '            ddlLocation.DataBind()
    '            If SessionVariables.LoginUser.UserType = 2 Then
    '                ddlLocation.SelectedIndex = 1
    '            Else
    '                ddlLocation.SelectedValue = SessionVariables.LoginUser.BuildingID
    '            End If
    '        Else
    '            ddlLocation.Visible = False
    '        End If


    '    Catch ex As Exception
    '        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
    '    End Try

    'End Sub

    Protected Sub LoadInfo(theDate)
        lblexpected.Text = 0
        lblsum.Text = 0
        lblin.Text = 0
        lblout.Text = 0
        lblVipTotal.Text = 0
        ' Dim MessageReult As SysUsersService.MessageResultOfSYSUsers = New SysUsersService.SysUsersServiceSoapClient().GetVisitSummary(SessionVariables.LoginUser.ID)
        Try

            Dim obj As New SysUsersService.SysUsersServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As SysUsersService.MessageResultOfSYSUsers = obj.GetVisitSummaryWLocation_WithDate(SessionVariables.LoginUser.ID, SessionVariables.LoginUser.BuildingID, theDate)
            Dim Data As DataTable = MessageReult.Data
            If Data IsNot Nothing AndAlso Data.Rows.Count > 0 Then
                lblexpected.Text = Data.Rows(0)("Expected")
                lblin.Text = Data.Rows(0)("CheckedIn")
                lblout.Text = Data.Rows(0)("CheckedOut")
            End If
            lblsum.Text = Convert.ToInt32(lblexpected.Text) + Convert.ToInt32(lblin.Text) + Convert.ToInt32(lblout.Text)
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As SysUsersService.MessageResultOfSYSUsers = obj.VipVisitSummary_WithDate(SessionVariables.LoginUser.ID, SessionVariables.LoginUser.BuildingID, theDate)
            Dim Data As DataTable = MessageReult.Data
            If Data IsNot Nothing AndAlso Data.Rows.Count > 0 Then
                lblVipTotal.Text = Data.Rows(0)("VipTotal")
            End If
            lblsum.Text = Convert.ToInt32(lblsum.Text) + Convert.ToInt32(lblVipTotal.Text)
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

        lblvisit1.Text = " - " & lblsum.Text & IIf(SessionVariables.CultureInfo.Value = "en-US", " Visits", " زيارة")

    End Sub



    'Protected Sub ddlLocation_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlLocation.SelectedIndexChanged
    '    LoadInfo()
    'End Sub
End Class
