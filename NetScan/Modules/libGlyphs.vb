'--------------------------------------------------------------------------------------------------
' NetScan: libGlyphs.vb: Segoe MDL2 Assets icons for toolbar glyphs
'    © 2026 Remus Rigo
'       v1.0.20261224
'--------------------------------------------------------------------------------------------------

Module libGlyphs

   ' Segoe MDL2 Assets icons: toolbar glyphs drawn in the theme text color
   Public Const GlyphPlay As String = ChrW(&HE768)
   Public Const GlyphPause As String = ChrW(&HE769)
   Public Const GlyphStop As String = ChrW(&HE71A)
   Public Const GlyphGlobe As String = ChrW(&HE774)     ' Hide Offline
   Public Const GlyphMonitor As String = ChrW(&HE7F4)   ' Hide Hostname (TVMonitor)
   Public Const GlyphEthernet As String = ChrW(&HE839)  ' Hide MAC
   Public Const GlyphShop As String = ChrW(&HE719)      ' Hide Vendor
   Public Const GlyphSave As String = ChrW(&HE74E)      ' Export
   Public Const GlyphReport As String = ChrW(&HE8C8)    ' Report (Copy: two pages)
   Public Const GlyphTimer As String = ChrW(&HE916)     ' Auto snapshot (Stopwatch)
   Public Const GlyphSun As String = ChrW(&HE706)
   Public Const GlyphMoon As String = ChrW(&HE708)

   '-----------------------------------------------------------------------------------------------
   ' SetGlyph: set a ToolStripButton to display a glyph instead of text
   Public Sub SetGlyph(btn As ToolStripButton, glyph As String)
      If String.IsNullOrEmpty(btn.AccessibleName) Then btn.AccessibleName = btn.Text ' "Scan", "Hide MAC", ... for screen readers
      btn.DisplayStyle = ToolStripItemDisplayStyle.Text
      btn.Font = GlyphFont(14)
      btn.Text = glyph
      btn.AutoSize = False
      btn.Size = New Size(36, 37)
   End Sub

End Module
