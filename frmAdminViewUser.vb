Public Class frmAdminViewUser
    Private Sub frmAdminViewUser_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'PCDataSet.tbl_User' table. You can move, or remove it, as needed.
        Me.Tbl_UserTableAdapter.Fill(Me.PCDataSet.tbl_User)

    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub
End Class