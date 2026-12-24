'--------------------------------------------------------------------------------------------------
' NetScan: frmReport.vb: Snapshot report (compares snapshot .csv files, oldest first)
'    © 2026 Remus Rigo
'       v1.1.20261224
'--------------------------------------------------------------------------------------------------

Imports System.IO
Imports System.Text.RegularExpressions
Imports Microsoft.VisualBasic.FileIO

Public Class frmReport

   ''' <summary>The snapshot files (.csv) to compare, as chosen by the user (sorted when loaded).</summary>
   Public ReadOnly Property Files As List(Of String)

   Private boldFont As Font
   Private ReadOnly loadErrors As New List(Of String)()

   '-----------------------------------------------------------------------------------------------
   ' Data read from the files

   Private Enum DeviceState
      Online
      Offline
      Unknown ' Skipped / Pending / anything else: not scanned
   End Enum

   ''' <summary>One row of a snapshot. Hostname/Mac/Vendor are Nothing when the column is not in the file.</summary>
   Private NotInheritable Class DeviceRow
      Public Ip As String
      Public State As DeviceState
      Public Hostname As String
      Public Mac As String
      Public Vendor As String
   End Class

   ''' <summary>One snapshot file.</summary>
   Private NotInheritable Class Snapshot
      Public FilePath As String
      Public Time As DateTime
      Public TimeFromName As Boolean ' False: taken from the file's last-write time
      Public ReadOnly Devices As New Dictionary(Of String, DeviceRow)(StringComparer.OrdinalIgnoreCase)
   End Class

   ''' <summary>What a report row shows. The first three are used for the first snapshot only.</summary>
   Private Enum Change
      Online
      Offline
      Unknown
      NewDevice   ' online, never online in an earlier snapshot
      BackOnline  ' online, not online in the previous snapshot, but online at some point before
      WentOffline ' online in the previous snapshot; now offline, missing, or Skipped/Pending
      Changed     ' online in both, MAC / hostname / vendor differ
   End Enum

   ' order of the counts in a snapshot's summary line
   Private Shared ReadOnly SummaryOrder As Change() =
      {Change.NewDevice, Change.BackOnline, Change.WentOffline, Change.Changed}

   ' date and time in a file name: "NetScan 2026-12-23 1542", "...2026-12-23_15-42-10", ...
   Private Shared ReadOnly NameTimeRegex As New Regex("(\d{4})-(\d{2})-(\d{2})[ _T]*(\d{2})[-.:h]?(\d{2})(?:[-.:m]?(\d{2}))?")

   '-----------------------------------------------------------------------------------------------
   ' Construction

   Public Sub New()
      Me.New(Array.Empty(Of String)())
   End Sub

   ''' <param name="files">Full paths of the snapshot files to compare.</param>
   Public Sub New(files As IEnumerable(Of String))
      InitializeComponent()
      Me.Files = New List(Of String)(files)
   End Sub

   Private Sub frmReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      ShowInTaskbar = False

      ' lvReport
      lvReport.View = View.Details
      lvReport.Columns.Add("Status", 70, HorizontalAlignment.Left)
      'lvReport.Columns.Add("Date/Time", 150, HorizontalAlignment.Left)
      lvReport.Columns.Add("IP Address", 100, HorizontalAlignment.Left)
      lvReport.Columns.Add("Hostname", 150, HorizontalAlignment.Left)
      lvReport.Columns.Add("MAC Address", 120, HorizontalAlignment.Left)
      lvReport.Columns.Add("Vendor", 225, HorizontalAlignment.Left)
      lvReport.Columns.Add("Details", 200, HorizontalAlignment.Left)
      lvReport.FullRowSelect = True
      lvReport.ShowItemToolTips = True ' full text of cut-off cells (file names, vendors)
      boldFont = New Font(lvReport.Font, FontStyle.Bold)

      Dim snaps = LoadSnapshots()
      Text = $"{appName}: Snapshot Report ({snaps.Count} {If(snaps.Count = 1, "snapshot", "snapshots")})"
      BuildReport(snaps)

      ApplyTheme(Me) ' after the columns and rows are added: themed headers and row stripes
   End Sub

   Private Sub frmReport_Shown(sender As Object, e As EventArgs) Handles Me.Shown
      If loadErrors.Count > 0 Then
         MessageBox.Show(Me, "These files could not be read and were skipped:" & vbCrLf & vbCrLf & String.Join(vbCrLf, loadErrors),
                         Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
      End If
   End Sub

   Private Sub frmReport_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
      boldFont?.Dispose()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Step 3: open the files

   ''' <summary>Read every file; the ones that fail go to loadErrors. Sorted oldest first.</summary>
   Private Function LoadSnapshots() As List(Of Snapshot)
      Dim snaps As New List(Of Snapshot)()
      For Each fileName In Files.Distinct(StringComparer.OrdinalIgnoreCase)
         Try
            snaps.Add(ReadSnapshot(fileName))
         Catch ex As Exception
            loadErrors.Add($"{Path.GetFileName(fileName)}: {ex.Message}")
         End Try
      Next
      Return snaps.OrderBy(Function(s) s.Time).ThenBy(Function(s) s.FilePath, StringComparer.OrdinalIgnoreCase).ToList()
   End Function

   Private Shared Function ReadSnapshot(fileName As String) As Snapshot
      Dim snap As New Snapshot With {.FilePath = fileName}
      Dim nameTime As DateTime
      If TryTimeFromName(Path.GetFileNameWithoutExtension(fileName), nameTime) Then
         snap.Time = nameTime
         snap.TimeFromName = True
      Else
         snap.Time = File.GetLastWriteTime(fileName) ' kept when a file is copied (the creation time is not)
      End If

      ' delimiter: whichever of , and ; the header line has more of
      Dim headerLine As String
      Using reader As New StreamReader(fileName, True)
         headerLine = reader.ReadLine()
      End Using
      If String.IsNullOrWhiteSpace(headerLine) Then Throw New InvalidDataException("the file is empty.")
      Dim delimiter = If(headerLine.Count(Function(ch) ch = ";"c) > headerLine.Count(Function(ch) ch = ","c), ";", ",")

      Using parser As New TextFieldParser(fileName)
         parser.TextFieldType = FieldType.Delimited
         parser.SetDelimiters(delimiter)
         parser.HasFieldsEnclosedInQuotes = True
         parser.TrimWhiteSpace = True

         ' columns by header name: exports leave out hidden columns
         Dim header = parser.ReadFields()
         Dim col = Function(name As String) Array.FindIndex(header, Function(h) String.Equals(h, name, StringComparison.OrdinalIgnoreCase))
         Dim iStatus = col("Status"), iIp = col("IP Address"), iHost = col("Hostname"), iMac = col("MAC Address"), iVendor = col("Vendor")
         If iIp < 0 Then Throw New InvalidDataException("there is no ""IP Address"" column.")

         While Not parser.EndOfData
            Dim fields = parser.ReadFields()
            Dim ip = Field(fields, iIp)
            If String.IsNullOrEmpty(ip) Then Continue While
            snap.Devices(ip) = New DeviceRow With {
               .Ip = ip,
               .State = ParseState(Field(fields, iStatus)),
               .Hostname = Field(fields, iHost),
               .Mac = Field(fields, iMac),
               .Vendor = Field(fields, iVendor)}
         End While
      End Using
      Return snap
   End Function

   ''' <summary>Date and time from a file name such as "NetScan 2026-12-23 1542".</summary>
   Private Shared Function TryTimeFromName(name As String, ByRef result As DateTime) As Boolean
      Dim m = NameTimeRegex.Match(name)
      If Not m.Success Then Return False
      Try
         result = New DateTime(CInt(m.Groups(1).Value), CInt(m.Groups(2).Value), CInt(m.Groups(3).Value),
                               CInt(m.Groups(4).Value), CInt(m.Groups(5).Value),
                               If(m.Groups(6).Success, CInt(m.Groups(6).Value), 0))
         Return True
      Catch ex As ArgumentOutOfRangeException ' e.g. month 13: not a date
         Return False
      End Try
   End Function

   ''' <summary>The field at index i, Nothing if the column is missing.</summary>
   Private Shared Function Field(fields As String(), i As Integer) As String
      If fields Is Nothing OrElse i < 0 OrElse i >= fields.Length Then Return Nothing
      Return fields(i)
   End Function

   Private Shared Function ParseState(status As String) As DeviceState
      If String.Equals(status, "Online", StringComparison.OrdinalIgnoreCase) Then Return DeviceState.Online
      If String.Equals(status, "Offline", StringComparison.OrdinalIgnoreCase) Then Return DeviceState.Offline
      Return DeviceState.Unknown
   End Function

   '-----------------------------------------------------------------------------------------------
   ' Step 4: compare the files

   ''' <summary>The first snapshot in full, then for each next snapshot only what changed since the previous one.</summary>
   Private Sub BuildReport(snaps As List(Of Snapshot))
      lvReport.BeginUpdate()
      Try
         lvReport.Items.Clear()
         Dim everOnline As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) ' IPs online in any earlier snapshot
         Dim prev As Snapshot = Nothing

         For Each snap In snaps
            Dim rows As New List(Of ListViewItem)()
            Dim counts As New Dictionary(Of Change, Integer)()

            If prev Is Nothing Then
               For Each d In snap.Devices.Values.OrderBy(Function(x) IPToDWORD(x.Ip))
                  Dim kind = If(d.State = DeviceState.Online, Change.Online,
                             If(d.State = DeviceState.Offline, Change.Offline, Change.Unknown))
                  rows.Add(MakeRow(snap, d, kind, ""))
                  AddCount(counts, kind)
               Next
            Else
               CompareSnapshots(prev, snap, everOnline, rows, counts)
            End If

            'lvReport.Items.Add(MakeHeader(snap, prev Is Nothing, counts)) ' snapshot line: dropped, the times are in Details
            lvReport.Items.AddRange(rows.ToArray())

            For Each d In snap.Devices.Values
               If d.State = DeviceState.Online Then everOnline.Add(d.Ip)
            Next
            prev = snap
         Next
      Finally
         lvReport.EndUpdate()
      End Try
   End Sub

   Private Sub CompareSnapshots(prev As Snapshot, cur As Snapshot, everOnline As HashSet(Of String),
                                rows As List(Of ListViewItem), counts As Dictionary(Of Change, Integer))
      ' MAC -> IP of the online devices, to see a device that moved to another IP
      Dim prevByMac = MacIndex(prev)
      Dim curByMac = MacIndex(cur)

      Dim ips = prev.Devices.Keys.Union(cur.Devices.Keys, StringComparer.OrdinalIgnoreCase)
      For Each ip In ips.OrderBy(Function(x) IPToDWORD(x))
         Dim p As DeviceRow = Nothing
         Dim c As DeviceRow = Nothing
         prev.Devices.TryGetValue(ip, p)
         cur.Devices.TryGetValue(ip, c)
         Dim wasOnline = p IsNot Nothing AndAlso p.State = DeviceState.Online
         Dim isOnline = c IsNot Nothing AndAlso c.State = DeviceState.Online
         Dim kind As Change = Change.Changed
         Dim details As String = ""

         If isOnline Then
            If Not everOnline.Contains(ip) Then
               kind = Change.NewDevice
            ElseIf Not wasOnline Then
               kind = Change.BackOnline
            Else
               details = Differences(p, c)
               If details = "" Then Continue For ' unchanged: not shown
               kind = Change.Changed
            End If
            Dim oldIp As String = Nothing
            If kind <> Change.Changed AndAlso IsKnown(c.Mac) AndAlso prevByMac.TryGetValue(c.Mac, oldIp) AndAlso
               Not String.Equals(oldIp, ip, StringComparison.OrdinalIgnoreCase) Then
               details = $"moved from {oldIp}"
            End If
            rows.Add(MakeRow(cur, c, kind, details))

         ElseIf wasOnline Then
            ' online before; now offline, or missing from this snapshot: both count as offline
            kind = Change.WentOffline
            Dim newIp As String = Nothing
            If IsKnown(p.Mac) AndAlso curByMac.TryGetValue(p.Mac, newIp) AndAlso
               Not String.Equals(newIp, ip, StringComparison.OrdinalIgnoreCase) Then
               details = $"moved to {newIp}"
            End If
            rows.Add(MakeRow(cur, p, kind, details)) ' p: the last known hostname / MAC / vendor

         Else
            Continue For ' offline or unknown in both: nothing to report
         End If
         AddCount(counts, kind)
      Next
   End Sub

   ''' <summary>"MAC was ..., hostname was ..." for an IP online in both snapshots; "" if nothing differs.
   ''' Only values present in both files are compared (empty / Unknown = not known).</summary>
   Private Shared Function Differences(p As DeviceRow, c As DeviceRow) As String
      Dim diffs As New List(Of String)()
      If IsKnown(p.Mac) AndAlso IsKnown(c.Mac) AndAlso Not String.Equals(p.Mac, c.Mac, StringComparison.OrdinalIgnoreCase) Then
         diffs.Add($"MAC was {p.Mac}")
      End If
      If IsKnown(p.Hostname) AndAlso IsKnown(c.Hostname) AndAlso Not String.Equals(p.Hostname, c.Hostname, StringComparison.OrdinalIgnoreCase) Then
         diffs.Add($"hostname was {p.Hostname}")
      End If
      ' the vendor follows the MAC: only worth showing when the MAC itself can't be compared
      If diffs.Count = 0 AndAlso IsKnown(p.Vendor) AndAlso IsKnown(c.Vendor) AndAlso Not String.Equals(p.Vendor, c.Vendor, StringComparison.OrdinalIgnoreCase) Then
         diffs.Add($"vendor was {p.Vendor}")
      End If
      Return String.Join(", ", diffs)
   End Function

   Private Shared Function MacIndex(snap As Snapshot) As Dictionary(Of String, String)
      Dim index As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
      For Each d In snap.Devices.Values
         If d.State = DeviceState.Online AndAlso IsKnown(d.Mac) AndAlso Not index.ContainsKey(d.Mac) Then index(d.Mac) = d.Ip
      Next
      Return index
   End Function

   Private Shared Function IsKnown(value As String) As Boolean
      Return Not String.IsNullOrEmpty(value) AndAlso Not String.Equals(value, "Unknown", StringComparison.OrdinalIgnoreCase)
   End Function

   Private Shared Sub AddCount(counts As Dictionary(Of Change, Integer), kind As Change)
      Dim n As Integer
      counts.TryGetValue(kind, n)
      counts(kind) = n + 1
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Report rows

   ''' <summary>Bold line above each snapshot's rows: file name, summary and (in Details) the time.</summary>
   Private Function MakeHeader(snap As Snapshot, isFirst As Boolean, counts As Dictionary(Of Change, Integer)) As ListViewItem
      Dim summary As String
      If isFirst Then
         Dim online As Integer
         counts.TryGetValue(Change.Online, online)
         summary = $"{snap.Devices.Count} devices, {online} online"
      Else
         Dim parts = SummaryOrder.Where(Function(k) counts.ContainsKey(k)).
                                  Select(Function(k) $"{counts(k)} {ChangeText(k).ToLowerInvariant()}").ToList()
         summary = If(parts.Count = 0, "no changes", String.Join(", ", parts))
      End If

      ' columns: Status | IP Address | Hostname | MAC Address | Vendor | Details
      Dim item As New ListViewItem("Snapshot")
      item.SubItems.Add(Path.GetFileName(snap.FilePath))
      item.SubItems.Add(summary)
      item.SubItems.Add("")
      item.SubItems.Add("")
      item.SubItems.Add(FormatTime(snap.Time) & If(snap.TimeFromName, "", " (file's last-write date)"))
      item.Font = boldFont
      item.ForeColor = CurrentTheme.Text
      Return item
   End Function

   ''' <param name="note">Extra detail ("MAC was ...", "moved from ..."), "" for none.</param>
   Private Function MakeRow(snap As Snapshot, d As DeviceRow, kind As Change, note As String) As ListViewItem
      Dim item As New ListViewItem(ChangeText(kind))
      item.SubItems.Add(d.Ip)
      item.SubItems.Add(If(d.Hostname, ""))
      item.SubItems.Add(If(d.Mac, ""))
      item.SubItems.Add(If(d.Vendor, ""))
      item.SubItems.Add(DetailText(kind, snap.Time, note))
      item.ForeColor = ChangeColor(kind)
      Return item
   End Function

   ''' <summary>"Online on 2026-12-20 09:00", "Online (New) on ...: moved from ...", "Changed on ...: MAC was ..."</summary>
   Private Shared Function DetailText(kind As Change, time As DateTime, note As String) As String
      Dim what As String
      Select Case kind
         Case Change.Online : what = "Online"
         Case Change.NewDevice : what = "Online (New)"
         Case Change.BackOnline : what = "Online again"
         Case Change.Offline, Change.WentOffline : what = "Offline"
         Case Change.Changed : what = "Changed"
         Case Else : what = "Not scanned" ' Unknown: Skipped/Pending in the first snapshot
      End Select
      Dim text = $"{what} on {FormatTime(time)}"
      Return If(String.IsNullOrEmpty(note), text, $"{text}: {note}")
   End Function

   ''' <summary>"2026-12-20 09:00", with seconds only when the time has them.</summary>
   Private Shared Function FormatTime(t As DateTime) As String
      Return t.ToString(If(t.Second = 0, "yyyy-MM-dd HH:mm", "yyyy-MM-dd HH:mm:ss"))
   End Function

   Private Shared Function ChangeText(kind As Change) As String
      Select Case kind
         Case Change.Online : Return "Online"
         Case Change.Offline : Return "Offline"
         Case Change.NewDevice : Return "New"
         Case Change.BackOnline : Return "Back online"
         Case Change.WentOffline : Return "Offline"
         Case Change.Changed : Return "Changed"
         Case Else : Return "Not scanned" ' Unknown: Skipped/Pending in the first snapshot
      End Select
   End Function

   ''' <summary>Text color per change (Windows status colors, a lighter shade for the dark theme).</summary>
   Private Shared Function ChangeColor(kind As Change) As Color
      Dim t = CurrentTheme
      Select Case kind
         Case Change.NewDevice : Return If(t.IsDark, Color.FromArgb(108, 203, 95), Color.FromArgb(16, 124, 16))
         Case Change.BackOnline : Return If(t.IsDark, Color.FromArgb(96, 205, 255), Color.FromArgb(0, 95, 184))
         Case Change.WentOffline : Return If(t.IsDark, Color.FromArgb(255, 153, 164), Color.FromArgb(196, 43, 28))
         Case Change.Changed : Return If(t.IsDark, Color.FromArgb(252, 185, 0), Color.FromArgb(157, 93, 0))
         Case Change.Online : Return t.Text
         Case Else : Return t.TextSecondary ' Offline, Unknown (first snapshot)
      End Select
   End Function

End Class
