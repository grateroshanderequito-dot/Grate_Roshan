Imports System.Windows.Controls

Public Class Form22
    Private originalButtonSize As Size
    Private originalButtonLocation As Point
    Private isButtonExpanded As Boolean = False
    Private expandFactor As Double = 1.1 ' 10% larger
    Private Sub Form22_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Save Button6's original size and location for hover animation
        originalButtonSize = Button6.Size
        originalButtonLocation = Button6.Location

        Panel3.Visible = True
        Panel4.Visible = False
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
    Public Class BankAccount
        Private balance As Decimal

        Public Sub Deposit(amount As Decimal)
            If amount > 0 Then
                balance += amount
            End If
        End Sub

        Public Function GetBalance() As Decimal
            Return balance
        End Function
    End Class
    Dim acct As New BankAccount()  ' one account object

    Private Sub ButtonDeposit_Click(sender As Object, e As EventArgs) Handles ButtonDeposit.Click
        ' Take input from user
        Dim amount As Decimal
        If Decimal.TryParse(TextBoxAmount.Text, amount) Then
            acct.Deposit(amount)
            LabelOutput.Text = "Balance: " & acct.GetBalance().ToString("C")
        Else
            LabelOutput.Text = "Please enter a valid number."
        End If

        Panel3.Visible = False
        Panel4.Visible = True
        Panel4.BringToFront()
    End Sub

    Private Sub BtnBack_Click(sender As Object, e As EventArgs) Handles BtnBack.Click
        Panel4.Visible = False
        Panel3.Visible = True
        Panel3.BringToFront()
    End Sub

End Class