<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmManipulationFunctions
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
        Me.PanelTrim = New System.Windows.Forms.Panel()
        Me.lblTrimResult = New System.Windows.Forms.Label()
        Me.btnRunTrim = New System.Windows.Forms.Button()
        Me.txtTrimInput = New System.Windows.Forms.TextBox()
        Me.lblTrimInput = New System.Windows.Forms.Label()
        Me.lblTrimTitle = New System.Windows.Forms.Label()
        Me.btnShowTrim = New System.Windows.Forms.Button()
        Me.btnShowCase = New System.Windows.Forms.Button()
        Me.btnShowReplaceSplit = New System.Windows.Forms.Button()
        Me.btnShowLength = New System.Windows.Forms.Button()
        Me.PanelCase = New System.Windows.Forms.Panel()
        Me.lblReverseResult = New System.Windows.Forms.Label()
        Me.lblLowerResult = New System.Windows.Forms.Label()
        Me.lblUpperResult = New System.Windows.Forms.Label()
        Me.btnRunCase = New System.Windows.Forms.Button()
        Me.txtCaseInput = New System.Windows.Forms.TextBox()
        Me.lblCaseInput = New System.Windows.Forms.Label()
        Me.lblCaseTitle = New System.Windows.Forms.Label()
        Me.PanelReplaceSplit = New System.Windows.Forms.Panel()
        Me.btnRunSplit = New System.Windows.Forms.Button()
        Me.txtNewWord = New System.Windows.Forms.TextBox()
        Me.lblNewWord = New System.Windows.Forms.Label()
        Me.txtFindWord = New System.Windows.Forms.TextBox()
        Me.lblFindWord = New System.Windows.Forms.Label()
        Me.lblReplaceResult = New System.Windows.Forms.Label()
        Me.btnRunReplace = New System.Windows.Forms.Button()
        Me.txtReplaceInput = New System.Windows.Forms.TextBox()
        Me.lblReplaceInput = New System.Windows.Forms.Label()
        Me.lblReplaceSplitTitle = New System.Windows.Forms.Label()
        Me.lstSplitResult = New System.Windows.Forms.ListBox()
        Me.PanelLength = New System.Windows.Forms.Panel()
        Me.lblLengthResult = New System.Windows.Forms.Label()
        Me.btnRunLength = New System.Windows.Forms.Button()
        Me.txtLengthInput = New System.Windows.Forms.TextBox()
        Me.lblLengthInput = New System.Windows.Forms.Label()
        Me.lblLengthTitle = New System.Windows.Forms.Label()
        Me.lblNumericResult = New System.Windows.Forms.Label()
        Me.PanelTrim.SuspendLayout()
        Me.PanelCase.SuspendLayout()
        Me.PanelReplaceSplit.SuspendLayout()
        Me.PanelLength.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelTrim
        '
        Me.PanelTrim.BackColor = System.Drawing.Color.Transparent
        Me.PanelTrim.BackgroundImage = Global.Grate_Roshan.My.Resources.Resources.board
        Me.PanelTrim.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PanelTrim.Controls.Add(Me.lblTrimResult)
        Me.PanelTrim.Controls.Add(Me.btnRunTrim)
        Me.PanelTrim.Controls.Add(Me.txtTrimInput)
        Me.PanelTrim.Controls.Add(Me.lblTrimInput)
        Me.PanelTrim.Controls.Add(Me.lblTrimTitle)
        Me.PanelTrim.Location = New System.Drawing.Point(186, -33)
        Me.PanelTrim.Name = "PanelTrim"
        Me.PanelTrim.Size = New System.Drawing.Size(814, 631)
        Me.PanelTrim.TabIndex = 0
        '
        'lblTrimResult
        '
        Me.lblTrimResult.AutoSize = True
        Me.lblTrimResult.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTrimResult.ForeColor = System.Drawing.Color.LightGreen
        Me.lblTrimResult.Location = New System.Drawing.Point(275, 377)
        Me.lblTrimResult.Name = "lblTrimResult"
        Me.lblTrimResult.Size = New System.Drawing.Size(259, 23)
        Me.lblTrimResult.TabIndex = 4
        Me.lblTrimResult.Text = "Results for Trim, LTrim, RTrim:"
        '
        'btnRunTrim
        '
        Me.btnRunTrim.BackColor = System.Drawing.Color.SeaGreen
        Me.btnRunTrim.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRunTrim.ForeColor = System.Drawing.Color.MintCream
        Me.btnRunTrim.Location = New System.Drawing.Point(332, 297)
        Me.btnRunTrim.Name = "btnRunTrim"
        Me.btnRunTrim.Size = New System.Drawing.Size(147, 52)
        Me.btnRunTrim.TabIndex = 3
        Me.btnRunTrim.Text = "Run Trimming"
        Me.btnRunTrim.UseVisualStyleBackColor = False
        '
        'txtTrimInput
        '
        Me.txtTrimInput.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTrimInput.ForeColor = System.Drawing.Color.Black
        Me.txtTrimInput.Location = New System.Drawing.Point(429, 223)
        Me.txtTrimInput.Name = "txtTrimInput"
        Me.txtTrimInput.Size = New System.Drawing.Size(251, 30)
        Me.txtTrimInput.TabIndex = 2
        '
        'lblTrimInput
        '
        Me.lblTrimInput.AutoSize = True
        Me.lblTrimInput.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTrimInput.ForeColor = System.Drawing.Color.LightGreen
        Me.lblTrimInput.Location = New System.Drawing.Point(108, 226)
        Me.lblTrimInput.Name = "lblTrimInput"
        Me.lblTrimInput.Size = New System.Drawing.Size(264, 23)
        Me.lblTrimInput.TabIndex = 1
        Me.lblTrimInput.Text = "Enter text with extra spaces:"
        '
        'lblTrimTitle
        '
        Me.lblTrimTitle.AutoSize = True
        Me.lblTrimTitle.Font = New System.Drawing.Font("Jersey 15", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTrimTitle.ForeColor = System.Drawing.Color.LightGreen
        Me.lblTrimTitle.Location = New System.Drawing.Point(145, 126)
        Me.lblTrimTitle.Name = "lblTrimTitle"
        Me.lblTrimTitle.Size = New System.Drawing.Size(548, 40)
        Me.lblTrimTitle.TabIndex = 0
        Me.lblTrimTitle.Text = "Trim(), LTrim(), and RTrim() Functions"
        '
        'btnShowTrim
        '
        Me.btnShowTrim.BackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btnShowTrim.Font = New System.Drawing.Font("Jersey 15", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnShowTrim.ForeColor = System.Drawing.Color.PaleGreen
        Me.btnShowTrim.Location = New System.Drawing.Point(12, 38)
        Me.btnShowTrim.Name = "btnShowTrim"
        Me.btnShowTrim.Size = New System.Drawing.Size(168, 67)
        Me.btnShowTrim.TabIndex = 1
        Me.btnShowTrim.Text = "✂️ Trim"
        Me.btnShowTrim.UseVisualStyleBackColor = False
        '
        'btnShowCase
        '
        Me.btnShowCase.BackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btnShowCase.Font = New System.Drawing.Font("Jersey 15", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnShowCase.ForeColor = System.Drawing.Color.PaleGreen
        Me.btnShowCase.Location = New System.Drawing.Point(12, 120)
        Me.btnShowCase.Name = "btnShowCase"
        Me.btnShowCase.Size = New System.Drawing.Size(168, 67)
        Me.btnShowCase.TabIndex = 2
        Me.btnShowCase.Text = "🔠 Case"
        Me.btnShowCase.UseVisualStyleBackColor = False
        '
        'btnShowReplaceSplit
        '
        Me.btnShowReplaceSplit.BackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btnShowReplaceSplit.Font = New System.Drawing.Font("Jersey 15", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnShowReplaceSplit.ForeColor = System.Drawing.Color.PaleGreen
        Me.btnShowReplaceSplit.Location = New System.Drawing.Point(12, 203)
        Me.btnShowReplaceSplit.Name = "btnShowReplaceSplit"
        Me.btnShowReplaceSplit.Size = New System.Drawing.Size(168, 67)
        Me.btnShowReplaceSplit.TabIndex = 3
        Me.btnShowReplaceSplit.Text = "🪄 Replace / Split"
        Me.btnShowReplaceSplit.UseVisualStyleBackColor = False
        '
        'btnShowLength
        '
        Me.btnShowLength.BackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.btnShowLength.Font = New System.Drawing.Font("Jersey 15", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnShowLength.ForeColor = System.Drawing.Color.PaleGreen
        Me.btnShowLength.Location = New System.Drawing.Point(12, 289)
        Me.btnShowLength.Name = "btnShowLength"
        Me.btnShowLength.Size = New System.Drawing.Size(168, 67)
        Me.btnShowLength.TabIndex = 4
        Me.btnShowLength.Text = "📏 Length / IsNumeric"
        Me.btnShowLength.UseVisualStyleBackColor = False
        '
        'PanelCase
        '
        Me.PanelCase.BackColor = System.Drawing.Color.Transparent
        Me.PanelCase.BackgroundImage = Global.Grate_Roshan.My.Resources.Resources.board
        Me.PanelCase.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PanelCase.Controls.Add(Me.lblReverseResult)
        Me.PanelCase.Controls.Add(Me.lblLowerResult)
        Me.PanelCase.Controls.Add(Me.lblUpperResult)
        Me.PanelCase.Controls.Add(Me.btnRunCase)
        Me.PanelCase.Controls.Add(Me.txtCaseInput)
        Me.PanelCase.Controls.Add(Me.lblCaseInput)
        Me.PanelCase.Controls.Add(Me.lblCaseTitle)
        Me.PanelCase.Location = New System.Drawing.Point(186, -33)
        Me.PanelCase.Name = "PanelCase"
        Me.PanelCase.Size = New System.Drawing.Size(814, 631)
        Me.PanelCase.TabIndex = 5
        '
        'lblReverseResult
        '
        Me.lblReverseResult.AutoSize = True
        Me.lblReverseResult.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblReverseResult.ForeColor = System.Drawing.Color.LightGreen
        Me.lblReverseResult.Location = New System.Drawing.Point(275, 450)
        Me.lblReverseResult.Name = "lblReverseResult"
        Me.lblReverseResult.Size = New System.Drawing.Size(124, 23)
        Me.lblReverseResult.TabIndex = 6
        Me.lblReverseResult.Text = "StrReverse():"
        '
        'lblLowerResult
        '
        Me.lblLowerResult.AutoSize = True
        Me.lblLowerResult.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLowerResult.ForeColor = System.Drawing.Color.LightGreen
        Me.lblLowerResult.Location = New System.Drawing.Point(275, 412)
        Me.lblLowerResult.Name = "lblLowerResult"
        Me.lblLowerResult.Size = New System.Drawing.Size(80, 23)
        Me.lblLowerResult.TabIndex = 5
        Me.lblLowerResult.Text = "LCase(): "
        '
        'lblUpperResult
        '
        Me.lblUpperResult.AutoSize = True
        Me.lblUpperResult.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUpperResult.ForeColor = System.Drawing.Color.LightGreen
        Me.lblUpperResult.Location = New System.Drawing.Point(275, 377)
        Me.lblUpperResult.Name = "lblUpperResult"
        Me.lblUpperResult.Size = New System.Drawing.Size(76, 23)
        Me.lblUpperResult.TabIndex = 4
        Me.lblUpperResult.Text = "UCase():" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'btnRunCase
        '
        Me.btnRunCase.BackColor = System.Drawing.Color.SeaGreen
        Me.btnRunCase.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRunCase.ForeColor = System.Drawing.Color.MintCream
        Me.btnRunCase.Location = New System.Drawing.Point(332, 297)
        Me.btnRunCase.Name = "btnRunCase"
        Me.btnRunCase.Size = New System.Drawing.Size(190, 52)
        Me.btnRunCase.TabIndex = 3
        Me.btnRunCase.Text = "Run Conversion"
        Me.btnRunCase.UseVisualStyleBackColor = False
        '
        'txtCaseInput
        '
        Me.txtCaseInput.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCaseInput.ForeColor = System.Drawing.Color.Black
        Me.txtCaseInput.Location = New System.Drawing.Point(429, 223)
        Me.txtCaseInput.Name = "txtCaseInput"
        Me.txtCaseInput.Size = New System.Drawing.Size(251, 30)
        Me.txtCaseInput.TabIndex = 2
        '
        'lblCaseInput
        '
        Me.lblCaseInput.AutoSize = True
        Me.lblCaseInput.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCaseInput.ForeColor = System.Drawing.Color.LightGreen
        Me.lblCaseInput.Location = New System.Drawing.Point(108, 226)
        Me.lblCaseInput.Name = "lblCaseInput"
        Me.lblCaseInput.Size = New System.Drawing.Size(189, 23)
        Me.lblCaseInput.TabIndex = 1
        Me.lblCaseInput.Text = "Enter text to modify:"
        '
        'lblCaseTitle
        '
        Me.lblCaseTitle.AutoSize = True
        Me.lblCaseTitle.Font = New System.Drawing.Font("Jersey 15", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCaseTitle.ForeColor = System.Drawing.Color.LightGreen
        Me.lblCaseTitle.Location = New System.Drawing.Point(159, 126)
        Me.lblCaseTitle.Name = "lblCaseTitle"
        Me.lblCaseTitle.Size = New System.Drawing.Size(521, 40)
        Me.lblCaseTitle.TabIndex = 0
        Me.lblCaseTitle.Text = "UCase(), LCase(), and StrReverse()"
        '
        'PanelReplaceSplit
        '
        Me.PanelReplaceSplit.BackColor = System.Drawing.Color.Transparent
        Me.PanelReplaceSplit.BackgroundImage = Global.Grate_Roshan.My.Resources.Resources.board
        Me.PanelReplaceSplit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PanelReplaceSplit.Controls.Add(Me.lstSplitResult)
        Me.PanelReplaceSplit.Controls.Add(Me.btnRunSplit)
        Me.PanelReplaceSplit.Controls.Add(Me.txtNewWord)
        Me.PanelReplaceSplit.Controls.Add(Me.lblNewWord)
        Me.PanelReplaceSplit.Controls.Add(Me.txtFindWord)
        Me.PanelReplaceSplit.Controls.Add(Me.lblFindWord)
        Me.PanelReplaceSplit.Controls.Add(Me.lblReplaceResult)
        Me.PanelReplaceSplit.Controls.Add(Me.btnRunReplace)
        Me.PanelReplaceSplit.Controls.Add(Me.txtReplaceInput)
        Me.PanelReplaceSplit.Controls.Add(Me.lblReplaceInput)
        Me.PanelReplaceSplit.Controls.Add(Me.lblReplaceSplitTitle)
        Me.PanelReplaceSplit.Location = New System.Drawing.Point(186, -33)
        Me.PanelReplaceSplit.Name = "PanelReplaceSplit"
        Me.PanelReplaceSplit.Size = New System.Drawing.Size(814, 631)
        Me.PanelReplaceSplit.TabIndex = 7
        '
        'btnRunSplit
        '
        Me.btnRunSplit.BackColor = System.Drawing.Color.SeaGreen
        Me.btnRunSplit.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRunSplit.ForeColor = System.Drawing.Color.MintCream
        Me.btnRunSplit.Location = New System.Drawing.Point(473, 450)
        Me.btnRunSplit.Name = "btnRunSplit"
        Me.btnRunSplit.Size = New System.Drawing.Size(190, 52)
        Me.btnRunSplit.TabIndex = 11
        Me.btnRunSplit.Text = "Split Sentence"
        Me.btnRunSplit.UseVisualStyleBackColor = False
        '
        'txtNewWord
        '
        Me.txtNewWord.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNewWord.ForeColor = System.Drawing.Color.Black
        Me.txtNewWord.Location = New System.Drawing.Point(442, 273)
        Me.txtNewWord.Name = "txtNewWord"
        Me.txtNewWord.Size = New System.Drawing.Size(251, 30)
        Me.txtNewWord.TabIndex = 10
        '
        'lblNewWord
        '
        Me.lblNewWord.AutoSize = True
        Me.lblNewWord.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNewWord.ForeColor = System.Drawing.Color.LightGreen
        Me.lblNewWord.Location = New System.Drawing.Point(121, 266)
        Me.lblNewWord.Name = "lblNewWord"
        Me.lblNewWord.Size = New System.Drawing.Size(120, 23)
        Me.lblNewWord.TabIndex = 9
        Me.lblNewWord.Text = "Replace With:"
        '
        'txtFindWord
        '
        Me.txtFindWord.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFindWord.ForeColor = System.Drawing.Color.Black
        Me.txtFindWord.Location = New System.Drawing.Point(442, 227)
        Me.txtFindWord.Name = "txtFindWord"
        Me.txtFindWord.Size = New System.Drawing.Size(251, 30)
        Me.txtFindWord.TabIndex = 8
        '
        'lblFindWord
        '
        Me.lblFindWord.AutoSize = True
        Me.lblFindWord.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFindWord.ForeColor = System.Drawing.Color.LightGreen
        Me.lblFindWord.Location = New System.Drawing.Point(121, 224)
        Me.lblFindWord.Name = "lblFindWord"
        Me.lblFindWord.Size = New System.Drawing.Size(150, 23)
        Me.lblFindWord.TabIndex = 7
        Me.lblFindWord.Text = "Word to Replace:"
        '
        'lblReplaceResult
        '
        Me.lblReplaceResult.AutoSize = True
        Me.lblReplaceResult.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblReplaceResult.ForeColor = System.Drawing.Color.LightGreen
        Me.lblReplaceResult.Location = New System.Drawing.Point(121, 322)
        Me.lblReplaceResult.Name = "lblReplaceResult"
        Me.lblReplaceResult.Size = New System.Drawing.Size(67, 23)
        Me.lblReplaceResult.TabIndex = 4
        Me.lblReplaceResult.Text = "Result:"
        '
        'btnRunReplace
        '
        Me.btnRunReplace.BackColor = System.Drawing.Color.SeaGreen
        Me.btnRunReplace.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRunReplace.ForeColor = System.Drawing.Color.MintCream
        Me.btnRunReplace.Location = New System.Drawing.Point(473, 377)
        Me.btnRunReplace.Name = "btnRunReplace"
        Me.btnRunReplace.Size = New System.Drawing.Size(190, 52)
        Me.btnRunReplace.TabIndex = 3
        Me.btnRunReplace.Text = "Run Replace"
        Me.btnRunReplace.UseVisualStyleBackColor = False
        '
        'txtReplaceInput
        '
        Me.txtReplaceInput.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtReplaceInput.ForeColor = System.Drawing.Color.Black
        Me.txtReplaceInput.Location = New System.Drawing.Point(442, 177)
        Me.txtReplaceInput.Name = "txtReplaceInput"
        Me.txtReplaceInput.Size = New System.Drawing.Size(251, 30)
        Me.txtReplaceInput.TabIndex = 2
        '
        'lblReplaceInput
        '
        Me.lblReplaceInput.AutoSize = True
        Me.lblReplaceInput.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblReplaceInput.ForeColor = System.Drawing.Color.LightGreen
        Me.lblReplaceInput.Location = New System.Drawing.Point(121, 180)
        Me.lblReplaceInput.Name = "lblReplaceInput"
        Me.lblReplaceInput.Size = New System.Drawing.Size(160, 23)
        Me.lblReplaceInput.TabIndex = 1
        Me.lblReplaceInput.Text = "Enter a sentence:"
        '
        'lblReplaceSplitTitle
        '
        Me.lblReplaceSplitTitle.AutoSize = True
        Me.lblReplaceSplitTitle.Font = New System.Drawing.Font("Jersey 15", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblReplaceSplitTitle.ForeColor = System.Drawing.Color.LightGreen
        Me.lblReplaceSplitTitle.Location = New System.Drawing.Point(182, 114)
        Me.lblReplaceSplitTitle.Name = "lblReplaceSplitTitle"
        Me.lblReplaceSplitTitle.Size = New System.Drawing.Size(464, 40)
        Me.lblReplaceSplitTitle.TabIndex = 0
        Me.lblReplaceSplitTitle.Text = "Replace() and Split() Functions"
        '
        'lstSplitResult
        '
        Me.lstSplitResult.FormattingEnabled = True
        Me.lstSplitResult.ItemHeight = 16
        Me.lstSplitResult.Location = New System.Drawing.Point(125, 364)
        Me.lstSplitResult.Name = "lstSplitResult"
        Me.lstSplitResult.Size = New System.Drawing.Size(190, 132)
        Me.lstSplitResult.TabIndex = 12
        '
        'PanelLength
        '
        Me.PanelLength.BackColor = System.Drawing.Color.Transparent
        Me.PanelLength.BackgroundImage = Global.Grate_Roshan.My.Resources.Resources.board
        Me.PanelLength.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PanelLength.Controls.Add(Me.lblNumericResult)
        Me.PanelLength.Controls.Add(Me.lblLengthResult)
        Me.PanelLength.Controls.Add(Me.btnRunLength)
        Me.PanelLength.Controls.Add(Me.txtLengthInput)
        Me.PanelLength.Controls.Add(Me.lblLengthInput)
        Me.PanelLength.Controls.Add(Me.lblLengthTitle)
        Me.PanelLength.Location = New System.Drawing.Point(186, -33)
        Me.PanelLength.Name = "PanelLength"
        Me.PanelLength.Size = New System.Drawing.Size(814, 631)
        Me.PanelLength.TabIndex = 13
        '
        'lblLengthResult
        '
        Me.lblLengthResult.AutoSize = True
        Me.lblLengthResult.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLengthResult.ForeColor = System.Drawing.Color.LightGreen
        Me.lblLengthResult.Location = New System.Drawing.Point(121, 322)
        Me.lblLengthResult.Name = "lblLengthResult"
        Me.lblLengthResult.Size = New System.Drawing.Size(67, 23)
        Me.lblLengthResult.TabIndex = 4
        Me.lblLengthResult.Text = "Result:"
        '
        'btnRunLength
        '
        Me.btnRunLength.BackColor = System.Drawing.Color.SeaGreen
        Me.btnRunLength.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRunLength.ForeColor = System.Drawing.Color.MintCream
        Me.btnRunLength.Location = New System.Drawing.Point(247, 236)
        Me.btnRunLength.Name = "btnRunLength"
        Me.btnRunLength.Size = New System.Drawing.Size(262, 52)
        Me.btnRunLength.TabIndex = 3
        Me.btnRunLength.Text = "Check Length and Numeric"
        Me.btnRunLength.UseVisualStyleBackColor = False
        '
        'txtLengthInput
        '
        Me.txtLengthInput.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLengthInput.ForeColor = System.Drawing.Color.Black
        Me.txtLengthInput.Location = New System.Drawing.Point(442, 177)
        Me.txtLengthInput.Name = "txtLengthInput"
        Me.txtLengthInput.Size = New System.Drawing.Size(251, 30)
        Me.txtLengthInput.TabIndex = 2
        '
        'lblLengthInput
        '
        Me.lblLengthInput.AutoSize = True
        Me.lblLengthInput.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLengthInput.ForeColor = System.Drawing.Color.LightGreen
        Me.lblLengthInput.Location = New System.Drawing.Point(121, 180)
        Me.lblLengthInput.Name = "lblLengthInput"
        Me.lblLengthInput.Size = New System.Drawing.Size(196, 23)
        Me.lblLengthInput.TabIndex = 1
        Me.lblLengthInput.Text = "Enter text or number:"
        '
        'lblLengthTitle
        '
        Me.lblLengthTitle.AutoSize = True
        Me.lblLengthTitle.Font = New System.Drawing.Font("Jersey 15", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLengthTitle.ForeColor = System.Drawing.Color.LightGreen
        Me.lblLengthTitle.Location = New System.Drawing.Point(236, 114)
        Me.lblLengthTitle.Name = "lblLengthTitle"
        Me.lblLengthTitle.Size = New System.Drawing.Size(356, 40)
        Me.lblLengthTitle.TabIndex = 0
        Me.lblLengthTitle.Text = "Length and IsNumeric()"
        '
        'lblNumericResult
        '
        Me.lblNumericResult.AutoSize = True
        Me.lblNumericResult.Font = New System.Drawing.Font("Jersey 15", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNumericResult.ForeColor = System.Drawing.Color.LightGreen
        Me.lblNumericResult.Location = New System.Drawing.Point(121, 364)
        Me.lblNumericResult.Name = "lblNumericResult"
        Me.lblNumericResult.Size = New System.Drawing.Size(67, 23)
        Me.lblNumericResult.TabIndex = 5
        Me.lblNumericResult.Text = "Result:"
        '
        'frmManipulationFunctions
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.Grate_Roshan.My.Resources.Resources.w6t5bg
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(984, 568)
        Me.Controls.Add(Me.PanelLength)
        Me.Controls.Add(Me.PanelReplaceSplit)
        Me.Controls.Add(Me.PanelCase)
        Me.Controls.Add(Me.btnShowLength)
        Me.Controls.Add(Me.btnShowReplaceSplit)
        Me.Controls.Add(Me.btnShowCase)
        Me.Controls.Add(Me.btnShowTrim)
        Me.Controls.Add(Me.PanelTrim)
        Me.Name = "frmManipulationFunctions"
        Me.Text = "Manipulation Functions"
        Me.PanelTrim.ResumeLayout(False)
        Me.PanelTrim.PerformLayout()
        Me.PanelCase.ResumeLayout(False)
        Me.PanelCase.PerformLayout()
        Me.PanelReplaceSplit.ResumeLayout(False)
        Me.PanelReplaceSplit.PerformLayout()
        Me.PanelLength.ResumeLayout(False)
        Me.PanelLength.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PanelTrim As Panel
    Friend WithEvents lblTrimResult As Label
    Friend WithEvents btnRunTrim As Button
    Friend WithEvents txtTrimInput As TextBox
    Friend WithEvents lblTrimInput As Label
    Friend WithEvents lblTrimTitle As Label
    Friend WithEvents btnShowTrim As Button
    Friend WithEvents btnShowCase As Button
    Friend WithEvents btnShowReplaceSplit As Button
    Friend WithEvents btnShowLength As Button
    Friend WithEvents PanelCase As Panel
    Friend WithEvents lblUpperResult As Label
    Friend WithEvents btnRunCase As Button
    Friend WithEvents txtCaseInput As TextBox
    Friend WithEvents lblCaseInput As Label
    Friend WithEvents lblCaseTitle As Label
    Friend WithEvents lblReverseResult As Label
    Friend WithEvents lblLowerResult As Label
    Friend WithEvents PanelReplaceSplit As Panel
    Friend WithEvents lblReplaceResult As Label
    Friend WithEvents btnRunReplace As Button
    Friend WithEvents txtReplaceInput As TextBox
    Friend WithEvents lblReplaceInput As Label
    Friend WithEvents lblReplaceSplitTitle As Label
    Friend WithEvents txtNewWord As TextBox
    Friend WithEvents lblNewWord As Label
    Friend WithEvents txtFindWord As TextBox
    Friend WithEvents lblFindWord As Label
    Friend WithEvents btnRunSplit As Button
    Friend WithEvents lstSplitResult As ListBox
    Friend WithEvents PanelLength As Panel
    Friend WithEvents lblLengthResult As Label
    Friend WithEvents btnRunLength As Button
    Friend WithEvents txtLengthInput As TextBox
    Friend WithEvents lblLengthInput As Label
    Friend WithEvents lblLengthTitle As Label
    Friend WithEvents lblNumericResult As Label
End Class
