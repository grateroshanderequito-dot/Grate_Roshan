Public Class Form66
    Private originalButtonSize As Size
    Private originalButtonLocation As Point
    Private isButtonExpanded As Boolean = False
    Private expandFactor As Double = 1.1 ' 10% larger
    Private Sub Form66_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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

    Private Sub Backbtn_Click(sender As Object, e As EventArgs) Handles Backbtn.Click
        Panel4.Visible = False
        Panel3.Visible = True
        Panel3.BringToFront()
    End Sub

    Private Sub btnEvaluate_Click(sender As Object, e As EventArgs) Handles btnEvaluate.Click
        Dim A As Boolean = chkA.Checked
        Dim B As Boolean = chkB.Checked

        ' Reset table
        dgvLogic.Rows.Clear()
        dgvLogic.ColumnCount = 3
        dgvLogic.Columns(0).Name = "Expression"
        dgvLogic.Columns(1).Name = "Evaluation"
        dgvLogic.Columns(2).Name = "Result"

        ' Truth Table Rows
        dgvLogic.Rows.Add("A AND B", $"{A} AND {B}", (A And B))
        dgvLogic.Rows.Add("A OR B", $"{A} OR {B}", (A Or B))
        dgvLogic.Rows.Add("A XOR B", $"{A} XOR {B}", (A Xor B))
        dgvLogic.Rows.Add("NOT A", $"NOT {A}", (Not A))
        dgvLogic.Rows.Add("NOT B", $"NOT {B}", (Not B))
    End Sub
End Class