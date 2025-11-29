Public Class Form75
    Private originalButtonSize As Size
    Private originalButtonLocation As Point
    Private isButtonExpanded As Boolean = False
    Private expandFactor As Double = 1.1 ' 10% larger

    Private Sub Form75_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        originalButtonSize = Button1.Size
        originalButtonLocation = Button1.Location
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Close all forms except Form1, Midterms, and Week7
        For Each f As Form In Application.OpenForms.OfType(Of Form).ToList()
            If f IsNot Form1 AndAlso f IsNot Midterms AndAlso f IsNot Week7 Then
                f.Close()
            End If
        Next

        ' Make sure Midterms is still shown (but not on top)
        Midterms.Show()

        ' Show Week7 and bring it to the front
        Week7.Show()
        Week7.BringToFront()
    End Sub

    Private Sub Button1_MouseEnter(sender As Object, e As EventArgs) Handles Button1.MouseEnter
        If isButtonExpanded Then Return

        Dim newW As Integer = CInt(originalButtonSize.Width * expandFactor)
        Dim newH As Integer = CInt(originalButtonSize.Height * expandFactor)

        ' Keep center fixed
        Dim offsetX As Integer = (newW - originalButtonSize.Width) \ 2
        Dim offsetY As Integer = (newH - originalButtonSize.Height) \ 2

        Button1.Size = New Size(newW, newH)
        Button1.Location = New Point(originalButtonLocation.X - offsetX, originalButtonLocation.Y - offsetY)

        isButtonExpanded = True

    End Sub

    Private Sub Button1_MouseLeave(sender As Object, e As EventArgs) Handles Button1.MouseLeave
        If Not isButtonExpanded Then Return

        Button1.Size = originalButtonSize
        Button1.Location = originalButtonLocation

        isButtonExpanded = False

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Form71.TopLevel = False
        Form71.FormBorderStyle = FormBorderStyle.None
        Form71.Dock = DockStyle.Fill
        Form71.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form71)
        Form71.BringToFront()
        Form71.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form71.Opacity < 1 Then
                                   Form71.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Form72.TopLevel = False
        Form72.FormBorderStyle = FormBorderStyle.None
        Form72.Dock = DockStyle.Fill
        Form72.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form72)
        Form72.BringToFront()
        Form72.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form72.Opacity < 1 Then
                                   Form72.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Form73.TopLevel = False
        Form73.FormBorderStyle = FormBorderStyle.None
        Form73.Dock = DockStyle.Fill
        Form73.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form73)
        Form73.BringToFront()
        Form73.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form73.Opacity < 1 Then
                                   Form73.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Form74.TopLevel = False
        Form74.FormBorderStyle = FormBorderStyle.None
        Form74.Dock = DockStyle.Fill
        Form74.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form74)
        Form74.BringToFront()
        Form74.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form74.Opacity < 1 Then
                                   Form74.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    'OUTPUT

    Private Sub BtnShowMonths_Click(sender As Object, e As EventArgs) Handles BtnShowMonths.Click
        ' Reset DataGridView
        dgvMonths.Rows.Clear()
        dgvMonths.Columns.Clear()

        ' Add columns
        dgvMonths.Columns.Add("colIndex0", "Index (0-based)")
        dgvMonths.Columns.Add("colMonth0", "Month (0-based)")
        dgvMonths.Columns.Add("colIndex1", "Index (1-based)")
        dgvMonths.Columns.Add("colMonth1", "Month (1-based)")

        ' Arrays
        Dim months0() As String = {"January", "February", "March", "April", "May",
                               "June", "July", "August", "September",
                               "October", "November", "December"}

        Dim months1() As String = {"", "January", "February", "March", "April", "May",
                               "June", "July", "August", "September",
                               "October", "November", "December"}

        ' Fill DataGridView with side-by-side comparison
        For i As Integer = 0 To months0.Length - 1
            dgvMonths.Rows.Add(i, months0(i), i + 1, months1(i + 1))
        Next

        ' Make it look nicer
        dgvMonths.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvMonths.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgvMonths.RowHeadersVisible = False

        ' Highlight the current month
        Dim currentMonth As Integer = DateTime.Now.Month ' 1 = January, 12 = December
        dgvMonths.Rows(currentMonth - 1).DefaultCellStyle.BackColor = Color.LightYellow
        dgvMonths.Rows(currentMonth - 1).DefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
    End Sub


End Class