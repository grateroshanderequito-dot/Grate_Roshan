Public Class frmManipulationFunctions
    ' ====== FORM LOAD ======
    Private Sub frmManipulationFunctions_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Show Trim panel first by default
        ShowPanel(PanelTrim)
    End Sub


    ' ====== PANEL SWITCHING HANDLERS ======
    Private Sub btnShowTrim_Click(sender As Object, e As EventArgs) Handles btnShowTrim.Click
        ShowPanel(PanelTrim)
    End Sub

    Private Sub btnShowCase_Click(sender As Object, e As EventArgs) Handles btnShowCase.Click
        ShowPanel(PanelCase)
    End Sub

    Private Sub btnShowReplaceSplit_Click(sender As Object, e As EventArgs) Handles btnShowReplaceSplit.Click
        ShowPanel(PanelReplaceSplit)
    End Sub

    Private Sub btnShowLength_Click(sender As Object, e As EventArgs) Handles btnShowLength.Click
        ShowPanel(PanelLength)
    End Sub


    ' ====== SHOW PANEL FUNCTION ======
    Private Sub ShowPanel(selectedPanel As Panel)
        For Each pnl As Panel In {PanelTrim, PanelCase, PanelReplaceSplit, PanelLength}
            pnl.Visible = False
        Next
        selectedPanel.Visible = True
        selectedPanel.BringToFront()
    End Sub

    ' === ✂️ TRIM PANEL ===
    Private Sub btnRunTrim_Click(sender As Object, e As EventArgs) Handles btnRunTrim.Click
        Dim input As String = txtTrimInput.Text

        lblTrimResult.Text =
            $"Original: '{input}'" & vbCrLf &
            $"Trim(): '{Trim(input)}'" & vbCrLf &
            $"LTrim(): '{LTrim(input)}'" & vbCrLf &
            $"RTrim(): '{RTrim(input)}'"
    End Sub

    ' === 🔠 CASE PANEL ===
    Private Sub btnRunCase_Click(sender As Object, e As EventArgs) Handles btnRunCase.Click
        Dim input As String = txtCaseInput.Text

        lblUpperResult.Text = $"UCase(): {UCase(input)}"
        lblLowerResult.Text = $"LCase(): {LCase(input)}"
        lblReverseResult.Text = $"StrReverse(): {StrReverse(input)}"
    End Sub

    ' === 🪄 REPLACE AND SPLIT PANEL ===
    Private Sub btnRunReplace_Click(sender As Object, e As EventArgs) Handles btnRunReplace.Click
        Dim sentence As String = txtReplaceInput.Text
        Dim findWord As String = txtFindWord.Text
        Dim newWord As String = txtNewWord.Text

        If sentence = "" Or findWord = "" Then
            MessageBox.Show("Please enter both a sentence and a word to replace.", "Missing Input")
            Exit Sub
        End If

        lblReplaceResult.Text = $"Result: {Replace(sentence, findWord, newWord)}"
    End Sub

    Private Sub btnRunSplit_Click(sender As Object, e As EventArgs) Handles btnRunSplit.Click
        Dim sentence As String = txtReplaceInput.Text

        If sentence = "" Then
            MessageBox.Show("Enter a sentence first to split.", "Missing Input")
            Exit Sub
        End If

        Dim words() As String = Split(sentence, " ")
        lstSplitResult.Items.Clear()

        For Each w As String In words
            lstSplitResult.Items.Add(w.Trim())
        Next
    End Sub

    ' === 📏 LENGTH PANEL ===
    Private Sub btnRunLength_Click(sender As Object, e As EventArgs) Handles btnRunLength.Click
        Dim input As String = txtLengthInput.Text

        lblLengthResult.Text = $"Length: {input.Length}"
        lblNumericResult.Text = If(IsNumeric(input),
                               "✅ Input is numeric.",
                               "❌ Input is not numeric.")
    End Sub

End Class