<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Project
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
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnlMenu = New System.Windows.Forms.Panel()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.dtpEndDate = New System.Windows.Forms.DateTimePicker()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cmbFilterStatus = New System.Windows.Forms.ComboBox()
        Me.dtpStartDate = New System.Windows.Forms.DateTimePicker()
        Me.txtSearchKeyword = New System.Windows.Forms.TextBox()
        Me.cmbFilterSpecies = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnDeletePetMode = New System.Windows.Forms.Button()
        Me.btnUpdatePetMode = New System.Windows.Forms.Button()
        Me.btnAddPetMode = New System.Windows.Forms.Button()
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me.dgvPets = New System.Windows.Forms.DataGridView()
        Me.colPetID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colPetName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colSpecies = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBreed = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colGender = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colOwnerName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colOwnerContact = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colCheckIn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colCheckOut = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStatus = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.pnlCats = New System.Windows.Forms.Panel()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.lblCats = New System.Windows.Forms.Label()
        Me.pnlTotalPets = New System.Windows.Forms.Panel()
        Me.PictureBox4 = New System.Windows.Forms.PictureBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.lblTotalPets = New System.Windows.Forms.Label()
        Me.pnlDogs = New System.Windows.Forms.Panel()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.lblDogs = New System.Windows.Forms.Label()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.pnlInput = New System.Windows.Forms.Panel()
        Me.cmbSpecies = New System.Windows.Forms.ComboBox()
        Me.btnClosePanel = New System.Windows.Forms.Button()
        Me.btnSubmit = New System.Windows.Forms.Button()
        Me.dtpCheckOut = New System.Windows.Forms.DateTimePicker()
        Me.dtpCheckIn = New System.Windows.Forms.DateTimePicker()
        Me.txtOwnerContact = New System.Windows.Forms.TextBox()
        Me.txtOwnerName = New System.Windows.Forms.TextBox()
        Me.cmbGender = New System.Windows.Forms.ComboBox()
        Me.txtBreed = New System.Windows.Forms.TextBox()
        Me.txtPetName = New System.Windows.Forms.TextBox()
        Me.lblCheckOut = New System.Windows.Forms.Label()
        Me.lblCheckIn = New System.Windows.Forms.Label()
        Me.lblOwnerContact = New System.Windows.Forms.Label()
        Me.lblOwnerName = New System.Windows.Forms.Label()
        Me.lblGender = New System.Windows.Forms.Label()
        Me.lblBreed = New System.Windows.Forms.Label()
        Me.lblSpecies = New System.Windows.Forms.Label()
        Me.lblPetname = New System.Windows.Forms.Label()
        Me.pnlMenu.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlContent.SuspendLayout()
        CType(Me.dgvPets, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.pnlCats.SuspendLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlTotalPets.SuspendLayout()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlDogs.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlInput.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlMenu
        '
        Me.pnlMenu.BackColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(196, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.pnlMenu.Controls.Add(Me.Label8)
        Me.pnlMenu.Controls.Add(Me.Label7)
        Me.pnlMenu.Controls.Add(Me.PictureBox1)
        Me.pnlMenu.Controls.Add(Me.btnSearch)
        Me.pnlMenu.Controls.Add(Me.dtpEndDate)
        Me.pnlMenu.Controls.Add(Me.Label5)
        Me.pnlMenu.Controls.Add(Me.Label4)
        Me.pnlMenu.Controls.Add(Me.Label6)
        Me.pnlMenu.Controls.Add(Me.Label3)
        Me.pnlMenu.Controls.Add(Me.cmbFilterStatus)
        Me.pnlMenu.Controls.Add(Me.dtpStartDate)
        Me.pnlMenu.Controls.Add(Me.txtSearchKeyword)
        Me.pnlMenu.Controls.Add(Me.cmbFilterSpecies)
        Me.pnlMenu.Controls.Add(Me.Label2)
        Me.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlMenu.Location = New System.Drawing.Point(0, 0)
        Me.pnlMenu.Margin = New System.Windows.Forms.Padding(4)
        Me.pnlMenu.Name = "pnlMenu"
        Me.pnlMenu.Size = New System.Drawing.Size(272, 735)
        Me.pnlMenu.TabIndex = 2
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(79, 471)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(103, 20)
        Me.Label8.TabIndex = 17
        Me.Label8.Text = "📆 Date Filter"
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(83, 269)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(97, 20)
        Me.Label7.TabIndex = 16
        Me.Label7.Text = "🔍 Filter Pets"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Grate_Roshan.My.Resources.Resources.CRUDLogo
        Me.PictureBox1.Location = New System.Drawing.Point(61, 28)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(154, 145)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 15
        Me.PictureBox1.TabStop = False
        '
        'btnSearch
        '
        Me.btnSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(74, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.btnSearch.FlatAppearance.BorderSize = 0
        Me.btnSearch.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(182, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.btnSearch.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(183, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnSearch.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnSearch.Location = New System.Drawing.Point(61, 649)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(144, 34)
        Me.btnSearch.TabIndex = 14
        Me.btnSearch.Text = "SEARCH"
        Me.btnSearch.UseVisualStyleBackColor = False
        '
        'dtpEndDate
        '
        Me.dtpEndDate.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpEndDate.Location = New System.Drawing.Point(17, 574)
        Me.dtpEndDate.Name = "dtpEndDate"
        Me.dtpEndDate.Size = New System.Drawing.Size(235, 27)
        Me.dtpEndDate.TabIndex = 9
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(16, 394)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(52, 20)
        Me.Label5.TabIndex = 11
        Me.Label5.Text = "Status:"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(14, 555)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(28, 20)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "To:"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(17, 297)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(52, 20)
        Me.Label6.TabIndex = 13
        Me.Label6.Text = "Name:"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(14, 499)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(46, 20)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "From:"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'cmbFilterStatus
        '
        Me.cmbFilterStatus.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbFilterStatus.FormattingEnabled = True
        Me.cmbFilterStatus.Items.AddRange(New Object() {"Checked In", "Checked Out", "All"})
        Me.cmbFilterStatus.Location = New System.Drawing.Point(17, 414)
        Me.cmbFilterStatus.Name = "cmbFilterStatus"
        Me.cmbFilterStatus.Size = New System.Drawing.Size(235, 28)
        Me.cmbFilterStatus.TabIndex = 10
        '
        'dtpStartDate
        '
        Me.dtpStartDate.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpStartDate.Location = New System.Drawing.Point(14, 519)
        Me.dtpStartDate.Name = "dtpStartDate"
        Me.dtpStartDate.Size = New System.Drawing.Size(238, 27)
        Me.dtpStartDate.TabIndex = 6
        '
        'txtSearchKeyword
        '
        Me.txtSearchKeyword.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchKeyword.Location = New System.Drawing.Point(19, 319)
        Me.txtSearchKeyword.Name = "txtSearchKeyword"
        Me.txtSearchKeyword.Size = New System.Drawing.Size(234, 27)
        Me.txtSearchKeyword.TabIndex = 12
        '
        'cmbFilterSpecies
        '
        Me.cmbFilterSpecies.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbFilterSpecies.FormattingEnabled = True
        Me.cmbFilterSpecies.Items.AddRange(New Object() {"All", "Dog", "Cat"})
        Me.cmbFilterSpecies.Location = New System.Drawing.Point(18, 366)
        Me.cmbFilterSpecies.Name = "cmbFilterSpecies"
        Me.cmbFilterSpecies.Size = New System.Drawing.Size(235, 28)
        Me.cmbFilterSpecies.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(16, 346)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(62, 20)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Species:"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'btnDeletePetMode
        '
        Me.btnDeletePetMode.BackColor = System.Drawing.Color.FromArgb(CType(CType(74, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.btnDeletePetMode.FlatAppearance.BorderSize = 0
        Me.btnDeletePetMode.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(182, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.btnDeletePetMode.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(183, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.btnDeletePetMode.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnDeletePetMode.Font = New System.Drawing.Font("Segoe UI", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDeletePetMode.ForeColor = System.Drawing.Color.White
        Me.btnDeletePetMode.Location = New System.Drawing.Point(951, 125)
        Me.btnDeletePetMode.Name = "btnDeletePetMode"
        Me.btnDeletePetMode.Size = New System.Drawing.Size(144, 34)
        Me.btnDeletePetMode.TabIndex = 6
        Me.btnDeletePetMode.Text = "Delete Pet"
        Me.btnDeletePetMode.UseVisualStyleBackColor = False
        '
        'btnUpdatePetMode
        '
        Me.btnUpdatePetMode.BackColor = System.Drawing.Color.FromArgb(CType(CType(74, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.btnUpdatePetMode.FlatAppearance.BorderSize = 0
        Me.btnUpdatePetMode.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(182, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.btnUpdatePetMode.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(183, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.btnUpdatePetMode.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnUpdatePetMode.Font = New System.Drawing.Font("Segoe UI", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdatePetMode.ForeColor = System.Drawing.Color.White
        Me.btnUpdatePetMode.Location = New System.Drawing.Point(672, 125)
        Me.btnUpdatePetMode.Name = "btnUpdatePetMode"
        Me.btnUpdatePetMode.Size = New System.Drawing.Size(144, 34)
        Me.btnUpdatePetMode.TabIndex = 5
        Me.btnUpdatePetMode.Text = "Update Pet"
        Me.btnUpdatePetMode.UseVisualStyleBackColor = False
        '
        'btnAddPetMode
        '
        Me.btnAddPetMode.BackColor = System.Drawing.Color.FromArgb(CType(CType(74, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(165, Byte), Integer))
        Me.btnAddPetMode.FlatAppearance.BorderSize = 0
        Me.btnAddPetMode.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(182, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.btnAddPetMode.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(183, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.btnAddPetMode.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnAddPetMode.Font = New System.Drawing.Font("Segoe UI", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddPetMode.ForeColor = System.Drawing.Color.White
        Me.btnAddPetMode.Location = New System.Drawing.Point(403, 125)
        Me.btnAddPetMode.Name = "btnAddPetMode"
        Me.btnAddPetMode.Size = New System.Drawing.Size(144, 34)
        Me.btnAddPetMode.TabIndex = 0
        Me.btnAddPetMode.Text = "Add Pet"
        Me.btnAddPetMode.UseVisualStyleBackColor = False
        '
        'pnlContent
        '
        Me.pnlContent.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pnlContent.Controls.Add(Me.dgvPets)
        Me.pnlContent.Controls.Add(Me.Panel1)
        Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlContent.Location = New System.Drawing.Point(272, 0)
        Me.pnlContent.Name = "pnlContent"
        Me.pnlContent.Size = New System.Drawing.Size(1161, 735)
        Me.pnlContent.TabIndex = 3
        '
        'dgvPets
        '
        Me.dgvPets.AllowUserToAddRows = False
        Me.dgvPets.AllowUserToDeleteRows = False
        Me.dgvPets.BackgroundColor = System.Drawing.SystemColors.Menu
        Me.dgvPets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPets.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colPetID, Me.colPetName, Me.colSpecies, Me.colBreed, Me.colGender, Me.colOwnerName, Me.colOwnerContact, Me.colCheckIn, Me.colCheckOut, Me.colStatus})
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvPets.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgvPets.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvPets.Location = New System.Drawing.Point(0, 187)
        Me.dgvPets.Name = "dgvPets"
        Me.dgvPets.ReadOnly = True
        Me.dgvPets.RowHeadersWidth = 51
        Me.dgvPets.RowTemplate.Height = 24
        Me.dgvPets.Size = New System.Drawing.Size(1161, 548)
        Me.dgvPets.TabIndex = 4
        '
        'colPetID
        '
        Me.colPetID.HeaderText = "Pet ID"
        Me.colPetID.MinimumWidth = 6
        Me.colPetID.Name = "colPetID"
        Me.colPetID.ReadOnly = True
        Me.colPetID.Visible = False
        Me.colPetID.Width = 125
        '
        'colPetName
        '
        Me.colPetName.HeaderText = "Pet Name"
        Me.colPetName.MinimumWidth = 6
        Me.colPetName.Name = "colPetName"
        Me.colPetName.ReadOnly = True
        Me.colPetName.Width = 125
        '
        'colSpecies
        '
        Me.colSpecies.HeaderText = "Species"
        Me.colSpecies.MinimumWidth = 6
        Me.colSpecies.Name = "colSpecies"
        Me.colSpecies.ReadOnly = True
        Me.colSpecies.Width = 125
        '
        'colBreed
        '
        Me.colBreed.HeaderText = "Breed"
        Me.colBreed.MinimumWidth = 6
        Me.colBreed.Name = "colBreed"
        Me.colBreed.ReadOnly = True
        Me.colBreed.Width = 125
        '
        'colGender
        '
        Me.colGender.HeaderText = "Gender"
        Me.colGender.MinimumWidth = 6
        Me.colGender.Name = "colGender"
        Me.colGender.ReadOnly = True
        Me.colGender.Width = 125
        '
        'colOwnerName
        '
        Me.colOwnerName.HeaderText = "Owner Name"
        Me.colOwnerName.MinimumWidth = 6
        Me.colOwnerName.Name = "colOwnerName"
        Me.colOwnerName.ReadOnly = True
        Me.colOwnerName.Width = 125
        '
        'colOwnerContact
        '
        Me.colOwnerContact.HeaderText = "Owner Contact"
        Me.colOwnerContact.MinimumWidth = 6
        Me.colOwnerContact.Name = "colOwnerContact"
        Me.colOwnerContact.ReadOnly = True
        Me.colOwnerContact.Width = 125
        '
        'colCheckIn
        '
        Me.colCheckIn.HeaderText = "Check In"
        Me.colCheckIn.MinimumWidth = 6
        Me.colCheckIn.Name = "colCheckIn"
        Me.colCheckIn.ReadOnly = True
        Me.colCheckIn.Width = 125
        '
        'colCheckOut
        '
        Me.colCheckOut.HeaderText = "Check Out"
        Me.colCheckOut.MinimumWidth = 6
        Me.colCheckOut.Name = "colCheckOut"
        Me.colCheckOut.ReadOnly = True
        Me.colCheckOut.Width = 125
        '
        'colStatus
        '
        Me.colStatus.HeaderText = "Status"
        Me.colStatus.MinimumWidth = 6
        Me.colStatus.Name = "colStatus"
        Me.colStatus.ReadOnly = True
        Me.colStatus.Width = 125
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(196, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.btnDeletePetMode)
        Me.Panel1.Controls.Add(Me.pnlCats)
        Me.Panel1.Controls.Add(Me.pnlTotalPets)
        Me.Panel1.Controls.Add(Me.pnlDogs)
        Me.Panel1.Controls.Add(Me.btnAddPetMode)
        Me.Panel1.Controls.Add(Me.btnUpdatePetMode)
        Me.Panel1.Controls.Add(Me.btnExit)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1161, 187)
        Me.Panel1.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("High Tower Text", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(3, 41)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(307, 96)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "PAW PATROL" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "DAYCARE"
        '
        'pnlCats
        '
        Me.pnlCats.BackColor = System.Drawing.Color.Transparent
        Me.pnlCats.Controls.Add(Me.PictureBox3)
        Me.pnlCats.Controls.Add(Me.Label11)
        Me.pnlCats.Controls.Add(Me.lblCats)
        Me.pnlCats.Font = New System.Drawing.Font("Segoe UI", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlCats.Location = New System.Drawing.Point(913, 28)
        Me.pnlCats.Name = "pnlCats"
        Me.pnlCats.Size = New System.Drawing.Size(202, 73)
        Me.pnlCats.TabIndex = 2
        '
        'PictureBox3
        '
        Me.PictureBox3.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox3.Image = Global.Grate_Roshan.My.Resources.Resources.icons8_cat_50
        Me.PictureBox3.Location = New System.Drawing.Point(19, 8)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(63, 59)
        Me.PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox3.TabIndex = 3
        Me.PictureBox3.TabStop = False
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(104, 12)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(46, 25)
        Me.Label11.TabIndex = 3
        Me.Label11.Text = "Cats"
        '
        'lblCats
        '
        Me.lblCats.AutoSize = True
        Me.lblCats.Location = New System.Drawing.Point(104, 37)
        Me.lblCats.Name = "lblCats"
        Me.lblCats.Size = New System.Drawing.Size(0, 25)
        Me.lblCats.TabIndex = 2
        Me.lblCats.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnlTotalPets
        '
        Me.pnlTotalPets.BackColor = System.Drawing.Color.Transparent
        Me.pnlTotalPets.Controls.Add(Me.PictureBox4)
        Me.pnlTotalPets.Controls.Add(Me.Label12)
        Me.pnlTotalPets.Controls.Add(Me.lblTotalPets)
        Me.pnlTotalPets.Font = New System.Drawing.Font("Segoe UI", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlTotalPets.Location = New System.Drawing.Point(376, 28)
        Me.pnlTotalPets.Name = "pnlTotalPets"
        Me.pnlTotalPets.Size = New System.Drawing.Size(202, 73)
        Me.pnlTotalPets.TabIndex = 0
        '
        'PictureBox4
        '
        Me.PictureBox4.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox4.Image = Global.Grate_Roshan.My.Resources.Resources.icons8_paw_50
        Me.PictureBox4.Location = New System.Drawing.Point(3, 8)
        Me.PictureBox4.Name = "PictureBox4"
        Me.PictureBox4.Size = New System.Drawing.Size(65, 59)
        Me.PictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox4.TabIndex = 3
        Me.PictureBox4.TabStop = False
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(74, 12)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(86, 25)
        Me.Label12.TabIndex = 1
        Me.Label12.Text = "Total Pets"
        '
        'lblTotalPets
        '
        Me.lblTotalPets.AutoSize = True
        Me.lblTotalPets.Location = New System.Drawing.Point(104, 37)
        Me.lblTotalPets.Name = "lblTotalPets"
        Me.lblTotalPets.Size = New System.Drawing.Size(0, 25)
        Me.lblTotalPets.TabIndex = 0
        Me.lblTotalPets.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnlDogs
        '
        Me.pnlDogs.BackColor = System.Drawing.Color.Transparent
        Me.pnlDogs.Controls.Add(Me.Label10)
        Me.pnlDogs.Controls.Add(Me.PictureBox2)
        Me.pnlDogs.Controls.Add(Me.lblDogs)
        Me.pnlDogs.Font = New System.Drawing.Font("Segoe UI", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlDogs.Location = New System.Drawing.Point(637, 28)
        Me.pnlDogs.Name = "pnlDogs"
        Me.pnlDogs.Size = New System.Drawing.Size(202, 73)
        Me.pnlDogs.TabIndex = 1
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(106, 12)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(55, 25)
        Me.Label10.TabIndex = 2
        Me.Label10.Text = "Dogs"
        '
        'PictureBox2
        '
        Me.PictureBox2.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox2.Image = Global.Grate_Roshan.My.Resources.Resources.icons8_dog_50
        Me.PictureBox2.Location = New System.Drawing.Point(15, 8)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(62, 55)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 1
        Me.PictureBox2.TabStop = False
        '
        'lblDogs
        '
        Me.lblDogs.AutoSize = True
        Me.lblDogs.Location = New System.Drawing.Point(106, 37)
        Me.lblDogs.Name = "lblDogs"
        Me.lblDogs.Size = New System.Drawing.Size(0, 25)
        Me.lblDogs.TabIndex = 1
        Me.lblDogs.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnExit
        '
        Me.btnExit.BackColor = System.Drawing.Color.Transparent
        Me.btnExit.BackgroundImage = Global.Grate_Roshan.My.Resources.Resources.icons8_exit_50
        Me.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnExit.FlatAppearance.BorderSize = 0
        Me.btnExit.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(182, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.btnExit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(183, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExit.Font = New System.Drawing.Font("Segoe UI Historic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.ForeColor = System.Drawing.Color.White
        Me.btnExit.Location = New System.Drawing.Point(1124, 12)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(40, 35)
        Me.btnExit.TabIndex = 4
        Me.btnExit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnExit.UseVisualStyleBackColor = False
        '
        'pnlInput
        '
        Me.pnlInput.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlInput.BackgroundImage = Global.Grate_Roshan.My.Resources.Resources.crudbg2
        Me.pnlInput.Controls.Add(Me.cmbSpecies)
        Me.pnlInput.Controls.Add(Me.btnClosePanel)
        Me.pnlInput.Controls.Add(Me.btnSubmit)
        Me.pnlInput.Controls.Add(Me.dtpCheckOut)
        Me.pnlInput.Controls.Add(Me.dtpCheckIn)
        Me.pnlInput.Controls.Add(Me.txtOwnerContact)
        Me.pnlInput.Controls.Add(Me.txtOwnerName)
        Me.pnlInput.Controls.Add(Me.cmbGender)
        Me.pnlInput.Controls.Add(Me.txtBreed)
        Me.pnlInput.Controls.Add(Me.txtPetName)
        Me.pnlInput.Controls.Add(Me.lblCheckOut)
        Me.pnlInput.Controls.Add(Me.lblCheckIn)
        Me.pnlInput.Controls.Add(Me.lblOwnerContact)
        Me.pnlInput.Controls.Add(Me.lblOwnerName)
        Me.pnlInput.Controls.Add(Me.lblGender)
        Me.pnlInput.Controls.Add(Me.lblBreed)
        Me.pnlInput.Controls.Add(Me.lblSpecies)
        Me.pnlInput.Controls.Add(Me.lblPetname)
        Me.pnlInput.Location = New System.Drawing.Point(272, 187)
        Me.pnlInput.Name = "pnlInput"
        Me.pnlInput.Size = New System.Drawing.Size(1161, 548)
        Me.pnlInput.TabIndex = 4
        '
        'cmbSpecies
        '
        Me.cmbSpecies.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSpecies.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbSpecies.FormattingEnabled = True
        Me.cmbSpecies.Items.AddRange(New Object() {"Dog", "Cat"})
        Me.cmbSpecies.Location = New System.Drawing.Point(556, 97)
        Me.cmbSpecies.Name = "cmbSpecies"
        Me.cmbSpecies.Size = New System.Drawing.Size(225, 28)
        Me.cmbSpecies.TabIndex = 18
        '
        'btnClosePanel
        '
        Me.btnClosePanel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnClosePanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(209, Byte), Integer), CType(CType(209, Byte), Integer))
        Me.btnClosePanel.FlatAppearance.BorderSize = 0
        Me.btnClosePanel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(182, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.btnClosePanel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClosePanel.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClosePanel.Location = New System.Drawing.Point(1010, 27)
        Me.btnClosePanel.Name = "btnClosePanel"
        Me.btnClosePanel.Size = New System.Drawing.Size(120, 35)
        Me.btnClosePanel.TabIndex = 17
        Me.btnClosePanel.Text = "Close Panel"
        Me.btnClosePanel.UseVisualStyleBackColor = False
        '
        'btnSubmit
        '
        Me.btnSubmit.BackColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(196, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnSubmit.FlatAppearance.BorderSize = 0
        Me.btnSubmit.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(182, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.btnSubmit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(183, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSubmit.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSubmit.Location = New System.Drawing.Point(522, 452)
        Me.btnSubmit.Name = "btnSubmit"
        Me.btnSubmit.Size = New System.Drawing.Size(144, 34)
        Me.btnSubmit.TabIndex = 16
        Me.btnSubmit.Text = "SUBMIT"
        Me.btnSubmit.UseVisualStyleBackColor = False
        '
        'dtpCheckOut
        '
        Me.dtpCheckOut.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpCheckOut.Location = New System.Drawing.Point(556, 368)
        Me.dtpCheckOut.Name = "dtpCheckOut"
        Me.dtpCheckOut.Size = New System.Drawing.Size(260, 27)
        Me.dtpCheckOut.TabIndex = 15
        '
        'dtpCheckIn
        '
        Me.dtpCheckIn.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpCheckIn.Location = New System.Drawing.Point(556, 326)
        Me.dtpCheckIn.Name = "dtpCheckIn"
        Me.dtpCheckIn.Size = New System.Drawing.Size(260, 27)
        Me.dtpCheckIn.TabIndex = 14
        '
        'txtOwnerContact
        '
        Me.txtOwnerContact.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOwnerContact.Location = New System.Drawing.Point(556, 284)
        Me.txtOwnerContact.Name = "txtOwnerContact"
        Me.txtOwnerContact.Size = New System.Drawing.Size(225, 27)
        Me.txtOwnerContact.TabIndex = 13
        '
        'txtOwnerName
        '
        Me.txtOwnerName.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOwnerName.Location = New System.Drawing.Point(556, 233)
        Me.txtOwnerName.Name = "txtOwnerName"
        Me.txtOwnerName.Size = New System.Drawing.Size(225, 27)
        Me.txtOwnerName.TabIndex = 12
        '
        'cmbGender
        '
        Me.cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbGender.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbGender.FormattingEnabled = True
        Me.cmbGender.Items.AddRange(New Object() {"Male", "Female"})
        Me.cmbGender.Location = New System.Drawing.Point(556, 186)
        Me.cmbGender.Name = "cmbGender"
        Me.cmbGender.Size = New System.Drawing.Size(225, 28)
        Me.cmbGender.TabIndex = 11
        '
        'txtBreed
        '
        Me.txtBreed.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBreed.Location = New System.Drawing.Point(556, 140)
        Me.txtBreed.Name = "txtBreed"
        Me.txtBreed.Size = New System.Drawing.Size(225, 27)
        Me.txtBreed.TabIndex = 10
        '
        'txtPetName
        '
        Me.txtPetName.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPetName.Location = New System.Drawing.Point(556, 45)
        Me.txtPetName.Name = "txtPetName"
        Me.txtPetName.Size = New System.Drawing.Size(225, 27)
        Me.txtPetName.TabIndex = 8
        '
        'lblCheckOut
        '
        Me.lblCheckOut.AutoSize = True
        Me.lblCheckOut.BackColor = System.Drawing.Color.Transparent
        Me.lblCheckOut.Font = New System.Drawing.Font("Segoe UI", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCheckOut.Location = New System.Drawing.Point(397, 368)
        Me.lblCheckOut.Name = "lblCheckOut"
        Me.lblCheckOut.Size = New System.Drawing.Size(106, 25)
        Me.lblCheckOut.TabIndex = 7
        Me.lblCheckOut.Text = "Check-Out:"
        '
        'lblCheckIn
        '
        Me.lblCheckIn.AutoSize = True
        Me.lblCheckIn.BackColor = System.Drawing.Color.Transparent
        Me.lblCheckIn.Font = New System.Drawing.Font("Segoe UI", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCheckIn.Location = New System.Drawing.Point(397, 323)
        Me.lblCheckIn.Name = "lblCheckIn"
        Me.lblCheckIn.Size = New System.Drawing.Size(91, 25)
        Me.lblCheckIn.TabIndex = 6
        Me.lblCheckIn.Text = "Check-In:"
        '
        'lblOwnerContact
        '
        Me.lblOwnerContact.AutoSize = True
        Me.lblOwnerContact.BackColor = System.Drawing.Color.Transparent
        Me.lblOwnerContact.Font = New System.Drawing.Font("Segoe UI", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOwnerContact.Location = New System.Drawing.Point(397, 277)
        Me.lblOwnerContact.Name = "lblOwnerContact"
        Me.lblOwnerContact.Size = New System.Drawing.Size(144, 25)
        Me.lblOwnerContact.TabIndex = 5
        Me.lblOwnerContact.Text = "Owner Contact:"
        '
        'lblOwnerName
        '
        Me.lblOwnerName.AutoSize = True
        Me.lblOwnerName.BackColor = System.Drawing.Color.Transparent
        Me.lblOwnerName.Font = New System.Drawing.Font("Segoe UI", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOwnerName.Location = New System.Drawing.Point(398, 232)
        Me.lblOwnerName.Name = "lblOwnerName"
        Me.lblOwnerName.Size = New System.Drawing.Size(128, 25)
        Me.lblOwnerName.TabIndex = 4
        Me.lblOwnerName.Text = "Owner Name:"
        '
        'lblGender
        '
        Me.lblGender.AutoSize = True
        Me.lblGender.BackColor = System.Drawing.Color.Transparent
        Me.lblGender.Font = New System.Drawing.Font("Segoe UI", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGender.Location = New System.Drawing.Point(397, 187)
        Me.lblGender.Name = "lblGender"
        Me.lblGender.Size = New System.Drawing.Size(80, 25)
        Me.lblGender.TabIndex = 3
        Me.lblGender.Text = "Gender:"
        '
        'lblBreed
        '
        Me.lblBreed.AutoSize = True
        Me.lblBreed.BackColor = System.Drawing.Color.Transparent
        Me.lblBreed.Font = New System.Drawing.Font("Segoe UI", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBreed.Location = New System.Drawing.Point(397, 142)
        Me.lblBreed.Name = "lblBreed"
        Me.lblBreed.Size = New System.Drawing.Size(67, 25)
        Me.lblBreed.TabIndex = 2
        Me.lblBreed.Text = "Breed:"
        '
        'lblSpecies
        '
        Me.lblSpecies.AutoSize = True
        Me.lblSpecies.BackColor = System.Drawing.Color.Transparent
        Me.lblSpecies.Font = New System.Drawing.Font("Segoe UI", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSpecies.Location = New System.Drawing.Point(398, 94)
        Me.lblSpecies.Name = "lblSpecies"
        Me.lblSpecies.Size = New System.Drawing.Size(80, 25)
        Me.lblSpecies.TabIndex = 1
        Me.lblSpecies.Text = "Species:"
        '
        'lblPetname
        '
        Me.lblPetname.AutoSize = True
        Me.lblPetname.BackColor = System.Drawing.Color.Transparent
        Me.lblPetname.Font = New System.Drawing.Font("Segoe UI", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPetname.Location = New System.Drawing.Point(398, 47)
        Me.lblPetname.Name = "lblPetname"
        Me.lblPetname.Size = New System.Drawing.Size(99, 25)
        Me.lblPetname.TabIndex = 0
        Me.lblPetname.Text = "Pet Name:"
        '
        'Project
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Menu
        Me.ClientSize = New System.Drawing.Size(1433, 735)
        Me.Controls.Add(Me.pnlInput)
        Me.Controls.Add(Me.pnlContent)
        Me.Controls.Add(Me.pnlMenu)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "Project"
        Me.Text = "Project"
        Me.pnlMenu.ResumeLayout(False)
        Me.pnlMenu.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlContent.ResumeLayout(False)
        CType(Me.dgvPets, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.pnlCats.ResumeLayout(False)
        Me.pnlCats.PerformLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlTotalPets.ResumeLayout(False)
        Me.pnlTotalPets.PerformLayout()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlDogs.ResumeLayout(False)
        Me.pnlDogs.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlInput.ResumeLayout(False)
        Me.pnlInput.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlMenu As Panel
    Friend WithEvents btnExit As Button
    Friend WithEvents btnAddPetMode As Button
    Friend WithEvents pnlContent As Panel
    Friend WithEvents btnDeletePetMode As Button
    Friend WithEvents btnUpdatePetMode As Button
    Friend WithEvents pnlCats As Panel
    Friend WithEvents lblCats As Label
    Friend WithEvents pnlDogs As Panel
    Friend WithEvents lblDogs As Label
    Friend WithEvents pnlTotalPets As Panel
    Friend WithEvents lblTotalPets As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents dgvPets As DataGridView
    Friend WithEvents pnlInput As Panel
    Friend WithEvents lblOwnerContact As Label
    Friend WithEvents lblOwnerName As Label
    Friend WithEvents lblGender As Label
    Friend WithEvents lblBreed As Label
    Friend WithEvents lblSpecies As Label
    Friend WithEvents lblPetname As Label
    Friend WithEvents txtBreed As TextBox
    Friend WithEvents txtPetName As TextBox
    Friend WithEvents lblCheckOut As Label
    Friend WithEvents lblCheckIn As Label
    Friend WithEvents dtpCheckOut As DateTimePicker
    Friend WithEvents dtpCheckIn As DateTimePicker
    Friend WithEvents txtOwnerContact As TextBox
    Friend WithEvents txtOwnerName As TextBox
    Friend WithEvents cmbGender As ComboBox
    Friend WithEvents btnSubmit As Button
    Friend WithEvents btnClosePanel As Button
    Friend WithEvents cmbSpecies As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents dtpStartDate As DateTimePicker
    Friend WithEvents Label2 As Label
    Friend WithEvents cmbFilterSpecies As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents cmbFilterStatus As ComboBox
    Friend WithEvents dtpEndDate As DateTimePicker
    Friend WithEvents Label4 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtSearchKeyword As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents colPetID As DataGridViewTextBoxColumn
    Friend WithEvents colPetName As DataGridViewTextBoxColumn
    Friend WithEvents colSpecies As DataGridViewTextBoxColumn
    Friend WithEvents colBreed As DataGridViewTextBoxColumn
    Friend WithEvents colGender As DataGridViewTextBoxColumn
    Friend WithEvents colOwnerName As DataGridViewTextBoxColumn
    Friend WithEvents colOwnerContact As DataGridViewTextBoxColumn
    Friend WithEvents colCheckIn As DataGridViewTextBoxColumn
    Friend WithEvents colCheckOut As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents PictureBox4 As PictureBox
End Class
