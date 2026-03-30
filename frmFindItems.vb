Imports MySql.Data.MySqlClient

Public Class frmFindItems
    Private Sub frmFindItems_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadItems()
    End Sub



    Public Sub LoadItems()
        Try
            ConnectDB() ' Open database connection

            ' Select only ItemCode and ItemDescription and rename them
            Dim query As String = "SELECT ITEMCODE AS 'Item Code', ITEMDESCRIPTION AS 'Description' FROM tblItem"
            Dim command As New MySqlCommand(query, conn)
            Dim adapter As New MySqlDataAdapter(command)
            Dim table As New DataTable()

            adapter.Fill(table) ' Fill DataTable with query results
            dgvItems.DataSource = table ' Display in DataGridView

            ' Adjust column widths after data is loaded
            dgvItems.Columns("Item Code").Width = 150  ' Set Item Code column width
            dgvItems.Columns("Description").Width = 500 ' Set Description column width

        Catch ex As Exception
            MessageBox.Show("Error loading items: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            DisconnectDB() ' Close database connection
        End Try
    End Sub


End Class