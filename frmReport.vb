Imports MySql.Data.MySqlClient
Imports Excel = Microsoft.Office.Interop.Excel
Imports System.IO

Public Class frmReport

    Private Sub frmReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadTransactionDetails()
    End Sub


    Private Sub LoadTransactionDetails()
        Try
            ' Define connection string
            Dim connString As String = "server=127.0.0.1; user=root; password=; database=dbpos;"
            Dim query As String = "SELECT ID, InvoiceNo, Product, Quantity, UnitPrice, SellingPrice, Total FROM tblTransactionDetails"

            ' Create a new DataTable
            Dim dt As New DataTable()

            ' Using block ensures proper disposal of resources
            Using conn As New MySqlConnection(connString)
                Using adapter As New MySqlDataAdapter(query, conn)
                    conn.Open()
                    adapter.Fill(dt)
                End Using
            End Using

            ' Bind data to DataGridView
            DataGridView1.DataSource = dt

            ' Auto size columns
            DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        Catch ex As Exception
            MessageBox.Show("Error loading transaction details: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



    Private Sub ExportToExcel()
        Try
            ' Initialize Excel Application
            Dim excelApp As New Excel.Application
            Dim workbook As Excel.Workbook = excelApp.Workbooks.Add()
            Dim worksheet As Excel.Worksheet = workbook.Sheets(1)

            ' Database connection
            Dim conn As New MySqlConnection("server=127.0.0.1; user=root; password=; database=dbpos;")
            Dim query As String = "SELECT InvoiceNo, Product, Quantity, UnitPrice, SellingPrice, Total FROM tblTransactionDetails"
            Dim cmd As New MySqlCommand(query, conn)
            Dim adapter As New MySqlDataAdapter(cmd)
            Dim dt As New DataTable()

            conn.Open()
            adapter.Fill(dt)
            conn.Close()

            ' Column Headers
            worksheet.Cells(1, 1).Value = "Invoice No"
            worksheet.Cells(1, 2).Value = "Product"
            worksheet.Cells(1, 3).Value = "Quantity"
            worksheet.Cells(1, 4).Value = "Unit Price"
            worksheet.Cells(1, 5).Value = "Selling Price"
            worksheet.Cells(1, 6).Value = "Total"
            worksheet.Cells(1, 7).Value = "Profit"

            ' Format Header
            Dim headerRange As Excel.Range = worksheet.Range("A1:G1")
            headerRange.Font.Bold = True
            headerRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightGray)

            ' Insert Data into Excel
            Dim rowIndex As Integer = 2
            For Each row As DataRow In dt.Rows
                worksheet.Cells(rowIndex, 1).Value = row("InvoiceNo").ToString()
                worksheet.Cells(rowIndex, 2).Value = row("Product").ToString()
                worksheet.Cells(rowIndex, 3).Value = row("Quantity").ToString()
                worksheet.Cells(rowIndex, 4).Value = row("UnitPrice").ToString()
                worksheet.Cells(rowIndex, 5).Value = row("SellingPrice").ToString()
                worksheet.Cells(rowIndex, 6).Value = row("Total").ToString()

                ' Calculate profit for each row (SellingPrice - UnitPrice) * Quantity
                worksheet.Cells(rowIndex, 7).Formula = "=(E" & rowIndex & "-D" & rowIndex & ")*C" & rowIndex

                rowIndex += 1
            Next

            ' Calculate total profit at the bottom
            worksheet.Cells(rowIndex, 6).Value = "Total Profit:"
            worksheet.Cells(rowIndex, 6).Font.Bold = True
            worksheet.Cells(rowIndex, 7).Formula = "=SUM(G2:G" & (rowIndex - 1) & ")" ' Sum all profits

            ' Auto-fit columns
            worksheet.Columns.AutoFit()

            ' Save File Dialog
            Dim saveFileDialog As New SaveFileDialog()
            saveFileDialog.Filter = "Excel Files|*.xlsx"
            saveFileDialog.Title = "Save Excel File"
            saveFileDialog.FileName = "TransactionDetails_" & DateTime.Now.ToString("yyyy-MM-dd") & ".xlsx"

            If saveFileDialog.ShowDialog() = DialogResult.OK Then
                ' Save the file
                workbook.SaveAs(saveFileDialog.FileName)
                workbook.Close()
                excelApp.Quit()

                ' Delete all transaction details after exporting
                Dim deleteQuery As String = "DELETE FROM tblTransactionDetails"
                Dim deleteCmd As New MySqlCommand(deleteQuery, conn)

                conn.Open()
                deleteCmd.ExecuteNonQuery()
                conn.Close()

                MessageBox.Show("Report exported successfully and transaction details deleted!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                workbook.Close()
                excelApp.Quit()
            End If

        Catch ex As Exception
            MessageBox.Show("Error exporting report: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub


    ' Function to release COM objects
    Private Sub ReleaseObject(ByVal obj As Object)
        Try
            If obj IsNot Nothing Then
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj)
                obj = Nothing
            End If
        Catch ex As Exception
            obj = Nothing
        Finally
            GC.Collect()
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ExportToExcel()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            ' Ensure a row is selected
            If DataGridView1.SelectedRows.Count = 0 Then
                MessageBox.Show("Please select a transaction to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' Get the selected Transaction ID (Assuming first column contains TransactionID)
            Dim ID As Integer = Convert.ToInt32(DataGridView1.SelectedRows(0).Cells("ID").Value)

            ' Confirm before deleting
            Dim result As DialogResult = MessageBox.Show("Are you sure you want to delete this transaction?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.No Then Exit Sub

            ' Connect to database
            Dim conn As New MySqlConnection("server=127.0.0.1; user=root; password=; database=dbpos;")
            Dim query As String = "DELETE FROM tblTransactiondetails WHERE ID = @ID"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@ID", ID)

            conn.Open()
            Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
            conn.Close()

            ' Check if the deletion was successful
            If rowsAffected > 0 Then
                MessageBox.Show("Transaction deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadTransactionDetails() ' Refresh DataGridView
            Else
                MessageBox.Show("Error: No transaction found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show("Error deleting transaction: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class