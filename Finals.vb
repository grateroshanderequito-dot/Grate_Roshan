Public Class Finals
    ' === For Button1 (Back Button) ===
    Private originalButton1Size As Size
    Private originalButton1Location As Point
    Private isButton1Expanded As Boolean = False
    Private expandFactorButton1 As Double = 1.1 ' 10% larger

    ' === For Buttons 2–4 (Text + slight button resize) ===
    Private originalFonts As New Dictionary(Of Button, Font)
    Private originalButtonSizes As New Dictionary(Of Button, Size)
    Private originalButtonLocations As New Dictionary(Of Button, Point)
    Private expandFactorText As Double = 1.2 ' 20% larger text
    Private expandFactorButton As Double = 1.1 ' Slight button growth

    Private Sub Finals_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Save original size/location for Button1
        originalButton1Size = Button1.Size
        originalButton1Location = Button1.Location

        ' Save for Buttons 2–5
        For Each btn As Button In {Button2, Button3, Button4, Button5, Button6}
            originalFonts(btn) = btn.Font
            originalButtonSizes(btn) = btn.Size
            originalButtonLocations(btn) = btn.Location
        Next
    End Sub

    ' === Button1 Click (Back) ===
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Me.Opacity > 0 Then
                                   Me.Opacity -= 0.5
                               Else
                                   t.Stop()
                                   Me.Hide()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' === Button1 Hover (whole button grows) ===
    Private Sub Button1_MouseEnter(sender As Object, e As EventArgs) Handles Button1.MouseEnter
        If isButton1Expanded Then Return

        Dim newW As Integer = CInt(originalButton1Size.Width * expandFactorButton1)
        Dim newH As Integer = CInt(originalButton1Size.Height * expandFactorButton1)

        Dim offsetX As Integer = (newW - originalButton1Size.Width) \ 2
        Dim offsetY As Integer = (newH - originalButton1Size.Height) \ 2

        Button1.Size = New Size(newW, newH)
        Button1.Location = New Point(originalButton1Location.X - offsetX, originalButton1Location.Y - offsetY)

        isButton1Expanded = True
    End Sub

    Private Sub Button1_MouseLeave(sender As Object, e As EventArgs) Handles Button1.MouseLeave
        If Not isButton1Expanded Then Return

        Button1.Size = originalButton1Size
        Button1.Location = originalButton1Location

        isButton1Expanded = False
    End Sub

    ' === Buttons 2–5 Hover (text + button slightly grow) ===
    Private Sub Button_MouseEnter(sender As Object, e As EventArgs) _
       Handles Button2.MouseEnter, Button3.MouseEnter, Button4.MouseEnter, Button5.MouseEnter, Button6.MouseEnter

        Dim btn As Button = DirectCast(sender, Button)
        Dim originalFont As Font = originalFonts(btn)
        Dim originalSize As Size = originalButtonSizes(btn)
        Dim originalLoc As Point = originalButtonLocations(btn)

        ' Enlarge font
        Dim newFontSize As Single = CSng(originalFont.Size * expandFactorText)
        btn.Font = New Font(originalFont.FontFamily, newFontSize, originalFont.Style)

        ' Slightly enlarge button to fit text
        Dim newW As Integer = CInt(originalSize.Width * expandFactorButton)
        Dim newH As Integer = CInt(originalSize.Height * expandFactorButton)
        Dim offsetX As Integer = (newW - originalSize.Width) \ 2
        Dim offsetY As Integer = (newH - originalSize.Height) \ 2

        btn.Size = New Size(newW, newH)
        btn.Location = New Point(originalLoc.X - offsetX, originalLoc.Y - offsetY)
    End Sub

    Private Sub Button_MouseLeave(sender As Object, e As EventArgs) _
       Handles Button2.MouseLeave, Button3.MouseLeave, Button4.MouseLeave, Button5.MouseLeave, Button6.MouseLeave

        Dim btn As Button = DirectCast(sender, Button)
        btn.Font = originalFonts(btn)
        btn.Size = originalButtonSizes(btn)
        btn.Location = originalButtonLocations(btn)
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Week10.TopLevel = False
        Week10.FormBorderStyle = FormBorderStyle.None
        Week10.Dock = DockStyle.Fill
        Week10.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Week10)
        Week10.BringToFront()
        Week10.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Week10.Opacity < 1 Then
                                   Week10.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        Dim frm As New Week11_12()
        frm.Show()  ' Top-level window (not inside Finals)
        Me.Hide()   ' Optional - hide Finals


        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Week11_12.Opacity < 1 Then
                                   Week11_12.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        ProjectLogin.Show()

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Week13.TopLevel = False
        Week13.FormBorderStyle = FormBorderStyle.None
        Week13.Dock = DockStyle.Fill
        Week13.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Week13)
        Week13.BringToFront()
        Week13.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Week13.Opacity < 1 Then
                                   Week13.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub
End Class
