Public Class Frm41
    Private originalButtonSize As Size
    Private originalButtonLocation As Point
    Private isButtonExpanded As Boolean = False
    Private expandFactor As Double = 1.1 ' 10% larger

    Private Sub Frm41_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Save Button10's original size and location for hover animation
        originalButtonSize = Button10.Size
        originalButtonLocation = Button10.Location
    End Sub

    ' 🔹 Button2 → Frm42
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Frm42.TopLevel = False
        Frm42.FormBorderStyle = FormBorderStyle.None
        Frm42.Dock = DockStyle.Fill
        Frm42.Opacity = 0
        Me.Parent.Controls.Add(Frm42)
        Frm42.BringToFront()
        Frm42.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Frm42.Opacity < 1 Then
                                   Frm42.Opacity += 0.05
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' 🔹 Button3 → Frm43
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Frm43.TopLevel = False
        Frm43.FormBorderStyle = FormBorderStyle.None
        Frm43.Dock = DockStyle.Fill
        Frm43.Opacity = 0
        Me.Parent.Controls.Add(Frm43)
        Frm43.BringToFront()
        Frm43.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Frm43.Opacity < 1 Then
                                   Frm43.Opacity += 0.05
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' 🔹 Button4 → Frm44
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Frm44.TopLevel = False
        Frm44.FormBorderStyle = FormBorderStyle.None
        Frm44.Dock = DockStyle.Fill
        Frm44.Opacity = 0
        Me.Parent.Controls.Add(Frm44)
        Frm44.BringToFront()
        Frm44.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Frm44.Opacity < 1 Then
                                   Frm44.Opacity += 0.05
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' 🔹 Button5 → Frm45
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Frm45.TopLevel = False
        Frm45.FormBorderStyle = FormBorderStyle.None
        Frm45.Dock = DockStyle.Fill
        Frm45.Opacity = 0
        Me.Parent.Controls.Add(Frm45)
        Frm45.BringToFront()
        Frm45.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Frm45.Opacity < 1 Then
                                   Frm45.Opacity += 0.05
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' 🔹 Button6 → Frm46
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Frm46.TopLevel = False
        Frm46.FormBorderStyle = FormBorderStyle.None
        Frm46.Dock = DockStyle.Fill
        Frm46.Opacity = 0
        Me.Parent.Controls.Add(Frm46)
        Frm46.BringToFront()
        Frm46.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Frm46.Opacity < 1 Then
                                   Frm46.Opacity += 0.05
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' 🔹 Button7 → Frm47
    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Frm47.TopLevel = False
        Frm47.FormBorderStyle = FormBorderStyle.None
        Frm47.Dock = DockStyle.Fill
        Frm47.Opacity = 0
        Me.Parent.Controls.Add(Frm47)
        Frm47.BringToFront()
        Frm47.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Frm47.Opacity < 1 Then
                                   Frm47.Opacity += 0.05
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' 🔹 Button8 → Frm48
    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Frm48.TopLevel = False
        Frm48.FormBorderStyle = FormBorderStyle.None
        Frm48.Dock = DockStyle.Fill
        Frm48.Opacity = 0
        Me.Parent.Controls.Add(Frm48)
        Frm48.BringToFront()
        Frm48.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Frm48.Opacity < 1 Then
                                   Frm48.Opacity += 0.05
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' 🔹 Button9 → Frm49
    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Frm49.TopLevel = False
        Frm49.FormBorderStyle = FormBorderStyle.None
        Frm49.Dock = DockStyle.Fill
        Frm49.Opacity = 0
        Me.Parent.Controls.Add(Frm49)
        Frm49.BringToFront()
        Frm49.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Frm49.Opacity < 1 Then
                                   Frm49.Opacity += 0.05
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        ' Close all forms except Form1, Midterms, and Week4
        For Each f As Form In Application.OpenForms.OfType(Of Form).ToList()
            If f IsNot Form1 AndAlso f IsNot Midterms AndAlso f IsNot Week4 Then
                f.Close()
            End If
        Next

        ' Make sure Midterms is still shown (but not on top)
        Midterms.Show()

        ' Show Week3 and bring it to the front
        Week4.Show()
        Week4.BringToFront()
    End Sub
    Private Sub Button10_MouseEnter(sender As Object, e As EventArgs) Handles Button10.MouseEnter
        If isButtonExpanded Then Return

        Dim newW As Integer = CInt(originalButtonSize.Width * expandFactor)
        Dim newH As Integer = CInt(originalButtonSize.Height * expandFactor)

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

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        ' When you click Button1, change its properties at runtime
        Button11.Text = "Submitted!"
        Button11.BackColor = Color.LightGreen
        Button11.Font = New Font("Segoe UI", 14, FontStyle.Bold)
    End Sub

End Class
