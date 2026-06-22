Imports System.Dynamic
Imports System.Net.Http
Imports System.Reflection
Imports System.Threading.Tasks
Imports Microsoft.VisualBasic
Imports Newtonsoft.Json
Imports SmartV.UTILITIES

Public Class SingleHttpClient
    Private Shared ReadOnly client As HttpClient

    Shared Sub New()
        client = New HttpClient()
        client.BaseAddress = New Uri(CtlCommon.BaseUrl & ":" & CtlCommon.Port & "/")
    End Sub

    Public Async Function GetMethod(ByVal EndPoint As String) As Task(Of Object)
        Dim Result As Object = New ExpandoObject()

        Try
            Dim response As HttpResponseMessage = Await client.GetAsync(EndPoint)

            If response.IsSuccessStatusCode Then
                Result.ErrorCode = 0
                Result.Data = JsonConvert.DeserializeObject(Of Object)(Await response.Content.ReadAsStringAsync())
            Else
                Result.ErrorCode = response.StatusCode
                Result.ErrorMessage = JsonConvert.DeserializeObject(Of Object)(Await response.Content.ReadAsStringAsync())
            End If

        Catch ex As Exception
            CtlCommon.CreateErrorLog(ex.Message, MethodBase.GetCurrentMethod().Name)
            Result.ErrorCode = -1
            Result.ErrorMessage = ex.ToString()
        End Try

        Return Result
    End Function


End Class

