Partial Class ArchiveForm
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

    Friend WithEvents dgvArchive As DataGridView
    Friend WithEvents btnExport As Button
    Friend WithEvents btnUnarchive As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents panelInput As Panel
    Friend WithEvents lblArchiveId As Label
    Friend WithEvents txtArchiveId As TextBox
    Friend WithEvents lblItemId As Label
    Friend WithEvents txtItemId As TextBox
    Friend WithEvents lblItemName As Label
    Friend WithEvents txtItemName As TextBox
    Friend WithEvents lblCategoryName As Label
    Friend WithEvents txtCategoryName As TextBox
    Friend WithEvents lblQuantity As Label
    Friend WithEvents txtQuantity As TextBox
    Friend WithEvents lblArchivedDate As Label
    Friend WithEvents txtArchivedDate As TextBox

    Private Sub InitializeComponent()
        dgvArchive = New DataGridView()
        btnExport = New Button()
        btnUnarchive = New Button()
        btnClear = New Button()
        panelInput = New Panel()
        lblArchiveId = New Label()
        txtArchiveId = New TextBox()
        lblItemId = New Label()
        txtItemId = New TextBox()
        lblItemName = New Label()
        txtItemName = New TextBox()
        lblCategoryName = New Label()
        txtCategoryName = New TextBox()
        lblQuantity = New Label()
        txtQuantity = New TextBox()
        lblArchivedDate = New Label()
        txtArchivedDate = New TextBox()
        CType(dgvArchive, ComponentModel.ISupportInitialize).BeginInit()
        panelInput.SuspendLayout()
        SuspendLayout()
        ' 
        ' dgvArchive
        ' 
        dgvArchive.AllowUserToAddRows = False
        dgvArchive.AllowUserToDeleteRows = False
        dgvArchive.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvArchive.BackgroundColor = Color.White
        dgvArchive.ColumnHeadersHeight = 30
        dgvArchive.Font = New Font("Segoe UI", 9F)
        dgvArchive.GridColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        dgvArchive.Location = New Point(10, 10)
        dgvArchive.MultiSelect = False
        dgvArchive.Name = "dgvArchive"
        dgvArchive.ReadOnly = True
        dgvArchive.RowHeadersWidth = 50
        dgvArchive.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvArchive.Size = New Size(912, 360)
        dgvArchive.TabIndex = 0
        ' 
        ' btnExport
        ' 
        btnExport.BackColor = Color.FromArgb(CByte(40), CByte(167), CByte(69))
        btnExport.FlatAppearance.BorderColor = Color.FromArgb(CByte(20), CByte(140), CByte(60))
        btnExport.FlatStyle = FlatStyle.Flat
        btnExport.Font = New Font("Segoe UI", 9F)
        btnExport.ForeColor = Color.White
        btnExport.Location = New Point(521, 482)
        btnExport.Name = "btnExport"
        btnExport.Size = New Size(140, 32)
        btnExport.TabIndex = 14
        btnExport.Text = "Export to Excel"
        btnExport.UseVisualStyleBackColor = False
        ' 
        ' btnUnarchive
        ' 
        btnUnarchive.BackColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        btnUnarchive.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(100), CByte(195))
        btnUnarchive.FlatStyle = FlatStyle.Flat
        btnUnarchive.Font = New Font("Segoe UI", 9F)
        btnUnarchive.ForeColor = Color.White
        btnUnarchive.Location = New Point(221, 482)
        btnUnarchive.Name = "btnUnarchive"
        btnUnarchive.Size = New Size(140, 32)
        btnUnarchive.TabIndex = 12
        btnUnarchive.Text = "Unarchive Item"
        btnUnarchive.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.FromArgb(CByte(220), CByte(220), CByte(220))
        btnClear.FlatAppearance.BorderColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        btnClear.FlatStyle = FlatStyle.Flat
        btnClear.Font = New Font("Segoe UI", 9F)
        btnClear.ForeColor = Color.Black
        btnClear.Location = New Point(371, 482)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(140, 32)
        btnClear.TabIndex = 13
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' panelInput
        ' 
        panelInput.Controls.Add(lblArchiveId)
        panelInput.Controls.Add(txtArchiveId)
        panelInput.Controls.Add(lblItemId)
        panelInput.Controls.Add(txtItemId)
        panelInput.Controls.Add(lblItemName)
        panelInput.Controls.Add(txtItemName)
        panelInput.Controls.Add(lblCategoryName)
        panelInput.Controls.Add(txtCategoryName)
        panelInput.Controls.Add(lblQuantity)
        panelInput.Controls.Add(txtQuantity)
        panelInput.Controls.Add(lblArchivedDate)
        panelInput.Controls.Add(txtArchivedDate)
        panelInput.Location = New Point(10, 380)
        panelInput.Name = "panelInput"
        panelInput.Size = New Size(912, 96)
        panelInput.TabIndex = 1
        ' 
        ' lblArchiveId
        ' 
        lblArchiveId.AutoSize = True
        lblArchiveId.Font = New Font("Segoe UI", 9F)
        lblArchiveId.Location = New Point(10, 15)
        lblArchiveId.Name = "lblArchiveId"
        lblArchiveId.Size = New Size(97, 25)
        lblArchiveId.TabIndex = 0
        lblArchiveId.Text = "Archive ID:"
        ' 
        ' txtArchiveId
        ' 
        txtArchiveId.BorderStyle = BorderStyle.FixedSingle
        txtArchiveId.Font = New Font("Segoe UI", 9F)
        txtArchiveId.Location = New Point(90, 12)
        txtArchiveId.Name = "txtArchiveId"
        txtArchiveId.ReadOnly = True
        txtArchiveId.Size = New Size(140, 31)
        txtArchiveId.TabIndex = 1
        ' 
        ' lblItemId
        ' 
        lblItemId.AutoSize = True
        lblItemId.Font = New Font("Segoe UI", 9F)
        lblItemId.Location = New Point(10, 45)
        lblItemId.Name = "lblItemId"
        lblItemId.Size = New Size(75, 25)
        lblItemId.TabIndex = 2
        lblItemId.Text = "Item ID:"
        ' 
        ' txtItemId
        ' 
        txtItemId.BorderStyle = BorderStyle.FixedSingle
        txtItemId.Font = New Font("Segoe UI", 9F)
        txtItemId.Location = New Point(90, 42)
        txtItemId.Name = "txtItemId"
        txtItemId.ReadOnly = True
        txtItemId.Size = New Size(140, 31)
        txtItemId.TabIndex = 3
        ' 
        ' lblItemName
        ' 
        lblItemName.AutoSize = True
        lblItemName.Font = New Font("Segoe UI", 9F)
        lblItemName.Location = New Point(250, 15)
        lblItemName.Name = "lblItemName"
        lblItemName.Size = New Size(104, 25)
        lblItemName.TabIndex = 4
        lblItemName.Text = "Item Name:"
        ' 
        ' txtItemName
        ' 
        txtItemName.BorderStyle = BorderStyle.FixedSingle
        txtItemName.Font = New Font("Segoe UI", 9F)
        txtItemName.Location = New Point(330, 12)
        txtItemName.Name = "txtItemName"
        txtItemName.ReadOnly = True
        txtItemName.Size = New Size(200, 31)
        txtItemName.TabIndex = 5
        ' 
        ' lblCategoryName
        ' 
        lblCategoryName.AutoSize = True
        lblCategoryName.Font = New Font("Segoe UI", 9F)
        lblCategoryName.Location = New Point(250, 45)
        lblCategoryName.Name = "lblCategoryName"
        lblCategoryName.Size = New Size(88, 25)
        lblCategoryName.TabIndex = 6
        lblCategoryName.Text = "Category:"
        ' 
        ' txtCategoryName
        ' 
        txtCategoryName.BorderStyle = BorderStyle.FixedSingle
        txtCategoryName.Font = New Font("Segoe UI", 9F)
        txtCategoryName.Location = New Point(330, 42)
        txtCategoryName.Name = "txtCategoryName"
        txtCategoryName.ReadOnly = True
        txtCategoryName.Size = New Size(200, 31)
        txtCategoryName.TabIndex = 7
        ' 
        ' lblQuantity
        ' 
        lblQuantity.AutoSize = True
        lblQuantity.Font = New Font("Segoe UI", 9F)
        lblQuantity.Location = New Point(550, 15)
        lblQuantity.Name = "lblQuantity"
        lblQuantity.Size = New Size(84, 25)
        lblQuantity.TabIndex = 8
        lblQuantity.Text = "Quantity:"
        ' 
        ' txtQuantity
        ' 
        txtQuantity.BorderStyle = BorderStyle.FixedSingle
        txtQuantity.Font = New Font("Segoe UI", 9F)
        txtQuantity.Location = New Point(630, 12)
        txtQuantity.Name = "txtQuantity"
        txtQuantity.ReadOnly = True
        txtQuantity.Size = New Size(140, 31)
        txtQuantity.TabIndex = 9
        ' 
        ' lblArchivedDate
        ' 
        lblArchivedDate.AutoSize = True
        lblArchivedDate.Font = New Font("Segoe UI", 9F)
        lblArchivedDate.Location = New Point(550, 45)
        lblArchivedDate.Name = "lblArchivedDate"
        lblArchivedDate.Size = New Size(127, 25)
        lblArchivedDate.TabIndex = 10
        lblArchivedDate.Text = "Archived Date:"
        ' 
        ' txtArchivedDate
        ' 
        txtArchivedDate.BorderStyle = BorderStyle.FixedSingle
        txtArchivedDate.Font = New Font("Segoe UI", 9F)
        txtArchivedDate.Location = New Point(630, 42)
        txtArchivedDate.Name = "txtArchivedDate"
        txtArchivedDate.ReadOnly = True
        txtArchivedDate.Size = New Size(140, 31)
        txtArchivedDate.TabIndex = 11
        ' 
        ' ArchiveForm
        ' 
        BackColor = Color.White
        ClientSize = New Size(932, 550)
        Controls.Add(dgvArchive)
        Controls.Add(panelInput)
        Controls.Add(btnUnarchive)
        Controls.Add(btnClear)
        Controls.Add(btnExport)
        Font = New Font("Segoe UI", 9F)
        FormBorderStyle = FormBorderStyle.None
        Name = "ArchiveForm"
        CType(dgvArchive, ComponentModel.ISupportInitialize).EndInit()
        panelInput.ResumeLayout(False)
        panelInput.PerformLayout()
        ResumeLayout(False)
    End Sub
End Class