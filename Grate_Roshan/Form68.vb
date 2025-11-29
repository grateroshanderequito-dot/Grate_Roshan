Public Class Form68
    Private originalButtonSize As Size
    Private originalButtonLocation As Point
    Private isButtonExpanded As Boolean = False
    Private expandFactor As Double = 1.1 ' 10% larger
    Private Sub Form68_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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

    'Compare Strings Panel
    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        Mainpanel.Visible = False
        Comparingpanel.Visible = True
        Comparingpanel.BringToFront()
    End Sub

    Private Sub Button18_Click(sender As Object, e As EventArgs) Handles Button18.Click
        Comparingpanel.Visible = False
        Mainpanel.Visible = True
        Mainpanel.BringToFront()
    End Sub
    Private Sub btnCompareStrings_Click(sender As Object, e As EventArgs) Handles btnCompareStrings.Click
        Dim str1 As String = txtCompare1.Text
        Dim str2 As String = txtCompare2.Text

        If str1 = str2 Then
            lblCompareResult.Text = "Result: Match!"
            lblCompareResult.ForeColor = Color.Green
        Else
            lblCompareResult.Text = "Result: Not Match."
            lblCompareResult.ForeColor = Color.Red
        End If
    End Sub

    'No Input Panel
    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        Mainpanel.Visible = False
        Noinputpanel.Visible = True
        Noinputpanel.BringToFront()
    End Sub

    Private Sub Button19_Click(sender As Object, e As EventArgs) Handles Button19.Click
        Noinputpanel.Visible = False
        Mainpanel.Visible = True
        Mainpanel.BringToFront()
    End Sub
    Private Sub BtnCheckNoInput_Click(sender As Object, e As EventArgs) Handles BtnCheckNoInput.Click
        Dim str As String = txtNoInput.Text.Trim()

        If str = "" Then
            lblNoInputResult.Text = "No input entered."
            lblNoInputResult.ForeColor = Color.Red
        Else
            ' 👉 Try to perform an operation with the input
            Dim number As Integer

            If Integer.TryParse(str, number) Then
                ' Example operation: double the number
                Dim result As Integer = number * 2
                lblNoInputResult.Text = "You entered: " & number & vbCrLf &
                                        "Doubled value: " & result
                lblNoInputResult.ForeColor = Color.Blue
            Else
                lblNoInputResult.Text = "Invalid input." & vbCrLf &
                                        "Please enter a number."
                lblNoInputResult.ForeColor = Color.Red
            End If
        End If
    End Sub

    'LowerUpperpanel
    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click
        Mainpanel.Visible = False
        LowerUpperpanel.Visible = True
        LowerUpperpanel.BringToFront()
    End Sub

    Private Sub Button20_Click(sender As Object, e As EventArgs) Handles Button20.Click
        LowerUpperpanel.Visible = False
        Mainpanel.Visible = True
        Mainpanel.BringToFront()
    End Sub
    Private Sub BtnConvertCase_Click(sender As Object, e As EventArgs) Handles BtnConvertCase.Click
        Dim str As String = txtCaseInput.Text

        lblUpperResult.Text = "Uppercase: " & str.ToUpper()
        lblLowerResult.Text = "Lowercase: " & str.ToLower()
    End Sub

    'Is Numeric Panel
    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        Mainpanel.Visible = False
        Isnumericpanel.Visible = True
        Isnumericpanel.BringToFront()
    End Sub

    Private Sub Button21_Click(sender As Object, e As EventArgs) Handles Button21.Click
        Isnumericpanel.Visible = False
        Mainpanel.Visible = True
        Mainpanel.BringToFront()
    End Sub
    Private Sub BtnCheckNumeric_Click(sender As Object, e As EventArgs) Handles btnCheckNumeric.Click
        Dim str As String = txtNumericInput.Text.Trim()

        If IsNumeric(str) Then
            lblNumericResult.Text = "Age: " & str
            lblNumericResult.ForeColor = Color.Green
        Else
            lblNumericResult.Text = "Not a number."
            lblNumericResult.ForeColor = Color.Red
        End If
    End Sub

    'Length Panel
    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        Mainpanel.Visible = False
        Lengthpanel.Visible = True
        Lengthpanel.BringToFront()
    End Sub

    Private Sub Button22_Click(sender As Object, e As EventArgs) Handles Button22.Click
        Lengthpanel.Visible = False
        Mainpanel.Visible = True
        Mainpanel.BringToFront()
    End Sub
    Private Sub BtnCheckPassword_Click(sender As Object, e As EventArgs) Handles BtnCheckPassword.Click
        Dim password As String = txtPasswordInput.Text
        Dim length As Integer = password.Length

        If length < 8 Then
            lblPasswordResult.Text = "Password too short." & vbCrLf &
                                 "Must be at least 8 characters."
            lblPasswordResult.ForeColor = Color.Red
        Else
            lblPasswordResult.Text = "Valid password length." & vbCrLf &
                                 "Characters entered: " & length.ToString()
            lblPasswordResult.ForeColor = Color.Green
        End If
    End Sub

    'Trim Panel
    Private Sub Button17_Click(sender As Object, e As EventArgs) Handles Button17.Click
        Mainpanel.Visible = False
        Trimpanel.Visible = True
        Trimpanel.BringToFront()
    End Sub
    Private Sub Button23_Click(sender As Object, e As EventArgs) Handles Button23.Click
        Trimpanel.Visible = False
        Mainpanel.Visible = True
        Mainpanel.BringToFront()
    End Sub

    Private Sub BtnTrimSpaces_Click(sender As Object, e As EventArgs) Handles btnTrimSpaces.Click
        Dim str As String = txtTrimInput.Text

        lblTrimResult.Text = "Trim: '" & str.Trim() & "'"
        lblTrimStartResult.Text = "TrimStart: '" & str.TrimStart() & "'"
        lblTrimEndResult.Text = "TrimEnd: '" & str.TrimEnd() & "'"
    End Sub


End Class