Imports System.Windows.Forms
Imports InventoryManagement

Public Class DashboardForm
    Private itemDAL As New ItemDAL()
    Private userDAL As New UserDAL()
    Private archiveDAL As New ArchiveDAL()

    Public Sub New()
        InitializeComponent()
        LoadDashboardData()
    End Sub

    Private Sub DashboardForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadDashboardData()
    End Sub

    Private Sub LoadDashboardData()
        Try
            Dim totalItems = itemDAL.GetItemCount()
            Dim totalUsers = userDAL.GetUserCount()
            Dim totalArchives = archiveDAL.GetArchiveCount()
            Dim oldStockCount = itemDAL.GetOldStockCount()
            Dim newStockCount = itemDAL.GetNewStockCount()
            Dim lowStockCount = itemDAL.GetLowStockCount()

            lblTotalItems.Text = totalItems.ToString()
            lblTotalUsers.Text = totalUsers.ToString()
            lblTotalArchives.Text = totalArchives.ToString()
            lblOldStock.Text = oldStockCount.ToString()
            lblNewStock.Text = newStockCount.ToString()
            lblLowStock.Text = lowStockCount.ToString()

            If lowStockCount > 0 Then
                lblLowStock.BackColor = Color.FromArgb(255, 204, 204)
                lblLowStock.ForeColor = Color.Black
            Else
                lblLowStock.BackColor = Color.White
                lblLowStock.ForeColor = Color.Black
            End If

        Catch ex As Exception
            MessageBox.Show("Error loading dashboard data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadDashboardData()
    End Sub

    Private Sub btnRefresh_MouseEnter(sender As Object, e As EventArgs) Handles btnRefresh.MouseEnter
        btnRefresh.BackColor = Color.FromArgb(0, 100, 195)
    End Sub

    Private Sub btnRefresh_MouseLeave(sender As Object, e As EventArgs) Handles btnRefresh.MouseLeave
        btnRefresh.BackColor = Color.FromArgb(0, 120, 215)
    End Sub
End Class