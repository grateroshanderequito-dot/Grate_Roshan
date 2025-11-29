Public Class Form67
    Private originalButtonSize As Size
    Private originalButtonLocation As Point
    Private isButtonExpanded As Boolean = False
    Private expandFactor As Double = 1.1 ' 10% larger
    Private Sub Form67_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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

    Private Sub Output_btn_Click(sender As Object, e As EventArgs) Handles Output_btn.Click
        Panel3.Visible = False
        Panel5.Visible = True
        Panel5.BringToFront()
    End Sub

    Private Sub Output_bck_Click(sender As Object, e As EventArgs) Handles Output_bck.Click
        Panel5.Visible = False
        Panel3.Visible = True
        Panel3.BringToFront()
    End Sub

    Private Sub BtnEvaluate_Click(sender As Object, e As EventArgs) Handles btnEvaluate.Click
        Dim expr As String = cboExpression.SelectedItem?.ToString()
        If String.IsNullOrEmpty(expr) Then
            MessageBox.Show("Please select an expression.")
            Return
        End If

        Dim res1 As Boolean = False
        Dim res2 As Boolean = False
        Dim expr1 As String = ""
        Dim expr2 As String = ""

        Select Case expr
            Case "True Or False And False"
                res1 = True Or False And False
                res2 = (True Or False) And False
                expr1 = "True Or False And False"
                expr2 = "(True Or False) And False"

            Case "Not True Or False"
                res1 = Not True Or False
                res2 = Not (True Or False)
                expr1 = "Not True Or False"
                expr2 = "Not (True Or False)"

            Case "True AndAlso False Or True"
                res1 = True AndAlso False Or True
                res2 = (True AndAlso False) Or True
                expr1 = "True AndAlso False Or True"
                expr2 = "(True AndAlso False) Or True"
        End Select

        ' --- Update Labels in the new style ---
        lblDefaultResult.Text = expr1 & ": " & res1.ToString()
        lblParenResult.Text = expr2 & ": " & res2.ToString()

        ' --- Toggle Default Lights ---
        picGreenDefault.Visible = res1
        picRedDefault.Visible = Not res1

        ' --- Toggle Parentheses Lights ---
        picGreenParen.Visible = res2
        picRedParen.Visible = Not res2
    End Sub
    Private Sub BtnShortCircuit_Click(sender As Object, e As EventArgs) Handles btnShortCircuit.Click
        Dim expr As String = cboExpression.SelectedItem?.ToString()
        If String.IsNullOrEmpty(expr) Then
            MessageBox.Show("Please select an expression first.")
            Return
        End If

        Dim denominator As Integer = 0
        Dim message As String = ""

        Select Case expr
            Case "True Or False And False"
                ' Not a short-circuit example, just show difference
                message &= "This expression does not use AndAlso/OrElse." & vbCrLf
                message &= "Default: " & (True Or False And False).ToString() & vbCrLf
                message &= "With parentheses: " & ((True Or False) And False).ToString()

            Case "Not True Or False"
                message &= "This expression does not use short-circuiting directly." & vbCrLf
                message &= "Default: " & (Not True Or False).ToString() & vbCrLf
                message &= "With parentheses: " & (Not (True Or False)).ToString()

            Case "True AndAlso False Or True"
                ' Demo of short-circuit AND
                Dim res1 As Boolean = True AndAlso False Or True
                Dim res2 As Boolean = (True AndAlso False) Or True

                message &= "Using AndAlso:" & vbCrLf
                message &= "Default: " & res1.ToString() & vbCrLf
                message &= "With (): " & res2.ToString()

            Case Else
                ' Special divide-by-zero test to really show short-circuiting
                Try
                    ' Normal AND → crash
                    Dim test1 As Boolean = (denominator <> 0 And (10 / denominator > 1))
                    message &= "Using AND: " & test1.ToString() & vbCrLf
                Catch ex As Exception
                    message &= "Using AND caused an error (DivideByZero)." & vbCrLf
                End Try

                Try
                    ' Short-circuit AND → safe
                    Dim test2 As Boolean = (denominator <> 0 AndAlso (10 / denominator > 1))
                    message &= "Using AndAlso: " & test2.ToString()
                Catch ex As Exception
                    message &= "AndAlso failed (unexpected)."
                End Try
        End Select

        lblShortCircuit.Text = message
    End Sub



End Class