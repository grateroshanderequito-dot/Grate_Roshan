Imports System
Imports System.Windows.Forms

Public Class w5sidepanel
    Inherits UserControl

    ' --- Button size constraints ---
    Private ReadOnly MinButtonSize As New Size(205, 43)
    Private ReadOnly MaxButtonHeight As Integer = 60
    Private Const PaddingSize As Integer = 10

    ' --- Forms corresponding to buttons ---
    Private formMapping() As Form

    ' --- Constructor ---
    Public Sub New()
        InitializeComponent()
        AddHandler Me.Load, AddressOf w5sidepanel_Load
        AddHandler Me.Resize, AddressOf w5sidepanel_Resize
    End Sub

    ' --- Load event ---
    Private Sub w5sidepanel_Load(sender As Object, e As EventArgs)
        ResizeFlowButtons()

        ' Initialize forms array
        formMapping = New Form() {frm51, frm52, frm53, frm54, frm55, frm56, frm57, frm58, frm59, frm501, frm502}

        ' Attach generic click handler to buttons
        For i As Integer = 1 To 11
            Dim btn As Button = TryCast(Me.Controls("Button" & i), Button)
            If btn IsNot Nothing Then
                AddHandler btn.Click, AddressOf Button_Click
            End If
        Next
    End Sub

    ' --- Resize event ---
    Private Sub w5sidepanel_Resize(sender As Object, e As EventArgs)
        ResizeFlowButtons()
    End Sub

    ' --- Resize all buttons inside FlowLayoutPanel1 dynamically ---
    Private Sub ResizeFlowButtons()
        If FlowLayoutPanel1 Is Nothing Then Return
        Dim btnCount As Integer = FlowLayoutPanel1.Controls.Count
        If btnCount = 0 Then Return

        ' Width
        Dim btnWidth As Integer = FlowLayoutPanel1.Width - 2 * PaddingSize
        If btnWidth < MinButtonSize.Width Then btnWidth = MinButtonSize.Width

        ' Height
        Dim availableHeight As Integer = FlowLayoutPanel1.Height - PaddingSize * (btnCount + 1)
        Dim btnHeight As Integer = availableHeight \ btnCount
        If btnHeight < MinButtonSize.Height Then btnHeight = MinButtonSize.Height
        If btnHeight > MaxButtonHeight Then btnHeight = MaxButtonHeight

        ' Apply size
        For Each btn As Control In FlowLayoutPanel1.Controls
            btn.Width = btnWidth
            btn.Height = btnHeight
        Next
    End Sub

    ' --- Generic click handler for Button1–Button11 ---
    Private Sub Button_Click(sender As Object, e As EventArgs)
        Dim btn As Button = TryCast(sender, Button)
        If btn Is Nothing Then Return

        ' Get button number from name (Button1 → 1)
        Dim buttonNumber As Integer
        If Not Integer.TryParse(btn.Name.Replace("Button", ""), buttonNumber) Then Return

        ' Map to array index 0–10
        Dim index As Integer = buttonNumber - 1
        If index < 0 Or index >= formMapping.Length Then Return

        Dim frm As Form = formMapping(index)
        If frm Is Nothing Then Return

        ' Prepare form
        frm.TopLevel = False
        frm.FormBorderStyle = FormBorderStyle.None
        frm.Dock = DockStyle.Fill
        frm.Opacity = 0
        Me.Parent.Controls.Add(frm)
        frm.BringToFront()
        frm.Visible = True

        ' Fade-in timer
        Dim t As New Timer()
        AddHandler t.Tick, Sub()
                               If frm.Opacity < 1 Then
                                   frm.Opacity += 0.5
                               Else
                                   t.Stop()
                               End If
                           End Sub
        t.Interval = 15
        t.Start()
    End Sub

End Class
