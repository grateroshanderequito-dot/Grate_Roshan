Public Class Form1

    ' === Button1 variables ===
    Private originalButton1Size As Size
    Private originalButton1Location As Point
    Private isButton1Expanded As Boolean = False

    ' === Button2 variables ===
    Private originalButton2Size As Size
    Private originalButton2Location As Point
    Private isButton2Expanded As Boolean = False

    Private expandFactor As Double = 1.1 ' 10% larger

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Save original size and location for both buttons
        originalButton1Size = Button1.Size
        originalButton1Location = Button1.Location

        originalButton2Size = Button2.Size
        originalButton2Location = Button2.Location
    End Sub

    ' === Panel2 stays exclusive ===
    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint
        Label1.Left = (Panel2.Width - Label1.Width) \ 2
        Label1.Top = (Panel2.Height - Label1.Height) \ 2

        Dim newSize As Single = Panel2.Width / 20
        If newSize < 5 Then newSize = 2
        Label1.Font = New Font(Label1.Font.FontFamily, newSize, Label1.Font.Style)
    End Sub

    ' === Button1 Hover Expand ===
    Private Sub Button1_MouseEnter(sender As Object, e As EventArgs) Handles Button1.MouseEnter
        If isButton1Expanded Then Return

        Dim newW As Integer = CInt(originalButton1Size.Width * expandFactor)
        Dim newH As Integer = CInt(originalButton1Size.Height * expandFactor)

        Dim offsetX As Integer = (newW - originalButton1Size.Width) \ 2
        Dim offsetY As Integer = (newH - originalButton1Size.Height) \ 2

        Button1.SetBounds(originalButton1Location.X - offsetX,
                          originalButton1Location.Y - offsetY,
                          newW, newH)

        isButton1Expanded = True
    End Sub

    Private Sub Button1_MouseLeave(sender As Object, e As EventArgs) Handles Button1.MouseLeave
        If Not isButton1Expanded Then Return

        Button1.SetBounds(originalButton1Location.X,
                          originalButton1Location.Y,
                          originalButton1Size.Width,
                          originalButton1Size.Height)

        isButton1Expanded = False
    End Sub

    ' === Button2 Hover Expand ===
    Private Sub Button2_MouseEnter(sender As Object, e As EventArgs) Handles Button2.MouseEnter
        If isButton2Expanded Then Return

        Dim newW As Integer = CInt(originalButton2Size.Width * expandFactor)
        Dim newH As Integer = CInt(originalButton2Size.Height * expandFactor)

        Dim offsetX As Integer = (newW - originalButton2Size.Width) \ 2
        Dim offsetY As Integer = (newH - originalButton2Size.Height) \ 2

        Button2.SetBounds(originalButton2Location.X - offsetX,
                          originalButton2Location.Y - offsetY,
                          newW, newH)

        isButton2Expanded = True
    End Sub

    Private Sub Button2_MouseLeave(sender As Object, e As EventArgs) Handles Button2.MouseLeave
        If Not isButton2Expanded Then Return

        Button2.SetBounds(originalButton2Location.X,
                          originalButton2Location.Y,
                          originalButton2Size.Width,
                          originalButton2Size.Height)

        isButton2Expanded = False
    End Sub

    ' === Button1 Click → Midterms ===
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Midterms.TopLevel = False
        Midterms.FormBorderStyle = FormBorderStyle.None
        Midterms.Dock = DockStyle.Fill
        Midterms.Opacity = 0
        Me.Controls.Add(Midterms)
        Midterms.BringToFront()
        Midterms.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Midterms.Opacity < 1 Then
                                   Midterms.Opacity += 0.1
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 30
        t.Start()
    End Sub

    ' === Button2 Click → Finals ===
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Finals.TopLevel = False
        Finals.FormBorderStyle = FormBorderStyle.None
        Finals.Dock = DockStyle.Fill
        Finals.Opacity = 0
        Me.Controls.Add(Finals)
        Finals.BringToFront()
        Finals.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Finals.Opacity < 1 Then
                                   Finals.Opacity += 0.1
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 30
        t.Start()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class
