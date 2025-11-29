Public Class Form61
    Private originalButtonSize As Size
    Private originalButtonLocation As Point
    Private isButtonExpanded As Boolean = False
    Private expandFactor As Double = 1.1 ' 10% larger
    Private Sub Form61_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Save Button11's original size and location for hover animation
        originalButtonSize = Button11.Size
        originalButtonLocation = Button11.Location

        ' ensure progressbar min/max are correct if not set in designer
        pbSales.Minimum = 0
        pbSales.Maximum = 100
        pbSales.Value = 0

        ' Initialize DataGridView visually
        dgvBonus.Rows.Clear()
        dgvBonus.ColumnCount = 4
        dgvBonus.Columns(0).Name = "Sales"
        dgvBonus.Columns(1).Name = "Target"
        dgvBonus.Columns(2).Name = "Condition"
        dgvBonus.Columns(3).Name = "Result"

        lblMessage.Text = String.Empty
        picFireworks.Visible = False
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Form62.TopLevel = False
        Form62.FormBorderStyle = FormBorderStyle.None
        Form62.Dock = DockStyle.Fill
        Form62.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form62)
        Form62.BringToFront()
        Form62.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form62.Opacity < 1 Then
                                   Form62.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Form63.TopLevel = False
        Form63.FormBorderStyle = FormBorderStyle.None
        Form63.Dock = DockStyle.Fill
        Form63.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form63)
        Form63.BringToFront()
        Form63.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form63.Opacity < 1 Then
                                   Form63.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Form64.TopLevel = False
        Form64.FormBorderStyle = FormBorderStyle.None
        Form64.Dock = DockStyle.Fill
        Form64.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form64)
        Form64.BringToFront()
        Form64.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form64.Opacity < 1 Then
                                   Form64.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Form65.TopLevel = False
        Form65.FormBorderStyle = FormBorderStyle.None
        Form65.Dock = DockStyle.Fill
        Form65.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form65)
        Form65.BringToFront()
        Form65.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form65.Opacity < 1 Then
                                   Form65.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Form66.TopLevel = False
        Form66.FormBorderStyle = FormBorderStyle.None
        Form66.Dock = DockStyle.Fill
        Form66.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form66)
        Form66.BringToFront()
        Form66.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form66.Opacity < 1 Then
                                   Form66.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Form67.TopLevel = False
        Form67.FormBorderStyle = FormBorderStyle.None
        Form67.Dock = DockStyle.Fill
        Form67.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form67)
        Form67.BringToFront()
        Form67.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form67.Opacity < 1 Then
                                   Form67.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Form68.TopLevel = False
        Form68.FormBorderStyle = FormBorderStyle.None
        Form68.Dock = DockStyle.Fill
        Form68.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form68)
        Form68.BringToFront()
        Form68.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form68.Opacity < 1 Then
                                   Form68.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Form69.TopLevel = False
        Form69.FormBorderStyle = FormBorderStyle.None
        Form69.Dock = DockStyle.Fill
        Form69.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form69)
        Form69.BringToFront()
        Form69.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form69.Opacity < 1 Then
                                   Form69.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        Form601.TopLevel = False
        Form601.FormBorderStyle = FormBorderStyle.None
        Form601.Dock = DockStyle.Fill
        Form601.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form601)
        Form601.BringToFront()
        Form601.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form601.Opacity < 1 Then
                                   Form601.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        ' Close all forms except Form1, Midterms, and Week3
        For Each f As Form In Application.OpenForms.OfType(Of Form).ToList()
            If f IsNot Form1 AndAlso f IsNot Midterms AndAlso f IsNot Week6 Then
                f.Close()
            End If
        Next

        ' Make sure Midterms is still shown (but not on top)
        Midterms.Show()

        ' Show Week6 and bring it to the front
        Week6.Show()
        Week6.BringToFront()
    End Sub

    Private Sub Button11_MouseEnter(sender As Object, e As EventArgs) Handles Button11.MouseEnter
        If isButtonExpanded Then Return

        Dim newW As Integer = CInt(originalButtonSize.Width * expandFactor)
        Dim newH As Integer = CInt(originalButtonSize.Height * expandFactor)

        Dim offsetX As Integer = (newW - originalButtonSize.Width) \ 2
        Dim offsetY As Integer = (newH - originalButtonSize.Height) \ 2

        Button11.Size = New Size(newW, newH)
        Button11.Location = New Point(originalButtonLocation.X - offsetX, originalButtonLocation.Y - offsetY)

        isButtonExpanded = True
    End Sub

    Private Sub Button11_MouseLeave(sender As Object, e As EventArgs) Handles Button11.MouseLeave
        If Not isButtonExpanded Then Return

        Button11.Size = originalButtonSize
        Button11.Location = originalButtonLocation

        isButtonExpanded = False
    End Sub

    ' Target sales — change if you want a different goal
    Private ReadOnly targetSales As Decimal = 50000D

    ' Progress animation state
    Private currentProgress As Integer = 0
    Private targetProgress As Integer = 0

    ' Button: Check Bonus
    Private Sub btnCheckBonus_Click(sender As Object, e As EventArgs) Handles btnCheckBonus.Click
        ' Validate input
        Dim salesValue As Decimal
        Dim raw As String = txtSales.Text.Trim()
        If raw = String.Empty OrElse Not Decimal.TryParse(raw, salesValue) Then
            MessageBox.Show("Please enter a valid numeric Sales amount (e.g. 30000).", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If salesValue < 0D Then
            MessageBox.Show("Sales cannot be negative.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Compute target progress percent (0..100)
        targetProgress = Math.Min(100, CInt((salesValue / targetSales) * 100D))
        If targetProgress < 0 Then targetProgress = 0

        ' Prepare / update the DataGridView table (one row)
        dgvBonus.Rows.Clear()
        dgvBonus.ColumnCount = 4
        dgvBonus.Columns(0).Name = "Sales"
        dgvBonus.Columns(1).Name = "Target"
        dgvBonus.Columns(2).Name = "Condition"
        dgvBonus.Columns(3).Name = "Result"

        Dim condition As Boolean = (salesValue > targetSales)

        dgvBonus.Rows.Add(salesValue.ToString("C0"),
                          targetSales.ToString("C0"),
                          $"Sales > {targetSales.ToString("C0")}",
                          condition.ToString())

        ' Set message & GIF visibility
        If condition Then
            lblMessage.Text = "🎉 Bonus Achieved!"
            lblMessage.ForeColor = Color.Green
            picFireworks.Visible = True
            Try
                picFireworks.Image = My.Resources.fireworks   ' ensure you have a resource named 'fireworks'
            Catch ex As Exception
                ' fallback: hide if resource not found
                picFireworks.Visible = False
            End Try
        Else
            lblMessage.Text = $"Keep going! You need {(targetSales - salesValue):C0} more."
            lblMessage.ForeColor = Color.DarkOrange
            picFireworks.Visible = False
        End If

        ' Start smooth animation of progress bar
        tmrProgress.Start()
    End Sub

    ' Timer tick: animate pbSales.Value towards targetProgress
    Private Sub tmrProgress_Tick(sender As Object, e As EventArgs) Handles tmrProgress.Tick
        ' Ensure ProgressBar max/min are set in designer (0..100)
        If currentProgress < targetProgress Then
            currentProgress += 1
            If currentProgress > pbSales.Maximum Then currentProgress = pbSales.Maximum
            pbSales.Value = currentProgress
        ElseIf currentProgress > targetProgress Then
            currentProgress -= 1
            If currentProgress < pbSales.Minimum Then currentProgress = pbSales.Minimum
            pbSales.Value = currentProgress
        Else
            tmrProgress.Stop()
        End If
    End Sub
End Class