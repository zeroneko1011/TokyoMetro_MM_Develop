Public Class Form1

    Private btnOpenStatus As Button
    Private lblTerminalInfo As Label
    Private statusForm As FrmLineStatus

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "駅務/指令 マンマシン端末 - メイン"
        Me.Size = New Size(640, 400)

        lblTerminalInfo = New Label() With {
            .Text = "端末状態: オンライン / 対象線区: 〇〇線",
            .Location = New Point(30, 30),
            .AutoSize = True
        }

        btnOpenStatus = New Button() With {
            .Text = "運行状態画面を開く",
            .Location = New Point(30, 80),
            .Size = New Size(200, 45)
        }
        AddHandler btnOpenStatus.Click, AddressOf BtnOpenStatus_Click

        Me.Controls.Add(lblTerminalInfo)
        Me.Controls.Add(btnOpenStatus)
    End Sub

    Private Sub BtnOpenStatus_Click(sender As Object, e As EventArgs)
        If statusForm Is Nothing OrElse statusForm.IsDisposed Then
            statusForm = New FrmLineStatus("〇〇線")
        End If

        statusForm.Show()
        statusForm.BringToFront()
    End Sub

End Class