Imports MySql.Data.MySqlClient

Public Class Project

    ' ------------------- ENUM -------------------
    Private Enum PetMode
        None
        Add
        Update
        Delete
        View
    End Enum

    Private currentMode As PetMode = PetMode.None

    ' ------------------- Load Form -------------------
    Private Sub Project_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        pnlInput.Visible = False
        dgvPets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        ' Make columns sortable
        For Each col As DataGridViewColumn In dgvPets.Columns
            col.SortMode = DataGridViewColumnSortMode.Automatic
        Next

        ' Set default filter values
        cmbFilterSpecies.Text = "All"
        cmbFilterStatus.Text = "Checked In"
        dtpStartDate.Value = New DateTime(2025, 1, 1)
        dtpEndDate.Value = DateTime.Now

        LoadPetsFromDB(status:="Checked In")
        UpdateDashboardCards()
        Me.WindowState = FormWindowState.Maximized

        ' ComboBox setup
        cmbSpecies.DrawMode = DrawMode.OwnerDrawFixed
        cmbSpecies.DropDownStyle = ComboBoxStyle.DropDownList
        cmbGender.DrawMode = DrawMode.OwnerDrawFixed
        cmbGender.DropDownStyle = ComboBoxStyle.DropDownList
    End Sub

    ' ------------------- Database Connection -------------------
    Public Class DBConnection
        Public Shared Function GetConnection() As MySqlConnection
            Dim connStr As String = "server=localhost;port=3307;database=petdb;uid=root;pwd=;"
            Return New MySqlConnection(connStr)
        End Function
    End Class

    ' ------------------- Load Pets -------------------
    Private Sub LoadPetsFromDB(Optional species As String = "all", Optional status As String = "all", Optional keyword As String = "", Optional startDate As DateTime = Nothing, Optional endDate As DateTime = Nothing)
        dgvPets.Rows.Clear()
        Try
            Using conn As MySqlConnection = DBConnection.GetConnection()
                conn.Open()
                Dim query As String = "SELECT * FROM pets WHERE 1=1"

                ' Filters
                If species.ToLower() <> "all" Then query &= " AND LOWER(species) = @species"
                If status.ToLower() <> "all" Then query &= " AND LOWER(status) = @status"
                If startDate <> Nothing And endDate <> Nothing Then query &= " AND check_in BETWEEN @startDate AND @endDate"
                If Not String.IsNullOrWhiteSpace(keyword) Then query &= " AND (LOWER(pet_name) LIKE @keyword OR LOWER(owner_name) LIKE @keyword)"

                Using cmd As New MySqlCommand(query, conn)
                    If species.ToLower() <> "all" Then cmd.Parameters.AddWithValue("@species", species.ToLower())
                    If status.ToLower() <> "all" Then cmd.Parameters.AddWithValue("@status", status.ToLower())
                    If startDate <> Nothing And endDate <> Nothing Then
                        cmd.Parameters.AddWithValue("@startDate", startDate)
                        cmd.Parameters.AddWithValue("@endDate", endDate)
                    End If
                    If Not String.IsNullOrWhiteSpace(keyword) Then cmd.Parameters.AddWithValue("@keyword", "%" & keyword.ToLower() & "%")

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            dgvPets.Rows.Add(reader("pet_id"), reader("pet_name"), reader("species"),
                                             reader("breed"), reader("gender"), reader("owner_name"),
                                             reader("owner_contact"), reader("check_in"), reader("check_out"),
                                             reader("status"))
                        End While
                    End Using
                End Using
            End Using

            ColorAndSortRows()
            UpdateDashboardCards()

        Catch ex As Exception
            MessageBox.Show("Error loading pets: " & ex.Message)
        End Try
    End Sub

    ' ------------------- Dashboard -------------------
    Private Sub UpdateDashboardCards()
        If dgvPets.Columns.Count = 0 Then Return
        lblTotalPets.Text = dgvPets.Rows.Cast(Of DataGridViewRow)().Count(Function(r) Not r.IsNewRow AndAlso If(r.Cells("colStatus").Value?.ToString(), "") = "Checked In").ToString()
        lblDogs.Text = dgvPets.Rows.Cast(Of DataGridViewRow)().Count(Function(r) Not r.IsNewRow AndAlso If(r.Cells("colStatus").Value?.ToString(), "") = "Checked In" AndAlso If(r.Cells("colSpecies").Value?.ToString().ToLower(), "") = "dog").ToString()
        lblCats.Text = dgvPets.Rows.Cast(Of DataGridViewRow)().Count(Function(r) Not r.IsNewRow AndAlso If(r.Cells("colStatus").Value?.ToString(), "") = "Checked In" AndAlso If(r.Cells("colSpecies").Value?.ToString().ToLower(), "") = "cat").ToString()
    End Sub

    ' ------------------- Mode Buttons -------------------
    Private Sub btnAddPetMode_Click(sender As Object, e As EventArgs) Handles btnAddPetMode.Click
        currentMode = PetMode.Add
        btnSubmit.Text = "Add"
        EnableAllFields(True)
        ClearFields()
        dtpCheckOut.Enabled = False
        dtpCheckIn.Enabled = True
        pnlInput.Visible = True
        btnCheckOut.Visible = False
    End Sub

    Private Sub btnUpdatePetMode_Click(sender As Object, e As EventArgs) Handles btnUpdatePetMode.Click
        If dgvPets.CurrentRow Is Nothing OrElse dgvPets.CurrentRow.IsNewRow Then
            MessageBox.Show("Select a pet to update.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim selectedRow As DataGridViewRow = dgvPets.CurrentRow
        Dim status As String = selectedRow.Cells("colStatus").Value?.ToString()

        If status = "Checked Out" Then
            MessageBox.Show("This pet is already checked out. You can only view or delete it.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            currentMode = PetMode.View
            btnSubmit.Visible = False
            btnCheckOut.Visible = False
            EnableAllFields(False)
            dtpCheckIn.Enabled = False
            dtpCheckOut.Enabled = False
            pnlInput.Visible = True
            Return
        End If

        currentMode = PetMode.Update
        btnSubmit.Visible = True
        btnSubmit.Text = "Update"
        btnCheckOut.Visible = True
        EnableAllFields(True)
        dtpCheckIn.Enabled = False
        dtpCheckOut.Enabled = True
        pnlInput.Visible = True
    End Sub

    Private Sub btnDeletePetMode_Click(sender As Object, e As EventArgs) Handles btnDeletePetMode.Click
        If dgvPets.CurrentRow Is Nothing OrElse dgvPets.CurrentRow.IsNewRow Then
            MessageBox.Show("Select a pet to delete.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim selectedRow As DataGridViewRow = dgvPets.CurrentRow
        Dim status As String = selectedRow.Cells("colStatus").Value?.ToString()

        currentMode = PetMode.Delete
        btnSubmit.Visible = True
        btnSubmit.Text = "Delete"
        pnlInput.Visible = True

        ' Disable fields
        EnableAllFields(False)
        dtpCheckIn.Enabled = False
        dtpCheckOut.Enabled = False
        btnCheckOut.Visible = False
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
        ProjectLogin.Close()
    End Sub

    Private Sub btnClosePanel_Click(sender As Object, e As EventArgs) Handles btnClosePanel.Click
        pnlInput.Visible = False
        ClearFields()
    End Sub

    ' ------------------- Submit CRUD -------------------
    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Try
            If Not ValidateFields() Then Return

            Using conn As MySqlConnection = DBConnection.GetConnection()
                conn.Open()

                Select Case currentMode
                    Case PetMode.Add

                        Dim query As String = "INSERT INTO pets (pet_name, species, breed, gender, owner_name, owner_contact, check_in, status) " &
                                              "VALUES (@pet_name, @species, @breed, @gender, @owner_name, @owner_contact, @check_in, 'Checked In')"
                        Using cmd As New MySqlCommand(query, conn)
                            cmd.Parameters.AddWithValue("@pet_name", txtPetName.Text)
                            cmd.Parameters.AddWithValue("@species", cmbSpecies.Text)
                            cmd.Parameters.AddWithValue("@breed", txtBreed.Text)
                            cmd.Parameters.AddWithValue("@gender", cmbGender.Text)
                            cmd.Parameters.AddWithValue("@owner_name", txtOwnerName.Text)
                            cmd.Parameters.AddWithValue("@owner_contact", txtOwnerContact.Text)
                            cmd.Parameters.AddWithValue("@check_in", dtpCheckIn.Value.Date)
                            cmd.ExecuteNonQuery()
                        End Using


                    Case PetMode.Update
                        If dgvPets.CurrentCell Is Nothing Then Return
                        Dim petID As Integer = dgvPets.CurrentRow.Cells("colPetID").Value
                        Dim query As String = "UPDATE pets SET pet_name=@pet_name, species=@species, breed=@breed, gender=@gender, " &
                                              "owner_name=@owner_name, owner_contact=@owner_contact WHERE pet_id=@pet_id"
                        Using cmd As New MySqlCommand(query, conn)
                            cmd.Parameters.AddWithValue("@pet_name", txtPetName.Text)
                            cmd.Parameters.AddWithValue("@species", cmbSpecies.Text)
                            cmd.Parameters.AddWithValue("@breed", txtBreed.Text)
                            cmd.Parameters.AddWithValue("@gender", cmbGender.Text)
                            cmd.Parameters.AddWithValue("@owner_name", txtOwnerName.Text)
                            cmd.Parameters.AddWithValue("@owner_contact", txtOwnerContact.Text)
                            cmd.Parameters.AddWithValue("@pet_id", petID)
                            cmd.ExecuteNonQuery()
                        End Using

                    Case PetMode.Delete
                        If dgvPets.CurrentCell Is Nothing Then Return
                        Dim result As DialogResult = MessageBox.Show("Are you sure you want to delete this pet record? This action cannot be undone.", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                        If result = DialogResult.No Then Return
                        Dim petIDDel As Integer = dgvPets.CurrentRow.Cells("colPetID").Value
                        Using cmd As New MySqlCommand("DELETE FROM pets WHERE pet_id=@pet_id", conn)
                            cmd.Parameters.AddWithValue("@pet_id", petIDDel)
                            cmd.ExecuteNonQuery()
                        End Using
                End Select
            End Using

            LoadPetsFromDB(status:="Checked In")
            ClearFields()
            pnlInput.Visible = False
            btnCheckOut.Visible = False

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    ' ------------------- Populate Fields -------------------
    Private Sub dgvPets_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPets.CellClick
        If e.RowIndex < 0 Then Return
        txtPetName.Text = dgvPets.Rows(e.RowIndex).Cells("colPetName").Value.ToString()
        cmbSpecies.Text = dgvPets.Rows(e.RowIndex).Cells("colSpecies").Value.ToString()
        txtBreed.Text = dgvPets.Rows(e.RowIndex).Cells("colBreed").Value.ToString()
        cmbGender.Text = dgvPets.Rows(e.RowIndex).Cells("colGender").Value.ToString()
        txtOwnerName.Text = dgvPets.Rows(e.RowIndex).Cells("colOwnerName").Value.ToString()
        txtOwnerContact.Text = dgvPets.Rows(e.RowIndex).Cells("colOwnerContact").Value.ToString()
    End Sub

    ' ------------------- Enable/Disable Fields -------------------
    Private Sub EnableAllFields(enable As Boolean)
        txtPetName.Enabled = enable
        cmbSpecies.Enabled = enable
        txtBreed.Enabled = enable
        cmbGender.Enabled = enable
        txtOwnerName.Enabled = enable
        txtOwnerContact.Enabled = enable
    End Sub

    Private Sub ClearFields()
        txtPetName.Clear()
        cmbSpecies.SelectedIndex = 0
        txtBreed.Clear()
        cmbGender.SelectedIndex = -1
        txtOwnerName.Clear()
        txtOwnerContact.Clear()
    End Sub

    ' ------------------- Validation -------------------
    Private Function ValidateFields() As Boolean
        If String.IsNullOrWhiteSpace(txtPetName.Text) Then
            MessageBox.Show("Pet name cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPetName.Focus() : Return False
        End If
        If cmbSpecies.SelectedIndex = -1 Then
            MessageBox.Show("Species cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbSpecies.Focus() : Return False
        End If
        If String.IsNullOrWhiteSpace(txtBreed.Text) Then
            MessageBox.Show("Breed cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtBreed.Focus() : Return False
        End If
        If cmbGender.SelectedIndex = -1 Then
            MessageBox.Show("Gender cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbGender.Focus() : Return False
        End If
        If String.IsNullOrWhiteSpace(txtOwnerName.Text) Then
            MessageBox.Show("Owner name cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtOwnerName.Focus() : Return False
        End If
        If String.IsNullOrWhiteSpace(txtOwnerContact.Text) Then
            MessageBox.Show("Owner contact cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtOwnerContact.Focus() : Return False
        End If
        If Not System.Text.RegularExpressions.Regex.IsMatch(txtPetName.Text, "^[a-zA-Z\s]+$") Then
            MessageBox.Show("Pet name must contain only letters and spaces.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPetName.Focus() : Return False
        End If
        If Not System.Text.RegularExpressions.Regex.IsMatch(txtBreed.Text, "^[a-zA-Z\s]+$") Then
            MessageBox.Show("Breed must contain only letters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtBreed.Focus() : Return False
        End If
        If Not System.Text.RegularExpressions.Regex.IsMatch(txtOwnerName.Text, "^[a-zA-Z\s]+$") Then
            MessageBox.Show("Owner name must contain only letters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtOwnerName.Focus() : Return False
        End If
        If Not IsNumeric(txtOwnerContact.Text) OrElse txtOwnerContact.Text.Length <> 11 Then
            MessageBox.Show("Owner contact must be exactly 11 digits.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtOwnerContact.Focus() : Return False
        End If
        If dtpCheckIn.Value.Date <> DateTime.Now.Date Then
            MessageBox.Show("Check-In date must be today.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            dtpCheckIn.Focus() : Return False
        End If
        If dtpCheckOut.Enabled AndAlso dtpCheckOut.Value.Date < dtpCheckIn.Value.Date Then
            MessageBox.Show("Check-Out cannot be before Check-In.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        If currentMode = PetMode.Update AndAlso dtpCheckOut.Value.Date > DateTime.Now.Date Then
            MessageBox.Show("Check-Out date cannot be in the future.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            dtpCheckOut.Focus() : Return False
        End If
        Return True
    End Function

    ' ------------------- Color & Sort -------------------
    Private Sub ColorAndSortRows()
        SortCheckedInToTop()
        For Each row As DataGridViewRow In dgvPets.Rows
            If row.IsNewRow OrElse Not row.Visible Then Continue For
            Dim status As String = If(row.Cells("colStatus").Value?.ToString(), "")
            row.DefaultCellStyle.BackColor = If(status = "Checked In", Color.FromArgb(211, 211, 255), Color.LightGray)
        Next
    End Sub

    Private Sub SortCheckedInToTop()
        Dim allRows = dgvPets.Rows.Cast(Of DataGridViewRow)().Where(Function(r) Not r.IsNewRow).ToList()
        Dim checkedInRows = allRows.Where(Function(r) r.Cells("colStatus").Value?.ToString() = "Checked In").ToList()
        Dim checkedOutRows = allRows.Except(checkedInRows).ToList()
        dgvPets.Rows.Clear()
        For Each row In checkedInRows
            dgvPets.Rows.Add(row.Cells.Cast(Of DataGridViewCell).Select(Function(c) c.Value).ToArray())
        Next
        For Each row In checkedOutRows
            dgvPets.Rows.Add(row.Cells.Cast(Of DataGridViewCell).Select(Function(c) c.Value).ToArray())
        Next
    End Sub

    Private Sub UpdateFilteredDashboard()
        Dim filteredRows = dgvPets.Rows.Cast(Of DataGridViewRow)().Count(Function(r) r.Visible AndAlso Not r.IsNewRow)
        btnUpdatePetMode.Enabled = filteredRows > 0
        btnDeletePetMode.Enabled = filteredRows > 0
    End Sub

    ' ------------------- Search & Refresh -------------------
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadPetsFromDB(cmbFilterSpecies.SelectedItem.ToString(), cmbFilterStatus.SelectedItem.ToString(), txtSearchKeyword.Text, dtpStartDate.Value.Date, dtpEndDate.Value.Date)
    End Sub

    Private Sub btnrefresh_Click(sender As Object, e As EventArgs) Handles btnrefresh.Click
        txtSearchKeyword.Clear()
        cmbFilterSpecies.Text = "All"
        cmbFilterStatus.Text = "All"
        dtpStartDate.Value = New DateTime(2025, 1, 1)
        dtpEndDate.Value = DateTime.Now
        LoadPetsFromDB(status:="Checked In")
    End Sub

    Private Sub Combo_DrawItem(sender As Object, e As DrawItemEventArgs) Handles cmbSpecies.DrawItem, cmbGender.DrawItem
        Dim cb As ComboBox = DirectCast(sender, ComboBox)
        If e.Index < 0 Then Return
        Using bg As New SolidBrush(Color.FromArgb(193, 207, 255))
            e.Graphics.FillRectangle(bg, e.Bounds)
        End Using
        Using textBrush As New SolidBrush(Color.Black)
            e.Graphics.DrawString(cb.Items(e.Index).ToString(), cb.Font, textBrush, e.Bounds)
        End Using
        e.DrawFocusRectangle()
    End Sub

    ' ------------------- Check-Out -------------------
    Private Sub btnCheckOut_Click(sender As Object, e As EventArgs) Handles btnCheckOut.Click
        Try
            Using conn As MySqlConnection = DBConnection.GetConnection()
                conn.Open()
                Using cmd As New MySqlCommand("UPDATE pets SET check_out=@check_out, status='Checked Out' WHERE pet_id=@pet_id", conn)
                    cmd.Parameters.AddWithValue("@check_out", DateTime.Now.Date)
                    cmd.Parameters.AddWithValue("@pet_id", dgvPets.CurrentRow.Cells("colPetID").Value)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Pet checked out successfully.", "Checkout", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadPetsFromDB()
        Catch ex As Exception
            MessageBox.Show("Error during checkout: " & ex.Message)
        End Try
    End Sub

End Class
