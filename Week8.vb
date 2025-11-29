Public Class Week8
    Private originalButtonSize As Size
    Private originalButtonLocation As Point
    Private isButtonExpanded As Boolean = False
    Private expandFactor As Double = 1.1 ' 10% larger
    Private Sub Week8_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        originalButtonSize = Button6.Size
        originalButtonLocation = Button6.Location
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form81.TopLevel = False
        Form81.FormBorderStyle = FormBorderStyle.None
        Form81.Dock = DockStyle.Fill
        Form81.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form81)
        Form81.BringToFront()
        Form81.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form81.Opacity < 1 Then
                                   Form81.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Form82.TopLevel = False
        Form82.FormBorderStyle = FormBorderStyle.None
        Form82.Dock = DockStyle.Fill
        Form82.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form82)
        Form82.BringToFront()
        Form82.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form82.Opacity < 1 Then
                                   Form82.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Form83.TopLevel = False
        Form83.FormBorderStyle = FormBorderStyle.None
        Form83.Dock = DockStyle.Fill
        Form83.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form83)
        Form83.BringToFront()
        Form83.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form83.Opacity < 1 Then
                                   Form83.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Form84.TopLevel = False
        Form84.FormBorderStyle = FormBorderStyle.None
        Form84.Dock = DockStyle.Fill
        Form84.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form84)
        Form84.BringToFront()
        Form84.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form84.Opacity < 1 Then
                                   Form84.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Form85.TopLevel = False
        Form85.FormBorderStyle = FormBorderStyle.None
        Form85.Dock = DockStyle.Fill
        Form85.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form85)
        Form85.BringToFront()
        Form85.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form85.Opacity < 1 Then
                                   Form85.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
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

    Private Sub Button6_MouseEnter(sender As Object, e As EventArgs) Handles Button6.MouseEnter
        If isButtonExpanded Then Return

        Dim newW As Integer = CInt(originalButtonSize.Width * expandFactor)
        Dim newH As Integer = CInt(originalButtonSize.Height * expandFactor)

        ' Keep center fixed
        Dim offsetX As Integer = (newW - originalButtonSize.Width) \ 2
        Dim offsetY As Integer = (newH - originalButtonSize.Height) \ 2

        Button6.Size = New Size(newW, newH)
        Button6.Location = New Point(originalButtonLocation.X - offsetX, originalButtonLocation.Y - offsetY)

        isButtonExpanded = True

    End Sub

    Private Sub Button6_MouseLeave(sender As Object, e As EventArgs) Handles Button6.MouseLeave
        If Not isButtonExpanded Then Return

        Button6.Size = originalButtonSize
        Button6.Location = originalButtonLocation

        isButtonExpanded = False

    End Sub
End Class