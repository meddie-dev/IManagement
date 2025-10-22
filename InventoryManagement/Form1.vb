Imports System.Windows.Forms

Public Class Form1
    Private userDAL As New UserDAL()

    Public Sub New()
        InitializeComponent()

        txtUsername.Text = "Username"
        txtUsername.ForeColor = Color.Gray
        txtPassword.Text = "Password"
        txtPassword.ForeColor = Color.Gray
        txtPassword.PasswordChar = ControlChars.NullChar
    End Sub

#Region "Placeholder simulation"

    Private Sub txtUsername_Enter(sender As Object, e As EventArgs) Handles txtUsername.Enter
        If txtUsername.Text = "Username" Then
            txtUsername.Text = ""
            txtUsername.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtUsername_Leave(sender As Object, e As EventArgs) Handles txtUsername.Leave
        If String.IsNullOrWhiteSpace(txtUsername.Text) Then
            txtUsername.Text = "Username"
            txtUsername.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub txtPassword_Enter(sender As Object, e As EventArgs) Handles txtPassword.Enter
        If txtPassword.Text = "Password" Then
            txtPassword.Text = ""
            txtPassword.ForeColor = Color.Black
            txtPassword.PasswordChar = "*"c
        End If
    End Sub

    Private Sub txtPassword_Leave(sender As Object, e As EventArgs) Handles txtPassword.Leave
        If String.IsNullOrWhiteSpace(txtPassword.Text) Then
            txtPassword.Text = "Password"
            txtPassword.ForeColor = Color.Gray
            txtPassword.PasswordChar = ControlChars.NullChar
        End If
    End Sub

#End Region

#Region "UI behavior"

    Private Sub txtPassword_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPassword.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnLogin.PerformClick()
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub btnLogin_MouseEnter(sender As Object, e As EventArgs) Handles btnLogin.MouseEnter
        btnLogin.BackColor = Color.FromArgb(0, 100, 195)
    End Sub

    Private Sub btnLogin_MouseLeave(sender As Object, e As EventArgs) Handles btnLogin.MouseLeave
        btnLogin.BackColor = Color.FromArgb(0, 120, 215)
    End Sub

#End Region

#Region "Login logic"

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username = If(txtUsername.Text = "Username", "", txtUsername.Text.Trim())
        Dim password = If(txtPassword.Text = "Password", "", txtPassword.Text.Trim())

        Try
            Dim user = userDAL.GetUser(username, password)

            If user Is Nothing Then
                txtUsername.BackColor = Color.FromArgb(255, 204, 204)
                txtPassword.BackColor = Color.FromArgb(255, 204, 204)
                MessageBox.Show("Invalid username or password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtUsername.BackColor = Color.White
                txtPassword.BackColor = Color.White
                Return
            End If

            If user.RoleID = 1 Then
                Using twoFactorForm As New TwoFactorForm()
                    If twoFactorForm.ShowDialog() <> DialogResult.OK Then
                        Return
                    End If

                    If twoFactorForm.TwoFactorPassword <> user.TwoFactorPassword Then
                        MessageBox.Show("Second password incorrect!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Return
                    End If
                End Using
            End If


            If user.RoleID = 1 OrElse user.RoleID = 2 Then
                If String.IsNullOrEmpty(user.Email) Then
                    MessageBox.Show("User email is missing. Cannot send OTP.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                Try
                    OtpHelper.SendOtpToUser(user)
                    MessageBox.Show("An OTP has been sent to your email. Please check and enter it.", "OTP Sent", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As Exception
                    MessageBox.Show("Failed to send OTP: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End Try

                Using otpForm As New OtpForm(user.UserID, Nothing)
                    If otpForm.ShowDialog() <> DialogResult.OK Then
                        MessageBox.Show("OTP verification failed or cancelled.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Return
                    End If
                End Using
            End If


            Dim mainForm As New MainForm(user)
            mainForm.Show()
            Me.Hide()

        Catch ex As Exception
            MessageBox.Show("Login error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub




#End Region

End Class
