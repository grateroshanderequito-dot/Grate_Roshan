Public Class Midterms
    Private originalButtonSize As Size
    Private originalButtonLocation As Point
    Private isButtonExpanded As Boolean = False
    Private expandFactor As Double = 1.1 ' 10% larger

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        originalButtonSize = Button10.Size
        originalButtonLocation = Button10.Location
    End Sub
    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Me.Opacity > 0 Then
                                   Me.Opacity -= 0.5   ' speed up
                               Else
                                   t.Stop()
                                   Me.Hide()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button10_MouseEnter(sender As Object, e As EventArgs) Handles Button10.MouseEnter
        If isButtonExpanded Then Return

        Dim newW As Integer = CInt(originalButtonSize.Width * expandFactor)
        Dim newH As Integer = CInt(originalButtonSize.Height * expandFactor)

        ' Keep center fixed
        Dim offsetX As Integer = (newW - originalButtonSize.Width) \ 2
        Dim offsetY As Integer = (newH - originalButtonSize.Height) \ 2

        Button10.Size = New Size(newW, newH)
        Button10.Location = New Point(originalButtonLocation.X - offsetX, originalButtonLocation.Y - offsetY)

        isButtonExpanded = True

    End Sub

    Private Sub Button10_MouseLeave(sender As Object, e As EventArgs) Handles Button10.MouseLeave
        If Not isButtonExpanded Then Return

        Button10.Size = originalButtonSize
        Button10.Location = originalButtonLocation

        isButtonExpanded = False

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Week1.TopLevel = False
        Week1.FormBorderStyle = FormBorderStyle.None
        Week1.Dock = DockStyle.Fill
        Week1.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Week1)
        Week1.BringToFront()
        Week1.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Week1.Opacity < 1 Then
                                   Week1.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Week5.TopLevel = False
        Week5.FormBorderStyle = FormBorderStyle.None
        Week5.Dock = DockStyle.Fill
        Week5.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Week5)
        Week5.BringToFront()
        Week5.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Week5.Opacity < 1 Then
                                   Week5.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Week3.TopLevel = False
        Week3.FormBorderStyle = FormBorderStyle.None
        Week5.Dock = DockStyle.Fill
        Week3.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Week3)
        Week3.BringToFront()
        Week3.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Week3.Opacity < 1 Then
                                   Week3.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Week4.TopLevel = False
        Week4.FormBorderStyle = FormBorderStyle.None
        Week4.Dock = DockStyle.Fill
        Week4.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Week4)
        Week4.BringToFront()
        Week4.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Week4.Opacity < 1 Then
                                   Week4.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Week2.TopLevel = False
        Week2.FormBorderStyle = FormBorderStyle.None
        Week2.Dock = DockStyle.Fill
        Week2.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Week2)
        Week2.BringToFront()
        Week2.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Week2.Opacity < 1 Then
                                   Week2.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Week6.TopLevel = False
        Week6.FormBorderStyle = FormBorderStyle.None
        Week6.Dock = DockStyle.Fill
        Week6.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Week6)
        Week6.BringToFront()
        Week6.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Week6.Opacity < 1 Then
                                   Week6.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Week7.TopLevel = False
        Week7.FormBorderStyle = FormBorderStyle.None
        Week7.Dock = DockStyle.Fill
        Week7.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Week7)
        Week7.BringToFront()
        Week7.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Week7.Opacity < 1 Then
                                   Week7.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Week8.TopLevel = False
        Week8.FormBorderStyle = FormBorderStyle.None
        Week8.Dock = DockStyle.Fill
        Week8.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Week8)
        Week8.BringToFront()
        Week8.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Week8.Opacity < 1 Then
                                   Week8.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        W7Output.TopLevel = False
        W7Output.FormBorderStyle = FormBorderStyle.None
        W7Output.Dock = DockStyle.Fill
        W7Output.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(W7Output)
        W7Output.BringToFront()
        W7Output.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If W7Output.Opacity < 1 Then
                                   W7Output.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub
End Class