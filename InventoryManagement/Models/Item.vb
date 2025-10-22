Public Class Item
    Public Property ItemID As Integer
    Public Property ItemName As String
    Public Property CategoryID As Integer

    Private _quantity As Integer
    Public Property Quantity As Integer
        Get
            Return _quantity
        End Get
        Set(value As Integer)
            _quantity = value
            _reorderLevel = CalculateReorderLevel(_quantity)
        End Set
    End Property

    Private _reorderLevel As Integer
    Public ReadOnly Property ReorderLevel As Integer
        Get
            Return _reorderLevel
        End Get
    End Property
    Public Property Price As Decimal
    Public Property IsArchived As Boolean
    Public Property DateAdded As DateTime

    Public Property Batches As List(Of ItemBatch)

    Public ReadOnly Property NewStockQty As Integer
        Get
            If Batches Is Nothing Then Return 0
            Return Batches.Where(Function(b) b.DateAdded >= DateTime.Now.AddMonths(-1)).Sum(Function(b) b.Quantity)
        End Get
    End Property

    Public ReadOnly Property OldStockQty As Integer
        Get
            If Batches Is Nothing Then Return 0
            Return Batches.Where(Function(b) b.DateAdded < DateTime.Now.AddMonths(-1)).Sum(Function(b) b.Quantity)
        End Get
    End Property

    Private Function CalculateReorderLevel(qty As Integer) As Integer
        Dim maxStock As Integer = 100

        Dim level As Integer = Math.Ceiling(qty / maxStock * 10)
        level = 10 - level + 1

        If level < 1 Then level = 1
        If level > 10 Then level = 10

        Return level
    End Function
End Class

Public Class ItemBatch
    Public Property BatchID As Integer
    Public Property ItemID As Integer
    Public Property Quantity As Integer
    Public Property DateAdded As DateTime
End Class
