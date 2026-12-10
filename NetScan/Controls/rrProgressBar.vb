'--------------------------------------------------------------------------------------------------
' rrProgressBar.vb: rounded progress bar with percentage text, colored by the current theme
'    © 2026 Remus Rigo
'       v1.1.20261210
'--------------------------------------------------------------------------------------------------

Imports System.ComponentModel
Imports System.Drawing.Drawing2D

Public Class rrProgressBar
   Inherits Control

   Private Const Radius As Single = 4

   Private _value As Integer = 0
   Private _maximum As Integer = 100

   <Category("Behavior")>
   <DefaultValue(100)>
   Public Property Maximum As Integer
      Get
         Return _maximum
      End Get
      Set(value As Integer)
         If value < 1 Then value = 1
         _maximum = value
         If _value > value Then _value = value
         Invalidate()
      End Set
   End Property

   <Category("Behavior")>
   <DefaultValue(0)>
   Public Property Value As Integer
      Get
         Return _value
      End Get
      Set(value As Integer)
         If value < 0 Then value = 0
         If value > _maximum Then value = _maximum
         _value = value
         Invalidate()
      End Set
   End Property

   ''' <summary>Bar color while running. Color.Empty = theme accent.</summary>
   <Category("Appearance")>
   <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
   Public Property BarColor As Color = Color.Empty

   ''' <summary>Bar color at 100%.</summary>
   <Category("Appearance")>
   <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
   Public Property BarColorDone As Color = Color.FromArgb(0, 176, 80)

   ''' <summary>Border color. Color.Empty = theme card border.</summary>
   <Category("Appearance")>
   <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
   Public Property BorderColor As Color = Color.Empty

   ''' <summary>Track color. Color.Empty = theme card.</summary>
   <Category("Appearance")>
   <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
   Public Property BackgroundColor As Color = Color.Empty

   Public Sub New()
      SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
               ControlStyles.ResizeRedraw, True)
      Height = 20
   End Sub

   Private Shared Function OrDefault(c As Color, fallback As Color) As Color
      Return If(c.IsEmpty, fallback, c)
   End Function

   Protected Overrides Sub OnPaint(e As PaintEventArgs)
      Dim t As Theme = CurrentTheme
      Dim g As Graphics = e.Graphics
      g.Clear(If(Parent IsNot Nothing, Parent.BackColor, t.Background)) ' rounded corners show the parent
      g.SmoothingMode = SmoothingMode.AntiAlias

      Dim r As New RectangleF(0.5F, 0.5F, Width - 1, Height - 1)
      Using path As GraphicsPath = RoundedRect(r, Radius),
            bg As New SolidBrush(OrDefault(BackgroundColor, t.Card)),
            pen As New Pen(OrDefault(BorderColor, t.CardBorder))
         g.FillPath(bg, path)
         g.DrawPath(pen, path)
      End Using

      ' progress fill
      Dim fillColor As Color = If(_value >= _maximum, BarColorDone, OrDefault(BarColor, t.Accent))
      Dim fillRect As New Rectangle(0, 0, CInt(Width * (_value / _maximum)), Height)
      If fillRect.Width > 0 Then
         g.SetClip(fillRect)
         FillRounded(g, fillColor, r, Radius)
         g.ResetClip()
      End If

      ' percentage text: theme text over the track, black or white over the fill
      Dim percentText As String = CInt((_value / _maximum) * 100) & "%"
      Dim flags As TextFormatFlags = TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or
                                     TextFormatFlags.NoPrefix Or TextFormatFlags.PreserveGraphicsClipping
      Dim luminance As Double = 0.299 * fillColor.R + 0.587 * fillColor.G + 0.114 * fillColor.B
      Dim onFill As Color = If(luminance > 150, Color.Black, Color.White)

      Using track As New Region(ClientRectangle)
         track.Exclude(fillRect)
         g.Clip = track
         TextRenderer.DrawText(g, percentText, Font, ClientRectangle, t.Text, flags)
      End Using
      If fillRect.Width > 0 Then
         g.SetClip(fillRect)
         TextRenderer.DrawText(g, percentText, Font, ClientRectangle, onFill, flags)
      End If
      g.ResetClip()
   End Sub

End Class
