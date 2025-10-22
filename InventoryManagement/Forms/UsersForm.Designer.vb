Partial Class UsersForm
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

    Friend WithEvents dgvUsers As DataGridView
    Friend WithEvents panelInput As Panel
    Friend WithEvents lblUserId As Label
    Friend WithEvents txtUserId As TextBox
    Friend WithEvents lblUsername As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents lblTwoPass As Label
    Friend WithEvents txtTwoPass As TextBox
    Friend WithEvents lblRole As Label
    Friend WithEvents cmbRole As ComboBox
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents btnSave As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnDelete As Button

    Private Sub InitializeComponent()
        dgvUsers = New DataGridView()
        panelInput = New Panel()
        lblUserId = New Label()
        txtUserId = New TextBox()
        lblUsername = New Label()
        txtUsername = New TextBox()
        lblPassword = New Label()
        txtPassword = New TextBox()
        lblTwoPass = New Label()
        txtTwoPass = New TextBox()
        lblRole = New Label()
        cmbRole = New ComboBox()
        lblEmail = New Label()
        txtEmail = New TextBox()
        btnSave = New Button()
        btnClear = New Button()
        CType(dgvUsers, ComponentModel.ISupportInitialize).BeginInit()
        panelInput.SuspendLayout()
        SuspendLayout()
        ' 
        ' dgvUsers
        ' 
        dgvUsers.AllowUserToAddRows = False
        dgvUsers.AllowUserToDeleteRows = False
        dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvUsers.BackgroundColor = Color.White
        dgvUsers.ColumnHeadersHeight = 30
        dgvUsers.Font = New Font("Segoe UI", 9F)
        dgvUsers.GridColor = Color.FromArgb(CByte(200), CByte(200), CByte(200))
        dgvUsers.Location = New Point(10, 10)
        dgvUsers.MultiSelect = False
        dgvUsers.Name = "dgvUsers"
        dgvUsers.ReadOnly = True
        dgvUsers.RowHeadersWidth = 50
        dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvUsers.Size = New Size(912, 360)
        dgvUsers.TabIndex = 0
        ' 
        ' panelInput
        ' 
        panelInput.Controls.Add(lblUserId)
        panelInput.Controls.Add(txtUserId)
        panelInput.Controls.Add(lblUsername)
        panelInput.Controls.Add(txtUsername)
        panelInput.Controls.Add(lblPassword)
        panelInput.Controls.Add(txtPassword)
        panelInput.Controls.Add(lblTwoPass)
        panelInput.Controls.Add(txtTwoPass)
        panelInput.Controls.Add(lblRole)
        panelInput.Controls.Add(cmbRole)
        panelInput.Controls.Add(lblEmail)
        panelInput.Controls.Add(txtEmail)
        panelInput.Location = New Point(10, 380)
        panelInput.Name = "panelInput"
        panelInput.Size = New Size(912, 88)
        panelInput.TabIndex = 1
        ' 
        ' lblUserId
        ' 
        lblUserId.AutoSize = True
        lblUserId.Font = New Font("Segoe UI", 9F)
        lblUserId.Location = New Point(104, 11)
        lblUserId.Name = "lblUserId"
        lblUserId.Size = New Size(74, 25)
        lblUserId.TabIndex = 0
        lblUserId.Text = "User ID:"
        ' 
        ' txtUserId
        ' 
        txtUserId.BorderStyle = BorderStyle.FixedSingle
        txtUserId.Font = New Font("Segoe UI", 9F)
        txtUserId.Location = New Point(184, 8)
        txtUserId.Name = "txtUserId"
        txtUserId.ReadOnly = True
        txtUserId.Size = New Size(140, 31)
        txtUserId.TabIndex = 1
        ' 
        ' lblUsername
        ' 
        lblUsername.AutoSize = True
        lblUsername.Font = New Font("Segoe UI", 9F)
        lblUsername.Location = New Point(104, 41)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(95, 25)
        lblUsername.TabIndex = 2
        lblUsername.Text = "Username:"
        ' 
        ' txtUsername
        ' 
        txtUsername.BorderStyle = BorderStyle.FixedSingle
        txtUsername.Font = New Font("Segoe UI", 9F)
        txtUsername.Location = New Point(184, 38)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(140, 31)
        txtUsername.TabIndex = 3
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = True
        lblPassword.Font = New Font("Segoe UI", 9F)
        lblPassword.Location = New Point(344, 11)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(91, 25)
        lblPassword.TabIndex = 4
        lblPassword.Text = "Password:"
        ' 
        ' txtPassword
        ' 
        txtPassword.BorderStyle = BorderStyle.FixedSingle
        txtPassword.Font = New Font("Segoe UI", 9F)
        txtPassword.Location = New Point(424, 8)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(140, 31)
        txtPassword.TabIndex = 5
        ' 
        ' lblTwoPass
        ' 
        lblTwoPass.AutoSize = True
        lblTwoPass.Font = New Font("Segoe UI", 9F)
        lblTwoPass.Location = New Point(344, 41)
        lblTwoPass.Name = "lblTwoPass"
        lblTwoPass.Size = New Size(86, 25)
        lblTwoPass.TabIndex = 6
        lblTwoPass.Text = "2nd Pass:"
        ' 
        ' txtTwoPass
        ' 
        txtTwoPass.BorderStyle = BorderStyle.FixedSingle
        txtTwoPass.Font = New Font("Segoe UI", 9F)
        txtTwoPass.Location = New Point(424, 38)
        txtTwoPass.Name = "txtTwoPass"
        txtTwoPass.PasswordChar = "*"c
        txtTwoPass.Size = New Size(140, 31)
        txtTwoPass.TabIndex = 7
        ' 
        ' lblRole
        ' 
        lblRole.AutoSize = True
        lblRole.Font = New Font("Segoe UI", 9F)
        lblRole.Location = New Point(584, 11)
        lblRole.Name = "lblRole"
        lblRole.Size = New Size(50, 25)
        lblRole.TabIndex = 8
        lblRole.Text = "Role:"
        ' 
        ' cmbRole
        ' 
        cmbRole.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRole.Font = New Font("Segoe UI", 9F)
        cmbRole.Location = New Point(627, 3)
        cmbRole.Name = "cmbRole"
        cmbRole.Size = New Size(140, 33)
        cmbRole.TabIndex = 9
        ' 
        ' lblEmail
        ' 
        lblEmail.AutoSize = True
        lblEmail.Font = New Font("Segoe UI", 9F)
        lblEmail.Location = New Point(587, 45)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(58, 25)
        lblEmail.TabIndex = 10
        lblEmail.Text = "Email:"
        ' 
        ' txtEmail
        ' 
        txtEmail.BorderStyle = BorderStyle.FixedSingle
        txtEmail.Font = New Font("Segoe UI", 9F)
        txtEmail.Location = New Point(636, 42)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(144, 31)
        txtEmail.TabIndex = 11
        ' 
        ' btnSave
        ' 
        btnSave.BackColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        btnSave.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(100), CByte(195))
        btnSave.FlatStyle = FlatStyle.Flat
        btnSave.Font = New Font("Segoe UI", 9F)
        btnSave.ForeColor = Color.White
        btnSave.Location = New Point(284, 485)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(140, 32)
        btnSave.TabIndex = 10
        btnSave.Text = "Save User"
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.FromArgb(CByte(220), CByte(220), CByte(220))
        btnClear.FlatAppearance.BorderColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        btnClear.FlatStyle = FlatStyle.Flat
        btnClear.Font = New Font("Segoe UI", 9F)
        btnClear.ForeColor = Color.Black
        btnClear.Location = New Point(447, 485)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(140, 32)
        btnClear.TabIndex = 11
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' UsersForm
        ' 
        BackColor = Color.White
        ClientSize = New Size(932, 550)
        Controls.Add(dgvUsers)
        Controls.Add(panelInput)
        Controls.Add(btnSave)
        Controls.Add(btnClear)
        Font = New Font("Segoe UI", 9F)
        FormBorderStyle = FormBorderStyle.None
        Name = "UsersForm"
        CType(dgvUsers, ComponentModel.ISupportInitialize).EndInit()
        panelInput.ResumeLayout(False)
        panelInput.PerformLayout()
        ResumeLayout(False)
    End Sub
End Class
