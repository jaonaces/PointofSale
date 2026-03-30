<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmUpdateStocks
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
        Button1 = New Button()
        Label8 = New Label()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        txtUnitPrice = New TextBox()
        txtSellingPrice = New TextBox()
        txtCategory = New TextBox()
        txtQty = New TextBox()
        txtItemName = New TextBox()
        txtDescription = New TextBox()
        Label1 = New Label()
        txtItemCode = New TextBox()
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.Green
        Button1.Location = New Point(284, 436)
        Button1.Name = "Button1"
        Button1.Size = New Size(238, 51)
        Button1.TabIndex = 31
        Button1.Text = "UPDATE"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        Label8.Location = New Point(517, 353)
        Label8.Name = "Label8"
        Label8.Size = New Size(93, 20)
        Label8.TabIndex = 30
        Label8.Text = "Selling Price"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        Label7.Location = New Point(206, 353)
        Label7.Name = "Label7"
        Label7.Size = New Size(76, 20)
        Label7.TabIndex = 29
        Label7.Text = "Unit Price"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        Label6.Location = New Point(530, 281)
        Label6.Name = "Label6"
        Label6.Size = New Size(68, 20)
        Label6.TabIndex = 28
        Label6.Text = "Quantity"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        Label5.Location = New Point(206, 281)
        Label5.Name = "Label5"
        Label5.Size = New Size(72, 20)
        Label5.TabIndex = 27
        Label5.Text = "Category"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        Label4.Location = New Point(517, 213)
        Label4.Name = "Label4"
        Label4.Size = New Size(87, 20)
        Label4.TabIndex = 26
        Label4.Text = "Description"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        Label3.Location = New Point(206, 213)
        Label3.Name = "Label3"
        Label3.Size = New Size(84, 20)
        Label3.TabIndex = 25
        Label3.Text = "Item Name"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        Label2.Location = New Point(366, 141)
        Label2.Name = "Label2"
        Label2.Size = New Size(78, 20)
        Label2.TabIndex = 24
        Label2.Text = "Item Code"
        ' 
        ' txtUnitPrice
        ' 
        txtUnitPrice.Location = New Point(134, 376)
        txtUnitPrice.Name = "txtUnitPrice"
        txtUnitPrice.Size = New Size(226, 27)
        txtUnitPrice.TabIndex = 5
        ' 
        ' txtSellingPrice
        ' 
        txtSellingPrice.Location = New Point(440, 376)
        txtSellingPrice.Name = "txtSellingPrice"
        txtSellingPrice.Size = New Size(226, 27)
        txtSellingPrice.TabIndex = 6
        ' 
        ' txtCategory
        ' 
        txtCategory.Location = New Point(134, 304)
        txtCategory.Name = "txtCategory"
        txtCategory.Size = New Size(226, 27)
        txtCategory.TabIndex = 3
        ' 
        ' txtQty
        ' 
        txtQty.Location = New Point(440, 304)
        txtQty.Name = "txtQty"
        txtQty.Size = New Size(226, 27)
        txtQty.TabIndex = 4
        ' 
        ' txtItemName
        ' 
        txtItemName.Location = New Point(134, 236)
        txtItemName.Name = "txtItemName"
        txtItemName.Size = New Size(226, 27)
        txtItemName.TabIndex = 1
        ' 
        ' txtDescription
        ' 
        txtDescription.Location = New Point(440, 236)
        txtDescription.Name = "txtDescription"
        txtDescription.Size = New Size(226, 27)
        txtDescription.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(300, 58)
        Label1.Name = "Label1"
        Label1.Size = New Size(261, 54)
        Label1.TabIndex = 17
        Label1.Text = "Update Item"
        ' 
        ' txtItemCode
        ' 
        txtItemCode.Location = New Point(284, 164)
        txtItemCode.Name = "txtItemCode"
        txtItemCode.ReadOnly = True
        txtItemCode.Size = New Size(226, 27)
        txtItemCode.TabIndex = 16
        ' 
        ' frmUpdateStocks
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(867, 554)
        Controls.Add(Button1)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(txtUnitPrice)
        Controls.Add(txtSellingPrice)
        Controls.Add(txtCategory)
        Controls.Add(txtQty)
        Controls.Add(txtItemName)
        Controls.Add(txtDescription)
        Controls.Add(Label1)
        Controls.Add(txtItemCode)
        Name = "frmUpdateStocks"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmUpdateStocks"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtUnitPrice As TextBox
    Friend WithEvents txtSellingPrice As TextBox
    Friend WithEvents txtCategory As TextBox
    Friend WithEvents txtQty As TextBox
    Friend WithEvents txtItemName As TextBox
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtItemCode As TextBox
End Class
