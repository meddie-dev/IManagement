Partial Class ItemsForm
    Inherits System.Windows.Forms.Form

    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    Friend WithEvents dgvItems As DataGridView
    Friend WithEvents btnSave As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnArchive As Button
    Friend WithEvents btnExport As Button
    Friend WithEvents lblId As Label
    Friend WithEvents lblName As Label
    Friend WithEvents lblStock As Label
    Friend WithEvents lblReorder As Label
    Friend WithEvents lblCategoryId As Label
    Friend WithEvents lblDateAdded As Label
    Friend WithEvents lblPrice As Label
    Friend WithEvents txtId As TextBox
    Friend WithEvents txtName As TextBox
    Friend WithEvents txtStock As TextBox
    Friend WithEvents txtReorder As TextBox
    Friend WithEvents txtCategoryId As TextBox
    Friend WithEvents txtDateAdded As TextBox
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents panelInput As Panel

    Private Sub InitializeComponent()
        dgvItems = New DataGridView()
        btnSave = New Button()
        btnClear = New Button()
        btnArchive = New Button()
        btnExport = New Button()
        lblId = New Label()
        txtId = New TextBox()
        lblName = New Label()
        txtName = New TextBox()
        lblStock = New Label()
        txtStock = New TextBox()
        lblReorder = New Label()
        txtReorder = New TextBox()
        lblCategoryId = New Label()
        txtCategoryId = New TextBox()
        lblDateAdded = New Label()
        txtDateAdded = New TextBox()
        lblPrice = New Label()
        txtPrice = New TextBox()
        panelInput = New Panel()
        CType(dgvItems, ComponentModel.ISupportInitialize).BeginInit()
        panelInput.SuspendLayout()
        SuspendLayout()
        ' 
        ' dgvItems
        ' 
        dgvItems.AllowUserToAddRows = False
        dgvItems.AllowUserToDeleteRows = False
        dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvItems.BackgroundColor = Color.White
        dgvItems.ColumnHeadersHeight = 30
        dgvItems.Font = New Font("Segoe UI", 9F)
        dgvItems.GridColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        dgvItems.Location = New Point(10, 10)
        dgvItems.MultiSelect = False
        dgvItems.Name = "dgvItems"
        dgvItems.ReadOnly = True
        dgvItems.RowHeadersWidth = 50
        dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvItems.Size = New Size(912, 360)
        dgvItems.TabIndex = 0
        ' 
        ' btnSave
        ' 
        btnSave.BackColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        btnSave.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(100), CByte(195))
        btnSave.FlatStyle = FlatStyle.Flat
        btnSave.Font = New Font("Segoe UI", 9.0F)
        btnSave.ForeColor = Color.White
        btnSave.Location = New Point(154, 476)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(140, 32)
        btnSave.TabIndex = 12
        btnSave.Text = "Save Item"
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.FromArgb(CByte(220), CByte(220), CByte(220))
        btnClear.FlatAppearance.BorderColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        btnClear.FlatStyle = FlatStyle.Flat
        btnClear.Font = New Font("Segoe UI", 9.0F)
        btnClear.ForeColor = Color.Black
        btnClear.Location = New Point(304, 476)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(140, 32)
        btnClear.TabIndex = 13
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnArchive
        ' 
        btnArchive.BackColor = Color.FromArgb(CByte(220), CByte(53), CByte(69))
        btnArchive.FlatAppearance.BorderColor = Color.FromArgb(CByte(200), CByte(40), CByte(60))
        btnArchive.FlatStyle = FlatStyle.Flat
        btnArchive.Font = New Font("Segoe UI", 9.0F)
        btnArchive.ForeColor = Color.White
        btnArchive.Location = New Point(454, 476)
        btnArchive.Name = "btnArchive"
        btnArchive.Size = New Size(140, 32)
        btnArchive.TabIndex = 14
        btnArchive.Text = "Archive Item"
        btnArchive.UseVisualStyleBackColor = False
        ' 
        ' btnExport
        ' 
        btnExport.BackColor = Color.FromArgb(CByte(40), CByte(167), CByte(69))
        btnExport.FlatAppearance.BorderColor = Color.FromArgb(CByte(20), CByte(140), CByte(60))
        btnExport.FlatStyle = FlatStyle.Flat
        btnExport.Font = New Font("Segoe UI", 9.0F)
        btnExport.ForeColor = Color.White
        btnExport.Location = New Point(604, 476)
        btnExport.Name = "btnExport"
        btnExport.Size = New Size(140, 32)
        btnExport.TabIndex = 15
        btnExport.Text = "Export to Excel"
        btnExport.UseVisualStyleBackColor = False
        ' 
        ' lblId
        ' 
        lblId.AutoSize = True
        lblId.Font = New Font("Segoe UI", 9.0F)
        lblId.Location = New Point(10, 15)
        lblId.Name = "lblId"
        lblId.Size = New Size(75, 25)
        lblId.TabIndex = 0
        lblId.Text = "Item ID:"
        ' 
        ' txtId
        ' 
        txtId.BorderStyle = BorderStyle.FixedSingle
        txtId.Font = New Font("Segoe UI", 9.0F)
        txtId.Location = New Point(90, 12)
        txtId.Name = "txtId"
        txtId.ReadOnly = True
        txtId.Size = New Size(140, 31)
        txtId.TabIndex = 1
        ' 
        ' lblName
        ' 
        lblName.AutoSize = True
        lblName.Font = New Font("Segoe UI", 9.0F)
        lblName.Location = New Point(10, 45)
        lblName.Name = "lblName"
        lblName.Size = New Size(104, 25)
        lblName.TabIndex = 2
        lblName.Text = "Item Name:"
        ' 
        ' txtName
        ' 
        txtName.BorderStyle = BorderStyle.FixedSingle
        txtName.Font = New Font("Segoe UI", 9.0F)
        txtName.Location = New Point(90, 42)
        txtName.Name = "txtName"
        txtName.Size = New Size(200, 31)
        txtName.TabIndex = 3
        ' 
        ' lblStock
        ' 
        lblStock.AutoSize = True
        lblStock.Font = New Font("Segoe UI", 9.0F)
        lblStock.Location = New Point(310, 15)
        lblStock.Name = "lblStock"
        lblStock.Size = New Size(84, 25)
        lblStock.TabIndex = 4
        lblStock.Text = "Quantity:"
        ' 
        ' txtStock
        ' 
        txtStock.BorderStyle = BorderStyle.FixedSingle
        txtStock.Font = New Font("Segoe UI", 9.0F)
        txtStock.Location = New Point(390, 12)
        txtStock.Name = "txtStock"
        txtStock.Size = New Size(140, 31)
        txtStock.TabIndex = 5
        ' 
        ' lblReorder
        ' 
        lblReorder.AutoSize = True
        lblReorder.Font = New Font("Segoe UI", 9.0F)
        lblReorder.Location = New Point(390, 45)
        lblReorder.Name = "lblReorder"
        lblReorder.Size = New Size(122, 25)
        lblReorder.TabIndex = 6
        lblReorder.Text = "Reorder Level:"
        ' 
        ' txtReorder
        ' 
        txtReorder.BackColor = Color.LightGray
        txtReorder.BorderStyle = BorderStyle.FixedSingle
        txtReorder.Font = New Font("Segoe UI", 9.0F)
        txtReorder.Location = New Point(390, 42)
        txtReorder.Name = "txtReorder"
        txtReorder.Size = New Size(90, 31)
        txtReorder.TabIndex = 7
        ' 
        ' lblCategoryId
        ' 
        lblCategoryId.AutoSize = True
        lblCategoryId.Font = New Font("Segoe UI", 9.0F)
        lblCategoryId.Location = New Point(550, 15)
        lblCategoryId.Name = "lblCategoryId"
        lblCategoryId.Size = New Size(111, 25)
        lblCategoryId.TabIndex = 8
        lblCategoryId.Text = "Category ID:"
        ' 
        ' txtCategoryId
        ' 
        txtCategoryId.BorderStyle = BorderStyle.FixedSingle
        txtCategoryId.Font = New Font("Segoe UI", 9.0F)
        txtCategoryId.Location = New Point(648, 12)
        txtCategoryId.Name = "txtCategoryId"
        txtCategoryId.Size = New Size(140, 31)
        txtCategoryId.TabIndex = 9
        ' 
        ' lblDateAdded
        ' 
        lblDateAdded.AutoSize = True
        lblDateAdded.Font = New Font("Segoe UI", 9.0F)
        lblDateAdded.Location = New Point(550, 45)
        lblDateAdded.Name = "lblDateAdded"
        lblDateAdded.Size = New Size(112, 25)
        lblDateAdded.TabIndex = 10
        lblDateAdded.Text = "Date Added:"
        ' 
        ' txtDateAdded
        ' 
        txtDateAdded.BorderStyle = BorderStyle.FixedSingle
        txtDateAdded.Font = New Font("Segoe UI", 9.0F)
        txtDateAdded.Location = New Point(648, 42)
        txtDateAdded.Name = "txtDateAdded"
        txtDateAdded.ReadOnly = True
        txtDateAdded.Size = New Size(140, 31)
        txtDateAdded.TabIndex = 11
        ' 
        ' lblPrice
        ' 
        lblPrice.AutoSize = True
        lblPrice.Font = New Font("Segoe UI", 9.0F)
        lblPrice.Location = New Point(320, 48)
        lblPrice.Name = "lblPrice"
        lblPrice.Size = New Size(53, 25)
        lblPrice.TabIndex = 16
        lblPrice.Text = "Price:"
        ' 
        ' txtPrice
        ' 
        txtPrice.BorderStyle = BorderStyle.FixedSingle
        txtPrice.Font = New Font("Segoe UI", 9.0F)
        txtPrice.Location = New Point(379, 42)
        txtPrice.Name = "txtPrice"
        txtPrice.Size = New Size(151, 31)
        txtPrice.TabIndex = 17
        ' 
        ' panelInput
        ' 
        panelInput.Controls.Add(lblId)
        panelInput.Controls.Add(txtId)
        panelInput.Controls.Add(lblName)
        panelInput.Controls.Add(txtName)
        panelInput.Controls.Add(lblStock)
        panelInput.Controls.Add(txtStock)
        panelInput.Controls.Add(lblCategoryId)
        panelInput.Controls.Add(txtCategoryId)
        panelInput.Controls.Add(lblDateAdded)
        panelInput.Controls.Add(txtDateAdded)
        panelInput.Controls.Add(lblPrice)
        panelInput.Controls.Add(txtPrice)
        panelInput.Controls.Add(txtReorder)
        panelInput.Controls.Add(lblReorder)
        panelInput.Location = New Point(10, 380)
        panelInput.Name = "panelInput"
        panelInput.Size = New Size(912, 90)
        panelInput.TabIndex = 1
        ' 
        ' ItemsForm
        ' 
        BackColor = Color.White
        ClientSize = New Size(932, 528)
        Controls.Add(dgvItems)
        Controls.Add(panelInput)
        Controls.Add(btnSave)
        Controls.Add(btnClear)
        Controls.Add(btnArchive)
        Controls.Add(btnExport)
        Font = New Font("Segoe UI", 9F)
        FormBorderStyle = FormBorderStyle.None
        Name = "ItemsForm"
        CType(dgvItems, ComponentModel.ISupportInitialize).EndInit()
        panelInput.ResumeLayout(False)
        panelInput.PerformLayout()
        ResumeLayout(False)
    End Sub
End Class