'--------------------------------------------------------------------------------------------------
' NetScan: libTheme: current theme, applying it to forms and controls, drawing helpers
'    © 2026 Remus Rigo
'       v1.0.20261224
'--------------------------------------------------------------------------------------------------

Imports System.Drawing.Drawing2D
Imports Microsoft.Win32
Imports NetScan.API

Public Module libTheme

   Private Const PersonalizeKey As String = "HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"

   Private _current As Theme
   Private ReadOnly glyphFonts As New Dictionary(Of Single, Font)
   Private ReadOnly toolStripRenderer As New ThemedToolStripRenderer()
   Private ReadOnly themedListViews As New HashSet(Of ListView)
   Private ReadOnly themedGroupBoxes As New HashSet(Of GroupBox)
   Private ReadOnly themedListBoxes As New HashSet(Of ListBox)
   Private ReadOnly themedUpDowns As New HashSet(Of NumericUpDown)
   Private ReadOnly headerFillers As New Dictionary(Of ListView, HeaderFiller)
   Private ReadOnly headerBands As New Dictionary(Of ListView, Integer) ' filter row height under the titles

   Public Event ThemeChanged As EventHandler

   '-----------------------------------------------------------------------------------------------
   ' Current theme: set by SetTheme, else the Windows app theme
   Public ReadOnly Property CurrentTheme As Theme
      Get
         If _current Is Nothing Then _current = WindowsTheme()
         Return _current
      End Get
   End Property

   ''' <summary>The Windows "app mode" setting (Settings > Personalization > Colors).</summary>
   Public Function WindowsTheme() As Theme
      Dim value As Object = Registry.GetValue(PersonalizeKey, "AppsUseLightTheme", Nothing)
      If TypeOf value Is Integer AndAlso CInt(value) = 0 Then Return Theme.Dark
      Return Theme.Light
   End Function

   Public Sub SetTheme(newTheme As Theme)
      If newTheme Is Nothing OrElse newTheme Is _current Then Exit Sub
      _current = newTheme
      RaiseEvent ThemeChanged(Nothing, EventArgs.Empty)
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Apply the current theme to a control and all its children
   Public Sub ApplyTheme(root As Control)
      Dim t As Theme = CurrentTheme

      Select Case True
         Case TypeOf root Is Form
            Dim frm As Form = DirectCast(root, Form)
            frm.BackColor = t.Background
            frm.ForeColor = t.Text
            If frm.TopLevel AndAlso frm.IsHandleCreated Then SetTitleBar(frm, t)

         Case TypeOf root Is rrProgressBar
            root.Invalidate() ' paints itself from CurrentTheme

         Case TypeOf root Is ListView
            ThemeListView(DirectCast(root, ListView), t)

         Case TypeOf root Is TextBoxBase
            root.BackColor = t.Card
            root.ForeColor = t.Text
            If TypeOf root Is TextBox Then DirectCast(root, TextBox).BorderStyle = BorderStyle.None
            If root.IsHandleCreated Then SetWindowTheme(root.Handle, If(t.IsDark, "DarkMode_Explorer", "Explorer"), Nothing) ' scrollbars
            If root.ContextMenuStrip IsNot Nothing Then root.ContextMenuStrip.Renderer = toolStripRenderer

         Case TypeOf root Is NumericUpDown ' its text box is a child control, themed by the loop below
            Dim num As NumericUpDown = DirectCast(root, NumericUpDown)
            num.BackColor = t.Card
            num.ForeColor = t.Text
            num.BorderStyle = BorderStyle.None
            If themedUpDowns.Add(num) Then
               AddHandler num.Controls(0).Paint, AddressOf UpDownButtons_Paint ' Controls(0) = the arrow buttons
               AddHandler num.Disposed, Sub(sender, e) themedUpDowns.Remove(DirectCast(sender, NumericUpDown))
            End If
            num.Invalidate(True)

         Case TypeOf root Is ListBox
            Dim lb As ListBox = DirectCast(root, ListBox)
            lb.BackColor = t.Card
            lb.ForeColor = t.Text
            lb.BorderStyle = BorderStyle.None
            If themedListBoxes.Add(lb) Then
               lb.DrawMode = DrawMode.OwnerDrawFixed ' before SetWindowTheme: changing DrawMode re-creates the handle
               AddHandler lb.DrawItem, AddressOf ListBox_DrawItem
               AddHandler lb.Disposed, Sub(sender, e) themedListBoxes.Remove(DirectCast(sender, ListBox))
            End If
            If lb.IsHandleCreated Then SetWindowTheme(lb.Handle, If(t.IsDark, "DarkMode_Explorer", "Explorer"), Nothing) ' scrollbars
            lb.Invalidate()

         Case TypeOf root Is Button
            Dim btn As Button = DirectCast(root, Button)
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 0
            btn.FlatAppearance.MouseOverBackColor = Blend(t.Accent, t.Background, 0.85)
            btn.FlatAppearance.MouseDownBackColor = Blend(t.Accent, t.Background, 0.7)
            btn.BackColor = t.Accent
            btn.ForeColor = t.AccentText
            btn.Cursor = Cursors.Hand

         Case TypeOf root Is ToolStrip
            Dim ts As ToolStrip = DirectCast(root, ToolStrip)
            ts.Renderer = toolStripRenderer
            ts.BackColor = t.Navigation
            ts.ForeColor = t.Text
            ts.Invalidate()

         Case TypeOf root Is GroupBox
            root.ForeColor = t.Text
            If themedGroupBoxes.Add(DirectCast(root, GroupBox)) Then
               AddHandler root.Paint, AddressOf GroupBox_Paint
               AddHandler root.Disposed, Sub(sender, e) themedGroupBoxes.Remove(DirectCast(sender, GroupBox))
            End If
            root.Invalidate()

         Case TypeOf root Is LinkLabel
            Dim lnk As LinkLabel = DirectCast(root, LinkLabel)
            lnk.ForeColor = t.Text
            lnk.LinkColor = t.Accent
            lnk.ActiveLinkColor = t.Accent
            lnk.VisitedLinkColor = t.Accent

         Case TypeOf root Is Label
            root.ForeColor = t.Text
      End Select

      If root.ContextMenuStrip IsNot Nothing Then root.ContextMenuStrip.Renderer = toolStripRenderer

      For Each child As Control In root.Controls
         ApplyTheme(child)
      Next
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' NumericUpDown: paint over the native arrow buttons (always light) with themed ones
   Private Sub UpDownButtons_Paint(sender As Object, e As PaintEventArgs)
      Dim t As Theme = CurrentTheme
      Dim btns As Control = DirectCast(sender, Control)
      Dim half As Integer = btns.Height \ 2
      Dim x As Single = btns.Width / 2.0F
      e.Graphics.Clear(t.Card)
      e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
      Using pen As New Pen(If(btns.Enabled, t.Text, t.Track))
         Dim y As Single = half / 2.0F
         e.Graphics.DrawLines(pen, {New PointF(x - 3, y + 1.5F), New PointF(x, y - 1.5F), New PointF(x + 3, y + 1.5F)})
         y += half
         e.Graphics.DrawLines(pen, {New PointF(x - 3, y - 1.5F), New PointF(x, y + 1.5F), New PointF(x + 3, y - 1.5F)})
      End Using
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' ListBox: items drawn in the theme colors (the native selection is always the system highlight)
   Private Sub ListBox_DrawItem(sender As Object, e As DrawItemEventArgs)
      If e.Index < 0 Then Return
      Dim lb As ListBox = DirectCast(sender, ListBox)
      Dim t As Theme = CurrentTheme
      Dim isSelected As Boolean = (e.State And DrawItemState.Selected) = DrawItemState.Selected

      Using b As New SolidBrush(If(isSelected, t.Selected, t.Card))
         e.Graphics.FillRectangle(b, e.Bounds)
      End Using
      Dim r As Rectangle = e.Bounds
      r.X += 4 : r.Width -= 4 ' small left padding
      TextRenderer.DrawText(e.Graphics, lb.Items(e.Index).ToString(), lb.Font, r, t.Text,
                            TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
   End Sub

   Private Sub SetTitleBar(frm As Form, t As Theme)
      Dim dark As Integer = If(t.IsDark, 1, 0)
      If DwmSetWindowAttribute(frm.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, dark, 4) <> 0 Then
         DwmSetWindowAttribute(frm.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1, dark, 4)
      End If

      Dim caption As Integer = ColorTranslator.ToWin32(t.Navigation)
      Dim text As Integer = ColorTranslator.ToWin32(t.Text)
      DwmSetWindowAttribute(frm.Handle, DWMWA_CAPTION_COLOR, caption, 4) ' ignored before Windows 11
      DwmSetWindowAttribute(frm.Handle, DWMWA_TEXT_COLOR, text, 4)
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' ListView: theme colors, dark scrollbars, alternate row colors, and column headers drawn in the
   ' theme colors (the native header keeps black text in dark mode, so the headers are owner-drawn)
   Private Sub ThemeListView(lv As ListView, t As Theme)
      lv.BackColor = t.Card
      lv.ForeColor = t.Text
      lv.BorderStyle = BorderStyle.None

      If themedListViews.Add(lv) Then
         lv.OwnerDraw = True
         AddHandler lv.DrawColumnHeader, AddressOf ListView_DrawColumnHeader
         AddHandler lv.DrawItem, AddressOf ListView_DrawItem
         AddHandler lv.DrawSubItem, AddressOf ListView_DrawSubItem
         AddHandler lv.Disposed, Sub(sender, e)
                                    themedListViews.Remove(DirectCast(sender, ListView))
                                    headerFillers.Remove(DirectCast(sender, ListView))
                                    headerBands.Remove(DirectCast(sender, ListView))
                                 End Sub
      End If

      If lv.IsHandleCreated Then
         ' list body: the ItemsView and Explorer themes draw vertical column lines down the whole list;
         ' DarkMode_CFD (dark scrollbars) and the default theme (Nothing) do not
         SetWindowTheme(lv.Handle, If(t.IsDark, "DarkMode_CFD", Nothing), Nothing)
         ' header: themed for hover/drag; the empty area right of the last column is painted by HeaderFiller
         Dim header As IntPtr = SendMessage(lv.Handle, LVM_GETHEADER, IntPtr.Zero, IntPtr.Zero)
         If header <> IntPtr.Zero Then
            SetWindowTheme(header, If(t.IsDark, "DarkMode_ItemsView", "ItemsView"), Nothing)
            Dim filler As HeaderFiller = Nothing
            If Not headerFillers.TryGetValue(lv, filler) OrElse filler.Handle <> header Then
               headerFillers(lv) = New HeaderFiller(lv, header) ' new header after a handle re-creation
            End If
            InvalidateRect(header, IntPtr.Zero, True)
         End If
      End If
      If lv.ContextMenuStrip IsNot Nothing Then lv.ContextMenuStrip.Renderer = toolStripRenderer
      ApplyRowColors(lv)
      lv.Invalidate()
   End Sub

   ''' <summary>
   ''' Alternate row colors (Card / CardAlt). Call again after adding or removing items, so the stripes stay in order.
   ''' </summary>
   Public Sub ApplyRowColors(lv As ListView)
      Dim t As Theme = CurrentTheme
      For i As Integer = 0 To lv.Items.Count - 1
         Dim c As Color = If(i Mod 2 = 0, t.Card, t.CardAlt)
         If lv.Items(i).BackColor <> c Then lv.Items(i).BackColor = c ' only repaint rows that change
      Next
   End Sub

   ''' <summary>
   ''' Reserve a band of the given height at the bottom of the ListView's header (for a filter row, see
   ''' ListViewFilterRow): the column titles are drawn above it and the band gets the background color.
   ''' </summary>
   Public Sub SetHeaderBand(lv As ListView, height As Integer)
      headerBands(lv) = Math.Max(0, height)
      If lv.IsHandleCreated Then
         Dim header As IntPtr = SendMessage(lv.Handle, LVM_GETHEADER, IntPtr.Zero, IntPtr.Zero)
         If header <> IntPtr.Zero Then InvalidateRect(header, IntPtr.Zero, True)
      End If
   End Sub

   Private Function HeaderBand(lv As ListView) As Integer
      Dim h As Integer
      Return If(headerBands.TryGetValue(lv, h), h, 0)
   End Function

   ''' <summary>Paint the filter band (bottom of the header): background color, line under it.</summary>
   Private Sub PaintHeaderBand(g As Graphics, t As Theme, left As Integer, right As Integer, bottom As Integer, band As Integer)
      If band <= 0 Then Exit Sub
      Using bg As New SolidBrush(t.Background), pen As New Pen(t.CardBorder)
         g.FillRectangle(bg, left, bottom - band, right - left, band)
         g.DrawLine(pen, left, bottom - 1, right, bottom - 1)
      End Using
   End Sub

   Private Sub ListView_DrawColumnHeader(sender As Object, e As DrawListViewColumnHeaderEventArgs)
      Dim t As Theme = CurrentTheme
      Dim lv As ListView = DirectCast(sender, ListView)
      Dim g As Graphics = e.Graphics
      Dim r As Rectangle = e.Bounds
      If r.Width <= 0 Then Exit Sub ' hidden column (width 0)

      Dim band As Integer = Math.Min(HeaderBand(lv), r.Height)
      Dim title As New Rectangle(r.X, r.Y, r.Width, r.Height - band) ' titles above the filter band
      Using bg As New SolidBrush(t.Card)
         g.FillRectangle(bg, title)
      End Using
      Using pen As New Pen(t.CardBorder)
         g.DrawLine(pen, title.Left, title.Bottom - 1, title.Right, title.Bottom - 1)          ' line under the title
         g.DrawLine(pen, title.Right - 1, title.Top + 4, title.Right - 1, title.Bottom - 6)   ' column divider
      End Using
      PaintHeaderBand(g, t, r.Left, r.Right, r.Bottom, band)

      Dim textRect As New Rectangle(title.X + 6, title.Y, title.Width - 12, title.Height)
      Dim flags As TextFormatFlags = TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix
      Select Case e.Header.TextAlign
         Case HorizontalAlignment.Center : flags = flags Or TextFormatFlags.HorizontalCenter
         Case HorizontalAlignment.Right : flags = flags Or TextFormatFlags.Right
      End Select
      TextRenderer.DrawText(g, e.Header.Text, lv.Font, textRect, t.TextSecondary, flags)
   End Sub

   ''' <summary>
   ''' Paints the empty header area right of the last column in the theme card color. The native header
   ''' draws it after the owner-drawn columns (darker than the list in dark mode), so this paints over it
   ''' after every WM_PAINT. Releases itself when the header window is destroyed.
   ''' </summary>
   Private NotInheritable Class HeaderFiller
      Inherits NativeWindow

      Private Const HDM_GETITEMRECT As UInteger = &H1207 ' HDM_FIRST + 7
      Private ReadOnly lv As ListView

      Public Sub New(lv As ListView, header As IntPtr)
         Me.lv = lv
         AssignHandle(header)
      End Sub

      Protected Overrides Sub WndProc(ByRef m As Message)
         MyBase.WndProc(m)
         If m.Msg = WM_PAINT Then PaintFiller()
      End Sub

      Private Sub PaintFiller()
         Dim client As RECT
         If Not GetClientRect(Handle, client) Then Exit Sub

         Dim left As Integer = 0
         If lv.Columns.Count > 0 Then
            Dim last As RECT ' columns are not reordered in NetScan, so the last index is the rightmost column
            SendMessage(Handle, HDM_GETITEMRECT, New IntPtr(lv.Columns.Count - 1), last)
            left = last.Right
         End If
         If left >= client.Right Then Exit Sub

         Dim t As Theme = CurrentTheme
         Dim band As Integer = Math.Min(HeaderBand(lv), client.Bottom)
         Dim titleBottom As Integer = client.Bottom - band
         Using g As Graphics = Graphics.FromHwnd(Handle), bg As New SolidBrush(t.Card), pen As New Pen(t.CardBorder)
            g.FillRectangle(bg, left, 0, client.Right - left, titleBottom)
            g.DrawLine(pen, left, titleBottom - 1, client.Right, titleBottom - 1) ' line under the titles, like the columns
            PaintHeaderBand(g, t, left, client.Right, client.Bottom, band)
         End Using
      End Sub
   End Class

   Private Sub ListView_DrawItem(sender As Object, e As DrawListViewItemEventArgs)
      e.DrawDefault = True
   End Sub

   Private Sub ListView_DrawSubItem(sender As Object, e As DrawListViewSubItemEventArgs)
      e.DrawDefault = True
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' GroupBox: paint over the native frame (always drawn in the system color) with a themed one
   ' A glyph at the start of the title (e.g. GlyphGlobe & " IP Range") is drawn with the icon font
   Private Sub GroupBox_Paint(sender As Object, e As PaintEventArgs)
      Dim t As Theme = CurrentTheme
      Dim grp As GroupBox = DirectCast(sender, GroupBox)
      Dim g As Graphics = e.Graphics
      g.Clear(grp.BackColor)

      ' split the title into glyph and text (icon fonts use the private use area, E000-F8FF)
      Dim glyph As String = ""
      Dim caption As String = grp.Text
      If caption.Length > 0 AndAlso AscW(caption(0)) >= &HE000 AndAlso AscW(caption(0)) <= &HF8FF Then
         glyph = caption.Substring(0, 1)
         caption = caption.Substring(1).TrimStart()
      End If

      Dim iconFont As Font = GlyphFont(grp.Font.SizeInPoints)
      Dim textSize As Size = TextRenderer.MeasureText(g, caption, grp.Font, Size.Empty, TextFormatFlags.NoPadding)
      Dim glyphWidth As Integer = 0
      If glyph.Length > 0 Then glyphWidth = TextRenderer.MeasureText(g, glyph, iconFont, Size.Empty, TextFormatFlags.NoPadding).Width + 4

      Dim top As Integer = textSize.Height \ 2
      g.SmoothingMode = SmoothingMode.AntiAlias
      Using path As GraphicsPath = RoundedRect(New RectangleF(0.5F, top + 0.5F, grp.Width - 1, grp.Height - top - 1), 4), pen As New Pen(t.CardBorder)
         g.DrawPath(pen, path)
      End Using

      If grp.Text.Length > 0 Then
         Dim titleRect As New Rectangle(6, 0, glyphWidth + textSize.Width + 4, textSize.Height)
         Using bg As New SolidBrush(grp.BackColor)
            g.FillRectangle(bg, titleRect)
         End Using
         Dim flags As TextFormatFlags = TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix Or TextFormatFlags.NoPadding
         If glyph.Length > 0 Then
            TextRenderer.DrawText(g, glyph, iconFont, New Rectangle(8, 0, glyphWidth, textSize.Height), t.Text, flags)
         End If
         TextRenderer.DrawText(g, caption, grp.Font, New Rectangle(8 + glyphWidth, 0, textSize.Width + 2, textSize.Height), t.Text, flags)
      End If
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Drawing helpers

   ''' <summary>Segoe MDL2 Assets icon font (Windows 10 and 11), cached per size.</summary>
   Public Function GlyphFont(size As Single) As Font
      Dim f As Font = Nothing
      If Not glyphFonts.TryGetValue(size, f) Then
         f = New Font("Segoe MDL2 Assets", size, FontStyle.Regular, GraphicsUnit.Point)
         glyphFonts(size) = f
      End If
      Return f
   End Function

   Public Function RoundedRect(r As RectangleF, radius As Single) As GraphicsPath
      Dim path As New GraphicsPath()
      Dim d As Single = Math.Min(radius * 2, Math.Min(r.Width, r.Height))
      If d <= 0 Then
         path.AddRectangle(r)
         Return path
      End If
      path.AddArc(r.X, r.Y, d, d, 180, 90)
      path.AddArc(r.Right - d, r.Y, d, d, 270, 90)
      path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
      path.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
      path.CloseFigure()
      Return path
   End Function

   Public Sub FillRounded(g As Graphics, color As Color, r As RectangleF, radius As Single)
      Using path As GraphicsPath = RoundedRect(r, radius), brush As New SolidBrush(color)
         g.FillPath(brush, path)
      End Using
   End Sub

   ''' <summary>Mix two colors: amount 1 = all of a, 0 = all of b.</summary>
   Public Function Blend(a As Color, b As Color, amount As Double) As Color
      Return Color.FromArgb(CInt(a.R * amount + b.R * (1 - amount)), CInt(a.G * amount + b.G * (1 - amount)), CInt(a.B * amount + b.B * (1 - amount)))
   End Function

End Module
