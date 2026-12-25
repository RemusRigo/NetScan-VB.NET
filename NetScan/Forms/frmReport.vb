'--------------------------------------------------------------------------------------------------
' NetScan: frmReport.vb: Snapshot report (compares snapshot .csv files, oldest first)
'    © 2026 Remus Rigo
'       v1.2.20261225
'--------------------------------------------------------------------------------------------------

Imports System.IO

Public Class frmReport

   Public ReadOnly Property Files As List(Of String)

   '-----------------------------------------------------------------------------------------------
   ' Constructor
   Public Sub New()
      Me.New(Array.Empty(Of String)())
   End Sub

   ''' <param name="files">Full paths of the snapshot files to compare.</param>
   Public Sub New(files As IEnumerable(Of String))
      InitializeComponent()
      Me.Files = New List(Of String)(files)
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' frmReport: Load
   Private Sub frmReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load

      ' icon: loaded from the exe (no binary resources in the .resx, needed for net48)
      Me.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath)

      ShowInTaskbar = False

      ' toolbar glyphs
      tsbtnSave.Text = "Save" ' SetGlyph keeps it as the accessible name
      tsbtnSave.ToolTipText = "Save the report to a .csv file"
      SetGlyph(tsbtnSave, GlyphSave)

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

      Dim snaps = LoadSnapshots(Files)
      Text = $"{appName}: Snapshot Report ({snaps.Count} {If(snaps.Count = 1, "snapshot", "snapshots")})"
      BuildReport(snaps)

      ApplyTheme(Me) ' after the columns and rows are added: themed headers and row stripes
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' frmReport: Shown
   Private Sub frmReport_Shown(sender As Object, e As EventArgs) Handles Me.Shown
      If loadErrors.Count > 0 Then
         MessageBox.Show(Me, "These files could not be read and were skipped:" & vbCrLf & vbCrLf & String.Join(vbCrLf, loadErrors),
                         Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
      End If
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' frmReport: FormClosed
   Private Sub frmReport_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
      boldFont?.Dispose()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' tsbtnSave: OnClick (save the report, with a header row, by default to <app folder>\Reports)
   Private Sub tsbtnSave_Click(sender As Object, e As EventArgs) Handles tsbtnSave.Click
      If lvReport.Items.Count = 0 Then
         MessageBox.Show(Me, "The report is empty, there is nothing to save.", appTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
         Exit Sub
      End If

      Try
         Directory.CreateDirectory(reportsDir) ' does nothing if it already exists
         Using dlgSave As New SaveFileDialog()
            dlgSave.Title = "Save Report"
            dlgSave.Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*"
            dlgSave.DefaultExt = "csv"
            dlgSave.InitialDirectory = reportsDir
            dlgSave.FileName = $"Report {DateTime.Now:yyyy-MM-dd HHmm}.csv"
            dlgSave.RestoreDirectory = True
            If dlgSave.ShowDialog(Me) <> DialogResult.OK Then Exit Sub
            ExportToCsv(lvReport, dlgSave.FileName)
         End Using
      Catch ex As Exception
         MessageBox.Show(Me, "Error saving the report: " & ex.Message, appTitle, MessageBoxButtons.OK, MessageBoxIcon.Error)
      End Try
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' BuildReport: fill the ListView with:
   ' the first snapshot in full, then for each next snapshot only what changed since the previous one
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

End Class
