'--------------------------------------------------------------------------------------------------
' NetScan: libUtilities.vb: utility functions
'    © 2026 Remus Rigo
'       v1.0.20261224
'--------------------------------------------------------------------------------------------------

Imports System.IO

Module libUtilities

   Public Enum ActionType
      Selected
      Checked
   End Enum

   '-----------------------------------------------------------------------------------------------
   ' FormatTime: format a DateTime as "2026-12-20 09:00" or "2026-12-20 09:00:15" if it has seconds.
   Public Function FormatTime(t As DateTime) As String
      Return t.ToString(If(t.Second = 0, "yyyy-MM-dd HH:mm", "yyyy-MM-dd HH:mm:ss"))
   End Function

   '-----------------------------------------------------------------------------------------------
   ' SelectRows: select or deselect all rows shown in lvDevices (used by the right-click menu)
   Public Sub SelectRows(lv As ListView, action As ActionType, value As Boolean)
      lv.BeginUpdate()
      Try
         For Each item As ListViewItem In lv.Items
            Select Case action
               Case ActionType.Selected
                  item.Selected = value
               Case ActionType.Checked
                  item.Checked = value
            End Select
         Next
      Finally
         lv.EndUpdate()
      End Try
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' ExportToCsv: write the visible columns of the rows shown in lvDevices to a
   ' CSV file. The CSV is UTF-8 with BOM so Excel detects it correctly.
   ' rows: the rows to write, Nothing = the rows shown in lv
   Public Sub ExportToCsv(lv As ListView, fileName As String, Optional rows As IEnumerable(Of ListViewItem) = Nothing)
      Const sep As String = ","

      ' only the columns that are not hidden (the Hide buttons set Width = 0)
      Dim cols = lv.Columns.Cast(Of ColumnHeader)().
                    Where(Function(c) c.Width > 0).
                    Select(Function(c) c.Index).ToList()

      Dim lines As New List(Of String)()
      lines.Add(String.Join(sep, cols.Select(Function(i) CsvField(lv.Columns(i).Text, sep))))
      For Each item In If(rows, lv.Items.Cast(Of ListViewItem)())
         lines.Add(String.Join(sep, cols.Select(Function(i) CsvField(If(i < item.SubItems.Count, item.SubItems(i).Text, ""), sep))))
      Next

      File.WriteAllLines(fileName, lines, New System.Text.UTF8Encoding(True)) ' BOM: Excel detects UTF-8
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' CsvField: quote a CSV field if it contains the separator, a quote or a line break
   ' The field is quoted with double quotes, and any double quotes inside the field are doubled.
   ' Example:  Hello, "World"  ->  "Hello, ""World"""
   Private Function CsvField(value As String, sep As String) As String
      If value.Contains(sep) OrElse value.IndexOfAny({""""c, ControlChars.Cr, ControlChars.Lf}) >= 0 Then
         Return """" & value.Replace("""", """""") & """"
      End If
      Return value
   End Function



End Module
