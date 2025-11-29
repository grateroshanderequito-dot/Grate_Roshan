Public Class Week7
    Private originalButtonSize As Size
    Private originalButtonLocation As Point
    Private isButtonExpanded As Boolean = False
    Private expandFactor As Double = 1.1 ' 10% larger

    Private Sub Week7_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        originalButtonSize = Button1.Size
        originalButtonLocation = Button1.Location
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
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

    Private Sub Button1_MouseEnter(sender As Object, e As EventArgs) Handles Button1.MouseEnter
        If isButtonExpanded Then Return

        Dim newW As Integer = CInt(originalButtonSize.Width * expandFactor)
        Dim newH As Integer = CInt(originalButtonSize.Height * expandFactor)

        ' Keep center fixed
        Dim offsetX As Integer = (newW - originalButtonSize.Width) \ 2
        Dim offsetY As Integer = (newH - originalButtonSize.Height) \ 2

        Button1.Size = New Size(newW, newH)
        Button1.Location = New Point(originalButtonLocation.X - offsetX, originalButtonLocation.Y - offsetY)

        isButtonExpanded = True

    End Sub

    Private Sub Button1_MouseLeave(sender As Object, e As EventArgs) Handles Button1.MouseLeave
        If Not isButtonExpanded Then Return

        Button1.Size = originalButtonSize
        Button1.Location = originalButtonLocation

        isButtonExpanded = False

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Form71.TopLevel = False
        Form71.FormBorderStyle = FormBorderStyle.None
        Form71.Dock = DockStyle.Fill
        Form71.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form71)
        Form71.BringToFront()
        Form71.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form71.Opacity < 1 Then
                                   Form71.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Form72.TopLevel = False
        Form72.FormBorderStyle = FormBorderStyle.None
        Form72.Dock = DockStyle.Fill
        Form72.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form72)
        Form72.BringToFront()
        Form72.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form72.Opacity < 1 Then
                                   Form72.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Form73.TopLevel = False
        Form73.FormBorderStyle = FormBorderStyle.None
        Form73.Dock = DockStyle.Fill
        Form73.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form73)
        Form73.BringToFront()
        Form73.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form73.Opacity < 1 Then
                                   Form73.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Form74.TopLevel = False
        Form74.FormBorderStyle = FormBorderStyle.None
        Form74.Dock = DockStyle.Fill
        Form74.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form74)
        Form74.BringToFront()
        Form74.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form74.Opacity < 1 Then
                                   Form74.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Form75.TopLevel = False
        Form75.FormBorderStyle = FormBorderStyle.None
        Form75.Dock = DockStyle.Fill
        Form75.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form75)
        Form75.BringToFront()
        Form75.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form75.Opacity < 1 Then
                                   Form75.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub
End Class