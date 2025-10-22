Imports System.Data.SqlClient

Public Class UserDAL
    Public Function GetUser(username As String, password As String) As User
        OpenConnection()
        Dim cmd As New SqlCommand("SELECT * FROM Users WHERE Username=@u AND Password=@p", conn)
        cmd.Parameters.AddWithValue("@u", username)
        cmd.Parameters.AddWithValue("@p", password)

        Dim reader As SqlDataReader = cmd.ExecuteReader()
        Dim user As User = Nothing

        If reader.HasRows Then
            reader.Read()
            user = New User With {
                .UserID = reader("UserID"),
                .Username = reader("Username").ToString(),
                .Password = reader("Password").ToString(),
                .RoleID = reader("RoleID"),
                .TwoFactorPassword = If(reader("TwoFactorPassword") Is DBNull.Value, Nothing, reader("TwoFactorPassword").ToString()),
                .Email = If(reader("Email") Is DBNull.Value, Nothing, reader("Email").ToString())
            }
        End If

        reader.Close()
        CloseConnection()
        Return user
    End Function
    Public Function GetAllUsers() As List(Of User)
        OpenConnection()
        Dim cmd As New SqlCommand("
            SELECT u.UserID, u.Username, u.Password, u.RoleID, 
                   u.TwoFactorPassword, u.Email, r.RoleName 
            FROM Users u 
            LEFT JOIN Roles r ON u.RoleID = r.RoleID
        ", conn)

        Dim reader As SqlDataReader = cmd.ExecuteReader()
        Dim users As New List(Of User)

        While reader.Read()
            Dim user As New User With {
                .UserID = reader("UserID"),
                .Username = reader("Username").ToString(),
                .Password = reader("Password").ToString(),
                .RoleID = reader("RoleID"),
                .TwoFactorPassword = If(reader("TwoFactorPassword") Is DBNull.Value, Nothing, reader("TwoFactorPassword").ToString()),
                .Email = If(reader("Email") Is DBNull.Value, Nothing, reader("Email").ToString()),
                .RoleName = If(reader("RoleName") Is DBNull.Value, Nothing, reader("RoleName").ToString())
            }
            users.Add(user)
        End While

        reader.Close()
        CloseConnection()
        Return users
    End Function

    Public Sub CreateUser(u As User)
        OpenConnection()
        Dim cmd As New SqlCommand("
            INSERT INTO Users (Username, Password, RoleID, TwoFactorPassword, Email) 
            VALUES (@username, @password, @role, @twoPass, @Email)
        ", conn)

        cmd.Parameters.AddWithValue("@username", u.Username)
        cmd.Parameters.AddWithValue("@password", u.Password)
        cmd.Parameters.AddWithValue("@role", u.RoleID)
        cmd.Parameters.AddWithValue("@twoPass", If(String.IsNullOrEmpty(u.TwoFactorPassword), DBNull.Value, u.TwoFactorPassword))
        cmd.Parameters.AddWithValue("@Email", If(String.IsNullOrEmpty(u.Email), DBNull.Value, u.Email))

        cmd.ExecuteNonQuery()
        CloseConnection()
    End Sub

    Public Sub UpdateUser(u As User)
        OpenConnection()
        Dim cmd As New SqlCommand("
            UPDATE Users 
            SET Username=@username, Password=@password, RoleID=@role, 
                TwoFactorPassword=@twoPass, Email=@Email 
            WHERE UserID=@id
        ", conn)

        cmd.Parameters.AddWithValue("@id", u.UserID)
        cmd.Parameters.AddWithValue("@username", u.Username)
        cmd.Parameters.AddWithValue("@password", u.Password)
        cmd.Parameters.AddWithValue("@role", u.RoleID)
        cmd.Parameters.AddWithValue("@twoPass", If(String.IsNullOrEmpty(u.TwoFactorPassword), DBNull.Value, u.TwoFactorPassword))
        cmd.Parameters.AddWithValue("@Email", If(String.IsNullOrEmpty(u.Email), DBNull.Value, u.Email))

        cmd.ExecuteNonQuery()
        CloseConnection()
    End Sub

    Public Sub DeleteUser(userID As Integer)
        OpenConnection()
        Dim cmd As New SqlCommand("DELETE FROM Users WHERE UserID=@id", conn)
        cmd.Parameters.AddWithValue("@id", userID)
        cmd.ExecuteNonQuery()
        CloseConnection()
    End Sub

    Public Function GetUserCount() As Integer
        OpenConnection()
        Dim cmd As New SqlCommand("SELECT COUNT(*) FROM Users", conn)
        Dim count = Convert.ToInt32(cmd.ExecuteScalar())
        CloseConnection()
        Return count
    End Function

    Public Function GetAdminUser() As User
        Dim admin As User = Nothing  ' Initialize to Nothing

        OpenConnection()  ' Open your connection here

        Using cmd As New SqlCommand("SELECT TOP 1 UserID, Username, Email FROM Users WHERE RoleID = 1", conn)
            Using reader = cmd.ExecuteReader()
                If reader.Read() Then
                    admin = New User With {
                        .UserID = Convert.ToInt32(reader("UserID")),
                        .Username = reader("Username").ToString(),
                        .Email = If(reader("Email") Is DBNull.Value, Nothing, reader("Email").ToString())
                    }
                End If
            End Using
        End Using

        CloseConnection()
        Return admin
    End Function

End Class
