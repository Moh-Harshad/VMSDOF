Imports SmartV.UTILITIES
Imports System.Data
Imports System.Reflection
Imports System.IO
Imports ClosedXML.Excel

Partial Class ReportForms_Visitors_List_Report
    Inherits BilingualPage
    Dim lang As Integer
    Public Property MainId() As Integer
        Get
            Return ViewState("MainId")
        End Get
        Set(ByVal value As Integer)

            ViewState("MainId") = value
        End Set
    End Property
    Protected Sub RPT_MonthlyVisit_Report_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        Dim formID As String = "187"
        If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
            Response.Redirect("~/default/Logout.aspx")
        End If
        If Not Me.Page.IsPostBack Then
            'hhh
            If SessionVariables.CultureInfo.Value = "en-US" Then
                PageHeader1.HeaderText = "Visitors List Report"
                lang = 0
            Else
                PageHeader1.HeaderText = "كشف بقائمة الزائرين"
                lang = 1
            End If
            LoadBuildings()
            txtTodate.MaxDate = Date.Today.Date

            Me.txtFromDate.SelectedDate = Now.Date
            Me.txtTodate.SelectedDate = Now.Date

        End If
        UnloadUpdate()
    End Sub


    Protected Sub btn_Show_Click(sender As Object, e As System.EventArgs) Handles btn_Show.Click
        Dim Parameter1, Parameter2, Parameter3 As String
        Dim Parameter3_value As String
        Dim Parameter1_value, Parameter2_value As Object
        Dim reportFileName As String


        Dim strCriteria As String = ""
        'For Each item As ListItem In ddlBuildingsAll.Items
        '    If item.Selected = True Then
        '        If strCriteria = "" Then
        '            strCriteria = "{RPT_Visitors_List;1.BuildingID}=" & item.Value
        '        Else
        '            strCriteria = strCriteria & " or {RPT_Visitors_List;1.BuildingID}=" & item.Value
        '        End If
        '    End If
        'Next 
        reportFileName = "Visitors_List_En.rpt"

        Dim FromDate As String = ""
        Dim ToDate As String = ""
        Dim RptType As String
        RptType = 1


        Parameter1_value = SessionVariables.LoginUser.fullName
        Parameter2_value = txtFromDate.SelectedDate
        Parameter3_value = txtTodate.SelectedDate


        Parameter1 = "UserName"
        Parameter2 = "@fromDate"
        Parameter3 = "@ToDateTime"
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfDataTable = obj.GetVisitorsListReport(txtFromDate.SelectedDate, txtTodate.SelectedDate, ddlbuilding.SelectedValue)
            Session("PrintCriteria") = MessageResult.Data
        Catch ex As Exception
            Session("PrintCriteria") = Nothing
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.ToString, MethodBase.GetCurrentMethod.Name)
        End Try


        Dim str = "window.open('ViewReport.aspx?Parameter1=" & Parameter1 & "&Parameter1_value=" & Parameter1_value & "&Parameter2=" & Parameter2 & "&Parameter2_value=" & Parameter2_value & "&Parameter3=" & Parameter3 & "&Parameter3_value=" & Parameter3_value & "&reportFileName=" _
            & reportFileName & "&ReportType=" & RptType & "&SelectCriteria=" & strCriteria & "','window','status=no,resizable=yes,scrollbars=yes')"
        ScriptManager.RegisterClientScriptBlock(Me.Page, Me.Page.GetType, Guid.NewGuid.ToString, str, True)
    End Sub

    Protected Sub btnclear_Click(sender As Object, e As System.EventArgs) Handles btnclear.Click

        txtFromDate.SelectedDate = Now.Date
        txtTodate.SelectedDate = Now.Date
        'For Each item As ListItem In ddlBuildingsAll.Items
        '    item.Selected = False
        'Next
        'ddlBuildingsAll.SelectedValue = SessionVariables.LoginUser.BuildingID
        ddlbuilding.SelectedValue = -1
    End Sub

    Protected Sub btnExcel_Click(sender As Object, e As EventArgs) Handles btnExcel.Click
        'Dim dt As New DataTable("IDs")
        'dt.Columns.Add("ID", GetType(Integer))

        'For Each item As ListItem In ddlbuilding.Items
        '    If item.Selected = True Then
        '        dt.Rows.Add(item.Value)
        '    End If
        'Next


        Dim dtE As DataTable

        'Dim MessageResult As LookupService.MessageResultOfLkpFloors = New LookupService.LookupServiceSoapClient().RPT_Visitors_List(txtFromDate.SelectedDate, txtTodate.SelectedDate, dt)
        Dim obj As New LookupService.LookupServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As LookupService.MessageResultOfDataTable = obj.GetVisitorsListReport(txtFromDate.SelectedDate, txtTodate.SelectedDate, ddlbuilding.SelectedValue)
        dtE = MessageResult.Data
        If Not dtE Is Nothing Then
            If (dtE.Rows.Count = 0) Then
                Messages.ShowMessage("No Data", Messages.info, Me.Page)
                Exit Sub
            End If
        Else
            Messages.ShowMessage("No Data", Messages.info, Me.Page)
            Exit Sub
        End If
        ExportDataTableToExcel(dtE)

    End Sub
    Private Sub ExportToExcel(ByVal dt As DataTable)
        If Not dt Is Nothing Then
            If dt.Rows.Count > 0 Then
                Dim GridView1 As New GridView()

                GridView1.AllowPaging = False

                GridView1.DataSource = dt

                GridView1.DataBind()

                Response.Clear()

                Response.Buffer = True

                Response.AddHeader("content-disposition", "attachment;filename=DataTable.xls")

                Response.Charset = ""
                'Saed 16/12/2019
                Response.Charset = "UTF-8"
                HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.UTF8
                Response.BinaryWrite(System.Text.Encoding.UTF8.GetPreamble())
                Response.ContentType = "application/vnd.ms-excel"

                Dim sw As New StringWriter()

                Dim hw As New HtmlTextWriter(sw)

                For i As Integer = 0 To GridView1.Rows.Count - 1


                    GridView1.Rows(i).Attributes.Add("class", "textmode")
                Next

                GridView1.RenderControl(hw)



                Dim style As String = "<style> .textmode{mso-number-format:\@;}</style>"

                Response.Write(style)

                Response.Output.Write(sw.ToString())

                Response.Flush()

                Response.End()

            End If
        End If
    End Sub
    Private Sub ExportDataTableToExcel(ByVal dt As System.Data.DataTable)
        Try
            Using wb As New XLWorkbook()
                Using fs As New MemoryStream
                    wb.Worksheets.Add(dt, "DataTable")
                    fs.Position = 0
                    wb.SaveAs(fs)

                    Response.Clear()
                    Response.Buffer = True
                    Response.AddHeader("content-disposition", "attachment; filename=VisitorsList" & DateTime.Now.ToShortDateString & ".xlsx")
                    Response.ContentType = "application/vnd.ms-excel"
                    Response.BinaryWrite(fs.ToArray())
                    Response.Flush()
                    Response.SuppressContent = True
                    ApplicationInstance.CompleteRequest()

                End Using

            End Using

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    Sub UnloadUpdate()
        Dim scriptManager__1 As ScriptManager = ScriptManager.GetCurrent(Me.Page)
        scriptManager__1.RegisterPostBackControl(btnExcel)
    End Sub
    Private Sub LoadBuildings()
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpBuildings = obj.GetAllBuilding(1)
            ddlbuilding.Items.Clear()
            ddlbuilding.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "All"), "-1"))
            ddlbuilding.DataTextField = IIf(lang = 0, "DescEn", "DescAr")
            ddlbuilding.DataValueField = "BuildingID"
            ddlbuilding.DataSource = MessageResult.list
            ddlbuilding.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
End Class
