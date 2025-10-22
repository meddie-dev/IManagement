<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents tabControl1 As TabControl
    Friend WithEvents tabDashboard As TabPage
    Friend WithEvents tabItems As TabPage
    Friend WithEvents tabUsers As TabPage
    Friend WithEvents tabArchive As TabPage
    Friend WithEvents tabReports As TabPage
    Friend WithEvents lblUser As Label
    Friend WithEvents btnLogout As Button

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
        tabControl1 = New TabControl()
        tabDashboard = New TabPage()
        tabItems = New TabPage()
        tabUsers = New TabPage()
        tabArchive = New TabPage()
        tabReports = New TabPage()
        lblUser = New Label()
        btnLogout = New Button()
        tabControl1.SuspendLayout()
        SuspendLayout()
        ' 
        ' tabControl1
        ' 
        tabControl1.Controls.Add(tabDashboard)
        tabControl1.Controls.Add(tabItems)
        tabControl1.Controls.Add(tabUsers)
        tabControl1.Controls.Add(tabArchive)
        tabControl1.Controls.Add(tabReports)
        tabControl1.Font = New Font("Segoe UI", 9.0F)
        tabControl1.Location = New Point(10, 40)
        tabControl1.Name = "tabControl1"
        tabControl1.SelectedIndex = 0
        tabControl1.Size = New Size(932, 556)
        tabControl1.TabIndex = 0
        ' 
        ' tabDashboard
        ' 
        tabDashboard.Location = New Point(4, 34)
        tabDashboard.Name = "tabDashboard"
        tabDashboard.Size = New Size(924, 518)
        tabDashboard.TabIndex = 0
        tabDashboard.Text = "Dashboard"
        ' 
        ' tabItems
        ' 
        tabItems.Location = New Point(4, 34)
        tabItems.Name = "tabItems"
        tabItems.Size = New Size(924, 518)
        tabItems.TabIndex = 1
        tabItems.Text = "Items"
        ' 
        ' tabUsers
        ' 
        tabUsers.Location = New Point(4, 34)
        tabUsers.Name = "tabUsers"
        tabUsers.Size = New Size(924, 518)
        tabUsers.TabIndex = 2
        tabUsers.Text = "Users"
        ' 
        ' tabArchive
        ' 
        tabArchive.Location = New Point(4, 34)
        tabArchive.Name = "tabArchive"
        tabArchive.Size = New Size(924, 518)
        tabArchive.TabIndex = 3
        tabArchive.Text = "Archive"
        ' 
        ' tabReports
        ' 
        tabReports.Location = New Point(4, 34)
        tabReports.Name = "tabReports"
        tabReports.Size = New Size(924, 518)
        tabReports.TabIndex = 4
        tabReports.Text = "Reports"
        ' 
        ' lblUser
        ' 
        lblUser.AutoSize = True
        lblUser.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblUser.Location = New Point(10, 10)
        lblUser.Name = "lblUser"
        lblUser.Size = New Size(139, 25)
        lblUser.TabIndex = 1
        lblUser.Text = "Welcome, User"
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.FromArgb(CByte(220), CByte(220), CByte(220))
        btnLogout.FlatAppearance.BorderColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Segoe UI", 9.0F)
        btnLogout.ForeColor = Color.Black
        btnLogout.Location = New Point(798, 3)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(140, 32)
        btnLogout.TabIndex = 2
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' MainForm
        ' 
        BackColor = Color.White
        ClientSize = New Size(952, 606)
        Controls.Add(tabControl1)
        Controls.Add(lblUser)
        Controls.Add(btnLogout)
        Font = New Font("Segoe UI", 9.0F)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Name = "MainForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Inventory Management System"
        tabControl1.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub
End Class