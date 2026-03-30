Imports MySql.Data.MySqlClient

Public Class frmStocks
    Dim conn As New MySqlConnection("server=127.0.0.1; user=root; password=; database=dbpos;")

    Private Sub frmStocks_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadStocks()
    End Sub

    Private Sub LoadStocks()
        Try
            Dim query As String = "SELECT * FROM tblItems"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable()

            conn.Open()
            adapter.Fill(dt)
            conn.Close()

            DataGridView1.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error loading stock data: " & ex.Message)
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        frmNewStocks.ShowDialog
        LoadStocks
    End Sub

    Private Sub DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        ' Prevent error if user clicks an empty row
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            Dim updateForm As New frmUpdateStocks()

            ' Pass data to frmUpdateStocks textboxes
            updateForm.txtItemCode.Text = row.Cells("ItemCode").Value.ToString()
            updateForm.txtItemName.Text = row.Cells("ItemName").Value.ToString()
            updateForm.txtDescription.Text = row.Cells("Description").Value.ToString()
            updateForm.txtCategory.Text = row.Cells("Category").Value.ToString()
            updateForm.txtQty.Text = row.Cells("Qty").Value.ToString()
            updateForm.txtUnitPrice.Text = row.Cells("UnitPrice").Value.ToString()
            updateForm.txtSellingPrice.Text = row.Cells("SellingPrice").Value.ToString()

            updateForm.ShowDialog()
        End If
    End Sub

    Private Sub txtSearchItem_TextChanged(sender As Object, e As EventArgs) Handles txtSearchItem.TextChanged
        SearchItem(txtSearchItem.Text)
    End Sub

    Private Sub SearchItem(searchText As String)
        Try
            Using conn As New MySqlConnection("server=127.0.0.1; user=root; password=; database=dbpos;")
                conn.Open()
                Dim query As String = "SELECT ItemCode, ItemName, Description, Category, Qty, UnitPrice, SellingPrice FROM tblItems " &
                                  "WHERE ItemCode LIKE @Search OR ItemName LIKE @Search OR Category LIKE @Search"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Search", "%" & searchText & "%")

                    Dim adapter As New MySqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)

                    DataGridView1.DataSource = dt ' Update DataGridView with filtered data
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error searching item: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DataGridView1_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DataGridView1.CellFormatting
        For Each row As DataGridViewRow In DataGridView1.Rows
            If Not row.IsNewRow Then
                Dim qty As Integer = Convert.ToInt32(row.Cells("Qty").Value)

                If qty <= 20 Then
                    row.DefaultCellStyle.BackColor = Color.Red   ' Set row background color to red
                    row.DefaultCellStyle.ForeColor = Color.White ' Set text color to white for better visibility
                Else
                    row.DefaultCellStyle.BackColor = Color.White ' Reset to default
                    row.DefaultCellStyle.ForeColor = Color.Black
                End If
            End If
        Next
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        LoadStocks()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        ' Ensure an item is selected before deleting
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select an item to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Get the selected Item Code
        Dim itemCode As String = DataGridView1.SelectedRows(0).Cells("ItemCode").Value.ToString()

        ' Confirm deletion
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to delete this item?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.No Then Exit Sub

        ' Database Connection
        Dim connString As String = "server=127.0.0.1; user=root; password=; database=dbpos;"
        Using conn As New MySqlConnection(connString)
            Try
                conn.Open()
                Dim query As String = "DELETE FROM tblItems WHERE ItemCode = @ItemCode"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@ItemCode", itemCode)
                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                    If rowsAffected > 0 Then
                        MessageBox.Show("Item deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        LoadStocks() ' Refresh the DataGridView after deletion
                    Else
                        MessageBox.Show("Item not found or could not be deleted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show("Error deleting item: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
            LoadStocks()
        End Using
    End Sub

End Class
