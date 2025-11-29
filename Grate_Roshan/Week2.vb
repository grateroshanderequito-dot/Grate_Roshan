Public Class Week2
    Private originalButtonSize As Size
    Private originalButtonLocation As Point
    Private isButtonExpanded As Boolean = False
    Private expandFactor As Double = 1.1 ' 10% larger
    Private Sub Week2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Save Button6's original size and location for hover animation
        originalButtonSize = Button6.Size
        originalButtonLocation = Button6.Location
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form21.TopLevel = False
        Form21.FormBorderStyle = FormBorderStyle.None
        Form21.Dock = DockStyle.Fill
        Form21.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form21)
        Form21.BringToFront()
        Form21.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form21.Opacity < 1 Then
                                   Form21.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Form22.TopLevel = False
        Form22.FormBorderStyle = FormBorderStyle.None
        Form22.Dock = DockStyle.Fill
        Form22.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form22)
        Form22.BringToFront()
        Form22.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form22.Opacity < 1 Then
                                   Form22.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Form23.TopLevel = False
        Form23.FormBorderStyle = FormBorderStyle.None
        Form23.Dock = DockStyle.Fill
        Form23.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form23)
        Form23.BringToFront()
        Form23.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form23.Opacity < 1 Then
                                   Form23.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Form24.TopLevel = False
        Form24.FormBorderStyle = FormBorderStyle.None
        Form24.Dock = DockStyle.Fill
        Form24.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form24)
        Form24.BringToFront()
        Form24.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form24.Opacity < 1 Then
                                   Form24.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Form25.TopLevel = False
        Form25.FormBorderStyle = FormBorderStyle.None
        Form25.Dock = DockStyle.Fill
        Form25.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form25)
        Form25.BringToFront()
        Form25.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form25.Opacity < 1 Then
                                   Form25.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        ' Close all open forms except Midterms and Form1
        For Each f As Form In Application.OpenForms.OfType(Of Form).ToList()
            If f IsNot Midterms AndAlso f IsNot Form1 Then
                f.Close()
            End If
        Next

        ' Show Midterms and bring it to front
        Midterms.Show()
        Midterms.BringToFront()
    End Sub
    Private Sub Button6_MouseEnter(sender As Object, e As EventArgs) Handles Button6.MouseEnter
        If isButtonExpanded Then Return

        Dim newW As Integer = CInt(originalButtonSize.Width * expandFactor)
        Dim newH As Integer = CInt(originalButtonSize.Height * expandFactor)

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