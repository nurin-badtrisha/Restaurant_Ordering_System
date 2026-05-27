Public Class frmOrder

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

            Dim qMain As Integer = 0
            Dim qDessert As Integer = 0
            Dim qBeverage As Integer = 0

            Integer.TryParse(txtQMainDishes.Text, qMain)
            Integer.TryParse(txtQDessert.Text, qDessert)
            Integer.TryParse(txtQBeverages.Text, qBeverage)


            lstOrderList.Items.Add(cmbMainDishes.Text)
            lstQuantity.Items.Add(qMain)
            lstOrderList.Items.Add(cmbDessert.Text)
            lstQuantity.Items.Add(qDessert)
            lstOrderList.Items.Add(cmbBeverages.Text)
            lstQuantity.Items.Add(qBeverage)

            lstPrice.Items.Add(GetPriceMD(cmbMainDishes.Text).ToString("N2"))
            lstPrice.Items.Add(GetPriceDessert(cmbDessert.Text).ToString("N2"))
            lstPrice.Items.Add(GetPriceBeverages(cmbBeverages.Text).ToString("N2"))

            lstTotal.Items.Add(CountPriceMainDishes(cmbMainDishes.Text, qMain).ToString("N2"))
            lstTotal.Items.Add(CountPriceDessert(cmbDessert.Text, qDessert).ToString("N2"))
            lstTotal.Items.Add(CountPriceBeverages(cmbBeverages.Text, qBeverage).ToString("N2"))

            'validation
            If lstTotal.Items.Count = 0 Then
                MessageBox.Show("Please select at least one item",
                            "Incomplete Order",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
                Exit Sub
            End If

            'display total amount 
            txtTotalAmount.Text = GetTotalAmount().ToString("N2")

            txtQMainDishes.Clear()
            txtQDessert.Clear()
            txtQBeverages.Clear()
        End Sub

        'FUNCTION PRICES FOR EACH MENU AND VARIATION
        Private Function GetPriceBeverages(ByVal beverages As String) As Double
            Select Case beverages
                Case "Iced Caramel Latte" : Return 7
                Case "Berry Smoothie Delight" : Return 8
                Case "Matcha Green Tea Latte" : Return 10
                Case "Honey Lemon Iced Tea" : Return 5
                Case "Citrus Mint Sparkler" : Return 6
                Case "Classic Hot Chocolate" : Return 9
                Case Else : Return 0
            End Select
        End Function
        Private Function GetPriceDessert(ByVal dessert As String) As Double
            Select Case dessert
                Case "Fluffy Souffle Pancakes with Berries" : Return 10
                Case "Pawprint Butter Cookies" : Return 7
                Case "Matcha Yarn Ice Cream Scoops" : Return 8
                Case "Midnight Chocolate Skillet with Vanilla Ice Cream" : Return 12
                Case "Golden Waffle with Fresh Fruits and Honey Drizzle" : Return 10
                Case "Classic Cheesecake with Caramel Sauce" : Return 9
                Case Else : Return 0
            End Select
        End Function
        Private Function GetPriceMD(ByVal mainDish As String) As Double
            Select Case mainDish
                Case "Chicken Lime Fried Rice" : Return 10
                Case "Lemon Butter Scallops Egg" : Return 13
                Case "Seabite Rice Plate" : Return 12
                Case "Midnight Chicken Rice Plate" : Return 9
                Case "Caramelized Rice Egg with Fries" : Return 14
                Case "Chef's Duck Rice" : Return 20
                Case Else : Return 0
            End Select
        End Function
        Private Function CountPriceMainDishes(ByVal mainDish As String,
                                        ByVal quantity As Integer) As Double
            Return quantity * GetPriceMD(mainDish)
        End Function

        Private Function CountPriceDessert(ByVal dessert As String,
                                       ByVal quantity As Integer) As Double

            Return quantity * GetPriceDessert(dessert)
        End Function

        Private Function CountPriceBeverages(ByVal beverages As String,
                                          ByVal quantity As Integer) As Double

            Return quantity * GetPriceBeverages(beverages)
        End Function

        Private Function GetTotalAmount() As Double
            Dim dbltotalamount As Double = 0.0

            For Each item As String In lstTotal.Items
                dbltotalamount += CDbl(item)
            Next

            Return dbltotalamount
        End Function

        Private Sub btnCheckOut_Click(sender As Object, e As EventArgs) Handles btnCheckOut.Click
            Dim result As DialogResult

            result = MessageBox.Show(
        "Do you want to proceed with this order?" & vbCrLf &
        "Click YES to confirm or NO to add more items.",
        "Confirm Order",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    )

            If result = DialogResult.Yes Then
            Dim payForm As New frmPaymentMethod(Me)
            payForm.ShowDialog()


                'clear all after order confirmed
                lstOrderList.Items.Clear()
                lstQuantity.Items.Clear()
                lstPrice.Items.Clear()
                lstTotal.Items.Clear()
                txtTotalAmount.Text = "0.00"

            ElseIf result = DialogResult.No Then
                MessageBox.Show(
            "You may continue adding items to your order.",
            "Add More Items",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )
            End If

        End Sub

    Private Sub frmOrder_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lstOrderList.Items.Clear()
        lstQuantity.Items.Clear()
        lstPrice.Items.Clear()
        lstTotal.Items.Clear()
        txtTotalAmount.Text = "0.00"
    End Sub
End Class