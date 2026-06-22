Imports CipherSecurity
Imports SmartV.UTILITIES
Imports System.Data
Imports System.IO
Imports System.Reflection


Partial Class Visits_FaceVerification
    Inherits BilingualPage
    Private Property Data() As DataTable
        Get
            Return ViewState("dt")
        End Get
        Set(ByVal value As DataTable)
            ViewState("dt") = value
        End Set
    End Property
    Private Property SortExep() As String
        Get
            Return ViewState("sortExp")
        End Get
        Set(ByVal value As String)
            ViewState("sortExp") = value
        End Set
    End Property
    Private Property SortExepression() As String
        Get
            Return ViewState("sortExepression")
        End Get
        Set(ByVal value As String)
            ViewState("sortExepression") = value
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
    Public Property VisitorID As Long
        Set(value As Long)
            ViewState("VisitorID") = value
        End Set
        Get
            Return ViewState("VisitorID")
        End Get
    End Property

    'Private Property QRID() As String
    '    Get
    '        Return ViewState("QRID")
    '    End Get
    '    Set(ByVal value As String)
    '        ViewState("QRID") = value
    '    End Set

    'End Property

    'Private Property TimeFrom() As String
    '    Get
    '        Return ViewState("TimeFrom")
    '    End Get
    '    Set(ByVal value As String)
    '        ViewState("TimeFrom") = value
    '    End Set

    'End Property

    'Private Property TimeTo() As String
    '    Get
    '        Return ViewState("TimeTo")
    '    End Get
    '    Set(ByVal value As String)
    '        ViewState("TimeTo") = value
    '    End Set

    'End Property

    Public Property RecordCount() As Integer
        Get
            Return ViewState("RecordCount")
        End Get
        Set(ByVal value As Integer)
            ViewState("RecordCount") = value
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

    Private Property SortDir() As String
        Get
            Return ViewState("SortDirection")
        End Get
        Set(ByVal value As String)
            ViewState("SortDirection") = value
        End Set
    End Property

    Private Property DocumentNo() As String
        Get
            Return ViewState("DocumentNo")
        End Get
        Set(ByVal value As String)
            ViewState("DocumentNo") = value
        End Set
    End Property
    Private Property Email() As String
        Get
            Return ViewState("Email")
        End Get
        Set(ByVal value As String)
            ViewState("Email") = value
        End Set
    End Property
    Private Property MobileNo() As String
        Get
            Return ViewState("MobileNo")
        End Get
        Set(ByVal value As String)
            ViewState("MobileNo") = value
        End Set
    End Property
    Private Property NatID() As Integer
        Get
            Return ViewState("NatID")
        End Get
        Set(ByVal value As Integer)
            ViewState("NatID") = value
        End Set
    End Property
    Private Property CaptureImage() As Byte()
        Get
            Return ViewState("CaptureImage")
        End Get
        Set(ByVal value As Byte())
            ViewState("CaptureImage") = value
        End Set
    End Property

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

    Public Sub DashBoardBind(PageIndex As Integer)
        Dim obj As New DashboardService.DashboardServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As DashboardService.MessageResultOfDashboard = obj.FaceVerify_GetAllFailed(txtCardNo.Text, IIf(String.IsNullOrEmpty(txtVisitNo.Text), 0, txtVisitNo.Text), txtIDNo.Text, txtVisitorName.Text.Trim, txtVisitorEmail.Text.Trim, SessionVariables.LoginUser.CompanyGrpID, Lang)
        Data = MessageResult.Data
        gvDashBoard.DataSource = Data

        gvDashBoard.DataBind()
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "SetCursor();ShowSearch();", True)
    End Sub

    Protected Sub btnSearch2_Click(sender As Object, e As System.EventArgs) Handles btnSearch2.Click
        DashBoardBind(1)
    End Sub




    Protected Sub gvDashBoard_RowCommand(sender As Object, e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvDashBoard.RowCommand

        Try
            If e.CommandName = "FaceVerify" Then
                VisitorID = e.CommandArgument

                Dim obj As New DashboardService.DashboardServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As DashboardService.MessageResultOfDashboard = obj.FaceVerify_GetByVisitorID(VisitorID)
                If MessageResult.Data IsNot Nothing AndAlso MessageResult.Data.Rows.Count > 0 Then

                    'Dim row As GridViewRow = CType(CType(e.CommandSource, ImageButton).NamingContainer, GridViewRow)
                    'VisitorName = CType(row.FindControl("hfVisitorName"), HiddenField).Value
                    'QRID = CType(row.FindControl("hfQRID"), HiddenField).Value



                    'TimeFrom = CType(row.FindControl("hfTimeFrom"), HiddenField).Value
                    'TimeTo = CType(row.FindControl("hfTimeTo"), HiddenField).Value

                    DocumentNo = MessageResult.Data.Rows(0)("DocumentNo").ToString
                    Email = MessageResult.Data.Rows(0)("Email").ToString
                    MobileNo = MessageResult.Data.Rows(0)("MobileNo").ToString
                    NatID = MessageResult.Data.Rows(0)("Nationality").ToString

                    If Not IsDBNull(MessageResult.Data.Rows(0)("OrginalImage")) AndAlso Not IsDBNull(MessageResult.Data.Rows(0)("CaptureImage")) Then
                        CaptureImage = MessageResult.Data.Rows(0)("CaptureImage")
                        imgOrginal.ImageUrl = "data:image/jpeg;base64," & Convert.ToBase64String(MessageResult.Data.Rows(0)("OrginalImage"))
                        imgCapture.ImageUrl = "data:image/jpeg;base64," & Convert.ToBase64String(MessageResult.Data.Rows(0)("CaptureImage"))
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "OpenFaceDialog();", True)
                    Else
                        'CaptureImage = Nothing
                        'CaptureImage = Nothing
                        Messages.ShowMessage("Visitor image is missing to validate.", Messages.info, Me)
                    End If

                Else
                    ClearAttribute()

                End If
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub


    Protected Sub Page_Changed(ByVal sender As Object, ByVal e As EventArgs)
        Dim pageIndex As Integer = Integer.Parse(CType(sender, LinkButton).CommandArgument)
        DashBoardBind(pageIndex)
    End Sub

    'Protected Sub Page_Init1(sender As Object, e As System.EventArgs) Handles Me.Init
    '    If (Not (btnPrint) Is Nothing) Then
    '        Dim scriptMan As ScriptManager = ScriptManager.GetCurrent(Me)
    '        scriptMan.RegisterAsyncPostBackControl(btnPrint)
    '    End If

    '    If (Not (btnFaceVerify) Is Nothing) Then
    '        Dim scriptMan As ScriptManager = ScriptManager.GetCurrent(Me)
    '        scriptMan.RegisterAsyncPostBackControl(btnFaceVerify)
    '    End If
    'End Sub


    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            Dim formID As String = "255"
            If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
                Response.Redirect("~/default/Logout.aspx")
            End If

            Try
                PageSize = ConfigurationManager.AppSettings.Get("GridViewPageSize")
            Catch ex As Exception
                PageSize = 10
            End Try



            If SessionVariables.CultureInfo.Value = "en-US" Then
                Lang = 0

                PageHeader1.HeaderText = "Face Verification for Today : " + Get_day()
            Else
                Lang = 1

                PageHeader1.HeaderText = "التحقق من الوجه لليوم: " + Get_day()

            End If

            DashBoardBind(1)
            txtCardNo.Focus()
        End If
    End Sub

    Protected Sub btnFaceVerify_Click(sender As Object, e As System.EventArgs) Handles btnFaceVerify.Click

        Try
            Dim obj As New VisitorService.VisitorServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As VisitorService.MessageResultOfVisitorsDetails = obj.Visitor_CheckBlackList(VisitorID, Email, DocumentNo, MobileNo, NatID)

            If MessageReult.ErrorCode = 0 Then
                FaceVarify()

            ElseIf MessageReult.ErrorCode = 1 Then 'BlackList

                If SessionVariables.LoginUser.UserType = 2 Then
                    FaceVarify()
                Else
                    Messages.ShowMessage(IIf(Lang = 0, Messages.WatchListExistEn, Messages.WatchListExistAr), Messages.info, Page)
                End If

            End If


        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try




    End Sub
    Protected Sub btnPrint_Click(sender As Object, e As System.EventArgs) Handles btnPrint.Click
        Dim url As String = New SecureUrl("../Visits/CardPrint.aspx?VisitorID=" & VisitorID).ToString
        ClearAttribute()
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "PrintCard('" & url & "');", True)
    End Sub

    Public Sub ClearAttribute()
        VisitorID = 0
        'VisitorName = ""
        'QRID = ""

    End Sub


    Protected Sub gvDashBoard_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvDashBoard.Sorting
        If SortDir = "ASC" Then
            SortDir = "DESC"
        Else
            SortDir = "ASC"
        End If
        SortExepression = e.SortExpression & Space(1) & SortDir
        Dim dv As New DataView((ViewState("dt")))
        dv.Sort = SortExepression
        ViewState("SortExp") = e.SortExpression
        SortExep = ViewState("SortExp")
        gvDashBoard.DataSource = dv
        gvDashBoard.DataBind()
    End Sub
    Protected Sub gvDashBoard_DataBound(sender As Object, e As System.EventArgs) Handles gvDashBoard.DataBound
        SetArrowDirection()
    End Sub
    Private Sub SetArrowDirection()
        Dim img As System.Web.UI.WebControls.Image = New System.Web.UI.WebControls.Image()
        If Not SortDir = Nothing AndAlso Not SortDir = String.Empty Then
            If SortDir = "ASC" Then
                img.ImageUrl = "~/Images/DesignImgs/Asc.png"
            Else
                img.ImageUrl = "~/Images/DesignImgs/Desc.png"
            End If
            Select Case SortExep
                Case "Visit_No"
                    gvDashBoard.HeaderRow.Cells(0).Controls.Add(New LiteralControl(" "))
                    gvDashBoard.HeaderRow.Cells(0).Controls.Add(img)
                Case "VisitorName"
                    gvDashBoard.HeaderRow.Cells(1).Controls.Add(New LiteralControl(" "))
                    gvDashBoard.HeaderRow.Cells(1).Controls.Add(img)
                Case "Email"
                    gvDashBoard.HeaderRow.Cells(2).Controls.Add(New LiteralControl(" "))
                    gvDashBoard.HeaderRow.Cells(2).Controls.Add(img)
                Case "NationalityName"
                    gvDashBoard.HeaderRow.Cells(3).Controls.Add(New LiteralControl(" "))
                    gvDashBoard.HeaderRow.Cells(3).Controls.Add(img)
                Case "CompanyName"
                    gvDashBoard.HeaderRow.Cells(4).Controls.Add(New LiteralControl(" "))
                    gvDashBoard.HeaderRow.Cells(4).Controls.Add(img)
                Case "DocumentNo"
                    gvDashBoard.HeaderRow.Cells(5).Controls.Add(New LiteralControl(" "))
                    gvDashBoard.HeaderRow.Cells(5).Controls.Add(img)
                Case "Schedule_From_Date"
                    gvDashBoard.HeaderRow.Cells(6).Controls.Add(New LiteralControl(" "))
                    gvDashBoard.HeaderRow.Cells(6).Controls.Add(img)
                Case "Schedule_To_Date"
                    gvDashBoard.HeaderRow.Cells(7).Controls.Add(New LiteralControl(" "))
                    gvDashBoard.HeaderRow.Cells(7).Controls.Add(img)
            End Select
        End If
    End Sub
    Protected Sub gvDashBoard_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvDashBoard.PageIndexChanging
        gvDashBoard.PageIndex = e.NewPageIndex
        DashBoardBind(1)
    End Sub
    Public Shared Function ConvertToThumbnail(ByVal myImage As Byte(), ByVal thumbWidth As Integer, ByVal thumbHeight As Integer) As Byte()
        Using ms As MemoryStream = New MemoryStream()
            Using thumbnail As System.Drawing.Image = System.Drawing.Image.FromStream(New MemoryStream(myImage)).GetThumbnailImage(thumbWidth, thumbHeight, Nothing, New IntPtr())
                thumbnail.Save(ms, System.Drawing.Imaging.ImageFormat.Png)
                Return ms.ToArray()
            End Using
        End Using
    End Function

    Public Sub FaceVarify()
        Try
            Dim obj As New DashboardService.DashboardServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim NewImage As Byte() = ConvertToThumbnail(CaptureImage, 100, 100)
            Dim MessageResult As DashboardService.MessageResultOfDashboard = obj.FaceVerify_Matching(VisitorID, SessionVariables.LoginUser.UsrID, NewImage)
            If MessageResult.ErrorCode = 0 Then

                Dim helper As New Helper()
                helper.AccessControlIntegration(0, "", 1, VisitorID, 0)

                Dim obj1 As New VisitorService.VisitorServiceSoapClient()

                obj1.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj1.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResultPrint As VisitorService.MessageResultOfVisitorsDetails = obj1.VisitorPrint(VisitorID)
                If MessageResultPrint.Data IsNot Nothing AndAlso MessageResultPrint.Data.Rows.Count > 0 Then
                    Dim dt As DataTable = MessageResultPrint.Data
                    lblPrintVisitorName.Text = dt(0)("VisitorName").ToString
                    lblPrintHost.Text = dt(0)("HostName").ToString
                    lblPrintCompany.Text = dt(0)("CompanyName").ToString
                    lblPrintFloor.Text = dt(0)("FloorName").ToString
                    lblPrintVisitDate.Text = CDate(dt(0)("VisitDate").ToString).ToString("dd-MM-yyyy")
                    lblPrintVisitTimeFrom.Text = CDate(dt(0)("Appt_ArrivalTime").ToString).ToString("HH:mm")
                    lblPrintVisitTimeTo.Text = CDate(dt(0)("Appt_DepartureTime").ToString).ToString("HH:mm")
                    lblPrintVisitorID.Text = dt(0)("QRID").ToString
                    hfPrintUrl.Value = New SecureUrl("../Visits/CardPrint.aspx?VisitorID=" & VisitorID).ToString
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "OpenPrintDialog();", True)
                End If

                'Dim url As String = New SecureUrl("../Handler/VisitorCard.ashx?VisitorID=" & VisitorID).ToString
                'ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "PrintCard('" & url & "');", True)
                DashBoardBind(1)

            ElseIf MessageResult.ErrorCode = 1 Then

                DashBoardBind(1)
                Messages.ShowMessage(IIf(Lang = 0, Messages.HostApproveEn, Messages.HostApproveAr), Messages.info, Me)
                ClearAttribute()

            ElseIf MessageResult.ErrorCode = -2 Then
                Messages.ShowMessage("Can not complete this action, Please review the administrator", Messages.info, Me.Page)

            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.AppProcessErrorEn, Messages.AppProcessErrorAr), Messages.info, Me)
                ClearAttribute()
            End If

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub
End Class
