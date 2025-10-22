Partial Class OtpForm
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
    Friend WithEvents lblPrompt As Label
    Friend WithEvents txtOtp As TextBox
    Friend WithEvents btnVerify As Button

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblPrompt = New Label()
        txtOtp = New TextBox()
        btnVerify = New Button()
        SuspendLayout()
        ' 
        ' lblPrompt
        ' 
        lblPrompt.AutoSize = True
        lblPrompt.Font = New Font("Segoe UI", 10.0F)
        lblPrompt.Location = New Point(44, 44)
        lblPrompt.Margin = New Padding(4, 0, 4, 0)
        lblPrompt.Name = "lblPrompt"
        lblPrompt.Size = New Size(361, 28)
        lblPrompt.TabIndex = 0
        lblPrompt.Text = "Enter the 6-digit OTP sent to your email:"
        ' 
        ' txtOtp
        ' 
        txtOtp.BorderStyle = BorderStyle.FixedSingle
        txtOtp.Font = New Font("Segoe UI", 10.0F)
        txtOtp.Location = New Point(107, 87)
        txtOtp.Margin = New Padding(4, 4, 4, 4)
        txtOtp.MaxLength = 6
        txtOtp.Name = "txtOtp"
        txtOtp.PlaceholderText = "Enter OTP"
        txtOtp.Size = New Size(224, 34)
        txtOtp.TabIndex = 1
        txtOtp.TextAlign = HorizontalAlignment.Center
        ' 
        ' btnVerify
        ' 
        btnVerify.BackColor = Color.FromArgb(CByte(0), CByte(120), CByte(215))
        btnVerify.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(100), CByte(195))
        btnVerify.FlatStyle = FlatStyle.Flat
        btnVerify.Font = New Font("Segoe UI", 10.0F)
        btnVerify.ForeColor = Color.White
        btnVerify.Location = New Point(107, 143)
        btnVerify.Margin = New Padding(4, 4, 4, 4)
        btnVerify.Name = "btnVerify"
        btnVerify.Size = New Size(225, 44)
        btnVerify.TabIndex = 2
        btnVerify.Text = "Verify OTP"
        btnVerify.UseVisualStyleBackColor = False
        ' 
        ' OtpForm
        ' 
        AutoScaleDimensions = New SizeF(10.0F, 25.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(450, 238)
        Controls.Add(lblPrompt)
        Controls.Add(txtOtp)
        Controls.Add(btnVerify)
        Font = New Font("Segoe UI", 9.0F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(4, 4, 4, 4)
        MaximizeBox = False
        MinimizeBox = False
        Name = "OtpForm"
        StartPosition = FormStartPosition.CenterParent
        Text = "OTP Verification"
        ResumeLayout(False)
        PerformLayout()
    End Sub
End Class
