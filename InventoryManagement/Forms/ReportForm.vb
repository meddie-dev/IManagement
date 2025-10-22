Public Class ReportsForm
    Private quantityLogDAL As New ReportDAL()
    Private changesList As List(Of Report)

    Public Sub New()
        InitializeComponent()
        dtpStartDate.Value = DateTime.Now.AddDays(-7)
        dtpEndDate.Value = DateTime.Now
    End Sub

    Private Sub ReportsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadReport()
    End Sub

    Private Sub LoadReport()
        Try
            If dgvReport Is Nothing Then
                MessageBox.Show("dgvReport is Nothing (DataGridView not initialized).")
                Return
            End If

            Dim startDate = dtpStartDate.Value
            Dim endDate = dtpEndDate.Value
            If endDate < startDate Then
                MessageBox.Show("End date must be after start date.")
                dtpEndDate.BackColor = Color.FromArgb(255, 204, 204)
                Return
            End If
            dtpEndDate.BackColor = SystemColors.Window

            Dim reportDal As New ReportDAL()
            changesList = reportDal.GetQuantityChanges(startDate, endDate)

            dgvReport.DataSource = Nothing
            dgvReport.Columns.Clear()
            dgvReport.AutoGenerateColumns = False

            dgvReport.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "LogID", .HeaderText = "Log ID", .DataPropertyName = "LogID"})
            dgvReport.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "ItemID", .HeaderText = "Item ID", .DataPropertyName = "ItemID"})
            dgvReport.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "ItemName", .HeaderText = "Item Name", .DataPropertyName = "ItemName"})
            dgvReport.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "StockType", .HeaderText = "Stock Type", .DataPropertyName = "StockType"})
            dgvReport.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "OriginalQuantity", .HeaderText = "Original Qty", .DataPropertyName = "OriginalQuantity"})
            dgvReport.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "NewQuantity", .HeaderText = "New Qty", .DataPropertyName = "NewQuantity"})
            dgvReport.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "ChangeDate", .HeaderText = "Change Date", .DataPropertyName = "ChangeDate"})

            dgvReport.DataSource = changesList

            lblReportRange.Text = $"Report for {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}"
        Catch ex As Exception
            MessageBox.Show("Error loading report: " & ex.Message)
        End Try
    End Sub


    Private Sub btnGenerateReport_Click(sender As Object, e As EventArgs) Handles btnGenerateReport.Click
        LoadReport()
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        If changesList IsNot Nothing AndAlso changesList.Count > 0 Then
            Utils.ExcelExport.ExportToExcel(changesList)
        Else
            MessageBox.Show("No data to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        If changesList IsNot Nothing AndAlso changesList.Count > 0 Then
            Utils.PrintUtils.PrintList(changesList, $"Quantity Change Report ({dtpStartDate.Value:yyyy-MM-dd} to {dtpEndDate.Value:yyyy-MM-dd})")
        Else
            MessageBox.Show("No data to print.", "Print", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub dtpStartDate_KeyDown(sender As Object, e As KeyEventArgs) Handles dtpStartDate.KeyDown, dtpEndDate.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnGenerateReport.PerformClick()
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub btnGenerateReport_MouseEnter(sender As Object, e As EventArgs) Handles btnGenerateReport.MouseEnter
        btnGenerateReport.BackColor = Color.FromArgb(0, 100, 195)
    End Sub

    Private Sub btnGenerateReport_MouseLeave(sender As Object, e As EventArgs) Handles btnGenerateReport.MouseLeave
        btnGenerateReport.BackColor = Color.FromArgb(0, 120, 215)
    End Sub

    Private Sub btnExport_MouseEnter(sender As Object, e As EventArgs) Handles btnExport.MouseEnter
        btnExport.BackColor = Color.FromArgb(20, 140, 60)
    End Sub

    Private Sub btnExport_MouseLeave(sender As Object, e As EventArgs) Handles btnExport.MouseLeave
        btnExport.BackColor = Color.FromArgb(40, 167, 69)
    End Sub

    Private Sub btnPrint_MouseEnter(sender As Object, e As EventArgs) Handles btnPrint.MouseEnter
        btnPrint.BackColor = Color.FromArgb(20, 140, 60)
    End Sub

    Private Sub btnPrint_MouseLeave(sender As Object, e As EventArgs) Handles btnPrint.MouseLeave
        btnPrint.BackColor = Color.FromArgb(40, 167, 69)
    End Sub
End Class