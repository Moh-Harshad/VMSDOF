
Imports System.Data
Imports System.Reflection
Imports AjaxControlToolkit
Imports CipherSecurity
Imports SmartV.UTILITIES

Partial Class Admin_WatchListDetails
    Inherits BilingualPage
    Property BlackListBuildingID() As Integer
        Get
            Return ViewState("BlackListBuildingID")
        End Get
        Set(ByVal value As Integer)
            ViewState("BlackListBuildingID") = value
        End Set
    End Property
    Property BuildingIndex() As Integer
        Get
            Return ViewState("BuildingIndex")
        End Get
        Set(ByVal value As Integer)
            ViewState("BuildingIndex") = value
        End Set
    End Property

    Property Lang() As Integer
        Get
            Return ViewState("Lang")
        End Get
        Set(ByVal value As Integer)
            ViewState("Lang") = value
        End Set
    End Property
    Property BlackListID() As Integer
        Get
            Return ViewState("BlackListID")
        End Get
        Set(ByVal value As Integer)
            ViewState("BlackListID") = value
        End Set
    End Property
    Public Property Mode As String
        Set(value As String)
            ViewState("Mode") = value
        End Set
        Get
            Return ViewState("Mode")
        End Get
    End Property

    Public Property DataBuilding As DataTable
        Set(value As DataTable)
            ViewState("DataBuilding") = value
        End Set
        Get
            Return ViewState("DataBuilding")
        End Get
    End Property
    Private Sub LoadDocumentType()
        Try

            ddlDocType.Items.Clear()
            ddlDocType.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlDocType.Items.Insert(1, New ListItem(IIf(Lang = 0, "Emirates ID", "الهوية الإماراتية"), "1"))
            ddlDocType.Items.Insert(2, New ListItem(IIf(Lang = 0, "Passport", "جواز السفر"), "2"))
            ddlDocType.Items.Insert(3, New ListItem(IIf(Lang = 0, "Other", "غير ذلك"), "3"))

        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Public Sub LoadNationality()
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As LookupService.MessageResultOfLkpNationality = obj.GetAllNationalities(Lang, 1)
            ddlNationality.Items.Clear()
            ddlNationality.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlNationality.DataTextField = If(SessionVariables.CultureInfo.Value = "en-US", "DescEn", "DescAr")
            ddlNationality.DataValueField = "NationalityID"
            ddlNationality.DataSource = MessageReult.list
            ddlNationality.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Private Sub LoadCompanyGroup()
        Try
            Dim obj As New SysUsersService.SysUsersServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSGroups = obj.CompanyGroup_GetAll(Lang)
            ddlCompanyGroup.Items.Clear()

            If SessionVariables.LoginUser.IsWatchListGlobal = 1 Then
                ddlCompanyGroup.Items.Insert(0, New ListItem("Global", "0"))
            End If

            ddlCompanyGroup.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlCompanyGroup.DataTextField = "CompanyGroupName"
            ddlCompanyGroup.DataValueField = "CompanyGroupID"
            ddlCompanyGroup.DataSource = MessageResult.Data
            ddlCompanyGroup.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    Public Sub LoadBuildingsByAdnocGroupID()
        Try

            ddlBuildings.Items.Clear()
            If ddlCompanyGroup.SelectedValue > -1 Then
                Dim obj As New LookupService.LookupServiceSoapClient()
                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As LookupService.MessageResultOfLkpBuildings = obj.GetBuildingsByCompanyGroupID(Lang, ddlCompanyGroup.SelectedValue)
                ddlBuildings.DataTextField = "BuildingName"
                ddlBuildings.DataValueField = "BuildingID"
                ddlBuildings.DataSource = MessageResult.Data
                ddlBuildings.DataBind()
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    Public Sub LoadBuildings()
        Try
            ddlBuildings.Items.Clear()

            Dim obj As New SysUsersService.SysUsersServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.Buildings_GetAll()
            ddlBuildings.DataTextField = If(SessionVariables.CultureInfo.Value = "en-US", "DescEn", "DescAr")
            ddlBuildings.DataValueField = "BuildingID"
            ddlBuildings.DataSource = MessageResult.Data
            ddlBuildings.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    Private Sub LoadIsActive()
        Try

            ddlIsActive.Items.Clear()
            ddlIsActive.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlIsActive.Items.Insert(1, New ListItem(IIf(Lang = 0, "Yes", "نعم"), "1"))
            ddlIsActive.Items.Insert(2, New ListItem(IIf(Lang = 0, "No", "لا"), "0"))


        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Private Sub LoadIsPermanent()
        Try

            ddlIsPermanent.Items.Clear()
            ddlIsPermanent.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
            ddlIsPermanent.Items.Insert(1, New ListItem(IIf(Lang = 0, "Yes", "نعم"), "1"))
            ddlIsPermanent.Items.Insert(2, New ListItem(IIf(Lang = 0, "No", "لا"), "0"))


        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub

    Private Sub Admin_WatchListDetails_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim formID As String = "229"
            If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
                Response.Redirect("~/default/Logout.aspx")
            End If
            ClearData()

            If SessionVariables.CultureInfo.Value = "en-US" Then
                Lang = 0
                PageHeader1.HeaderText = "Watch List Visitors"
            Else
                Lang = 1
                PageHeader1.HeaderText = "القائمة المحظورة"
            End If

            txtExpiryDate.MinDate = DateTime.Now

            Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
            If Not String.IsNullOrEmpty(securl("BlackListID").ToString) Then
                BlackListID = securl("BlackListID").ToString
            End If

            If Not String.IsNullOrEmpty(securl("Mode").ToString) Then
                Mode = securl("Mode").ToString
            End If

            LoadDocumentType()
            LoadNationality()
            LoadCompanyGroup()
            BlackListDetails()
            LoadIsActive()
            LoadIsPermanent()

            If Mode = "V" Then
                Helper.EnableControls(upBlackList, False)
                gvBuildings.Columns(5).Visible = False
                gvBuildings.Columns(6).Visible = False
            End If

        End If

    End Sub

    Private Sub ddlCompanyGroup_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCompanyGroup.SelectedIndexChanged
        If ddlCompanyGroup.SelectedValue = 0 Then
            LoadBuildings()
        Else
            LoadBuildingsByAdnocGroupID()
        End If
    End Sub
    Private Sub FileUpload_UploadedComplete(sender As Object, e As AsyncFileUploadEventArgs) Handles FileUpload.UploadedComplete
        If FileUpload.HasFile Then
            SessionVariables.WatchListAttachment = New KeyValue(Of String, Byte())("WatchListAttachment", FileUpload.FileBytes)
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtMobileNo.Text = "" And txtEmail.Text = "" And txtDocNo.Text = "" And ddlNationality.SelectedValue = -1 Then
            Messages.ShowMessage("Insert one of the following to complete:</br>1. Email</br>2. Mobile</br>3. Document No</br>4. Nationality", Messages.info, Page)
            Exit Sub
        End If


        If DataBuilding IsNot Nothing AndAlso DataBuilding.Rows.Count > 0 Then

            Dim BlackListBuildings As New DataTable("BlackListBuildings")
            BlackListBuildings.Columns.Add("GroupID", GetType(Integer))
            BlackListBuildings.Columns.Add("BuildingID", GetType(Integer))
            BlackListBuildings.Columns.Add("IsActive", GetType(Integer))
            BlackListBuildings.Columns.Add("IsPermanent", GetType(Integer))
            BlackListBuildings.Columns.Add("ExpiryDate", GetType(DateTime))

            For Each row As DataRow In DataBuilding.Rows
                BlackListBuildings.Rows.Add(row("GroupID"), row("BuildingID"), row("IsActive"), row("IsPermanent"), row("ExpiryDate"))
            Next

            Dim objSearchAllUsersBll As New LookupService.SearchAllUsersBll
            With objSearchAllUsersBll
                .MainId = BlackListID
                .IDN = txtDocNo.Text
                .NameAr = txtNameAr.Text
                .NameEn = txtNameEn.Text
                .Mobile = txtMobileNo.Text
                .Nationality = ddlNationality.SelectedValue
                .Email = txtEmail.Text
                .Comment = txtComment.Text
                .UserId = SessionVariables.LoginUser.UsrID
                .UserFullName = SessionVariables.LoginUser.fullName
                .CompanyName = txtCompany.Text
                .DocumentType = ddlDocType.SelectedValue


                If SessionVariables.WatchListAttachment IsNot Nothing AndAlso SessionVariables.WatchListAttachment.Value IsNot Nothing Then
                    .Attachment = SessionVariables.WatchListAttachment.Value
                Else
                    .Attachment = Nothing
                End If

            End With


            Dim obj As New LookupService.LookupServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfSearchAllUsersBll
            MessageResult = obj.BlackList_Save(objSearchAllUsersBll, BlackListBuildings)

            If MessageResult.ErrorCode = 0 Then

                If BlackListID = 0 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.SavingSuccessEn, Messages.SavingSuccessAr), Messages.success, Page)
                    ClearData()
                Else
                    Messages.ShowMessage(IIf(Lang = 0, Messages.UpdateSuccessEn, Messages.UpdateSuccessAr), Messages.success, Page)
                End If

            Else
                If BlackListID = 0 Then
                    Messages.ShowMessage(IIf(Lang = 0, Messages.SavingErrorEn, Messages.SavingErrorAr), Messages.err, Page)
                Else
                    Messages.ShowMessage(IIf(Lang = 0, Messages.UpdateErrorEn, Messages.UpdateErrorAr), Messages.err, Page)
                End If
            End If
        Else
            Messages.ShowMessage("Please, select atleast one building to complete saving", Messages.info, Page)
        End If

        BlackListBuildingID = 0
    End Sub

    Public Sub ClearData()
        BlackListID = 0
        txtNameEn.Text = ""
        txtNameAr.Text = ""
        ddlDocType.SelectedValue = -1
        txtDocNo.Text = ""
        txtMobileNo.Text = ""
        txtEmail.Text = ""
        ddlNationality.SelectedValue = "-1"
        txtCompany.Text = ""
        ddlCompanyGroup.SelectedValue = -1
        LoadBuildings()
        ddlIsActive.SelectedValue = -1
        SessionVariables.WatchListAttachment = Nothing
        ddlIsPermanent.SelectedValue = -1
        txtComment.Text = ""
        txtExpiryDate.DbSelectedDate = Nothing
        DataBuilding = Nothing
        LoadBlackListBuilding()
        BlackListBuildingID = 0
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearData()
    End Sub

    Public Sub BlackListDetails()
        If BlackListID > 0 Then

            Dim obj As New LookupService.LookupServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfBlackListBLL = obj.BlackList_GetByID(BlackListID, SessionVariables.LoginUser.ID, If(SessionVariables.CultureInfo.Value = "en-US", 1, 2))
            Dim ds As DataSet = MessageResult.ds

            Dim dtBlackList As DataTable = ds.Tables(0)
            DataBuilding = ds.Tables(1)
            Try
                DataBuilding.Columns.Add("RowIndex", Type.GetType("System.Int64"))
            Catch ex As Exception

            End Try

            If dtBlackList IsNot Nothing AndAlso dtBlackList.Rows.Count > 0 Then
                txtNameEn.Text = dtBlackList.Rows(0)("NameEN").ToString
                txtNameAr.Text = dtBlackList.Rows(0)("NameAr").ToString
                txtDocNo.Text = dtBlackList.Rows(0)("IDN").ToString
                txtMobileNo.Text = dtBlackList.Rows(0)("MobileNo").ToString
                txtEmail.Text = dtBlackList.Rows(0)("Email").ToString
                txtCompany.Text = dtBlackList.Rows(0)("CompanyName").ToString
                txtComment.Text = dtBlackList.Rows(0)("Reason").ToString
                If Not String.IsNullOrEmpty(dtBlackList.Rows(0)("NATIONALITY").ToString) Then
                    ddlNationality.SelectedValue = dtBlackList.Rows(0)("NATIONALITY").ToString
                End If

                If Not String.IsNullOrEmpty(dtBlackList.Rows(0)("DocumentType").ToString) Then
                    ddlDocType.SelectedValue = dtBlackList.Rows(0)("DocumentType").ToString
                End If

                If IsDBNull(dtBlackList.Rows(0)("Attachment")) = False Then
                    SessionVariables.WatchListAttachment = New KeyValue(Of String, Byte())("WatchListAttachment", dtBlackList.Rows(0)("Attachment"))
                Else
                    SessionVariables.WatchListAttachment = Nothing
                End If

                LoadBlackListBuilding()
            End If

        End If
    End Sub

    Private Sub btnAddBuilding_Click(sender As Object, e As EventArgs) Handles btnAddBuilding.Click
        CreateDataBuilding()

        If BlackListBuildingID > 0 Then
            Dim MessageResult As LookupService.MessageResultOfBlackListBLL
            Dim obj As New LookupService.LookupServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            MessageResult = obj.BlackListBuilding_Save(BlackListBuildingID, BlackListID, ddlBuildings.SelectedValue, ddlIsActive.SelectedValue, ddlIsPermanent.SelectedValue, txtExpiryDate.SelectedDate, ddlCompanyGroup.SelectedValue)

            BlackListDetails()
        Else

            Dim AllowAdd As Integer = 1
            Dim SelectOneBuilding As Integer = 0
            For Each item As ListItem In ddlBuildings.Items
                If item.Selected = True Then
                    SelectOneBuilding = 1
                    For Each row As DataRow In DataBuilding.Rows
                        Dim hfBuildingID As Integer = row("BuildingID").ToString
                        If hfBuildingID = item.Value Then
                            AllowAdd = 0
                            Continue For
                        End If
                    Next

                    If AllowAdd = 1 Then
                        DataBuilding.Rows.Add(0, ddlCompanyGroup.SelectedItem.Text, ddlBuildings.SelectedItem.Text, ddlCompanyGroup.SelectedValue, item.Value, ddlIsActive.SelectedValue, ddlIsPermanent.SelectedValue, txtExpiryDate.SelectedDate, DateTime.Now.Ticks)
                    Else
                        Messages.ShowMessage(IIf(Lang = 0, Messages.ErrorBuldingAlreadyExistEn, Messages.ErrorBuldingAlreadyExistAr), Messages.err, Page)
                    End If

                    item.Selected = False
                    AllowAdd = 1
                End If
            Next
            If (SelectOneBuilding = 0) Then
                Messages.ShowMessage(IIf(Lang = 0, Messages.ErrorBuldingSelectEn, Messages.ErrorBuldingSelectAr), Messages.err, Page)
                Return
            End If
            LoadBlackListBuilding()


        End If
        ddlCompanyGroup.SelectedValue = -1
        LoadBuildings()
        ddlIsPermanent.SelectedValue = -1
        txtExpiryDate.DbSelectedDate = Nothing
        ddlIsActive.SelectedValue = -1
        BlackListBuildingID = 0
        ddlCompanyGroup.Enabled = True
        ddlBuildings.Enabled = True
    End Sub

    Public Sub LoadBlackListBuilding()
        gvBuildings.DataSource = DataBuilding
        gvBuildings.DataBind()

        If BlackListID > 0 Then
            If SessionVariables.LoginUser.AllowWatchListDelete = 1 Then
                If gvBuildings.Rows.Count = 1 Then
                    Dim imgDelete As ImageButton = CType(gvBuildings.Rows(0).FindControl("btnDelete"), ImageButton)
                    imgDelete.OnClientClick = "return confirm('This will delete the basic details as well?');"
                End If
            Else
                gvBuildings.Columns(6).Visible = False
            End If

            gvBuildings.Columns(5).Visible = True
        Else
            gvBuildings.Columns(5).Visible = True
        End If
    End Sub

    Public Sub CreateDataBuilding()
        If DataBuilding Is Nothing Then
            Dim dtBuildings As New DataTable("BlackListBuildings")
            dtBuildings.Columns.Add("RecID", GetType(Integer))
            dtBuildings.Columns.Add("GroupName", GetType(String))
            dtBuildings.Columns.Add("BuildingName", GetType(String))
            dtBuildings.Columns.Add("GroupID", GetType(Integer))
            dtBuildings.Columns.Add("BuildingID", GetType(Integer))
            dtBuildings.Columns.Add("IsActive", GetType(Integer))
            dtBuildings.Columns.Add("IsPermanent", GetType(Integer))
            dtBuildings.Columns.Add("ExpiryDate", GetType(DateTime))
            dtBuildings.Columns.Add("RowIndex", Type.GetType("System.Int64"))
            DataBuilding = dtBuildings
        End If
    End Sub

    Private Sub gvBuildings_PageIndexChanging(sender As Object, e As GridViewPageEventArgs) Handles gvBuildings.PageIndexChanging
        gvBuildings.PageIndex = e.NewPageIndex
        LoadBlackListBuilding()
    End Sub

    Private Sub gvBuildings_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvBuildings.RowDataBound

        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim imgDelete As ImageButton = DirectCast(e.Row.FindControl("btnDelete"), ImageButton)
            imgDelete.OnClientClick = "return confirm(' " & GetResourceValue("DeleteConfirm") & "');"
        End If
    End Sub

    Private Sub gvBuildings_RowCommand(sender As Object, e As GridViewCommandEventArgs) Handles gvBuildings.RowCommand
        If e.CommandName = "Del" Then
            If BlackListID > 0 Then
                Try
                    Dim row As GridViewRow = CType(CType(e.CommandSource, ImageButton).NamingContainer, GridViewRow)
                    Dim hfRecID As Long = CType(row.FindControl("hfRecID"), HiddenField).Value

                    Dim MessageResult As LookupService.MessageResultOfBlackListBLL
                    Dim obj As New LookupService.LookupServiceSoapClient()
                    obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                    obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                    MessageResult = obj.BlackListBuilding_Delete(hfRecID, BlackListID)
                    If MessageResult.ErrorCode = 0 Then
                        Dim rows As DataRow() = DataBuilding.Select("RecID=" & hfRecID)
                        For Each r As DataRow In rows
                            DataBuilding.Rows.Remove(r)
                        Next
                        DataBuilding.AcceptChanges()
                        Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteSuccessEn, Messages.DeleteSuccessAr), Messages.success, Page)

                    ElseIf MessageResult.ErrorCode = 1 Then
                        Response.Redirect("../Admin/WatchListVisitors.aspx", False)

                    Else
                        Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorEn), Messages.err, Page)
                    End If

                Catch ex As Exception
                    CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
                    Messages.ShowMessage(IIf(Lang = 0, Messages.DeleteErrorEn, Messages.DeleteErrorEn), Messages.err, Page)
                End Try
                BlackListDetails()
            Else
                Dim rows As DataRow() = DataBuilding.Select("BuildingID=" & e.CommandArgument)
                For Each row As DataRow In rows
                    DataBuilding.Rows.Remove(row)
                Next
                DataBuilding.AcceptChanges()
                LoadBlackListBuilding()
            End If

        ElseIf e.CommandName = "Upd" Then
            Dim row As GridViewRow = CType(CType(e.CommandSource, ImageButton).NamingContainer, GridViewRow)
            Dim dtRow As DataRow()
            If BlackListID > 0 Then
                Try
                    dtRow = DataBuilding.Select("RecID=" & e.CommandArgument)
                    BlackListBuildingID = e.CommandArgument
                Catch ex As Exception
                    CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
                End Try
            Else
                Try
                    dtRow = DataBuilding.Select("RowIndex=" & CType(row.FindControl("hfRowIndex"), HiddenField).Value)
                    BlackListBuildingID = 0
                Catch ex As Exception
                    CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
                End Try
            End If

            For Each r As DataRow In dtRow
                ddlCompanyGroup.SelectedValue = CType(r.Item("GroupID"), Integer)
                LoadBuildingsByAdnocGroupID()
                ddlBuildings.SelectedValue = CType(r.Item("BuildingID"), Integer)
                ddlIsPermanent.SelectedValue = CType(r.Item("IsPermanent"), Integer)
                ddlIsActive.SelectedValue = CType(r.Item("IsActive"), Integer)
                If Not (r.Item("ExpiryDate").ToString = "") Then
                    Dim ExpiryDate As Date = CType(r.Item("ExpiryDate"), Date)
                    If ExpiryDate >= Date.Now Then
                        txtExpiryDate.MinDate = Date.Now
                    Else
                        txtExpiryDate.MinDate = ExpiryDate
                    End If

                    txtExpiryDate.DbSelectedDate = ExpiryDate
                End If
                DataBuilding.Rows.Remove(r)
            Next
            DataBuilding.AcceptChanges()
            gvBuildings.DataSource = DataBuilding
            gvBuildings.DataBind()
        End If
    End Sub
End Class
