Imports System.Data.SqlClient

Public Class CategoryDAL
    Public Function GetAllCategories() As List(Of Category)
        Dim list As New List(Of Category)
        OpenConnection()
        Dim cmd As New SqlCommand("SELECT * FROM Categories WHERE IsArchived=0", conn)
        Dim reader = cmd.ExecuteReader()
        While reader.Read()
            list.Add(New Category With {
                .CategoryID = reader("CategoryID"),
                .CategoryName = reader("CategoryName").ToString(),
                .IsArchived = reader("IsArchived")
            })
        End While
        reader.Close()
        CloseConnection()
        Return list
    End Function
End Class
