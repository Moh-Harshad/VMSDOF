Imports Microsoft.VisualBasic
Imports System.IO
Imports AjaxControlToolkit

Public Class Images
    Public Function ConvertToBinary(fu As AsyncFileUpload) As Byte()
        'Dim br As New BinaryReader(st)
        'Dim bytes As Byte() = br.ReadBytes(st.Length)
        'Return bytes
        'Dim imgByte As [Byte]() = Nothing
        'Dim File As HttpPostedFile = fu.PostedFile
        'imgByte = New [Byte](File.ContentLength - 1) {}
        'File.InputStream.Read(imgByte, 0, File.ContentLength)
        'Return imgByte
        Dim fs As Stream = fu.PostedFile.InputStream
        fs.Position = 0
        Dim br As New BinaryReader(fs)
        Dim bytes As Byte() = br.ReadBytes(fs.Length)
        Return bytes
    End Function
End Class
