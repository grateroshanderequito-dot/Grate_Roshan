Public Class Form23
    Private originalButtonSize As Size
    Private originalButtonLocation As Point
    Private isButtonExpanded As Boolean = False
    Private expandFactor As Double = 1.1 ' 10% larger
    Private Sub Form23_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
    Public Class Animal
        Public Overridable Function Speak() As String
            Return "Some generic animal sound"
        End Function
    End Class
    Public Class Duck
        Inherits Animal
        Public Overrides Function Speak() As String
            Return "Duck quacks"
        End Function
    End Class

    Public Class Dog
        Inherits Animal
        Public Overrides Function Speak() As String
            Return "Dog barks"
        End Function
    End Class

    Public Class Cow
        Inherits Animal
        Public Overrides Function Speak() As String
            Return "Cow moos"
        End Function
    End Class

    Private Sub PictureBoxDuck_Click(sender As Object, e As EventArgs) Handles PictureBoxDuck.Click
        Dim duck As New Duck()
        LabelOutput.Text = duck.Speak()
    End Sub

    Private Sub PictureBoxDog_Click(sender As Object, e As EventArgs) Handles PictureBoxDog.Click
        Dim dog As New Dog()
        LabelOutput.Text = dog.Speak()
    End Sub

    Private Sub PictureBoxCow_Click(sender As Object, e As EventArgs) Handles PictureBoxCow.Click
        Dim cow As New Cow()
        LabelOutput.Text = cow.Speak()
    End Sub
End Class