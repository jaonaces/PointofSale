Imports MySql.Data.MySqlClient
Imports System.Drawing.Printing

Public Class frmPOS


    Private Sub frmPOS_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Start()
        LoadProductSuggestions() ' Load autocomplete data


        With DataGridView1
            .ColumnCount = 5
            .Columns(0).Name = "ItemCode"
            .Columns(0).HeaderText = "Item Code"

            .Columns(1).Name = "Product"
            .Columns(1).HeaderText = "Description"
            .Columns(1).Width = 250

            .Columns(2).Name = "Quantity"
            .Columns(2).HeaderText = "Quantity"
            .Columns(2).Width = 100

            .Columns(3).Name = "Price"
            .Columns(3).HeaderText = "Price"
            .Columns(2).Width = 100

            .Columns(4).Name = "Total"
            .Columns(4).HeaderText = "Total Price"
            .Columns(4).Width = 100
        End With
    End Sub


    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        lbTime.Text = DateTime.Now.ToString("hh:mm:ss tt") ' Display current time
        lbDate.Text = DateTime.Now.ToString("MMMM dd, yyyy")
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs)
        frmFindItems.ShowDialog()

    End Sub

    Private Sub LoadProductSuggestions()
        Try
            ConnectDB() ' Open database connection

            Dim query As String = "SELECT Description FROM tblItems"
            Dim command As New MySqlCommand(query, conn)
            Dim reader As MySqlDataReader = command.ExecuteReader()

            ' Create an AutoCompleteStringCollection
            Dim autoCompleteCollection As New AutoCompleteStringCollection()

            ' Debugging: Check if data is retrieved
            Dim itemCount As Integer = 0

            ' Read data and add suggestions
            While reader.Read()
                Dim itemDesc As String = reader("Description").ToString()
                autoCompleteCollection.Add(itemDesc)
                itemCount += 1
            End While

            reader.Close()
            DisconnectDB() ' Close connection

            ' Debugging: Show message if no items are found
            If itemCount = 0 Then
                MessageBox.Show("No items found in tblItem!", "Debug", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' Apply autocomplete to txtProduct
            With txtProduct
                .AutoCompleteMode = AutoCompleteMode.Suggest
                .AutoCompleteSource = AutoCompleteSource.CustomSource
                .AutoCompleteCustomSource = autoCompleteCollection
            End With

        Catch ex As Exception
            MessageBox.Show("Error loading product suggestions: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



    Private Sub txtProduct_TextChanged(sender As Object, e As EventArgs) Handles txtProduct.TextChanged
        Try
            ConnectDB()
            Dim query As String = "SELECT * FROM tblItems WHERE Description = @desc"
            Dim command As New MySqlCommand(query, conn)
            command.Parameters.AddWithValue("@desc", txtProduct.Text)

            Dim reader As MySqlDataReader = command.ExecuteReader()
            If reader.Read() Then
                ' Example: Auto-fill price in another textbox
                txtPrice.Text = reader("SellingPrice").ToString()
                txtItemCode.Text = reader("ItemCode").ToString()
                txtStocks.Text = reader("Qty").ToString()
            End If

            reader.Close()
            DisconnectDB()

        Catch ex As Exception
            MessageBox.Show("Error fetching item details: " & ex.Message)
        End Try
    End Sub


    Private Sub CalculateTotalPrice()
        Dim qty As Integer
        Dim price As Decimal
        Dim total As Decimal

        ' Ensure values are valid numbers
        If Integer.TryParse(txtQty.Text, qty) AndAlso Decimal.TryParse(txtPrice.Text, price) Then
            total = qty * price
            txtTotalPrice.Text = total.ToString("0.00") ' Format to 2 decimal places
        Else
            txtTotalPrice.Text = "0.00" ' Default value if input is invalid
        End If
    End Sub

    Private Sub txtQty_KeyDown(sender As Object, e As KeyEventArgs) Handles txtQty.KeyDown
        If e.KeyCode = Keys.Enter Then
            ' Prevent beep sound
            e.SuppressKeyPress = True

            ' Validate inputs
            If txtProduct.Text = "" Or txtItemCode.Text = "" Or txtQty.Text = "" Or txtPrice.Text = "" Then
                MessageBox.Show("Please fill in all fields!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Dim qty As Integer
            Dim price As Decimal
            Dim total As Decimal

            ' Ensure values are valid numbers
            If Not Integer.TryParse(txtQty.Text, qty) OrElse Not Decimal.TryParse(txtPrice.Text, price) Then
                MessageBox.Show("Invalid quantity or price!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            total = qty * price ' Calculate total price

            ' Add data to DataGridView
            DataGridView1.Rows.Add(txtItemCode.Text, txtProduct.Text, qty, price.ToString("0.00"), total.ToString("0.00"))

            CalculateSubTotal()
            ' Clear fields for new entry
            txtProduct.Clear()
            txtItemCode.Clear()
            txtQty.Clear()
            txtPrice.Clear()
            txtTotalPrice.Clear()

            ' Focus back to Product search
            txtProduct.Focus()
        End If
    End Sub
    Private Sub txtPrice_KeyDown_1(sender As Object, e As KeyEventArgs) Handles txtPrice.KeyDown
        If e.KeyCode = Keys.Enter Then
            ' Prevent beep sound
            e.SuppressKeyPress = True

            ' Validate inputs
            If txtProduct.Text = "" Or txtItemCode.Text = "" Or txtQty.Text = "" Or txtPrice.Text = "" Then
                MessageBox.Show("Please fill in all fields!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Dim qty As Integer
            Dim price As Decimal
            Dim total As Decimal

            ' Ensure values are valid numbers
            If Not Integer.TryParse(txtQty.Text, qty) OrElse Not Decimal.TryParse(txtPrice.Text, price) Then
                MessageBox.Show("Invalid quantity or price!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            total = qty * price ' Calculate total price

            ' Add data to DataGridView
            DataGridView1.Rows.Add(txtItemCode.Text, txtProduct.Text, qty, price.ToString("0.00"), total.ToString("0.00"))

            CalculateSubTotal()
            ' Clear fields for new entry
            txtProduct.Clear()
            txtItemCode.Clear()
            txtQty.Clear()
            txtPrice.Clear()
            txtTotalPrice.Clear()

            ' Focus back to Product search
            txtProduct.Focus()
        End If
    End Sub
    Private Sub CalculateSubTotal()
        Dim subTotal As Decimal = 0

        ' Loop through DataGridView rows and sum the Total column
        For Each row As DataGridViewRow In DataGridView1.Rows
            If Not row.IsNewRow Then
                subTotal += Convert.ToDecimal(row.Cells("Total").Value)
            End If
        Next

        ' Display subtotal in txtSubTotal1
        txtSubTotal1.Text = subTotal.ToString("0.00") ' Format to 2 decimal places
        txtSubTotal2.Text = subTotal.ToString("0.00") ' Format to 2 decimal places
    End Sub

    Private Sub CalculateTotalDue()
        Dim subTotal As Decimal
        Dim discount As Decimal
        Dim totalDue As Decimal

        ' Ensure valid numeric values
        If Not Decimal.TryParse(txtSubTotal2.Text, subTotal) Then subTotal = 0
        If Not Decimal.TryParse(txtDiscount.Text, discount) Then discount = 0

        ' Calculate total due
        totalDue = subTotal - discount

        ' Ensure total due is not negative
        If totalDue < 0 Then totalDue = 0

        ' Display the result in txtTotalDue
        txtTotalDue.Text = totalDue.ToString("0.00") ' Format to 2 decimal places
    End Sub

    Private Sub CalculateChange()
        Dim totalDue As Decimal
        Dim amountReceived As Decimal
        Dim change As Decimal

        ' Ensure valid numeric values
        If Not Decimal.TryParse(txtTotalDue.Text, totalDue) Then totalDue = 0
        If Not Decimal.TryParse(txtAmountReceived.Text, amountReceived) Then amountReceived = 0

        ' Calculate change
        change = amountReceived - totalDue

        ' Ensure change is not negative (if payment is insufficient)
        If change < 0 Then
            txtChange.Text = "0.00"
        Else
            txtChange.Text = change.ToString("0.00") ' Format to 2 decimal places
        End If
    End Sub


    Private WithEvents PD As New PrintDocument()
    Private PPD As New PrintPreviewDialog()
    Private receiptText As String

    Private Function CenterText(text As String, width As Integer) As String
        text = text.Trim() ' Remove any extra spaces
        If text.Length >= width Then Return text ' Return as is if longer

        Dim padding As Integer = (width - text.Length) \ 2
        Return New String(" "c, padding) & text & New String(" "c, padding)
    End Function


    Private Function AlignLeftRight(leftText As String, rightText As String, width As Integer) As String
        Dim space As Integer = width - leftText.Length - rightText.Length
        If space < 1 Then space = 1 ' Ensure at least 1 space
        Return leftText & New String(" "c, space) & rightText
    End Function

    Private Function AlignItemRow(product As String, qty As String, total As String, width As Integer) As String
        Dim qtyPadding As Integer = 8  ' Adjust space between Quantity and Total
        Dim formattedText As String = product.PadRight(14).Substring(0, 14) & qty.PadLeft(qtyPadding) & total.PadLeft(12)
        Return formattedText
    End Function

    Private Sub GenerateReceiptText()
        Dim sb As New System.Text.StringBuilder()
        Dim lineWidth As Integer = 32 ' Adjust based on your thermal printer's width
        Dim address As Integer = 20
        Dim buk As Integer = 15
        Dim contact As Integer = 20
        Dim ps As Integer = 20
        Dim ps1 As Integer = 15

        ' Centered Header
        sb.AppendLine(CenterText("*** PS HARDWARE ***", ps))
        sb.AppendLine(CenterText("P-4b Batangan, Valencia City", address))
        sb.AppendLine(CenterText("Bukidnon, 8709", buk))
        sb.AppendLine(CenterText("Contact #: 09989851259", contact))
        sb.AppendLine(CenterText("Email: egagamaopscyllar@gmail.com", lineWidth))
        sb.AppendLine(CenterText("Date: " & DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), lineWidth))
        sb.AppendLine(New String("-"c, lineWidth)) ' Divider

        ' Centered Table Headers
        sb.AppendLine(CenterText("Item           Qty        Total", lineWidth))
        sb.AppendLine(New String("-"c, lineWidth))

        ' Loop through DataGridView items and align properly
        For Each row As DataGridViewRow In DataGridView1.Rows
            If Not row.IsNewRow Then
                Dim item As String = row.Cells("Product").Value.ToString()
                Dim qty As String = row.Cells("Quantity").Value.ToString()
                Dim total As String = row.Cells("Total").Value.ToString()

                sb.AppendLine(AlignItemRow(item, qty, total, lineWidth))
            End If
        Next

        ' Footer details
        sb.AppendLine(New String("-"c, lineWidth))
        sb.AppendLine(AlignLeftRight("Subtotal:", txtSubTotal1.Text & " PHP", lineWidth))
        sb.AppendLine(AlignLeftRight("Discount:", txtDiscount.Text & " PHP", lineWidth))
        sb.AppendLine(AlignLeftRight("Total Due:", txtTotalDue.Text & " PHP", lineWidth))
        sb.AppendLine(AlignLeftRight("Cash:", txtAmountReceived.Text & " PHP", lineWidth))
        sb.AppendLine(AlignLeftRight("Change:", txtChange.Text & " PHP", lineWidth))
        sb.AppendLine(New String("-"c, lineWidth)) ' Divider

        ' Centered Footer Message
        sb.AppendLine(CenterText("PS HARDWARE", ps1))
        sb.AppendLine(CenterText("THANK YOU! COME AGAIN!", ps))
        sb.AppendLine(CenterText("please come again!", ps))

        receiptText = sb.ToString()
    End Sub



    Private Sub PD_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PD.PrintPage
        Dim font As New Font("Courier New", 10, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)
        Dim paperWidth As Integer = 200 ' Adjust for your thermal printer
        Dim leftMargin As Integer = 50 ' Adjust this value to move text to the right
        Dim startX As Integer = 10 + leftMargin ' Added left margin
        Dim startY As Integer = 10
        Dim lineSpacing As Integer = 20

        Dim lines As String() = receiptText.Split(Environment.NewLine)
        For i As Integer = 0 To lines.Length - 1
            Dim textWidth As Integer = e.Graphics.MeasureString(lines(i), font).Width
            Dim xPos As Integer = startX + (paperWidth - textWidth) \ 2 ' Center text with margin
            e.Graphics.DrawString(lines(i), font, brush, xPos, startY + (i * lineSpacing))
        Next
    End Sub

    Private Function ValidateDecimal(input As String) As Decimal
        Dim value As Decimal
        If Decimal.TryParse(input, value) Then
            Return value
        Else
            Return 0 ' Default to 0 if input is invalid
        End If
    End Function

    Private Function GenerateInvoiceNumber() As String
        Dim newInvoiceNo As String = ""
        Try
            Using conn As New MySqlConnection("server=127.0.0.1; user=root; password=; database=dbpos;")
                conn.Open()

                ' Get current autostart value without updating it
                Dim query As String = "SELECT autostart FROM tblautonumber WHERE autocode = 'INV'"
                Dim cmd As New MySqlCommand(query, conn)
                Dim autostart As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                ' Generate invoice number
                newInvoiceNo = "INV-" & autostart.ToString("D4")
            End Using
        Catch ex As Exception
            MessageBox.Show("Error generating invoice number: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return newInvoiceNo
    End Function



    Private Sub SaveTransaction()
        Try
            Dim invoiceNo As String = GenerateInvoiceNumber() ' Generate unique invoice number

            ' Validate textboxes to prevent empty or incorrect formats
            Dim subTotal As Decimal = If(IsNumeric(txtSubTotal1.Text), Convert.ToDecimal(txtSubTotal1.Text), 0)
            Dim discount As Decimal = If(IsNumeric(txtDiscount.Text), Convert.ToDecimal(txtDiscount.Text), 0)
            Dim totalDue As Decimal = If(IsNumeric(txtTotalDue.Text), Convert.ToDecimal(txtTotalDue.Text), 0)
            Dim cash As Decimal = If(IsNumeric(txtAmountReceived.Text), Convert.ToDecimal(txtAmountReceived.Text), 0)
            Dim changeAmount As Decimal = If(IsNumeric(txtChange.Text), Convert.ToDecimal(txtChange.Text), 0)

            Using conn As New MySqlConnection("server=127.0.0.1; user=root; password=; database=dbpos;")
                conn.Open()
                Dim transaction As MySqlTransaction = conn.BeginTransaction()

                Try
                    ' Step 1: Insert transaction in tblTransaction
                    Dim queryTrans As String = "INSERT INTO tblTransaction (InvoiceNo, Date, SubTotal, Discount, TotalDue, Cash, ChangeAmount) " &
                                           "VALUES (@InvoiceNo, @Date, @SubTotal, @Discount, @TotalDue, @Cash, @ChangeAmount)"

                    Using cmd As New MySqlCommand(queryTrans, conn, transaction)
                        cmd.Parameters.AddWithValue("@InvoiceNo", invoiceNo)
                        cmd.Parameters.AddWithValue("@Date", DateTime.Now)
                        cmd.Parameters.AddWithValue("@SubTotal", subTotal)
                        cmd.Parameters.AddWithValue("@Discount", discount)
                        cmd.Parameters.AddWithValue("@TotalDue", totalDue)
                        cmd.Parameters.AddWithValue("@Cash", cash)
                        cmd.Parameters.AddWithValue("@ChangeAmount", changeAmount)

                        cmd.ExecuteNonQuery()
                    End Using

                    ' Step 2: Insert each item into tblTransactionDetails (Including UnitPrice and SellingPrice)
                    For Each row As DataGridViewRow In DataGridView1.Rows
                        If Not row.IsNewRow Then
                            Dim product As String = row.Cells("Product").Value.ToString()
                            Dim qty As Integer = Convert.ToInt32(row.Cells("Quantity").Value)
                            Dim price As Decimal = Convert.ToDecimal(row.Cells("Price").Value)
                            Dim total As Decimal = Convert.ToDecimal(row.Cells("Total").Value)

                            ' Fetch UnitPrice and SellingPrice from tblItems
                            Dim unitPrice As Decimal = 0
                            Dim sellingPrice As Decimal = 0
                            Dim queryFetchPrice As String = "SELECT UnitPrice, SellingPrice FROM tblItems WHERE ItemName = @Product"

                            Using cmdFetch As New MySqlCommand(queryFetchPrice, conn, transaction)
                                cmdFetch.Parameters.AddWithValue("@Product", product)
                                Using reader As MySqlDataReader = cmdFetch.ExecuteReader()
                                    If reader.Read() Then
                                        unitPrice = Convert.ToDecimal(reader("UnitPrice"))
                                        sellingPrice = Convert.ToDecimal(reader("SellingPrice"))
                                    End If
                                End Using
                            End Using

                            ' Insert into tblTransactionDetails
                            Dim queryDetails As String = "INSERT INTO tblTransactionDetails (InvoiceNo, Product, Quantity, UnitPrice, SellingPrice, Total) " &
                             "VALUES (@InvoiceNo, @Product, @Quantity, @UnitPrice, @SellingPrice, @Total)"

                            Using cmd As New MySqlCommand(queryDetails, conn, transaction)
                                cmd.Parameters.AddWithValue("@InvoiceNo", invoiceNo)
                                cmd.Parameters.AddWithValue("@Product", product)
                                cmd.Parameters.AddWithValue("@Quantity", qty)
                                cmd.Parameters.AddWithValue("@UnitPrice", unitPrice)
                                cmd.Parameters.AddWithValue("@SellingPrice", sellingPrice)
                                cmd.Parameters.AddWithValue("@Total", total) ' Make sure this value is calculated correctly

                                cmd.ExecuteNonQuery()
                            End Using


                            ' Step 3: Deduct the quantity from tblItems
                            Dim queryStock As String = "UPDATE tblItems SET Qty = Qty - @Quantity WHERE ItemName = @Product"

                            Using cmd As New MySqlCommand(queryStock, conn, transaction)
                                cmd.Parameters.AddWithValue("@Quantity", qty)
                                cmd.Parameters.AddWithValue("@Product", product)

                                cmd.ExecuteNonQuery()
                            End Using
                        End If
                    Next

                    ' Step 4: Update tblautonumber (Increment invoice number)
                    Dim queryUpdateAutoNo As String = "UPDATE tblautonumber SET autostart = autostart + autoinc WHERE autocode = 'INV'"

                    Using cmd As New MySqlCommand(queryUpdateAutoNo, conn, transaction)
                        cmd.ExecuteNonQuery()
                    End Using

                    transaction.Commit() ' Save everything to the database

                    MessageBox.Show("Transaction saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Catch ex As Exception
                    transaction.Rollback() ' Rollback if there is an error
                    MessageBox.Show("Error saving transaction: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using

        Catch ex As Exception
            MessageBox.Show("Critical error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub chckboxDiscount_CheckedChanged(sender As Object, e As EventArgs) Handles chckboxDiscount.CheckedChanged

        If chckboxDiscount.Checked Then
            txtDiscount.ReadOnly = False
        Else
            txtDiscount.ReadOnly = True
        End If
    End Sub

    Private Sub chckboxWholesale_CheckedChanged(sender As Object, e As EventArgs) Handles chckboxWholesale.CheckedChanged

        If chckboxWholesale.Checked Then
            txtPrice.ReadOnly = False
        Else
            txtPrice.ReadOnly = True
        End If
    End Sub






    Private Sub txtQty_TextChanged(sender As Object, e As EventArgs) Handles txtQty.TextChanged
        CalculateTotalPrice()
    End Sub

    Private Sub txtPrice_TextChanged(sender As Object, e As EventArgs) Handles txtPrice.TextChanged
        CalculateTotalPrice()
    End Sub

    Private Sub txtSubTotal2_TextChanged(sender As Object, e As EventArgs) Handles txtSubTotal2.TextChanged
        CalculateTotalDue()
    End Sub

    Private Sub txtDiscount_TextChanged(sender As Object, e As EventArgs) Handles txtDiscount.TextChanged
        CalculateTotalDue()
    End Sub

    Private Sub txtAmountReceived_TextChanged(sender As Object, e As EventArgs) Handles txtAmountReceived.TextChanged
        CalculateChange()
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnprint.Click

        If String.IsNullOrWhiteSpace(txtAmountReceived.Text) Then
            MessageBox.Show("Please enter the amount received.", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtAmountReceived.Focus() ' Set focus to txtAmountReceived
            Exit Sub ' Stop further execution
        End If

        GenerateReceiptText() ' Generate receipt content

        ' Configure and Show Print Preview
        Try
            PPD.Document = PD
            PPD.ShowDialog() ' Show preview before printing
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Print Preview Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        ' Clear all rows from DataGridView
        DataGridView1.Rows.Clear()

        ' Reset transaction fields
        txtSubTotal1.Text = "0.00"
        txtDiscount.Text = "0.00"
        txtTotalDue.Text = "0.00"
        txtAmountReceived.Text = ""
        txtChange.Text = "0.00"

        ' Set focus back to product search
        txtProduct.Focus()

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        SaveTransaction() ' Pass the generated invoice number
    End Sub


End Class