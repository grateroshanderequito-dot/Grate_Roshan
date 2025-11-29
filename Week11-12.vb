Public Class Week11_12

    ' === Button1 Hover (whole button grows) ===
    Private Sub Week11_12_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.IsMdiContainer = True
        Me.Text = "Week 11–12: .NET Framework and MDI"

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