Public Class Week11_12
    ' === For Button1 (Back Button) ===
    Private originalButton1Size As Size
    Private originalButton1Location As Point
    Private isButton1Expanded As Boolean = False
    Private expandFactorButton1 As Double = 1.1 ' 10% larger

    ' === Button1 Hover (whole button grows) ===
    Private Sub Week11_12_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Save original size/location for Button1
        originalButton1Size = Button1.Size
        originalButton1Location = Button1.Location

        Me.IsMdiContainer = True
        Me.Text = "Week 11–12: .NET Framework and MDI"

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



    '  LESSON
    Private Sub mnuLesson_Click(sender As Object, e As EventArgs) Handles mnuLesson.Click
        OpenChild(New frmLesson)
    End Sub

    '  BASIC STRING FUNCTIONS
    Private Sub mnuBasic_Click(sender As Object, e As EventArgs) Handles mnuBasic.Click
        OpenChild(New frmBasicStringFunctions)
    End Sub

    '  FORMATTING FUNCTIONS
    Private Sub mnuFormat_Click(sender As Object, e As EventArgs) Handles mnuFormat.Click
        OpenChild(New frmFormattingFunctions)
    End Sub

    ' MANIPULATION FUNCTIONS
    Private Sub mnuManipulate_Click(sender As Object, e As EventArgs) Handles mnuManipulate.Click
        OpenChild(New frmManipulationFunctions)
    End Sub

    ' Helper function to open a form inside MDI
    Private Sub OpenChild(child As Form)
        child.MdiParent = Me
        child.StartPosition = FormStartPosition.CenterScreen
        child.Show()
    End Sub

End Class