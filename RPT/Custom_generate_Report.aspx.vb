Imports SmartV.UTILITIES
Imports System.Data
Imports System.Reflection
Imports System.Web.UI.DataVisualization.Charting
Imports System.Drawing
Imports System.IO
Imports ClosedXML.Excel


Partial Class Custom_generate_Report
    Inherits BilingualPage
    Dim lang As Integer
    Dim arConditions As New ArrayList
#Region "Variables"
    <Serializable()>
    Class Condition
        Dim cfield As String
        Dim cOperator As String
        Dim cValue As String
        Dim cLogical As String
        Dim cDataType As String
        Public Property DataType() As String
            Get
                DataType = cDataType
            End Get
            Set(ByVal value As String)
                cDataType = value
            End Set
        End Property
        Public Property Field() As String
            Get
                Field = cfield
            End Get
            Set(ByVal value As String)
                cfield = value
            End Set
        End Property
        Public Property Operation() As String
            Get
                Operation = cOperator
            End Get
            Set(ByVal value As String)
                cOperator = value
            End Set
        End Property
        Public Property Value() As String
            Get
                Value = cValue
            End Get
            Set(ByVal value As String)
                cValue = value
            End Set
        End Property
        Public Property Logical() As String
            Get
                Logical = cLogical
            End Get
            Set(ByVal value As String)
                cLogical = value
            End Set
        End Property
    End Class
