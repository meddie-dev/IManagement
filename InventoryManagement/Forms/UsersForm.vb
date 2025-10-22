Imports System.Data.SqlClient

Public Class UsersForm
    Inherits Form

    Private userDAL As New UserDAL()
    Private usersList As List(Of User)
    Private rolesList As List(Of Role)

    Public Sub New()
        InitializeComponent()
        txtUserId.Text = "User ID"
        txtUserId.ForeColor = Color.Gray
        txtUsername.Text = "Username"
        txtUsername.ForeColor = Color.Gray
        txtPassword.Text = "Password"
        txtPassword.ForeColor = Color.Gray
        txtTwoPass.Text = "2nd Pass"
        txtTwoPass.ForeColor = Color.Gray
        txtEmail.Text = "Email"
        txtEmail.ForeColor = Color.Gray
        rolesList = New List(Of Role) From {
            New Role With {.RoleID = 1, .RoleName = "Admin"},
            New Role With {.RoleID = 2, .RoleName = "Staff"}
        }
        cmbRole.DataSource = rolesList
        cmbRole.DisplayMember = "RoleName"
        cmbRole.ValueMember = "RoleID"
        cmbRole.SelectedIndex = 0
    End Sub

    Private Sub UsersForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadUsers()
    End Sub

    Private Sub LoadUsers()
        Try
            If dgvUsers Is Nothing Then
                MessageBox.Show("dgvUsers is Nothing (DataGridView not initialized).")
                Return
            End If
            If userDAL Is Nothing Then
                MessageBox.Show("userDAL is Nothing.")
                Return
            End If
            If conn Is Nothing Then
                MessageBox.Show("Database connection is Nothing.")
                Return
            End If

            usersList = userDAL.GetAllUsers()
            dgvUsers.DataSource = usersList
            ClearInputs()
        Catch ex As Exception
            MessageBox.Show("Error loading users: " & ex.Message)
        End Try
    End Sub

    Private Sub dgvUsers_SelectionChanged(sender As Object, e As EventArgs) Handles dgvUsers.SelectionChanged
        If dgvUsers.SelectedRows.Count > 0 Then
            Dim selectedRow = dgvUsers.SelectedRows(0)
            txtUserId.Text = selectedRow.Cells("UserID").Value.ToString()
            txtUserId.ForeColor = Color.Black
            txtUsername.Text = selectedRow.Cells("Username").Value.ToString()
            txtUsername.ForeColor = Color.Black
            txtPassword.Text = selectedRow.Cells("Password").Value.ToString()
            txtPassword.ForeColor = Color.Black
            txtTwoPass.Text = If(selectedRow.Cells("TwoFactorPassword").Value IsNot Nothing, selectedRow.Cells("TwoFactorPassword").Value.ToString(), "2nd Pass")
            txtTwoPass.ForeColor = If(selectedRow.Cells("TwoFactorPassword").Value IsNot Nothing, Color.Black, Color.Gray)
            txtEmail.Text = If(selectedRow.Cells("Email").Value IsNot Nothing, selectedRow.Cells("Email").Value.ToString(), "Email")
            txtEmail.ForeColor = If(txtEmail.Text = "Email", Color.Gray, Color.Black)
            cmbRole.SelectedValue = CInt(selectedRow.Cells("RoleID").Value)
        Else
            ClearInputs()
        End If
    End Sub

    Private Sub ClearInputs()
        txtUserId.Text = "User ID"
        txtUserId.ForeColor = Color.Gray
        txtUsername.Text = "Username"
        txtUsername.ForeColor = Color.Gray
        txtPassword.Text = "Password"
        txtPassword.ForeColor = Color.Gray
        txtTwoPass.Text = "2nd Pass"
        txtTwoPass.ForeColor = Color.Gray
        txtEmail.Text = "Email"
        txtEmail.ForeColor = Color.Gray
        cmbRole.SelectedIndex = 0
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If txtUsername.Text = "Username" OrElse String.IsNullOrWhiteSpace(txtUsername.Text) Then
                MessageBox.Show("Username is required.")
                txtUsername.BackColor = Color.FromArgb(255, 204, 204)
                Return
            End If
            If txtPassword.Text = "Password" OrElse String.IsNullOrWhiteSpace(txtPassword.Text) Then
                MessageBox.Show("Password is required.")
                txtPassword.BackColor = Color.FromArgb(255, 204, 204)
                Return
            End If
            If cmbRole.SelectedValue Is Nothing Then
                MessageBox.Show("Please select a role.")
                Return
            End If

            OpenConnection()
            Dim cmd As SqlCommand

            If txtUserId.Text = "User ID" OrElse String.IsNullOrEmpty(txtUserId.Text) Then
                Dim getMaxIdCmd As New SqlCommand("SELECT ISNULL(MAX(UserID), 0) + 1 FROM [Users]", conn)
                Dim nextId As Integer = Convert.ToInt32(getMaxIdCmd.ExecuteScalar())

                cmd = New SqlCommand("INSERT INTO [Users] (UserID, Username, Password, RoleID, TwoFactorPassword, Email) 
                                  VALUES (@id, @u, @p, @r, @t, @e)", conn)
                cmd.Parameters.AddWithValue("@id", nextId)
            Else
                cmd = New SqlCommand("UPDATE [Users] 
                                  SET Username=@u, Password=@p, RoleID=@r, TwoFactorPassword=@t, Email=@e
                                  WHERE UserID=@id", conn)
                cmd.Parameters.AddWithValue("@id", CInt(txtUserId.Text))
            End If

            cmd.Parameters.AddWithValue("@u", txtUsername.Text)
            cmd.Parameters.AddWithValue("@p", txtPassword.Text)
            cmd.Parameters.AddWithValue("@r", CInt(cmbRole.SelectedValue))
            cmd.Parameters.AddWithValue("@t", If(txtTwoPass.Text = "2nd Pass" OrElse String.IsNullOrWhiteSpace(txtTwoPass.Text), DBNull.Value, txtTwoPass.Text))
            cmd.Parameters.AddWithValue("@e", If(String.IsNullOrWhiteSpace(txtEmail.Text), DBNull.Value, txtEmail.Text))
            cmd.ExecuteNonQuery()
            CloseConnection()

            MessageBox.Show("User saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtUsername.BackColor = Color.White
            txtPassword.BackColor = Color.White
            txtEmail.BackColor = Color.White
            LoadUsers()
        Catch ex As Exception
            MessageBox.Show("Error saving user: " & ex.Message)
        End Try
    End Sub


    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearInputs()
        dgvUsers.ClearSelection()
        txtUsername.BackColor = Color.White
        txtPassword.BackColor = Color.White
        LoadUsers()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvUsers.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a user to delete.")
            Return
        End If
        Try
            Dim userID = CInt(dgvUsers.SelectedRows(0).Cells("UserID").Value)
            If MessageBox.Show("Are you sure you want to delete this user?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
                OpenConnection()
                Dim cmd As New SqlCommand("DELETE FROM Users WHERE UserID=@id", conn)
                cmd.Parameters.AddWithValue("@id", userID)
                cmd.ExecuteNonQuery()
                CloseConnection()
                MessageBox.Show("User deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadUsers()
            End If
        Catch ex As Exception
            MessageBox.Show("Error deleting user: " & ex.Message)
        End Try
    End Sub

    Private Sub txtUsername_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUsername.KeyDown, txtPassword.KeyDown, txtTwoPass.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnSave.PerformClick()
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub dgvUsers_KeyDown(sender As Object, e As KeyEventArgs) Handles dgvUsers.KeyDown
        If e.KeyCode = Keys.Enter AndAlso dgvUsers.SelectedRows.Count > 0 Then
            btnDelete.PerformClick()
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

    Private Sub btnDelete_MouseEnter(sender As Object, e As EventArgs) Handles btnDelete.MouseEnter
        btnDelete.BackColor = Color.FromArgb(200, 40, 60)
    End Sub

    Private Sub btnDelete_MouseLeave(sender As Object, e As EventArgs) Handles btnDelete.MouseLeave
        btnDelete.BackColor = Color.FromArgb(220, 53, 69)
    End Sub
End Class
