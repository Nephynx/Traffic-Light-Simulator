Public Class Form1
    Private Sub turnOff()
        PnlRed.BackColor = Color.DarkGray
        pnlYellow.BackColor = Color.DarkGray
        PnlGreen.BackColor = Color.DarkGray
    End Sub
    Private Sub btnRed_Click(sender As Object, e As EventArgs) Handles btnRed.Click
        turnOff()
        PnlRed.BackColor = Color.Red

    End Sub

    Private Sub btnYellow_Click(sender As Object, e As EventArgs) Handles btnYellow.Click
        turnOff()

        pnlYellow.BackColor = Color.Yellow
    End Sub

    Private Sub btnGreen_Click(sender As Object, e As EventArgs) Handles btnGreen.Click
        turnOff()
        PnlGreen.BackColor = Color.Green
    End Sub


End Class
