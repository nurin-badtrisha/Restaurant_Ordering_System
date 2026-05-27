Imports System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel
Imports Peko_Cafe.PCDataSetTableAdapters

Public Class frmCustDetails

    Private Sub frmCustDetails_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'PCDataSet.tbl_User' table. You can move, or remove it, as needed.
        Me.Tbl_UserTableAdapter.Fill(Me.PCDataSet.tbl_User)
        ' Clear autofilled values after binding
        txtName.Text = ""
        txtEmail.Text = ""
        txtPhoneNumber.Text = ""

    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim myMenu As New frmMenu
        myMenu.Show()

        TblUserBindingSource.AddNew()
        TblUserBindingSource.EndEdit()
        Tbl_UserTableAdapter.Update(PCDataSet.tbl_User)

    End Sub

    Private Sub btnAdmin_Click(sender As Object, e As EventArgs) Handles btnAdmin.Click
        LoginAdmin.Show()
    End Sub

    Private Sub txtName_TextChanged(sender As Object, e As EventArgs) Handles txtName.TextChanged

    End Sub
End Class