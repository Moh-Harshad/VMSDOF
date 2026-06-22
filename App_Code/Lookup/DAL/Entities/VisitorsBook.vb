Imports Microsoft.VisualBasic

Public Class VisitorsBook
    Private _BookID As Integer
    Private _isVIP As Integer
    Private _CompanyId As Integer
    Private _MobileNo As String
    Private _Email As String
    Private _ArName1 As String
    Private _ArName2 As String
    Private _ArName3 As String
    Private _ArName4 As String
    Private _EnName1 As String
    Private _EnName2 As String
    Private _EnName3 As String
    Private _EnName4 As String
    Private _Sex As Char
    Private _DOB As System.Nullable(Of DateTime)
    Private _Nationality As Integer
    Private _IDNO As String
    Private _IDIssDate As System.Nullable(Of DateTime)
    Private _IDExpiryDate As System.Nullable(Of DateTime)
    Private _SponsorName As String
    Private _SponsorAddress As String
    Private _Comments As String
    Private _Image As Image
    Private _LastVisitID As Integer
    Private _LastCheckInDateTime As System.Nullable(Of DateTime)
    Private _LastCheckOutDateTime As System.Nullable(Of DateTime)

    Public Property BookID() As Integer
        Get
            Return _BookID
        End Get
        Set(value As Integer)
            _BookID = value
        End Set
    End Property

    Public Property isVIP() As Integer
        Get
            Return _isVIP
        End Get
        Set(value As Integer)
            _isVIP = value
        End Set
    End Property

    Public Property MobileNo() As String
        Get
            Return _MobileNo
        End Get
        Set(value As String)
            _MobileNo = value
        End Set
    End Property

    Public Property CompanyId() As Integer
        Get
            Return _CompanyId
        End Get
        Set(value As Integer)
            _CompanyId = value
        End Set
    End Property

    Public Property Email() As String
        Get
            Return _Email
        End Get
        Set(value As String)
            _Email = value
        End Set
    End Property

    Public Property ArName1() As String
        Get
            Return _ArName1
        End Get
        Set(value As String)
            _ArName1 = value
        End Set
    End Property

    Public Property ArName2() As String
        Get
            Return _ArName2
        End Get
        Set(value As String)
            _ArName2 = value
        End Set
    End Property

    Public Property ArName3() As String
        Get
            Return _ArName3
        End Get
        Set(value As String)
            _ArName2 = value
        End Set
    End Property

    Public Property ArName4() As String
        Get
            Return _ArName4
        End Get
        Set(value As String)
            _ArName4 = value
        End Set
    End Property

    Public Property EnName1() As String
        Get
            Return _EnName1
        End Get
        Set(value As String)
            _EnName1 = value
        End Set
    End Property

    Public Property EnName2() As String
        Get
            Return _EnName2
        End Get
        Set(value As String)
            _EnName2 = value
        End Set
    End Property

    Public Property EnName3() As String
        Get
            Return _EnName3
        End Get
        Set(value As String)
            _EnName3 = value
        End Set
    End Property

    Public Property EnName4() As String
        Get
            Return _EnName4
        End Get
        Set(value As String)
            _EnName4 = value
        End Set
    End Property

    Public Property SEX() As Char
        Get
            Return _Sex
        End Get
        Set(value As Char)
            _Sex = value
        End Set
    End Property

    Public Property DOB() As System.Nullable(Of DateTime)
        Get
            Return _DOB
        End Get
        Set(value As System.Nullable(Of DateTime))
            _DOB = value
        End Set
    End Property

    Public Property Nationality() As Integer
        Get
            Return _Nationality
        End Get
        Set(value As Integer)
            _Nationality = value
        End Set
    End Property

    Public Property IDNO() As String
        Get
            Return _IDNO
        End Get
        Set(value As String)
            _IDNO = value
        End Set
    End Property

    Public Property ID_ISS_DATE() As System.Nullable(Of DateTime)
        Get
            Return _IDIssDate
        End Get
        Set(value As System.Nullable(Of DateTime))
            _IDIssDate = value
        End Set
    End Property

    Public Property IDExpiryDate() As System.Nullable(Of DateTime)
        Get
            Return _IDExpiryDate
        End Get
        Set(value As System.Nullable(Of DateTime))
            _IDExpiryDate = value
        End Set
    End Property

    Public Property SponsorName() As String
        Get
            Return _SponsorName
        End Get
        Set(value As String)
            _SponsorName = value
        End Set
    End Property

    Public Property SponsorAddress() As String
        Get
            Return _SponsorAddress
        End Get
        Set(value As String)
            _SponsorAddress = value
        End Set
    End Property

    Public Property Comments() As String
        Get
            Return _Comments
        End Get
        Set(value As String)
            _Comments = value
        End Set
    End Property

    Public Property Image() As Image
        Get
            Return _Image
        End Get
        Set(value As Image)
            _Image = value
        End Set
    End Property

    Public Property LastVisitID() As Integer
        Get
            Return _LastVisitID
        End Get
        Set(value As Integer)
            _LastVisitID = value
        End Set
    End Property

    Public Property LastCheckInDateTime() As System.Nullable(Of DateTime)
        Get
            Return _LastCheckInDateTime
        End Get
        Set(value As System.Nullable(Of DateTime))
            _LastCheckInDateTime = value
        End Set
    End Property

    Public Property LastCheckOutDateTime() As System.Nullable(Of DateTime)
        Get
            Return _LastCheckOutDateTime
        End Get
        Set(value As System.Nullable(Of DateTime))
            _LastCheckOutDateTime = value
        End Set
    End Property

End Class
