Public Class Form69
    Private originalButtonSize As Size
    Private originalButtonLocation As Point
    Private isButtonExpanded As Boolean = False
    Private expandFactor As Double = 1.1 ' 10% larger
    Private Sub Form69_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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

    ' DO WHILE LOOP
    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        DoWhilePanel.Visible = Not DoWhilePanel.Visible
    End Sub

    Private Sub BtnDoWhile_Click(sender As Object, e As EventArgs) Handles BtnDoWhile.Click
        Dim limit As Integer
        Dim inputText As String = TxtDoWhileText.Text.Trim()

        ' Clear previous results
        LstDoWhileOutput.Items.Clear()

        ' Check if user entered something in TxtDoWhileText
        If inputText = "" Then
            LstDoWhileOutput.Items.Add("Please enter text to repeat.")
            Exit Sub
        End If

        ' Validate if limit is a number
        If Integer.TryParse(TxtDoWhileLimit.Text, limit) Then
            Dim counter As Integer = 1
            Do While counter <= limit
                LstDoWhileOutput.Items.Add(counter & ". " & inputText)
                counter += 1
            Loop
        Else
            LstDoWhileOutput.Items.Add("Enter a valid number for the limit.")
        End If
    End Sub

    'DO UNTIL LOOP
    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        DoUntilPanel.Visible = Not DoUntilPanel.Visible
    End Sub

    Private SecretNumber As Integer = 5  ' Example secret number

    Private Sub BtnGuess_Click(sender As Object, e As EventArgs) Handles BtnGuess.Click
        Dim guess As Integer

        If Integer.TryParse(TxtGuess.Text, guess) Then
            ' Run until the guess matches the secret number
            Do Until guess = SecretNumber
                LblResult.Text = "Wrong guess. Try again!"
                Return  ' Exit and wait for next button click
            Loop

            ' If condition becomes True (guess = SecretNumber)
            LblResult.Text = "🎉 Correct! The secret number is " & SecretNumber
        Else
            LblResult.Text = "Please enter a valid number."
        End If
    End Sub

    'FOR...NEXT LOOP
    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click
        ForNextPanel.Visible = Not ForNextPanel.Visible
    End Sub
    Private Sub BtnStartCountUp_Click(sender As Object, e As EventArgs) Handles BtnStartCountUp.Click
        Dim limit As Integer

        ' Clear previous output
        LstCountUp.Items.Clear()

        ' Validate input
        If Integer.TryParse(TxtCountUpLimit.Text, limit) Then
            For i As Integer = 0 To limit
                LstCountUp.Items.Add("⏱ " & i)
                Application.DoEvents()
                Threading.Thread.Sleep(500) ' Half-second delay
            Next
            LstCountUp.Items.Add("✅ Finished counting!")
        Else
            LstCountUp.Items.Add("Please enter a valid number.")
        End If
    End Sub

    'NESTED LOOP
    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        NestedLoopPanel.Visible = Not NestedLoopPanel.Visible
    End Sub
    Private Sub BtnStartClock_Click(sender As Object, e As EventArgs) Handles BtnStartClock.Click
        ' Simulates a digital clock using nested loops
        For intHours As Integer = 0 To 23
            LblHours.Text = intHours.ToString("D2") ' Show 2 digits (e.g., 01, 02)
            For intMinutes As Integer = 0 To 59
                LblMinutes.Text = intMinutes.ToString("D2")
                For intSeconds As Integer = 0 To 59
                    LblSeconds.Text = intSeconds.ToString("D2")
                    Application.DoEvents()
                    Threading.Thread.Sleep(100) ' Adjust speed for simulation
                Next
            Next
        Next
    End Sub

End Class