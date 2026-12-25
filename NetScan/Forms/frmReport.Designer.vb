<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmReport
   Inherits System.Windows.Forms.Form

   'Form overrides dispose to clean up the component list.
   <System.Diagnostics.DebuggerNonUserCode()> _
   Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
   <System.Diagnostics.DebuggerStepThrough()> _
   Private Sub InitializeComponent()
      lvReport = New ListView()
      tsTools = New ToolStrip()
      tsbtnSave = New ToolStripButton()
      tsTools.SuspendLayout()
      SuspendLayout()
      ' 
      ' lvReport
      ' 
      lvReport.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
      lvReport.Location = New Point(63, 24)
      lvReport.Name = "lvReport"
      lvReport.Size = New Size(909, 425)
      lvReport.TabIndex = 0
      lvReport.UseCompatibleStateImageBehavior = False
      ' 
      ' tsTools
      ' 
      tsTools.Dock = DockStyle.Left
      tsTools.Items.AddRange(New ToolStripItem() {tsbtnSave})
      tsTools.Location = New Point(0, 0)
      tsTools.Name = "tsTools"
      tsTools.Size = New Size(24, 461)
      tsTools.TabIndex = 1
      tsTools.Text = "ToolStrip1"
      ' 
      ' tsbtnSave
      ' 
      tsbtnSave.DisplayStyle = ToolStripItemDisplayStyle.Image
      tsbtnSave.Name = "tsbtnSave"
      tsbtnSave.Size = New Size(21, 4)
      tsbtnSave.Text = "ToolStripButton1"
      ' 
      ' frmReport
      ' 
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      ClientSize = New Size(984, 461)
      Controls.Add(tsTools)
      Controls.Add(lvReport)
      Name = "frmReport"
      StartPosition = FormStartPosition.CenterParent
      Text = "Report"
      tsTools.ResumeLayout(False)
      tsTools.PerformLayout()
      ResumeLayout(False)
      PerformLayout()
   End Sub

   Friend WithEvents lvReport As ListView
   Friend WithEvents tsTools As ToolStrip
   Friend WithEvents tsbtnSave As ToolStripButton
End Class
