Imports System.Collections.Concurrent

Public Class OtpInfo
    Public Property Otp As String
    Public Property ExpiresAt As DateTime
    Public Property Attempts As Integer = 0
    Public Property AttemptsLog As New List(Of DateTime)()
End Class

Public Module OtpManager
    Private ReadOnly store As New ConcurrentDictionary(Of Integer, OtpInfo)()

    Public Sub SetOtpForUser(userId As Integer, otp As String, expiresAt As DateTime)
        store(userId) = New OtpInfo With {
            .Otp = otp,
            .ExpiresAt = expiresAt,
            .Attempts = 0
        }
    End Sub

    Public Function VerifyOtp(userId As Integer, inputOtp As String) As Boolean
        Dim info As OtpInfo = Nothing
        If store.TryGetValue(userId, info) Then
            info.Attempts += 1
            info.AttemptsLog.Add(DateTime.UtcNow)
            If DateTime.UtcNow > info.ExpiresAt Then
                Return False
            End If
            If info.Otp = inputOtp Then
                store.TryRemove(userId, Nothing)
                Return True
            End If
            Return False
        End If
        Return False
    End Function

    Public Function GetAttempts(userId As Integer) As Integer
        Dim info As OtpInfo = Nothing
        If store.TryGetValue(userId, info) Then
            Return info.Attempts
        End If
        Return 0
    End Function

    Public Function GetAttemptsLog(userId As Integer) As List(Of DateTime)
        Dim info As OtpInfo = Nothing
        If store.TryGetValue(userId, info) Then
            Return info.AttemptsLog
        End If
        Return New List(Of DateTime)()
    End Function
End Module
