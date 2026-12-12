Public Class Form1

    Private Const LineName As String = "東京メトロ銀座線"

    Private lblTerminalInfo As Label
    Private lblMode As Label
    Private cmbOperationMode As ComboBox
    Private btnOpenStatus As Button
    Private statusForm As FrmLineStatus

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = $"{LineName} MMI端末 - メイン"
        Me.Size = New Size(640, 400)
        Me.BackColor = Color.FromArgb(245, 246, 248)

        lblTerminalInfo = New Label() With {
            .Text = $"端末状態: オンライン / 対象線区: {LineName}",
            .Font = New Font("Yu Gothic UI", 11, FontStyle.Bold),
            .ForeColor = Color.FromArgb(230, 120, 0),
            .Location = New Point(30, 25),
            .AutoSize = True
        }

        lblMode = New Label() With {
            .Text = "初期運転状態:",
            .Font = New Font("Yu Gothic UI", 10),
            .Location = New Point(30, 75),
            .AutoSize = True
        }

        cmbOperationMode = New ComboBox() With {
            .Font = New Font("Yu Gothic UI", 10),
            .Location = New Point(145, 70),
            .Size = New Size(220, 30),
            .DropDownStyle = ComboBoxStyle.DropDownList
        }
        cmbOperationMode.Items.AddRange(New Object() {
            "平常運転",
            "信号確認のため遅延中",
            "運転見合わせ"
        })
        cmbOperationMode.SelectedIndex = 0

        btnOpenStatus = New Button() With {
            .Text = "銀座線 運行状態画面を開く",
            .Font = New Font("Yu Gothic UI", 10, FontStyle.Bold),
            .BackColor = Color.FromArgb(255, 149, 0),
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Location = New Point(30, 125),
            .Size = New Size(240, 45)
        }
        AddHandler btnOpenStatus.Click, AddressOf BtnOpenStatus_Click

        Me.Controls.Add(lblTerminalInfo)
        Me.Controls.Add(lblMode)
        Me.Controls.Add(cmbOperationMode)
        Me.Controls.Add(btnOpenStatus)
    End Sub

    Private Sub BtnOpenStatus_Click(sender As Object, e As EventArgs)
        Dim selectedMode As String = CStr(cmbOperationMode.SelectedItem)

        If statusForm Is Nothing OrElse statusForm.IsDisposed Then
            statusForm = New FrmLineStatus(LineName, selectedMode)
        Else
            statusForm.UpdateOperationMode(selectedMode)
        End If

        statusForm.Show()
        statusForm.BringToFront()
    End Sub

End Class