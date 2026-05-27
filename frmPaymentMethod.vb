Public Class frmPaymentMethod

    Private _orderForm As frmOrder

    Public Sub New(orderForm As frmOrder)
        ' This call is required by the designer.
        InitializeComponent()
        _orderForm = orderForm
        ' Add any initialization after the InitializeComponent() call.
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        ' Check if user selected a payment method
        If cmbPaymentMethod.SelectedIndex = -1 Then
            MessageBox.Show("Please select a payment method.",
                        "Payment Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Online Payment
        If cmbPaymentMethod.Text = "Online Payment" Then
            MessageBox.Show(
            "Thank you for ordering, your order will be completed soon.",
            "Payment Successful",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

            ' Pay at Counter
        ElseIf cmbPaymentMethod.Text = "Pay at Counter" Then
            MessageBox.Show(
            "Please make your payment at the counter.",
            "Thank you",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )
        End If

        Dim receiptForm As New frmReceipt(_orderForm, cmbPaymentMethod.Text)
        receiptForm.ShowDialog()
    End Sub

End Class