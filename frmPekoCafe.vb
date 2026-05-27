Public Class frmPekoCafe
    Private Sub btnDineIn_Click(sender As Object, e As EventArgs) Handles btnDineIn.Click
        Dim CustomerDetails As New frmCustDetails
        CustomerDetails.Show()
    End Sub

    Private Sub btnTakeAway_Click(sender As Object, e As EventArgs) Handles btnTakeAway.Click
        Dim CustomerDetails As New frmCustDetails
        CustomerDetails.Show()
    End Sub

End Class