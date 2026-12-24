'--------------------------------------------------------------------------------------------------
' NetScan: SearchFilter: matches list view items against the search box and the column filters
'    © 2026 Remus Rigo
'       v1.0.20261224
'--------------------------------------------------------------------------------------------------

''' <summary>A snapshot of the search box and the column filters.</summary>
Friend NotInheritable Class SearchFilter

   Private ReadOnly anyColumn As String
   Private ReadOnly columns As String() ' columns(i) filters SubItems(i); "" = no filter
   Public ReadOnly IsEmpty As Boolean

   Public Sub New(anyColumn As String, columns As String())
      Me.anyColumn = anyColumn
      Me.columns = columns
      IsEmpty = anyColumn.Length = 0 AndAlso columns.All(Function(c) c.Length = 0)
   End Sub

   Private Shared Function Contains(text As String, part As String) As Boolean
      Return text.IndexOf(part, StringComparison.OrdinalIgnoreCase) >= 0
   End Function

   Public Function Matches(item As ListViewItem) As Boolean
      If IsEmpty Then Return True
      For i As Integer = 0 To columns.Length - 1
         If columns(i).Length = 0 Then Continue For
         If i >= item.SubItems.Count OrElse Not Contains(item.SubItems(i).Text, columns(i)) Then Return False
      Next
      If anyColumn.Length = 0 Then Return True
      For Each subItem As ListViewItem.ListViewSubItem In item.SubItems ' SubItems(0) is the item text (Status)
         If Contains(subItem.Text, anyColumn) Then Return True
      Next
      Return False
   End Function

End Class
