Imports System.Data.SqlClient

Public Class ItemDAL
    Public Function GetAllItemsWithBatches() As List(Of Item)
        Dim items As New List(Of Item)

        Try
            OpenConnection()

            ' Get items (including Price)
            Dim queryItems As String = "
            SELECT ItemID, ItemName, CategoryID, Quantity, Price, IsArchived, DateAdded
            FROM Items
            WHERE IsArchived = 0
            ORDER BY CategoryID, ItemName"

            Using cmdItems As New SqlCommand(queryItems, conn)
                Using readerItems As SqlDataReader = cmdItems.ExecuteReader()
                    While readerItems.Read()
                        Dim item As New Item With {
                        .ItemID = Convert.ToInt32(readerItems("ItemID")),
                        .ItemName = readerItems("ItemName").ToString(),
                        .CategoryID = Convert.ToInt32(readerItems("CategoryID")),
                        .Quantity = Convert.ToInt32(readerItems("Quantity")),
                        .Price = If(IsDBNull(readerItems("Price")), 0D, Convert.ToDecimal(readerItems("Price"))),
                        .IsArchived = Convert.ToBoolean(readerItems("IsArchived")),
                        .DateAdded = Convert.ToDateTime(readerItems("DateAdded")),
                        .Batches = New List(Of ItemBatch)
                    }
                        items.Add(item)
                    End While
                End Using
            End Using

            ' Get batches for items
            Dim queryBatches As String = "
            SELECT BatchID, ItemID, Quantity, DateAdded
            FROM ItemStockBatches"

            Using cmdBatches As New SqlCommand(queryBatches, conn)
                Using readerBatches As SqlDataReader = cmdBatches.ExecuteReader()
                    While readerBatches.Read()
                        Dim batch As New ItemBatch With {
                        .BatchID = Convert.ToInt32(readerBatches("BatchID")),
                        .ItemID = Convert.ToInt32(readerBatches("ItemID")),
                        .Quantity = Convert.ToInt32(readerBatches("Quantity")),
                        .DateAdded = Convert.ToDateTime(readerBatches("DateAdded"))
                    }

                        ' Attach batch to corresponding item
                        Dim parentItem = items.FirstOrDefault(Function(i) i.ItemID = batch.ItemID)
                        If parentItem IsNot Nothing Then
                            parentItem.Batches.Add(batch)
                        End If
                    End While
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error retrieving items and batches: " & ex.Message,
                        "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try

        Return items
    End Function


    Public Function GetNextItemID() As Integer
        OpenConnection()
        Dim cmd As New SqlCommand("SELECT ISNULL(MAX(ItemID),0)+1 FROM Items", conn)
        Dim nextId As Integer = Convert.ToInt32(cmd.ExecuteScalar())
        CloseConnection()
        Return nextId
    End Function


    Public Sub ArchiveItem(itemID As Integer)
        OpenConnection()

        Dim cmdArchive As New SqlCommand("
        INSERT INTO Archive (ItemID, ItemName, CategoryName, Quantity, ArchivedDate)
        SELECT I.ItemID, I.ItemName, C.CategoryName, I.Quantity, GETDATE()
        FROM Items I
        INNER JOIN Categories C ON I.CategoryID = C.CategoryID
        WHERE I.ItemID = @id
    ", conn)
        cmdArchive.Parameters.AddWithValue("@id", itemID)
        cmdArchive.ExecuteNonQuery()

        Dim cmdDelete As New SqlCommand("DELETE FROM Items WHERE ItemID = @id", conn)
        cmdDelete.Parameters.AddWithValue("@id", itemID)
        cmdDelete.ExecuteNonQuery()

        CloseConnection()
    End Sub


    Public Function GetItemCount() As Integer
        OpenConnection()
        Dim cmd As New SqlCommand("SELECT COUNT(*) FROM Items WHERE IsArchived=0", conn)
        Dim count = Convert.ToInt32(cmd.ExecuteScalar())
        CloseConnection()
        Return count
    End Function

    Public Function GetOldStockCount() As Integer
        OpenConnection()
        Dim cmd As New SqlCommand("
        SELECT ISNULL(SUM(Quantity), 0)
        FROM ItemStockBatches
        WHERE DateAdded < @threshold
    ", conn)
        cmd.Parameters.AddWithValue("@threshold", DateTime.Now.AddMonths(-1))
        Dim count = Convert.ToInt32(cmd.ExecuteScalar())
        CloseConnection()
        Return count
    End Function

    Public Function GetNewStockCount() As Integer
        OpenConnection()
        Dim cmd As New SqlCommand("
        SELECT ISNULL(SUM(Quantity), 0)
        FROM ItemStockBatches
        WHERE DateAdded >= @threshold
    ", conn)
        cmd.Parameters.AddWithValue("@threshold", DateTime.Now.AddMonths(-1))
        Dim count = Convert.ToInt32(cmd.ExecuteScalar())
        CloseConnection()
        Return count
    End Function


    Public Function GetLowStockCount() As Integer
        OpenConnection()
        Dim cmd As New SqlCommand("SELECT COUNT(*) FROM Items WHERE IsArchived=0 AND Quantity <= @threshold", conn)
        cmd.Parameters.AddWithValue("@threshold", 10)
        Dim count = Convert.ToInt32(cmd.ExecuteScalar())
        CloseConnection()
        Return count
    End Function
End Class
