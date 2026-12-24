'--------------------------------------------------------------------------------------------------
' NetScan: AppSetting.vb: Load/Save settings to NetScan.cfg (JSON format)
'    © 2026 Remus Rigo
'       v1.3.20261224
'--------------------------------------------------------------------------------------------------

Imports System.IO
#If NETFRAMEWORK Then
Imports System.Web.Script.Serialization   ' .NET Framework has no System.Text.Json
#Else
Imports System.Text.Json
Imports System.Text.Json.Nodes
#End If

Public Class AppSettings

   Public Property IPRange As String = ""
   ''' <summary>"Light", "Dark", or "" to follow the Windows app theme.</summary>
   Public Property Theme As String = ""
   ''' <summary>Auto snapshots: file name, "" = not saved yet.</summary>
   Public Property SnapFileName As String = ""
   ''' <summary>Auto snapshots: minutes between scans, 0 = not saved yet.</summary>
   Public Property SnapMinutes As Integer = 0
   Private ReadOnly Property SettingsFile As String
      Get
         Dim exePath = Application.ExecutablePath
         Return Path.Combine(Path.GetDirectoryName(exePath), Path.GetFileNameWithoutExtension(exePath) & ".cfg")
      End Get
   End Property

   ' Load Settings from the .cfg file; if there is none yet, from the .json file of older versions
   Public Sub LoadSettings()
      Dim fileName = SettingsFile
      If Not File.Exists(fileName) Then fileName = Path.ChangeExtension(fileName, ".json")
      If Not File.Exists(fileName) Then Return
#If NETFRAMEWORK Then
      Dim root = TryCast(New JavaScriptSerializer().DeserializeObject(File.ReadAllText(fileName)), Dictionary(Of String, Object))
      Dim value As Object = Nothing
      If root IsNot Nothing AndAlso root.TryGetValue("IP Range", value) Then IPRange = TryCast(value, String)
      If root IsNot Nothing AndAlso root.TryGetValue("Theme", value) Then Theme = If(TryCast(value, String), "")
      If root IsNot Nothing AndAlso root.TryGetValue("Snapshot File Name", value) Then SnapFileName = If(TryCast(value, String), "")
      If root IsNot Nothing AndAlso root.TryGetValue("Snapshot Minutes", value) Then Integer.TryParse(value?.ToString(), SnapMinutes)
#Else
      Dim root As JsonNode = JsonNode.Parse(File.ReadAllText(fileName))
      IPRange = root?("IP Range")?.AsValue()?.GetValue(Of String)()
      Theme = If(root?("Theme")?.AsValue()?.GetValue(Of String)(), "")
      SnapFileName = If(root?("Snapshot File Name")?.AsValue()?.GetValue(Of String)(), "")
      Integer.TryParse(root?("Snapshot Minutes")?.ToString(), SnapMinutes)
#End If

      'Dim jsonIPRange As JsonObject = TryCast(root?("IP Range"), JsonObject)
      'If jsonIPRange IsNot Nothing Then
      '   IPRange = If(jsonIPRange("IP Range")?.AsValue().GetValue(Of String)(), 0)
      'End If
   End Sub

   ' Save Settings to the .cfg file (JSON format)
   Public Sub SaveSettings()
#If NETFRAMEWORK Then
      ' same indented layout as System.Text.Json writes
      Dim js As New JavaScriptSerializer()
      Dim json = "{" & vbLf &
                 "  ""IP Range"": " & js.Serialize(IPRange) & "," & vbLf &
                 "  ""Theme"": " & js.Serialize(Theme) & "," & vbLf &
                 "  ""Snapshot File Name"": " & js.Serialize(SnapFileName) & "," & vbLf &
                 "  ""Snapshot Minutes"": " & js.Serialize(SnapMinutes) & vbLf &
                 "}"
      File.WriteAllText(SettingsFile, json)
#Else
      Dim jsonRoot As New JsonObject From {
          {"IP Range", IPRange},
          {"Theme", Theme},
          {"Snapshot File Name", SnapFileName},
          {"Snapshot Minutes", SnapMinutes}
      }

      Dim options As New JsonSerializerOptions With {.WriteIndented = True}
      File.WriteAllText(SettingsFile, jsonRoot.ToJsonString(options))
#End If
   End Sub

End Class
