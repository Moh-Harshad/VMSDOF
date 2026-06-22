Imports Microsoft.VisualBasic

Public Class LkpNationality
    Private _NationalityID As Integer
    Private _DescAr As String
    Private _DescEn As String
    Private _Status As Char
    Private _NatCode As String
    Private _UpdateUserID As String
    Private _UpdateUserFullName As String
    Private _UpdateDateTime As System.Nullable(Of DateTime)



    Public Property NationalityID() As Integer
        Get
            Return _NationalityID
        End Get
        Set(value As Integer)
            _NationalityID = value
        End Set
    End Property

    Public Property DescAr() As String
        Get
            Return _DescAr
        End Get
        Set(value As String)
            _DescAr = value
        End Set
    End Property

    Public Property DescEn() As String
        Get
            Return _DescEn
        End Get
        Set(value As String)
            _DescEn = value
        End Set
    End Property

    Public Property Status() As Char
        Get
            Return _Status
        End Get
        Set(value As Char)
            _Status = value
        End Set
    End Property
    Public Property NatCode() As String
        Get
            Return _NatCode
        End Get
        Set(value As String)
            _NatCode = value
        End Set
    End Property

    Public Property UpdateUserID() As String
        Get
            Return _UpdateUserID
        End Get
        Set(value As String)
            _UpdateUserID = value
        End Set
    End Property

    Public Property UpdateUserFullName() As String
        Get
            Return _UpdateUserFullName
        End Get
        Set(value As String)
            _UpdateUserFullName = value
        End Set
    End Property

    Public Property UpdateDateTime() As System.Nullable(Of DateTime)
        Get
            Return _UpdateDateTime
        End Get
        Set(value As System.Nullable(Of DateTime))
            _UpdateDateTime = value
        End Set
    End Property

    
End Class
