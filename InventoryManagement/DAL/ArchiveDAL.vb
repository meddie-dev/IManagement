Imports System.Data.SqlClient
Imports InventoryManagement
Imports InventoryManagement.InventoryManagement

Public Class ArchiveDAL
    Public Function GetAllArchivedItems() As List(Of Archive)
        Dim list As New List(Of Archive)
        OpenConnection()
        Dim cmd As New SqlCommand("SELECT * FROM Archive", conn)
        Dim reader = cmd.ExecuteReader()
        While reader.Read()
            list.Add(New Archive With {
                .ArchiveID = reader("ArchiveID"),
                .ItemID = reader("ItemID"),
                .ItemName = reader("ItemName").ToString(),
                .CategoryName = reader("CategoryName").ToString(),
                .Quantity = reader("Quantity"),
                .ArchivedDate = reader("ArchivedDate")
            })
        End While
        reader.Close()
        CloseConnection()
        Return list
    End Function


    Public Sub UnarchiveItem(archiveID As Integer)
        OpenConnection()

        Dim cmdMaxID As New SqlCommand("SELECT ISNULL(MAX(ItemID), 0) + 1 FROM Items", conn)
        Dim nextID As Integer = CInt(cmdMaxID.ExecuteScalar())

        Dim cmdInsert As New SqlCommand("
        INSERT INTO Items (ItemID, ItemName, CategoryID, Quantity, ReorderLevel, IsArchived, DateAdded)
        SELECT 
            @id,
            a.ItemName,
            ISNULL(c.CategoryID, 0),
            a.Quantity,
            CASE 
                WHEN a.Quantity >= 10 THEN 1
                WHEN a.Quantity <= 0 THEN 10
                ELSE 11 - a.Quantity
            END,
            0,        -- IsArchived
            GETDATE() -- DateAdded
        FROM Archive a
        LEFT JOIN Categories c ON c.CategoryName = a.CategoryName
        WHERE a.ArchiveID = @archiveID
    ", conn)
        cmdInsert.Parameters.AddWithValue("@id", nextID)
        cmdInsert.Parameters.AddWithValue("@archiveID", archiveID)
        cmdInsert.ExecuteNonQuery()

        Dim cmdDelete As New SqlCommand("DELETE FROM Archive WHERE ArchiveID = @archiveID", conn)
        cmdDelete.Parameters.AddWithValue("@archiveID", archiveID)
        cmdDelete.ExecuteNonQuery()

        CloseConnection()
    End Sub


    Public Function GetArchiveCount() As Integer
        OpenConnection()
        Dim cmd As New SqlCommand("SELECT COUNT(*) FROM Archive", conn)
        Dim count = Convert.ToInt32(cmd.ExecuteScalar())
        CloseConnection()
        Return count
    End Function
End Class