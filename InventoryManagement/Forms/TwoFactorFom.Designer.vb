Partial Class TwoFactorForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblTitle = New Label()
        lblTwoFactor = New Label()
        txtTwoFactor = New TextBox()
        btnSubmit = New Button()
        btnCancel = New Button()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 14F)
        lblTitle.Location = New Point(99, 64)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(244, 38)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Admin Verification"
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblTwoFactor
        ' 
        lblTwoFactor.AutoSize = True
        lblTwoFactor.Font = New Font("Segoe UI", 9F)
        lblTwoFactor.Location = New Point(109, 132)
        lblTwoFactor.Name = "lblTwoFactor"
        lblTwoFactor.Size = New Size(155, 25)
        lblTwoFactor.TabIndex = 1
        lblTwoFactor.Text = "Second Password:"
        ' 
        ' txtTwoFactor
        ' 
        txtTwoFactor.BorderStyle = BorderStyle.FixedSingle
        txtTwoFactor.Font = New Font("Segoe UI", 9F)
        txtTwoFactor.Location = New Point(109, 152)
        txtTwoFactor.MaxLength = 50
        txtTwoFactor.Name = "txtTwoFactor"
        txtTwoFactor.Size = New Size(220, 31)
        txtTwoFactor.TabIndex = 2
        ' 
        ' btnSubmit
        ' 
        btnSubmit.BackColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        btnSubmit.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(100), CByte(195))
        btnSubmit.FlatStyle = FlatStyle.Flat
        btnSubmit.Font = New Font("Segoe UI", 9F)
        btnSubmit.ForeColor = Color.White
        btnSubmit.Location = New Point(109, 202)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(100, 32)
        btnSubmit.TabIndex = 3
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = False
        ' 
        ' btnCancel
        ' 
        btnCancel.BackColor = Color.FromArgb(CByte(220), CByte(220), CByte(220))
        btnCancel.FlatAppearance.BorderColor = Color.FromArgb(CByte(150), CByte(150), CByte(150))
        btnCancel.FlatStyle = FlatStyle.Flat
        btnCancel.Font = New Font("Segoe UI", 9F)
        btnCancel.ForeColor = Color.Black
        btnCancel.Location = New Point(229, 202)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(100, 32)
        btnCancel.TabIndex = 4
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' TwoFactorForm
        ' 
        BackColor = Color.White
        ClientSize = New Size(459, 313)
        Controls.Add(lblTitle)
        Controls.Add(lblTwoFactor)
        Controls.Add(txtTwoFactor)
        Controls.Add(btnSubmit)
        Controls.Add(btnCancel)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "TwoFactorForm"
        StartPosition = FormStartPosition.CenterParent
        Text = "Admin Verification"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblTwoFactor As Label
    Friend WithEvents txtTwoFactor As TextBox
    Friend WithEvents btnSubmit As Button
    Friend WithEvents btnCancel As Button
End Class