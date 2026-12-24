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
      lblMinutes = New Label()
      lblFileName = New Label()
      numUpDownMinutes = New NumericUpDown()
      txtBoxSnapFileName = New TextBox()
      grpBoxIPRange = New GroupBox()
      txtBoxIPRange = New TextBox()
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
      scNetScan.Panel1.Controls.Add(grpBoxAutoSnaphot)
      scNetScan.Panel1.Controls.Add(grpBoxIPRange)
      ' 
      ' scNetScan.Panel2
      ' 
      scNetScan.Panel2.Controls.Add(lvDevices)
      scNetScan.Size = New Size(1184, 490)
      scNetScan.SplitterDistance = 130
      scNetScan.TabIndex = 2
      ' 
      ' grpBoxAutoSnaphot
      ' 
      grpBoxAutoSnaphot.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
      grpBoxAutoSnaphot.Controls.Add(lblMinutes)
      grpBoxAutoSnaphot.Controls.Add(lblFileName)
      grpBoxAutoSnaphot.Controls.Add(numUpDownMinutes)
      grpBoxAutoSnaphot.Controls.Add(txtBoxSnapFileName)
      grpBoxAutoSnaphot.Location = New Point(3, 362)
      grpBoxAutoSnaphot.Name = "grpBoxAutoSnaphot"
      grpBoxAutoSnaphot.Size = New Size(124, 128)
      grpBoxAutoSnaphot.TabIndex = 4
      grpBoxAutoSnaphot.TabStop = False
      grpBoxAutoSnaphot.Text = "Auto Snaphot"
      ' 
      ' lblMinutes
      ' 
      lblMinutes.Location = New Point(11, 75)
      lblMinutes.Name = "lblMinutes"
      lblMinutes.Size = New Size(107, 17)
      lblMinutes.TabIndex = 3
      lblMinutes.Text = "Minutes:"
      ' 
      ' lblFileName
      ' 
      lblFileName.Location = New Point(11, 19)
      lblFileName.Name = "lblFileName"
      lblFileName.Size = New Size(107, 17)
      lblFileName.TabIndex = 2
      lblFileName.Text = "File Name:"
      ' 
      ' numUpDownMinutes
      ' 
      numUpDownMinutes.Increment = New Decimal(New Integer() {10, 0, 0, 0})
      numUpDownMinutes.Location = New Point(6, 95)
      numUpDownMinutes.Name = "numUpDownMinutes"
      numUpDownMinutes.Size = New Size(112, 23)
      numUpDownMinutes.TabIndex = 1
      ' 
      ' txtBoxSnapFileName
      ' 
      txtBoxSnapFileName.Location = New Point(8, 39)
      txtBoxSnapFileName.Name = "txtBoxSnapFileName"
      txtBoxSnapFileName.Size = New Size(110, 23)
      txtBoxSnapFileName.TabIndex = 0
      txtBoxSnapFileName.Text = "NetScan"
      ' 
      ' grpBoxIPRange
      ' 
      grpBoxIPRange.Controls.Add(txtBoxIPRange)
      grpBoxIPRange.Dock = DockStyle.Top
      grpBoxIPRange.Location = New Point(0, 0)
      grpBoxIPRange.Name = "grpBoxIPRange"
      grpBoxIPRange.Size = New Size(130, 356)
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
      txtBoxIPRange.Location = New Point(3, 19)
      txtBoxIPRange.Multiline = True
      txtBoxIPRange.Name = "txtBoxIPRange"
      txtBoxIPRange.Size = New Size(124, 334)
      txtBoxIPRange.TabIndex = 3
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
      lvDevices.Size = New Size(1048, 487)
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

End Class
