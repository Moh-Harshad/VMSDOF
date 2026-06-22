Imports System.Data
Imports System.Reflection
Imports System.Web.Script.Serialization
Imports CipherSecurity
Imports SmartV.UTILITIES

Partial Class Visits_VisitProcess
    Inherits System.Web.UI.Page

    Public Property AppNo As String
        Set(value As String)
            ViewState("AppNo") = value
        End Set
        Get
            Return ViewState("AppNo")
        End Get
    End Property

    Public Property UNID As String
        Set(value As String)
            ViewState("UNID") = value
        End Set
        Get
            Return ViewState("UNID")
        End Get
    End Property

    Public Property StatusName As String
        Set(value As String)
            ViewState("StatusName") = value
        End Set
        Get
            Return ViewState("StatusName")
        End Get
    End Property

    Public Property AllowFormID As String
        Set(value As String)
            ViewState("AllowFormID") = value
        End Set
        Get
            Return ViewState("AllowFormID")
        End Get
    End Property

    Public Property VisitType As String
        Set(value As String)
            ViewState("VisitType") = value
        End Set
        Get
            Return ViewState("VisitType")
        End Get
    End Property

    Protected Sub Visits_VisitProcess_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Try


                Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)
                CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), "AppNo: " & securl("AppNo") & Environment.NewLine & "UNID:" & securl("UNID") & Environment.NewLine & "StatusName: " & securl("StatusName"), MethodBase.GetCurrentMethod.Name)

                If String.IsNullOrEmpty(securl("AppNo")) Then
                    MessageType("Error", "Error", "Data is missing")
                    Exit Sub

                Else
                    AppNo = securl("AppNo")
                End If

                If String.IsNullOrEmpty(securl("UNID")) Then
                    MessageType("Error", "Error", "Data is missing")
                    Exit Sub

                Else
                    UNID = securl("UNID")
                End If

                If String.IsNullOrEmpty(securl("StatusName")) Then
                    MessageType("Error", "Error", "Data is missing")
                    Exit Sub

                Else
                    StatusName = securl("StatusName")
                End If

                If String.IsNullOrEmpty(securl("AllowFormID")) Then
                    MessageType("Error", "Error", "Data is missing")
                    Exit Sub

                Else
                    AllowFormID = securl("AllowFormID")
                End If

                If String.IsNullOrEmpty(securl("VisitType")) Then
                    MessageType("Error", "Error", "Data is missing")
                    Exit Sub

                Else
                    VisitType = securl("VisitType")
                End If

                Dim obj As New VisitorService.VisitorServiceSoapClient()

                obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
                obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

                Dim MessageReult As VisitorService.MessageResultOfVisitorsDetails = obj.Visit_CheckBlackList(AppNo)

                If MessageReult.ErrorCode = 0 Then
                    FinishStatus()

                ElseIf MessageReult.ErrorCode = 1 Then 'BlackList

                    If SessionVariables.LoginUser.UserType = 2 Then
                        FinishStatus()
                    Else
                        MessageType("Info", "Info", Messages.WatchListExistEn)
                    End If

                End If
            Catch ex As Exception
                CtlCommon.CreateErrorLog(AppDomain.CurrentDomain.RelativeSearchPath.Substring(0, AppDomain.CurrentDomain.RelativeSearchPath.LastIndexOf("\") + 1), ex.Message, MethodBase.GetCurrentMethod.Name)
            End Try

        End If
    End Sub

    Public Sub MessageType(Type As String, Title As String, Message As String)
        If Type = "Info" Then
            divMsgType.Attributes("class") = ""
            divMsgType.Attributes("class") = "icon-box"

        ElseIf Type = "Success" Then
            divMsgType.Attributes("class") = ""
            divMsgType.Attributes("class") = "icon-box icon-box1"

        ElseIf Type = "Error" Then
            divMsgType.Attributes("class") = ""
            divMsgType.Attributes("class") = "icon-box icon-box2"
        End If

        lblTitle.Text = Title
        lblMessage.Text = Message
    End Sub

    Public Sub FinishStatus()
        Dim obj As New VisitService.VisitServiceSoapClient()

        obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
        obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

        Dim MessageResult As VisitService.MessageResultOfLkpVisitStatus = obj.UpdateVisitStatusByEmail(AppNo, UNID, StatusName)

        If MessageResult.ErrorCode = 0 Then
            If StatusName.ToLower = "approve" Then
                MessageType("Success", "Approve", "Your visit request successfully approved")

            ElseIf StatusName.ToLower = "reject" Then
                MessageType("Success", "Reject", "Your visit request successfully rejected")

            End If

        ElseIf MessageResult.ErrorCode = 1 Then
            MessageType("Info", "Info", "Can not complete, Visitors is required")

        ElseIf MessageResult.ErrorCode = 2 Then
            MessageType("Info", "Info", Messages.WatchListExistEn)

        ElseIf MessageResult.ErrorCode = 3 Then
            MessageType("Info", "Info", Messages.AppUnderProcessEn)

        ElseIf MessageResult.ErrorCode = 4 Then
            MessageType("Info", "Info", Messages.AlreadyRejectAppEn)

        ElseIf MessageResult.ErrorCode = 5 Then
            MessageType("Info", "Info", Messages.AlreadyApproveAppEn)

        ElseIf MessageResult.ErrorCode = 6 Then
            MessageType("Info", "Info", "Can not complete, Host is required")

        ElseIf MessageResult.ErrorCode = 7 Then
            MessageType("Info", "Info", "Can not complete, Division is required")

        ElseIf MessageResult.ErrorCode = 8 Then
            MessageType("Info", "Info", "Can not complete, Function is required")

        ElseIf MessageResult.ErrorCode = 9 Then
            MessageType("Info", "Info", "Can not complete, Location is required")

        ElseIf MessageResult.ErrorCode = 10 Then
            MessageType("Info", "Info", "Can not complete, Floor is required")

        ElseIf MessageResult.ErrorCode = 11 Then
            MessageType("Info", "Info", Messages.ExpiredUrlEn)

        ElseIf MessageResult.ErrorCode = 12 Then
            Dim helper As New Helper()
            helper.AccessControlIntegration(1, AppNo, 1, 0, 0)

            If StatusName.ToLower = "approve" Then
                MessageType("Success", "Approve", "Your visit request successfully approved")

            ElseIf StatusName.ToLower = "reject" Then
                MessageType("Success", "Reject", "Your visit request successfully rejected")

            End If

        ElseIf MessageResult.ErrorCode = 13 Then
            Response.Redirect(New SecureUrl("../Default/Login.aspx?AppNo=" & AppNo & "&StatusName=" & StatusName & "&AllowFormID=" & AllowFormID & "&VisitType=" & VisitType).ToString)

        ElseIf MessageResult.ErrorCode = -100 Then
            MessageType("Info", "Info", Messages.MaxVisitorsEn)

        Else
            MessageType("Error", "Error", Messages.AppProcessErrorEn)

        End If
    End Sub
End Class
