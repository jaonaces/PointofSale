Imports MySql.Data.MySqlClient

Public Class frmManage
    Private Sub frmManage_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadEmployees()
    End Sub

    Private Sub ClearFields()
        txtUsername.Clear()
        txtPassword.Clear()
    End Sub

    Private Sub LoadEmployees()
        Try
            Dim conn As New MySqlConnection("server=127.0.0.1; user=root; password=; database=dbpos;")
            Dim query As String = "SELECT EMPID, USERNAME, PASSWORD FROM tblEmployee"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable()

            conn.Open()
            adapter.Fill(dt)
            conn.Close()

            ' Bind data to DataGridView
            DataGridView1.DataSource = dt
            DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        Catch ex As Exception
            MessageBox.Show("Error loading employees: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            txtUserID.Text = row.Cells("EMPID").Value.ToString()
            txtUsername.Text = row.Cells("Username").Value.ToString()
            txtPassword.Text = row.Cells("Password").Value.ToString()
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            Dim conn As New MySqlConnection("server=127.0.0.1; user=root; password=; database=dbpos;")
            Dim query As String = "UPDATE tblemployee SET Username = @Username, Password = @Password WHERE EMPID = @EMPID"
            Dim cmd As New MySqlCommand(query, conn)

            ' Ensure UserID is provided
            If txtUserID.Text = "" Then
                MessageBox.Show("Please select a user to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            cmd.Parameters.AddWithValue("@Username", txtUsername.Text)
            cmd.Parameters.AddWithValue("@Password", txtPassword.Text)
            cmd.Parameters.AddWithValue("@EMPID", txtUserID.Text) ' Fix: Add UserID

            conn.Open()
            Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
            conn.Close()

            ' Check if any rows were updated
            If rowsAffected > 0 Then
                MessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadEmployees()  ' Refresh DataGridView
                ClearFields() ' Clear textboxes
            Else
                MessageBox.Show("No user was updated. Please check the UserID.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

        Catch ex As Exception
            MessageBox.Show("Error updating user: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            If txtUsername.Text = "" Or txtPassword.Text = "" Then
                MessageBox.Show("Please enter a username and password.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Dim conn As New MySqlConnection("server=127.0.0.1; user=root; password=; database=dbpos;")
            Dim query As String = "INSERT INTO tblemployee (Username, Password) VALUES (@Username, @Password)"
            Dim cmd As New MySqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@Username", txtUsername.Text)
            cmd.Parameters.AddWithValue("@Password", txtPassword.Text)

            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()

            MessageBox.Show("User added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            LoadEmployees()   ' Refresh the DataGridView
            ClearFields() ' Clear input fields

        Catch ex As Exception
            MessageBox.Show("Error adding user: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class