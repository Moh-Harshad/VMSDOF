
Imports System.Reflection
Imports SmartV.UTILITIES

Partial Class Visits_LiveDashboard
    Inherits BilingualPage

    Private Property SortBy() As String
        Get
            Return ViewState("SortBy")
        End Get
        Set(ByVal value As String)
            ViewState("SortBy") = value
        End Set
    End Property
    Private Property SortDirection() As String
        Get
            Return ViewState("SortDIrection")
        End Get
        Set(ByVal value As String)
            ViewState("SortDIrection") = value
        End Set
    End Property
    Private Property PageIndex() As Integer
        Get
            Return ViewState("PageIndex")
        End Get
        Set(ByVal value As Integer)
            ViewState("PageIndex") = value
        End Set
    End Property
    Public Property PageSize() As Integer
        Get
            Return ViewState("PageSize")
        End Get
        Set(ByVal value As Integer)
            ViewState("PageSize") = value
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
    Private Sub Visits_LiveDashboard_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not IsPostBack Then

            Dim formID As String = "269,"
            If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
                Response.Redirect("~/default/Logout.aspx", False)
            End If

            Try
                PageSize = ConfigurationManager.AppSettings.Get("GridViewPageSize")
            Catch ex As Exception
                PageSize = 10
            End Try

            If SessionVariables.CultureInfo.Value = "en-US" Then
                Lang = 0
                PageHeader1.HeaderText = "Live Dashboard for Today : " + Get_day()
            Else
                Lang = 1
                PageHeader1.HeaderText = "لوحة القيادة مباشر لليوم: " + Get_day()

            End If
            gvDashBoard.PageSize = PageSize


        End If
        DashBoardBind()
    End Sub
    Function Get_day() As String
        Dim theDate As Date
        theDate = Date.Today
        Dim Day As String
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


        Get_day = Day + " " + theDate.ToString("dd/MM/yyyy")
    End Function

    Public Sub DashBoardBind()
        Try
            Dim obj As New DashboardService.DashboardServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As DashboardService.MessageResultOfDashboard = obj.Dashboard_Live(Lang)
            gvDashBoard.DataSource = MessageResult.Data
            gvDashBoard.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf(" \ ") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    Protected Sub gvDashBoard_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvDashBoard.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Try

                If IsDBNull(DataBinder.Eval(e.Row.DataItem, "OrginalImage")) Then
                    CType(e.Row.FindControl("OrginalImage"), Image).ImageUrl = "../Assets/img/profileImg.jpg"
                Else
                    CType(e.Row.FindControl("OrginalImage"), Image).ImageUrl = "data:image/jpeg;base64," & Convert.ToBase64String(DataBinder.Eval(e.Row.DataItem, "OrginalImage"))
                End If
            Catch ex As Exception
                CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            End Try

        End If
    End Sub
    Private Sub gvDashBoard_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gvDashBoard.PageIndexChanging
        gvDashBoard.PageIndex = e.NewPageIndex
        DashBoardBind()
    End Sub

    Private Sub gvDashBoard_Sorting(sender As Object, e As GridViewSortEventArgs) Handles gvDashBoard.Sorting
        If SortDirection = "ASC" Then
            SortDirection = "DESC"
        Else
            SortDirection = "ASC"
        End If
        SortBy = e.SortExpression
        DashBoardBind()
    End Sub
End Class
