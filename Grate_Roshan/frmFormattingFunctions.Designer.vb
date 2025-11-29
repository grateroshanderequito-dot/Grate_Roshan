<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmFormattingFunctions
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
        Me.lblResultCustom = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnFormatCustom = New System.Windows.Forms.Button()
        Me.lblResultPercent = New System.Windows.Forms.Label()
        Me.btnFormatPercent = New System.Windows.Forms.Button()
        Me.lblResultCurrency = New System.Windows.Forms.Label()
        Me.btnFormatCurrency = New System.Windows.Forms.Button()
        Me.lblResultNumber = New System.Windows.Forms.Label()
        Me.btnFormatNumber = New System.Windows.Forms.Button()
        Me.txtNumber = New System.Windows.Forms.TextBox()
        Me.lblNumericTitle = New System.Windows.Forms.Label()
        Me.lblNumber = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.lblResultDate = New System.Windows.Forms.Label()
        Me.btnFormatDate = New System.Windows.Forms.Button()
        Me.dtpDate = New System.Windows.Forms.DateTimePicker()
        Me.lblDateDesc = New System.Windows.Forms.Label()
        Me.lblDateTitle = New System.Windows.Forms.Label()
        Me.lblResultCustom.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblResultCustom
        '
        Me.lblResultCustom.BackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblResultCustom.Controls.Add(Me.Label1)
        Me.lblResultCustom.Controls.Add(Me.btnFormatCustom)
        Me.lblResultCustom.Controls.Add(Me.lblResultPercent)
        Me.lblResultCustom.Controls.Add(Me.btnFormatPercent)
        Me.lblResultCustom.Controls.Add(Me.lblResultCurrency)
        Me.lblResultCustom.Controls.Add(Me.btnFormatCurrency)
        Me.lblResultCustom.Controls.Add(Me.lblResultNumber)
        Me.lblResultCustom.Controls.Add(Me.btnFormatNumber)
        Me.lblResultCustom.Controls.Add(Me.txtNumber)
        Me.lblResultCustom.Controls.Add(Me.lblNumericTitle)
        Me.lblResultCustom.Controls.Add(Me.lblNumber)
        Me.lblResultCustom.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblResultCustom.Location = New System.Drawing.Point(12, 12)
        Me.lblResultCustom.Name = "lblResultCustom"
        Me.lblResultCustom.Size = New System.Drawing.Size(463, 544)
        Me.lblResultCustom.TabIndex = 0
        Me.lblResultCustom.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.ForeColor = System.Drawing.Color.NavajoWhite
        Me.Label1.Location = New System.Drawing.Point(175, 400)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(200, 23)
        Me.Label1.TabIndex = 10
        Me.Label1.Text = "Custom Format result:"
        '
        'btnFormatCustom
        '
        Me.btnFormatCustom.BackColor = System.Drawing.Color.DimGray
        Me.btnFormatCustom.ForeColor = System.Drawing.Color.NavajoWhite
        Me.btnFormatCustom.Location = New System.Drawing.Point(20, 400)
        Me.btnFormatCustom.Name = "btnFormatCustom"
        Me.btnFormatCustom.Size = New System.Drawing.Size(145, 85)
        Me.btnFormatCustom.TabIndex = 9
        Me.btnFormatCustom.Text = "Format (Custom Pattern)"
        Me.btnFormatCustom.UseVisualStyleBackColor = False
        '
        'lblResultPercent
        '
        Me.lblResultPercent.AutoSize = True
        Me.lblResultPercent.BackColor = System.Drawing.Color.Transparent
        Me.lblResultPercent.ForeColor = System.Drawing.Color.NavajoWhite
        Me.lblResultPercent.Location = New System.Drawing.Point(175, 332)
        Me.lblResultPercent.Name = "lblResultPercent"
        Me.lblResultPercent.Size = New System.Drawing.Size(169, 23)
        Me.lblResultPercent.TabIndex = 8
        Me.lblResultPercent.Text = "Percentage result:"
        '
        'btnFormatPercent
        '
        Me.btnFormatPercent.BackColor = System.Drawing.Color.DimGray
        Me.btnFormatPercent.ForeColor = System.Drawing.Color.NavajoWhite
        Me.btnFormatPercent.Location = New System.Drawing.Point(20, 332)
        Me.btnFormatPercent.Name = "btnFormatPercent"
        Me.btnFormatPercent.Size = New System.Drawing.Size(145, 59)
        Me.btnFormatPercent.TabIndex = 7
        Me.btnFormatPercent.Text = "Format Percent"
        Me.btnFormatPercent.UseVisualStyleBackColor = False
        '
        'lblResultCurrency
        '
        Me.lblResultCurrency.AutoSize = True
        Me.lblResultCurrency.BackColor = System.Drawing.Color.Transparent
        Me.lblResultCurrency.ForeColor = System.Drawing.Color.NavajoWhite
        Me.lblResultCurrency.Location = New System.Drawing.Point(175, 261)
        Me.lblResultCurrency.Name = "lblResultCurrency"
        Me.lblResultCurrency.Size = New System.Drawing.Size(149, 23)
        Me.lblResultCurrency.TabIndex = 6
        Me.lblResultCurrency.Text = "Currency result:"
        '
        'btnFormatCurrency
        '
        Me.btnFormatCurrency.BackColor = System.Drawing.Color.DimGray
        Me.btnFormatCurrency.ForeColor = System.Drawing.Color.NavajoWhite
        Me.btnFormatCurrency.Location = New System.Drawing.Point(20, 261)
        Me.btnFormatCurrency.Name = "btnFormatCurrency"
        Me.btnFormatCurrency.Size = New System.Drawing.Size(145, 59)
        Me.btnFormatCurrency.TabIndex = 5
        Me.btnFormatCurrency.Text = "Format Currency"
        Me.btnFormatCurrency.UseVisualStyleBackColor = False
        '
        'lblResultNumber
        '
        Me.lblResultNumber.AutoSize = True
        Me.lblResultNumber.BackColor = System.Drawing.Color.Transparent
        Me.lblResultNumber.ForeColor = System.Drawing.Color.NavajoWhite
        Me.lblResultNumber.Location = New System.Drawing.Point(180, 192)
        Me.lblResultNumber.Name = "lblResultNumber"
        Me.lblResultNumber.Size = New System.Drawing.Size(172, 23)
        Me.lblResultNumber.TabIndex = 4
        Me.lblResultNumber.Text = "Formatted number:"
        '
        'btnFormatNumber
        '
        Me.btnFormatNumber.BackColor = System.Drawing.Color.DimGray
        Me.btnFormatNumber.ForeColor = System.Drawing.Color.NavajoWhite
        Me.btnFormatNumber.Location = New System.Drawing.Point(20, 192)
        Me.btnFormatNumber.Name = "btnFormatNumber"
        Me.btnFormatNumber.Size = New System.Drawing.Size(145, 59)
        Me.btnFormatNumber.TabIndex = 3
        Me.btnFormatNumber.Text = "Format Number"
        Me.btnFormatNumber.UseVisualStyleBackColor = False
        '
        'txtNumber
        '
        Me.txtNumber.Location = New System.Drawing.Point(68, 128)
        Me.txtNumber.Name = "txtNumber"
        Me.txtNumber.Size = New System.Drawing.Size(320, 30)
        Me.txtNumber.TabIndex = 2
        '
        'lblNumericTitle
        '
        Me.lblNumericTitle.AutoSize = True
        Me.lblNumericTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblNumericTitle.ForeColor = System.Drawing.Color.NavajoWhite
        Me.lblNumericTitle.Location = New System.Drawing.Point(88, 52)
        Me.lblNumericTitle.Name = "lblNumericTitle"
        Me.lblNumericTitle.Size = New System.Drawing.Size(264, 23)
        Me.lblNumericTitle.TabIndex = 1
        Me.lblNumericTitle.Text = "Numeric Formatting Functions"
        '
        'lblNumber
        '
        Me.lblNumber.AutoSize = True
        Me.lblNumber.BackColor = System.Drawing.Color.Transparent
        Me.lblNumber.ForeColor = System.Drawing.Color.NavajoWhite
        Me.lblNumber.Location = New System.Drawing.Point(64, 102)
        Me.lblNumber.Name = "lblNumber"
        Me.lblNumber.Size = New System.Drawing.Size(145, 23)
        Me.lblNumber.TabIndex = 0
        Me.lblNumber.Text = "Enter a Number:"
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.GroupBox2.Controls.Add(Me.lblResultDate)
        Me.GroupBox2.Controls.Add(Me.btnFormatDate)
        Me.GroupBox2.Controls.Add(Me.dtpDate)
        Me.GroupBox2.Controls.Add(Me.lblDateDesc)
        Me.GroupBox2.Controls.Add(Me.lblDateTitle)
        Me.GroupBox2.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(481, 12)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(491, 544)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        '
        'lblResultDate
        '
        Me.lblResultDate.AutoSize = True
        Me.lblResultDate.BackColor = System.Drawing.Color.Transparent
        Me.lblResultDate.ForeColor = System.Drawing.Color.NavajoWhite
        Me.lblResultDate.Location = New System.Drawing.Point(43, 286)
        Me.lblResultDate.Name = "lblResultDate"
        Me.lblResultDate.Size = New System.Drawing.Size(144, 23)
        Me.lblResultDate.TabIndex = 5
        Me.lblResultDate.Text = "Formatted date"
        '
        'btnFormatDate
        '
        Me.btnFormatDate.BackColor = System.Drawing.Color.DimGray
        Me.btnFormatDate.ForeColor = System.Drawing.Color.NavajoWhite
        Me.btnFormatDate.Location = New System.Drawing.Point(122, 217)
        Me.btnFormatDate.Name = "btnFormatDate"
        Me.btnFormatDate.Size = New System.Drawing.Size(247, 34)
        Me.btnFormatDate.TabIndex = 4
        Me.btnFormatDate.Text = "Format Date Time"
        Me.btnFormatDate.UseVisualStyleBackColor = False
        '
        'dtpDate
        '
        Me.dtpDate.Location = New System.Drawing.Point(47, 148)
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Size = New System.Drawing.Size(342, 30)
        Me.dtpDate.TabIndex = 3
        '
        'lblDateDesc
        '
        Me.lblDateDesc.AutoSize = True
        Me.lblDateDesc.BackColor = System.Drawing.Color.Transparent
        Me.lblDateDesc.ForeColor = System.Drawing.Color.NavajoWhite
        Me.lblDateDesc.Location = New System.Drawing.Point(43, 108)
        Me.lblDateDesc.Name = "lblDateDesc"
        Me.lblDateDesc.Size = New System.Drawing.Size(216, 23)
        Me.lblDateDesc.TabIndex = 1
        Me.lblDateDesc.Text = "Select a date to format:"
        '
        'lblDateTitle
        '
        Me.lblDateTitle.AutoSize = True
        Me.lblDateTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblDateTitle.ForeColor = System.Drawing.Color.NavajoWhite
        Me.lblDateTitle.Location = New System.Drawing.Point(144, 52)
        Me.lblDateTitle.Name = "lblDateTitle"
        Me.lblDateTitle.Size = New System.Drawing.Size(225, 23)
        Me.lblDateTitle.TabIndex = 0
        Me.lblDateTitle.Text = "Date and Time Formatting"
        '
        'frmFormattingFunctions
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.Grate_Roshan.My.Resources.Resources.w6t5bg
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(984, 568)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.lblResultCustom)
        Me.Name = "frmFormattingFunctions"
        Me.Text = "Formatting Functions"
        Me.lblResultCustom.ResumeLayout(False)
        Me.lblResultCustom.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lblResultCustom As GroupBox
    Friend WithEvents lblNumber As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents txtNumber As TextBox
    Friend WithEvents lblNumericTitle As Label
    Friend WithEvents btnFormatCurrency As Button
    Friend WithEvents lblResultNumber As Label
    Friend WithEvents btnFormatNumber As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents btnFormatCustom As Button
    Friend WithEvents lblResultPercent As Label
    Friend WithEvents btnFormatPercent As Button
    Friend WithEvents lblResultCurrency As Label
    Friend WithEvents lblDateTitle As Label
    Friend WithEvents lblDateDesc As Label
    Friend WithEvents lblResultDate As Label
    Friend WithEvents btnFormatDate As Button
    Friend WithEvents dtpDate As DateTimePicker
End Class
