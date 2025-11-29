Public Class frmFormattingFunctions

    Private Sub btnFormatNumber_Click(sender As Object, e As EventArgs) Handles btnFormatNumber.Click
        If Not IsNumeric(txtNumber.Text) Then
            MessageBox.Show("Please enter a valid number.")
            Exit Sub
        End If
        lblResultNumber.Text = $"FormatNumber(): {FormatNumber(CDbl(txtNumber.Text), 2)}"
    End Sub

    Private Sub btnFormatCurrency_Click(sender As Object, e As EventArgs) Handles btnFormatCurrency.Click
        If Not IsNumeric(txtNumber.Text) Then
            MessageBox.Show("Please enter a valid number.")
            Exit Sub
        End If
        lblResultCurrency.Text = $"FormatCurrency(): {FormatCurrency(CDbl(txtNumber.Text))}"
    End Sub

    Private Sub btnFormatPercent_Click(sender As Object, e As EventArgs) Handles btnFormatPercent.Click
        If Not IsNumeric(txtNumber.Text) Then
            MessageBox.Show("Please enter a valid number.")
            Exit Sub
        End If
        lblResultPercent.Text = $"FormatPercent(): {FormatPercent(CDbl(txtNumber.Text))}"
    End Sub

    Private Sub btnFormatCustom_Click(sender As Object, e As EventArgs) Handles btnFormatCustom.Click
        If Not IsNumeric(txtNumber.Text) Then
            MessageBox.Show("Please enter a valid number.")
            Exit Sub
        End If

        Dim num As Double = CDbl(txtNumber.Text)
        lblResultCustom.Text = $"Format(): {Format(num, "#,##0.00")}"
    End Sub


    Private Sub btnFormatDate_Click(sender As Object, e As EventArgs) Handles btnFormatDate.Click
        Dim selectedDate As Date = dtpDate.Value
        lblResultDate.Text = $"FormatDateTime(): {FormatDateTime(selectedDate, DateFormat.LongDate)}"
        FlashLabel(lblResultDate)
    End Sub

    ' === VISUAL EFFECT: LABEL GLOW ON UPDATE ===

    Private Sub FlashLabel(lbl As Label)
        lbl.ForeColor = Color.MediumVioletRed
        Dim t As New Timer With {.Interval = 250}
        AddHandler t.Tick,
            Sub()
                lbl.ForeColor = Color.DarkGreen
                t.Stop()
            End Sub
        t.Start()
    End Sub

End Class
