Imports MySql.Data.MySqlClient

Public Class frmNewStocks
    Private Sub frmNewStocks_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtItemCode.Text = GenerateItemCode()
    End Sub


    Private Function GenerateItemCode() As String
        Dim newItemCode As String = "ITM-0001" ' Default value if no records exist

        Try
            Using conn As New MySqlConnection("server=127.0.0.1; user=root; password=; database=dbpos;")
                conn.Open()
                Dim query As String = "SELECT ItemCode FROM tblItems ORDER BY ItemNo DESC LIMIT 1"

                Using cmd As New MySqlCommand(query, conn)
                    Dim lastCode As Object = cmd.ExecuteScalar()

                    If lastCode IsNot Nothing AndAlso Not String.IsNullOrEmpty(lastCode.ToString()) Then
                        ' Extract number part from "ITM-0005"
                        Dim lastNumber As Integer
                        Dim numberPart As String = lastCode.ToString().Substring(4) ' Remove "ITM-"

                        If Integer.TryParse(numberPart, lastNumber) Then
                            newItemCode = "ITM-" & (lastNumber + 1).ToString("D4") ' Increment and format
                        End If
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error generating Item Code: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return newItemCode
    End Function



    Private Sub SaveNewItem()
        Try
            ' Validate input fields
            If txtItemName.Text = "" OrElse txtQty.Text = "" OrElse txtUnitPrice.Text = "" OrElse txtSellingPrice.Text = "" Then
                MessageBox.Show("Please fill in all required fields!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' Convert numeric values safely
            Dim qty As Integer
            Dim unitPrice, sellingPrice As Decimal
            If Not Integer.TryParse(txtQty.Text, qty) OrElse Not Decimal.TryParse(txtUnitPrice.Text, unitPrice) OrElse Not Decimal.TryParse(txtSellingPrice.Text, sellingPrice) Then
                MessageBox.Show("Invalid numeric values! Please enter valid numbers.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            ' Generate new ItemCode
            Dim itemCode As String = GenerateItemCode()

            ' Database connection string
            Using conn As New MySqlConnection("server=127.0.0.1; user=root; password=; database=dbpos;")
                conn.Open()
                Dim query As String = "INSERT INTO tblItems (ItemCode, ItemName, Description, Category, Qty, UnitPrice, SellingPrice) VALUES (@ItemCode, @ItemName, @Description, @Category, @Qty, @UnitPrice, @SellingPrice)"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@ItemCode", itemCode)
                    cmd.Parameters.AddWithValue("@ItemName", txtItemName.Text)
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text)
                    cmd.Parameters.AddWithValue("@Category", txtCategory.Text)
                    cmd.Parameters.AddWithValue("@Qty", qty)
                    cmd.Parameters.AddWithValue("@UnitPrice", unitPrice)
                    cmd.Parameters.AddWithValue("@SellingPrice", sellingPrice)

                    cmd.ExecuteNonQuery()
                End Using

                MessageBox.Show("Item saved successfully! Item Code: " & itemCode, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Using

            ' Clear textboxes after saving
            txtItemName.Clear()
            txtDescription.Clear()
            txtCategory.Clear()
            txtQty.Clear()
            txtUnitPrice.Clear()
            txtSellingPrice.Clear()


        Catch ex As Exception
            MessageBox.Show("Error saving item: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        SaveNewItem()
    End Sub
End Class