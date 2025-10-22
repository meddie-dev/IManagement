Imports System.Text
Imports System.Threading.Tasks

Public Class OtpForm
    Inherits Form

    Private ReadOnly userId As Integer
    Private ReadOnly adminUser As User
    Private gmailHelper As New GmailServiceHelper()

    Public Sub New(userId As Integer, admin As User)
        Me.userId = userId
        Me.adminUser = admin
        InitializeComponent()
    End Sub

    Private Async Sub btnVerify_Click(sender As Object, e As EventArgs) Handles btnVerify.Click
        Dim input = txtOtp.Text.Trim()
        If String.IsNullOrEmpty(input) Then
            MessageBox.Show("Enter OTP.")
            Return
        End If

        Dim ok = OtpManager.VerifyOtp(userId, input)
        Dim attempts = OtpManager.GetAttempts(userId)

        If ok Then
            MessageBox.Show("OTP correct.")
            Me.DialogResult = DialogResult.OK
            Me.Close()
            Return
        Else
            If attempts >= 3 Then
                Dim log = OtpManager.GetAttemptsLog(userId)
                Dim sb As New StringBuilder()
                sb.AppendLine($"UserID: {userId} had 3 failed OTP attempts.")
                sb.AppendLine("Attempts timestamps (UTC):")
                For Each dt In log
                    sb.AppendLine(dt.ToString("yyyy-MM-dd HH:mm:ss"))
                Next

                Try
                    Dim senderEmail As String = "accessoriesmotor30@gmail.com"
                    Dim recipientEmail As String = adminUser.Email
                    Await Task.Run(Sub()
                                       gmailHelper.SendEmail(senderEmail, recipientEmail, "ALERT: 3 failed OTP attempts", sb.ToString())
                                   End Sub)
                    MessageBox.Show("Admin notified via email.")
                Catch ex As Exception
                    MessageBox.Show("Failed to send admin alert: " & ex.Message)
                End Try

                Me.DialogResult = DialogResult.Cancel
                Me.Close()
            Else
                MessageBox.Show($"Incorrect OTP. Attempts: {attempts} / 3")
            End If
        End If
    End Sub
End Class
