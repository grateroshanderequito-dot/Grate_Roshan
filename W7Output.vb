Option Strict Off
Option Explicit On
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Tab
Public Class W7Output

    ' Boat state
    Dim BoatOnLeft As Boolean = False
    Dim Passengers As New List(Of PictureBox)
    Const MaxBoatCapacity As Integer = 2
    Dim BoatY As Integer

    ' Counts
    Dim LeftPriests As Integer
    Dim LeftMonsters As Integer
    Dim RightPriests As Integer
    Dim RightMonsters As Integer

    ' Boat docking positions inside PanelRiver
    Dim LeftDockX As Integer
    Dim RightDockX As Integer

    ' Initial positions for characters
    Dim InitPositions As New Dictionary(Of PictureBox, Point)

    ' Mapping counterparts
    Dim Counterparts As New Dictionary(Of PictureBox, PictureBox)

    Private Sub W7Output_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Store initial positions
        For Each pic As PictureBox In {LP1, LP2, LP3, LM1, LM2, LM3, RP1, RP2, RP3, RM1, RM2, RM3}
            InitPositions(pic) = pic.Location
        Next

        ' Docking positions inside PanelRiver
        LeftDockX = 0
        RightDockX = PanelRiver.Width - PanelBoat.Width

        ' Start boat on the right
        PanelBoat.Left = RightDockX
        BoatOnLeft = False

        ' Set boat vertical position (slightly above bottom)
        BoatY = PanelRiver.Height - PanelBoat.Height - 80  ' adjust 30 to change height
        PanelBoat.Top = BoatY
        ' Initialize counts
        UpdateCounts()

        ' Map counterparts (R ↔ L)
        Counterparts(RP1) = LP1 : Counterparts(LP1) = RP1
        Counterparts(RP2) = LP2 : Counterparts(LP2) = RP2
        Counterparts(RP3) = LP3 : Counterparts(LP3) = RP3
        Counterparts(RM1) = LM1 : Counterparts(LM1) = RM1
        Counterparts(RM2) = LM2 : Counterparts(LM2) = RM2
        Counterparts(RM3) = LM3 : Counterparts(LM3) = RM3


    End Sub

    ' Back button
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

    ' Click character to board/unboard
    Private Sub Character_Click(sender As Object, e As EventArgs) _
    Handles RP1.Click, RP2.Click, RP3.Click, RM1.Click, RM2.Click, RM3.Click,
            LP1.Click, LP2.Click, LP3.Click, LM1.Click, LM2.Click, LM3.Click

        ' Prevent recursive calls to this event
        Static IsProcessing As Boolean = False
        If IsProcessing Then Return
        IsProcessing = True

        Try
            Dim charPic As PictureBox = CType(sender, PictureBox)

            ' Determine the current docked shore
            Dim currentShore As Panel = If(BoatOnLeft, PanelLeft, PanelRight)

            ' BOARDING
            If charPic.Parent Is currentShore AndAlso Not Passengers.Contains(charPic) Then
                If Passengers.Count < MaxBoatCapacity Then
                    ' Suspend layout to prevent events during move
                    currentShore.SuspendLayout()
                    PanelBoat.SuspendLayout()

                    ' Explicitly remove from current parent and add to boat
                    currentShore.Controls.Remove(charPic)
                    PanelBoat.Controls.Add(charPic)

                    Passengers.Add(charPic)
                    charPic.Visible = True
                    charPic.Location = New Point(10 + Passengers.IndexOf(charPic) * 50, 10)

                    ' Resume layout
                    currentShore.ResumeLayout()
                    PanelBoat.ResumeLayout()
                End If
                Return
            End If

            ' UNLOADING (always unload, no message box)
            If Passengers.Contains(charPic) Then
                ' Suspend layout
                PanelBoat.SuspendLayout()
                Dim targetPanel As Panel = If(BoatOnLeft, PanelLeft, PanelRight)
                targetPanel.SuspendLayout()

                ' Remove passenger from boat list immediately
                Passengers.Remove(charPic)

                ' Reposition remaining passengers to avoid overlaps
                For i As Integer = 0 To Passengers.Count - 1
                    Passengers(i).Location = New Point(10 + i * 50, 10)
                Next

                ' Always unload (equivalent to choosing Yes)
                Dim isCrossing As Boolean = (BoatOnLeft AndAlso charPic.Name.StartsWith("R")) OrElse
                                        (Not BoatOnLeft AndAlso charPic.Name.StartsWith("L"))

                If isCrossing AndAlso Counterparts.ContainsKey(charPic) Then
                    ' Show counterpart on target shore
                    Dim cp As PictureBox = Counterparts(charPic)
                    targetPanel.Controls.Add(cp)
                    cp.Visible = True
                    cp.Location = InitPositions(cp)

                    ' Remove original from boat completely (hide, don't dispose)
                    PanelBoat.Controls.Remove(charPic)
                    charPic.Visible = False
                Else
                    ' Not crossing → return original to same shore
                    targetPanel.Controls.Add(charPic)
                    charPic.Visible = True
                    charPic.Location = InitPositions(charPic)
                End If

                ' Resume layout
                PanelBoat.ResumeLayout()
                targetPanel.ResumeLayout()

                ' Update counts and check game state after unloading
                UpdateCounts()
                CheckGameState()
            End If
        Finally
            IsProcessing = False
        End Try
    End Sub

    ' Sail button
    Private Sub BtnSail_Click(sender As Object, e As EventArgs) Handles BtnSail.Click
        ' Sailing rules
        If Not BoatOnLeft AndAlso Passengers.Count <> 2 Then
            MessageBox.Show("Right → Left must carry exactly 2 passengers!", "Warning")
            Exit Sub
        End If
        If BoatOnLeft AndAlso Passengers.Count < 1 Then
            MessageBox.Show("Left → Right must carry at least 1 passenger!", "Warning")
            Exit Sub
        End If

        ' Move boat instantly inside PanelRiver
        Dim targetX As Integer = If(BoatOnLeft, RightDockX, LeftDockX)
        BoatOnLeft = Not BoatOnLeft
        PanelBoat.Left = targetX
        PanelBoat.Top = BoatY

        ' Update counts and check game state after sailing
        UpdateCounts()
        CheckGameState()
    End Sub

    ' Update counts
    Private Sub UpdateCounts()
        LeftPriests = {LP1, LP2, LP3}.Count(Function(p) p.Parent Is PanelLeft AndAlso p.Visible)
        LeftMonsters = {LM1, LM2, LM3}.Count(Function(m) m.Parent Is PanelLeft AndAlso m.Visible)
        RightPriests = {RP1, RP2, RP3}.Count(Function(p) p.Parent Is PanelRight AndAlso p.Visible)
        RightMonsters = {RM1, RM2, RM3}.Count(Function(m) m.Parent Is PanelRight AndAlso m.Visible)
    End Sub

    ' Game logic
    Private Sub CheckGameState()
        ' Only check when the boat is empty
        If Passengers.Count > 0 Then
            Return
        End If

        ' Lose condition
        If (LeftPriests > 0 AndAlso LeftMonsters > LeftPriests) OrElse
       (RightPriests > 0 AndAlso RightMonsters > RightPriests) Then
            LabelGameOver.Text = "GAME OVER"
            LabelReason.Text = "The monsters ate the 
priests!"
            PanelGameOver.BringToFront()
            PanelGameOver.Visible = True
            Exit Sub
        End If

        ' Win condition: all priests and monsters on left shore
        If LeftPriests = 3 AndAlso LeftMonsters = 3 Then
            LabelGameOver.Text = "YOU WIN!"
            LabelReason.Text = "All crossed safely!"
            PanelGameOver.BringToFront()
            PanelGameOver.Visible = True

        End If
    End Sub

    Private Sub BtnRestart_Click(sender As Object, e As EventArgs) Handles BtnRestart.Click
        ' Close the current output form
        Me.Close()

        ' Show Midterm form again
        Midterms.Show()
        Midterms.BringToFront()
    End Sub

End Class