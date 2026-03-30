Public Class frmDashboard


    Public Sub ShowFormInPanel2(childForm As Form)
        ' Clear any existing controls in Panel2
        Panel2.Controls.Clear()

        ' Set the new form as a child of frmDashboard
        childForm.TopLevel = False
        childForm.FormBorderStyle = FormBorderStyle.None
        childForm.Dock = DockStyle.Fill ' Ensure it fits perfectly

        ' Add the form to Panel2 and show it
        Panel2.Controls.Add(childForm)
        childForm.Show()
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        ShowFormInPanel2(New frmPOS())
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        ShowFormInPanel2(New frmStocks())
    End Sub

    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        ShowFormInPanel2(New frmReport())
    End Sub

    Private Sub PictureBox6_Click(sender As Object, e As EventArgs) Handles PictureBox6.Click
        Me.Hide()
        Form1.Show()
    End Sub

    Private Sub PictureBox5_Click(sender As Object, e As EventArgs) Handles PictureBox5.Click
        ShowFormInPanel2(New frmManage())
    End Sub
End Class