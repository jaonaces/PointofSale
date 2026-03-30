Imports MySql.Data.MySqlClient

Module Module1



    ' Declare MySQL connection variable
    Public conn As MySqlConnection

    ' Function to establish a connection
    Public Sub ConnectDB()
        Try
            ' Initialize the connection with your database details
            conn = New MySqlConnection("server=127.0.0.1; user=root; password=; database=dbpos;")
            conn.Open()
            ' MessageBox.Show("Database Connected Successfully!") ' Uncomment to test connection
        Catch ex As Exception
            MessageBox.Show("Database Connection Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Function to close the connection
    Public Sub DisconnectDB()
        Try
            If conn IsNot Nothing AndAlso conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("Error closing connection: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Module


