Imports Microsoft.VisualBasic
Imports SmartV.UTILITIES
Imports System.Data
Imports System.Reflection
Imports System.Data.SqlClient

Namespace SmartV.Security
    Public Class SYSGroups
#Region "MEMBERS"

        Private _Id As Integer
        Private _GroupId As Integer 
        Private _arabicName As String
        Private _englishName As String
        Private _CountryID As String
        Private _EmbassyID As Integer
        Private _GroupType As String
        Private _isList As Integer '
        Private _Status As Integer
        Private _iUtype As String

        Private _PrevEmbid As String
        Private _UserName As String
        Private _Counter As Integer
#End Region

#Region "PROPERTIES"
        Public Property Counter() As Integer
            Get
                Return _Counter
            End Get
            Set(ByVal value As Integer)
                _Counter = value
            End Set
        End Property
        Public Property UserName() As String
            Get
                Return _UserName
            End Get
            Set(ByVal value As String)
                _UserName = value
            End Set
        End Property
        Public Property PrevEmbid() As String
            Get
                Return _PrevEmbid
            End Get
            Set(ByVal value As String)
                _PrevEmbid = value
            End Set
        End Property
        Public Property iUtype() As String
            Get
                Return _iUtype
            End Get
            Set(ByVal value As String)
                _iUtype = value
            End Set
        End Property
        Public Property Id() As Integer
            Get
                Return _Id
            End Get
            Set(ByVal value As Integer)
                _Id = value
            End Set
        End Property
        Public Property GroupId() As Integer
            Get
                Return _GroupId
            End Get
            Set(ByVal value As Integer)
                _GroupId = value
            End Set
        End Property
        Public Property Status() As Integer
            Get
                Return _Status
            End Get
            Set(ByVal value As Integer)
                _Status = value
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

        Public Property EmbassyID() As String
            Get
                Return _EmbassyID
            End Get
            Set(ByVal value As String)
                _EmbassyID = value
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
        Public Property isList() As Integer
            Get
                Return _isList
            End Get
            Set(ByVal value As Integer)
                _isList = value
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

            _GroupId = 0

        End Sub

        Public Sub New(ByVal i_usrGroupId As Integer)
            _GroupId = i_usrGroupId
        End Sub

#End Region


    End Class
End Namespace

