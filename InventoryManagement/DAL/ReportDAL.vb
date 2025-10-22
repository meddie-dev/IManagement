Imports System.Data.SqlClient

Public Class ReportDAL
    Public Sub LogQuantityChange(conn As SqlConnection,
                                 itemID As Integer,
                                 batchID As Integer,
                                 stockType As String,
                                 itemName As String,
                                 originalQty As Integer,
                                 newQty As Integer,
                                 Optional originalPrice As Decimal = 0D,
                                 Optional newPrice As Decimal = 0D)

        Dim cmd As New SqlCommand("
            INSERT INTO Report 
            (ItemID, BatchID, StockType, ItemName, 
             OriginalQuantity, NewQuantity, 
             OriginalPrice, NewPrice, 
             ChangeDate)
            VALUES 
            (@itemID, @batchID, @stockType, @itemName, 
             @origQty, @newQty, 
             @origPrice, @newPrice, 
             @changeDate)
        ", conn)

        cmd.Parameters.AddWithValue("@itemID", itemID)
        cmd.Parameters.AddWithValue("@batchID", batchID)
        cmd.Parameters.AddWithValue("@stockType", stockType)
        cmd.Parameters.AddWithValue("@itemName", itemName)
        cmd.Parameters.AddWithValue("@origQty", originalQty)
        cmd.Parameters.AddWithValue("@newQty", newQty)
        cmd.Parameters.AddWithValue("@origPrice", originalPrice)
        cmd.Parameters.AddWithValue("@newPrice", newPrice)
        cmd.Parameters.AddWithValue("@changeDate", DateTime.Now)
        cmd.ExecuteNonQuery()
    End Sub

    Public Function GetQuantityChanges(startDate As DateTime, endDate As DateTime) As List(Of Report)
        Dim logs As New List(Of Report)
        OpenConnection()
        Dim cmd As New SqlCommand("
        SELECT ql.LogID, ql.ItemID, i.ItemName, ql.StockType, 
               ql.OriginalQuantity, ql.NewQuantity, 
               ql.OriginalPrice, ql.NewPrice, 
               ql.ChangeDate
        FROM Report ql
        INNER JOIN Items i ON ql.ItemID = i.ItemID
        WHERE ql.ChangeDate >= @startDate AND ql.ChangeDate <= @endDate
        ORDER BY ql.ChangeDate DESC
    ", conn)
        cmd.Parameters.AddWithValue("@startDate", startDate.Date)
        cmd.Parameters.AddWithValue("@endDate", endDate.Date.AddDays(1).AddSeconds(-1))
        Dim reader As SqlDataReader = cmd.ExecuteReader()
        While reader.Read()
            logs.Add(New Report With {
                .LogID = reader("LogID"),
                .ItemID = reader("ItemID"),
                .ItemName = reader("ItemName").ToString(),
                .StockType = reader("StockType").ToString(),
                .OriginalQuantity = reader("OriginalQuantity"),
                .NewQuantity = reader("NewQuantity"),
                .OriginalPrice = If(IsDBNull(reader("OriginalPrice")), 0D, reader("OriginalPrice")),
                .NewPrice = If(IsDBNull(reader("NewPrice")), 0D, reader("NewPrice")),
                .ChangeDate = reader("ChangeDate")
            })
        End While
        reader.Close()
        CloseConnection()
        Return logs
    End Function


End Class