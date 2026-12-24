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
      SuspendLayout()
      ' 
      ' lvReport
      ' 
      lvReport.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
      lvReport.Location = New Point(12, 12)
      lvReport.Name = "lvReport"
      lvReport.Size = New Size(860, 437)
      lvReport.TabIndex = 0
      lvReport.UseCompatibleStateImageBehavior = False
      ' 
      ' frmReport
      ' 
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      ClientSize = New Size(884, 461)
      Controls.Add(lvReport)
      Name = "frmReport"
      StartPosition = FormStartPosition.CenterParent
      Text = "frmReport"
      ResumeLayout(False)
   End Sub

   Friend WithEvents lvReport As ListView
End Class
