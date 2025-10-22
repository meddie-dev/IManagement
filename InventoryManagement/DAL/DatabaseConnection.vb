Imports System.Data.SqlClient

Module DatabaseConnection
    Public conn As New SqlConnection("Server=CVCLCO-300;Database=MotorcycleInventoryDB;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;")

    Public Sub OpenConnection()
        If conn Is Nothing Then
            conn = New SqlConnection("Server=CVCLCO-300;Database=MotorcycleInventoryDB;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;")
        End If

        If conn.State = ConnectionState.Closed Then
            conn.Open()
        End If
    End Sub

    Public Sub CloseConnection()
        If conn IsNot Nothing AndAlso conn.State = ConnectionState.Open Then
            conn.Close()
        End If
    End Sub
End Module
