Public Class Form85
    Private originalButtonSize As Size
    Private originalButtonLocation As Point
    Private isButtonExpanded As Boolean = False
    Private expandFactor As Double = 1.1 ' 10% larger
    Private Sub Form85_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        ' Close all forms except Form1, Midterms, and Week8
        For Each f As Form In Application.OpenForms.OfType(Of Form).ToList()
            If f IsNot Form1 AndAlso f IsNot Midterms AndAlso f IsNot Week8 Then
                f.Close()
            End If
        Next

        ' Make sure Midterms is still shown (but not on top)
        Midterms.Show()

        ' Show Week8 and bring it to the front
        Week8.Show()
        Week8.BringToFront()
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

    Private Sub btnPageSetup_Click(sender As Object, e As EventArgs) Handles btnPageSetup.Click
        PageSetupDialog1.AllowMargins = True
        PageSetupDialog1.AllowOrientation = True
        PageSetupDialog1.AllowPaper = True
        PageSetupDialog1.Document = PrintDocument1

        If PageSetupDialog1.ShowDialog() = DialogResult.OK Then
            lblPageStatus.Text = "✅ Page setup saved!"
        End If
    End Sub

End Class