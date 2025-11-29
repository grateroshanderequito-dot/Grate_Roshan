Public Class Week10
    ' === For Button1 (Back Button) ===
    Private originalButton1Size As Size
    Private originalButton1Location As Point
    Private isButton1Expanded As Boolean = False
    Private expandFactorButton1 As Double = 1.1 ' 10% larger

    Private Sub Week10_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Save original size/location for Button1
        originalButton1Size = Button1.Size
        originalButton1Location = Button1.Location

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
    ' === VARIABLES ===
    Private images() As Image
    Private currentIndex As Integer = 0

    Private Sub frmPhotoViewer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' === Load images from Resources ===
        images = {
            My.Resources.W10t1,
            My.Resources.W10t2,
            My.Resources.W10t3,
            My.Resources.W10t4,
            My.Resources.W10t5,
            My.Resources.W10t6
        }

        ShowImage()
    End Sub


    ' === Function to Display Image ===
    Private Sub ShowImage()
        If images IsNot Nothing AndAlso images.Length > 0 Then
            picViewer.Image = images(currentIndex)
        End If
    End Sub


    ' === NEXT BUTTON ===
    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        If images Is Nothing OrElse images.Length = 0 Then Exit Sub

        currentIndex += 1
        If currentIndex >= images.Length Then
            currentIndex = 0 ' Loop back to first image
        End If

        ShowImage()
    End Sub


    ' === PREVIOUS BUTTON ===
    Private Sub btnPrev_Click(sender As Object, e As EventArgs) Handles btnPrev.Click
        If images Is Nothing OrElse images.Length = 0 Then Exit Sub

        currentIndex -= 1
        If currentIndex < 0 Then
            currentIndex = images.Length - 1 ' Loop back to last image
        End If

        ShowImage()
    End Sub

End Class