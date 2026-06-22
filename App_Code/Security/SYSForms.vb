Imports Microsoft.VisualBasic
Imports SmartV.UTILITIES
Imports System.Data
Imports System.Reflection
Imports System.Data.SqlClient


Namespace SmartV.Security
    Public Class SYSForms

#Region "MEMBERS"

        Private _formID As Integer
        Private _formURL As String
        Private _page_AR_Name As String
        Private _page_EN_Name As String


#End Region

#Region "PROPERTIES"

        Public Property FormID() As Integer
            Get
                Return _formID
            End Get
            Set(ByVal value As Integer)
                _formID = value
            End Set
        End Property

        Public Property FormURL() As String
            Get
                Return _formURL
            End Get
            Set(ByVal value As String)
                _formURL = value
            End Set
        End Property


        Public Property PageArName() As String
            Get
                Return _page_AR_Name
            End Get
            Set(ByVal value As String)
                _page_AR_Name = value
            End Set
        End Property

        Public Property PageENName() As String
            Get
                Return _page_EN_Name
            End Get
            Set(ByVal value As String)
                _page_EN_Name = value
            End Set
        End Property

#End Region

#Region "CONSTRUCTOR"

        Public Sub New()
            _formID = -1
            _formURL = String.Empty
        End Sub

        Public Sub New(ByVal i_formURL As String)
            _formID = -1
            _formURL = i_formURL
        End Sub


#End Region

#Region "METHOD"




        Public Shared Function IsAccessible(ByVal FormID As String) As Boolean
            Try
                If Not SessionVariables.LoginUser.AllowedFormsIDs Is Nothing Then
                    If SessionVariables.LoginUser.AllowedFormsIDs <> "" Then
                        If FormID.Contains(",") Then
                            Dim strForms() As String
                            strForms = FormID.Split(",")
                            Dim x As String
                            For index As Integer = 0 To strForms.Length - 1
                                x = strForms(index)
                                If IsNumeric(x) Then
                                    Dim strx As String
                                    strx = "," & x & ","
                                    If SessionVariables.LoginUser.AllowedFormsIDs.Contains(strx) Then
                                        Return True
                                    End If
                                End If
                            Next
                            Return False
                        Else
                            If IsNumeric(FormID) Then
                                Dim strFormID As String
                                strFormID = "," & FormID & ","
                                If SessionVariables.LoginUser.AllowedFormsIDs.Contains(strFormID) Then
                                    Return True
                                Else
                                    Return False
                                End If
                            Else
                                Return False
                            End If
                        End If
                    Else
                        Return False
                    End If
                Else
                    Return False
                End If
            Catch ex As Exception
                Return False
            End Try
        End Function

        'Public Shared Function IsOnlineAccessible(ByVal FormID As String) As Boolean
        '    Try
        '        If Not SessionVariables.INT_LoginUser.AllowedFormsIDs Is Nothing Then
        '            If SessionVariables.INT_LoginUser.AllowedFormsIDs <> "" Then
        '                If FormID.Contains(",") Then
        '                    Dim strForms() As String
        '                    strForms = FormID.Split(",")
        '                    Dim x As String
        '                    For index As Integer = 0 To strForms.Length - 1
        '                        x = strForms(index)
        '                        If IsNumeric(x) Then
        '                            Dim strx As String
        '                            strx = "," & x & ","
        '                            If SessionVariables.INT_LoginUser.AllowedFormsIDs.Contains(strx) Then
        '                                Return True
        '                            End If
        '                        End If
        '                    Next
        '                    Return False
        '                Else
        '                    If IsNumeric(FormID) Then
        '                        Dim strFormID As String
        '                        strFormID = "," & FormID & ","
        '                        If SessionVariables.INT_LoginUser.AllowedFormsIDs.Contains(strFormID) Then
        '                            Return True
        '                        Else
        '                            Return False
        '                        End If
        '                    Else
        '                        Return False
        '                    End If
        '                End If
        '            Else
        '                Return False
        '            End If
        '        Else
        '            Return False
        '        End If
        '    Catch ex As Exception
        '        Return False
        '    End Try
        'End Function

        'Public Shared Function IsAdminAccessible(ByVal FormID As String) As Boolean
        '    Try
        '        If Not SessionVariables.AdminLoginUser.AllowedFormsIDs Is Nothing Then
        '            If SessionVariables.AdminLoginUser.AllowedFormsIDs <> "" Then
        '                If FormID.Contains(",") Then
        '                    Dim strForms() As String
        '                    strForms = FormID.Split(",")
        '                    Dim x As String
        '                    For index As Integer = 0 To strForms.Length - 1
        '                        x = strForms(index)
        '                        If IsNumeric(x) Then
        '                            Dim strx As String
        '                            strx = "," & x & ","
        '                            If SessionVariables.AdminLoginUser.AllowedFormsIDs.Contains(strx) Then
        '                                Return True
        '                            End If
        '                        End If
        '                    Next
        '                    Return False
        '                Else
        '                    If IsNumeric(FormID) Then
        '                        Dim strFormID As String
        '                        strFormID = "," & FormID & ","
        '                        If SessionVariables.AdminLoginUser.AllowedFormsIDs.Contains(strFormID) Then
        '                            Return True
        '                        Else
        '                            Return False
        '                        End If
        '                    Else
        '                        Return False
        '                    End If
        '                End If
        '            Else
        '                Return False
        '            End If
        '        Else
        '            Return False
        '        End If
        '    Catch ex As Exception
        '        Return False
        '    End Try
        'End Function

#End Region

    End Class
End Namespace