#End Region

    Protected Sub RPT_MonthlyVisit_Report_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        Dim formID As String = "258"
        If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
            Response.Redirect("~/default/Logout.aspx")
        End If
        If Not Me.Page.IsPostBack Then
            If (SessionVariables.CultureInfo.Value = "en-US") Then
                Me.lbstepHeader.Text = "Step 1: Select Report Data Source"
            Else
                Me.lbstepHeader.Text = "الخطوة الاولى : يرجى تحديد مصدر البيانات"
            End If
            If SessionVariables.CultureInfo.Value = "en-US" Then
                PageHeader1.HeaderText = "Custom Generate Report"
                lang = 0
            Else
                PageHeader1.HeaderText = "كشف بقائمة الزائرين"
                lang = 1
            End If
            Me.txtWhere.Enabled = False
            Me.txtWhere.Visible = False
            visibility(False)
            FillViewNames()
            ViewState("arConditions") = arConditions
            wrdQuery.ActiveStepIndex = 0
            'lstTables.ButtonSettings.Position = Telerik.Web.UI.ListBoxButtonPosition.Right
            'lstSelectedTables.ButtonSettings.Position = Telerik.Web.UI.ListBoxButtonPosition.Right
        Else
            arConditions = ViewState("arConditions")
        End If
        UnloadUpdate()
    End Sub

    Protected Sub Page_PreRender(sender As Object, e As EventArgs) Handles Me.PreRender
        ' Force integer pixel values to prevent Telerik postback float error
        lstTables.Width = New System.Web.UI.WebControls.Unit(500, System.Web.UI.WebControls.UnitType.Pixel)
        lstTables.Height = New System.Web.UI.WebControls.Unit(400, System.Web.UI.WebControls.UnitType.Pixel)
        lstSelectedTables.Width = New System.Web.UI.WebControls.Unit(500, System.Web.UI.WebControls.UnitType.Pixel)
        lstSelectedTables.Height = New System.Web.UI.WebControls.Unit(400, System.Web.UI.WebControls.UnitType.Pixel)
    End Sub

    Public Sub FillViewNames()
        Try
            Dim dt As DataTable
            ddlNames.Items.Clear()

            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpFloors = obj.Get_Custom_Views(lang)
            dt = MessageResult.Data

            ddlNames.DataTextField = "ShowName"
            ddlNames.DataValueField = "Name"
            ddlNames.DataSource = MessageResult.Data
            ddlNames.DataBind()
            ddlNames.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub Excel_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) 'Handles btnPrint.Click
        If Me.txtWhere.Text.Trim.Length > 0 Then

            Try
                Dim dt As New DataTable
                Dim obj As New LookupService.LookupServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As LookupService.MessageResultOfLkpFloors = obj.CustomRpt_GetOutput(Me.txtWhere.Text.Trim)
                dt = MessageResult.Data
                If dt Is Nothing Then
                    If (SessionVariables.CultureInfo.Value = "en-US") Then

                        Messages.ShowMessage("No Records Found", Messages.info, Me.Page)
                    Else
                        Messages.ShowMessage("لا يوجد سجلات", Messages.info, Me.Page)
                    End If
                    Exit Sub
                Else
                    If dt.Rows.Count = 0 Then
                        If (SessionVariables.CultureInfo.Value = "en-US") Then
                            Messages.ShowMessage("No Records Found", Messages.info, Me.Page)

                        Else
                            Messages.ShowMessage("لا يوجد سجلات", Messages.info, Me.Page)
                        End If
                        Exit Sub
                    Else
                        ExportDataTableToExcel(dt)
                        'ExportToExcel(dt)
                    End If
                End If
            Catch ex As Exception


            End Try

        End If
    End Sub




    Private Sub visibility(ByVal status As Boolean)
        lstTables.Visible = status
        lstSelectedTables.Visible = status


        imgExcel.Visible = status
        'btnMove.Visible = status
        'btnMoveAll.Visible = status
        'btnRemove.Visible = status
        'btnRemoveAll.Visible = status

    End Sub
    ''Protected Sub wrdQuery_NextButtonClick(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.WizardNavigationEventArgs) Handles wrdQuery.NextButtonClick
    ''    ViewState("Prev") = lbstepHeader.Text
    ''    lbstepHeader.Text = ""
    ''    lbstepHeader.Text = "STEP " & (wrdQuery.ActiveStepIndex + 2) & ":" & wrdQuery.ActiveStep.Title.ToUpper
    ''    If e.CurrentStepIndex = 0 Then
    ''        If ddlNames.SelectedValue <> "-1" Then
    ''            Dim dt As DataTable
    ''            dt = Nothing

    ''            Dim obj As New LookupService.LookupServiceSoapClient()

    ''            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
    ''            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

    ''            Dim MessageResult As LookupService.MessageResultOfLkpFloors = obj.CustomRpt_GetCouloumns(ddlNames.SelectedValue.Trim())
    ''            dt = MessageResult.Data
    ''            If Not dt Is Nothing Then
    ''                If dt.Rows.Count > 0 Then
    ''                    visibility(True)
    ''                    FillColumns(ddlNames.SelectedValue.Trim())
    ''                Else
    ''                    visibility(False)
    ''                End If
    ''            Else
    ''                visibility(False)
    ''            End If
    ''            lstTables.DataValueField = "DATA_TYPE"
    ''            lstTables.DataTextField = "COLUMN_NAME"
    ''            lstTables.DataSource = dt
    ''            lstTables.DataBind()
    ''            lstSelectedTables.Items.Clear()
    ''            txtWhere.Text = ""
    ''            lstTables.DataValueField = "DATA_TYPE"
    ''            lstTables.DataTextField = "COLUMN_NAME"
    ''            lstTables.DataSource = dt
    ''            lstTables.DataBind()
    ''        Else
    ''            If (SessionVariables.CultureInfo.Value = "en-US") Then

    ''                Messages.ShowMessage("Please select table", Messages.info, Me.Page)
    ''            Else

    ''                Messages.ShowMessage(" يرجى الاختيار", Messages.info, Me.Page)
    ''            End If

    ''            e.Cancel = True
    ''        End If
    ''    ElseIf e.CurrentStepIndex = 1 Then
    ''        If lstSelectedTables.Items.Count <= 0 Then
    ''            If (SessionVariables.CultureInfo.Value = "en-US") Then
    ''                Messages.ShowMessage("Please select at least one field", Messages.info, Me.Page)
    ''            Else

    ''                Messages.ShowMessage("يرجى اختيار حقل على الاقل", Messages.info, Me.Page)
    ''            End If

    ''            e.Cancel = True
    ''        End If
    ''    ElseIf e.CurrentStepIndex = 2 Then
    ''        If arConditions.Count > 0 Then
    ''            buildConditionFromGrid()
    ''        Else
    ''            buildCondition()
    ''        End If
    ''    ElseIf e.CurrentStepIndex = 3 Then
    ''        BuildforSort()
    ''    End If

    ''End Sub


    Protected Sub wrdQuery_NextButtonClick(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.WizardNavigationEventArgs) Handles wrdQuery.NextButtonClick
        ViewState("Prev") = lbstepHeader.Text
        lbstepHeader.Text = ""
        lbstepHeader.Text = "STEP " & (wrdQuery.ActiveStepIndex + 2) & ":" & wrdQuery.ActiveStep.Title.ToUpper

        If e.CurrentStepIndex = 0 Then
            If ddlNames.SelectedValue <> "-1" Then
                Dim dt As DataTable
                dt = Nothing

                Dim obj As New LookupService.LookupServiceSoapClient()
                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As LookupService.MessageResultOfLkpFloors = obj.CustomRpt_GetCouloumns(ddlNames.SelectedValue.Trim())
                dt = MessageResult.Data

                If Not dt Is Nothing Then
                    If dt.Rows.Count > 0 Then
                        visibility(True)
                        FillColumns(ddlNames.SelectedValue.Trim())

                        ' Convert DATA_TYPE column to String to avoid RadListBox
                        ' postback deserialization error (float cannot convert to Int32)
                        Dim safeDt As DataTable = ConvertDataTypeColumnToString(dt)

                        lstTables.DataValueField = "DATA_TYPE"
                        lstTables.DataTextField = "COLUMN_NAME"
                        lstTables.DataSource = safeDt
                        lstTables.DataBind()
                    Else
                        visibility(False)
                        lstTables.DataSource = Nothing
                        lstTables.DataBind()
                    End If
                Else
                    visibility(False)
                    lstTables.DataSource = Nothing
                    lstTables.DataBind()
                End If

                lstSelectedTables.Items.Clear()
                txtWhere.Text = ""

            Else
                If (SessionVariables.CultureInfo.Value = "en-US") Then
                    Messages.ShowMessage("Please select table", Messages.info, Me.Page)
                Else
                    Messages.ShowMessage(" يرجى الاختيار", Messages.info, Me.Page)
                End If
                e.Cancel = True
            End If

        ElseIf e.CurrentStepIndex = 1 Then
            If lstSelectedTables.Items.Count <= 0 Then
                If (SessionVariables.CultureInfo.Value = "en-US") Then
                    Messages.ShowMessage("Please select at least one field", Messages.info, Me.Page)
                Else
                    Messages.ShowMessage("يرجى اختيار حقل على الاقل", Messages.info, Me.Page)
                End If
                e.Cancel = True
            End If

        ElseIf e.CurrentStepIndex = 2 Then
            If arConditions.Count > 0 Then
                buildConditionFromGrid()
            Else
                buildCondition()
            End If

        ElseIf e.CurrentStepIndex = 3 Then
            BuildforSort()
        End If

    End Sub


    ' Helper function: ensures DATA_TYPE column is always String
    ' to prevent RadListBox postback crash when value is float/decimal
    Private Function ConvertDataTypeColumnToString(ByVal dt As DataTable) As DataTable
        If dt Is Nothing Then Return dt
        If Not dt.Columns.Contains("DATA_TYPE") Then Return dt
        If dt.Columns("DATA_TYPE").DataType = GetType(String) Then Return dt

        Try
            ' Build a new table with same columns but DATA_TYPE as String
            Dim dtNew As DataTable = New DataTable()

            For Each col As DataColumn In dt.Columns
                If col.ColumnName = "DATA_TYPE" Then
                    dtNew.Columns.Add(New DataColumn("DATA_TYPE", GetType(String)))
                Else
                    dtNew.Columns.Add(New DataColumn(col.ColumnName, col.DataType))
                End If
            Next

            ' Copy all rows, converting DATA_TYPE to string
            For Each row As DataRow In dt.Rows
                Dim newRow As DataRow = dtNew.NewRow()
                For Each col As DataColumn In dt.Columns
                    If col.ColumnName = "DATA_TYPE" Then
                        newRow("DATA_TYPE") = If(row(col.ColumnName) Is DBNull.Value, "", row(col.ColumnName).ToString().Trim())
                    Else
                        newRow(col.ColumnName) = row(col.ColumnName)
                    End If
                Next
                dtNew.Rows.Add(newRow)
            Next

            Return dtNew

        Catch ex As Exception
            ' If conversion fails for any reason, return original
            Return dt
        End Try
    End Function



    Private Sub FillColumns(ByVal tablename As String)
        Try
            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpFloors = obj.CustomRpt_GetCouloumns_List(ddlNames.SelectedValue.Trim())



            ddlwhere.Items.Clear()


            ddlwhere.DataTextField = "COLUMN_NAME"
            ddlwhere.DataValueField = "Nos"
            ddlwhere.DataSource = MessageResult.Data
            ddlwhere.DataBind()
            ddlwhere.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))

            ddlSort.Items.Clear()

            ddlSort.DataTextField = "COLUMN_NAME"
            ddlSort.DataValueField = "Nos"
            ddlSort.DataSource = MessageResult.Data
            ddlSort.DataBind()
            ddlSort.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))







        Catch ex As Exception
        End Try
    End Sub
    Private Sub buildCondition()
        Dim strsql As String


        buildQuery()
        If ddlwhere.SelectedValue = "-1" Or txtCondition.Text.Trim = "" Then
            Exit Sub
        End If

        If txtWhere.Text.Trim.Contains("where") Then
            strsql = txtWhere.Text & " " & "and"
        Else
            strsql = txtWhere.Text & " " & "where"
        End If
        If ddlwhere.SelectedValue <> "-1" Then
            strsql = strsql & " " & ddlwhere.SelectedItem.Text
        End If
        If ddlOperator.SelectedValue <> -1 Then
            strsql = strsql & " " & ddlOperator.SelectedItem.Text.Trim()
        End If
        Dim dttype As String = getdatattype()
        If txtCondition.Text <> "" Then
            If dttype = "varchar" Or dttype = "nvarchar" Or dttype = "char" Then
                If ddlOperator.SelectedItem.Text = "like" Then
                    strsql = strsql & " '" & txtCondition.Text.Trim() & "%'"
                Else
                    strsql = strsql & " '" & txtCondition.Text.Trim() & "'"
                End If
            Else
                strsql = strsql & " " & txtCondition.Text.Trim()
            End If
        End If
        If Not rdbCondition.SelectedDate Is Nothing Then
            strsql = strsql & " '" & rdbCondition.SelectedDate & "'"
        End If
        txtWhere.Text = strsql
    End Sub
    Private Function getdatattype() As String
        Dim datatype As String
        datatype = Regex.Replace(ddlwhere.SelectedValue.Trim(), "[^0-9]", "")
        Dim dttype As String = ddlwhere.SelectedValue.Replace(datatype, "")
        Return dttype
    End Function
    Private Sub buildQuery()
        Dim strsql As String
        Dim fields As String
        If lstTables.Items.Count = 0 And lstSelectedTables.Items.Count > 0 Then
            txtWhere.Text = "select * from " & ddlNames.SelectedValue.Trim
            Exit Sub
        End If
        If lstSelectedTables.Items.Count > 0 Then
            strsql = "Select"
            fields = ""
            Dim count As Integer
            count = lstSelectedTables.Items.Count
            For i As Integer = 0 To count - 1 Step 1
                If i = 0 Then
                    fields = lstSelectedTables.Items(i).Text
                Else
                    fields = fields & "," & lstSelectedTables.Items(i).Text
                End If
            Next
            txtWhere.Text = strsql & " " & fields & " " & "from" & " " & ddlNames.SelectedValue.Trim()
        Else
            txtWhere.Text = ""
        End If
    End Sub
    Private Sub buildConditionFromGrid()
        Dim strsql As String

        If ddlOperator.SelectedValue = 0 Then
            If (SessionVariables.CultureInfo.Value = "en-US") Then

                Messages.ShowMessage("Please Select Operator", Messages.info, Me.Page)
            Else

                Messages.ShowMessage("يرجى اختيار المعامل", Messages.info, Me.Page)
            End If
            Exit Sub
        End If
        buildQuery()
        If txtWhere.Text.Trim.Contains("where") Then
            strsql = txtWhere.Text & " " & "and"
        Else
            strsql = txtWhere.Text & " " & "where"
        End If
        For i As Integer = 0 To arConditions.Count - 1
            strsql = strsql & " " & arConditions(i).Field
            strsql = strsql & " " & arConditions(i).Operation
            Dim datatype As String
            datatype = Regex.Replace(arConditions(i).DataType, "[^0-9]", "")
            Dim dttype As String = arConditions(i).DataType.Replace(datatype, "")

            If dttype = "varchar" Or dttype = "nvarchar" Or dttype = "char" Then
                If arConditions(i).Operation = "like" Then
                    strsql = strsql & " '" & arConditions(i).Value & "%'"
                Else
                    strsql = strsql & " '" & arConditions(i).Value & "'"
                End If
            ElseIf dttype = "datetime" Then
                strsql = strsql & " '" & arConditions(i).Value & "'"
            Else
                strsql = strsql & " " & arConditions(i).Value
            End If

            If arConditions(i).Logical <> "----" Then
                If i < arConditions.Count - 1 Then
                    strsql = strsql & " " & arConditions(i).Logical
                End If
            Else
                If i < arConditions.Count - 1 Then
                    strsql = strsql & " AND"
                End If
            End If
        Next
        txtWhere.Text = strsql
    End Sub
    Private Sub BuildforSort()
        Dim strsql As String

        If txtWhere.Text.Trim() = "" Then
            txtWhere.Text = "select * from " & ddlNames.SelectedValue.Trim
        End If

        If txtWhere.Text.Trim.Contains("order by") Then
            strsql = txtWhere.Text & " " & ","
        Else
            strsql = txtWhere.Text & " " & "order by"
        End If

        If ddlSort.SelectedValue <> "-1" Then
            strsql = strsql & " " & ddlSort.SelectedItem.Text
        Else
            Exit Sub
        End If
        If strsql.Trim.Contains("ASC") Or strsql.Trim.Contains("DESC") Then
            strsql = strsql.Replace("ASC", "")
            strsql = strsql.Replace("DESC", "")

            If rdoOrder.SelectedIndex <> -1 Then
                strsql = strsql & " " & rdoOrder.SelectedValue.ToString()
            End If
        Else
            If rdoOrder.SelectedIndex <> -1 Then
                strsql = strsql & " " & rdoOrder.SelectedValue.ToString()
            End If
        End If
        txtWhere.Text = strsql
    End Sub
    Protected Sub ddlwhere_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlwhere.SelectedIndexChanged
        Dim datatype As String
        datatype = Regex.Replace(ddlwhere.SelectedValue.Trim(), "[^0-9]", "")
        Dim dttype As String = ddlwhere.SelectedValue.Replace(datatype, "")
        visibility2(True)
        visibility1(dttype)
        Filloperators(dttype)
    End Sub
    Private Sub visibility2(ByVal status As Boolean)
        rdbCondition.Visible = status

    End Sub
    Private Sub visibility1(ByVal type As String)
        If type = "datetime" Then 'for datetime 
            txtCondition.Visible = False
            txtCondition.Text = ""
            rdbCondition.Visible = True
        Else 'string ,int,float numeric etc
            txtCondition.Visible = True
            rdbCondition.Visible = False
            rdbCondition.SelectedDate = Nothing
        End If
    End Sub
    Private Sub Filloperators(ByVal Datatype As String)
        If Datatype = "int" Or Datatype = "float" Or Datatype = "numeric" Then
            FillIntegerOp()
        ElseIf Datatype = "nvarchar" Or Datatype = "varchar" Then
            fillStringOp()
        ElseIf Datatype = "datetime" Then
            fillDatetimeOp()
        End If
    End Sub
    Private Sub FillIntegerOp()
        ddlOperator.Items.Clear()
        Dim lst As New ListItem
        'lst = New ListItem("Please Select", 0)
        'ddlOperator.Items.Add(lst)
        lst = New ListItem("<", 1)
        ddlOperator.Items.Add(lst)
        lst = New ListItem(">", 2)
        ddlOperator.Items.Add(lst)
        lst = New ListItem("<>", 3)
        ddlOperator.Items.Add(lst)
        lst = New ListItem("<=", 4)
        ddlOperator.Items.Add(lst)
        lst = New ListItem(">=", 5)
        ddlOperator.Items.Add(lst)
        lst = New ListItem("=", 6)
        ddlOperator.Items.Add(lst)
    End Sub
    Private Sub fillStringOp()
        ddlOperator.Items.Clear()
        Dim lst As New ListItem
        'lst = New ListItem("Please Select", 0)
        'ddlOperator.Items.Add(lst)
        lst = New ListItem("=", 1)
        ddlOperator.Items.Add(lst)
        lst = New ListItem("like", 2)
        ddlOperator.Items.Add(lst)
        lst = New ListItem("not equal", 3)
        ddlOperator.Items.Add(lst)
    End Sub
    Private Sub fillDatetimeOp()
        ddlOperator.Items.Clear()
        Dim lst As New ListItem
        'lst = New ListItem("Please Select", 0)
        'ddlOperator.Items.Add(lst)
        lst = New ListItem("<", 1)
        ddlOperator.Items.Add(lst)
        lst = New ListItem(">", 2)
        ddlOperator.Items.Add(lst)
        lst = New ListItem("<>", 3)
        ddlOperator.Items.Add(lst)
        lst = New ListItem("<=", 4)
        ddlOperator.Items.Add(lst)
        lst = New ListItem(">=", 5)
        ddlOperator.Items.Add(lst)
        lst = New ListItem("=", 6)
        ddlOperator.Items.Add(lst)
    End Sub
    Protected Sub wrdQuery_FinishButtonClick(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.WizardNavigationEventArgs) Handles wrdQuery.FinishButtonClick
        Response.Redirect("Custom_generate_Report.aspx")
        If (SessionVariables.CultureInfo.Value = "en-US") Then
            Me.lbstepHeader.Text = "Step 1: Select Report Data Source"
        Else
            Me.lbstepHeader.Text = "الخطوة الاولى: يرجى تحديد مصدر البيانات"
        End If

        txtWhere.Text = ""
        txtCondition.Text = ""
        arConditions.Clear()
        gvConditions.DataSource = Nothing
        gvConditions.DataBind()
        lstSelectedTables.Items.Clear()
        lstTables.Items.Clear()
        ddlNames.SelectedValue = "-1"
        ddlSort.SelectedValue = -1
        ddlwhere.SelectedValue = -1

        ddlLogicalOp.SelectedIndex = 0
        wrdQuery.ActiveStepIndex = 0
    End Sub
    Protected Sub imbAdd_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles imbAdd.Click
        If ddlwhere.SelectedValue = "-1" Then
            If (SessionVariables.CultureInfo.Value = "en-US") Then

                Messages.ShowMessage("Please select field", Messages.info, Me.Page)
            Else
                Messages.ShowMessage("يرجى اختيار الحقل", Messages.info, Me.Page)
            End If
            Exit Sub
        End If
        If txtCondition.Visible = True And txtCondition.Text.Trim = "" Then
            If (SessionVariables.CultureInfo.Value = "en-US") Then

                Messages.ShowMessage("Please enter value", Messages.info, Me.Page)
            Else
                Messages.ShowMessage("يرجى ادخال القيمة", Messages.info, Me.Page)
            End If
            Exit Sub
        End If
        If rdbCondition.Visible = True And rdbCondition.SelectedDate Is Nothing Then
            If (SessionVariables.CultureInfo.Value = "en-US") Then

                Messages.ShowMessage("Please enter value", Messages.info, Me.Page)
            Else
                Messages.ShowMessage("يرجى اختيار القيمة", Messages.info, Me.Page)
            End If
            Exit Sub
        End If
        Dim newCondition As New Condition
        With newCondition
            .Field = ddlwhere.SelectedItem.Text
            .DataType = ddlwhere.SelectedItem.Value
            .Operation = ddlOperator.SelectedItem.Text
            .Value = IIf(rdbCondition.Visible = True, rdbCondition.SelectedDate.ToString, txtCondition.Text)
            .Logical = ddlLogicalOp.SelectedItem.Text
        End With
        arConditions.Add(newCondition)
        Dim conditions(arConditions.Count - 1) As Condition
        For index As Integer = 0 To arConditions.Count - 1
            conditions(index) = arConditions(index)
        Next
        With gvConditions
            .DataSource = conditions
            .DataBind()
        End With
        ClearCondition()
        ViewState("arConditions") = arConditions
    End Sub
    Sub ClearCondition()
        txtCondition.Text = ""
        ddlwhere.SelectedValue = -1
        ddlOperator.SelectedIndex = 0
        ddlLogicalOp.SelectedIndex = 0
        rdbCondition.Visible = False
        txtCondition.Visible = True
    End Sub
    Protected Sub gvConditions_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvConditions.RowDeleting
        arConditions.RemoveAt(e.RowIndex)
        Dim conditions(arConditions.Count - 1) As Condition
        For index As Integer = 0 To arConditions.Count - 1
            conditions(index) = arConditions(index)
        Next
        With gvConditions
            .DataSource = conditions
            .DataBind()
        End With
        ViewState("arConditions") = arConditions
    End Sub
    Private Sub ExportToWord(ByVal dt As DataTable)
        If Not dt Is Nothing Then
            If dt.Rows.Count > 0 Then
                Dim GridView1 As New GridView()
                GridView1.AllowPaging = False
                GridView1.DataSource = dt
                GridView1.DataBind()
                Response.Clear()
                Response.Buffer = True
                Response.AddHeader("content-disposition", "attachment;filename=DataTable.doc")
                Response.Charset = ""
                Response.ContentType = "application/vnd.ms-word "
                Dim sw As New StringWriter()
                Dim hw As New HtmlTextWriter(sw)
                For i As Integer = 0 To GridView1.Rows.Count - 1


                    GridView1.Rows(i).Attributes.Add("class", "textmode")
                Next
                GridView1.RenderControl(hw)
                Response.Output.Write(sw.ToString())
                Response.Flush()
                Response.End()
            End If
        End If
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
                    Response.AddHeader("content-disposition", "attachment; filename=CustomReport" & DateTime.Now.ToShortDateString & ".xlsx")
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
    Public Sub ExportToChart(ByVal dt As DataTable, Xaxis As String, Yaxis As String)
        Try

            Dim chartType As String
            Dim dtCAChart As New DataTable
            dtCAChart = dt
            If dtCAChart Is Nothing Then
                chvisit.Visible = False
                Exit Sub
            ElseIf dtCAChart.Rows.Count = 0 Then
                chvisit.Visible = False
                Exit Sub
            End If
            chvisit.DataSource = dtCAChart
            chvisit.Series("Default").XValueMember = Xaxis.ToString.Replace("[", "").Replace("]", "")
            chvisit.Series("Default").YValueMembers = Yaxis.ToString.Replace("[", "").Replace("]", "")
            chvisit.DataBind()
            chvisit.Series("Default").SmartLabelStyle.Enabled = True
            chvisit.Series("Default").IsValueShownAsLabel = True
            chartType = ddlcharttype.SelectedValue
            Select Case chartType
                Case "1"
                    chvisit.Series("Default").ChartType = SeriesChartType.Column
                Case "2"
                    chvisit.Series("Default").ChartType = SeriesChartType.Pie
                Case "3"
                    chvisit.Series("Default").ChartType = SeriesChartType.Bar
                Case "4"
                    chvisit.Series("Default").ChartType = SeriesChartType.BoxPlot
                Case "5"
                    chvisit.Series("Default").ChartType = SeriesChartType.Funnel
                Case "6"
                    chvisit.Series("Default").ChartType = SeriesChartType.Point
                Case "7"
                    chvisit.Series("Default").ChartType = SeriesChartType.Spline
                Case "8"
                    chvisit.Series("Default").ChartType = SeriesChartType.Bubble
            End Select
            chvisit.Series("Default").ToolTip = "#PERCENT"
            Dim colors() As Color = New Color() {System.Drawing.ColorTranslator.FromHtml("#fe173d"), System.Drawing.ColorTranslator.FromHtml("#38bafd"), System.Drawing.ColorTranslator.FromHtml("#8ab90d"), System.Drawing.ColorTranslator.FromHtml("#ffbf14"), System.Drawing.ColorTranslator.FromHtml("#c7cb51"), System.Drawing.ColorTranslator.FromHtml("#c97ce2"), System.Drawing.ColorTranslator.FromHtml("#f14b89"), System.Drawing.ColorTranslator.FromHtml("#83bfb5"), System.Drawing.ColorTranslator.FromHtml("#facb67"), System.Drawing.ColorTranslator.FromHtml("#78cffc"), System.Drawing.ColorTranslator.FromHtml("#fe173d"), System.Drawing.ColorTranslator.FromHtml("#ffbf14")}
            Dim series As Series
            For Each series In chvisit.Series
                Dim point As DataPoint
                For Each point In series.Points
                    chvisit.Series(0).Points(series.Points.IndexOf(point)).Color = colors(series.Points.IndexOf(point))
                Next
            Next
            chvisit.ChartAreas("ChartArea1").AxisX.MajorGrid.Enabled = False
            chvisit.ChartAreas("ChartArea1").AxisY.MajorGrid.Enabled = False
            chvisit.ChartAreas("ChartArea1").AxisX.Interval = 1
            chvisit.ChartAreas("ChartArea1").AxisX.LabelStyle.Interval = 1
        Catch ex As Exception

        End Try
    End Sub
    Sub chartView()
        Try
            If Me.txtWhere.Text.Trim.Length > 0 Then
                Dim dt As DataTable
                dt = Nothing

                Dim MainQuery As String = txtWhere.Text.Trim
                MainQuery = sep(MainQuery)
                MainQuery = sepSelect(MainQuery)
                Dim s As String = MainQuery.ToString.Trim
                Dim values As String() = s.Split(","c)
                If Not values.Length = 2 Then
                    If SessionVariables.CultureInfo.Value = "en-US" Then

                        Messages.ShowMessage("Please check your query,Only allowed chart X & Y Axis Columns", Messages.info, Me.Page)
                    Else

                        Messages.ShowMessage("يرجى فحص الاستعلام,فقط يسم برسم بياني X & Y اعمدة", Messages.info, Me.Page)
                    End If
                    Exit Sub
                End If

                Dim obj As New LookupService.LookupServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageResult As LookupService.MessageResultOfLkpFloors = obj.GetPrintData(Me.txtWhere.Text.Trim)
                dt = MessageResult.Data
                If dt.Rows.Count = 0 Then
                    If SessionVariables.CultureInfo.Value = "en-US" Then

                        Messages.ShowMessage("No Records Found", Messages.info, Me.Page)
                    Else

                        Messages.ShowMessage("لا يوجد بيانات", Messages.info, Me.Page)
                    End If
                    Exit Sub
                End If
                ExportToChart(dt, values(0).Trim(), values(1).Trim())
                Chart.Visible = True

            End If
        Catch ex As Exception

        End Try
    End Sub


    Public Shared Function sep(s As String) As String
        Dim l As Integer = s.ToUpper.IndexOf(("from").ToUpper)
        If l > 0 Then
            Return s.Substring(0, l)
        End If
        Return ""

    End Function
    Public Shared Function sepSelect(s As String) As String

        sepSelect = s.Substring(s.IndexOf("Select ") + 7)
        Return sepSelect
    End Function
    Sub UnloadUpdate()
        Dim scriptManager__1 As ScriptManager = ScriptManager.GetCurrent(Me.Page)

        scriptManager__1.RegisterPostBackControl(imgExcel)

        scriptManager__1.RegisterPostBackControl(btnMove)
        scriptManager__1.RegisterPostBackControl(btnMoveAll)
        scriptManager__1.RegisterPostBackControl(btnRemove)
        scriptManager__1.RegisterPostBackControl(btnRemoveAll)

    End Sub


    Protected Sub btnMove_Click(sender As Object, e As EventArgs)
        Dim selectedItems As New List(Of Telerik.Web.UI.RadListBoxItem)

        ' Collect selected items first
        For Each item As Telerik.Web.UI.RadListBoxItem In lstTables.Items
            If item.Selected Then
                selectedItems.Add(item)
            End If
        Next

        ' Move selected items to right listbox
        For Each item As Telerik.Web.UI.RadListBoxItem In selectedItems
            lstTables.Items.Remove(item)
            lstSelectedTables.Items.Add(New Telerik.Web.UI.RadListBoxItem(item.Text, item.Value))
        Next
    End Sub

    Protected Sub btnMoveAll_Click(sender As Object, e As EventArgs)
        Dim allItems As New List(Of Telerik.Web.UI.RadListBoxItem)

        ' Collect all items first
        For Each item As Telerik.Web.UI.RadListBoxItem In lstTables.Items
            allItems.Add(item)
        Next

        ' Move all to right listbox
        For Each item As Telerik.Web.UI.RadListBoxItem In allItems
            lstSelectedTables.Items.Add(New Telerik.Web.UI.RadListBoxItem(item.Text, item.Value))
        Next
        lstTables.Items.Clear()
    End Sub

    Protected Sub btnRemove_Click(sender As Object, e As EventArgs)
        Dim selectedItems As New List(Of Telerik.Web.UI.RadListBoxItem)

        ' Collect selected items first
        For Each item As Telerik.Web.UI.RadListBoxItem In lstSelectedTables.Items
            If item.Selected Then
                selectedItems.Add(item)
            End If
        Next

        ' Move selected items back to left listbox
        For Each item As Telerik.Web.UI.RadListBoxItem In selectedItems
            lstSelectedTables.Items.Remove(item)
            lstTables.Items.Add(New Telerik.Web.UI.RadListBoxItem(item.Text, item.Value))
        Next
    End Sub

    Protected Sub btnRemoveAll_Click(sender As Object, e As EventArgs)
        Dim allItems As New List(Of Telerik.Web.UI.RadListBoxItem)

        ' Collect all items first
        For Each item As Telerik.Web.UI.RadListBoxItem In lstSelectedTables.Items
            allItems.Add(item)
        Next

        ' Move all back to left listbox
        For Each item As Telerik.Web.UI.RadListBoxItem In allItems
            lstTables.Items.Add(New Telerik.Web.UI.RadListBoxItem(item.Text, item.Value))
        Next
        lstSelectedTables.Items.Clear()
    End Sub



End Class
