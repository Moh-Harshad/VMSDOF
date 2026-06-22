Imports SmartV.UTILITIES
Imports System.Data
Imports System.Reflection
Imports System.Data.SqlClient


Namespace SmartV.Security
    <Serializable()> _
    Public Class SYSModules
#Region "DECLARATION"

        Private _moduleID As Integer
        Private _englishName As String
        Private _arabicName As String
        Dim lang As Integer

#End Region

#Region "PROPERTIES"

        Public Property ModuleID() As Integer
            Get
                Return _moduleID
            End Get
            Set(ByVal value As Integer)
                _moduleID = value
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


#End Region

#Region "CONSTRUCTORS"

        Public Sub New()
            _moduleID = 0
        End Sub

        Public Sub New(ByVal i_moduleID As Integer)
            _moduleID = i_moduleID
        End Sub

#End Region



    End Class

End Namespace