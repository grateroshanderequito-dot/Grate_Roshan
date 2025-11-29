Imports Grate_Roshan.Form23

Public Class Form24
    Private originalButtonSize As Size
    Private originalButtonLocation As Point
    Private isButtonExpanded As Boolean = False
    Private expandFactor As Double = 1.1 ' 10% larger
    Private Sub Form24_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
        ' Close all forms except Form1, Midterms, and Week2
        For Each f As Form In Application.OpenForms.OfType(Of Form).ToList()
            If f IsNot Form1 AndAlso f IsNot Midterms AndAlso f IsNot Week2 Then
                f.Close()
            End If
        Next

        ' Make sure Midterms is still shown (but not on top)
        Midterms.Show()

        ' Show Week2 and bring it to the front
        Week2.Show()
        Week2.BringToFront()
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
    Dim flashCount As Integer = 0

    Private Sub ButtonSpeak_Click(sender As Object, e As EventArgs) Handles ButtonSpeak.Click
        Dim animal As Animal

        Select Case ComboBoxAnimals.SelectedItem.ToString()
            Case "Dog"
                animal = New Dog()
                PictureBoxAnimal.Image = My.Resources.doggy   ' Add dog.gif to resources
            Case "Cow"
                animal = New Cow()
                PictureBoxAnimal.Image = My.Resources.cow   ' Add cow.gif
            Case "Duck"
                animal = New Duck()
                PictureBoxAnimal.Image = My.Resources.dancing_duck_karlo  ' Add duck.gif
            Case Else
                LabelOutput.Text = "Please select an animal."
                Exit Sub
        End Select

        ' Show text
        LabelOutput.Text = animal.Speak()

        ' Start flashing animation
        flashCount = 0
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        ' Toggle label visibility
        LabelOutput.Visible = Not LabelOutput.Visible
        flashCount += 1

        ' Stop after 6 flashes (3 seconds at 500ms each)
        If flashCount >= 6 Then
            Timer1.Stop()
            LabelOutput.Visible = True
        End If
    End Sub
End Class