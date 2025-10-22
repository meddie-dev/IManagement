Imports System.Data.SqlClient

Public Class ItemsForm
    Private itemDAL As New ItemDAL()
    Private itemsList As List(Of Item)

    Public Sub New()
        InitializeComponent()
        txtId.Text = "Item ID"
        txtId.ForeColor = Color.Gray
        txtName.Text = "Item Name"
        txtName.ForeColor = Color.Gray
        txtStock.Text = "Quantity"
        txtStock.ForeColor = Color.Gray
        txtReorder.Text = "10"
        txtPrice.Text = "Price"
        txtPrice.ForeColor = Color.Gray
        txtReorder.ForeColor = Color.Gray
        txtCategoryId.Text = "Category ID"
        txtCategoryId.ForeColor = Color.Gray
        txtDateAdded.Text = "Date Added"
        txtDateAdded.ForeColor = Color.Gray
    End Sub

    Private Sub ItemsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadItems()
    End Sub

    Private Sub LoadItems()
        itemsList = itemDAL.GetAllItemsWithBatches()

        For Each itm In itemsList
            Dim q = itm.Quantity
            itm.Quantity = q
        Next

        dgvItems.DataSource = Nothing
        dgvItems.Columns.Clear()
        dgvItems.AutoGenerateColumns = False

        ' Add main columns
        dgvItems.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "ItemID", .HeaderText = "ID", .DataPropertyName = "ItemID"})
        dgvItems.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "ItemName", .HeaderText = "Item Name", .DataPropertyName = "ItemName"})
        dgvItems.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "CategoryID", .HeaderText = "Category ID", .DataPropertyName = "CategoryID"})
        dgvItems.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "Quantity", .HeaderText = "Quantity", .DataPropertyName = "Quantity"})
        dgvItems.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "ReorderLevel", .HeaderText = "Reorder Level", .DataPropertyName = "ReorderLevel", .ReadOnly = True})
        dgvItems.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "Price", .HeaderText = "Price", .DataPropertyName = "Price"})
        dgvItems.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "NewStockQty", .HeaderText = "New Stock", .DataPropertyName = "NewStockQty"})
        dgvItems.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "OldStockQty", .HeaderText = "Old Stock", .DataPropertyName = "OldStockQty"})
        dgvItems.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "DateAdded", .HeaderText = "Date Added", .DataPropertyName = "DateAdded"})

        dgvItems.DataSource = itemsList
        HighlightLowStock()
        ClearInputs()
    End Sub

    Private Sub HighlightLowStock()
        For Each row As DataGridViewRow In dgvItems.Rows
            If Not row.IsNewRow Then
                Dim quantity = CInt(row.Cells("Quantity").Value)
                If quantity <= 10 Then
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 204, 204)
                Else
                    row.DefaultCellStyle.BackColor = Color.White
                End If
            End If
        Next
    End Sub

    Private Sub dgvItems_SelectionChanged(sender As Object, e As EventArgs) Handles dgvItems.SelectionChanged
        If dgvItems.SelectedRows.Count > 0 Then
            Dim selectedRow = dgvItems.SelectedRows(0)
            txtId.Text = selectedRow.Cells("ItemID").Value.ToString()
            txtId.ForeColor = Color.Black
            txtName.Text = selectedRow.Cells("ItemName").Value.ToString()
            txtName.ForeColor = Color.Black
            txtStock.Text = selectedRow.Cells("Quantity").Value.ToString()
            txtStock.ForeColor = Color.Black
            txtReorder.Text = selectedRow.Cells("ReorderLevel").Value.ToString()
            txtReorder.ForeColor = Color.Black
            txtPrice.Text = selectedRow.Cells("Price").Value.ToString()
            txtPrice.ForeColor = Color.Black
            txtCategoryId.Text = selectedRow.Cells("CategoryID").Value.ToString()
            txtCategoryId.ForeColor = Color.Black
            txtDateAdded.Text = selectedRow.Cells("DateAdded").Value.ToString()
            txtDateAdded.ForeColor = Color.Black
        Else
            ClearInputs()
        End If
    End Sub

    Private Sub ClearInputs()
        txtId.Text = "Item ID"
        txtId.ForeColor = Color.Gray
        txtName.Text = "Item Name"
        txtName.ForeColor = Color.Gray
        txtStock.Text = "Quantity"
        txtStock.ForeColor = Color.Gray
        txtReorder.Text = "10"
        txtPrice.Text = "Price"
        txtPrice.ForeColor = Color.Gray
        txtReorder.ForeColor = Color.Gray
        txtCategoryId.Text = "Category ID"
        txtCategoryId.ForeColor = Color.Gray
        txtDateAdded.Text = "Date Added"
        txtDateAdded.ForeColor = Color.Gray
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If txtName.Text = "Item Name" OrElse String.IsNullOrWhiteSpace(txtName.Text) Then
                MessageBox.Show("Item name is required.")
                txtName.BackColor = Color.FromArgb(255, 204, 204)
                Return
            End If

            Dim newQty As Integer
            If txtStock.Text = "Quantity" OrElse Not Integer.TryParse(txtStock.Text, newQty) Then
                MessageBox.Show("Quantity must be a valid number.")
                txtStock.BackColor = Color.FromArgb(255, 204, 204)
                Return
            End If

            Dim reorderLevel As Integer
            If txtReorder.Text = "Reorder Level" OrElse Not Integer.TryParse(txtReorder.Text, reorderLevel) Then
                MessageBox.Show("Reorder level must be a valid number.")
                txtReorder.BackColor = Color.FromArgb(255, 204, 204)
                Return
            End If

            Dim categoryId As Integer
            If txtCategoryId.Text = "Category ID" OrElse Not Integer.TryParse(txtCategoryId.Text, categoryId) Then
                MessageBox.Show("Category ID must be a valid number.")
                txtCategoryId.BackColor = Color.FromArgb(255, 204, 204)
                Return
            End If

            Dim price As Decimal
            If txtPrice.Text = "Price" OrElse Not Decimal.TryParse(txtPrice.Text, price) Then
                MessageBox.Show("Price must be a valid number.")
                txtPrice.BackColor = Color.FromArgb(255, 204, 204)
                Return
            End If

            OpenConnection()

            Dim checkCmd As New SqlCommand("
            SELECT COUNT(*) FROM Items 
            WHERE LOWER(ItemName) = LOWER(@name)
            AND (@id IS NULL OR ItemID <> @id)
        ", conn)

            Dim currentId As Integer? = Nothing
            If Not String.IsNullOrWhiteSpace(txtId.Text) AndAlso txtId.Text <> "Item ID" Then
                currentId = Convert.ToInt32(txtId.Text)
            End If

            checkCmd.Parameters.AddWithValue("@name", txtName.Text.Trim())
            checkCmd.Parameters.AddWithValue("@id", If(currentId, DBNull.Value))

            Dim duplicateCount As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())
            If duplicateCount > 0 Then
                MessageBox.Show("An item with this name already exists.", "Duplicate Name", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtName.BackColor = Color.FromArgb(255, 204, 204)
                CloseConnection()
                Return
            End If

            Dim reportDal As New ReportDAL()

            If String.IsNullOrEmpty(txtId.Text) OrElse txtId.Text = "Item ID" Then
                Dim newId As Integer = GetNextItemID()

                Dim insertCmd As New SqlCommand("
                INSERT INTO Items (ItemID, ItemName, CategoryID, Quantity, ReorderLevel, Price, IsArchived, DateAdded)
                VALUES (@id, @n, @c, @q, @r, @p, 0, @d);
            ", conn)
                insertCmd.Parameters.AddWithValue("@id", newId)
                insertCmd.Parameters.AddWithValue("@n", txtName.Text)
                insertCmd.Parameters.AddWithValue("@c", categoryId)
                insertCmd.Parameters.AddWithValue("@q", newQty)
                insertCmd.Parameters.AddWithValue("@r", reorderLevel)
                insertCmd.Parameters.AddWithValue("@p", price)
                insertCmd.Parameters.AddWithValue("@d", DateTime.Now)
                insertCmd.ExecuteNonQuery()

                Dim batchCmd As New SqlCommand("
                INSERT INTO ItemStockBatches (ItemID, Quantity, DateAdded)
                VALUES (@id, @q, @d)
            ", conn)
                batchCmd.Parameters.AddWithValue("@id", newId)
                batchCmd.Parameters.AddWithValue("@q", newQty)
                batchCmd.Parameters.AddWithValue("@d", DateTime.Now)
                batchCmd.ExecuteNonQuery()

                reportDal.LogQuantityChange(conn, newId, 0, "New", txtName.Text, 0, newQty, 0D, price)

            Else
                Dim itemID As Integer = CInt(txtId.Text)

                Dim getCmd As New SqlCommand("SELECT Quantity, Price FROM Items WHERE ItemID=@id", conn)
                getCmd.Parameters.AddWithValue("@id", itemID)
                Dim reader As SqlDataReader = getCmd.ExecuteReader()
                Dim currentQty As Integer = 0
                Dim oldprc As Decimal = 0D
                If reader.Read() Then
                    currentQty = CInt(reader("Quantity"))
                    oldprc = CDec(reader("Price"))
                End If
                reader.Close()

                Dim updateCmd As New SqlCommand("
                UPDATE Items 
                SET Quantity=@q, ReorderLevel=@r, CategoryID=@c, Price=@p 
                WHERE ItemID=@id
            ", conn)
                updateCmd.Parameters.AddWithValue("@id", itemID)
                updateCmd.Parameters.AddWithValue("@q", newQty)
                updateCmd.Parameters.AddWithValue("@r", reorderLevel)
                updateCmd.Parameters.AddWithValue("@c", categoryId)
                updateCmd.Parameters.AddWithValue("@p", price)
                updateCmd.ExecuteNonQuery()

                Dim diff As Integer = newQty - currentQty
                If diff > 0 Then
                    Dim batchCmd As New SqlCommand("
                    INSERT INTO ItemStockBatches (ItemID, Quantity, DateAdded) 
                    VALUES (@id, @q, @d)
                ", conn)
                    batchCmd.Parameters.AddWithValue("@id", itemID)
                    batchCmd.Parameters.AddWithValue("@q", diff)
                    batchCmd.Parameters.AddWithValue("@d", DateTime.Now)
                    batchCmd.ExecuteNonQuery()

                    reportDal.LogQuantityChange(conn, itemID, 0, "New", txtName.Text, currentQty, newQty, oldprc, price)
                ElseIf diff < 0 Then
                    DeductStock(itemID, Math.Abs(diff), conn, txtName.Text)
                    reportDal.LogQuantityChange(conn, itemID, 0, "Old", txtName.Text, currentQty, newQty, oldprc, price)
                ElseIf oldprc <> price Then
                    reportDal.LogQuantityChange(conn, itemID, 0, "PriceChngd", txtName.Text, currentQty, currentQty, oldprc, price)
                End If
            End If

            CloseConnection()

            MessageBox.Show("Item saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtName.BackColor = Color.White
            txtStock.BackColor = Color.White
            txtReorder.BackColor = Color.White
            txtCategoryId.BackColor = Color.White
            txtPrice.BackColor = Color.White

            LoadItems()

        Catch ex As Exception
            MessageBox.Show("Error saving item: " & ex.Message)
        End Try
    End Sub



    Private Function GetNextItemID() As Integer
        Try
            If conn.State <> ConnectionState.Open Then
                OpenConnection()
            End If

            Dim cmd As New SqlCommand("SELECT MAX(ItemID) FROM Items", conn)
            Dim result = cmd.ExecuteScalar()

            If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                Return Convert.ToInt32(result) + 1
            Else
                Return 1
            End If

        Catch ex As Exception
            MessageBox.Show("Error generating next Item ID: " & ex.Message)
            Return 1 ' Default fallback
        End Try
    End Function



    Public Sub DeductStock(itemID As Integer, quantityToDeduct As Integer, conn As SqlConnection, itemName As String)
        Dim cmdGet As New SqlCommand("
        SELECT BatchID, Quantity, DateAdded 
        FROM ItemStockBatches 
        WHERE ItemID = @id AND Quantity > 0 
        ORDER BY DateAdded ASC
    ", conn)
        cmdGet.Parameters.AddWithValue("@id", itemID)
        Dim reader As SqlDataReader = cmdGet.ExecuteReader()

        Dim batches As New List(Of Tuple(Of Integer, Integer, DateTime))
        While reader.Read()
            batches.Add(Tuple.Create(CInt(reader("BatchID")), CInt(reader("Quantity")), CDate(reader("DateAdded"))))
        End While
        reader.Close()

        Dim remaining As Integer = quantityToDeduct
        Dim reportDal As New ReportDAL()

        For Each batch In batches
            If remaining <= 0 Then Exit For

            Dim batchID = batch.Item1
            Dim batchQty = batch.Item2
            Dim batchDate = batch.Item3

            Dim deductQty As Integer = Math.Min(batchQty, remaining)
            remaining -= deductQty

            Dim cmdUpdate As New SqlCommand("
            UPDATE ItemStockBatches 
            SET Quantity = Quantity - @d 
            WHERE BatchID = @id
        ", conn)
            cmdUpdate.Parameters.AddWithValue("@d", deductQty)
            cmdUpdate.Parameters.AddWithValue("@id", batchID)
            cmdUpdate.ExecuteNonQuery()

            Dim stockType As String = If(batchDate < DateTime.Now.AddMonths(-1), "Old", "New")

            reportDal.LogQuantityChange(conn, itemID, batchID, stockType, itemName, batchQty, batchQty - deductQty)
        Next

        Dim cmdUpdateTotal As New SqlCommand("
        UPDATE Items 
        SET Quantity = (SELECT ISNULL(SUM(Quantity),0) FROM ItemStockBatches WHERE ItemID=@id)
        WHERE ItemID=@id
    ", conn)
        cmdUpdateTotal.Parameters.AddWithValue("@id", itemID)
        cmdUpdateTotal.ExecuteNonQuery()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearInputs()
        dgvItems.ClearSelection()
        LoadItems()
    End Sub

    Private Sub btnArchive_Click(sender As Object, e As EventArgs) Handles btnArchive.Click
        If dgvItems.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select an item to archive.")
            Return
        End If
        Try
            Dim itemID = CInt(dgvItems.SelectedRows(0).Cells("ItemID").Value)
            If MessageBox.Show("Are you sure you want to archive this item?", "Confirm Archive", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                itemDAL.ArchiveItem(itemID)
                MessageBox.Show("Item archived successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadItems()
            End If
        Catch ex As Exception
            MessageBox.Show("Error archiving item: " & ex.Message)
        End Try
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        If itemsList IsNot Nothing AndAlso itemsList.Count > 0 Then
            Dim exportList = itemsList.Select(Function(i) New With {
            Key .ItemID = i.ItemID,
            Key .ItemName = i.ItemName,
            Key .CategoryID = i.CategoryID,
            Key .Quantity = i.Quantity,
            Key .ReorderLevel = i.ReorderLevel,
            Key .Price = i.Price,
            Key .NewStockQty = i.NewStockQty,
            Key .OldStockQty = i.OldStockQty,
            Key .DateAdded = i.DateAdded
        }).ToList()

            Utils.ExcelExport.ExportToExcel(exportList)
        Else
            MessageBox.Show("No data to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub


    Private Sub btnDelete_Click(sender As Object, e As EventArgs)
        If dgvItems.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select an item to delete.")
            Return
        End If
        Try
            Dim itemID = CInt(dgvItems.SelectedRows(0).Cells("ItemID").Value)
            If MessageBox.Show("Are you sure you want to delete this item?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
                OpenConnection
                Dim cmd As New SqlCommand("DELETE FROM Items WHERE ItemID=@id", conn)
                cmd.Parameters.AddWithValue("@id", itemID)
                cmd.ExecuteNonQuery
                CloseConnection
                MessageBox.Show("Item deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadItems
            End If
        Catch ex As Exception
            MessageBox.Show("Error deleting item: " & ex.Message)
        End Try
    End Sub

    Private Sub txtStock_KeyDown(sender As Object, e As KeyEventArgs) Handles txtStock.KeyDown, txtName.KeyDown, txtReorder.KeyDown, txtCategoryId.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnSave.PerformClick()
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub dgvItems_KeyDown(sender As Object, e As KeyEventArgs) Handles dgvItems.KeyDown
        If e.KeyCode = Keys.Enter AndAlso dgvItems.SelectedRows.Count > 0 Then
            btnArchive.PerformClick()
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub btnSave_MouseEnter(sender As Object, e As EventArgs) Handles btnSave.MouseEnter
        btnSave.BackColor = Color.FromArgb(0, 100, 195)
    End Sub

    Private Sub btnSave_MouseLeave(sender As Object, e As EventArgs) Handles btnSave.MouseLeave
        btnSave.BackColor = Color.FromArgb(0, 120, 215)
    End Sub

    Private Sub btnClear_MouseEnter(sender As Object, e As EventArgs) Handles btnClear.MouseEnter
        btnClear.BackColor = Color.FromArgb(200, 200, 200)
    End Sub

    Private Sub btnClear_MouseLeave(sender As Object, e As EventArgs) Handles btnClear.MouseLeave
        btnClear.BackColor = Color.FromArgb(220, 220, 220)
    End Sub

    Private Sub btnArchive_MouseEnter(sender As Object, e As EventArgs) Handles btnArchive.MouseEnter
        btnArchive.BackColor = Color.FromArgb(200, 40, 60)
    End Sub

    Private Sub btnArchive_MouseLeave(sender As Object, e As EventArgs) Handles btnArchive.MouseLeave
        btnArchive.BackColor = Color.FromArgb(220, 53, 69)
    End Sub

    Private Sub btnExport_MouseEnter(sender As Object, e As EventArgs) Handles btnExport.MouseEnter
        btnExport.BackColor = Color.FromArgb(20, 140, 60)
    End Sub

    Private Sub btnExport_MouseLeave(sender As Object, e As EventArgs) Handles btnExport.MouseLeave
        btnExport.BackColor = Color.FromArgb(40, 167, 69)
    End Sub


End Class