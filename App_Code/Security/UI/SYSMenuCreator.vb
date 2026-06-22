
Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.SqlClient
Imports SmartV.UTILITIES

Imports System.Collections.Generic
Imports SmartV.Security



Namespace SmartV.Security.MENU
    Public Class SYSMenuCreator



        Public Shared Sub getFormNighbours(ByVal forms As List(Of SECForm), ByVal currForm As SECForm)
            For Each f As SECForm In forms
                If (f.formID = currForm.formID) Then
                    Continue For
                End If
                If (f.parentID = currForm.parentID) And (f.sequance > currForm.sequance) Then
                    If currForm.nextMenu Is Nothing Then
                        currForm.nextMenu = f
                    Else
                        If CType(currForm.nextMenu, SECForm).sequance > f.sequance Then
                            currForm.nextMenu = f
                        End If
                    End If
                End If
                If f.parentID = currForm.formID Then
                    If currForm.subMenu Is Nothing Then
                        currForm.subMenu = f
                    Else
                        If CType(currForm.subMenu, SECForm).sequance > f.sequance Then
                            currForm.subMenu = f
                        End If
                    End If
                End If
            Next
        End Sub


    End Class
End Namespace

