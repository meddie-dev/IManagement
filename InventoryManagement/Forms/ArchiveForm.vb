Imports System.Data.SqlClient
Imports InventoryManagement.InventoryManagement

Public Class ArchiveForm
    Private archiveDAL As New ArchiveDAL()
    Private archiveList As List(Of Archive)

    Public Sub New()
        InitializeComponent()
        txtArchiveId.Text = "Archive ID"
        txtArchiveId.ForeColor = Color.Gray
        txtItemId.Text = "Item ID"
        txtItemId.ForeColor = Color.Gray
        txtItemName.Text = "Item Name"
        txtItemName.ForeColor = Color.Gray
        txtCategoryName.Text = "Category"
        txtCategoryName.ForeColor = Color.Gray
        txtQuantity.Text = "Quantity"
        txtQuantity.ForeColor = Color.Gray
        txtArchivedDate.Text = "Archived Date"
        txtArchivedDate.ForeColor = Color.Gray
    End Sub

    Private Sub ArchiveForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadArchive()
    End Sub

    Private Sub LoadArchive()
        Try
            If dgvArchive Is Nothing Then
                MessageBox.Show("dgvArchive is Nothing (DataGridView not initialized).")
                Return
            End If
            If archiveDAL Is Nothing Then
                MessageBox.Show("archiveDAL is Nothing.")
                Return
            End If
            If conn Is Nothing Then
                MessageBox.Show("Database connection is Nothing.")
                Return
            End If

            archiveList = archiveDAL.GetAllArchivedItems()
            dgvArchive.DataSource = archiveList
            ClearInputs()
        Catch ex As Exception
            MessageBox.Show("Error loading archives: " & ex.Message)
        End Try
    End Sub

    Private Sub dgvArchive_SelectionChanged(sender As Object, e As EventArgs) Handles dgvArchive.SelectionChanged
        If dgvArchive.SelectedRows.Count > 0 Then
            Dim selectedRow = dgvArchive.SelectedRows(0)
            txtArchiveId.Text = selectedRow.Cells("ArchiveID").Value.ToString()
            txtArchiveId.ForeColor = Color.Black
            txtItemId.Text = selectedRow.Cells("ItemID").Value.ToString()
            txtItemId.ForeColor = Color.Black
            txtItemName.Text = selectedRow.Cells("ItemName").Value.ToString()
            txtItemName.ForeColor = Color.Black
            txtCategoryName.Text = selectedRow.Cells("CategoryName").Value.ToString()
            txtCategoryName.ForeColor = Color.Black
            txtQuantity.Text = selectedRow.Cells("Quantity").Value.ToString()
            txtQuantity.ForeColor = Color.Black
            txtArchivedDate.Text = selectedRow.Cells("ArchivedDate").Value.ToString()
            txtArchivedDate.ForeColor = Color.Black
        Else
            ClearInputs()
        End If
    End Sub

    Private Sub ClearInputs()
        txtArchiveId.Text = "Archive ID"
        txtArchiveId.ForeColor = Color.Gray
        txtItemId.Text = "Item ID"
        txtItemId.ForeColor = Color.Gray
        txtItemName.Text = "Item Name"
        txtItemName.ForeColor = Color.Gray
        txtCategoryName.Text = "Category"
        txtCategoryName.ForeColor = Color.Gray
        txtQuantity.Text = "Quantity"
        txtQuantity.ForeColor = Color.Gray
        txtArchivedDate.Text = "Archived Date"
        txtArchivedDate.ForeColor = Color.Gray
    End Sub

    Private Sub btnUnarchive_Click(sender As Object, e As EventArgs) Handles btnUnarchive.Click
        If dgvArchive.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select an item to unarchive.")
            Return
        End If

        Dim archiveID As Integer = CInt(dgvArchive.SelectedRows(0).Cells("ArchiveID").Value)
        If MessageBox.Show("Are you sure you want to unarchive this item?", "Confirm Unarchive", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            archiveDAL.UnarchiveItem(archiveID)
            MessageBox.Show("Item unarchived successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadArchive()
        End If
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        If archiveList IsNot Nothing AndAlso archiveList.Count > 0 Then
            Utils.ExcelExport.ExportToExcel(archiveList)
        Else
            MessageBox.Show("No data to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearInputs()
        dgvArchive.ClearSelection()
        LoadArchive()
    End Sub

    Private Sub dgvArchive_KeyDown(sender As Object, e As KeyEventArgs) Handles dgvArchive.KeyDown
        If e.KeyCode = Keys.Enter AndAlso dgvArchive.SelectedRows.Count > 0 Then
            btnUnarchive.PerformClick()
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub btnUnarchive_MouseEnter(sender As Object, e As EventArgs) Handles btnUnarchive.MouseEnter
        btnUnarchive.BackColor = Color.FromArgb(0, 100, 195)
    End Sub

    Private Sub btnUnarchive_MouseLeave(sender As Object, e As EventArgs) Handles btnUnarchive.MouseLeave
        btnUnarchive.BackColor = Color.FromArgb(0, 120, 215)
    End Sub

    Private Sub btnExport_MouseEnter(sender As Object, e As EventArgs) Handles btnExport.MouseEnter
        btnExport.BackColor = Color.FromArgb(20, 140, 60)
    End Sub

    Private Sub btnExport_MouseLeave(sender As Object, e As EventArgs) Handles btnExport.MouseLeave
        btnExport.BackColor = Color.FromArgb(40, 167, 69)
    End Sub

    Private Sub btnClear_MouseEnter(sender As Object, e As EventArgs) Handles btnClear.MouseEnter
        btnClear.BackColor = Color.FromArgb(200, 200, 200)
    End Sub

    Private Sub btnClear_MouseLeave(sender As Object, e As EventArgs) Handles btnClear.MouseLeave
        btnClear.BackColor = Color.FromArgb(220, 220, 220)
    End Sub


End Class