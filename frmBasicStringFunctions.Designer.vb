<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBasicStringFunctions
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
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lblResultChr = New System.Windows.Forms.Label()
        Me.lblResultAsc = New System.Windows.Forms.Label()
        Me.btnShowAscChr = New System.Windows.Forms.Button()
        Me.txtAscii = New System.Windows.Forms.TextBox()
        Me.lblAscii = New System.Windows.Forms.Label()
        Me.txtChar = New System.Windows.Forms.TextBox()
        Me.lblChar = New System.Windows.Forms.Label()
        Me.lblAscChrTitle = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.lstFilterResult = New System.Windows.Forms.ListBox()
        Me.btnRunFilter = New System.Windows.Forms.Button()
        Me.txtKeyword = New System.Windows.Forms.TextBox()
        Me.lblKeyword = New System.Windows.Forms.Label()
        Me.txtFilterArray = New System.Windows.Forms.TextBox()
        Me.lblArray = New System.Windows.Forms.Label()
        Me.lblFilterDesc = New System.Windows.Forms.Label()
        Me.lblFilterTitle = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.GroupBox1.Controls.Add(Me.lblResultChr)
        Me.GroupBox1.Controls.Add(Me.lblResultAsc)
        Me.GroupBox1.Controls.Add(Me.btnShowAscChr)
        Me.GroupBox1.Controls.Add(Me.txtAscii)
        Me.GroupBox1.Controls.Add(Me.lblAscii)
        Me.GroupBox1.Controls.Add(Me.txtChar)
        Me.GroupBox1.Controls.Add(Me.lblChar)
        Me.GroupBox1.Controls.Add(Me.lblAscChrTitle)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(452, 544)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'lblResultChr
        '
        Me.lblResultChr.AutoSize = True
        Me.lblResultChr.BackColor = System.Drawing.Color.Transparent
        Me.lblResultChr.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblResultChr.ForeColor = System.Drawing.Color.NavajoWhite
        Me.lblResultChr.Location = New System.Drawing.Point(20, 388)
        Me.lblResultChr.Name = "lblResultChr"
        Me.lblResultChr.Size = New System.Drawing.Size(106, 23)
        Me.lblResultChr.TabIndex = 7
        Me.lblResultChr.Text = "char result"
        '
        'lblResultAsc
        '
        Me.lblResultAsc.AutoSize = True
        Me.lblResultAsc.BackColor = System.Drawing.Color.Transparent
        Me.lblResultAsc.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblResultAsc.ForeColor = System.Drawing.Color.NavajoWhite
        Me.lblResultAsc.Location = New System.Drawing.Point(20, 356)
        Me.lblResultAsc.Name = "lblResultAsc"
        Me.lblResultAsc.Size = New System.Drawing.Size(105, 23)
        Me.lblResultAsc.TabIndex = 6
        Me.lblResultAsc.Text = "ascii result"
        '
        'btnShowAscChr
        '
        Me.btnShowAscChr.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnShowAscChr.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnShowAscChr.ForeColor = System.Drawing.Color.NavajoWhite
        Me.btnShowAscChr.Location = New System.Drawing.Point(109, 293)
        Me.btnShowAscChr.Name = "btnShowAscChr"
        Me.btnShowAscChr.Size = New System.Drawing.Size(174, 40)
        Me.btnShowAscChr.TabIndex = 5
        Me.btnShowAscChr.Text = "Show Results"
        Me.btnShowAscChr.UseVisualStyleBackColor = False
        '
        'txtAscii
        '
        Me.txtAscii.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAscii.Location = New System.Drawing.Point(24, 238)
        Me.txtAscii.Name = "txtAscii"
        Me.txtAscii.Size = New System.Drawing.Size(325, 30)
        Me.txtAscii.TabIndex = 4
        '
        'lblAscii
        '
        Me.lblAscii.AutoSize = True
        Me.lblAscii.BackColor = System.Drawing.Color.Transparent
        Me.lblAscii.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAscii.ForeColor = System.Drawing.Color.NavajoWhite
        Me.lblAscii.Location = New System.Drawing.Point(20, 201)
        Me.lblAscii.Name = "lblAscii"
        Me.lblAscii.Size = New System.Drawing.Size(179, 23)
        Me.lblAscii.TabIndex = 3
        Me.lblAscii.Text = "Enter an ASCII Value:"
        '
        'txtChar
        '
        Me.txtChar.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtChar.Location = New System.Drawing.Point(24, 134)
        Me.txtChar.Name = "txtChar"
        Me.txtChar.Size = New System.Drawing.Size(325, 30)
        Me.txtChar.TabIndex = 2
        '
        'lblChar
        '
        Me.lblChar.AutoSize = True
        Me.lblChar.BackColor = System.Drawing.Color.Transparent
        Me.lblChar.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblChar.ForeColor = System.Drawing.Color.NavajoWhite
        Me.lblChar.Location = New System.Drawing.Point(20, 94)
        Me.lblChar.Name = "lblChar"
        Me.lblChar.Size = New System.Drawing.Size(168, 23)
        Me.lblChar.TabIndex = 1
        Me.lblChar.Text = "Enter a Character:"
        '
        'lblAscChrTitle
        '
        Me.lblAscChrTitle.AutoSize = True
        Me.lblAscChrTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblAscChrTitle.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAscChrTitle.ForeColor = System.Drawing.Color.NavajoWhite
        Me.lblAscChrTitle.Location = New System.Drawing.Point(129, 31)
        Me.lblAscChrTitle.Name = "lblAscChrTitle"
        Me.lblAscChrTitle.Size = New System.Drawing.Size(220, 23)
        Me.lblAscChrTitle.TabIndex = 0
        Me.lblAscChrTitle.Text = "Asc() and Chr() Functions"
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.GroupBox2.Controls.Add(Me.lstFilterResult)
        Me.GroupBox2.Controls.Add(Me.btnRunFilter)
        Me.GroupBox2.Controls.Add(Me.txtKeyword)
        Me.GroupBox2.Controls.Add(Me.lblKeyword)
        Me.GroupBox2.Controls.Add(Me.txtFilterArray)
        Me.GroupBox2.Controls.Add(Me.lblArray)
        Me.GroupBox2.Controls.Add(Me.lblFilterDesc)
        Me.GroupBox2.Controls.Add(Me.lblFilterTitle)
        Me.GroupBox2.Location = New System.Drawing.Point(470, 12)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(502, 544)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        '
        'lstFilterResult
        '
        Me.lstFilterResult.BackColor = System.Drawing.Color.DimGray
        Me.lstFilterResult.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lstFilterResult.ForeColor = System.Drawing.Color.NavajoWhite
        Me.lstFilterResult.FormattingEnabled = True
        Me.lstFilterResult.ItemHeight = 23
        Me.lstFilterResult.Location = New System.Drawing.Point(155, 348)
        Me.lstFilterResult.Name = "lstFilterResult"
        Me.lstFilterResult.Size = New System.Drawing.Size(217, 142)
        Me.lstFilterResult.TabIndex = 7
        '
        'btnRunFilter
        '
        Me.btnRunFilter.BackColor = System.Drawing.Color.DimGray
        Me.btnRunFilter.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRunFilter.ForeColor = System.Drawing.Color.NavajoWhite
        Me.btnRunFilter.Location = New System.Drawing.Point(186, 295)
        Me.btnRunFilter.Name = "btnRunFilter"
        Me.btnRunFilter.Size = New System.Drawing.Size(144, 36)
        Me.btnRunFilter.TabIndex = 6
        Me.btnRunFilter.Text = "Run Filter"
        Me.btnRunFilter.UseVisualStyleBackColor = False
        '
        'txtKeyword
        '
        Me.txtKeyword.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtKeyword.Location = New System.Drawing.Point(155, 236)
        Me.txtKeyword.Name = "txtKeyword"
        Me.txtKeyword.Size = New System.Drawing.Size(283, 30)
        Me.txtKeyword.TabIndex = 5
        '
        'lblKeyword
        '
        Me.lblKeyword.AutoSize = True
        Me.lblKeyword.BackColor = System.Drawing.Color.Transparent
        Me.lblKeyword.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblKeyword.ForeColor = System.Drawing.Color.NavajoWhite
        Me.lblKeyword.Location = New System.Drawing.Point(28, 236)
        Me.lblKeyword.Name = "lblKeyword"
        Me.lblKeyword.Size = New System.Drawing.Size(86, 23)
        Me.lblKeyword.TabIndex = 4
        Me.lblKeyword.Text = "Keyword:"
        '
        'txtFilterArray
        '
        Me.txtFilterArray.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFilterArray.Location = New System.Drawing.Point(155, 187)
        Me.txtFilterArray.Name = "txtFilterArray"
        Me.txtFilterArray.Size = New System.Drawing.Size(283, 30)
        Me.txtFilterArray.TabIndex = 3
        '
        'lblArray
        '
        Me.lblArray.AutoSize = True
        Me.lblArray.BackColor = System.Drawing.Color.Transparent
        Me.lblArray.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblArray.ForeColor = System.Drawing.Color.NavajoWhite
        Me.lblArray.Location = New System.Drawing.Point(28, 190)
        Me.lblArray.Name = "lblArray"
        Me.lblArray.Size = New System.Drawing.Size(110, 23)
        Me.lblArray.TabIndex = 2
        Me.lblArray.Text = "Array Input:"
        '
        'lblFilterDesc
        '
        Me.lblFilterDesc.AutoSize = True
        Me.lblFilterDesc.BackColor = System.Drawing.Color.Transparent
        Me.lblFilterDesc.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFilterDesc.ForeColor = System.Drawing.Color.NavajoWhite
        Me.lblFilterDesc.Location = New System.Drawing.Point(23, 82)
        Me.lblFilterDesc.Name = "lblFilterDesc"
        Me.lblFilterDesc.Size = New System.Drawing.Size(374, 69)
        Me.lblFilterDesc.TabIndex = 1
        Me.lblFilterDesc.Text = "Enter words separated by commas, then a " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "keyword to search." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "(e.g., ""apple, bana" &
    "na, mango, grape"")"
        '
        'lblFilterTitle
        '
        Me.lblFilterTitle.AutoSize = True
        Me.lblFilterTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblFilterTitle.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFilterTitle.ForeColor = System.Drawing.Color.NavajoWhite
        Me.lblFilterTitle.Location = New System.Drawing.Point(208, 31)
        Me.lblFilterTitle.Name = "lblFilterTitle"
        Me.lblFilterTitle.Size = New System.Drawing.Size(144, 23)
        Me.lblFilterTitle.TabIndex = 0
        Me.lblFilterTitle.Text = "Filter() Function"
        '
        'frmBasicStringFunctions
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveBorder
        Me.BackgroundImage = Global.Grate_Roshan.My.Resources.Resources.w6t5bg
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(984, 568)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmBasicStringFunctions"
        Me.Text = "Basic String Functions"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lblAscChrTitle As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents lblResultChr As Label
    Friend WithEvents lblResultAsc As Label
    Friend WithEvents btnShowAscChr As Button
    Friend WithEvents txtAscii As TextBox
    Friend WithEvents lblAscii As Label
    Friend WithEvents txtChar As TextBox
    Friend WithEvents lblChar As Label
    Friend WithEvents lblFilterTitle As Label
    Friend WithEvents txtFilterArray As TextBox
    Friend WithEvents lblArray As Label
    Friend WithEvents lblFilterDesc As Label
    Friend WithEvents lstFilterResult As ListBox
    Friend WithEvents btnRunFilter As Button
    Friend WithEvents txtKeyword As TextBox
    Friend WithEvents lblKeyword As Label
End Class
