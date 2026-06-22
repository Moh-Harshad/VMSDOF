Imports Microsoft.VisualBasic

Namespace SmartV.UTILITIES
    Public Class Spliter
        Public Function Splitter(ByVal splitCriteria As String) As Integer
            Dim arr(2) As String
            arr = splitCriteria.Split("#")
            Splitter = Val(arr(0))
            Return Splitter
        End Function
        Public Function SplitterSave(ByVal splitCriteria As String) As Integer
            'Saed 20-10-2014
            If splitCriteria.Contains("#") Then
                Dim arr(2) As String
                arr = splitCriteria.Split("#")
                If arr.Length = 0 Then
                    SplitterSave = Val(arr(0))
                Else
                    If Val(arr(0)) = "-1" Then
                        SplitterSave = Val(arr(0))
                    Else
                        SplitterSave = Val(arr(1))
                    End If
                End If
                Return SplitterSave
            Else

                Return splitCriteria
            End If



            
        End Function
    End Class
End Namespace