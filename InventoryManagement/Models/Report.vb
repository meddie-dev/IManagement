Public Class Report
    Public Property LogID As Integer
    Public Property ItemID As Integer
    Public Property BatchID As Integer
    Public Property StockType As String
    Public Property ItemName As String
    Public Property OriginalQuantity As Integer
    Public Property NewQuantity As Integer
    Public Property OriginalPrice As Decimal
    Public Property NewPrice As Decimal
    Public Property ChangeDate As DateTime

    Public Function GetDelta() As Integer
        Return NewQuantity - OriginalQuantity
    End Function
End Class
