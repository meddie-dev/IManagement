Imports System.Security.Cryptography

Public Module OtpHelper
    Private gmailHelper As New GmailServiceHelper()

    ' Generate a 6-digit OTP
    Public Function GenerateOtp() As String
        Dim rng As New RNGCryptoServiceProvider()
        Dim bytes(3) As Byte
        rng.GetBytes(bytes)
        Dim number As UInteger = BitConverter.ToUInt32(bytes, 0) Mod 1000000
        Return number.ToString("D6")
    End Function

    ' Send OTP to user email
    Public Sub SendOtpToUser(user As User)
        Dim otpCode As String = GenerateOtp()
        Dim expiresAt As DateTime = DateTime.UtcNow.AddMinutes(5)

        OtpManager.SetOtpForUser(user.UserID, otpCode, expiresAt)

        Dim bodyHtml As String = $"
            <h3>Inventory Login OTP</h3>
            <p>Hello <b>{user.Username}</b>,</p>
            <p>Your OTP code is: <b style='font-size:18px;color:#007bff'>{otpCode}</b></p>
            <p>This OTP will expire at <b>{expiresAt.ToLocalTime()}</b>.</p>
        "

        Try
            gmailHelper.SendEmail("accessoriesmotor30@gmail.com", user.Email, "Your Login OTP", bodyHtml)
        Catch ex As Exception
            MessageBox.Show("Error sending OTP: " & ex.Message)
        End Try
    End Sub
End Module
