Imports System.Runtime.Serialization
Imports Microsoft.VisualBasic
<Serializable>
Public Class SetupApp
    Implements ISerializable

    Private _RecID As Integer
    Private _OrgEngName As String
    Private _OrgArbName As String
    Private _OrgLogo As Byte()
    Private _DefaultVisitInterval As Integer
    Private _DefaultVisitTime As Integer
    Private _DefaultGracePeriod As Integer
    Private _AutoCloseUnClosedVisits As Integer
    Private _AutoCloseTimeVisits As System.Nullable(Of DateTime)
    Private _IntegrationWithAccessApp As Integer
    Private _EnableEIDACard As Integer
    Private _UpateDateTime As DateTime
    Private _UpdateUserID As String
    Private _UpdateUserFullName As String
    Private _StartVisitTime As String
    Private _EndVisitTime As String
    Private _VehicleGraceFrom As Integer
    Private _VehicleGraceTo As Integer
    Private _OrgImage As String
    Private _CutOfTime As String
    Private _MultiVisit As Integer

    Public Property MultiVisit As Integer
        Get
            Return _MultiVisit
        End Get
        Set(value As Integer)
            _MultiVisit = value
        End Set
    End Property

    Public Property CutOfTime As String
        Get
            Return _CutOfTime
        End Get
        Set(value As String)
            _CutOfTime = value
        End Set
    End Property

    Public Property OrgImage As String
        Get
            Return _OrgImage
        End Get
        Set(value As String)
            _OrgImage = value
        End Set
    End Property
    Public Property VehicleGraceTo As Integer
        Get
            Return _VehicleGraceTo
        End Get
        Set(value As Integer)
            _VehicleGraceTo = value
        End Set
    End Property

    Public Property VehicleGraceFrom As Integer
        Get
            Return _VehicleGraceFrom
        End Get
        Set(value As Integer)
            _VehicleGraceFrom = value
        End Set
    End Property


    Public Property RecID As Integer
        Get
            Return _RecID
        End Get
        Set(value As Integer)
            _RecID = value
        End Set
    End Property

    Public Property OrgEngName As String
        Get
            Return _OrgEngName
        End Get
        Set(value As String)
            _OrgEngName = value
        End Set
    End Property

    Public Property OrgArbName As String
        Get
            Return _OrgArbName
        End Get
        Set(value As String)
            _OrgArbName = value
        End Set
    End Property

    Public Property OrgLogo As Byte()
        Get
            Return _OrgLogo
        End Get
        Set(value As Byte())
            _OrgLogo = value
        End Set
    End Property

    Public Property DefaultVisitInterval As Integer
        Get
            Return _DefaultVisitInterval
        End Get
        Set(value As Integer)
            _DefaultVisitInterval = value
        End Set
    End Property

    Public Property DefaultVisitTime As Integer
        Get
            Return _DefaultVisitTime
        End Get
        Set(value As Integer)
            _DefaultVisitTime = value
        End Set
    End Property

    Public Property DefaultGracePeriod As Integer
        Get
            Return _DefaultGracePeriod
        End Get
        Set(value As Integer)
            _DefaultGracePeriod = value
        End Set
    End Property

    Public Property AutoCloseUnClosedVisits As Integer
        Get
            Return _AutoCloseUnClosedVisits
        End Get
        Set(value As Integer)
            _AutoCloseUnClosedVisits = value
        End Set
    End Property

    Public Property IntegrationWithAccessApp As Integer
        Get
            Return _IntegrationWithAccessApp
        End Get
        Set(value As Integer)
            _IntegrationWithAccessApp = value
        End Set
    End Property

    Public Property EnableEIDACard As Integer
        Get
            Return _EnableEIDACard
        End Get
        Set(value As Integer)
            _IntegrationWithAccessApp = value
        End Set
    End Property

    Public Property UpateDateTime As DateTime
        Get
            Return _UpateDateTime
        End Get
        Set(value As DateTime)
            _UpateDateTime = value
        End Set
    End Property

    Public Property UpdateUserID As String
        Get
            Return _UpdateUserID
        End Get
        Set(value As String)
            _UpdateUserID = value
        End Set
    End Property

    Public Property UpdateUserFullName As String
        Get
            Return _UpdateUserFullName
        End Get
        Set(value As String)
            _UpdateUserFullName = value
        End Set
    End Property

    Public Property AutoCloseTimeVisits As System.Nullable(Of DateTime)
        Get
            Return _AutoCloseTimeVisits
        End Get
        Set(value As System.Nullable(Of DateTime))
            _AutoCloseTimeVisits = value
        End Set
    End Property

    Public Property StartVisitTime As String
        Get
            Return _StartVisitTime
        End Get
        Set(value As String)
            _StartVisitTime = value
        End Set
    End Property

    Public Property EndVisitTime As String
        Get
            Return _EndVisitTime
        End Get
        Set(value As String)
            _EndVisitTime = value
        End Set
    End Property


    Public Sub GetObjectData(info As SerializationInfo, context As StreamingContext) Implements ISerializable.GetObjectData
        Throw New NotImplementedException()
    End Sub

End Class
