'--------------------------------------------------------------------------------------------------
' NetScan: Theme.vb: light and dark color palettes, and the ToolStrip renderer that uses them
'    (same palettes as SysCloak)
'    © 2026 Remus Rigo
'       v1.0.20261210
'--------------------------------------------------------------------------------------------------

Public Class Theme

   Public ReadOnly Property Name As String
   Public ReadOnly Property IsDark As Boolean

   Public Property Navigation As Color       ' toolbar, title bar
   Public Property Background As Color       ' form background
   Public Property Card As Color             ' list view, text box, menus
   Public Property CardAlt As Color          ' every second list view row
   Public Property CardBorder As Color
   Public Property Text As Color
   Public Property TextSecondary As Color
   Public Property Accent As Color
   Public Property AccentText As Color       ' text on an Accent background
   Public Property ErrorText As Color        ' invalid input
   Public Property Hover As Color
   Public Property Selected As Color
   Public Property Track As Color            ' progress bar track

   Private Sub New(name As String, isDark As Boolean)
      Me.Name = name
      Me.IsDark = isDark
   End Sub

   Public Shared ReadOnly Light As New Theme("Light", False) With {
      .Navigation = Color.FromArgb(235, 235, 235),
      .Background = Color.FromArgb(240, 240, 240),
      .Card = Color.FromArgb(255, 255, 255),
      .CardAlt = Color.FromArgb(245, 245, 245),
      .CardBorder = Color.FromArgb(224, 224, 224),
      .Text = Color.FromArgb(26, 26, 26),
      .TextSecondary = Color.FromArgb(95, 95, 95),
      .Accent = Color.FromArgb(0, 103, 192),
      .AccentText = Color.White,
      .ErrorText = Color.FromArgb(196, 43, 28),
      .Hover = Color.FromArgb(226, 226, 226),
      .Selected = Color.FromArgb(221, 221, 221),
      .Track = Color.FromArgb(204, 204, 204)
   }

   Public Shared ReadOnly Dark As New Theme("Dark", True) With {
      .Navigation = Color.FromArgb(32, 32, 32),
      .Background = Color.FromArgb(39, 39, 39),
      .Card = Color.FromArgb(45, 45, 45),
      .CardAlt = Color.FromArgb(52, 52, 52),
      .CardBorder = Color.FromArgb(61, 61, 61),
      .Text = Color.FromArgb(242, 242, 242),
      .TextSecondary = Color.FromArgb(166, 166, 166),
      .Accent = Color.FromArgb(76, 194, 255),
      .AccentText = Color.Black,
      .ErrorText = Color.FromArgb(255, 153, 164),
      .Hover = Color.FromArgb(45, 45, 45),
      .Selected = Color.FromArgb(53, 53, 53),
      .Track = Color.FromArgb(74, 74, 74)
   }

   ''' <summary>Theme by name ("Light" / "Dark"); Nothing for any other value.</summary>
   Public Shared Function FromName(name As String) As Theme
      If String.Equals(name, Light.Name, StringComparison.OrdinalIgnoreCase) Then Return Light
      If String.Equals(name, Dark.Name, StringComparison.OrdinalIgnoreCase) Then Return Dark
      Return Nothing
   End Function

End Class

'--------------------------------------------------------------------------------------------------
' Colors for ToolStrip, StatusStrip and ContextMenuStrip; read from the current theme on every paint
Public Class ThemedColorTable
   Inherits ProfessionalColorTable

   Private ReadOnly Property T As Theme
      Get
         Return CurrentTheme
      End Get
   End Property

   ''' <summary>Background of a checked toolbar button (e.g. Hide Offline).</summary>
   Private ReadOnly Property Checked As Color
      Get
         Return Blend(T.Accent, T.Navigation, 0.3)
      End Get
   End Property

   ' Toolbar
   Public Overrides ReadOnly Property ToolStripGradientBegin As Color
      Get
         Return T.Navigation
      End Get
   End Property
   Public Overrides ReadOnly Property ToolStripGradientMiddle As Color
      Get
         Return T.Navigation
      End Get
   End Property
   Public Overrides ReadOnly Property ToolStripGradientEnd As Color
      Get
         Return T.Navigation
      End Get
   End Property
   Public Overrides ReadOnly Property ToolStripBorder As Color
      Get
         Return T.Navigation
      End Get
   End Property
   Public Overrides ReadOnly Property GripDark As Color
      Get
         Return T.CardBorder
      End Get
   End Property
   Public Overrides ReadOnly Property GripLight As Color
      Get
         Return T.Navigation
      End Get
   End Property

   ' Toolbar buttons: hover, pressed, checked
   Public Overrides ReadOnly Property ButtonSelectedHighlight As Color
      Get
         Return T.Hover
      End Get
   End Property
   Public Overrides ReadOnly Property ButtonSelectedGradientBegin As Color
      Get
         Return T.Hover
      End Get
   End Property
   Public Overrides ReadOnly Property ButtonSelectedGradientMiddle As Color
      Get
         Return T.Hover
      End Get
   End Property
   Public Overrides ReadOnly Property ButtonSelectedGradientEnd As Color
      Get
         Return T.Hover
      End Get
   End Property
   Public Overrides ReadOnly Property ButtonSelectedBorder As Color
      Get
         Return T.CardBorder
      End Get
   End Property
   Public Overrides ReadOnly Property ButtonPressedHighlight As Color
      Get
         Return T.Selected
      End Get
   End Property
   Public Overrides ReadOnly Property ButtonPressedGradientBegin As Color
      Get
         Return T.Selected
      End Get
   End Property
   Public Overrides ReadOnly Property ButtonPressedGradientMiddle As Color
      Get
         Return T.Selected
      End Get
   End Property
   Public Overrides ReadOnly Property ButtonPressedGradientEnd As Color
      Get
         Return T.Selected
      End Get
   End Property
   Public Overrides ReadOnly Property ButtonPressedBorder As Color
      Get
         Return T.CardBorder
      End Get
   End Property
   Public Overrides ReadOnly Property ButtonCheckedHighlight As Color
      Get
         Return Checked
      End Get
   End Property
   Public Overrides ReadOnly Property ButtonCheckedGradientBegin As Color
      Get
         Return Checked
      End Get
   End Property
   Public Overrides ReadOnly Property ButtonCheckedGradientMiddle As Color
      Get
         Return Checked
      End Get
   End Property
   Public Overrides ReadOnly Property ButtonCheckedGradientEnd As Color
      Get
         Return Checked
      End Get
   End Property
   Public Overrides ReadOnly Property CheckBackground As Color
      Get
         Return Checked
      End Get
   End Property
   Public Overrides ReadOnly Property CheckSelectedBackground As Color
      Get
         Return Checked
      End Get
   End Property
   Public Overrides ReadOnly Property CheckPressedBackground As Color
      Get
         Return Checked
      End Get
   End Property

   ' Status bar
   Public Overrides ReadOnly Property StatusStripGradientBegin As Color
      Get
         Return T.Navigation
      End Get
   End Property
   Public Overrides ReadOnly Property StatusStripGradientEnd As Color
      Get
         Return T.Navigation
      End Get
   End Property

   ' Menus
   Public Overrides ReadOnly Property ToolStripDropDownBackground As Color
      Get
         Return T.Card
      End Get
   End Property
   Public Overrides ReadOnly Property ImageMarginGradientBegin As Color
      Get
         Return T.Card
      End Get
   End Property
   Public Overrides ReadOnly Property ImageMarginGradientMiddle As Color
      Get
         Return T.Card
      End Get
   End Property
   Public Overrides ReadOnly Property ImageMarginGradientEnd As Color
      Get
         Return T.Card
      End Get
   End Property
   Public Overrides ReadOnly Property MenuBorder As Color
      Get
         Return T.CardBorder
      End Get
   End Property
   Public Overrides ReadOnly Property MenuItemBorder As Color
      Get
         Return T.Selected
      End Get
   End Property
   Public Overrides ReadOnly Property MenuItemSelected As Color
      Get
         Return T.Selected
      End Get
   End Property
   Public Overrides ReadOnly Property MenuItemSelectedGradientBegin As Color
      Get
         Return T.Selected
      End Get
   End Property
   Public Overrides ReadOnly Property MenuItemSelectedGradientEnd As Color
      Get
         Return T.Selected
      End Get
   End Property
   Public Overrides ReadOnly Property SeparatorDark As Color
      Get
         Return T.CardBorder
      End Get
   End Property
   Public Overrides ReadOnly Property SeparatorLight As Color
      Get
         Return T.Navigation
      End Get
   End Property

End Class

Public Class ThemedToolStripRenderer
   Inherits ToolStripProfessionalRenderer

   Public Sub New()
      MyBase.New(New ThemedColorTable())
      RoundedEdges = False
   End Sub

   Protected Overrides Sub OnRenderItemText(e As ToolStripItemTextRenderEventArgs)
      e.TextColor = If(e.Item.Enabled, CurrentTheme.Text, CurrentTheme.Track)
      MyBase.OnRenderItemText(e)
   End Sub

   Protected Overrides Sub OnRenderToolStripBorder(e As ToolStripRenderEventArgs)
      If TypeOf e.ToolStrip Is ToolStripDropDown Then MyBase.OnRenderToolStripBorder(e) ' menus keep their border, toolbars do not
   End Sub

End Class
