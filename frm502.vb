Imports System.Globalization

Public Class frm502
    ' Button1 → frm51
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        frm51.TopLevel = False
        frm51.FormBorderStyle = FormBorderStyle.None
        frm51.Dock = DockStyle.Fill
        frm51.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(frm51)
        frm51.BringToFront()
        frm51.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If frm51.Opacity < 1 Then
                                   frm51.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' Button2 → frm52
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        frm52.TopLevel = False
        frm52.FormBorderStyle = FormBorderStyle.None
        frm52.Dock = DockStyle.Fill
        frm52.Opacity = 0
        Me.Parent.Controls.Add(frm52)
        frm52.BringToFront()
        frm52.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If frm52.Opacity < 1 Then
                                   frm52.Opacity += 0.5
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' Button3 → frm53
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        frm53.TopLevel = False
        frm53.FormBorderStyle = FormBorderStyle.None
        frm53.Dock = DockStyle.Fill
        frm53.Opacity = 0
        Me.Parent.Controls.Add(frm53)
        frm53.BringToFront()
        frm53.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If frm53.Opacity < 1 Then
                                   frm53.Opacity += 0.5
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' Button4 → frm54
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        frm54.TopLevel = False
        frm54.FormBorderStyle = FormBorderStyle.None
        frm54.Dock = DockStyle.Fill
        frm54.Opacity = 0
        Me.Parent.Controls.Add(frm54)
        frm54.BringToFront()
        frm54.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If frm54.Opacity < 1 Then
                                   frm54.Opacity += 0.5
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' Button5 → frm55
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        frm55.TopLevel = False
        frm55.FormBorderStyle = FormBorderStyle.None
        frm55.Dock = DockStyle.Fill
        frm55.Opacity = 0
        Me.Parent.Controls.Add(frm55)
        frm55.BringToFront()
        frm55.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If frm55.Opacity < 1 Then
                                   frm55.Opacity += 0.5
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' Button6 → frm56
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        frm56.TopLevel = False
        frm56.FormBorderStyle = FormBorderStyle.None
        frm56.Dock = DockStyle.Fill
        frm56.Opacity = 0
        Me.Parent.Controls.Add(frm56)
        frm56.BringToFront()
        frm56.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If frm56.Opacity < 1 Then
                                   frm56.Opacity += 0.5
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' Button7 → frm57
    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        frm57.TopLevel = False
        frm57.FormBorderStyle = FormBorderStyle.None
        frm57.Dock = DockStyle.Fill
        frm57.Opacity = 0
        Me.Parent.Controls.Add(frm57)
        frm57.BringToFront()
        frm57.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If frm57.Opacity < 1 Then
                                   frm57.Opacity += 0.5
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' Button8 → frm58
    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        frm58.TopLevel = False
        frm58.FormBorderStyle = FormBorderStyle.None
        frm58.Dock = DockStyle.Fill
        frm58.Opacity = 0
        Me.Parent.Controls.Add(frm58)
        frm58.BringToFront()
        frm58.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If frm58.Opacity < 1 Then
                                   frm58.Opacity += 0.5
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' Button9 → frm59
    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        frm59.TopLevel = False
        frm59.FormBorderStyle = FormBorderStyle.None
        frm59.Dock = DockStyle.Fill
        frm59.Opacity = 0
        Me.Parent.Controls.Add(frm59)
        frm59.BringToFront()
        frm59.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If frm59.Opacity < 1 Then
                                   frm59.Opacity += 0.5
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' Button10 → frm501
    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        frm501.TopLevel = False
        frm501.FormBorderStyle = FormBorderStyle.None
        frm501.Dock = DockStyle.Fill
        frm501.Opacity = 0
        Me.Parent.Controls.Add(frm501)
        frm501.BringToFront()
        frm501.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If frm501.Opacity < 1 Then
                                   frm501.Opacity += 0.5
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' Button11 → frm502

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        ' Close all forms except Form1, Midterms, and Week5
        For Each f As Form In Application.OpenForms.OfType(Of Form).ToList()
            If f IsNot Form1 AndAlso f IsNot Midterms AndAlso f IsNot Week5 Then
                f.Close()
            End If
        Next

        ' Make sure Midterms is still shown (but not on top)
        Midterms.Show()

        ' Show Week5 and bring it to the front
        Week5.Show()
        Week5.BringToFront()
    End Sub
    ' Hover animation helpers for Button12
    Private originalButtonSize As Size
    Private originalButtonLocation As Point
    Private isButtonExpanded As Boolean = False
    Private expandFactor As Double = 1.1 ' 10% larger

    Private Sub Button12_MouseEnter(sender As Object, e As EventArgs) Handles Button12.MouseEnter
        If isButtonExpanded Then Return

        Dim newW As Integer = CInt(originalButtonSize.Width * expandFactor)
        Dim newH As Integer = CInt(originalButtonSize.Height * expandFactor)

        Dim offsetX As Integer = (newW - originalButtonSize.Width) \ 2
        Dim offsetY As Integer = (newH - originalButtonSize.Height) \ 2

        Button12.Size = New Size(newW, newH)
        Button12.Location = New Point(originalButtonLocation.X - offsetX, originalButtonLocation.Y - offsetY)

        isButtonExpanded = True
    End Sub

    Private Sub Button12_MouseLeave(sender As Object, e As EventArgs) Handles Button12.MouseLeave
        If Not isButtonExpanded Then Return

        Button12.Size = originalButtonSize
        Button12.Location = originalButtonLocation

        isButtonExpanded = False
    End Sub
    Private Sub frm51_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Save Button12's original size and location for hover animation
        originalButtonSize = Button12.Size
        originalButtonLocation = Button12.Location
    End Sub

    ' CALCULATOR START

    Private operand1 As Double
    Private operand2 As Double
    Private hasOperand1 As Boolean = False
    Private operation As String = ""

    ' ----- Helper: parse user input robustly -----
    Private Function TryParseInput(ByVal s As String, ByRef value As Double) As Boolean
        s = s.Trim()
        If s = "" Then Return False

        ' Try current culture first (accepts "," or "." depending on user)
        If Double.TryParse(s, NumberStyles.Float Or NumberStyles.AllowThousands, CultureInfo.CurrentCulture, value) Then
            Return True
        End If
        ' Try invariant with '.' decimal
        If Double.TryParse(s.Replace(",", "."), NumberStyles.Float, CultureInfo.InvariantCulture, value) Then
            Return True
        End If
        Return False
    End Function

    ' ----- Helper: format numbers nicely -----
    Private Function FormatNumber(d As Double) As String
        If Double.IsNaN(d) Then Return "NaN"
        If Double.IsPositiveInfinity(d) Then Return "Infinity"
        If Double.IsNegativeInfinity(d) Then Return "-Infinity"

        ' If practically an integer, show without decimals
        If Math.Abs(d - Math.Truncate(d)) < 0.000000000001 Then
            Return Math.Truncate(d).ToString("F0", CultureInfo.InvariantCulture)
        End If

        ' Otherwise show up to 12 significant digits (no unnecessary trailing zeros)
        Return d.ToString("G12", CultureInfo.InvariantCulture)
    End Function

    ' ----- Number buttons (0-9 and dot) -----
    Private Sub Number_Click(sender As Object, e As EventArgs) Handles btnDot.Click, btn9.Click, btn8.Click, btn7.Click, btn6.Click, btn5.Click, btn4.Click, btn3.Click, btn2.Click, btn1.Click, btn0.Click


        Dim b As Button = CType(sender, Button)

        ' Prevent multiple decimal points
        If b Is btnDot AndAlso txtInput.Text.Contains(".") Then Return

        txtInput.Text &= b.Text
    End Sub

    ' ----- Operator buttons (+ - * / \ MOD ^) -----
    Private Sub Operator_Click(sender As Object, e As EventArgs) Handles btnSub.Click, btnPow.Click, btnMul.Click, btnMod.Click, btnIntDiv.Click, btnDiv.Click, btnAdd.Click


        Dim b As Button = CType(sender, Button)
        Dim value As Double

        If Not TryParseInput(txtInput.Text, value) Then
            txtExplanation.Text = "Please enter a valid first number before choosing an operation."
            Return
        End If

        operand1 = value
        hasOperand1 = True
        operation = b.Text.Trim().ToUpperInvariant() ' store the operator text (e.g. "+", "MOD", "\")

        ' Clear the input to allow entering second operand
        txtInput.Clear()
        txtExplanation.Text = $"Operator '{operation}' selected. Enter the second number then press '=' to compute."
    End Sub

    ' ----- Square root (immediate operation) -----
    Private Sub btnSqrt_Click(sender As Object, e As EventArgs) Handles btnSqrt.Click
        Dim value As Double
        If Not TryParseInput(txtInput.Text, value) Then
            txtExplanation.Text = "Please enter a valid number to find the square root."
            Return
        End If

        If value < 0 Then
            txtExplanation.Text = $"The square root of a negative number ({FormatNumber(value)}) is not a real number. This calculator returns a real result only."
            Return
        End If

        Dim result = Math.Sqrt(value)
        txtInput.Text = FormatNumber(result)
        txtExplanation.Text =
            $"Operation: Square root." & vbCrLf &
            $"Description: The principal (non-negative) square root of {FormatNumber(value)}." & vbCrLf &
            $"Calculation: √{FormatNumber(value)} = {FormatNumber(result)}." & vbCrLf &
            $"Conclusion: The square root of {FormatNumber(value)} is {FormatNumber(result)}."
    End Sub

    ' ----- Equals: compute and produce a sentence explanation -----
    Private Sub btnEqual_Click(sender As Object, e As EventArgs) Handles btnEqual.Click
        If Not hasOperand1 Then
            txtExplanation.Text = "No operation selected. Enter a number, choose an operator, then enter the second number and press '='."
            Return
        End If

        If Not TryParseInput(txtInput.Text, operand2) Then
            txtExplanation.Text = "Please enter a valid second number before pressing '='."
            Return
        End If

        Dim result As Double
        Dim explanation As String = ""
        Dim aStr = FormatNumber(operand1)
        Dim bStr = FormatNumber(operand2)

        Try
            Select Case operation
                Case "+"
                    result = operand1 + operand2
                    explanation =
                    $"Operation: Addition." & vbCrLf &
                    $"Calculation: {aStr} + {bStr} = {FormatNumber(result)}." & vbCrLf &
                    $"Explanation: The sum of {aStr} and {bStr} is {FormatNumber(result)}."

                Case "-"
                    result = operand1 - operand2
                    explanation =
                    $"Operation: Subtraction." & vbCrLf &
                    $"Calculation: {aStr} - {bStr} = {FormatNumber(result)}." & vbCrLf &
                    $"Explanation: The difference when {bStr} is subtracted from {aStr} is {FormatNumber(result)}."

                Case "*"
                    result = operand1 * operand2
                    explanation =
                    $"Operation: Multiplication." & vbCrLf &
                    $"Calculation: {aStr} × {bStr} = {FormatNumber(result)}." & vbCrLf &
                    $"Explanation: The product of {aStr} and {bStr} is {FormatNumber(result)}."

                Case "/"
                    If operand2 = 0 Then
                        txtExplanation.Text = "Error: Division by zero is not allowed."
                        Return
                    End If
                    result = operand1 / operand2
                    explanation =
                    $"Operation: Division." & vbCrLf &
                    $"Calculation: {aStr} ÷ {bStr} = {FormatNumber(result)}." & vbCrLf &
                    $"Explanation: The quotient when {aStr} is divided by {bStr} is {FormatNumber(result)}."

                Case "\"
                    If operand2 = 0 Then
                        txtExplanation.Text = "Error: Integer division by zero is not allowed."
                        Return
                    End If
                    Dim quotient = operand1 \ operand2
                    Dim remainder = operand1 Mod operand2
                    result = quotient
                    explanation =
                    $"Operation: Integer Division." & vbCrLf &
                    $"Calculation: {aStr} \ {bStr} = {FormatNumber(quotient)} remainder {FormatNumber(remainder)}." & vbCrLf &
                    $"Explanation: The integer quotient is {FormatNumber(quotient)} and the remainder is {FormatNumber(remainder)}."

                Case "MOD"
                    If operand2 = 0 Then
                        txtExplanation.Text = "Error: Modulus by zero is not allowed."
                        Return
                    End If
                    result = operand1 Mod operand2
                    Dim quotientFloor = Math.Truncate(operand1 / operand2)
                    explanation =
                    $"Operation: Modulo (Remainder)." & vbCrLf &
                    $"Calculation: {aStr} MOD {bStr} = {FormatNumber(result)}." & vbCrLf &
                    $"Explanation: The remainder when {aStr} is divided by {bStr} is {FormatNumber(result)}."

                Case "^"
                    Dim safeResult As Double
                    Try
                        safeResult = Math.Pow(operand1, operand2)
                    Catch ex As Exception
                        txtExplanation.Text = $"Error: Cannot compute {aStr} raised to the power {bStr}."
                        Return
                    End Try
                    result = safeResult
                    explanation =
                    $"Operation: Exponentiation." & vbCrLf &
                    $"Calculation: {aStr} ^ {bStr} = {FormatNumber(result)}." & vbCrLf &
                    $"Explanation: {aStr} raised to the power of {bStr} is {FormatNumber(result)}."

                Case Else
                    txtExplanation.Text = $"Unsupported operator '{operation}'."
                    Return
            End Select

        Catch ex As OverflowException
            txtExplanation.Text = "Calculation error: numeric overflow."
            Return
        Catch ex As Exception
            txtExplanation.Text = $"Calculation error: {ex.Message}"
            Return
        End Try

        txtInput.Text = FormatNumber(result)
        txtExplanation.Text = explanation
        hasOperand1 = False
        operation = ""
    End Sub

    ' ----- Clear and Backspace -----
    Private Sub btnC_Click(sender As Object, e As EventArgs) Handles btnC.Click
        txtInput.Clear()
        txtExplanation.Clear()
        hasOperand1 = False
        operation = ""
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        If txtInput.Text.Length > 0 Then
            txtInput.Text = txtInput.Text.Substring(0, txtInput.Text.Length - 1)
        End If
    End Sub

    Private Sub txtExplanation_TextChanged(sender As Object, e As EventArgs) Handles txtExplanation.TextChanged

    End Sub
    ' CALCULATOR END

End Class