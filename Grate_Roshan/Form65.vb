Public Class Form65
    Private originalButtonSize As Size
    Private originalButtonLocation As Point
    Private isButtonExpanded As Boolean = False
    Private expandFactor As Double = 1.1 ' 10% larger
    Private Sub Form65_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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

    Private Sub Output_Click(sender As Object, e As EventArgs) Handles Output.Click
        Panel3.Visible = False
        Panel4.Visible = True
        Panel4.BringToFront()
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        Panel4.Visible = False
        Panel3.Visible = True
        Panel3.BringToFront()
    End Sub

    Private Sub btnCompare_Click(sender As Object, e As EventArgs) Handles btnCompare.Click
        Dim num1, num2 As Decimal

        If Not Decimal.TryParse(txtNum1.Text.Trim(), num1) OrElse
           Not Decimal.TryParse(txtNum2.Text.Trim(), num2) Then
            MessageBox.Show("Please enter valid numbers.")
            Return
        End If

        ' Prepare table
        dgvRelations.Rows.Clear()
        dgvRelations.ColumnCount = 3
        dgvRelations.Columns(0).Name = "Expression"
        dgvRelations.Columns(1).Name = "Evaluation"
        dgvRelations.Columns(2).Name = "Result"

        ' Build truth table
        dgvRelations.Rows.Add($"{num1} = {num2}", "Equal To", (num1 = num2))
        dgvRelations.Rows.Add($"{num1} <> {num2}", "Not Equal To", (num1 <> num2))
        dgvRelations.Rows.Add($"{num1} > {num2}", "Greater Than", (num1 > num2))
        dgvRelations.Rows.Add($"{num1} < {num2}", "Less Than", (num1 < num2))
        dgvRelations.Rows.Add($"{num1} >= {num2}", "Greater Or Equal", (num1 >= num2))
        dgvRelations.Rows.Add($"{num1} <= {num2}", "Less Or Equal", (num1 <= num2))
    End Sub
End Class