Public Class frmReceipt

    Private _orderForm As frmOrder
    Private _paymentMethod As String

    Public Sub New(orderForm As frmOrder, paymentMethod As String)

        ' This call is required by the designer.
        InitializeComponent()
        _orderForm = orderForm
        _paymentMethod = paymentMethod
        Me.DoubleBuffered = True
    End Sub

    Private Sub frmPrintReceipt_Paint(sender As Object, e As PaintEventArgs) Handles Me.Paint

        Dim fontHeader As New Font("Courier New", 12, FontStyle.Bold)
        Dim fontBody As New Font("Courier New", 10)
        Dim y As Integer = 20
        Dim x As Integer = 20

        'HEADER
        e.Graphics.DrawString("PEKO CAFE", fontHeader, Brushes.Black, x, y)
        y += 25
        e.Graphics.DrawString("KLCCG", fontBody, Brushes.Black, x, y)
        y += 20

        e.Graphics.DrawString("--------------------------------", fontBody, Brushes.Black, x, y)
        y += 20

        'INFO
        e.Graphics.DrawString("Date: " & Date.Now.ToShortDateString(), fontBody, Brushes.Black, x, y)
        y += 20
        e.Graphics.DrawString("Time: " & Date.Now.ToShortTimeString(), fontBody, Brushes.Black, x, y)
        y += 20
        e.Graphics.DrawString("Cashier: Admin", fontBody, Brushes.Black, x, y)
        y += 20
        e.Graphics.DrawString("Payment Method: " & _paymentMethod, fontBody, Brushes.Black, x, y)
        y += 20
        e.Graphics.DrawString("--------------------------------", fontBody, Brushes.Black, x, y)
        y += 20

        'ITEM HEADER
        For i As Integer = 0 To _orderForm.lstOrderList.Items.Count - 1
            Dim item = _orderForm.lstOrderList.Items(i).ToString()
            Dim qty = _orderForm.lstQuantity.Items(i).ToString()
            Dim price = Format(CDec(_orderForm.lstPrice.Items(i)), "N2")

            Dim line As String = String.Format(
                "{0,-10} {1,3} {2,8}",
                item, qty, price
            )

            e.Graphics.DrawString(line, fontBody, Brushes.Black, x, y)
            y += 20
        Next

        e.Graphics.DrawString("---------------------", fontBody, Brushes.Black, x, y)
        y += 20

        'TOTALS
        Dim subtotal As Decimal = 0
        For Each item As Object In _orderForm.lstTotal.Items
            subtotal += CDec(item)
        Next

        Dim tax As Decimal = subtotal * 0.12
        Dim total As Decimal = subtotal + tax

        e.Graphics.DrawString("Subtotal:           " & subtotal.ToString("N2"), fontBody, Brushes.Black, x, y)
        y += 20
        e.Graphics.DrawString("Tax (12%):          " & tax.ToString("N2"), fontBody, Brushes.Black, x, y)
        y += 20
        e.Graphics.DrawString("Total:              " & total.ToString("N2"), fontBody, Brushes.Black, x, y)
        y += 25
        e.Graphics.DrawString("---------------------", fontBody, Brushes.Black, x, y)
        y += 20

        'FOOTER
        e.Graphics.DrawString("Thank You !", fontBody, Brushes.Black, x, y)

    End Sub

    Private Sub frmReceipt_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        ' Loop through all open forms and close them
        For Each f As Form In Application.OpenForms.OfType(Of Form).ToList()
            f.Close()
        Next
    End Sub


End Class