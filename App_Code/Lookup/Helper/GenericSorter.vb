Imports Microsoft.VisualBasic
Imports System.Linq.Expressions

Public Class GenericSorter(Of T)
    'accepts list of objects and sorts by property name in given direction

    Public Function Sort(ByVal source As IEnumerable(Of T), _
                         ByVal sortBy As String, _
                         ByVal sortDirection As String) As IEnumerable(Of T)

        Dim param = Expression.Parameter(GetType(T), "item")

        Dim sortExpression = Expression.Lambda(Of Func(Of T, Object)) _
        (Expression.Convert(Expression.[Property](param, sortBy), _
        GetType(Object)), param)

        Select Case sortDirection.ToLower
            Case "asc"
                Return source.AsQueryable().OrderBy(sortExpression).ToList()
            Case Else
                Return source.AsQueryable().OrderByDescending(sortExpression).ToList()
        End Select

    End Function

End Class
