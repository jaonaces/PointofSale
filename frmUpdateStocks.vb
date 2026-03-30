Imports MySql.Data.MySqlClient

Public Class frmUpdateStocks
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Using conn As New MySqlConnection("server=127.0.0.1; user=root; password=; database=dbpos;")
                conn.Open()
                Dim query As String = "UPDATE tblItems SET ItemName=@ItemName, Description=@Description, Category=@Category, Qty=@Qty, UnitPrice=@UnitPrice, SellingPrice=@SellingPrice WHERE ItemCode=@ItemCode"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@ItemCode", txtItemCode.Text)
                    cmd.Parameters.AddWithValue("@ItemName", txtItemName.Text)
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text)
                    cmd.Parameters.AddWithValue("@Category", txtCategory.Text)
                    cmd.Parameters.AddWithValue("@Qty", Convert.ToInt32(txtQty.Text))
                    cmd.Parameters.AddWithValue("@UnitPrice", Convert.ToDecimal(txtUnitPrice.Text))
                    cmd.Parameters.AddWithValue("@SellingPrice", Convert.ToDecimal(txtSellingPrice.Text))

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Item updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Close() ' Close update form after success
        Catch ex As Exception
            MessageBox.Show("Error updating item: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class