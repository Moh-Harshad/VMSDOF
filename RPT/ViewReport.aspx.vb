Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.CrystalReports
Imports CrystalDecisions.CrystalReports.ViewerObjectModel
Imports CrystalDecisions.Shared
Imports CrystalDecisions.ReportSource
Imports SmartV.UTILITIES
Imports System.IO
Imports System.Reflection

Partial Class ReportPages_ViewReport
    Inherits System.Web.UI.Page
    Public CRD As ReportDocument
    Public Errdesc As String
    Dim Nameval As NameValueCollection
    Private Sub ExportWord()
        Try

            Dim myExportOptions As ExportOptions
            Dim myDiskFileDestinationOptions As DiskFileDestinationOptions
            Dim myExportFile As String
            Dim FileName, RptFilename As String
            Nameval = System.Configuration.ConfigurationManager.AppSettings

            FileName = Now.Hour & Now.Minute & Now.Second & Now.Millisecond
            'RptFilename = Request.QueryString("ReportFileName")
            RptFilename = Server.MapPath("~/Reports") ' Nameval("ReportsPath").ToString
            myExportFile = RptFilename & Trim(FileName) + ".doc"
            myDiskFileDestinationOptions = New DiskFileDestinationOptions

            myDiskFileDestinationOptions.DiskFileName = myExportFile

            myExportOptions = CRD.ExportOptions

            myExportOptions.DestinationOptions = myDiskFileDestinationOptions
            myExportOptions.ExportDestinationType = ExportDestinationType.DiskFile
            myExportOptions.ExportFormatType = ExportFormatType.WordForWindows

            CRD.Export()

            Response.ClearContent()
            Response.ClearHeaders()
            Response.AddHeader("Content-Disposition", "inline;filename=" & FileName & ".doc")
            Response.ContentType = "application/ms-word"

            Response.WriteFile(myExportFile)
            Response.Flush()
            Response.Close()
            System.IO.File.Delete(myExportFile)
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message(), MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Private Sub ExportExcel()
        Try
            Dim myExportOptions As ExportOptions
            Dim myDiskFileDestinationOptions As DiskFileDestinationOptions
            Dim myExportFile As String
            Dim FileName, RptFilename As String
            Nameval = System.Configuration.ConfigurationManager.AppSettings

            FileName = Now.Hour & Now.Minute & Now.Second & Now.Millisecond
            'RptFilename = Request.QueryString("ReportFileName")
            RptFilename = Server.MapPath("~/Reports") ' Nameval("ReportsPath").ToString
            myExportFile = RptFilename & Trim(FileName) + ".xls"
            myDiskFileDestinationOptions = New DiskFileDestinationOptions

            myDiskFileDestinationOptions.DiskFileName = myExportFile

            myExportOptions = CRD.ExportOptions

            myExportOptions.DestinationOptions = myDiskFileDestinationOptions
            myExportOptions.ExportDestinationType = ExportDestinationType.DiskFile
            myExportOptions.ExportFormatType = ExportFormatType.Excel

            CRD.Export()

            Response.ClearContent()
            Response.ClearHeaders()
            Response.AddHeader("Content-Disposition", "inline;filename=" & FileName & ".xls")
            Response.ContentType = "application/ms-excel"

            Response.WriteFile(myExportFile)
            Response.Flush()
            Response.Close()
            System.IO.File.Delete(myExportFile)
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message(), MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
    Function FormatCriteria(ByVal SelectCriteria As String) As String
        'Format Select Criteria and return the original symbols (Single Quotes / Bigger Than / Less Than)
        Dim Result As String
        Result = Replace(SelectCriteria, "@", "'", )
        Result = Replace(Result, "$", ">")
        Result = Replace(Result, "*", "<")
        Return (Result)
    End Function
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim reportDsn As String
        Dim reportFileName, selectCriteria As String
        Dim parameter1, parameter1_Value, parameter2, parameter2_Value, parameter3, parameter3_Value As String
        Dim parameter4, parameter4_Value, parameter5, parameter5_Value, parameter6, parameter6_Value As String
        Dim parameter7, parameter7_Value, parameter8, parameter8_Value, parameter9, parameter9_Value, type As String

        Try
            reportFileName = Request.QueryString("ReportFileName")
            selectCriteria = Request.QueryString("SelectCriteria")
            type = Request.QueryString("Type")
            parameter1 = Request.QueryString("Parameter1")
            parameter1_Value = Request.QueryString("Parameter1_Value")
            parameter2 = Request.QueryString("Parameter2")
            parameter2_Value = Request.QueryString("Parameter2_Value")
            parameter3 = Request.QueryString("Parameter3")
            parameter3_Value = Request.QueryString("Parameter3_Value")
            parameter4 = Request.QueryString("Parameter4")
            parameter4_Value = Request.QueryString("Parameter4_Value")
            parameter5 = Request.QueryString("Parameter5")
            parameter5_Value = Request.QueryString("Parameter5_Value")
            parameter6 = Request.QueryString("Parameter6")
            parameter6_Value = Request.QueryString("Parameter6_Value")
            parameter7 = Request.QueryString("Parameter7")
            parameter7_Value = Request.QueryString("Parameter7_Value")
            parameter8 = Request.QueryString("Parameter8")
            parameter8_Value = Request.QueryString("Parameter8_Value")
            parameter9 = Request.QueryString("Parameter9")
            parameter9_Value = Request.QueryString("Parameter9_Value")
            selectCriteria = FormatCriteria(selectCriteria)


            'CRD = New ReportDocument
            'Dim databaseUser As String = ConfigurationManager.AppSettings.Get("DBUserName")
            'Dim databasePassword As String = New Decryption().ConnectionStringDecryption(ConfigurationManager.AppSettings.Get("DBPassword"))
            'Dim Database As String = ConfigurationManager.AppSettings.Get("Database")
            'Dim DBServer As String = ConfigurationManager.AppSettings.Get("DBServer")

            'CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), "UserName: " & databaseUser & ", Password: " & databasePassword & ", Database: " & Database & ", Server: " & DBServer, MethodBase.GetCurrentMethod.Name)

            'CRD.Load(Path.Combine(Server.MapPath("~/RPT/ReportFiles/"), reportFileName))
            'CRD.DataSourceConnections(0).SetConnection(DBServer, Database, databaseUser, databasePassword)
            'CRD.Refresh()
            'CrystalReportViewer1.ReportSource = CRD

            CRD = New ReportDocument
            Dim databaseUser As String = ConfigurationManager.AppSettings.Get("DBUserName")

            'Dim databasePassword As String = New Decryption().ConnectionStringDecryption(ConfigurationManager.AppSettings.Get("DBPassword"))
            ' Dim databasePassword As String = New SmartSecurity().AES_Decryption(ConfigurationManager.AppSettings.Get("DBPassword"))

            Dim databasePassword As String = ConfigurationManager.AppSettings.Get("DBPassword").ToString

            reportDsn = ConfigurationManager.AppSettings.Get("OdbcDsn").ToString
            If Path.IsPathRooted(reportFileName) Then
                Exit Sub
            End If
            CRD.Load(Path.Combine(Server.MapPath("~/RPT/ReportFiles/"), reportFileName))

            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), "Crystal Report Path: " & Path.Combine(Server.MapPath("~/RPT/ReportFiles/"), reportFileName), MethodBase.GetCurrentMethod.Name)
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), "Crystal Report UserName: " & databaseUser & ", Password: " & databasePassword, MethodBase.GetCurrentMethod.Name)

            If Session("PrintCriteria") IsNot Nothing Then
                CRD.SetDataSource(Session("PrintCriteria"))
            End If
            Session("PrintCriteria") = Nothing


            CRD.RecordSelectionFormula = selectCriteria
            CRD.SetDatabaseLogon(databaseUser, databasePassword)
            CRD.Refresh()
            CrystalReportViewer1.ReportSource = CRD



            If Len(parameter1) > 0 Then CRD.SetParameterValue(parameter1, parameter1_Value)
            If Len(parameter2) > 0 Then CRD.SetParameterValue(parameter2, parameter2_Value)
            If Len(parameter3) > 0 Then CRD.SetParameterValue(parameter3, parameter3_Value)
            If Len(parameter4) > 0 Then CRD.SetParameterValue(parameter4, parameter4_Value)
            If Len(parameter5) > 0 Then CRD.SetParameterValue(parameter5, parameter5_Value)
            If Len(parameter6) > 0 Then CRD.SetParameterValue(parameter6, parameter6_Value)
            If Len(parameter7) > 0 Then CRD.SetParameterValue(parameter7, parameter7_Value)
            If Len(parameter8) > 0 Then CRD.SetParameterValue(parameter8, parameter8_Value)
            If Len(parameter9) > 0 Then CRD.SetParameterValue(parameter9, parameter9_Value)

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        Finally
            If (CRD IsNot Nothing) Then
                If Not Request.QueryString("ReportType") Is Nothing Then
                    If Request.QueryString("ReportType") = "1" Then
                        CRD.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, False, "")
                        Page.Header.Attributes.Remove("title")
                        Page.Header.Attributes.Add("title", "")
                    ElseIf Request.QueryString("ReportType") = "2" Then
                        ExportExcel()
                    ElseIf Request.QueryString("ReportType") = "3" Then
                        ExportWord()
                    Else
                        CRD.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, False, "")
                        Page.Header.Attributes.Remove("title")
                        Page.Header.Attributes.Add("title", "")
                    End If
                Else
                    CRD.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, False, "")
                    Page.Header.Attributes.Remove("title")
                    Page.Header.Attributes.Add("title", "")
                End If
            End If
            CRD.Close()
            CRD.Dispose()
            CRD = Nothing
        End Try
    End Sub
End Class

