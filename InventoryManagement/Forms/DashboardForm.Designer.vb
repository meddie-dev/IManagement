<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DashboardForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents btnRefresh As Button
    Friend WithEvents lblTitle As Label
    Friend WithEvents panelMetrics As Panel
    Friend WithEvents lblTotalItems As Label
    Friend WithEvents lblTotalUsers As Label
    Friend WithEvents lblTotalArchives As Label
    Friend WithEvents lblOldStock As Label
    Friend WithEvents lblNewStock As Label
    Friend WithEvents lblLowStock As Label
    Friend WithEvents lblItemsTitle As Label
    Friend WithEvents lblUsersTitle As Label
    Friend WithEvents lblArchivesTitle As Label
    Friend WithEvents lblOldStockTitle As Label
    Friend WithEvents lblNewStockTitle As Label
    Friend WithEvents lblLowStockTitle As Label

    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private Sub InitializeComponent()
        btnRefresh = New Button()
        lblTitle = New Label()
        panelMetrics = New Panel()
        lblTotalItems = New Label()
        lblTotalUsers = New Label()
        lblTotalArchives = New Label()
        lblOldStock = New Label()
        lblNewStock = New Label()
        lblLowStock = New Label()
        lblItemsTitle = New Label()
        lblUsersTitle = New Label()
        lblArchivesTitle = New Label()
        lblOldStockTitle = New Label()
        lblNewStockTitle = New Label()
        lblLowStockTitle = New Label()
        panelMetrics.SuspendLayout()
        SuspendLayout()
        ' 
        ' btnRefresh
        ' 
        btnRefresh.BackColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(100), CByte(195))
        btnRefresh.FlatStyle = FlatStyle.Flat
        btnRefresh.Font = New Font("Segoe UI", 9.0F)
        btnRefresh.ForeColor = Color.White
        btnRefresh.Location = New Point(800, 12)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(120, 32)
        btnRefresh.TabIndex = 0
        btnRefresh.Text = "Refresh Data"
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
        lblTitle.Location = New Point(10, 50)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(203, 48)
        lblTitle.TabIndex = 1
        lblTitle.Text = "Dashboard"
        ' 
        ' panelMetrics
        ' 
        panelMetrics.Controls.Add(lblTotalItems)
        panelMetrics.Controls.Add(lblTotalUsers)
        panelMetrics.Controls.Add(lblTotalArchives)
        panelMetrics.Controls.Add(lblOldStock)
        panelMetrics.Controls.Add(lblNewStock)
        panelMetrics.Controls.Add(lblLowStock)
        panelMetrics.Controls.Add(lblItemsTitle)
        panelMetrics.Controls.Add(lblUsersTitle)
        panelMetrics.Controls.Add(lblArchivesTitle)
        panelMetrics.Controls.Add(lblOldStockTitle)
        panelMetrics.Controls.Add(lblNewStockTitle)
        panelMetrics.Controls.Add(lblLowStockTitle)
        panelMetrics.Location = New Point(10, 100)
        panelMetrics.Name = "panelMetrics"
        panelMetrics.Size = New Size(912, 440)
        panelMetrics.TabIndex = 2
        ' 
        ' lblTotalItems
        ' 
        lblTotalItems.BackColor = Color.FromArgb(CByte(240), CByte(248), CByte(255))
        lblTotalItems.BorderStyle = BorderStyle.FixedSingle
        lblTotalItems.Font = New Font("Segoe UI", 24.0F, FontStyle.Bold)
        lblTotalItems.Location = New Point(41, 64)
        lblTotalItems.Name = "lblTotalItems"
        lblTotalItems.Size = New Size(237, 132)
        lblTotalItems.TabIndex = 3
        lblTotalItems.Text = "0"
        lblTotalItems.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblTotalUsers
        ' 
        lblTotalUsers.BackColor = Color.FromArgb(CByte(248), CByte(255), CByte(248))
        lblTotalUsers.BorderStyle = BorderStyle.FixedSingle
        lblTotalUsers.Font = New Font("Segoe UI", 24.0F, FontStyle.Bold)
        lblTotalUsers.Location = New Point(339, 64)
        lblTotalUsers.Name = "lblTotalUsers"
        lblTotalUsers.Size = New Size(237, 132)
        lblTotalUsers.TabIndex = 4
        lblTotalUsers.Text = "0"
        lblTotalUsers.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblTotalArchives
        ' 
        lblTotalArchives.BackColor = Color.FromArgb(CByte(255), CByte(248), CByte(240))
        lblTotalArchives.BorderStyle = BorderStyle.FixedSingle
        lblTotalArchives.Font = New Font("Segoe UI", 24.0F, FontStyle.Bold)
        lblTotalArchives.Location = New Point(628, 64)
        lblTotalArchives.Name = "lblTotalArchives"
        lblTotalArchives.Size = New Size(237, 132)
        lblTotalArchives.TabIndex = 5
        lblTotalArchives.Text = "0"
        lblTotalArchives.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblOldStock
        ' 
        lblOldStock.BackColor = Color.FromArgb(CByte(255), CByte(240), CByte(248))
        lblOldStock.BorderStyle = BorderStyle.FixedSingle
        lblOldStock.Font = New Font("Segoe UI", 20.0F, FontStyle.Bold)
        lblOldStock.Location = New Point(227, 261)
        lblOldStock.Name = "lblOldStock"
        lblOldStock.Size = New Size(140, 70)
        lblOldStock.TabIndex = 6
        lblOldStock.Text = "0"
        lblOldStock.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblNewStock
        ' 
        lblNewStock.BackColor = Color.FromArgb(CByte(240), CByte(255), CByte(248))
        lblNewStock.BorderStyle = BorderStyle.FixedSingle
        lblNewStock.Font = New Font("Segoe UI", 20.0F, FontStyle.Bold)
        lblNewStock.Location = New Point(387, 261)
        lblNewStock.Name = "lblNewStock"
        lblNewStock.Size = New Size(140, 70)
        lblNewStock.TabIndex = 7
        lblNewStock.Text = "0"
        lblNewStock.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblLowStock
        ' 
        lblLowStock.BackColor = Color.White
        lblLowStock.BorderStyle = BorderStyle.FixedSingle
        lblLowStock.Font = New Font("Segoe UI", 20.0F, FontStyle.Bold)
        lblLowStock.ForeColor = Color.Black
        lblLowStock.Location = New Point(547, 261)
        lblLowStock.Name = "lblLowStock"
        lblLowStock.Size = New Size(140, 70)
        lblLowStock.TabIndex = 8
        lblLowStock.Text = "0"
        lblLowStock.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblItemsTitle
        ' 
        lblItemsTitle.AutoSize = True
        lblItemsTitle.Font = New Font("Segoe UI", 9.0F)
        lblItemsTitle.Location = New Point(104, 207)
        lblItemsTitle.Name = "lblItemsTitle"
        lblItemsTitle.Size = New Size(98, 25)
        lblItemsTitle.TabIndex = 9
        lblItemsTitle.Text = "Total Items"
        lblItemsTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblUsersTitle
        ' 
        lblUsersTitle.AutoSize = True
        lblUsersTitle.Font = New Font("Segoe UI", 9.0F)
        lblUsersTitle.Location = New Point(410, 207)
        lblUsersTitle.Name = "lblUsersTitle"
        lblUsersTitle.Size = New Size(97, 25)
        lblUsersTitle.TabIndex = 10
        lblUsersTitle.Text = "Total Users"
        lblUsersTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblArchivesTitle
        ' 
        lblArchivesTitle.AutoSize = True
        lblArchivesTitle.Font = New Font("Segoe UI", 9.0F)
        lblArchivesTitle.Location = New Point(683, 207)
        lblArchivesTitle.Name = "lblArchivesTitle"
        lblArchivesTitle.Size = New Size(120, 25)
        lblArchivesTitle.TabIndex = 11
        lblArchivesTitle.Text = "Total Archives"
        lblArchivesTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblOldStockTitle
        ' 
        lblOldStockTitle.AutoSize = True
        lblOldStockTitle.Font = New Font("Segoe UI", 9.0F)
        lblOldStockTitle.Location = New Point(245, 341)
        lblOldStockTitle.Name = "lblOldStockTitle"
        lblOldStockTitle.Size = New Size(89, 25)
        lblOldStockTitle.TabIndex = 12
        lblOldStockTitle.Text = "Old Stock"
        lblOldStockTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblNewStockTitle
        ' 
        lblNewStockTitle.AutoSize = True
        lblNewStockTitle.Font = New Font("Segoe UI", 9.0F)
        lblNewStockTitle.Location = New Point(405, 341)
        lblNewStockTitle.Name = "lblNewStockTitle"
        lblNewStockTitle.Size = New Size(95, 25)
        lblNewStockTitle.TabIndex = 13
        lblNewStockTitle.Text = "New Stock"
        lblNewStockTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblLowStockTitle
        ' 
        lblLowStockTitle.AutoSize = True
        lblLowStockTitle.Font = New Font("Segoe UI", 9.0F)
        lblLowStockTitle.Location = New Point(565, 341)
        lblLowStockTitle.Name = "lblLowStockTitle"
        lblLowStockTitle.Size = New Size(92, 25)
        lblLowStockTitle.TabIndex = 14
        lblLowStockTitle.Text = "Low Stock"
        lblLowStockTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' DashboardForm
        ' 
        BackColor = Color.White
        ClientSize = New Size(932, 550)
        Controls.Add(btnRefresh)
        Controls.Add(lblTitle)
        Controls.Add(panelMetrics)
        Font = New Font("Segoe UI", 9.0F)
        FormBorderStyle = FormBorderStyle.None
        Name = "DashboardForm"
        panelMetrics.ResumeLayout(False)
        panelMetrics.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
End Class