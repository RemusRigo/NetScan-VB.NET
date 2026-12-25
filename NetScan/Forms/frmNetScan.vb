'--------------------------------------------------------------------------------------------------
' NetScan: frmNetScan.vb: Main form
'    © 2026 Remus Rigo
'       v1.2.20261225
'--------------------------------------------------------------------------------------------------

Imports System.IO
Imports System.Net
Imports System.Net.NetworkInformation
Imports System.Net.Sockets
Imports System.Threading
Imports NetScan.API

Public Class frmNetScan

   Private Const SYSMENU_ABOUT_ID As UInteger = 1000

   ' Theme switch (right side of the toolbar)
   Private WithEvents tsBtnTheme As ToolStripButton

   ' Percent ProgressBar
   Private pbLoad As rrProgressBar
   Private itemsMin As Integer
   Private itemsMax As Integer

   ' Hide/Show columns
   Private hideOffline As Boolean = False
   Private hideMAC As Boolean = False
   Private hideHostname As Boolean = False
   Private hideVendor As Boolean = False

   ' Task specific data
   Private bkTask As Task
   Private isScanning As Boolean = False
   Private appExit As Boolean = False

   ' Pause/Stop scan
   Private scanCTS As CancellationTokenSource
   Private pauseGate As New ManualResetEventSlim(True) ' set = running, reset = paused
   Private pbBarColor As Color
   Private ReadOnly pbPausedColor As Color = Color.FromArgb(255, 185, 0)

   ' Auto snapshots: scan every numUpDownMinutes minutes and save each scan to a .csv file
   Private WithEvents tmrAutoSnap As New System.Windows.Forms.Timer()
   Private autoSnapName As String             ' file name without date and extension, read when the button is pressed
   Private saveThisScan As Boolean = False    ' save the running scan when it completes
   Private nextSnapTime As DateTime           ' next tick of tmrAutoSnap, shown in lblSnapInfo

   ' Search: every scanned item lives here; lvDevices shows only the ones matching tsTxtBoxSearch
   Private ReadOnly allItems As New List(Of ListViewItem)()

   ' Column filters: one TextBox per column, in lvDevices' header below the column titles
   Private filterRow As ListViewFilterRow
   Private ReadOnly filterTips As New ToolTip()

   '-----------------------------------------------------------------------------------------------
   ' OnHandleCreated: add About menu item
   Protected Overrides Sub OnHandleCreated(e As EventArgs)
      MyBase.OnHandleCreated(e)
      Dim hSysMenu As IntPtr = GetSystemMenu(Me.Handle, False)
      ' Add a separator and then your custom item
      AppendMenu(hSysMenu, MF_SEPARATOR, 0, String.Empty)
      AppendMenu(hSysMenu, MF_STRING, SYSMENU_ABOUT_ID, "About...")
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' WndProc: open About DialogBox
   Protected Overrides Sub WndProc(ByRef m As Message)
      MyBase.WndProc(m)
      If m.Msg = WM_SYSCOMMAND Then
         If CUInt(m.WParam) = SYSMENU_ABOUT_ID Then
            ApplyTheme(frmAbout) ' the theme may have changed since it was last shown
            frmAbout.ShowDialog()
         End If
      End If
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' frmNetScan: OnLoad
   Private Sub frmNetScan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      Me.Text = appTitle

      ' icon: loaded from the exe (no binary resources in the .resx, needed for net48)
      Me.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath)

      ' groupbox glyphs
      grpBoxIPRange.Text = GlyphGlobe & " IP Range"
      grpBoxAutoSnaphot.Text = GlyphTimer & " Auto Snapshots"

      ' toolbar glyphs (tooltips come from the form designer)
      SetGlyph(tsBtnScan, GlyphPlay)
      SetGlyph(tsBtnPause, GlyphPause)
      SetGlyph(tsBtnStop, GlyphStop)
      SetGlyph(tsBtnHideOffline, GlyphGlobe)
      SetGlyph(tsBtnHideHostname, GlyphMonitor)
      SetGlyph(tsBtnHideMAC, GlyphEthernet)
      SetGlyph(tsBtnHideVendor, GlyphShop)
      tsBtnExport.ToolTipText = "Export the shown devices to a .csv file"
      SetGlyph(tsBtnExport, GlyphSave)
      tsBtnReport.ToolTipText = "Compare snapshots"
      SetGlyph(tsBtnReport, GlyphReport)
      txbtnAutoSnap.ToolTipText = "Automatic snapshots"
      SetGlyph(txbtnAutoSnap, GlyphTimer)

      ' IP range buttons (smaller than the main toolbar)
      SetGlyph(tsBtnIPRescan, GlyphRefresh, 11, 28, 25)
      SetGlyph(tsBtnIPLoadPreset, GlyphOpen, 11, 28, 25)
      SetGlyph(tsBtnIPSavePreset, GlyphSave, 11, 28, 25)

      ' auto snapshots: 1 minute to 24 hours
      numUpDownMinutes.Maximum = 1440
      If numUpDownMinutes.Value < 1 Then numUpDownMinutes.Value = 10
      numUpDownMinutes.Minimum = 1
      If txtBoxSnapFileName.Text.Trim() = "" Then txtBoxSnapFileName.Text = appName

      ' build ListView
      lvDevices.View = View.Details
      lvDevices.CheckBoxes = True
      lvDevices.FullRowSelect = True
      lvDevices.Columns.Add("Status", 80, HorizontalAlignment.Left)
      lvDevices.Columns.Add("IP Address", 100, HorizontalAlignment.Left)
      lvDevices.Columns.Add("Hostname", 120, HorizontalAlignment.Left)
      lvDevices.Columns.Add("MAC Address", 120, HorizontalAlignment.Left)
      lvDevices.Columns.Add("Vendor", 225, HorizontalAlignment.Left)
      lvDevices.Columns.Add("TTL", 35, HorizontalAlignment.Left)
      lvDevices.Columns.Add("Type", 250, HorizontalAlignment.Left)
      ' column filters (after the columns, before ApplyTheme so the boxes get themed with the form)
      filterRow = New ListViewFilterRow(lvDevices, filterTips)
      AddHandler filterRow.FilterChanged, Sub() ApplySearchFilter()

      ' add ListView ContextMenuStrip (right-click menu)
      Dim mnuLV As New ContextMenuStrip()

      Dim mnuLV_Copy As New ToolStripMenuItem("Copy")
      mnuLV_Copy.DropDownItems.Add("Copy selected rows to clipboard", Nothing, Sub() CopyRows(lvDevices.SelectedItems.Cast(Of ListViewItem)(), "selected"))
      mnuLV_Copy.DropDownItems.Add("Copy checked rows to clipboard", Nothing, Sub() CopyRows(lvDevices.Items.Cast(Of ListViewItem)().Where(Function(i) i.Checked), "checked"))

      Dim mnuLV_Select As New ToolStripMenuItem("Select")
      mnuLV_Select.DropDownItems.Add("All", Nothing, Sub() SelectRows(lvDevices, ActionType.Selected, True))
      mnuLV_Select.DropDownItems.Add("None", Nothing, Sub() SelectRows(lvDevices, ActionType.Selected, False))

      Dim mnuLV_Check As New ToolStripMenuItem("Check")
      mnuLV_Check.DropDownItems.Add("All", Nothing, Sub() SelectRows(lvDevices, ActionType.Checked, True))
      mnuLV_Check.DropDownItems.Add("None", Nothing, Sub() SelectRows(lvDevices, ActionType.Checked, False))

      mnuLV.Items.Add(mnuLV_Copy)
      mnuLV.Items.Add(mnuLV_Select)
      mnuLV.Items.Add(mnuLV_Check)
      lvDevices.ContextMenuStrip = mnuLV

      ' build ProgressBar
      pbLoad = New rrProgressBar()
      pbLoad.Dock = DockStyle.None
      pbLoad.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
      pbLoad.Location = New Point(3, Me.ClientSize.Height - pbLoad.Height - 5)
      pbLoad.Size = New Size(Me.ClientSize.Width - 10, 20)
      Me.Controls.Add(pbLoad)
      pbBarColor = pbLoad.BarColor ' Color.Empty = theme accent

      SetScanState(False)

      ' search box: placeholder text (TextBox.PlaceholderText does not exist on net48)
      tsTxtBoxSearch.ToolTipText = "Search all columns (Esc to clear)"
      tsTxtBoxSearch.AccessibleName = "Search devices"
      SetCueBanner(tsTxtBoxSearch.TextBox, "Search...")

      ' Load settings (NetScan.cfg): theme, IP range and auto snapshots
      cfg.LoadSettings()

      ' auto snapshots: the saved file name and minutes, else the defaults set above
      If Not String.IsNullOrWhiteSpace(cfg.SnapFileName) Then txtBoxSnapFileName.Text = cfg.SnapFileName
      If cfg.SnapMinutes > 0 Then numUpDownMinutes.Value = Math.Min(cfg.SnapMinutes, numUpDownMinutes.Maximum)

      ' Theme: saved choice, else the Windows app theme
      SetTheme(Theme.FromName(cfg.Theme))
      tsBtnTheme = New ToolStripButton() With {.Alignment = ToolStripItemAlignment.Right}
      SetGlyph(tsBtnTheme, "")
      tsBtn.GripStyle = ToolStripGripStyle.Hidden
      tsBtn.Items.Add(tsBtnTheme)
      UpdateThemeButton()
      AddHandler ThemeChanged, AddressOf OnThemeChanged
      ApplyTheme(Me)

      ' IP range: the saved one (NetScan.cfg, loaded above with the theme), else the local networks
      Dim exePath = Application.ExecutablePath
      If Not String.IsNullOrWhiteSpace(cfg.IPRange) Then
         SetRangeText(cfg.IPRange)
      Else
         ScanLocalIP()
      End If
      UpdateRangeInfo() ' after ApplyTheme, which resets the label colors
      UpdateSnapInfo()

      ' Load OIU file
      Dim csvFile As String = Path.Combine(Path.GetDirectoryName(exePath), "oui.csv")
      Dim ouiCount As Integer
      If File.Exists(csvFile) Then
         ouiCount = LoadExternalOuiTable()
      Else
         ouiCount = LoadInternalOuiTable()
      End If

      If ouiCount > 0 Then Me.Text = appTitle & " [" & ouiCount & " OUI items found]"

      If Not System.IO.Directory.Exists(presetsDir) Then System.IO.Directory.CreateDirectory(presetsDir)
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' frmNetScan: OnFormClosing
   Private Sub frmNetScan_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
      StopAutoSnap() ' no new scan while closing

      ' save settings
      cfg.IPRange = txtBoxIPRange.Text
      cfg.SnapFileName = txtBoxSnapFileName.Text.Trim()
      cfg.SnapMinutes = CInt(numUpDownMinutes.Value)
      cfg.SaveSettings()

      If Not isScanning Then Return

      e.Cancel = True
      appExit = True ' signal background loop to stop
      scanCTS?.Cancel() ' also releases workers waiting on pause

      If bkTask IsNot Nothing Then
         ' Application.DoEvents keeps the UI responsive during the brief wait,
         ' mirroring the original's Application.ProcessMessages loop.
         While isScanning
            Application.DoEvents()
            Thread.Sleep(10)
         End While
      End If

      Close() ' now safe — isScanning is False
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' frmNetScan: OnFormClosed
   Private Sub frmNetScan_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
      RemoveHandler ThemeChanged, AddressOf OnThemeChanged
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' tsBtnScan: OnClick
   Private Sub tsBtnScan_Click(sender As Object, e As EventArgs) Handles tsBtnScan.Click
      If isScanning Then Exit Sub
      Dim ranges As New List(Of ParsedRange)()
      Dim badLine As Integer
      If Not ParseMultipleRanges(txtBoxIPRange.Text, ranges, badLine) Then
         MessageBox.Show(Me, InvalidRangeText(badLine) & ".", appTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
         txtBoxIPRange.Focus()
         Exit Sub
      End If
      ScanRanges(ranges)
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' tsBtnPause: OnClick (toggles Pause / Resume)
   Private Sub tsBtnPause_Click(sender As Object, e As EventArgs) Handles tsBtnPause.Click
      If Not isScanning Then Exit Sub
      If pauseGate.IsSet Then
         pauseGate.Reset()
         tsBtnPause.Checked = True
         pbLoad.BarColor = pbPausedColor
         Me.Text = $"{appTitle}: Paused ({pbLoad.Value}/{pbLoad.Maximum})"
      Else
         pauseGate.Set()
         tsBtnPause.Checked = False
         pbLoad.BarColor = pbBarColor
         Me.Text = $"{appTitle}: Scanning {pbLoad.Maximum} devices..."
      End If
      pbLoad.Invalidate()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' tsBtnStop: OnClick
   Private Sub tsBtnStop_Click(sender As Object, e As EventArgs) Handles tsBtnStop.Click
      If Not isScanning Then Exit Sub
      tsBtnPause.Enabled = False
      tsBtnStop.Enabled = False
      Me.Text = $"{appTitle}: Stopping..."
      scanCTS.Cancel() ' in-flight pings finish, no new ones start
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' tsBtnHideOffline: OnClick
   Private Sub tsBtnHideOffline_Click(sender As Object, e As EventArgs) Handles tsBtnHideOffline.Click
      hideOffline = tsBtnHideOffline.Checked
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' tsBtnHideHostname: OnClick
   Private Sub tsBtnHideHostname_Click(sender As Object, e As EventArgs) Handles tsBtnHideHostname.Click
      hideHostname = tsBtnHideHostname.Checked
      If hideHostname Then
         lvDevices.Columns(2).Width = 0
      Else
         lvDevices.Columns(2).Width = 120
      End If
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' tsBtnHideMAC: OnClick
   Private Sub tsBtnHideMAC_Click(sender As Object, e As EventArgs) Handles tsBtnHideMAC.Click
      hideMAC = tsBtnHideMAC.Checked
      If hideMAC Then
         lvDevices.Columns(3).Width = 0
      Else
         lvDevices.Columns(3).Width = 120
      End If
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' tsBtnHideVendor: OnClick
   Private Sub tsBtnHideVendor_Click(sender As Object, e As EventArgs) Handles tsBtnHideVendor.Click
      hideVendor = tsBtnHideVendor.Checked
      If hideVendor Then
         lvDevices.Columns(4).Width = 0
      Else
         lvDevices.Columns(4).Width = 225
      End If
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' tsBtnExport: OnClick (export the devices shown in lvDevices to <app folder>\Snapshots)
   Private Sub tsBtnExport_Click(sender As Object, e As EventArgs) Handles tsBtnExport.Click
      If lvDevices.Items.Count = 0 Then
         MessageBox.Show(Me, "There are no devices to export.", appTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
         Exit Sub
      End If

      Try
         Directory.CreateDirectory(snapshotsDir) ' does nothing if it already exists
         Using dlgSave As New SaveFileDialog()
            dlgSave.Title = "Export Devices"
            dlgSave.Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*"
            dlgSave.DefaultExt = "csv"
            dlgSave.InitialDirectory = snapshotsDir
            dlgSave.FileName = $"NetScan {DateTime.Now:yyyy-MM-dd HHmm}"
            dlgSave.RestoreDirectory = True
            If dlgSave.ShowDialog(Me) <> DialogResult.OK Then Exit Sub
            If isScanning Then ' an auto snapshot scan started while the dialog was open
               MessageBox.Show(Me, "A scan is running. Export again when it is complete.", appTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
               Exit Sub
            End If
            ExportToCsv(lvDevices, dlgSave.FileName)
         End Using
         Me.Text = $"{appTitle}: {lvDevices.Items.Count} devices exported"
      Catch ex As Exception
         MessageBox.Show(Me, "Error exporting devices: " & ex.Message, appTitle, MessageBoxButtons.OK, MessageBoxIcon.Error)
      End Try
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' txbtnAutoSnap: OnClick (pressed = scan now and then every numUpDownMinutes minutes, saving each scan)
   ' Pressed again: no new scans; a running auto scan is still completed and saved
   Private Sub txbtnAutoSnap_Click(sender As Object, e As EventArgs) Handles txbtnAutoSnap.Click
      If txbtnAutoSnap.Checked Then StopAutoSnap() Else StartAutoSnap()
   End Sub

   Private Sub StartAutoSnap()
      Dim name = SnapBaseName()
      If name = "" Then
         MessageBox.Show(Me, "Enter a valid file name for the snapshots (without a folder).", appTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
         txtBoxSnapFileName.Focus()
         Exit Sub
      End If

      autoSnapName = name
      tmrAutoSnap.Interval = CInt(numUpDownMinutes.Value) * 60 * 1000
      nextSnapTime = DateTime.Now.AddMilliseconds(tmrAutoSnap.Interval)
      SetAutoSnapState(True)
      If isScanning Then
         saveThisScan = True ' the running scan becomes the first snapshot
      Else
         AutoSnapScan()
      End If
   End Sub

   Private Sub StopAutoSnap()
      SetAutoSnapState(False) ' saveThisScan is kept: the running scan is still saved
   End Sub

   Private Sub SetAutoSnapState(active As Boolean)
      tmrAutoSnap.Enabled = active
      txbtnAutoSnap.Checked = active
      txtBoxSnapFileName.Enabled = Not active
      numUpDownMinutes.Enabled = Not active
      UpdateSnapInfo()
   End Sub

   ''' <summary>The snapshot file name without ".csv", or "" if it is not a valid file name.</summary>
   Private Function SnapBaseName() As String
      Dim name = txtBoxSnapFileName.Text.Trim()
      If name.EndsWith(".csv", StringComparison.OrdinalIgnoreCase) Then name = name.Substring(0, name.Length - 4).Trim()
      Return If(name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0, "", name)
   End Function

   ''' <summary>Line under the snapshot settings: the next scan while active, else how the files will be named.</summary>
   Private Sub UpdateSnapInfo()
      Dim name = SnapBaseName()
      Dim isActive = txbtnAutoSnap.Checked
      If isActive Then
         lblSnapInfo.Text = $"Active, next scan at {nextSnapTime:HH:mm}"
      ElseIf name = "" Then
         lblSnapInfo.Text = "Not a valid file name"
      Else
         lblSnapInfo.Text = $"Saved as:{vbCrLf}{name} yyyy-MM-dd HHmm.csv"
      End If
      lblSnapInfo.ForeColor = If(isActive, CurrentTheme.Accent, If(name = "", CurrentTheme.ErrorText, CurrentTheme.TextSecondary))
   End Sub

   Private Sub txtBoxSnapFileName_TextChanged(sender As Object, e As EventArgs) Handles txtBoxSnapFileName.TextChanged
      UpdateSnapInfo()
   End Sub

   Private Sub tmrAutoSnap_Tick(sender As Object, e As EventArgs) Handles tmrAutoSnap.Tick
      nextSnapTime = DateTime.Now.AddMilliseconds(tmrAutoSnap.Interval)
      UpdateSnapInfo()
      If Not isScanning Then AutoSnapScan() ' the previous scan is still running (or paused): skip this one
   End Sub

   Private Sub AutoSnapScan()
      Dim ranges As New List(Of ParsedRange)()
      Dim badLine As Integer
      If Not ParseMultipleRanges(txtBoxIPRange.Text, ranges, badLine) Then
         StopAutoSnap()
         MessageBox.Show(Me, InvalidRangeText(badLine) & ": auto snapshots stopped.", appTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning)
         Exit Sub
      End If
      saveThisScan = True
      ScanRanges(ranges)
   End Sub

   ''' <summary>Save all scanned devices (also the ones hidden by a filter) to "Snapshots\<name> yyyy-MM-dd HHmm.csv".
   ''' The date in the name keeps every snapshot, and the report sorts by it.</summary>
   Private Sub SaveAutoSnap()
      Try
         Directory.CreateDirectory(snapshotsDir) ' does nothing if it already exists
         Dim now = DateTime.Now
         Dim fileName = Path.Combine(snapshotsDir, $"{autoSnapName} {now:yyyy-MM-dd HHmm}.csv")
         If File.Exists(fileName) Then fileName = Path.Combine(snapshotsDir, $"{autoSnapName} {now:yyyy-MM-dd HHmmss}.csv")
         ExportToCsv(lvDevices, fileName, allItems)
         Me.Text &= $", saved to {Path.GetFileName(fileName)}"
      Catch ex As Exception
         StopAutoSnap() ' before the message: no more scans that can't be saved
         MessageBox.Show(Me, "Error saving the snapshot, auto snapshots stopped: " & ex.Message, appTitle, MessageBoxButtons.OK, MessageBoxIcon.Error)
      End Try
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' CopyRows: copy rows of lvDevices to the clipboard (used by the right-click menu)
   ' Tab-separated, visible columns only, no header line: pastes into Excel as cells
   ' kind: "selected" or "checked", for the message when there are no rows
   Private Sub CopyRows(rows As IEnumerable(Of ListViewItem), kind As String)
      Dim items = rows.ToList()
      If items.Count = 0 Then
         MessageBox.Show(Me, $"There are no {kind} devices to copy.", appTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
         Exit Sub
      End If

      ' only the columns that are not hidden (the Hide buttons set Width = 0)
      Dim cols = lvDevices.Columns.Cast(Of ColumnHeader)().Where(Function(c) c.Width > 0).ToList()
      Dim lines = items.Select(Function(item) String.Join(vbTab, cols.Select(Function(c) If(c.Index < item.SubItems.Count, item.SubItems(c.Index).Text, ""))))

      Try
         Clipboard.SetText(String.Join(vbCrLf, lines))
         If Not isScanning Then Me.Text = $"{appTitle}: {items.Count} devices copied" ' the scan shows its progress in the title
      Catch ex As Exception ' the clipboard can be locked by another program
         MessageBox.Show(Me, "Error copying devices: " & ex.Message, appTitle, MessageBoxButtons.OK, MessageBoxIcon.Error)
      End Try
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' tsBtnReport: OnClick (choose the snapshots to compare, then open the report)
   Private Sub tsBtnReport_Click(sender As Object, e As EventArgs) Handles tsBtnReport.Click
      Dim files As String()
      Try
         Directory.CreateDirectory(snapshotsDir) ' so the dialog can start there
      Catch
         ' not writable: the dialog falls back to another folder
      End Try
      Using dlgOpen As New OpenFileDialog()
         dlgOpen.Title = "Select Snapshots to Compare"
         dlgOpen.Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*"
         dlgOpen.Multiselect = True
         dlgOpen.InitialDirectory = snapshotsDir
         dlgOpen.RestoreDirectory = True
         If dlgOpen.ShowDialog(Me) <> DialogResult.OK Then Exit Sub
         files = dlgOpen.FileNames
      End Using

      Using frm As New frmReport(files)
         frm.StartPosition = FormStartPosition.CenterParent
         frm.ShowDialog(Me)
      End Using
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' tsBtnTheme: OnClick (switches between light and dark theme)
   Private Sub tsBtnTheme_Click(sender As Object, e As EventArgs) Handles tsBtnTheme.Click
      Dim newTheme As Theme = If(CurrentTheme.IsDark, Theme.Light, Theme.Dark)
      cfg.Theme = newTheme.Name ' saved with the other settings on close
      SetTheme(newTheme)
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' OnThemeChanged: update the theme button and apply the new theme to the form
   Private Sub OnThemeChanged(sender As Object, e As EventArgs)
      UpdateThemeButton()
      ApplyTheme(Me)
      UpdateRangeInfo() ' ApplyTheme resets the label colors
      UpdateSnapInfo()
   End Sub


   '-----------------------------------------------------------------------------------------------
   ' Search: the toolbar box (any column) AND the column filter boxes (that column), case-insensitive

   Private Function CurrentFilter() As SearchFilter
      Dim columns As String() = If(filterRow Is Nothing, Array.Empty(Of String)(), filterRow.Boxes.Select(Function(tb) tb.Text.Trim()).ToArray())
      Return New SearchFilter(tsTxtBoxSearch.Text.Trim(), columns)
   End Function

   ''' <summary>Rebuild lvDevices from allItems, keeping only the items that match the search and column filters.</summary>
   Private Sub ApplySearchFilter()
      Dim filter = CurrentFilter()
      lvDevices.BeginUpdate()
      Try
         lvDevices.Items.Clear()
         lvDevices.Items.AddRange(allItems.Where(Function(i) filter.Matches(i)).ToArray())
         ApplyRowColors(lvDevices)
      Finally
         lvDevices.EndUpdate()
      End Try
   End Sub

   ''' <summary>After a scan updates an item: show or hide it if it now (un)matches the filters.</summary>
   Private Sub RefreshSearchMatch(item As ListViewItem)
      Dim filter = CurrentFilter()
      If filter.IsEmpty Then Return ' no filter: every item is already shown
      Dim isShown = item.ListView IsNot Nothing
      Dim shouldShow = filter.Matches(item)
      If shouldShow = isShown Then Return
      If shouldShow Then
         ApplySearchFilter() ' re-insert at its original position
      Else
         lvDevices.Items.Remove(item)
         ApplyRowColors(lvDevices)
      End If
   End Sub

   Private Sub tsTxtBoxSearch_TextChanged(sender As Object, e As EventArgs) Handles tsTxtBoxSearch.TextChanged
      ApplySearchFilter()
   End Sub

   Private Sub tsTxtBoxSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles tsTxtBoxSearch.KeyDown
      HandleSearchKeys(tsTxtBoxSearch.TextBox, e)
   End Sub

   ''' <summary>Esc clears a search/filter box; Enter is swallowed (no beep, filtering is live).</summary>
   Private Sub HandleSearchKeys(tb As TextBox, e As KeyEventArgs)
      If e.KeyCode = Keys.Escape OrElse e.KeyCode = Keys.Enter Then
         If e.KeyCode = Keys.Escape Then tb.Clear()
         e.Handled = True
         e.SuppressKeyPress = True
      End If
   End Sub

   ''' <summary>Grey placeholder text in an empty TextBox (TextBox.PlaceholderText does not exist on net48).
   ''' Set again whenever the handle is re-created.</summary>
   Private Sub SetCueBanner(tb As TextBox, text As String)
      AddHandler tb.HandleCreated, Sub() SendMessage(tb.Handle, EM_SETCUEBANNER, New IntPtr(1), text)
      If tb.IsHandleCreated Then SendMessage(tb.Handle, EM_SETCUEBANNER, New IntPtr(1), text)
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' contextMnuIP_rescan: OnClick
   Private Sub contextMnuIP_rescan_Click(sender As Object, e As EventArgs) Handles contextMnuIP_rescan.Click, tsBtnIPRescan.Click
      ScanLocalIP()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' contextMnuIP_SaveAsPreset: OnClick
   Private Sub contextMnuIP_SaveAsPreset_Click(sender As Object, e As EventArgs) Handles contextMnuIP_SaveAsPreset.Click, tsBtnIPSavePreset.Click
      Try
         Directory.CreateDirectory(presetsDir) ' does nothing if it already exists
         Using dlgSave As New SaveFileDialog()
            dlgSave.Title = "Save Preset"
            dlgSave.Filter = PresetFilter
            dlgSave.DefaultExt = PresetExt
            dlgSave.InitialDirectory = PresetStartDir()
            If lastPreset IsNot Nothing Then dlgSave.FileName = Path.GetFileName(lastPreset)
            dlgSave.RestoreDirectory = True
            If dlgSave.ShowDialog(Me) <> DialogResult.OK Then Exit Sub
            File.WriteAllText(dlgSave.FileName, txtBoxIPRange.Text)
            lastPreset = dlgSave.FileName
         End Using
      Catch ex As Exception
         MessageBox.Show(Me, "Error saving preset: " & ex.Message, appTitle, MessageBoxButtons.OK, MessageBoxIcon.Error)
      End Try
   End Sub

   ''' <summary>Folder the preset dialogs open in: where the last preset was, else the Presets folder.</summary>
   Private Function PresetStartDir() As String
      If lastPreset IsNot Nothing Then
         Dim dir = Path.GetDirectoryName(lastPreset)
         If Directory.Exists(dir) Then Return dir
      End If
      Return presetsDir
   End Function

   '-----------------------------------------------------------------------------------------------
   ' contextMnuIP_LoadPreset: OnClick
   Private Sub contextMnuIP_LoadPreset_Click(sender As Object, e As EventArgs) Handles contextMnuIP_LoadPreset.Click, tsBtnIPLoadPreset.Click
      Using dlgOpen As New OpenFileDialog()
         dlgOpen.Title = "Load Preset"
         dlgOpen.Filter = PresetFilter
         dlgOpen.DefaultExt = PresetExt
         dlgOpen.InitialDirectory = PresetStartDir()
         If lastPreset IsNot Nothing Then dlgOpen.FileName = Path.GetFileName(lastPreset)
         dlgOpen.RestoreDirectory = True
         If dlgOpen.ShowDialog(Me) <> DialogResult.OK Then Exit Sub
         Try
            SetRangeText(File.ReadAllText(dlgOpen.FileName))
            lastPreset = dlgOpen.FileName
         Catch ex As Exception
            MessageBox.Show(Me, "Error loading preset: " & ex.Message, appTitle, MessageBoxButtons.OK, MessageBoxIcon.Error)
         End Try
      End Using
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' SetScanState: enable/disable controls for scanning / idle
   Private Sub SetScanState(scanning As Boolean)
      tsBtnScan.Enabled = Not scanning
      tsBtnPause.Enabled = scanning
      tsBtnPause.Checked = False
      tsBtnStop.Enabled = scanning
      txtBoxIPRange.ReadOnly = scanning
      contextMnuIP_rescan.Enabled = Not scanning
      contextMnuIP_LoadPreset.Enabled = Not scanning
      tsBtnIPRescan.Enabled = Not scanning
      tsBtnIPLoadPreset.Enabled = Not scanning
      tsBtnExport.Enabled = Not scanning ' a mid-scan export would contain "Pending" rows
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' ScanLocalIP: scans local network interfaces and populates the IP range textbox
   Private Sub ScanLocalIP()
      Dim ranges As New List(Of String)()
      For Each ni In NetworkInterface.GetAllNetworkInterfaces()
         If ni.OperationalStatus <> OperationalStatus.Up Then Continue For

         For Each ip In ni.GetIPProperties().UnicastAddresses
            If ip.Address.AddressFamily = AddressFamily.InterNetwork AndAlso ' IPv4 only
               Not IPAddress.IsLoopback(ip.Address) AndAlso ' skip loopback (127.0.0.1)    
               Not ip.ToString().StartsWith("169.254.") Then ' skip Link-local/APIPA (169.254.x.x)

               ranges.Add(IPToRange(ip.Address.ToString))
            End If
         Next
      Next
      SetRangeText(String.Join(vbCrLf, ranges))
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' SetRangeText: replace all ranges; Ctrl+Z in the box brings the previous ones back
   Private Sub SetRangeText(text As String)
      txtBoxIPRange.SelectAll()
      txtBoxIPRange.Paste(text.Replace(vbCrLf, vbLf).Replace(vbLf, vbCrLf)) ' unlike .Text, this keeps the undo buffer
   End Sub

   ''' <summary>Line under the IP ranges: how much will be scanned, or the first line that is not valid.</summary>
   Private Sub UpdateRangeInfo()
      Dim ranges As New List(Of ParsedRange)()
      Dim badLine As Integer
      Dim isValid = ParseMultipleRanges(txtBoxIPRange.Text, ranges, badLine)
      If isValid Then
         Dim total = ranges.Sum(Function(r) r.Total)
         lblIPRangeInfo.Text = $"{ranges.Count} {If(ranges.Count = 1, "range", "ranges")}, {total:N0} {If(total = 1, "address", "addresses")}"
      Else
         lblIPRangeInfo.Text = InvalidRangeText(badLine)
      End If
      lblIPRangeInfo.ForeColor = If(isValid, CurrentTheme.TextSecondary, CurrentTheme.ErrorText)
   End Sub

   ''' <summary>badLine: from ParseMultipleRanges, 0 = the box is empty.</summary>
   Private Shared Function InvalidRangeText(badLine As Integer) As String
      Return If(badLine = 0, "No IP range entered", $"Line {badLine} is not a valid range")
   End Function

   Private Sub txtBoxIPRange_TextChanged(sender As Object, e As EventArgs) Handles txtBoxIPRange.TextChanged
      UpdateRangeInfo()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' UpdateThemeButton: shows the theme it switches to (sun for light, moon for
   Private Sub UpdateThemeButton()
      Dim isDark As Boolean = CurrentTheme.IsDark
      tsBtnTheme.Text = If(isDark, GlyphSun, GlyphMoon) ' shows the theme it switches to
      tsBtnTheme.ToolTipText = If(isDark, "Switch to light theme", "Switch to dark theme")
      tsBtnTheme.AccessibleName = tsBtnTheme.ToolTipText
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' ScanRanges
   Private Sub ScanRanges(ranges As List(Of ParsedRange))
      isScanning = True
      appExit = False

      allItems.Clear()

      ' Populate ListView with all IPs in the specified ranges
      For Each r In ranges
         For index As Integer = r.MinIP To r.MaxIP
            Dim currentIP = r.BaseIP & "." & index.ToString()
            Dim item As New ListViewItem("Pending")
            allItems.Add(item)
            item.SubItems.Add(currentIP)
            item.SubItems.Add("") ' Host Name
            item.SubItems.Add("") ' MAC Address
            item.SubItems.Add("") ' Vendor
            item.SubItems.Add("") ' TTL
            item.SubItems.Add("") ' Type
            item.Checked = True
            item.Tag = IPToDWORD(currentIP)
         Next
      Next
      ApplySearchFilter() ' fills lvDevices (and sets the row colors)

      ' Prepare a list of items to process (checked items)
      Dim itemsToProcess As New List(Of ListViewItem)()
      For Each item As ListViewItem In allItems
         If item.Checked Then
            itemsToProcess.Add(item)
         End If
      Next

      pbLoad.Maximum = itemsToProcess.Count
      pbLoad.Value = 0
      Dim completedCount = 0
      Dim onlineCount = 0
      Me.Text = $"{appTitle}: Scanning {itemsToProcess.Count} devices..."

      scanCTS?.Dispose()
      scanCTS = New CancellationTokenSource()
      Dim token = scanCTS.Token
      Dim opts As New ParallelOptions With {.CancellationToken = token}
      pauseGate.Set()
      SetScanState(True)

      bkTask = Task.Run(Sub()
                           Try
                              Parallel.For(0, itemsToProcess.Count, opts, Sub(index As Integer)
                                                                             ' block here while paused; Stop/exit releases the wait
                                                                             Try
                                                                                pauseGate.Wait(token)
                                                                             Catch ex As OperationCanceledException
                                                                                Exit Sub
                                                                             End Try
                                                                             If appExit Then Exit Sub

                                                                             Dim processItem = itemsToProcess(index)
                                                                             Dim targetAddr = CUInt(processItem.Tag)
                                                                             If targetAddr = INADDR_NONE Then Exit Sub
                                                                             Dim currentIP = processItem.SubItems(1).Text
                                                                             Dim hostName As String = ""
                                                                             Dim macAddress As String = ""
                                                                             Dim vendor As String = "Unknown"


                                                                             Dim pingResult = PingIPWithTTL(currentIP)
                                                                             Dim isOnline = pingResult.Success
                                                                             If isOnline Then
                                                                                Interlocked.Increment(onlineCount)
                                                                                If Not hideHostname Then hostName = GetHostNameFromIP(targetAddr)
                                                                                If Not hideMAC Then macAddress = GetMACFromIP(targetAddr)
                                                                                If Not hideVendor Then
                                                                                   If macAddress <> "Unknown" Then
                                                                                      vendor = GetVendorFromMAC(macAddress)
                                                                                   End If
                                                                                End If
                                                                             End If

                                                                             If Not appExit Then
                                                                                Invoke(Sub()
                                                                                          processItem.Text = If(isOnline, "Online", "Offline")
                                                                                          If isOnline Then
                                                                                             If Not hideHostname Then processItem.SubItems(2).Text = hostName
                                                                                             If Not hideMAC Then processItem.SubItems(3).Text = macAddress
                                                                                             If Not hideVendor Then processItem.SubItems(4).Text = vendor
                                                                                             processItem.SubItems(5).Text = pingResult.Ttl.ToString()
                                                                                             processItem.SubItems(6).Text = DetectOSFromTTL(pingResult.Ttl)
                                                                                          Else
                                                                                             If hideOffline Then
                                                                                                allItems.Remove(processItem)        ' Remove offline devices if needed
                                                                                                lvDevices.Items.Remove(processItem)
                                                                                                ApplyRowColors(lvDevices)           ' keep the stripes in order
                                                                                                Return
                                                                                             End If
                                                                                          End If
                                                                                          RefreshSearchMatch(processItem) ' new text may (un)match the search
                                                                                       End Sub)
                                                                             End If

                                                                             Dim currentProgress = Interlocked.Increment(completedCount)
                                                                             If Not appExit Then
                                                                                Invoke(Sub() pbLoad.Value = Math.Min(currentProgress, pbLoad.Maximum))
                                                                             End If
                                                                          End Sub)
                              ' end of Parallel.For
                           Catch ex As OperationCanceledException
                              ' scan stopped by user or app exit
                           End Try
                           Dim wasStopped = token.IsCancellationRequested
                           Invoke(Sub()
                                     isScanning = False
                                     If appExit Then Return
                                     If wasStopped Then
                                        For Each item As ListViewItem In allItems
                                           If item.Text = "Pending" Then item.Text = "Skipped"
                                        Next
                                        ApplySearchFilter() ' "Pending"/"Skipped" may be searched for
                                        Me.Text = $"{appTitle}: Scan stopped ({completedCount}/{itemsToProcess.Count})"
                                     Else
                                        pbLoad.Value = pbLoad.Maximum
                                        Me.Text = $"{appTitle}: {onlineCount} online devices found"
                                     End If
                                     pbLoad.BarColor = pbBarColor
                                     pbLoad.Invalidate()
                                     SetScanState(False)

                                     ' auto snapshot: only complete scans are saved, not stopped ones
                                     Dim saveScan = saveThisScan AndAlso Not wasStopped
                                     saveThisScan = False
                                     If saveScan Then SaveAutoSnap()
                                  End Sub)
                        End Sub)
   End Sub

End Class
