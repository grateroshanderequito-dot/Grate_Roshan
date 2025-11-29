Public Class Form71
    Private originalButtonSize As Size
    Private originalButtonLocation As Point
    Private isButtonExpanded As Boolean = False
    Private expandFactor As Double = 1.1 ' 10% larger

    Private Sub Form71_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        originalButtonSize = Button1.Size
        originalButtonLocation = Button1.Location
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Close all forms except Form1, Midterms, and Week7
        For Each f As Form In Application.OpenForms.OfType(Of Form).ToList()
            If f IsNot Form1 AndAlso f IsNot Midterms AndAlso f IsNot Week7 Then
                f.Close()
            End If
        Next

        ' Make sure Midterms is still shown (but not on top)
        Midterms.Show()

        ' Show Week7 and bring it to the front
        Week7.Show()
        Week7.BringToFront()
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

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Panel3.Visible = False
        Panel4.Visible = True
        Panel4.BringToFront()
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Panel4.Visible = False
        Panel3.Visible = True
        Panel3.BringToFront()
    End Sub
End Class