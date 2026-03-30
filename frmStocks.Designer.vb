<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmStocks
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
        DataGridView1 = New DataGridView()
        Button1 = New Button()
        txtSearchItem = New TextBox()
        Button2 = New Button()
        Button3 = New Button()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(136, 88)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.ReadOnly = True
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(1130, 500)
        DataGridView1.TabIndex = 0
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.Green
        Button1.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Button1.Location = New Point(136, 612)
        Button1.Name = "Button1"
        Button1.Size = New Size(210, 64)
        Button1.TabIndex = 1
        Button1.Text = "New Stocks"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' txtSearchItem
        ' 
        txtSearchItem.Location = New Point(136, 55)
        txtSearchItem.Name = "txtSearchItem"
        txtSearchItem.PlaceholderText = "Search Item..."
        txtSearchItem.Size = New Size(484, 27)
        txtSearchItem.TabIndex = 2
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.DarkKhaki
        Button2.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Button2.Location = New Point(364, 612)
        Button2.Name = "Button2"
        Button2.Size = New Size(210, 64)
        Button2.TabIndex = 3
        Button2.Text = "Reload"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.Crimson
        Button3.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Button3.Location = New Point(599, 612)
        Button3.Name = "Button3"
        Button3.Size = New Size(210, 64)
        Button3.TabIndex = 4
        Button3.Text = "Delete"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' frmStocks
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1368, 688)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(txtSearchItem)
        Controls.Add(Button1)
        Controls.Add(DataGridView1)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmStocks"
        Text = "frmStocks"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Button1 As Button
    Friend WithEvents txtSearchItem As TextBox
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
End Class
