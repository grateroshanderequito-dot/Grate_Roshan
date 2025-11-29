Imports System
Imports System.Windows.Forms
Imports System.Globalization



Public Class Week5
    ' Hover animation helpers for Button12
    Private originalButtonSize As Size
    Private originalButtonLocation As Point
    Private isButtonExpanded As Boolean = False
    Private expandFactor As Double = 1.1 ' 10% larger
    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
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

    Private Sub Button12_MouseEnter(sender As Object, e As EventArgs) Handles Button12.MouseEnter
        If isButtonExpanded Then Return

        Dim newW As Integer = CInt(originalButtonSize.Width * expandFactor)
        Dim newH As Integer = CInt(originalButtonSize.Height * expandFactor)

        Dim offsetX As Integer = (newW - originalButtonSize.Width) \ 2
        Dim offsetY As Integer = (newH - originalButtonSize.Height) \ 2

        Button12.Size = New Size(newW, newH)
        Button12.Location = New Point(originalButtonLocation.X - offsetX, originalButtonLocation.Y - offsetY)

        isButtonExpanded = True
    End Sub

    Private Sub Button12_MouseLeave(sender As Object, e As EventArgs) Handles Button12.MouseLeave
        If Not isButtonExpanded Then Return

        Button12.Size = originalButtonSize
        Button12.Location = originalButtonLocation

        isButtonExpanded = False
    End Sub

    ' SIDEPANEL START

    ' Set minimum size when not full screen
    Private ReadOnly MinButtonSize As New Size(205, 43)
    Private Const PaddingSize As Integer = 10

    Private Sub Week5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Save Button12's original size and location for hover animation
        originalButtonSize = Button12.Size
        originalButtonLocation = Button12.Location
    End Sub


    ' Button1 → frm51
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        frm51.TopLevel = False
        frm51.FormBorderStyle = FormBorderStyle.None
        frm51.Dock = DockStyle.Fill
        frm51.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(frm51)
        frm51.BringToFront()
        frm51.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If frm51.Opacity < 1 Then
                                   frm51.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' Button2 → frm52
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        frm52.TopLevel = False
        frm52.FormBorderStyle = FormBorderStyle.None
        frm52.Dock = DockStyle.Fill
        frm52.Opacity = 0
        Me.Parent.Controls.Add(frm52)
        frm52.BringToFront()
        frm52.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If frm52.Opacity < 1 Then
                                   frm52.Opacity += 0.5
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' Button3 → frm53
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        frm53.TopLevel = False
        frm53.FormBorderStyle = FormBorderStyle.None
        frm53.Dock = DockStyle.Fill
        frm53.Opacity = 0
        Me.Parent.Controls.Add(frm53)
        frm53.BringToFront()
        frm53.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If frm53.Opacity < 1 Then
                                   frm53.Opacity += 0.5
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' Button4 → frm54
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        frm54.TopLevel = False
        frm54.FormBorderStyle = FormBorderStyle.None
        frm54.Dock = DockStyle.Fill
        frm54.Opacity = 0
        Me.Parent.Controls.Add(frm54)
        frm54.BringToFront()
        frm54.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If frm54.Opacity < 1 Then
                                   frm54.Opacity += 0.5
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' Button5 → frm55
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        frm55.TopLevel = False
        frm55.FormBorderStyle = FormBorderStyle.None
        frm55.Dock = DockStyle.Fill
        frm55.Opacity = 0
        Me.Parent.Controls.Add(frm55)
        frm55.BringToFront()
        frm55.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If frm55.Opacity < 1 Then
                                   frm55.Opacity += 0.5
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' Button6 → frm56
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        frm56.TopLevel = False
        frm56.FormBorderStyle = FormBorderStyle.None
        frm56.Dock = DockStyle.Fill
        frm56.Opacity = 0
        Me.Parent.Controls.Add(frm56)
        frm56.BringToFront()
        frm56.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If frm56.Opacity < 1 Then
                                   frm56.Opacity += 0.5
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' Button7 → frm57
    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        frm57.TopLevel = False
        frm57.FormBorderStyle = FormBorderStyle.None
        frm57.Dock = DockStyle.Fill
        frm57.Opacity = 0
        Me.Parent.Controls.Add(frm57)
        frm57.BringToFront()
        frm57.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If frm57.Opacity < 1 Then
                                   frm57.Opacity += 0.5
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' Button8 → frm58
    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        frm58.TopLevel = False
        frm58.FormBorderStyle = FormBorderStyle.None
        frm58.Dock = DockStyle.Fill
        frm58.Opacity = 0
        Me.Parent.Controls.Add(frm58)
        frm58.BringToFront()
        frm58.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If frm58.Opacity < 1 Then
                                   frm58.Opacity += 0.5
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' Button9 → frm59
    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        frm59.TopLevel = False
        frm59.FormBorderStyle = FormBorderStyle.None
        frm59.Dock = DockStyle.Fill
        frm59.Opacity = 0
        Me.Parent.Controls.Add(frm59)
        frm59.BringToFront()
        frm59.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If frm59.Opacity < 1 Then
                                   frm59.Opacity += 0.5
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' Button10 → frm501
    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        frm501.TopLevel = False
        frm501.FormBorderStyle = FormBorderStyle.None
        frm501.Dock = DockStyle.Fill
        frm501.Opacity = 0
        Me.Parent.Controls.Add(frm501)
        frm501.BringToFront()
        frm501.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If frm501.Opacity < 1 Then
                                   frm501.Opacity += 0.5
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' Button11 → frm502
    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        frm502.TopLevel = False
        frm502.FormBorderStyle = FormBorderStyle.None
        frm502.Dock = DockStyle.Fill
        frm502.Opacity = 0
        Me.Parent.Controls.Add(frm502)
        frm502.BringToFront()
        frm502.Visible = True

        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If frm502.Opacity < 1 Then
                                   frm502.Opacity += 0.5
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub


End Class
