Public Class Frm33
    Private originalButtonSize As Size
    Private originalButtonLocation As Point
    Private isButtonExpanded As Boolean = False
    Private expandFactor As Double = 1.1 ' 10% larger

    Private Sub Frm33_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Save Button8's original size and location for hover animation
        originalButtonSize = Button8.Size
        originalButtonLocation = Button8.Location

        PictureBox1.Image = CType(rm.GetObject(lessonNames(currentIndex)), Image)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        frm31.TopLevel = False
        frm31.FormBorderStyle = FormBorderStyle.None
        frm31.Dock = DockStyle.Fill
        frm31.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(frm31)
        frm31.BringToFront()
        frm31.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If frm31.Opacity < 1 Then
                                   frm31.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Frm32.TopLevel = False
        Frm32.FormBorderStyle = FormBorderStyle.None
        Frm32.Dock = DockStyle.Fill
        Frm32.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Frm32)
        Frm32.BringToFront()
        Frm32.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Frm32.Opacity < 1 Then
                                   Frm32.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Frm34.TopLevel = False
        Frm34.FormBorderStyle = FormBorderStyle.None
        Frm34.Dock = DockStyle.Fill
        Frm34.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Frm34)
        Frm34.BringToFront()
        Frm34.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Frm34.Opacity < 1 Then
                                   Frm34.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Frm35.TopLevel = False
        Frm35.FormBorderStyle = FormBorderStyle.None
        Frm35.Dock = DockStyle.Fill
        Frm35.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Frm35)
        Frm35.BringToFront()
        Frm35.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Frm35.Opacity < 1 Then
                                   Frm35.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Frm36.TopLevel = False
        Frm36.FormBorderStyle = FormBorderStyle.None
        Frm36.Dock = DockStyle.Fill
        Frm36.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Frm36)
        Frm36.BringToFront()
        Frm36.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Frm36.Opacity < 1 Then
                                   Frm36.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Frm37.TopLevel = False
        Frm37.FormBorderStyle = FormBorderStyle.None
        Frm37.Dock = DockStyle.Fill
        Frm37.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Frm37)
        Frm37.BringToFront()
        Frm37.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Frm37.Opacity < 1 Then
                                   Frm37.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        ' Close all forms except Form1, Midterms, and Week5
        For Each f As Form In Application.OpenForms.OfType(Of Form).ToList()
            If f IsNot Form1 AndAlso f IsNot Midterms AndAlso f IsNot Week3 Then
                f.Close()
            End If
        Next

        ' Make sure Midterms is still shown (but not on top)
        Midterms.Show()

        ' Show Week3 and bring it to the front
        Week3.Show()
        Week3.BringToFront()
    End Sub
    Private Sub Button8_MouseEnter(sender As Object, e As EventArgs) Handles Button8.MouseEnter
        If isButtonExpanded Then Return

        Dim newW As Integer = CInt(originalButtonSize.Width * expandFactor)
        Dim newH As Integer = CInt(originalButtonSize.Height * expandFactor)

        Dim offsetX As Integer = (newW - originalButtonSize.Width) \ 2
        Dim offsetY As Integer = (newH - originalButtonSize.Height) \ 2

        Button8.Size = New Size(newW, newH)
        Button8.Location = New Point(originalButtonLocation.X - offsetX, originalButtonLocation.Y - offsetY)

        isButtonExpanded = True

    End Sub

    Private Sub Button8_MouseLeave(sender As Object, e As EventArgs) Handles Button8.MouseLeave
        If Not isButtonExpanded Then Return

        Button8.Size = originalButtonSize
        Button8.Location = originalButtonLocation

        isButtonExpanded = False
    End Sub

    Dim rm As Resources.ResourceManager = My.Resources.ResourceManager
    Dim lessonNames As String() = {
        "LESSONW3.3.1",
        "LESSONW3.3.2",
        "LESSONW3.3.3",
        "LESSONW3.3.4",
        "LESSONW3.3.5"
    }

    Dim currentIndex As Integer = 0

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
            If currentIndex < lessonNames.Length - 1 Then
                currentIndex += 1
                PictureBox1.Image = CType(rm.GetObject(lessonNames(currentIndex)), Image)
            End If
        End Sub

        Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
            If currentIndex > 0 Then
                currentIndex -= 1
                PictureBox1.Image = CType(rm.GetObject(lessonNames(currentIndex)), Image)
            End If
        End Sub


End Class