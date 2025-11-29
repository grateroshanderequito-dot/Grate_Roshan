<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Week11_12
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.mnuLesson = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuBasic = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuFormat = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuManipulate = New System.Windows.Forms.ToolStripMenuItem()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackColor = System.Drawing.Color.Transparent
        Me.MenuStrip1.Dock = System.Windows.Forms.DockStyle.None
        Me.MenuStrip1.Font = New System.Drawing.Font("ArcadeClassic", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuLesson, Me.mnuBasic, Me.mnuFormat, Me.mnuManipulate})
        Me.MenuStrip1.Location = New System.Drawing.Point(3, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(1188, 38)
        Me.MenuStrip1.TabIndex = 1
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'mnuLesson
        '
        Me.mnuLesson.ForeColor = System.Drawing.Color.NavajoWhite
        Me.mnuLesson.Name = "mnuLesson"
        Me.mnuLesson.Size = New System.Drawing.Size(123, 34)
        Me.mnuLesson.Text = "LESSON"
        '
        'mnuBasic
        '
        Me.mnuBasic.ForeColor = System.Drawing.Color.NavajoWhite
        Me.mnuBasic.Name = "mnuBasic"
        Me.mnuBasic.Size = New System.Drawing.Size(355, 34)
        Me.mnuBasic.Text = "BASIC STRING FUNCTIONS"
        '
        'mnuFormat
        '
        Me.mnuFormat.ForeColor = System.Drawing.Color.NavajoWhite
        Me.mnuFormat.Name = "mnuFormat"
        Me.mnuFormat.Size = New System.Drawing.Size(335, 34)
        Me.mnuFormat.Text = "FORMATTING FUNCTIONS"
        '
        'mnuManipulate
        '
        Me.mnuManipulate.ForeColor = System.Drawing.Color.NavajoWhite
        Me.mnuManipulate.Name = "mnuManipulate"
        Me.mnuManipulate.Size = New System.Drawing.Size(367, 34)
        Me.mnuManipulate.Text = "MANIPULATION FUNCTIONS"
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.Transparent
        Me.Button1.BackgroundImage = Global.Grate_Roshan.My.Resources.Resources.back_btn
        Me.Button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button1.FlatAppearance.BorderSize = 0
        Me.Button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent
        Me.Button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Location = New System.Drawing.Point(1376, 12)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(63, 48)
        Me.Button1.TabIndex = 0
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Week11_12
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.Grate_Roshan.My.Resources.Resources.vormish__witchhut2
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1451, 782)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Week11_12"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Week 11–12: .NET Framework and MDI"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents mnuLesson As ToolStripMenuItem
    Friend WithEvents mnuBasic As ToolStripMenuItem
    Friend WithEvents mnuFormat As ToolStripMenuItem
    Friend WithEvents mnuManipulate As ToolStripMenuItem
End Class
