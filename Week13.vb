Public Class Week13
    Private originalButtonSize As Size
    Private originalButtonLocation As Point
    Private isButtonExpanded As Boolean = False
    Private expandFactor As Double = 1.1 ' 10% larger
    ' Tracks which panel is currently active
    Dim currentPanelIndex As Integer = 0

    ' List of all panels (we will fill this during Form Load)
    Dim panels As List(Of Panel)


    Private Sub Week13_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        originalButtonSize = Button1.Size
        originalButtonLocation = Button1.Location

        ' Add all your panels here in display order
        panels = New List(Of Panel) From {
            Panel1,
            Panel2,
            Panel3
        }

        ' Show only the first panel at start
        ShowPanel(0)
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Me.Opacity > 0 Then
                                   Me.Opacity -= 0.5   ' speed up
                               Else
                                   t.Stop()
                                   Me.Hide()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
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
    Private Sub ShowPanel(index As Integer)
        ' Hide all panels
        For Each p As Panel In panels
            p.Visible = False
        Next

        ' Show the requested panel
        panels(index).Visible = True

        ' Update buttons
        btnPrev.Enabled = (index > 0)
        btnNext.Enabled = (index < panels.Count - 1)

        ' Update index
        currentPanelIndex = index
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        If currentPanelIndex < panels.Count - 1 Then
            ShowPanel(currentPanelIndex + 1)
        End If
    End Sub

    Private Sub btnPrev_Click(sender As Object, e As EventArgs) Handles btnPrev.Click
        If currentPanelIndex > 0 Then
            ShowPanel(currentPanelIndex - 1)
        End If
    End Sub


End Class