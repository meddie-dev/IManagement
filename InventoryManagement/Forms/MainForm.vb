Imports System.Windows.Forms
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Tab

Public Class MainForm
    Private currentUser As User

    Public Sub New(user As User)
        InitializeComponent()
        currentUser = user
        lblUser.Text = $"Welcome, {user.Username}"
    End Sub

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadDashboardTab()
        LoadItemsTab()
        If currentUser.RoleID = 1 Then
            LoadUsersTab()
            LoadArchivesTab()
            LoadReportsTab()
        ElseIf currentUser.RoleID = 2 Then
            tabControl1.TabPages.Remove(tabUsers)
            tabControl1.TabPages.Remove(tabArchive)
            tabControl1.TabPages.Remove(tabReports)
        End If
    End Sub

    Private Sub LoadDashboardTab()
        tabDashboard.Controls.Clear()
        Dim dashboardForm As New DashboardForm()
        dashboardForm.TopLevel = False
        dashboardForm.Dock = DockStyle.Fill
        tabDashboard.Controls.Add(dashboardForm)
        dashboardForm.Show()
    End Sub

    Private Sub LoadItemsTab()
        tabItems.Controls.Clear()
        Dim itemsForm As New ItemsForm()
        itemsForm.TopLevel = False
        itemsForm.Dock = DockStyle.Fill
        tabItems.Controls.Add(itemsForm)
        itemsForm.Show()
    End Sub

    Private Sub LoadUsersTab()
        tabUsers.Controls.Clear()
        Dim usersForm As New UsersForm()
        usersForm.TopLevel = False
        usersForm.Dock = DockStyle.Fill
        tabUsers.Controls.Add(usersForm)
        usersForm.Show()
    End Sub

    Private Sub LoadArchivesTab()
        tabArchive.Controls.Clear()
        Dim archivesForm As New ArchiveForm()
        archivesForm.TopLevel = False
        archivesForm.Dock = DockStyle.Fill
        tabArchive.Controls.Add(archivesForm)
        archivesForm.Show()
    End Sub

    Private Sub LoadReportsTab()
        tabReports.Controls.Clear()
        Dim reportsForm As New ReportsForm()
        reportsForm.TopLevel = False
        reportsForm.Dock = DockStyle.Fill
        tabReports.Controls.Add(reportsForm)
        reportsForm.Show()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Me.Close()
        Dim loginForm As New Form1()
        loginForm.Show()
    End Sub

    Private Sub btnLogout_MouseEnter(sender As Object, e As EventArgs) Handles btnLogout.MouseEnter
        btnLogout.BackColor = Color.FromArgb(200, 200, 200)
    End Sub

    Private Sub btnLogout_MouseLeave(sender As Object, e As EventArgs) Handles btnLogout.MouseLeave
        btnLogout.BackColor = Color.FromArgb(220, 220, 220)
    End Sub
End Class