Public Class Form63
    Private originalButtonSize As Size
    Private originalButtonLocation As Point
    Private isButtonExpanded As Boolean = False
    Private expandFactor As Double = 1.1 ' 10% larger
    Private Sub Form63_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Save Button11's original size and location for hover animation
        originalButtonSize = Button11.Size
        originalButtonLocation = Button11.Location
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form61.TopLevel = False
        Form61.FormBorderStyle = FormBorderStyle.None
        Form61.Dock = DockStyle.Fill
        Form61.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form61)
        Form61.BringToFront()
        Form61.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form61.Opacity < 1 Then
                                   Form61.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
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

    Private Sub btnEvaluate_Click(sender As Object, e As EventArgs) Handles btnEvaluate.Click
        Dim salary As Decimal
        If Not Decimal.TryParse(txtSalary.Text.Trim(), salary) Then
            MessageBox.Show("Enter a valid salary.")
            Return
        End If

        Dim years As Integer = CInt(nudYears.Value)

        ' Reset visuals
        picResult.Image = Nothing
        dgvApplicant.Rows.Clear()
        dgvApplicant.ColumnCount = 4
        dgvApplicant.Columns(0).Name = "Salary"
        dgvApplicant.Columns(1).Name = "Years"
        dgvApplicant.Columns(2).Name = "Condition"
        dgvApplicant.Columns(3).Name = "Result"

        ' ----------- Nested If logic -----------
        If salary > 30000D Then
            If years > 2 Then
                lblResult.Text = "✅ Applicant Qualifies"
                lblResult.ForeColor = Color.Green
                picResult.Image = My.Resources.check
                dgvApplicant.Rows.Add(salary, years, "Salary > 30000 AND Years > 2", True)
            Else
                lblResult.Text = "❌ Not Qualified (Need > 2 years)"
                lblResult.ForeColor = Color.Red
                picResult.Image = My.Resources.wrong
                dgvApplicant.Rows.Add(salary, years, "Salary > 30000 AND Years <= 2", False)
            End If

        Else ' Salary <= 30000
            If years > 5 Then
                lblResult.Text = "✅ Applicant Qualifies (Long Service)"
                lblResult.ForeColor = Color.Green
                picResult.Image = My.Resources.check
                dgvApplicant.Rows.Add(salary, years, "Salary <= 30000 AND Years > 5", True)
            Else
                lblResult.Text = "❌ Not Qualified"
                lblResult.ForeColor = Color.Red
                picResult.Image = My.Resources.wrong
                dgvApplicant.Rows.Add(salary, years, "Salary <= 30000 AND Years <= 5", False)
            End If
        End If
    End Sub
End Class