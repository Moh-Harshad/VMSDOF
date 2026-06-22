Option Strict Off
Option Explicit On

Imports System
Imports System.ComponentModel
Imports System.Diagnostics
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Xml.Serialization
<System.Diagnostics.DebuggerStepThroughAttribute(), _
 System.ComponentModel.DesignerCategoryAttribute("code"), _
 System.Web.Services.WebServiceBindingAttribute(Name:="ServiceSoap", [Namespace]:="http://tempuri.org/")> _
Public Class Service
    Inherits System.Web.Services.Protocols.SoapHttpClientProtocol
    '<remarks/>
    Public Sub New()
        MyBase.New()
        Me.Url = System.Configuration.ConfigurationManager.AppSettings("UploadWS").ToString()
    End Sub
    '<remarks/>
    Public Function SaveAttestationFile(ByVal attFName As String, ByVal attFile() As Byte, ByVal attNo As String) As Boolean
        Dim results() As Object = Me.Invoke("SaveAttestationFile", New Object() {attFName, attFile, attNo})
        Return CType(results(0), Boolean)
    End Function

    '<remarks/>
    Public Function BeginSaveAttestationFile(ByVal attFName As String, ByVal attFile() As Byte, ByVal attNo As String, ByVal callback As System.AsyncCallback, ByVal asyncState As Object) As System.IAsyncResult
        Return Me.BeginInvoke("SaveAttestationFile", New Object() {attFName, attFile, attNo}, callback, asyncState)
    End Function

    '<remarks/>
    Public Function EndSaveAttestationFile(ByVal asyncResult As System.IAsyncResult) As Boolean
        Dim results() As Object = Me.EndInvoke(asyncResult)
        Return CType(results(0), Boolean)
    End Function
End Class
