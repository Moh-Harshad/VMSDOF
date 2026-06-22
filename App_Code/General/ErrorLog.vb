Imports System.Xml
Imports System.IO
Imports System.Text
Imports System.Data

Public Class ErrorLog

#Region "--Variables--"
    Dim xmlpath As String = System.Configuration.ConfigurationSettings.AppSettings("ErrorLogPath")
    Dim exObj As Exception
    Dim errID As Integer
#End Region

#Region "--Properties--"
    Public ReadOnly Property ErrorID() As Integer
        Get
            ErrorID = errID
        End Get
    End Property
    Public Property ErrException() As Exception
        Get
            ErrException = exObj
        End Get
        Set(ByVal Value As Exception)
            exObj = Value
        End Set
    End Property
#End Region

#Region "--Functions--"
    Sub New()

        Dim ds As New DataSet
        If Not Directory.Exists(xmlpath) Then
            Directory.CreateDirectory(xmlpath)
        End If
        If Not xmlpath.EndsWith("\") Then xmlpath = xmlpath & "\"
        If Not File.Exists(xmlpath & "ErrLog.xml") Then
            Try
                Dim writer As New StreamWriter(xmlpath & "ErrLog.xml", True)
                writer.Write("<?xml version='1.0' ?><ApplicationErrorTracking><Counts><Count ErrorCount='0'/></Counts></ApplicationErrorTracking>")
                writer.Close()
            Catch ex As Exception
            End Try
        End If

    End Sub
    Private Function createSchema(ByRef dsErr As DataSet) As DataSet
        With dsErr
            .Tables.Add("Error")
            .Tables("Error").Columns.Add("ErrorID")
            .Tables("Error").Columns.Add("ErrorDateTime")
            .Tables("Error").Columns.Add("ErrorSource")
            .Tables("Error").Columns.Add("ErrorDescription")
            .Tables("Error").Columns.Add("TechnicalError")
        End With
        createSchema = dsErr
    End Function

    Public Sub WriteError()

        'Try
        Dim dsErr As New DataSet("dsErr")
        Dim count As Integer
        dsErr.ReadXml(xmlpath & "ErrLog.xml")
        If dsErr.Tables("Error") Is Nothing Then
            dsErr = createSchema(dsErr)
        End If
        count = dsErr.Tables("Error").Rows.Count
        Dim drNew As DataRow
        drNew = dsErr.Tables("Error").NewRow
        dsErr.Tables("Error").Rows.Add(drNew)
        dsErr.Tables("Error").Rows(count)("ErrorID") = count.ToString
        errID = count
        With dsErr.Tables("Error").Rows(count)
            .Item("ErrorDateTime") = DateTime.Now.ToShortDateString & " " & DateTime.Now.ToShortTimeString
            .Item("ErrorSource") = exObj.Source
            .Item("ErrorDescription") = exObj.Message
            .Item("TechnicalError") = exObj.StackTrace
        End With
        count = dsErr.Tables("Error").Rows.Count
        dsErr.Tables("Count").Rows(0)("ErrorCount") = count.ToString
        dsErr.WriteXml(xmlpath & "ErrLog.xml")
        'Catch ex As Exception
        'End Try

    End Sub

#End Region






End Class
