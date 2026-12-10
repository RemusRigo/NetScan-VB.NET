'--------------------------------------------------------------------------------------------------
' DWMAPI.dll and UXTHEME.dll: dark title bar and dark native controls
'    © 2026 Remus Rigo
'       v1.0 2026-12-08
'--------------------------------------------------------------------------------------------------

Imports System.Runtime.InteropServices

Namespace API
   Module dwmapi

      Friend Const DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1 As Integer = 19
      Friend Const DWMWA_USE_IMMERSIVE_DARK_MODE As Integer = 20
      Friend Const DWMWA_CAPTION_COLOR As Integer = 35 ' Windows 11
      Friend Const DWMWA_TEXT_COLOR As Integer = 36    ' Windows 11

      <DllImport("dwmapi.dll")>
      Friend Function DwmSetWindowAttribute(hwnd As IntPtr, attribute As Integer, ByRef value As Integer, size As Integer) As Integer
      End Function

      <DllImport("uxtheme.dll", CharSet:=CharSet.Unicode)>
      Friend Function SetWindowTheme(hwnd As IntPtr, subAppName As String, subIdList As String) As Integer
      End Function

   End Module
End Namespace
