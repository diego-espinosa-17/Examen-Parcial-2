Public Class Form1
    Private Click As TimeSpan = TimeSpan.Zero
    Private Sub SumarClick_Click(sender As Object, e As EventArgs) Handles SumarClick.Click
        Click = Click.Add(TimeSpan.FromMinutes(1))
        Label2.Text = Click.ToString("mm")
    End Sub
End Class
