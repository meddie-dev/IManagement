Partial Class ReportsForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents lblStartDate As Label
    Friend WithEvents dtpStartDate As DateTimePicker
    Friend WithEvents lblEndDate As Label
    Friend WithEvents dtpEndDate As DateTimePicker
    Friend WithEvents btnGenerateReport As Button
    Friend WithEvents dgvReport As DataGridView
    Friend WithEvents lblReportRange As Label
    Friend WithEvents btnExport As Button
    Friend WithEvents btnPrint As Button

    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.lblStartDate = New System.Windows.Forms.Label()
        Me.dtpStartDate = New System.Windows.Forms.DateTimePicker()
        Me.lblEndDate = New System.Windows.Forms.Label()
        Me.dtpEndDate = New System.Windows.Forms.DateTimePicker()
        Me.btnGenerateReport = New System.Windows.Forms.Button()
        Me.dgvReport = New System.Windows.Forms.DataGridView()
        Me.lblReportRange = New System.Windows.Forms.Label()
        Me.btnExport = New System.Windows.Forms.Button()
        Me.btnPrint = New System.Windows.Forms.Button()
        CType(Me.dgvReport, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        ' lblStartDate
        Me.lblStartDate.AutoSize = True
        Me.lblStartDate.Font = New Font("Segoe UI", 9.0F)
        Me.lblStartDate.Location = New Point(10, 15)
        Me.lblStartDate.Name = "lblStartDate"
        Me.lblStartDate.Size = New Size(70, 20)
        Me.lblStartDate.Text = "Start Date:"
        Me.lblStartDate.TabIndex = 0

        ' dtpStartDate
        Me.dtpStartDate.Font = New Font("Segoe UI", 9.0F)
        Me.dtpStartDate.Format = DateTimePickerFormat.Short
        Me.dtpStartDate.Location = New Point(90, 12)
        Me.dtpStartDate.Name = "dtpStartDate"
        Me.dtpStartDate.Size = New Size(140, 27)
        Me.dtpStartDate.TabIndex = 1

        ' lblEndDate
        Me.lblEndDate.AutoSize = True
        Me.lblEndDate.Font = New Font("Segoe UI", 9.0F)
        Me.lblEndDate.Location = New Point(250, 15)
        Me.lblEndDate.Name = "lblEndDate"
        Me.lblEndDate.Size = New Size(70, 20)
        Me.lblEndDate.Text = "End Date:"
        Me.lblEndDate.TabIndex = 2

        ' dtpEndDate
        Me.dtpEndDate.Font = New Font("Segoe UI", 9.0F)
        Me.dtpEndDate.Format = DateTimePickerFormat.Short
        Me.dtpEndDate.Location = New Point(330, 12)
        Me.dtpEndDate.Name = "dtpEndDate"
        Me.dtpEndDate.Size = New Size(140, 27)
        Me.dtpEndDate.TabIndex = 3

        ' btnGenerateReport
        Me.btnGenerateReport.BackColor = Color.FromArgb(0, 120, 215)
        Me.btnGenerateReport.FlatStyle = FlatStyle.Flat
        Me.btnGenerateReport.Font = New Font("Segoe UI", 9.0F)
        Me.btnGenerateReport.ForeColor = Color.White
        Me.btnGenerateReport.Location = New Point(490, 12)
        Me.btnGenerateReport.Name = "btnGenerateReport"
        Me.btnGenerateReport.Size = New Size(140, 32)
        Me.btnGenerateReport.TabIndex = 4
        Me.btnGenerateReport.Text = "Generate Report"
        Me.btnGenerateReport.FlatAppearance.BorderSize = 1
        Me.btnGenerateReport.FlatAppearance.BorderColor = Color.FromArgb(0, 100, 195)

        ' dgvReport
        Me.dgvReport.AllowUserToAddRows = False
        Me.dgvReport.AllowUserToDeleteRows = False
        Me.dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvReport.BackgroundColor = Color.White
        Me.dgvReport.BorderStyle = BorderStyle.FixedSingle
        Me.dgvReport.ColumnHeadersHeight = 30
        Me.dgvReport.Font = New Font("Segoe UI", 9.0F)
        Me.dgvReport.GridColor = Color.FromArgb(200, 200, 200)
        Me.dgvReport.Location = New Point(10, 50)
        Me.dgvReport.MultiSelect = False
        Me.dgvReport.Name = "dgvReport"
        Me.dgvReport.ReadOnly = True
        Me.dgvReport.RowHeadersWidth = 50
        Me.dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        Me.dgvReport.Size = New Size(912, 360)
        Me.dgvReport.TabIndex = 5

        ' lblReportRange
        Me.lblReportRange.AutoSize = True
        Me.lblReportRange.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        Me.lblReportRange.Location = New Point(10, 420)
        Me.lblReportRange.Name = "lblReportRange"
        Me.lblReportRange.Size = New Size(200, 20)
        Me.lblReportRange.Text = "Report for [Date Range]"
        Me.lblReportRange.TabIndex = 6

        ' btnExport
        Me.btnExport.BackColor = Color.FromArgb(40, 167, 69)
        Me.btnExport.FlatStyle = FlatStyle.Flat
        Me.btnExport.Font = New Font("Segoe UI", 9.0F)
        Me.btnExport.ForeColor = Color.White
        Me.btnExport.Location = New Point(10, 450)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New Size(140, 32)
        Me.btnExport.TabIndex = 7
        Me.btnExport.Text = "Export to Excel"
        Me.btnExport.FlatAppearance.BorderSize = 1
        Me.btnExport.FlatAppearance.BorderColor = Color.FromArgb(20, 140, 60)

        ' btnPrint
        Me.btnPrint.BackColor = Color.FromArgb(40, 167, 69)
        Me.btnPrint.FlatStyle = FlatStyle.Flat
        Me.btnPrint.Font = New Font("Segoe UI", 9.0F)
        Me.btnPrint.ForeColor = Color.White
        Me.btnPrint.Location = New Point(160, 450)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New Size(140, 32)
        Me.btnPrint.TabIndex = 8
        Me.btnPrint.Text = "Print Report"
        Me.btnPrint.FlatAppearance.BorderSize = 1
        Me.btnPrint.FlatAppearance.BorderColor = Color.FromArgb(20, 140, 60)

        ' ReportsForm
        Me.BackColor = Color.White
        Me.ClientSize = New Size(932, 550)
        Me.Controls.Add(Me.btnPrint)
        Me.Controls.Add(Me.btnExport)
        Me.Controls.Add(Me.lblReportRange)
        Me.Controls.Add(Me.dgvReport)
        Me.Controls.Add(Me.btnGenerateReport)
        Me.Controls.Add(Me.dtpEndDate)
        Me.Controls.Add(Me.lblEndDate)
        Me.Controls.Add(Me.dtpStartDate)
        Me.Controls.Add(Me.lblStartDate)
        Me.Font = New Font("Segoe UI", 9.0F)
        Me.FormBorderStyle = FormBorderStyle.None
        Me.Name = "ReportsForm"
        Me.Text = ""
        CType(Me.dgvReport, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub
End Class