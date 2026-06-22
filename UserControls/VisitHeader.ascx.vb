Imports CipherSecurity
Imports SmartV.UTILITIES

Partial Class UserControls_VisitHeader
    Inherits System.Web.UI.UserControl
    Public Property Lang() As Integer
        Get
            Return ViewState("Lang")
        End Get
        Set(ByVal value As Integer)
            ViewState("Lang") = value
        End Set
    End Property

    Public Property VisitType() As Integer
        Get
            Return ViewState("VisitType")
        End Get
        Set(ByVal value As Integer)
            ViewState("VisitType") = value
        End Set
    End Property
    Public Property AppDate As String
        Set(value As String)
            lblAppDate.Text = value
        End Set
        Get
            Return lblAppDate.Text
        End Get
    End Property

    Public Property AppStatus As String
        Set(value As String)
            lblAppStatus.Text = value
        End Set
        Get
            Return lblAppStatus.Text
        End Get
    End Property
    Public Property DepartmentName As String
        Set(value As String)
            lblDepartment.Text = value
        End Set
        Get
            Return lblDepartment.Text
        End Get
    End Property
    Public Property HostName As String
        Set(value As String)
            lblHost.Text = value
        End Set
        Get
            Return lblHost.Text
        End Get
    End Property
    Public Property Back As Boolean
        Set(value As Boolean)
            lnkBack.Visible = value
        End Set
        Get
            Return lnkBack.Visible
        End Get
    End Property

    Public Property RequestNo As String
        Set(value As String)
            ViewState("RequestNo") = value
        End Set
        Get
            Return ViewState("RequestNo")
        End Get
    End Property

    Public Property AdnocGroupID As Integer
        Set(value As Integer)
            ViewState("AdnocGroupID") = value
        End Set
        Get
            Return ViewState("AdnocGroupID")
        End Get
    End Property

    Public Property FunctionID As Integer
        Set(value As Integer)
            ViewState("FunctionID") = value
        End Set
        Get
            Return ViewState("FunctionID")
        End Get
    End Property

    Public Property DivisionID As Integer
        Set(value As Integer)
            ViewState("DivisionID") = value
        End Set
        Get
            Return ViewState("DivisionID")
        End Get
    End Property

    Public Property HostID As Integer
        Set(value As Integer)
            ViewState("HostID") = value
        End Set
        Get
            Return ViewState("HostID")
        End Get
    End Property

    Public Property VisitStatusID As Integer
        Set(value As Integer)
            ViewState("VisitStatusID") = value
        End Set
        Get
            Return ViewState("VisitStatusID")
        End Get
    End Property

    Public Property VisitNo As Integer
        Set(value As Integer)
            ViewState("VisitNo") = value
        End Set
        Get
            Return ViewState("VisitNo")
        End Get
    End Property

    Public Property FromDate As Nullable(Of DateTime)
        Set(value As Nullable(Of DateTime))
            ViewState("FromDate") = value
        End Set
        Get
            Return ViewState("FromDate")
        End Get
    End Property

    Public Property ToDate As Nullable(Of DateTime)
        Set(value As Nullable(Of DateTime))
            ViewState("ToDate") = value
        End Set
        Get
            Return ViewState("ToDate")
        End Get
    End Property

    Public Property FromTime As String
        Set(value As String)
            ViewState("FromTime") = value
        End Set
        Get
            Return ViewState("FromTime")
        End Get
    End Property

    Public Property ToTime As String
        Set(value As String)
            ViewState("ToTime") = value
        End Set
        Get
            Return ViewState("ToTime")
        End Get
    End Property

    Public Property BookID As Long
        Set(value As Long)
            ViewState("BookID") = value
        End Set
        Get
            Return ViewState("BookID")
        End Get
    End Property

    Private Property NameAr() As String
        Get
            Return ViewState("NameAr")
        End Get
        Set(ByVal value As String)
            ViewState("NameAr") = value
        End Set
    End Property

    Private Property NameEn() As String
        Get
            Return ViewState("NameEn")
        End Get
        Set(ByVal value As String)
            ViewState("NameEn") = value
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

    Private Property DocumentNo() As String
        Get
            Return ViewState("DocumentNo")
        End Get
        Set(ByVal value As String)
            ViewState("DocumentNo") = value
        End Set
    End Property

    Private Property Company() As String
        Get
            Return ViewState("Company")
        End Get
        Set(ByVal value As String)
            ViewState("Company") = value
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

    Public Sub GetData(AppNo As String)
        If Not String.IsNullOrEmpty(AppNo) Then
            Dim obj As New VisitService.VisitServiceSoapClient()
            obj.ClientCredentials.UserName.UserName = CtlCommon.ServiceUserName
            obj.ClientCredentials.UserName.Password = CtlCommon.ServicePassword

            Dim MessageReult As VisitService.MessageResultOfVisitorsMaster = obj.GetVisitHeader(Lang, AppNo, VisitType)

            Dim vm As VisitService.VisitorsMaster = MessageReult.Entity
            'lblAppDate.Text = DateTime.Parse(vm.SysDateTime).ToString("dd/MM/yyyy")
            'lblAppStatus.Text = vm.VisitStatusName
            'lblSection.Text = vm.SectionName
            'lblAppNo.Text = vm.AppNo
            'lblHost.Text = vm.HostUserName
            'lblDepartment.Text = vm.DivisionName
            'lblBuildingText.Text = vm.BuildingName
            'lblFloorText.Text = vm.FloorName
            'lblRoomText.Text = vm.RoomName
            lblAppDate.Text = Server.HtmlEncode(DateTime.Parse(vm.SysDateTime).ToString("dd/MM/yyyy"))
            lblAppStatus.Text = Server.HtmlEncode(vm.VisitStatusName)
            lblSection.Text = Server.HtmlEncode(vm.SectionName)
            lblAppNo.Text = Server.HtmlEncode(vm.AppNo)
            lblHost.Text = Server.HtmlEncode(vm.HostUserName)
            lblDepartment.Text = Server.HtmlEncode(vm.DivisionName)
            lblBuildingText.Text = Server.HtmlEncode(vm.BuildingName)
            lblFloorText.Text = Server.HtmlEncode(vm.FloorName)
            lblRoomText.Text = Server.HtmlEncode(vm.RoomName)
        End If
    End Sub

    'Protected Sub UserControls_VisitHeader_Load(sender As Object, e As System.EventArgs) Handles Me.Load
    '    If Not IsPostBack Then
    '        If SessionVariables.CultureInfo.Value = "en-US" Then
    '            Lang = 0
    '        Else
    '            Lang = 1
    '        End If
    '        Dim pageRedirect As String = ""
    '        Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)

    '        If Not String.IsNullOrEmpty(securl("AppNo")) Then
    '            GetData(securl("AppNo"))
    '        End If

    '        If Not String.IsNullOrEmpty(securl("RequestNo")) Then
    '            RequestNo = securl("RequestNo")
    '        End If

    '        If Not String.IsNullOrEmpty(securl("CompanyGroupID")) Then
    '            AdnocGroupID = securl("CompanyGroupID")
    '        End If

    '        If Not String.IsNullOrEmpty(securl("FunctionID")) Then
    '            FunctionID = securl("FunctionID")
    '        End If

    '        If Not String.IsNullOrEmpty(securl("DivisionID")) Then
    '            DivisionID = securl("DivisionID")
    '        End If

    '        If Not String.IsNullOrEmpty(securl("HostID")) Then
    '            HostID = securl("HostID")
    '        End If

    '        If Not String.IsNullOrEmpty(securl("VisitStatusID")) Then
    '            VisitStatusID = securl("VisitStatusID")
    '        End If

    '        If Not String.IsNullOrEmpty(securl("VisitNo")) Then
    '            VisitNo = securl("VisitNo")
    '        End If

    '        If Not String.IsNullOrEmpty(securl("VisitNo")) Then
    '            VisitNo = securl("VisitNo")
    '        End If

    '        If Not String.IsNullOrEmpty(securl("FromDate")) Then
    '            FromDate = securl("FromDate")
    '        End If

    '        If Not String.IsNullOrEmpty(securl("ToDate")) Then
    '            ToDate = securl("ToDate")
    '        End If

    '        If Not String.IsNullOrEmpty(securl("FromTime")) Then
    '            FromTime = securl("FromTime")
    '        End If

    '        If Not String.IsNullOrEmpty(securl("ToTime")) Then
    '            ToTime = securl("ToTime")
    '        End If

    '        If Not String.IsNullOrEmpty(securl("BookID")) Then
    '            BookID = securl("BookID")
    '        End If

    '        If Not String.IsNullOrEmpty(securl("NameAr")) Then
    '            NameAr = securl("NameAr")
    '        End If

    '        If Not String.IsNullOrEmpty(securl("NameEn")) Then
    '            NameEn = securl("NameEn")
    '        End If

    '        If Not String.IsNullOrEmpty(securl("MobileNo")) Then
    '            MobileNo = securl("MobileNo")
    '        End If

    '        If Not String.IsNullOrEmpty(securl("DocumentNo")) Then
    '            DocumentNo = securl("DocumentNo")
    '        End If

    '        If Not String.IsNullOrEmpty(securl("Company")) Then
    '            Company = securl("Company")
    '        End If

    '        If Not String.IsNullOrEmpty(securl("Email")) Then
    '            Email = securl("Email")
    '        End If

    '        If securl("Redirect") = "PreviousVisitDetails" Then
    '            pageRedirect = "../Visits/PreviousVisitDetails.aspx?BookID=" & BookID & "& NameAr=" & NameAr & "&NameEn=" & NameEn & "&MobileNo=" & MobileNo & "&DocumentNo=" & DocumentNo & "&Company=" & Company & "&Email=" & Email

    '        ElseIf securl("Redirect") = "VisitTransaction" Then
    '            pageRedirect = "../Visits/VisitTransaction.aspx?AdnocGroupID=" & AdnocGroupID & "&FunctionID=" & FunctionID & "&DivisionID=" & DivisionID & "&HostID=" & HostID & "&VisitStatusID=" & VisitStatusID & "&RequestNo=" & RequestNo & "&VisitNo=" & VisitNo & "&FromDate=" & FromDate & "&ToDate=" & ToDate & "&FromTime=" & FromTime & "&ToTime=" & ToTime

    '        ElseIf securl("Redirect") = "VisitFollowup" Then
    '            pageRedirect = "../Visits/HostSearch.aspx?FunctionID=" & FunctionID & "&DivisionID=" & DivisionID & "&HostID=" & HostID & "&VisitStatusID=" & VisitStatusID & "&RequestNo=" & RequestNo & "&VisitNo=" & VisitNo & "&FromDate=" & FromDate & "&ToDate=" & ToDate & "&FromTime=" & FromTime & "&ToTime=" & ToTime

    '        ElseIf securl("Redirect") = "VipVisitsFollowup" Then
    '            pageRedirect = "../Vip/VisitsFollowup.aspx?HostID=" & HostID & "&VisitStatusID=" & VisitStatusID & "&RequestNo=" & RequestNo & "&FromDate=" & FromDate & "&ToDate=" & ToDate & "&FromTime=" & FromTime & "&ToTime=" & ToTime
    '        End If

    '        If Not String.IsNullOrEmpty(pageRedirect) Then
    '            btnBack.NavigateUrl = New SecureUrl(pageRedirect).ToString
    '        End If
    '        'Dim secure As New SecureUrl("../Visits/HostSearch.aspx")

    '    End If
    'End Sub

    Protected Sub UserControls_VisitHeader_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            If SessionVariables.CultureInfo.Value = "en-US" Then
                Lang = 0
            Else
                Lang = 1
            End If

            Dim pageRedirect As String = ""
            Dim securl As SecureUrl = New SecureUrl(Request.Url.PathAndQuery)

            ' AppNo - validate numeric only before passing to service
            If Not String.IsNullOrEmpty(securl("AppNo")) Then
                Dim rawAppNo As String = securl("AppNo")
                If Text.RegularExpressions.Regex.IsMatch(rawAppNo, "^\d+$") Then
                    GetData(rawAppNo)
                End If
            End If

            ' Read and sanitize all URL params
            If Not String.IsNullOrEmpty(securl("RequestNo")) Then RequestNo = Server.HtmlEncode(securl("RequestNo"))
            If Not String.IsNullOrEmpty(securl("CompanyGroupID")) Then AdnocGroupID = Server.HtmlEncode(securl("CompanyGroupID"))
            If Not String.IsNullOrEmpty(securl("FunctionID")) Then FunctionID = Server.HtmlEncode(securl("FunctionID"))
            If Not String.IsNullOrEmpty(securl("DivisionID")) Then DivisionID = Server.HtmlEncode(securl("DivisionID"))
            If Not String.IsNullOrEmpty(securl("HostID")) Then HostID = Server.HtmlEncode(securl("HostID"))
            If Not String.IsNullOrEmpty(securl("VisitStatusID")) Then VisitStatusID = Server.HtmlEncode(securl("VisitStatusID"))
            If Not String.IsNullOrEmpty(securl("VisitNo")) Then VisitNo = Server.HtmlEncode(securl("VisitNo"))
            If Not String.IsNullOrEmpty(securl("FromDate")) Then FromDate = Server.HtmlEncode(securl("FromDate"))
            If Not String.IsNullOrEmpty(securl("ToDate")) Then ToDate = Server.HtmlEncode(securl("ToDate"))
            If Not String.IsNullOrEmpty(securl("FromTime")) Then FromTime = Server.HtmlEncode(securl("FromTime"))
            If Not String.IsNullOrEmpty(securl("ToTime")) Then ToTime = Server.HtmlEncode(securl("ToTime"))
            If Not String.IsNullOrEmpty(securl("BookID")) Then BookID = Server.HtmlEncode(securl("BookID"))
            If Not String.IsNullOrEmpty(securl("NameAr")) Then NameAr = Server.HtmlEncode(securl("NameAr"))
            If Not String.IsNullOrEmpty(securl("NameEn")) Then NameEn = Server.HtmlEncode(securl("NameEn"))
            If Not String.IsNullOrEmpty(securl("MobileNo")) Then MobileNo = Server.HtmlEncode(securl("MobileNo"))
            If Not String.IsNullOrEmpty(securl("DocumentNo")) Then DocumentNo = Server.HtmlEncode(securl("DocumentNo"))
            If Not String.IsNullOrEmpty(securl("Company")) Then Company = Server.HtmlEncode(securl("Company"))
            If Not String.IsNullOrEmpty(securl("Email")) Then Email = Server.HtmlEncode(securl("Email"))

            ' Build redirect URLs with null-safe URL encoding
            If securl("Redirect") = "PreviousVisitDetails" Then
                pageRedirect = "../Visits/PreviousVisitDetails.aspx?BookID=" & SafeEncode(BookID) &
                           "&NameAr=" & SafeEncode(NameAr) &
                           "&NameEn=" & SafeEncode(NameEn) &
                           "&MobileNo=" & SafeEncode(MobileNo) &
                           "&DocumentNo=" & SafeEncode(DocumentNo) &
                           "&Company=" & SafeEncode(Company) &
                           "&Email=" & SafeEncode(Email)

            ElseIf securl("Redirect") = "VisitTransaction" Then
                pageRedirect = "../Visits/VisitTransaction.aspx?AdnocGroupID=" & SafeEncode(AdnocGroupID) &
                           "&FunctionID=" & SafeEncode(FunctionID) &
                           "&DivisionID=" & SafeEncode(DivisionID) &
                           "&HostID=" & SafeEncode(HostID) &
                           "&VisitStatusID=" & SafeEncode(VisitStatusID) &
                           "&RequestNo=" & SafeEncode(RequestNo) &
                           "&VisitNo=" & SafeEncode(VisitNo) &
                           "&FromDate=" & SafeEncode(FromDate) &
                           "&ToDate=" & SafeEncode(ToDate) &
                           "&FromTime=" & SafeEncode(FromTime) &
                           "&ToTime=" & SafeEncode(ToTime)

            ElseIf securl("Redirect") = "VisitFollowup" Then
                pageRedirect = "../Visits/HostSearch.aspx?FunctionID=" & SafeEncode(FunctionID) &
                           "&DivisionID=" & SafeEncode(DivisionID) &
                           "&HostID=" & SafeEncode(HostID) &
                           "&VisitStatusID=" & SafeEncode(VisitStatusID) &
                           "&RequestNo=" & SafeEncode(RequestNo) &
                           "&VisitNo=" & SafeEncode(VisitNo) &
                           "&FromDate=" & SafeEncode(FromDate) &
                           "&ToDate=" & SafeEncode(ToDate) &
                           "&FromTime=" & SafeEncode(FromTime) &
                           "&ToTime=" & SafeEncode(ToTime)

            ElseIf securl("Redirect") = "VipVisitsFollowup" Then
                pageRedirect = "../Vip/VisitsFollowup.aspx?HostID=" & SafeEncode(HostID) &
                           "&VisitStatusID=" & SafeEncode(VisitStatusID) &
                           "&RequestNo=" & SafeEncode(RequestNo) &
                           "&FromDate=" & SafeEncode(FromDate) &
                           "&ToDate=" & SafeEncode(ToDate) &
                           "&FromTime=" & SafeEncode(FromTime) &
                           "&ToTime=" & SafeEncode(ToTime)
            End If

            If Not String.IsNullOrEmpty(pageRedirect) Then
                btnBack.NavigateUrl = New SecureUrl(pageRedirect).ToString
            End If

        End If
    End Sub

    ' Helper: null-safe URL encode
    Private Function SafeEncode(value As Object) As String
        Return Server.UrlEncode(CStr(If(value, "")))
    End Function


End Class
