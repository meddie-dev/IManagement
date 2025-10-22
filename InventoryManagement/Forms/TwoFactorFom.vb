Imports System.Windows.Forms

Public Class TwoFactorForm
    Public Property TwoFactorPassword As String

    Public Sub New()
        InitializeComponent()
        txtTwoFactor.Text = "Enter second password"
        txtTwoFactor.ForeColor = Color.Gray
        txtTwoFactor.PasswordChar = ControlChars.NullChar
    End Sub

    Private Sub txtTwoFactor_Enter(sender As Object, e As EventArgs) Handles txtTwoFactor.Enter
        If txtTwoFactor.Text = "Enter second password" Then
            txtTwoFactor.Text = ""
            txtTwoFactor.ForeColor = Color.Black
            txtTwoFactor.PasswordChar = "*"c
        End If
    End Sub

    Private Sub txtTwoFactor_Leave(sender As Object, e As EventArgs) Handles txtTwoFactor.Leave
        If String.IsNullOrWhiteSpace(txtTwoFactor.Text) Then
            txtTwoFactor.Text = "Enter second password"
            txtTwoFactor.ForeColor = Color.Gray
            txtTwoFactor.PasswordChar = ControlChars.NullChar
        End If
    End Sub

    Private Sub txtTwoFactor_KeyDown(sender As Object, e As KeyEventArgs) Handles txtTwoFactor.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnSubmit.PerformClick()
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub btnSubmit_MouseEnter(sender As Object, e As EventArgs) Handles btnSubmit.MouseEnter
        btnSubmit.BackColor = Color.FromArgb(0, 100, 195)
    End Sub

    Private Sub btnSubmit_MouseLeave(sender As Object, e As EventArgs) Handles btnSubmit.MouseLeave
        btnSubmit.BackColor = Color.FromArgb(0, 120, 215)
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        TwoFactorPassword = If(txtTwoFactor.Text = "Enter second password", "", txtTwoFactor.Text)
        If String.IsNullOrWhiteSpace(TwoFactorPassword) Then
            txtTwoFactor.BackColor = Color.FromArgb(255, 204, 204)
            MessageBox.Show("Please enter a second password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtTwoFactor.BackColor = Color.White
            Return
        End If
        DialogResult = DialogResult.OK
        Close()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub
End Class