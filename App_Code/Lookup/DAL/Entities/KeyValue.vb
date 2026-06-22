
Imports System.Runtime.Serialization
Imports Microsoft.VisualBasic

<Serializable>
Public Class KeyValue(Of TKey, TValue)
    Implements ISerializable
    Private _key As TKey
    Private _value As TValue

    Public Sub New(ByVal key As TKey, ByVal value As TValue)
        _key = key
        _value = value
    End Sub

    Public Property Key As TKey
        Get
            Return _key
        End Get
        Set(ByVal value As TKey)
            _key = value
        End Set
    End Property

    Public Property Value As TValue
        Get
            Return _value
        End Get
        Set(ByVal value As TValue)
            _value = value
        End Set
    End Property

    Public Sub GetObjectData(info As SerializationInfo, context As StreamingContext) Implements ISerializable.GetObjectData
        Throw New NotImplementedException()
    End Sub
End Class
