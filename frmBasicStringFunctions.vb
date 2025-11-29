Public Class frmBasicStringFunctions


    ' === ASC & CHR DEMO ===
    Private Sub btnShowAscChr_Click(sender As Object, e As EventArgs) Handles btnShowAscChr.Click
        ' --- Asc() demo ---
        If txtChar.Text <> "" Then
            Dim charInput As Char = txtChar.Text(0)
            lblResultAsc.Text = $"ASCII of '{charInput}' is {Asc(charInput)}"
        Else
            lblResultAsc.Text = "Please enter a character."
        End If

        ' --- Chr() demo ---
        If txtAscii.Text <> "" AndAlso IsNumeric(txtAscii.Text) Then
            Dim asciiValue As Integer = CInt(txtAscii.Text)
            lblResultChr.Text = $"Character for {asciiValue} is '{Chr(asciiValue)}'"
        Else
            lblResultChr.Text = "Please enter a numeric ASCII value."
        End If
    End Sub

    ' === FILTER DEMO ===
    Private Sub btnRunFilter_Click(sender As Object, e As EventArgs) Handles btnRunFilter.Click
        lstFilterResult.Items.Clear()

        ' Split user array
        Dim items() As String = txtFilterArray.Text.Split(","c)
        Dim keyword As String = txtKeyword.Text.Trim()

        If keyword = "" OrElse items.Length = 0 Then
            MessageBox.Show("Please enter words and a keyword.")
            Exit Sub
        End If

        ' Use Filter() to find matching words
        Dim result() As String = Filter(items, keyword, True, CompareMethod.Text)

        If result.Length = 0 Then
            lstFilterResult.Items.Add("No matches found.")
        Else
            For Each word In result
                lstFilterResult.Items.Add(word)
            Next
        End If
    End Sub

End Class
