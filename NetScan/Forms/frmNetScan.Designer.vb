<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmNetScan
   Inherits System.Windows.Forms.Form

   'Form overrides dispose to clean up the component list.
   <System.Diagnostics.DebuggerNonUserCode()>
   Protected Overrides Sub Dispose(disposing As Boolean)
      Try
         If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
         End If
      Finally
         MyBase.Dispose(disposing)
      End Try
   End Sub

   'Required by the Windows Form Designer
   Private components As System.ComponentModel.IContainer

   'NOTE: The following procedure is required by the Windows Form Designer
   'It can be modified using the Windows Form Designer.
   'Do not modify it using the code editor.
   <System.Diagnostics.DebuggerStepThrough()>
   Private Sub InitializeComponent()
      components = New ComponentModel.Container()
      tsBtn = New ToolStrip()
      tsBtnScan = New ToolStripButton()
      tsBtnPause = New ToolStripButton()
      tsBtnStop = New ToolStripButton()
      tsBtnSep1 = New ToolStripSeparator()
      tsBtnHideOffline = New ToolStripButton()
      tsBtnHideHostname = New ToolStripButton()
      tsBtnHideMAC = New ToolStripButton()
      tsBtnHideVendor = New ToolStripButton()
      tsBtnSep2 = New ToolStripSeparator()
      tsTxtBoxSearch = New ToolStripTextBox()
      tsBtnExport = New ToolStripButton()
      tsBtnReport = New ToolStripButton()
      txbtnAutoSnap = New ToolStripButton()
      scNetScan = New SplitContainer()
      grpBoxAutoSnaphot = New GroupBox()
      lblSnapInfo = New Label()
      lblMinutes = New Label()
      lblFileName = New Label()
      numUpDownMinutes = New NumericUpDown()
      txtBoxSnapFileName = New TextBox()
      grpBoxIPRange = New GroupBox()
      txtBoxIPRange = New TextBox()
      lblIPRangeInfo = New Label()
      tsIPRange = New ToolStrip()
      tsBtnIPRescan = New ToolStripButton()
      tsBtnIPLoadPreset = New ToolStripButton()
      tsBtnIPSavePreset = New ToolStripButton()
      contextMnuIP = New ContextMenuStrip(components)
      contextMnuIP_rescan = New ToolStripMenuItem()
      contextMnuIP_SaveAsPreset = New ToolStripMenuItem()
      contextMnuIP_LoadPreset = New ToolStripMenuItem()
      lvDevices = New ListView()
      tsBtn.SuspendLayout()
      CType(scNetScan, ComponentModel.ISupportInitialize).BeginInit()
      scNetScan.Panel1.SuspendLayout()
      scNetScan.Panel2.SuspendLayout()
      scNetScan.SuspendLayout()
      grpBoxAutoSnaphot.SuspendLayout()
      CType(numUpDownMinutes, ComponentModel.ISupportInitialize).BeginInit()
      grpBoxIPRange.SuspendLayout()
      tsIPRange.SuspendLayout()
      contextMnuIP.SuspendLayout()
      SuspendLayout()
      ' 
      ' tsBtn
      ' 
      tsBtn.AutoSize = False
      tsBtn.ImageScalingSize = New Size(32, 32)
      tsBtn.Items.AddRange(New ToolStripItem() {tsBtnScan, tsBtnPause, tsBtnStop, tsBtnSep1, tsBtnHideOffline, tsBtnHideHostname, tsBtnHideMAC, tsBtnHideVendor, tsBtnSep2, tsTxtBoxSearch, tsBtnExport, tsBtnReport, txbtnAutoSnap})
      tsBtn.Location = New Point(0, 0)
      tsBtn.Name = "tsBtn"
      tsBtn.Size = New Size(1184, 40)
      tsBtn.TabIndex = 0
      ' 
      ' tsBtnScan
      ' 
      tsBtnScan.DisplayStyle = ToolStripItemDisplayStyle.Text
      tsBtnScan.Name = "tsBtnScan"
      tsBtnScan.Size = New Size(36, 37)
      tsBtnScan.Text = "Scan"
      tsBtnScan.ToolTipText = "Scan Range"
      ' 
      ' tsBtnPause
      ' 
      tsBtnPause.DisplayStyle = ToolStripItemDisplayStyle.Text
      tsBtnPause.Name = "tsBtnPause"
      tsBtnPause.Size = New Size(42, 37)
      tsBtnPause.Text = "Pause"
      tsBtnPause.ToolTipText = "Pause / Resume scan"
      ' 
      ' tsBtnStop
      ' 
      tsBtnStop.DisplayStyle = ToolStripItemDisplayStyle.Text
      tsBtnStop.Name = "tsBtnStop"
      tsBtnStop.Size = New Size(35, 37)
      tsBtnStop.Text = "Stop"
      tsBtnStop.ToolTipText = "Stop scan"
      ' 
      ' tsBtnSep1
      ' 
      tsBtnSep1.Name = "tsBtnSep1"
      tsBtnSep1.Size = New Size(6, 40)
      ' 
      ' tsBtnHideOffline
      ' 
      tsBtnHideOffline.Checked = True
      tsBtnHideOffline.CheckOnClick = True
      tsBtnHideOffline.CheckState = CheckState.Checked
      tsBtnHideOffline.DisplayStyle = ToolStripItemDisplayStyle.Text
      tsBtnHideOffline.Name = "tsBtnHideOffline"
      tsBtnHideOffline.Size = New Size(47, 37)
      tsBtnHideOffline.Text = "Offline"
      tsBtnHideOffline.ToolTipText = "Hide offline IP's"
      ' 
      ' tsBtnHideHostname
      ' 
      tsBtnHideHostname.CheckOnClick = True
      tsBtnHideHostname.DisplayStyle = ToolStripItemDisplayStyle.Text
      tsBtnHideHostname.Name = "tsBtnHideHostname"
      tsBtnHideHostname.Size = New Size(66, 37)
      tsBtnHideHostname.Text = "Hostname"
      tsBtnHideHostname.ToolTipText = "Hide the Hostname column"
      ' 
      ' tsBtnHideMAC
      ' 
      tsBtnHideMAC.CheckOnClick = True
      tsBtnHideMAC.DisplayStyle = ToolStripItemDisplayStyle.Text
      tsBtnHideMAC.Name = "tsBtnHideMAC"
      tsBtnHideMAC.Size = New Size(38, 37)
      tsBtnHideMAC.Text = "MAC"
      tsBtnHideMAC.ToolTipText = "Hide the MAC Address column"
      ' 
      ' tsBtnHideVendor
      ' 
      tsBtnHideVendor.CheckOnClick = True
      tsBtnHideVendor.DisplayStyle = ToolStripItemDisplayStyle.Text
      tsBtnHideVendor.Name = "tsBtnHideVendor"
      tsBtnHideVendor.Size = New Size(48, 37)
      tsBtnHideVendor.Text = "Vendor"
      tsBtnHideVendor.ToolTipText = "Hide the Vendor column"
      ' 
      ' tsBtnSep2
      ' 
      tsBtnSep2.Name = "tsBtnSep2"
      tsBtnSep2.Size = New Size(6, 40)
      ' 
      ' tsTxtBoxSearch
      ' 
      tsTxtBoxSearch.Name = "tsTxtBoxSearch"
      tsTxtBoxSearch.Size = New Size(200, 40)
      ' 
      ' tsBtnExport
      ' 
      tsBtnExport.DisplayStyle = ToolStripItemDisplayStyle.Text
      tsBtnExport.Name = "tsBtnExport"
      tsBtnExport.Size = New Size(44, 37)
      tsBtnExport.Text = "Export"
      ' 
      ' tsBtnReport
      ' 
      tsBtnReport.DisplayStyle = ToolStripItemDisplayStyle.Text
      tsBtnReport.Name = "tsBtnReport"
      tsBtnReport.Size = New Size(46, 37)
      tsBtnReport.Text = "Report"
      ' 
      ' txbtnAutoSnap
      ' 
      txbtnAutoSnap.DisplayStyle = ToolStripItemDisplayStyle.Text
      txbtnAutoSnap.Name = "txbtnAutoSnap"
      txbtnAutoSnap.Size = New Size(37, 37)
      txbtnAutoSnap.Text = "Auto"
      ' 
      ' scNetScan
      ' 
      scNetScan.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
      scNetScan.FixedPanel = FixedPanel.Panel1
      scNetScan.Location = New Point(0, 43)
      scNetScan.Name = "scNetScan"
      ' 
      ' scNetScan.Panel1
      ' 
      scNetScan.Panel1.Controls.Add(grpBoxIPRange)
      scNetScan.Panel1.Controls.Add(grpBoxAutoSnaphot)
      scNetScan.Panel1MinSize = 170
      ' 
      ' scNetScan.Panel2
      ' 
      scNetScan.Panel2.Controls.Add(lvDevices)
      scNetScan.Size = New Size(1184, 490)
      scNetScan.SplitterDistance = 210
      scNetScan.TabIndex = 2
      ' 
      ' grpBoxAutoSnaphot
      ' 
      grpBoxAutoSnaphot.Controls.Add(lblSnapInfo)
      grpBoxAutoSnaphot.Controls.Add(lblMinutes)
      grpBoxAutoSnaphot.Controls.Add(lblFileName)
      grpBoxAutoSnaphot.Controls.Add(numUpDownMinutes)
      grpBoxAutoSnaphot.Controls.Add(txtBoxSnapFileName)
      grpBoxAutoSnaphot.Dock = DockStyle.Bottom
      grpBoxAutoSnaphot.Location = New Point(0, 340)
      grpBoxAutoSnaphot.Name = "grpBoxAutoSnaphot"
      grpBoxAutoSnaphot.Size = New Size(210, 150)
      grpBoxAutoSnaphot.TabIndex = 4
      grpBoxAutoSnaphot.TabStop = False
      grpBoxAutoSnaphot.Text = "Auto Snaphot"
      ' 
      ' lblSnapInfo
      ' 
      lblSnapInfo.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
      lblSnapInfo.AutoEllipsis = True
      lblSnapInfo.Location = New Point(7, 108)
      lblSnapInfo.Name = "lblSnapInfo"
      lblSnapInfo.Size = New Size(196, 36)
      lblSnapInfo.TabIndex = 4
      lblSnapInfo.UseMnemonic = False
      ' 
      ' lblMinutes
      ' 
      lblMinutes.Location = New Point(7, 78)
      lblMinutes.Name = "lblMinutes"
      lblMinutes.Size = New Size(112, 17)
      lblMinutes.TabIndex = 3
      lblMinutes.Text = "Every (minutes):"
      ' 
      ' lblFileName
      ' 
      lblFileName.Location = New Point(7, 24)
      lblFileName.Name = "lblFileName"
      lblFileName.Size = New Size(107, 17)
      lblFileName.TabIndex = 2
      lblFileName.Text = "File name:"
      ' 
      ' numUpDownMinutes
      ' 
      numUpDownMinutes.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
      numUpDownMinutes.Increment = New Decimal(New Integer() {10, 0, 0, 0})
      numUpDownMinutes.Location = New Point(125, 76)
      numUpDownMinutes.Name = "numUpDownMinutes"
      numUpDownMinutes.Size = New Size(75, 23)
      numUpDownMinutes.TabIndex = 1
      ' 
      ' txtBoxSnapFileName
      ' 
      txtBoxSnapFileName.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
      txtBoxSnapFileName.Location = New Point(10, 45)
      txtBoxSnapFileName.Name = "txtBoxSnapFileName"
      txtBoxSnapFileName.Size = New Size(190, 23)
      txtBoxSnapFileName.TabIndex = 0
      txtBoxSnapFileName.Text = "NetScan"
      ' 
      ' grpBoxIPRange
      ' 
      grpBoxIPRange.Controls.Add(txtBoxIPRange)
      grpBoxIPRange.Controls.Add(lblIPRangeInfo)
      grpBoxIPRange.Controls.Add(tsIPRange)
      grpBoxIPRange.Dock = DockStyle.Fill
      grpBoxIPRange.Location = New Point(0, 0)
      grpBoxIPRange.Name = "grpBoxIPRange"
      grpBoxIPRange.Size = New Size(210, 340)
      grpBoxIPRange.TabIndex = 3
      grpBoxIPRange.TabStop = False
      grpBoxIPRange.Text = "IP Range"
      ' 
      ' txtBoxIPRange
      ' 
      txtBoxIPRange.AcceptsReturn = True
      txtBoxIPRange.BackColor = Color.AliceBlue
      txtBoxIPRange.ContextMenuStrip = contextMnuIP
      txtBoxIPRange.Dock = DockStyle.Fill
      txtBoxIPRange.Location = New Point(3, 47)
      txtBoxIPRange.Multiline = True
      txtBoxIPRange.Name = "txtBoxIPRange"
      txtBoxIPRange.ScrollBars = ScrollBars.Vertical
      txtBoxIPRange.Size = New Size(204, 268)
      txtBoxIPRange.TabIndex = 3
      txtBoxIPRange.WordWrap = False
      ' 
      ' lblIPRangeInfo
      ' 
      lblIPRangeInfo.Dock = DockStyle.Bottom
      lblIPRangeInfo.Location = New Point(3, 315)
      lblIPRangeInfo.Name = "lblIPRangeInfo"
      lblIPRangeInfo.Size = New Size(204, 22)
      lblIPRangeInfo.TabIndex = 4
      lblIPRangeInfo.TextAlign = ContentAlignment.MiddleLeft
      ' 
      ' tsIPRange
      ' 
      tsIPRange.GripStyle = ToolStripGripStyle.Hidden
      tsIPRange.Items.AddRange(New ToolStripItem() {tsBtnIPRescan, tsBtnIPLoadPreset, tsBtnIPSavePreset})
      tsIPRange.Location = New Point(3, 19)
      tsIPRange.Name = "tsIPRange"
      tsIPRange.Size = New Size(204, 28)
      tsIPRange.TabIndex = 5
      ' 
      ' tsBtnIPRescan
      ' 
      tsBtnIPRescan.DisplayStyle = ToolStripItemDisplayStyle.Text
      tsBtnIPRescan.Name = "tsBtnIPRescan"
      tsBtnIPRescan.Size = New Size(48, 25)
      tsBtnIPRescan.Text = "Rescan"
      tsBtnIPRescan.ToolTipText = "Replace the ranges with the local networks"
      ' 
      ' tsBtnIPLoadPreset
      ' 
      tsBtnIPLoadPreset.DisplayStyle = ToolStripItemDisplayStyle.Text
      tsBtnIPLoadPreset.Name = "tsBtnIPLoadPreset"
      tsBtnIPLoadPreset.Size = New Size(72, 25)
      tsBtnIPLoadPreset.Text = "Load preset"
      tsBtnIPLoadPreset.ToolTipText = "Load preset"
      ' 
      ' tsBtnIPSavePreset
      ' 
      tsBtnIPSavePreset.DisplayStyle = ToolStripItemDisplayStyle.Text
      tsBtnIPSavePreset.Name = "tsBtnIPSavePreset"
      tsBtnIPSavePreset.Size = New Size(84, 25)
      tsBtnIPSavePreset.Text = "Save as preset"
      tsBtnIPSavePreset.ToolTipText = "Save as preset"
      ' 
      ' contextMnuIP
      ' 
      contextMnuIP.Items.AddRange(New ToolStripItem() {contextMnuIP_rescan, contextMnuIP_SaveAsPreset, contextMnuIP_LoadPreset})
      contextMnuIP.Name = "contextMnuIP"
      contextMnuIP.Size = New Size(148, 70)
      ' 
      ' contextMnuIP_rescan
      ' 
      contextMnuIP_rescan.Name = "contextMnuIP_rescan"
      contextMnuIP_rescan.Size = New Size(147, 22)
      contextMnuIP_rescan.Text = "Rescan"
      ' 
      ' contextMnuIP_SaveAsPreset
      ' 
      contextMnuIP_SaveAsPreset.Name = "contextMnuIP_SaveAsPreset"
      contextMnuIP_SaveAsPreset.Size = New Size(147, 22)
      contextMnuIP_SaveAsPreset.Text = "Save as preset"
      ' 
      ' contextMnuIP_LoadPreset
      ' 
      contextMnuIP_LoadPreset.Name = "contextMnuIP_LoadPreset"
      contextMnuIP_LoadPreset.Size = New Size(147, 22)
      contextMnuIP_LoadPreset.Text = "Load preset"
      ' 
      ' lvDevices
      ' 
      lvDevices.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
      lvDevices.BackColor = Color.AliceBlue
      lvDevices.Location = New Point(0, 3)
      lvDevices.Name = "lvDevices"
      lvDevices.Size = New Size(970, 487)
      lvDevices.TabIndex = 0
      lvDevices.UseCompatibleStateImageBehavior = False
      ' 
      ' frmNetScan
      ' 
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      BackColor = Color.Azure
      ClientSize = New Size(1184, 561)
      Controls.Add(scNetScan)
      Controls.Add(tsBtn)
      Name = "frmNetScan"
      StartPosition = FormStartPosition.CenterScreen
      Text = "NetScan"
      tsBtn.ResumeLayout(False)
      tsBtn.PerformLayout()
      scNetScan.Panel1.ResumeLayout(False)
      scNetScan.Panel2.ResumeLayout(False)
      CType(scNetScan, ComponentModel.ISupportInitialize).EndInit()
      scNetScan.ResumeLayout(False)
      grpBoxAutoSnaphot.ResumeLayout(False)
      grpBoxAutoSnaphot.PerformLayout()
      CType(numUpDownMinutes, ComponentModel.ISupportInitialize).EndInit()
      grpBoxIPRange.ResumeLayout(False)
      grpBoxIPRange.PerformLayout()
      tsIPRange.ResumeLayout(False)
      tsIPRange.PerformLayout()
      contextMnuIP.ResumeLayout(False)
      ResumeLayout(False)
   End Sub

   Friend WithEvents tsBtn As ToolStrip
   Friend WithEvents scNetScan As SplitContainer
   Friend WithEvents lvDevices As ListView
   Friend WithEvents tsBtnScan As ToolStripButton
   Friend WithEvents tsBtnHideOffline As ToolStripButton
   Friend WithEvents tsBtnSep1 As ToolStripSeparator
   Friend WithEvents tsBtnSep2 As ToolStripSeparator
   Friend WithEvents tsBtnHideMAC As ToolStripButton
   Friend WithEvents tsBtnHideHostname As ToolStripButton
   Friend WithEvents tsBtnHideVendor As ToolStripButton
   Friend WithEvents contextMnuIP As ContextMenuStrip
   Friend WithEvents contextMnuIP_rescan As ToolStripMenuItem
   Friend WithEvents contextMnuIP_SaveAsPreset As ToolStripMenuItem
   Friend WithEvents contextMnuIP_LoadPreset As ToolStripMenuItem
   Friend WithEvents grpBoxIPRange As GroupBox
   Friend WithEvents txtBoxIPRange As TextBox
   Friend WithEvents tsBtnPause As ToolStripButton
   Friend WithEvents tsBtnStop As ToolStripButton
   Friend WithEvents tsTxtBoxSearch As ToolStripTextBox
   Friend WithEvents tsBtnReport As ToolStripButton
   Friend WithEvents tsBtnExport As ToolStripButton
   Friend WithEvents txbtnAutoSnap As ToolStripButton
   Friend WithEvents grpBoxAutoSnaphot As GroupBox
   Friend WithEvents lblFileName As Label
   Friend WithEvents numUpDownMinutes As NumericUpDown
   Friend WithEvents txtBoxSnapFileName As TextBox
   Friend WithEvents lblMinutes As Label
   Friend WithEvents lblSnapInfo As Label
   Friend WithEvents lblIPRangeInfo As Label
   Friend WithEvents tsIPRange As ToolStrip
   Friend WithEvents tsBtnIPRescan As ToolStripButton
   Friend WithEvents tsBtnIPLoadPreset As ToolStripButton
   Friend WithEvents tsBtnIPSavePreset As ToolStripButton

End Class
