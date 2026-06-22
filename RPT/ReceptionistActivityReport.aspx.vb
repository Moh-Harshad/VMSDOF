
Imports System.Data
Imports System.IO
Imports System.Reflection
Imports ClosedXML.Excel
Imports SmartV.UTILITIES

Partial Class RPT_ReceptionistActivityReport
    Inherits BilingualPage

    Public Property TotalApp As Long
        Set(value As Long)
            ViewState("TotalApp") = value
        End Set
        Get
            Return ViewState("TotalApp")
        End Get
    End Property
    Public Property TotalCheckIn As Long
        Set(value As Long)
            ViewState("TotalCheckIn") = value
        End Set
        Get
            Return ViewState("TotalCheckIn")
        End Get
    End Property
    Public Property TotalCheckOut As Long
        Set(value As Long)
            ViewState("TotalCheckOut") = value
        End Set
        Get
            Return ViewState("TotalCheckOut")
        End Get
    End Property
    Public Property Lang As Integer
        Set(value As Integer)
            ViewState("Lang") = value
        End Set
        Get
            Return ViewState("Lang")
        End Get
    End Property
    Public Sub LoadReceptionist()
        Try
            ddlReceptionist.Items.Clear()
            ddlReceptionist.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))

            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.Users_GetByUserType(2, SessionVariables.LoginUser.ID)
            ddlReceptionist.DataTextField = "User_FullName"
            ddlReceptionist.DataValueField = "ID"
            ddlReceptionist.DataSource = MessageResult.Data
            ddlReceptionist.DataBind()

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
    Private Sub RPT_ReceptionistActivityReport_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not Me.Page.IsPostBack Then
            Dim formID As String = "264"

            If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
                Response.Redirect("~/default/Logout.aspx")
            End If
            If SessionVariables.CultureInfo.Value = "en-US" Then
                PageHeader1.HeaderText = "Receptionist Activity Report"
                Lang = 0
            Else
                PageHeader1.HeaderText = "تقرير الاستقبال"
                Lang = 1
            End If

            Me.txtFromDate.SelectedDate = Now.Date
            Me.txtTodate.SelectedDate = Now.Date

            LoadReceptionist()
            If SessionVariables.LoginUser.UserType = 2 Then
                ddlReceptionist.SelectedValue = SessionVariables.LoginUser.ID
                ddlReceptionist.Enabled = False
            End If
        End If
    End Sub
    Public Sub Search()
        Try

            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.SysUsers_ReceptionistActivityReport(txtFromDate.SelectedDate, txtTodate.SelectedDate, ddlReceptionist.SelectedValue, SessionVariables.LoginUser.ID)
            Dim dtReceptionist As DataTable = MessageResult.ds.Tables(0)
            Dim dtKiosk As DataTable

            If MessageResult.ds.Tables(1) IsNot Nothing AndAlso MessageResult.ds.Tables(1).Rows.Count > 0 Then
                dtKiosk = MessageResult.ds.Tables(1)
            Else
                dtKiosk = New DataTable
                dtKiosk.Columns.Add("TransactionDoneBy", GetType(String))
                dtKiosk.Columns.Add("TotalCheckIn", GetType(Integer))
                dtKiosk.Rows.Add("KIOSK", 0)
            End If

            gvReceptionist.DataSource = dtReceptionist
            gvReceptionist.DataBind()

            dtKiosk.Rows.Add("VMS", TotalCheckIn)

            gvKiosk.DataSource = dtKiosk
            gvKiosk.DataBind()


            If dtReceptionist IsNot Nothing AndAlso dtReceptionist.Rows.Count > 0 Then
                btnExcel.Visible = True
                pnlReport.Visible = True
            Else
                btnExcel.Visible = False
                pnlReport.Visible = False
            End If

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        TotalApp = 0
        TotalCheckIn = 0
        TotalCheckOut = 0
        Search()
    End Sub

    Private Sub gvReceptionist_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvReceptionist.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            TotalApp += CLng(DataBinder.Eval(e.Row.DataItem, "TotalApp"))
            TotalCheckIn += CLng(DataBinder.Eval(e.Row.DataItem, "TotalCheckIn"))
            TotalCheckOut += CLng(DataBinder.Eval(e.Row.DataItem, "TotalCheckOut"))

        ElseIf e.Row.RowType = DataControlRowType.Footer Then
            e.Row.Cells(0).Text = "Total"
            e.Row.Cells(2).Text = TotalApp
            e.Row.Cells(3).Text = TotalCheckIn
            e.Row.Cells(4).Text = TotalCheckOut
            e.Row.Cells(5).Text = TotalApp + TotalCheckIn + TotalCheckOut
        End If
    End Sub
    Private Sub ExportDataTableToExcel()
        Try
            Response.Clear()
            Response.Buffer = True
            Response.AddHeader("content-disposition", "attachment;filename=ReceptionistActivityReport" & DateTime.Now & ".xls")
            Response.Charset = "UTF-8"
            Response.ContentType = "application/vnd.ms-excel"

            Using sw As StringWriter = New StringWriter()
                Dim hw As HtmlTextWriter = New HtmlTextWriter(sw)
                pnlReport.RenderControl(hw)
                Dim style As String =
                "<style> .TotalCss {font-weight: bold !important; background-color: #c2d1dc; color: black !important; } </style>"
                Response.Write(style)
                Response.Output.Write(sw.ToString())
                Response.Flush()
                Response.End()
            End Using

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
    Public Overrides Sub VerifyRenderingInServerForm(ByVal control As Control)

    End Sub
    Private Sub btnExcel_Click(sender As Object, e As EventArgs) Handles btnExcel.Click
        ExportDataTableToExcel()
    End Sub

End Class
