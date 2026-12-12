Public Class FrmLineStatus

    Private ReadOnly _lineName As String
    Private lblStatus As Label
    Private btnToggleAlert As Button
    Private isDelayed As Boolean = False

    Public Sub New(lineName As String)
        InitializeComponent()
        _lineName = lineName
    End Sub

    Private Sub FrmLineStatus_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = $"{_lineName} - 運行状態表示"
        Me.Size = New Size(520, 300)

        lblStatus = New Label() With {
            .Text = $"{_lineName}: 平常運転",
            .Location = New Point(30, 30),
            .AutoSize = True
        }

        btnToggleAlert = New Button() With {
            .Text = "遅延/平常を切替",
            .Location = New Point(30, 80),
            .Size = New Size(180, 40)
        }
        AddHandler btnToggleAlert.Click, AddressOf BtnToggleAlert_Click

        Me.Controls.Add(lblStatus)
        Me.Controls.Add(btnToggleAlert)
    End Sub

    Private Sub BtnToggleAlert_Click(sender As Object, e As EventArgs)
        isDelayed = Not isDelayed
        lblStatus.Text = If(isDelayed, $"{_lineName}: 信号確認のため遅延中", $"{_lineName}: 平常運転")
    End Sub

End Class