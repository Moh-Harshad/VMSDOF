Imports Microsoft.VisualBasic
Imports SmartV.UTILITIES
Imports System.Data
Imports System.Reflection
Imports System.Data.SqlClient

Namespace SmartV.Security
    Public Class SYSGroupOfCountries
#Region "MEMBERS"

        Private _ListID As Integer
        Private _arabicName As String
        Private _englishName As String
        Private _CountryID As String
        Private _GroupType As String
        'Private _active As Boolean

#End Region

#Region "PROPERTIES"

        Public Property ListID() As Integer
            Get
                Return _ListID
            End Get
            Set(ByVal value As Integer)
                _ListID = value
            End Set
        End Property

        Public Property EnglishName() As String
            Get
                Return _englishName
            End Get
            Set(ByVal value As String)
                _englishName = value
            End Set
        End Property

        Public Property ArabicName() As String
            Get
                Return _arabicName
            End Get
            Set(ByVal value As String)
                _arabicName = value
            End Set
        End Property

        Public Property CountryID() As String
            Get
                Return _CountryID
            End Get
            Set(ByVal value As String)
                _CountryID = value
            End Set
        End Property

        Public Property GroupType() As String
            Get
                Return _GroupType
            End Get
            Set(ByVal value As String)
                _GroupType = value
            End Set
        End Property
        'Public Property Active() As Boolean
        '    Get
        '        Return _active
        '    End Get
        '    Set(ByVal value As Boolean)
        '        _active = value
        '    End Set
        'End Property



#End Region

#Region "CONSTRUCTORS"

        Public Sub New()

            _ListID = 0

        End Sub

        Public Sub New(ByVal i_usrListID As Integer)
            _ListID = i_usrListID
        End Sub

#End Region


    End Class
End Namespace

