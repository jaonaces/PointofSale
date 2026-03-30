<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPOS
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        DataGridView1 = New DataGridView()
        txtProduct = New TextBox()
        txtQty = New TextBox()
        txtItemCode = New TextBox()
        txtTotalPrice = New TextBox()
        txtPrice = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        txtSubTotal1 = New TextBox()
        Label7 = New Label()
        Panel1 = New Panel()
        Label12 = New Label()
        Label11 = New Label()
        Label10 = New Label()
        Label9 = New Label()
        Label8 = New Label()
        txtChange = New TextBox()
        txtAmountReceived = New TextBox()
        txtTotalDue = New TextBox()
        txtDiscount = New TextBox()
        txtSubTotal2 = New TextBox()
        Label13 = New Label()
        Label14 = New Label()
        lbTime = New Label()
        lbDate = New Label()
        Timer1 = New Timer(components)
        btnprint = New Button()
        Button3 = New Button()
        Label6 = New Label()
        btnNew = New Button()
        txtStocks = New TextBox()
        Label15 = New Label()
        Panel2 = New Panel()
        chckboxWholesale = New CheckBox()
        chckboxDiscount = New CheckBox()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(39, 182)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(762, 266)
        DataGridView1.TabIndex = 0
        ' 
        ' txtProduct
        ' 
        txtProduct.AutoCompleteMode = AutoCompleteMode.Suggest
        txtProduct.Location = New Point(108, 140)
        txtProduct.Name = "txtProduct"
        txtProduct.Size = New Size(362, 27)
        txtProduct.TabIndex = 1
        ' 
        ' txtQty
        ' 
        txtQty.Location = New Point(108, 206)
        txtQty.Name = "txtQty"
        txtQty.Size = New Size(140, 27)
        txtQty.TabIndex = 2
        ' 
        ' txtItemCode
        ' 
        txtItemCode.Location = New Point(657, 140)
        txtItemCode.Name = "txtItemCode"
        txtItemCode.ReadOnly = True
        txtItemCode.Size = New Size(174, 27)
        txtItemCode.TabIndex = 3
        ' 
        ' txtTotalPrice
        ' 
        txtTotalPrice.Location = New Point(657, 206)
        txtTotalPrice.Name = "txtTotalPrice"
        txtTotalPrice.ReadOnly = True
        txtTotalPrice.Size = New Size(174, 27)
        txtTotalPrice.TabIndex = 4
        ' 
        ' txtPrice
        ' 
        txtPrice.Location = New Point(323, 206)
        txtPrice.Name = "txtPrice"
        txtPrice.ReadOnly = True
        txtPrice.Size = New Size(140, 27)
        txtPrice.TabIndex = 5
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        Label1.Location = New Point(39, 143)
        Label1.Name = "Label1"
        Label1.Size = New Size(67, 20)
        Label1.TabIndex = 6
        Label1.Text = "Product:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        Label2.Location = New Point(570, 147)
        Label2.Name = "Label2"
        Label2.Size = New Size(82, 20)
        Label2.TabIndex = 7
        Label2.Text = "Item Code:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        Label3.Location = New Point(67, 213)
        Label3.Name = "Label3"
        Label3.Size = New Size(37, 20)
        Label3.TabIndex = 8
        Label3.Text = "Qty:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        Label4.Location = New Point(273, 213)
        Label4.Name = "Label4"
        Label4.Size = New Size(47, 20)
        Label4.TabIndex = 9
        Label4.Text = "Price:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        Label5.Location = New Point(570, 213)
        Label5.Name = "Label5"
        Label5.Size = New Size(84, 20)
        Label5.TabIndex = 10
        Label5.Text = "Total Price:"
        ' 
        ' txtSubTotal1
        ' 
        txtSubTotal1.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtSubTotal1.Location = New Point(514, 561)
        txtSubTotal1.Multiline = True
        txtSubTotal1.Name = "txtSubTotal1"
        txtSubTotal1.ReadOnly = True
        txtSubTotal1.Size = New Size(317, 57)
        txtSubTotal1.TabIndex = 14
        txtSubTotal1.Text = "0.00"
        txtSubTotal1.TextAlign = HorizontalAlignment.Right
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(325, 571)
        Label7.Name = "Label7"
        Label7.Size = New Size(183, 41)
        Label7.TabIndex = 15
        Label7.Text = "SUB TOTAL:"
        ' 
        ' Panel1
        ' 
        Panel1.BorderStyle = BorderStyle.FixedSingle
        Panel1.Controls.Add(Label12)
        Panel1.Controls.Add(Label11)
        Panel1.Controls.Add(Label10)
        Panel1.Controls.Add(Label9)
        Panel1.Controls.Add(Label8)
        Panel1.Controls.Add(txtChange)
        Panel1.Controls.Add(txtAmountReceived)
        Panel1.Controls.Add(txtTotalDue)
        Panel1.Controls.Add(txtDiscount)
        Panel1.Controls.Add(txtSubTotal2)
        Panel1.Location = New Point(869, 106)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(471, 533)
        Panel1.TabIndex = 17
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Segoe UI", 18F, FontStyle.Bold)
        Label12.Location = New Point(89, 443)
        Label12.Name = "Label12"
        Label12.Size = New Size(132, 41)
        Label12.TabIndex = 9
        Label12.Text = "Change:"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label11.Location = New Point(13, 352)
        Label11.Name = "Label11"
        Label11.Size = New Size(208, 31)
        Label11.TabIndex = 8
        Label11.Text = "Amount Received:"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        Label10.Location = New Point(53, 178)
        Label10.Name = "Label10"
        Label10.Size = New Size(78, 20)
        Label10.TabIndex = 7
        Label10.Text = "Total Due:"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        Label9.Location = New Point(53, 125)
        Label9.Name = "Label9"
        Label9.Size = New Size(73, 20)
        Label9.TabIndex = 6
        Label9.Text = "Discount:"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        Label8.Location = New Point(53, 66)
        Label8.Name = "Label8"
        Label8.Size = New Size(76, 20)
        Label8.TabIndex = 5
        Label8.Text = "Sub Total:"
        ' 
        ' txtChange
        ' 
        txtChange.Font = New Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtChange.Location = New Point(242, 429)
        txtChange.Multiline = True
        txtChange.Name = "txtChange"
        txtChange.ReadOnly = True
        txtChange.Size = New Size(206, 55)
        txtChange.TabIndex = 4
        txtChange.Text = "0.00"
        txtChange.TextAlign = HorizontalAlignment.Right
        ' 
        ' txtAmountReceived
        ' 
        txtAmountReceived.Font = New Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtAmountReceived.Location = New Point(242, 331)
        txtAmountReceived.Multiline = True
        txtAmountReceived.Name = "txtAmountReceived"
        txtAmountReceived.PlaceholderText = "0.00"
        txtAmountReceived.Size = New Size(206, 52)
        txtAmountReceived.TabIndex = 3
        txtAmountReceived.TextAlign = HorizontalAlignment.Right
        ' 
        ' txtTotalDue
        ' 
        txtTotalDue.Location = New Point(242, 171)
        txtTotalDue.Name = "txtTotalDue"
        txtTotalDue.ReadOnly = True
        txtTotalDue.Size = New Size(206, 27)
        txtTotalDue.TabIndex = 2
        txtTotalDue.Text = "0.00"
        txtTotalDue.TextAlign = HorizontalAlignment.Right
        ' 
        ' txtDiscount
        ' 
        txtDiscount.Location = New Point(242, 118)
        txtDiscount.Name = "txtDiscount"
        txtDiscount.PlaceholderText = "0.00"
        txtDiscount.ReadOnly = True
        txtDiscount.Size = New Size(206, 27)
        txtDiscount.TabIndex = 1
        txtDiscount.TextAlign = HorizontalAlignment.Right
        ' 
        ' txtSubTotal2
        ' 
        txtSubTotal2.Location = New Point(242, 59)
        txtSubTotal2.Name = "txtSubTotal2"
        txtSubTotal2.ReadOnly = True
        txtSubTotal2.Size = New Size(206, 27)
        txtSubTotal2.TabIndex = 0
        txtSubTotal2.Text = "0.00"
        txtSubTotal2.TextAlign = HorizontalAlignment.Right
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        Label13.Location = New Point(449, 662)
        Label13.Name = "Label13"
        Label13.Size = New Size(59, 28)
        Label13.TabIndex = 18
        Label13.Text = "Date:"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        Label14.Location = New Point(696, 662)
        Label14.Name = "Label14"
        Label14.Size = New Size(62, 28)
        Label14.TabIndex = 19
        Label14.Text = "Time:"
        ' 
        ' lbTime
        ' 
        lbTime.AutoSize = True
        lbTime.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        lbTime.Location = New Point(750, 662)
        lbTime.Name = "lbTime"
        lbTime.Size = New Size(100, 28)
        lbTime.TabIndex = 20
        lbTime.Text = "hh:mm:ss"
        ' 
        ' lbDate
        ' 
        lbDate.AutoSize = True
        lbDate.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        lbDate.Location = New Point(505, 662)
        lbDate.Name = "lbDate"
        lbDate.Size = New Size(128, 28)
        lbDate.TabIndex = 21
        lbDate.Text = "mm/dd/yyyy"
        ' 
        ' Timer1
        ' 
        Timer1.Interval = 1000
        ' 
        ' btnprint
        ' 
        btnprint.BackColor = Color.IndianRed
        btnprint.Location = New Point(1164, 645)
        btnprint.Name = "btnprint"
        btnprint.Size = New Size(176, 45)
        btnprint.TabIndex = 22
        btnprint.Text = "PRINT"
        btnprint.UseVisualStyleBackColor = False
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.Green
        Button3.Location = New Point(959, 645)
        Button3.Name = "Button3"
        Button3.Size = New Size(176, 45)
        Button3.TabIndex = 23
        Button3.Text = "SAVE"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Stencil", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(544, 37)
        Label6.Name = "Label6"
        Label6.Size = New Size(306, 47)
        Label6.TabIndex = 24
        Label6.Text = "PS HARDWARE"
        ' 
        ' btnNew
        ' 
        btnNew.BackColor = Color.PowderBlue
        btnNew.Location = New Point(959, 706)
        btnNew.Name = "btnNew"
        btnNew.Size = New Size(176, 45)
        btnNew.TabIndex = 25
        btnNew.Text = "New Transaction"
        btnNew.UseVisualStyleBackColor = False
        ' 
        ' txtStocks
        ' 
        txtStocks.Location = New Point(76, 132)
        txtStocks.Name = "txtStocks"
        txtStocks.ReadOnly = True
        txtStocks.Size = New Size(140, 27)
        txtStocks.TabIndex = 26
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        Label15.Location = New Point(18, 135)
        Label15.Name = "Label15"
        Label15.Size = New Size(56, 20)
        Label15.TabIndex = 27
        Label15.Text = "Stocks:"
        ' 
        ' Panel2
        ' 
        Panel2.BorderStyle = BorderStyle.FixedSingle
        Panel2.Controls.Add(chckboxDiscount)
        Panel2.Controls.Add(chckboxWholesale)
        Panel2.Controls.Add(Label15)
        Panel2.Controls.Add(txtStocks)
        Panel2.Controls.Add(DataGridView1)
        Panel2.Location = New Point(31, 106)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(819, 533)
        Panel2.TabIndex = 28
        ' 
        ' chckboxWholesale
        ' 
        chckboxWholesale.AutoSize = True
        chckboxWholesale.Location = New Point(39, 467)
        chckboxWholesale.Name = "chckboxWholesale"
        chckboxWholesale.Size = New Size(100, 24)
        chckboxWholesale.TabIndex = 28
        chckboxWholesale.Text = "Wholesale"
        chckboxWholesale.UseVisualStyleBackColor = True
        ' 
        ' chckboxDiscount
        ' 
        chckboxDiscount.AutoSize = True
        chckboxDiscount.Location = New Point(39, 497)
        chckboxDiscount.Name = "chckboxDiscount"
        chckboxDiscount.Size = New Size(89, 24)
        chckboxDiscount.TabIndex = 29
        chckboxDiscount.Text = "Discount"
        chckboxDiscount.UseVisualStyleBackColor = True
        ' 
        ' frmPOS
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1413, 825)
        Controls.Add(btnNew)
        Controls.Add(Label6)
        Controls.Add(Button3)
        Controls.Add(btnprint)
        Controls.Add(lbDate)
        Controls.Add(lbTime)
        Controls.Add(Label14)
        Controls.Add(Label13)
        Controls.Add(Panel1)
        Controls.Add(Label7)
        Controls.Add(txtSubTotal1)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txtPrice)
        Controls.Add(txtTotalPrice)
        Controls.Add(txtItemCode)
        Controls.Add(txtQty)
        Controls.Add(txtProduct)
        Controls.Add(Panel2)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmPOS"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmPOS"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents txtProduct As TextBox
    Friend WithEvents txtQty As TextBox
    Friend WithEvents txtItemCode As TextBox
    Friend WithEvents txtTotalPrice As TextBox
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtSubTotal1 As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label12 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents txtChange As TextBox
    Friend WithEvents txtAmountReceived As TextBox
    Friend WithEvents txtTotalDue As TextBox
    Friend WithEvents txtDiscount As TextBox
    Friend WithEvents txtSubTotal2 As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents lbTime As Label
    Friend WithEvents lbDate As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents btnprint As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents btnNew As Button
    Friend WithEvents txtStocks As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents chckboxDiscount As CheckBox
    Friend WithEvents chckboxWholesale As CheckBox
End Class
