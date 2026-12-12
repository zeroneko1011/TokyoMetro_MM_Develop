Public Class FrmLineStatus

    Private ReadOnly _lineName As String
    Private _currentMode As String
    Private lblStatus As Label
    Private btnToggleAlert As Button
    Private txtLog As TextBox

    Public Sub New(lineName As String, initialMode As String)
        InitializeComponent()
        _lineName = lineName
        _currentMode = initialMode
    End Sub

    Public Sub UpdateOperationMode(newMode As String)
        _currentMode = newMode
        RefreshStatusDisplay($"メイン端末から状態受信: {_currentMode}")
    End Sub

    Private Sub FrmLineStatus_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = $"{_lineName} - 運行状態表示"
        Me.Size = New Size(560, 380)
        Me.BackColor = Color.FromArgb(245, 246, 248)

        lblStatus = New Label() With {
            .Font = New Font("Yu Gothic UI", 11, FontStyle.Bold),
            .Location = New Point(30, 25),
            .AutoSize = True
        }

        btnToggleAlert = New Button() With {
            .Text = "状態を切替（平常 / 遅延 / 見合わせ）",
            .Font = New Font("Yu Gothic UI", 9, FontStyle.Bold),
            .Location = New Point(30, 68),
            .Size = New Size(260, 38)
        }
        AddHandler btnToggleAlert.Click, AddressOf BtnToggleAlert_Click

        txtLog = New TextBox() With {
            .Font = New Font("Consolas", 9),
            .Location = New Point(30, 120),
            .Size = New Size(480, 190),
            .Multiline = True,
            .ScrollBars = ScrollBars.Vertical,
            .ReadOnly = True,
            .BackColor = Color.White
        }

        Me.Controls.Add(lblStatus)
        Me.Controls.Add(btnToggleAlert)
        Me.Controls.Add(txtLog)

        RefreshStatusDisplay($"画面起動: {_currentMode}")
    End Sub

    Private Sub BtnToggleAlert_Click(sender As Object, e As EventArgs)
        Select Case _currentMode
            Case "平常運転"
                _currentMode = "信号確認のため遅延中"
            Case "信号確認のため遅延中"
                _currentMode = "運転見合わせ"
            Case Else
                _currentMode = "平常運転"
        End Select

        RefreshStatusDisplay($"手動切替: {_currentMode}")
    End Sub

    Private Sub RefreshStatusDisplay(logMessage As String)
        If lblStatus IsNot Nothing Then
            lblStatus.Text = $"{_lineName}: {_currentMode}"
            lblStatus.ForeColor = If(_currentMode = "平常運転",
                                     Color.FromArgb(0, 120, 60),
                                     Color.FromArgb(200, 50, 0))
        End If

        If txtLog IsNot Nothing Then
            Dim stamp As String = DateTime.Now.ToString("HH:mm:ss")
            txtLog.AppendText($"[{stamp}] {logMessage}{Environment.NewLine}")
        End If
    End Sub

End Class