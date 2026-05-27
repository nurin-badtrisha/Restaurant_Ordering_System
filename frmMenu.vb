Public Class frmMenu
    Private Sub btnMainDishes_Click(sender As Object, e As EventArgs) Handles btnMainDishes.Click
        Dim myMainDishes As New frmMainDishes
        myMainDishes.Show()
    End Sub

    Private Sub btnDessert_Click(sender As Object, e As EventArgs) Handles btnDessert.Click
        Dim myDessert As New frmDessert
        myDessert.Show()
    End Sub

    Private Sub btnBeverages_Click(sender As Object, e As EventArgs) Handles btnBeverages.Click
        Dim myBeverages As New frmBeverages
        myBeverages.Show()
    End Sub

    Private Sub btnOrder_Click(sender As Object, e As EventArgs) Handles btnOrder.Click
        Dim myOrder As New frmOrder
        myOrder.Show()
    End Sub
End Class