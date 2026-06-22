Imports Microsoft.VisualBasic
Imports System.Collections.Generic

Namespace SmartV.Security.UI
    Public Class AISTabPanel
        Inherits AjaxControlToolkit.TabPanel

        Private pModuleID As Integer
        Private pItems As List(Of SmartV.Security.UI.AISListItem)

        Public Sub New()
            pItems = New List(Of SmartV.Security.UI.AISListItem)
        End Sub
        Public Property moduleID() As Integer
            Get
                Return pModuleID
            End Get
            Set(ByVal value As Integer)
                pModuleID = value
            End Set
        End Property

        Public Property items() As List(Of SmartV.Security.UI.AISListItem)
            Get
                Return pItems
            End Get
            Set(ByVal value As List(Of SmartV.Security.UI.AISListItem))
                pItems = value
            End Set
        End Property

    End Class
End Namespace
