'--------------------------------------------------------------------------------------------------
' NetScan: ListViewFilterRow.vb: a row of filter TextBoxes inside a ListView's column header, below the titles
'    © 2026 Remus Rigo
'       v1.0.20261217
'--------------------------------------------------------------------------------------------------
'
' How it works:
'  - the header is subclassed and its HDM_LAYOUT answer is made taller by BandHeight, so the ListView
'    starts its rows lower and the header has room for the filter row under the column titles
'  - the TextBoxes belong to the ListView for WinForms (Controls collection: theming, Tab, Dispose), but
'    their windows are re-parented to the header, so they scroll sideways with the header for free
'  - the header is not a WinForms control, so it would swallow the notifications a TextBox needs from its
'    parent (EN_CHANGE for TextChanged, WM_CTLCOLOREDIT for BackColor/ForeColor): the subclass reflects
'    them back to the TextBox, as a WinForms parent does
'  - libTheme draws the column titles above the band (SetHeaderBand)
'
' The columns must be added before creating the filter row, and must not be reordered.

Imports System.Runtime.InteropServices
Imports NetScan.API

Public NotInheritable Class ListViewFilterRow

   Private Const HDM_LAYOUT As Integer = &H1205       ' HDM_FIRST + 5
   Private Const HDM_GETITEMRECT As UInteger = &H1207 ' HDM_FIRST + 7
   Private Const WM_CTLCOLOREDIT As Integer = &H133
   Private Const WM_CTLCOLORSTATIC As Integer = &H138 ' read-only / disabled edit
   Private Const WM_REFLECT As Integer = WM_USER + &H1C00
   Private Const MinBoxColumnWidth As Integer = 24    ' narrower (or hidden) columns get no box

   Private ReadOnly lv As ListView
   Private ReadOnly _boxes As New List(Of TextBox)()
   Private header As HeaderHook

   ''' <summary>Raised when the text of any filter box changes.</summary>
   Public Event FilterChanged As EventHandler

   ''' <summary>One filter box per column; Boxes(i) filters column i.</summary>
   Public ReadOnly Property Boxes As IReadOnlyList(Of TextBox)
      Get
         Return _boxes
      End Get
   End Property

   ''' <summary>Height added to the header for the filter row.</summary>
   Public ReadOnly Property BandHeight As Integer

   Public Sub New(lv As ListView, tips As ToolTip)
      Me.lv = lv

      For Each col As ColumnHeader In lv.Columns
         Dim tb As New TextBox With {
            .Name = "txtFilter" & col.Index,
            .BorderStyle = BorderStyle.None, ' as the theme sets it, so the height does not change after theming
            .AccessibleName = "Filter " & col.Text
         }
         SetCueBanner(tb, col.Text)
         tips?.SetToolTip(tb, $"Filter by {col.Text} (Esc to clear)")
         AddHandler tb.TextChanged, Sub() RaiseEvent FilterChanged(Me, EventArgs.Empty)
         AddHandler tb.KeyDown, AddressOf Box_KeyDown
         AddHandler tb.HandleCreated, Sub(s, e) Reparent(DirectCast(s, TextBox)) ' a new window starts under the ListView
         _boxes.Add(tb)
         lv.Controls.Add(tb)
      Next

      BandHeight = If(_boxes.Count > 0, _boxes(0).Height + 6, 0)
      SetHeaderBand(lv, BandHeight)

      AddHandler lv.HandleCreated, Sub() lv.BeginInvoke(New Action(AddressOf AttachHeader)) ' after the columns are inserted
      AddHandler lv.ColumnWidthChanging, Sub() lv.BeginInvoke(New Action(AddressOf LayoutBoxes)) ' width not applied yet
      AddHandler lv.ColumnWidthChanged, AddressOf lv_ColumnWidthChanged
      If lv.IsHandleCreated Then AttachHeader()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Header
   Private Sub AttachHeader()
      If Not lv.IsHandleCreated Then Return
      Dim hdr As IntPtr = SendMessage(lv.Handle, LVM_GETHEADER, IntPtr.Zero, IntPtr.Zero)
      If hdr = IntPtr.Zero Then Return
      If header IsNot Nothing AndAlso header.Handle = hdr Then Return

      header = New HeaderHook(Me, hdr) ' released when the header window is destroyed
      SetWindowLong(hdr, GWL_STYLE, GetWindowLong(hdr, GWL_STYLE) Or WS_CLIPCHILDREN) ' don't paint over the boxes
      For Each tb In _boxes
         Reparent(tb)
      Next

      ' the ListView asks the header for its height (HDM_LAYOUT) when it is resized: nudge it once
      Dim w = lv.Width
      lv.Width = w + 1
      lv.Width = w
      LayoutBoxes()
   End Sub

   Private ReadOnly Property HeaderHandle As IntPtr
      Get
         Return If(header Is Nothing, IntPtr.Zero, header.Handle) ' Zero once the header window is gone
      End Get
   End Property

   Private Sub Reparent(tb As TextBox)
      If HeaderHandle = IntPtr.Zero Then Return
      SetParent(tb.Handle, HeaderHandle)
   End Sub

   ''' <summary>HDM_LAYOUT: grow the header by BandHeight; the list area below it shrinks by the same.</summary>
   Private Sub AdjustLayout(lParam As IntPtr)
      ' HDLAYOUT { RECT* prc; WINDOWPOS* pwpos }
      Dim prc As IntPtr = Marshal.ReadIntPtr(lParam, 0)
      Dim pwpos As IntPtr = Marshal.ReadIntPtr(lParam, IntPtr.Size)
      ' WINDOWPOS { HWND hwnd; HWND hwndInsertAfter; int x; int y; int cx; int cy; UINT flags }
      Dim cyOffset As Integer = IntPtr.Size * 2 + 12
      Marshal.WriteInt32(pwpos, cyOffset, Marshal.ReadInt32(pwpos, cyOffset) + BandHeight)
      ' RECT { left; top; right; bottom }: top = where the list rows start
      Marshal.WriteInt32(prc, 4, Marshal.ReadInt32(prc, 4) + BandHeight)
   End Sub

   Private Function IsBox(hwnd As IntPtr) As Boolean
      For Each tb In _boxes
         If tb.IsHandleCreated AndAlso tb.Handle = hwnd Then Return True
      Next
      Return False
   End Function

   '-----------------------------------------------------------------------------------------------
   ' Boxes
   ''' <summary>Place each box in the filter band of its column (header coordinates, so scrolling is free).</summary>
   Public Sub LayoutBoxes()
      Dim hdr = HeaderHandle
      If hdr = IntPtr.Zero Then Return
      For i As Integer = 0 To Math.Min(lv.Columns.Count, _boxes.Count) - 1
         Dim tb = _boxes(i)
         Dim r As RECT
         SendMessage(hdr, HDM_GETITEMRECT, New IntPtr(i), r)
         Dim w = r.Right - r.Left
         If w < MinBoxColumnWidth Then
            tb.Visible = False
         Else
            Dim bandTop = r.Bottom - BandHeight
            tb.SetBounds(r.Left + 2, bandTop + (BandHeight - tb.Height) \ 2, w - 4, tb.Height)
            tb.Visible = True
         End If
      Next
   End Sub

   Private Sub lv_ColumnWidthChanged(sender As Object, e As ColumnWidthChangedEventArgs)
      ' a hidden column (width 0) can't keep a filter nobody can see
      If e.ColumnIndex < _boxes.Count AndAlso lv.Columns(e.ColumnIndex).Width = 0 Then _boxes(e.ColumnIndex).Clear()
      LayoutBoxes()
   End Sub

   ''' <summary>Esc clears the box; Enter is swallowed (no beep, filtering is live).</summary>
   Private Sub Box_KeyDown(sender As Object, e As KeyEventArgs)
      If e.KeyCode = Keys.Escape OrElse e.KeyCode = Keys.Enter Then
         If e.KeyCode = Keys.Escape Then DirectCast(sender, TextBox).Clear()
         e.Handled = True
         e.SuppressKeyPress = True
      End If
   End Sub

   ''' <summary>Grey placeholder text in an empty TextBox (TextBox.PlaceholderText does not exist on net48).</summary>
   Private Shared Sub SetCueBanner(tb As TextBox, text As String)
      AddHandler tb.HandleCreated, Sub() SendMessage(tb.Handle, EM_SETCUEBANNER, New IntPtr(1), text)
      If tb.IsHandleCreated Then SendMessage(tb.Handle, EM_SETCUEBANNER, New IntPtr(1), text)
   End Sub

   '-----------------------------------------------------------------------------------------------
   ''' <summary>Header subclass: taller layout, and parent-to-child reflection for the boxes.</summary>
   Private NotInheritable Class HeaderHook
      Inherits NativeWindow

      Private ReadOnly owner As ListViewFilterRow

      Public Sub New(owner As ListViewFilterRow, hdr As IntPtr)
         Me.owner = owner
         AssignHandle(hdr)
      End Sub

      Protected Overrides Sub WndProc(ByRef m As Message)
         Select Case m.Msg
            Case HDM_LAYOUT
               MyBase.WndProc(m)
               If m.LParam <> IntPtr.Zero Then owner.AdjustLayout(m.LParam)
               Return

            Case WM_COMMAND, WM_CTLCOLOREDIT, WM_CTLCOLORSTATIC
               ' lParam = the child window: hand the message back to the TextBox, as WinForms parents do
               If m.LParam <> IntPtr.Zero AndAlso owner.IsBox(m.LParam) Then
                  m.Result = SendMessage(m.LParam, CUInt(WM_REFLECT + m.Msg), m.WParam, m.LParam)
                  Return
               End If
         End Select
         MyBase.WndProc(m)
      End Sub
   End Class

End Class
