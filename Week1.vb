Public Class Week1
    Private originalButtonSize As Size
    Private originalButtonLocation As Point
    Private isButtonExpanded As Boolean = False
    Private expandFactor As Double = 1.1 ' 10% larger

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        originalButtonSize = Button1.Size
        originalButtonLocation = Button1.Location
    End Sub
    Private Sub Button1_MouseLeave(sender As Object, e As EventArgs) Handles Button1.MouseLeave
        If Not isButtonExpanded Then Return

        Button1.Size = originalButtonSize
        Button1.Location = originalButtonLocation

        isButtonExpanded = False
    End Sub

    Private Sub Button1_MouseEnter(sender As Object, e As EventArgs) Handles Button1.MouseEnter
        If isButtonExpanded Then Return

        Dim newW As Integer = CInt(originalButtonSize.Width * expandFactor)
        Dim newH As Integer = CInt(originalButtonSize.Height * expandFactor)

        Dim offsetX As Integer = (newW - originalButtonSize.Width) \ 2
        Dim offsetY As Integer = (newH - originalButtonSize.Height) \ 2

        Button1.Size = New Size(newW, newH)
        Button1.Location = New Point(originalButtonLocation.X - offsetX, originalButtonLocation.Y - offsetY)

        isButtonExpanded = True
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Close all open forms except Midterms and Form1
        For Each f As Form In Application.OpenForms.OfType(Of Form).ToList()
            If f IsNot Midterms AndAlso f IsNot Form1 Then
                f.Close()
            End If
        Next

        ' Show Midterms and bring it to front
        Midterms.Show()
        Midterms.BringToFront()
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Panel7_Resize(sender As Object, e As EventArgs) Handles Panel7.Resize
        ' Scale font between 48 and 72 depending on Panel7 width
        Dim newSize As Single = Panel7.Width / 30

        ' Clamp size between 48 and 72
        If newSize < 48 Then newSize = 48
        If newSize > 72 Then newSize = 72

        Label1.Font = New Font(Label1.Font.FontFamily, newSize, Label1.Font.Style)

        ' Keep label centered horizontally, fixed near the top
        Label1.Left = (Panel7.Width - Label1.Width) \ 2
        Label1.Top = 30  ' Adjust if you want it higher/lower

    End Sub

    Private Sub Panel3_Paint(sender As Object, e As PaintEventArgs) Handles Panel3.Paint
        ' Base font size depending on panel width
        Dim baseSize As Single = Panel3.Width / 25
        If baseSize < 16 Then baseSize = 16
        If baseSize > 36 Then baseSize = 36

        ' Title (Label2) a bit larger, Subtitle (Label6) a bit smaller
        Label2.Font = New Font(Label2.Font.FontFamily, baseSize + 4, Label2.Font.Style)
        Label6.Font = New Font(Label6.Font.FontFamily, baseSize - 2, Label6.Font.Style)

        ' Center horizontally
        Label2.Left = (Panel3.Width - Label2.Width) \ 2
        Label6.Left = (Panel3.Width - Label6.Width) \ 2

        ' Stack vertically: Label2 on top, Label6 below
        Label2.Top = (Panel3.Height - (Label2.Height + Label6.Height + 10)) \ 2
        Label6.Top = Label2.Top + Label2.Height + 10
    End Sub

    Private Sub Panel4_Paint(sender As Object, e As PaintEventArgs) Handles Panel4.Paint
        ' Base font size depending on panel width
        Dim baseSize As Single = Panel4.Width / 25
        If baseSize < 16 Then baseSize = 16
        If baseSize > 36 Then baseSize = 36

        ' Title (Label3) a bit larger, Subtitle (Label7) a bit smaller
        Label3.Font = New Font(Label3.Font.FontFamily, baseSize + 4, Label3.Font.Style)
        Label7.Font = New Font(Label7.Font.FontFamily, baseSize - 2, Label7.Font.Style)

        ' Center horizontally
        Label3.Left = (Panel4.Width - Label3.Width) \ 2
        Label7.Left = (Panel4.Width - Label7.Width) \ 2

        ' Stack vertically: Label3 on top, Label7 below
        Label3.Top = (Panel4.Height - (Label3.Height + Label7.Height + 10)) \ 2
        Label7.Top = Label3.Top + Label3.Height + 10
    End Sub

    Private Sub Panel5_Paint(sender As Object, e As PaintEventArgs) Handles Panel5.Paint
        ' Base font size depending on panel width
        Dim baseSize As Single = Panel5.Width / 25
        If baseSize < 16 Then baseSize = 16
        If baseSize > 36 Then baseSize = 36

        ' Title (Label4) a bit larger, Subtitle (Label8) a bit smaller
        Label4.Font = New Font(Label4.Font.FontFamily, baseSize + 4, Label4.Font.Style)
        Label8.Font = New Font(Label8.Font.FontFamily, baseSize - 2, Label8.Font.Style)

        ' Center horizontally
        Label4.Left = (Panel5.Width - Label4.Width) \ 2
        Label8.Left = (Panel5.Width - Label8.Width) \ 2

        ' Stack vertically: Label4 on top, Label8 below
        Label4.Top = (Panel5.Height - (Label4.Height + Label8.Height + 10)) \ 2
        Label8.Top = Label4.Top + Label4.Height + 10
    End Sub


End Class