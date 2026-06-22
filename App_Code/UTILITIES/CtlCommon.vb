Imports System.Data
Imports System.Collections.Generic
Imports System.Web.UI
Imports System.Web.UI.Control
Imports System.Web.UI.WebControls
Imports System.Reflection
Imports System.Text
Imports System.IO

Imports System.Threading
Imports System.Data.SqlClient
Imports System.Web.Security
Imports System.Globalization
Imports SmartV.UTILITIES
Imports Telerik.Web.UI


Namespace SmartV.UTILITIES
    Public NotInheritable Class CtlCommon

        Public Shared BaseUrl As String = ConfigurationManager.AppSettings("BaseUrl")
        Public Shared EndPoint As String = ConfigurationManager.AppSettings("EndPoint")
        Public Shared EnableApplicationError As String = ConfigurationManager.AppSettings("EnableApplicationError")
        Public Shared Port As String = ConfigurationManager.AppSettings("Port")
        Public Shared VIP_EnableVisitType As Boolean = Convert.ToBoolean(ConfigurationManager.AppSettings("VIP_EnableVisitType"))
        Public Shared VisitorRejectStatus As Integer = 100
        Public Shared VisitorApproveStatus As Integer = 1
        Public Shared VisitorPendingStatus As Integer = 99
        Public Shared ServiceUserName As String = ConfigurationManager.AppSettings("ServiceUserName")
        Public Shared ServicePassword As String = ConfigurationManager.AppSettings("ServicePassword")



        Private Sub New()
        End Sub


        Public Enum Lang
            EN
            AR
        End Enum

        Public Enum OpMode
            ClearContent
            ResetIndex
        End Enum


        Public Shared Sub FillGridView(ByVal gridView As GridView, ByVal dataSet As DataSet, Optional ByVal strKeyNames() As String = Nothing)
            'Public Shared Sub FillGridView(ByVal i_gvID As GridView, ByVal i_dataSource As DataSet, ByVal i_dataMember As String, Optional ByVal i_dataKeyNames() As String = Nothing)
            CtlCommon.ClearCtlContent(New WebControl() {gridView})
            If (dataSet IsNot Nothing) Then
                If dataSet.Tables.Count > 0 AndAlso dataSet.Tables(0).Rows.Count > 0 Then
                    Try
                        With gridView
                            .DataSource = dataSet
                            '.DataMember = i_dataMember
                            If (strKeyNames IsNot Nothing) Then .DataKeyNames = strKeyNames
                            .DataBind()
                            .Visible = True
                        End With
                    Catch ex As Exception
                        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
                    End Try
                End If
            End If
        End Sub

        Public Shared Sub FillDataGrid(ByVal dgrd As DataGrid, ByVal dataSet As DataSet)
            'Public Shared Sub FillGridView(ByVal i_gvID As GridView, ByVal i_dataSource As DataSet, ByVal i_dataMember As String, Optional ByVal i_dataKeyNames() As String = Nothing)
            CtlCommon.ClearCtlContent(New WebControl() {dgrd})
            If (dataSet IsNot Nothing) Then
                If dataSet.Tables.Count > 0 AndAlso dataSet.Tables(0).Rows.Count > 0 Then
                    Try
                        With dgrd
                            .DataSource = dataSet
                            '.DataMember = i_dataMember
                            .DataBind()
                            .Visible = True
                        End With
                    Catch ex As Exception
                        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
                    End Try
                End If
            End If
        End Sub

        Public Shared Sub FillGridView(ByVal gridView As GridView, ByVal dataTable As DataTable, Optional ByVal strKeyNames() As String = Nothing)
            'Public Shared Sub FillGridView(ByVal i_gvID As GridView, ByVal i_dataSource As DataTable, ByVal i_dataMember As String, Optional ByVal i_dataKeyNames() As String = Nothing)
            CtlCommon.ClearCtlContent(New WebControl() {gridView})
            If (dataTable IsNot Nothing) Then
                If dataTable.Rows.Count > 0 Then
                    Try
                        With gridView
                            .DataSource = dataTable
                            '.DataMember = i_dataMember
                            If (strKeyNames IsNot Nothing) Then .DataKeyNames = strKeyNames
                            .DataBind()
                            .Visible = True
                        End With
                    Catch ex As Exception
                        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
                    End Try
                End If
            End If
        End Sub

        Public Shared Sub FillDropDownListAll(ByVal dropDownList As DropDownList, ByVal dataSource As DataTable, Optional ByVal Lang As Lang = Lang.EN)
            If (dropDownList IsNot Nothing) AndAlso (dataSource IsNot Nothing) Then
                Dim lstItm As New ListItem
                With dropDownList
                    .DataSource = dataSource
                    .DataTextField = dataSource.Columns(1).ColumnName
                    .DataValueField = dataSource.Columns(0).ColumnName
                    .DataBind()
                End With
                ' CtlCommon.ClearCtlContent(New WebControl() {dropDownList})
                With lstItm
                    .Value = -1
                    If Lang = Lang.EN Then
                        .Text = "--Select All--"
                    Else
                        .Text = "--اختر الكل --"
                    End If
                End With
                dropDownList.Items.Add(lstItm)
                dropDownList.Items.FindByValue(-1).Selected = True
            End If
        End Sub

        Public Shared Sub FillDropDownList(ByVal dropDownList As DropDownList, ByVal dataSet As DataSet, Optional ByVal Lang As Lang = Lang.EN)
            If (dropDownList IsNot Nothing) AndAlso (dataSet IsNot Nothing) Then
                Dim lstItm As New ListItem



                With dropDownList
                    .DataSource = dataSet
                    .DataTextField = dataSet.Tables(0).Columns(1).ColumnName
                    .DataValueField = dataSet.Tables(0).Columns(0).ColumnName
                    .DataBind()
                End With


                ' CtlCommon.ClearCtlContent(New WebControl() {dropDownList})
                With lstItm
                    .Value = -1
                    If Lang = Lang.EN Then
                        .Text = "--Please Select--"
                    Else
                        .Text = "--اختر--"
                    End If
                End With
                dropDownList.Items.Add(lstItm)
                dropDownList.Items.FindByValue(-1).Selected = True












                'CtlCommon.ClearCtlContent(New WebControl() {dropDownList})
                'With lstItm
                '    .Value = -1
                '    If Lang = Lang.EN Then
                '        .Text = "--Please Select--"
                '    Else
                '        .Text = "--اختر--"
                '    End If
                'End With
                'dropDownList.Items.Add(lstItm)
                'lstItm = Nothing
                'If dataSet.Tables.Count > 0 AndAlso dataSet.Tables(0).Rows.Count > 0 Then
                '    For i As Integer = 0 To dataSet.Tables(0).Rows.Count - 1
                '        Dim newLstItm As New ListItem
                '        With newLstItm
                '            .Value = dataSet.Tables(0).Rows(i).Item(0).ToString
                '            .Text = dataSet.Tables(0).Rows(i).Item(1).ToString
                '        End With
                '        dropDownList.Items.Add(newLstItm)
                '        newLstItm = Nothing
                '    Next
                'End If
            End If
        End Sub

        Public Shared Sub FillAjaxDropDownList(ByVal dropDownList As AjaxControlToolkit.ComboBox,
                                                ByVal datatable As DataTable, Optional ByVal Lang As Lang = Lang.EN)
            If (dropDownList IsNot Nothing) AndAlso (datatable IsNot Nothing) Then
                Dim dr As DataRow
                dr = datatable.NewRow()
                dr(0) = -1
                If Lang = Lang.EN Then
                    dr(1) = "--Please Select--"
                Else
                    dr(1) = "--اختر--"
                End If
                datatable.Rows.InsertAt(dr, 0)
                With dropDownList
                    .DataSource = datatable
                    .DataValueField = datatable.Columns(0).ColumnName
                    .DataTextField = datatable.Columns(1).ColumnName
                    .DataBind()
                End With
            End If
            dropDownList.Items.FindByValue(-1).Selected = True
        End Sub
        Public Shared Sub FillTelerikDropDownList(ByVal dropDownList As Telerik.Web.UI.RadComboBox,
                                                  ByVal datatable As DataTable, Optional ByVal Lang As Lang = Lang.EN)
            If (dropDownList IsNot Nothing) AndAlso (datatable IsNot Nothing) Then
                Dim dr As DataRow
                dr = datatable.NewRow()
                dr(0) = -1
                If Lang = Lang.EN Then
                    dr(1) = "--Please Select--"
                Else
                    dr(1) = "--اختر--"
                End If
                datatable.Rows.InsertAt(dr, 0)
                With dropDownList
                    .DataSource = datatable
                    .DataValueField = datatable.Columns(0).ColumnName
                    .DataTextField = datatable.Columns(1).ColumnName
                    .DataBind()
                End With
            End If
            dropDownList.Items.FindItemByValue(-1).Selected = True
        End Sub

        Public Shared Sub FillTelerikDropDownListWithAll(ByVal dropDownList As Telerik.Web.UI.RadComboBox, ByVal datatable As DataTable, Optional ByVal Lang As Lang = Lang.EN)
            If (dropDownList IsNot Nothing) AndAlso (datatable IsNot Nothing) Then
                ' CtlCommon.ClearCtlContent(New WebControl() {dropDownList})

                Dim lstItm As New RadComboBoxItem


                With dropDownList
                    .DataSource = datatable
                    .DataValueField = datatable.Columns(0).ColumnName
                    .DataTextField = datatable.Columns(1).ColumnName
                    .ClearSelection()
                    .DataBind()
                End With




                '    CtlCommon.ClearCtlContent(New WebControl() {RadComboBox})
                With lstItm
                    .Value = -1
                    If Lang = Lang.EN Then
                        .Text = "--Select All--"
                    Else
                        .Text = "--إختر الكل--"
                    End If
                End With
                dropDownList.Items.Add(lstItm)

                dropDownList.Items.FindItemByValue(-1).Selected = True









                'Dim dr As DataRow
                'dr = datatable.NewRow()
                'dr(0) = -1
                'If Lang = Lang.EN Then
                '    dr(1) = "--Please Select--"
                'Else
                '    dr(1) = "--اختر--"
                'End If
                'datatable.Rows.InsertAt(dr, 0)
                'With dropDownList
                '    .DataSource = datatable
                '    .DataValueField = datatable.Columns(0).ColumnName
                '    .DataTextField = datatable.Columns(1).ColumnName
                '    .DataBind()
                'End With
            End If
        End Sub


        ''' <summary>
        ''' Utility to fill DropDownList using DataTable
        ''' </summary>
        ''' <param name="lang">Language (English, Or Arabic)</param>
        ''' <remarks></remarks>
        ''' 

        Public Shared Sub FillDropDownList_withoutSelect(ByVal dropDownList As DropDownList, ByVal dataSource As DataTable, Optional ByVal Lang As Lang = Lang.EN)
            If (dropDownList IsNot Nothing) AndAlso (dataSource IsNot Nothing) Then
                Dim lstItm As New ListItem




                With dropDownList
                    .DataSource = dataSource
                    .DataTextField = dataSource.Columns(1).ColumnName
                    .DataValueField = dataSource.Columns(0).ColumnName
                    .DataBind()
                End With




                ' CtlCommon.ClearCtlContent(New WebControl() {dropDownList})
                'With lstItm
                '    .Value = -1
                '    If Lang = Lang.EN Then
                '        .Text = "--Please Select--"
                '    Else
                '        .Text = "--اختر--"
                '    End If
                'End With
                'dropDownList.Items.Add(lstItm)
                'dropDownList.Items.FindByValue(-1).Selected = True



            End If
        End Sub



        Public Shared Sub FillDropDownList(ByVal dropDownList As DropDownList, ByVal dataSource As DataTable, Optional ByVal Lang As Lang = Lang.EN)
            If (dropDownList IsNot Nothing) AndAlso (dataSource IsNot Nothing) Then
                Dim lstItm As New ListItem

                With dropDownList
                    .DataSource = dataSource
                    .DataTextField = dataSource.Columns(1).ColumnName
                    .DataValueField = dataSource.Columns(0).ColumnName
                    .DataBind()
                End With




                ' CtlCommon.ClearCtlContent(New WebControl() {dropDownList})
                With lstItm
                    .Value = -1
                    If Lang = Lang.EN Then
                        .Text = "--Please Select--"
                    Else
                        .Text = "--اختر--"
                    End If
                End With
                dropDownList.Items.Add(lstItm)
                dropDownList.Items.FindByValue(-1).Selected = True



            End If
        End Sub

        ''' <summary>
        ''' Utility to fill CheckBoxList using DataTable
        ''' </summary>
        Public Shared Sub FillCheckBox(ByVal checkboxlist As CheckBoxList, ByVal dataSource As DataTable)
            If (checkboxlist IsNot Nothing) AndAlso (dataSource IsNot Nothing) Then










                CtlCommon.ClearCtlContent(New WebControl() {checkboxlist})
                If dataSource.Rows.Count > 0 Then
                    For i As Integer = 0 To dataSource.Rows.Count - 1
                        checkboxlist.Items.Add(New ListItem(dataSource.Rows(i).Item(1).ToString, dataSource.Rows(i).Item(0).ToString))
                    Next
                    checkboxlist.SelectedIndex = -1
                End If
            End If
        End Sub

        ''' <summary>
        ''' Utility to fill RadioButtonList using DataTable
        ''' </summary>
        Public Shared Sub FillRadioButtonList(ByVal radioButtonList As RadioButtonList, ByVal dataSource As DataTable)
            If (radioButtonList IsNot Nothing) AndAlso (dataSource IsNot Nothing) Then
                CtlCommon.ClearCtlContent(New WebControl() {radioButtonList}, OpMode.ClearContent)
                If dataSource.Rows.Count > 0 Then
                    For i As Integer = 0 To dataSource.Rows.Count - 1
                        radioButtonList.Items.Add(New ListItem(dataSource.Rows(i).Item(1).ToString, dataSource.Rows(i).Item(0).ToString))
                    Next
                    radioButtonList.SelectedIndex = 1
                End If
            End If
        End Sub

        Public Shared Sub FillRadioButtonList1(ByVal radioButtonList As RadioButtonList, ByVal dataSource As DataTable)
            If (radioButtonList IsNot Nothing) AndAlso (dataSource IsNot Nothing) Then
                CtlCommon.ClearCtlContent(New WebControl() {radioButtonList})
                If dataSource.Rows.Count > 0 Then
                    For i As Integer = 0 To dataSource.Rows.Count - 1
                        radioButtonList.Items.Add(New ListItem(dataSource.Rows(i).Item(1).ToString, dataSource.Rows(i).Item(0).ToString))
                    Next
                    radioButtonList.SelectedIndex = -1
                End If
            End If
        End Sub



        ''' <summary>
        ''' Utility for Clearing Control Contents
        ''' </summary>
        ''' <param name="strDate"></param>
        ''' <returns></returns>
        ''' <remarks>OpMode.clearContent applies to DropDownList, GridView, and DataList</remarks>
        Public Shared Function strChangeDateFormat(ByVal strDate As String) As String
            Dim strArr(2) As String
            strArr = strDate.Split("/")
            Return strArr(1) & "/" & strArr(0) & "/" & strArr(2) & " 12:00:00 AM"
        End Function
        'Public Shared Function CheckValidDateRange(ByVal strFromDate As String, ByVal strToDate As String) As Boolean
        '    If (Date.Compare(strChangeDateFormat(strFromDate), strChangeDateFormat(strToDate))) <= 0 Then
        '        Return True
        '    End If
        '    Return False
        'End Function
        Public Shared Function Reformat_dateNew(ByVal Displaydate As String) As String

            Dim arr(2) As String
            Dim dd, mm, yyyy As String
            arr = Displaydate.Split("/")

            dd = Format(Val(arr(0)), "00")
            mm = Format(Val(arr(1)), "00")
            yyyy = Format(Val(arr(2)), "0000")
            Reformat_dateNew = yyyy + "/" + mm + "/" + dd
        End Function
        Public Shared Function Reformat_date(ByVal Displaydate As String) As String


            'Dim arr(2) As String
            'Dim dd, mm, yyyy As String
            'arr = Displaydate.Split("/")

            'dd = Format(Val(arr(0)), "00")
            'mm = Format(Val(arr(1)), "00")
            'yyyy = Format(Val(arr(2)), "0000")

            'Reformat_date = mm & "/" & dd & "/" & yyyy
            'Reformat_date = Displaydate
            Dim arr(2) As String
            Dim dd, mm, yyyy As String
            arr = Displaydate.Split("/")

            dd = Format(Val(arr(0)), "00")
            mm = Format(Val(arr(1)), "00")
            yyyy = Format(Val(arr(2)), "0000")

            If SessionVariables.CultureInfo.Value = "en-US" Then
                Reformat_date = mm & "/" & dd & "/" & yyyy
            Else
                Reformat_date = yyyy + "/" + mm + "/" + dd
            End If

        End Function



        Public Shared Sub ClearCtlContent(ByVal webControl() As WebControl, Optional ByVal OpMode As OpMode = OpMode.ClearContent)
            Try
                For Each ctl As WebControl In webControl
                    If TypeOf ctl Is TextBox Then
                        DirectCast(ctl, TextBox).Text = String.Empty
                    ElseIf TypeOf ctl Is Label Then
                        DirectCast(ctl, Label).Text = String.Empty
                    ElseIf TypeOf ctl Is RadNumericTextBox Then
                        DirectCast(ctl, RadNumericTextBox).Text = String.Empty
                    ElseIf TypeOf ctl Is CheckBox Then
                        DirectCast(ctl, CheckBox).Checked = False
                    ElseIf TypeOf ctl Is CheckBoxList Then
                        With DirectCast(ctl, CheckBoxList)
                            If OpMode = CtlCommon.OpMode.ClearContent Then
                                .DataSource = Nothing
                                .DataBind()
                                If .Items.Count > 0 Then
                                    .Items.Clear()
                                End If
                            Else
                                For Each chkbx As ListItem In DirectCast(ctl, CheckBoxList).Items
                                    chkbx.Selected = False
                                Next
                            End If
                        End With
                    ElseIf TypeOf ctl Is RadioButtonList Then
                        DirectCast(ctl, RadioButtonList).SelectedIndex = 0
                    ElseIf TypeOf ctl Is DropDownList Then
                        With DirectCast(ctl, DropDownList)
                            If OpMode = OpMode.ClearContent Then
                                .DataSource = Nothing
                                .DataBind()
                                If .Items.Count > 0 Then
                                    .Items.Clear()
                                End If
                            Else
                                If (.Items.Count > 1) Then
                                    .SelectedValue = -1
                                End If
                            End If
                        End With
                    ElseIf TypeOf ctl Is RadComboBox Then
                        With DirectCast(ctl, RadComboBox)
                            If OpMode = OpMode.ClearContent Then
                                .DataSource = Nothing
                                .DataBind()
                                If .Items.Count >= 0 Then
                                    .Items.Clear()
                                Else
                                    .SelectedValue = -1
                                End If

                            Else
                                If (.Items.Count > 1) Then
                                    .SelectedValue = -1

                                End If
                            End If
                        End With
                    ElseIf TypeOf ctl Is GridView Then
                        With DirectCast(ctl, GridView)
                            If OpMode = OpMode.ClearContent Then
                                .DataSource = Nothing
                                .DataBind()
                            Else
                                .SelectedIndex = 0
                            End If
                        End With
                    ElseIf TypeOf ctl Is DataList Then
                        With DirectCast(ctl, DataList)
                            If OpMode = OpMode.ClearContent Then
                                .DataSource = Nothing
                                .DataBind()
                            End If
                        End With
                    ElseIf TypeOf ctl Is ListBox Then
                        With CType(ctl, ListBox)
                            If OpMode = OpMode.ResetIndex Then
                                .SelectedIndex = 0
                            Else
                                If (.Items.Count > 0) Then
                                    .Items.Clear()
                                End If
                                .DataSource = Nothing
                                .DataBind()
                            End If
                        End With
                    End If
                Next
            Catch ex As Exception
                CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            Finally
                webControl = Nothing
            End Try
        End Sub
        Public Shared Sub EnableCtlContent(ByVal webControl() As WebControl, ByVal Status As Boolean)
            Try
                For Each ctl As WebControl In webControl
                    If TypeOf ctl Is TextBox Then
                        DirectCast(ctl, TextBox).Enabled = Status
                    ElseIf TypeOf ctl Is Label Then
                        DirectCast(ctl, Label).Enabled = Status
                    ElseIf TypeOf ctl Is Button Then
                        DirectCast(ctl, Button).Enabled = Status
                    ElseIf TypeOf ctl Is CheckBox Then
                        DirectCast(ctl, CheckBox).Enabled = Status
                    ElseIf TypeOf ctl Is CheckBoxList Then
                        With DirectCast(ctl, CheckBoxList)
                            For Each chkbx As ListItem In DirectCast(ctl, CheckBoxList).Items
                                chkbx.Enabled = Status
                            Next
                        End With
                    ElseIf TypeOf ctl Is RadioButtonList Then
                        DirectCast(ctl, RadioButtonList).Enabled = Status
                    ElseIf TypeOf ctl Is DropDownList Then
                        With DirectCast(ctl, DropDownList)
                            .Enabled = Status
                        End With
                    ElseIf TypeOf ctl Is RadComboBox Then
                        With DirectCast(ctl, RadComboBox)
                            .Enabled = Status
                        End With
                    ElseIf TypeOf ctl Is RadDatePicker Then
                        With DirectCast(ctl, RadDatePicker)
                            .Enabled = Status
                        End With
                    ElseIf TypeOf ctl Is RadNumericTextBox Then
                        With DirectCast(ctl, RadNumericTextBox)
                            .Enabled = Status
                        End With
                    ElseIf TypeOf ctl Is RadTextBox Then
                        With DirectCast(ctl, RadTextBox)
                            .Enabled = Status
                        End With
                        'ElseIf TypeOf ctl Is GridView Then
                        '    With DirectCast(ctl, GridView)
                        '        If OpMode = OpMode.ClearContent Then
                        '            .DataSource = Nothing
                        '            .DataBind()
                        '        Else
                        '            .SelectedIndex = 0
                        '        End If
                        '    End With
                        'ElseIf TypeOf ctl Is DataList Then
                        '    With DirectCast(ctl, DataList)
                        '        If OpMode = OpMode.ClearContent Then
                        '            .DataSource = Nothing
                        '            .DataBind()
                        '        End If
                        '    End With
                    ElseIf TypeOf ctl Is ListBox Then
                        With CType(ctl, ListBox)

                            If (.Items.Count > 0) Then
                                .Enabled = Status
                            End If


                        End With
                    End If
                Next
            Catch ex As Exception
                CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            Finally
                webControl = Nothing
            End Try
        End Sub
        Public Shared Sub VisibleCtlContent(ByVal webControl() As WebControl, ByVal Status As Boolean)
            Try
                For Each ctl As WebControl In webControl
                    If TypeOf ctl Is TextBox Then
                        DirectCast(ctl, TextBox).Visible = Status
                    ElseIf TypeOf ctl Is Label Then
                        DirectCast(ctl, Label).Visible = Status
                    ElseIf TypeOf ctl Is LinkButton Then
                        DirectCast(ctl, LinkButton).Visible = Status
                    ElseIf TypeOf ctl Is Button Then
                        DirectCast(ctl, Button).Visible = Status
                    ElseIf TypeOf ctl Is CheckBox Then
                        DirectCast(ctl, CheckBox).Visible = Status
                    ElseIf TypeOf ctl Is CheckBoxList Then
                        With DirectCast(ctl, CheckBoxList)
                            For Each chkbx As ListItem In DirectCast(ctl, CheckBoxList).Items

                            Next
                        End With
                    ElseIf TypeOf ctl Is RadioButtonList Then
                        DirectCast(ctl, RadioButtonList).Visible = Status
                    ElseIf TypeOf ctl Is DropDownList Then
                        With DirectCast(ctl, DropDownList)
                            .Visible = Status
                        End With
                    ElseIf TypeOf ctl Is RadComboBox Then
                        With DirectCast(ctl, RadComboBox)
                            .Visible = Status
                        End With
                    ElseIf TypeOf ctl Is RadDatePicker Then
                        With DirectCast(ctl, RadDatePicker)
                            .Visible = Status
                        End With
                    ElseIf TypeOf ctl Is RadNumericTextBox Then
                        With DirectCast(ctl, RadNumericTextBox)
                            .Visible = Status
                        End With
                    ElseIf TypeOf ctl Is RadTextBox Then
                        With DirectCast(ctl, RadTextBox)
                            .Enabled = Status
                        End With
                        'ElseIf TypeOf ctl Is GridView Then
                        '    With DirectCast(ctl, GridView)
                        '        If OpMode = OpMode.ClearContent Then
                        '            .DataSource = Nothing
                        '            .DataBind()
                        '        Else
                        '            .SelectedIndex = 0
                        '        End If
                        '    End With
                        'ElseIf TypeOf ctl Is DataList Then
                        '    With DirectCast(ctl, DataList)
                        '        If OpMode = OpMode.ClearContent Then
                        '            .DataSource = Nothing
                        '            .DataBind()
                        '        End If
                        '    End With 
                    ElseIf TypeOf ctl Is RequiredFieldValidator Then
                        With DirectCast(ctl, RequiredFieldValidator)
                            .Visible = Status
                        End With
                    ElseIf TypeOf ctl Is ListBox Then
                        With CType(ctl, ListBox)

                            If (.Items.Count > 0) Then
                                .Visible = Status
                            End If


                        End With
                    End If
                Next
            Catch ex As Exception
                CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            Finally
                webControl = Nothing
            End Try
        End Sub

        Public Shared Sub SetCtlFocus(ByVal page As Page, ByVal webControl As WebControl)
            If (page IsNot Nothing) AndAlso (webControl IsNot Nothing) Then
                Dim strBuild As New StringBuilder
                With strBuild
                    .Append(Environment.NewLine)
                    .Append("<!--")
                    .Append(Environment.NewLine)
                    .Append("function SetFocus(){document.getElementById('")
                    .Append(webControl.ClientID)
                    .Append("').focus();}")
                    .Append("window.onload = SetFocus;")
                    .Append(Environment.NewLine)
                    .Append("// -->")
                    .Append(Environment.NewLine)
                End With
                ScriptManager.RegisterStartupScript(page, page.GetType, Guid.NewGuid.ToString, strBuild.ToString, True)
                strBuild = Nothing
            End If
        End Sub

        Public Shared Sub ShowMessage(ByVal page As Page, ByVal strMsg As String)
            If (page IsNot Nothing) AndAlso (strMsg IsNot Nothing) Then
                Dim strBuild As New StringBuilder
                With strBuild
                    .Append(Environment.NewLine)
                    .Append("<!--")
                    .Append(Environment.NewLine)
                    .Append("alert('")
                    .Append(strMsg.Replace("""", "\""").Replace("'", "\'"))
                    .Append("');")
                    .Append(Environment.NewLine)
                    .Append("// -->")
                    .Append(Environment.NewLine)
                End With
                ScriptManager.RegisterStartupScript(page, page.GetType, Guid.NewGuid.ToString, strBuild.ToString, True)
                strBuild = Nothing
            End If
        End Sub

        Public Shared Function getLogPath() As String
            Return AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1)
        End Function

        Public Shared Sub CreateErrorLog(ByVal strPath As String, ByVal strErrMsg As String, Optional ByVal strMethodName As String = "")
            If (strPath IsNot Nothing) AndAlso (strPath.Trim.Length > 0) Then
                If Not (strPath.EndsWith("\)")) Then strPath = String.Concat(strPath, "\")
                Dim strBuilder As New StringBuilder
                With strBuilder
                    .Append("[")
                    .Append(String.Format("{0:dd/MM/yyyy}", DateTime.Now.ToShortDateString))
                    .Append(" - ")
                    .Append(String.Format("{0:HH:mm:ss}", DateTime.Now))
                    .Append("] ")
                    .Append(Chr(9))
                    .Append(" --- ")
                    .Append(Chr(9))
                    .Append(strErrMsg)
                    If strMethodName.Trim.Length > 0 Then
                        .Append(Chr(9))
                        .Append(" --- ")
                        .Append(Chr(9))
                        .Append("In Method: ")
                        .Append(strMethodName)
                    End If
                    .Append(Environment.NewLine)
                    Try
                        My.Computer.FileSystem.WriteAllText(strPath & DateTime.Now.ToString("yyyyMMdd") & ".log", .ToString, True)
                    Catch ex As Exception
                    End Try
                    strBuilder = Nothing
                End With
            End If
        End Sub



        Public Shared Sub addPopupPanel(ByVal myPage As Page, ByVal parentCtrl As Control, ByVal myPanel As Panel, ByVal modalpopup As AjaxControlToolkit.ModalPopupExtender)
            'myPanel.ID += myPanel.ClientID
            'cancelButton.ID += cancelButton.ClientID
            modalpopup.PopupControlID = myPanel.ID
            parentCtrl.Controls.Add(myPanel)
        End Sub

        Public Shared Function strFormatDate(ByVal sourceDate As String) As String
            Dim strDate As String
            Dim day As String = sourceDate.Substring(0, 2)
            Dim month As String = sourceDate.Substring(3, 2)
            Dim year As String = sourceDate.Substring(6, 4)
            strDate = year & "/" & month & "/" & day
            Return strDate
        End Function
        Public Shared Sub FillMonthDropDown(ByVal dropDownList As DropDownList, Optional ByVal Lang As Lang = Lang.EN)
            If (dropDownList IsNot Nothing) Then
                Dim lstItm As New ListItem
                CtlCommon.ClearCtlContent(New WebControl() {dropDownList})
                lstItm = Nothing
                For i As Integer = 1 To 12
                    Dim newLstItm As New ListItem
                    With newLstItm
                        .Value = i
                        .Text = MonthName(i, False)
                    End With
                    dropDownList.Items.Add(newLstItm)
                    newLstItm = Nothing
                Next
            End If
        End Sub
        Public Shared Sub FillYearDropDown(ByVal dropDownList As DropDownList, Optional ByVal MinYear As Integer = 1990, Optional ByVal MaxYear As Integer = 2050, Optional ByVal Lang As Lang = Lang.EN)
            If (dropDownList IsNot Nothing) Then
                Dim lstItm As New ListItem
                CtlCommon.ClearCtlContent(New WebControl() {dropDownList})
                lstItm = Nothing
                For i As Integer = MinYear To MaxYear
                    Dim newLstItm As New ListItem
                    With newLstItm
                        .Value = i
                        .Text = i
                    End With
                    dropDownList.Items.Add(newLstItm)
                    newLstItm = Nothing
                Next
            End If
        End Sub

        Public Shared Sub InitializeCulture(ByVal strCulture As String)
            If strCulture <> "" Then
                Thread.CurrentThread.CurrentUICulture = New CultureInfo(strCulture)
                Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(strCulture)

            End If
        End Sub

        Public Shared Sub FillListBox(ByVal lstBox As ListBox, ByVal dataSource As DataTable)
            If (lstBox IsNot Nothing) AndAlso (dataSource IsNot Nothing) Then
                If lstBox.Items.Count > 0 Then
                    lstBox.Items.Clear()
                End If
                If dataSource.Rows.Count > 0 Then
                    For i As Integer = 0 To dataSource.Rows.Count - 1
                        lstBox.Items.Add(New ListItem(dataSource.Rows(i).Item(0).ToString, dataSource.Rows(i).Item(1).ToString))
                    Next
                    lstBox.SelectedIndex = -1
                End If
            End If
        End Sub

        Public Shared Sub RemoveFromListBox(ByVal lstBox As ListBox, ByVal dataSource As DataTable)
            If (lstBox IsNot Nothing) AndAlso (dataSource IsNot Nothing) Then
                'If lstBox.Items.Count > 0 Then
                '    lstBox.Items.Clear()
                'End If
                If dataSource.Rows.Count > 0 Then
                    For i As Integer = 0 To dataSource.Rows.Count - 1
                        lstBox.Items.Remove(New ListItem(dataSource.Rows(i).Item(0).ToString, dataSource.Rows(i).Item(1).ToString))
                    Next
                    lstBox.SelectedIndex = -1
                End If
            End If
        End Sub
        Public Shared Function NumericDate(ByVal _Date As String) As Integer
            Dim Num_Date As Integer = 0
            Num_Date = Convert.ToInt32(String.Concat(_Date.Substring(6, 4), _Date.Substring(3, 2), _Date.Substring(0, 2)))
            Return Num_Date
        End Function

        Public Shared Sub SetCulture(ByRef CurrentThrd As Thread)
            CurrentThrd.CurrentCulture = New CultureInfo(SessionVariables.CultureInfo.Value)
            CurrentThrd.CurrentUICulture = New CultureInfo(SessionVariables.CultureInfo.Value)
        End Sub
        Public Shared Function getCulture() As String
            Return SessionVariables.CultureInfo.Value.Substring(0, 2).ToUpper()
        End Function


        Public Shared Sub FillRadGridView(ByVal RadGrid As RadGrid, ByVal dataSet As DataSet, Optional ByVal strKeyNames() As String = Nothing)
            'Public Shared Sub FillGridView(ByVal i_gvID As GridView, ByVal i_dataSource As DataSet, ByVal i_dataMember As String, Optional ByVal i_dataKeyNames() As String = Nothing)
            CtlCommon.ClearCtlContent(New WebControl() {RadGrid})
            If (dataSet IsNot Nothing) Then
                If dataSet.Tables.Count > 0 AndAlso dataSet.Tables(0).Rows.Count > 0 Then
                    Try
                        With RadGrid
                            .DataSource = dataSet
                            '.DataMember = i_dataMember
                            'If (strKeyNames IsNot Nothing) Then .= strKeyNames
                            .DataBind()
                            .Visible = True
                        End With
                    Catch ex As Exception
                        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
                    End Try
                End If
            End If
        End Sub


        Public Shared Sub FillRadGridView(ByVal RadGrid As RadGrid, ByVal dataTable As DataTable, Optional ByVal strKeyNames() As String = Nothing)
            'Public Shared Sub FillGridView(ByVal i_gvID As GridView, ByVal i_dataSource As DataTable, ByVal i_dataMember As String, Optional ByVal i_dataKeyNames() As String = Nothing)
            CtlCommon.ClearCtlContent(New WebControl() {RadGrid})
            If (dataTable IsNot Nothing) Then
                If dataTable.Rows.Count > 0 Then
                    Try
                        With RadGrid
                            .DataSource = dataTable
                            '.DataMember = i_dataMember
                            'If (strKeyNames IsNot Nothing) Then .DataKeyNames = strKeyNames
                            .DataBind()
                            .Visible = True
                        End With
                    Catch ex As Exception
                        CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
                    End Try
                End If
            End If
        End Sub

        '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        Public Shared Sub FillComboBox(ByVal RadComboBox As RadComboBox, ByVal dataSource As DataTable, Optional ByVal Lang As Lang = Lang.EN)
            If (RadComboBox IsNot Nothing) AndAlso (dataSource IsNot Nothing) Then
                Dim lstItm As New RadComboBoxItem

                RadComboBox.ClearSelection()

                With RadComboBox
                    .DataSource = dataSource
                    .DataValueField = dataSource.Columns(0).ColumnName
                    .DataTextField = dataSource.Columns(1).ColumnName
                    .DataBind()
                End With




                '    CtlCommon.ClearCtlContent(New WebControl() {RadComboBox})
                With lstItm
                    .Value = -1
                    If Lang = Lang.EN Then
                        .Text = "--Please Select--"
                    Else
                        .Text = "--اختر--"
                    End If
                End With
                RadComboBox.Items.Add(lstItm)

                RadComboBox.Items.FindItemByValue(-1).Selected = True


            End If
        End Sub




    End Class

End Namespace
