Imports System.Data
Imports SmartV.UTILITIES
Imports System.Reflection
Imports CipherSecurity

Partial Class Admin_AddFloor
    Inherits BilingualPage



    Public Property MainId() As Integer
        Get
            Return ViewState("MainId")
        End Get
        Set(ByVal value As Integer)
            ViewState("MainId") = value
        End Set
    End Property

    Public Property Lang As Integer
        Set(value As Integer)
            ViewState("Lang") = value
        End Set
        Get
            Return ViewState("Lang")
        End Get
    End Property
    Public Sub LoadBuildings()
        Try
            ddlBuildings.Items.Clear()
            ddlBuildings.Items.Insert(0, New ListItem(GetGlobalResourceObject("Strings", "ddlPleaseSelect"), "-1"))

            Dim obj As New SysUsersService.SysUsersServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As SysUsersService.MessageResultOfSYSUsers = obj.Buildings_GetAll()
            ddlBuildings.DataTextField = IIf(Lang = 0, "DescEn", "DescAr")
            ddlBuildings.DataValueField = "BuildingID"
            ddlBuildings.DataSource = MessageResult.Data
            ddlBuildings.DataBind()
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub
    Private Sub LoadDataDetails()
        Try

            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpFloors = obj.GetFloorByID(MainId)
            Dim dt As DataTable = MessageResult.Data
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then


                txtNameEn.Text = dt.Rows(0)("DescEn").ToString
                txtNameAr.Text = dt.Rows(0)("DescAr").ToString
                ddlBuildings.SelectedValue = dt.Rows(0)("BuildingID").ToString


                If dt.Rows(0)("Status").ToString = "1" Then
                    chkActive.Checked = True
                Else
                    chkActive.Checked = False
                End If

                txtSeqNo.Text = dt.Rows(0)("Seq")


            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try
    End Sub


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim formID As String = "8"

            If Not SmartV.Security.SYSForms.IsAccessible(formID) Then
                Response.Redirect("~/default/Logout.aspx")
            End If

            If SessionVariables.CultureInfo.Value = "en-US" Then
                PageHeader1.HeaderText = "Define Floor-Add/View"
                Lang = 0
            Else
                Lang = 1
                PageHeader1.HeaderText = "تعريف الطوابق-إضافة/تعديل"
            End If
            LoadBuildings()
            Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
            If securl("FloorID") <> "" Then
                MainId = securl("FloorID")
                LoadDataDetails()
                If securl("Mode").ToString <> "" Then
                    Dim Type As String = securl("Mode").ToString
                    If Type = "V" Then
                        txtNameEn.Enabled = False
                        txtNameAr.Enabled = False
                        ddlBuildings.Enabled = False
                        chkActive.Enabled = False
                        imgSave.Visible = False
                        imgClear.Visible = False
                        txtSeqNo.Enabled = False
                    ElseIf Type = "U" Then
                        imgClear.Visible = False
                    End If
                End If
            End If
        End If
    End Sub



    Protected Sub imgSave_Click(sender As Object, e As System.EventArgs) Handles imgSave.Click
        Try
            Dim objFloorBll As New LookupService.LkpFloors
            With objFloorBll
                .FloorID = MainId
                .DescEn = txtNameEn.Text
                .DescAr = txtNameAr.Text
                .BuildingID = ddlBuildings.SelectedValue
                .IsRestricted = 0

                If chkActive.Checked = True Then
                    .Status = 1
                Else
                    .Status = 0
                End If

                .SeqNo = txtSeqNo.Text
            End With

            Dim obj As New LookupService.LookupServiceSoapClient()

            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageResult As LookupService.MessageResultOfLkpFloors = obj.FloorSave(objFloorBll)
            If MessageResult.ErrorCode = 0 Then
                If MainId = 0 Then
                    Clear()
                End If
                Messages.ShowMessage(IIf(Lang = 0, Messages.SavingSuccessEn, Messages.SavingSuccessAr), Messages.success, Me)

            ElseIf MessageResult.ErrorCode = -2 Then
                Messages.ShowMessage(GetLocalResourceObject("MsgErrExists"), Messages.info, Me)
            Else
                Messages.ShowMessage(IIf(Lang = 0, Messages.SavingErrorEn, Messages.SavingErrorAr), Messages.err, Me)
            End If
        Catch ex As Exception
            CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
        End Try

    End Sub

    Protected Sub imgClear_Click(sender As Object, e As System.EventArgs) Handles imgClear.Click
        Clear()
    End Sub
    Public Sub Clear()
        MainId = 0

        txtNameEn.Text = ""
        ddlBuildings.SelectedValue = -1
        chkActive.Checked = True
        txtSeqNo.Text = ""
        txtNameAr.Text = ""
    End Sub
End Class
