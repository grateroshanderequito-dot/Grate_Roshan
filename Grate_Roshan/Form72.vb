Public Class Form72
    Private originalButtonSize As Size
    Private originalButtonLocation As Point
    Private isButtonExpanded As Boolean = False
    Private expandFactor As Double = 1.1 ' 10% larger

    Private Sub Form72_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        originalButtonSize = Button1.Size
        originalButtonLocation = Button1.Location

        ' Show only the first panel at startup
        Panel1D.Visible = True
        Panel2D.Visible = False
        Panel3D.Visible = False

        ' Fill the first panel automatically
        Fill1DArray()
        UpdateButtons()
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Close all forms except Form1, Midterms, and Week7
        For Each f As Form In Application.OpenForms.OfType(Of Form).ToList()
            If f IsNot Form1 AndAlso f IsNot Midterms AndAlso f IsNot Week7 Then
                f.Close()
            End If
        Next

        ' Make sure Midterms is still shown (but not on top)
        Midterms.Show()

        ' Show Week7 and bring it to the front
        Week7.Show()
        Week7.BringToFront()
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

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Form71.TopLevel = False
        Form71.FormBorderStyle = FormBorderStyle.None
        Form71.Dock = DockStyle.Fill
        Form71.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form71)
        Form71.BringToFront()
        Form71.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form71.Opacity < 1 Then
                                   Form71.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Form73.TopLevel = False
        Form73.FormBorderStyle = FormBorderStyle.None
        Form73.Dock = DockStyle.Fill
        Form73.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form73)
        Form73.BringToFront()
        Form73.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form73.Opacity < 1 Then
                                   Form73.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Form74.TopLevel = False
        Form74.FormBorderStyle = FormBorderStyle.None
        Form74.Dock = DockStyle.Fill
        Form74.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form74)
        Form74.BringToFront()
        Form74.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form74.Opacity < 1 Then
                                   Form74.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Form75.TopLevel = False
        Form75.FormBorderStyle = FormBorderStyle.None
        Form75.Dock = DockStyle.Fill
        Form75.Opacity = 0      ' start invisible
        Me.Parent.Controls.Add(Form75)
        Form75.BringToFront()
        Form75.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If Form75.Opacity < 1 Then
                                   Form75.Opacity += 0.5   ' speed up
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

    ' OUTPUT

    ' ================= NEXT / BACK BUTTONS =================
    Private Sub BtnNext_Click(sender As Object, e As EventArgs) Handles BtnNext.Click
        If Panel1D.Visible Then
            Panel1D.Visible = False
            Panel2D.Visible = True
            Fill2DArray()
        ElseIf Panel2D.Visible Then
            Panel2D.Visible = False
            Panel3D.Visible = True
            Fill3DArray()
        End If
        UpdateButtons()
    End Sub

    Private Sub BtnBack_Click(sender As Object, e As EventArgs) Handles BtnBack.Click
        If Panel3D.Visible Then
            Panel3D.Visible = False
            Panel2D.Visible = True
            Fill2DArray()
        ElseIf Panel2D.Visible Then
            Panel2D.Visible = False
            Panel1D.Visible = True
            Fill1DArray()
        End If
        UpdateButtons()
    End Sub

    Private Sub UpdateButtons()
        BtnBack.Enabled = Not Panel1D.Visible
        BtnNext.Enabled = Not Panel3D.Visible
    End Sub

    ' ================= 1D ARRAY =================
    Private Sub Fill1DArray()
        Dim grades() As Integer = {90, 85, 78, 92, 88}

        dgv1D.Columns.Clear()
        dgv1D.Rows.Clear()
        dgv1D.ColumnCount = 2
        dgv1D.Columns(0).Name = "Index"
        dgv1D.Columns(1).Name = "Grade"

        ' Make columns fill the grid
        For Each col As DataGridViewColumn In dgv1D.Columns
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        Next

        For i As Integer = 0 To grades.Length - 1
            dgv1D.Rows.Add(i, grades(i))
        Next
    End Sub

    ' ================= 2D ARRAY =================
    Private Sub Fill2DArray()
        Dim grades(1, 2) As Integer
        grades(0, 0) = 90 : grades(0, 1) = 85 : grades(0, 2) = 88
        grades(1, 0) = 92 : grades(1, 1) = 80 : grades(1, 2) = 95

        dgv2D.Columns.Clear()
        dgv2D.Rows.Clear()
        dgv2D.ColumnCount = 3
        dgv2D.Columns(0).Name = "Col 0"
        dgv2D.Columns(1).Name = "Col 1"
        dgv2D.Columns(2).Name = "Col 2"

        ' Make columns fill the grid
        For Each col As DataGridViewColumn In dgv2D.Columns
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        Next

        For row As Integer = 0 To 1
            dgv2D.Rows.Add(grades(row, 0), grades(row, 1), grades(row, 2))
        Next
    End Sub

    ' ================= 3D ARRAY =================
    Private currentLayer As Integer = 0 ' Class-level variable to track layer

    Private Sub Fill3DArray()
        ' Declare 3D array (2 layers, 2 rows, 2 cols)
        Dim stock(1, 1, 1) As String
        stock(0, 0, 0) = "Box A" : stock(0, 0, 1) = "Box B"
        stock(0, 1, 0) = "Box C" : stock(0, 1, 1) = "Box D"
        stock(1, 0, 0) = "Box E" : stock(1, 0, 1) = "Box F"
        stock(1, 1, 0) = "Box G" : stock(1, 1, 1) = "Box H"

        ' Setup DataGridView
        dgv3D.Columns.Clear()
        dgv3D.Rows.Clear()
        dgv3D.ColumnCount = 2
        dgv3D.Columns(0).Name = "Col 0"
        dgv3D.Columns(1).Name = "Col 1"
        dgv3D.RowHeadersVisible = True

        ' Make columns fill the grid
        For Each col As DataGridViewColumn In dgv3D.Columns
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        Next

        ' Display the current layer only
        dgv3D.Rows.Clear()

        For row As Integer = 0 To 1
            Dim rowValues(1) As String
            For col As Integer = 0 To 1
                rowValues(col) = stock(currentLayer, row, col)
            Next
            dgv3D.Rows.Add(rowValues)
            dgv3D.Rows(row).HeaderCell.Value = "Row " & row
        Next

        ' Optional: show current layer in a label
        lblLayer.Text = "Layer: " & currentLayer
    End Sub

    ' ================= NEXT / PREVIOUS LAYER BUTTONS =================
    Private Sub btnNextLayer_Click(sender As Object, e As EventArgs) Handles btnNextLayer.Click
        If currentLayer < 1 Then
            currentLayer += 1
            Fill3DArray()
        End If
    End Sub

    Private Sub btnPreviousLayer_Click(sender As Object, e As EventArgs) Handles btnPreviousLayer.Click
        If currentLayer > 0 Then
            currentLayer -= 1
            Fill3DArray()
        End If
    End Sub

End Class