Imports Mysqlx
Imports MySql.Data.MySqlClient

Public Class Form1

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        ConnectDB() ' Open the database connection from the module

        Dim command As New MySqlCommand("SELECT * FROM tblemployee WHERE Username=@user AND Password=@pass", conn)
        command.Parameters.AddWithValue("@user", txtUsername.Text)
        command.Parameters.AddWithValue("@pass", txtPassword.Text)

        Dim adapter As New MySqlDataAdapter(command)
        Dim table As New DataTable()

        Try
            adapter.Fill(table)

            If table.Rows.Count > 0 Then
                ' Login successful
                MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Open the dashboard form
                frmDashboard.Show()

                ' Hide the login form
                Me.Hide()
            Else
                ' Invalid login
                MessageBox.Show("Invalid username or password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            DisconnectDB() ' Close the database connection
        End Try

        txtUsername.Clear()
        txtPassword.Clear()
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Me.Close()
    End Sub
End Class
