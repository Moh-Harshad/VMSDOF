Imports Microsoft.VisualBasic
Imports SmartV.UTILITIES
Imports System.Data
Imports System.Reflection
Imports System.Data.SqlClient


Namespace SmartV.Security

    Public Class SYSPrivilege

#Region "MEMBERS"

        Private _groupId As Integer
        Private _roleId As Integer
        Private _formId As Integer
        Private _addPerv As Boolean
        Private _printPerv As Boolean
        Private _updatePerv As Boolean
        Private _approvePerv As Boolean
        Private _savePerv As Boolean
        Private _deletePerv As Boolean
        Private _ZoneID As Integer

        Private _PrivDescAr As String
        Private _PrivDescEn As String
        Private _PrivType As String
        Private _Affected As String
        Private _PrevValue As String 
        Private _NewValue As String
        Private _Action_User As String
        Private _Counter As Integer
        Private _FormIDGrp As String
        Private _ListID As Integer
        Private _CountryCode As String

        Private _arabicName As String
        Private _englishName As String
        Private _GroupType As String
        Private _Status As Integer
        Private _iUtype As String
        Private _Utype As String
        Private _icounter As Integer
        Private _embId As Integer
        Private _isadmin As Integer
        Private _PrevEmbid As String
        Private _UserName As String
#End Region

#Region "PROPERTIES"
        Public Property UserName() As String
            Get
                Return _UserName
            End Get
            Set(ByVal value As String)
                _UserName = value
            End Set
        End Property
        Public Property EmbId() As Integer
            Get
                Return _embId
            End Get
            Set(ByVal value As Integer)
                _embId = value
            End Set
        End Property
        Public Property Isadmin() As Integer
            Get
                Return _isadmin
            End Get
            Set(ByVal value As integer)
                _isadmin = value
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
        Public Property GroupType() As String
            Get
                Return _GroupType
            End Get
            Set(ByVal value As String)
                _GroupType = value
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

        Public Property RoleId() As Integer
            Get
                Return _roleId
            End Get
            Set(ByVal value As Integer)
                _roleId = value
            End Set
        End Property

        Public Property GroupId() As Integer
            Get
                Return _groupId
            End Get
            Set(ByVal value As Integer)
                _groupId = value
            End Set
        End Property

        Public Property FormId() As Integer
            Get
                Return _formId
            End Get
            Set(ByVal value As Integer)
                _formId = value
            End Set
        End Property
        Public Property Counter() As Integer
            Get
                Return _Counter
            End Get
            Set(ByVal value As Integer)
                _Counter = value
            End Set
        End Property
        Public Property FormIDGrp() As String
            Get
                Return _FormIDGrp
            End Get
            Set(ByVal value As String)
                _FormIDGrp = value
            End Set
        End Property
        Public Property AddPerv() As Boolean
            Get
                Return _addPerv
            End Get
            Set(ByVal value As Boolean)
                _addPerv = value
            End Set
        End Property

        Public Property ApprovePerv() As Boolean
            Get
                Return _approvePerv
            End Get
            Set(ByVal value As Boolean)
                _approvePerv = value
            End Set
        End Property

        Public Property SavePerv() As Boolean
            Get
                Return _savePerv
            End Get
            Set(ByVal value As Boolean)
                _savePerv = value
            End Set
        End Property
        Public Property UpdatePerv() As Boolean
            Get
                Return _updatePerv
            End Get
            Set(ByVal value As Boolean)
                _updatePerv = value
            End Set
        End Property
        Public Property DeletePerv() As Boolean
            Get
                Return _deletePerv
            End Get
            Set(ByVal value As Boolean)
                _deletePerv = value
            End Set
        End Property
        Public Property PrintPerv() As Boolean
            Get
                Return _printPerv
            End Get
            Set(ByVal value As Boolean)
                _printPerv = value
            End Set
        End Property
        Public Property ZoneID() As Integer
            Get
                Return _ZoneID
            End Get
            Set(ByVal value As Integer)
                _ZoneID = value
            End Set
        End Property

        Public Property PrivDescAr() As String
            Get
                Return _PrivDescAr
            End Get
            Set(ByVal value As String)
                _PrivDescAr = value
            End Set
        End Property
        Public Property PrivDescEn() As String
            Get
                Return _PrivDescEn
            End Get
            Set(ByVal value As String)
                _PrivDescEn = value
            End Set
        End Property
        Public Property PrivType() As String
            Get
                Return _PrivType
            End Get
            Set(ByVal value As String)
                _PrivType = value
            End Set
        End Property
        Public Property Affected() As String
            Get
                Return _Affected
            End Get
            Set(ByVal value As String)
                _Affected = value
            End Set
        End Property
        Public Property PrevValue() As String
            Get
                Return _PrevValue
            End Get
            Set(ByVal value As String)
                _PrevValue = value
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
        Public Property NewValue() As String
            Get
                Return _NewValue
            End Get
            Set(ByVal value As String)
                _NewValue = value
            End Set
        End Property
        Public Property Action_User() As String
            Get
                Return _Action_User
            End Get
            Set(ByVal value As String)
                _Action_User = value
            End Set
        End Property

        Public Property ListID() As Integer
            Get
                Return _ListID
            End Get
            Set(ByVal value As Integer)
                _ListID = value
            End Set
        End Property
        Public Property CountryCode() As String
            Get
                Return _CountryCode
            End Get
            Set(ByVal value As String)
                _CountryCode = value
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
        Public Property Utype() As String
            Get
                Return _Utype
            End Get
            Set(ByVal value As String)
                _Utype = value
            End Set
        End Property
        Public Property Icounter() As Integer
            Get
                Return _icounter
            End Get
            Set(ByVal value As Integer)
                _icounter = value
            End Set
        End Property
#End Region

#Region "CONSTRUCTORS"

        Public Sub New()

            _groupId = -1
            _roleId = -1
            _formId = -1

        End Sub

        Public Sub New(ByVal i_roleORFormId As Integer)

            _roleId = i_roleORFormId
            _formId = i_roleORFormId

        End Sub

        Public Sub New(ByVal i_roleId As Integer, ByVal i_formId As Integer)

            _roleId = i_roleId
            _formId = i_formId

        End Sub


#End Region



    End Class
End Namespace