'--------------------------------------------------------------------------------------------------
' NetScan: AppData - A module for storing application data
'    © 2026 Remus Rigo
'       v1.2.20261225
'--------------------------------------------------------------------------------------------------

Imports System.IO

Module AppData

   Public Const appName As String = "NetScan"
   Public Const appVersion As String = "v1.3"
   Public Const appBuild As String = "20261225"
   Public Const appAuthor As String = "Remus Rigo"
   Public Const appLink As String = "© 2026 " & appAuthor
   Public Const appTitle As String = appName & " " & appVersion

   ' Load/Save settings
   Public cfg As New AppSettings()

   Public presetsDir As String = Path.Combine(Application.StartupPath, "Presets")
   Public snapshotsDir As String = Path.Combine(Application.StartupPath, "Snapshots")
   Public reportsDir As String = Path.Combine(Application.StartupPath, "Reports")

   Public Const PresetExt As String = "preset"
   Public Const PresetFilter As String = "Preset Files (*.preset)|*.preset|All Files (*.*)|*.*"
   Public lastPreset As String ' full path of the last preset loaded or saved (session only)

End Module
