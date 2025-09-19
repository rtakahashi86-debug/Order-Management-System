Public Class Form1
    Dim prices As New Dictionary(Of String, Integer) From {
        {"Espresso: 120PHP", 120},
        {"Latte: 150PHP", 150},
        {"Cappuccino: 160PHP", 160},
        {"Americano: 130PHP", 130},
        {"Mocha: 170PHP", 170}
    }

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmbBeverage.Items.AddRange(New Object() {"Espresso: 120PHP", "Latte: 150PHP", "Cappuccino: 160PHP", "Americano: 130PHP", "Mocha: 170PHP"})
        cmbBeverage.SelectedIndex = 0
    End Sub

    Private Sub btnOrder_Click(sender As Object, e As EventArgs) Handles btnOrder.Click
        Try

            If txtName.Text.Trim() = "" Then
                MessageBox.Show("Please enter the customer's name.")
                Exit Sub
            End If

            If cmbBeverage.SelectedIndex = -1 Then
                MessageBox.Show("Please select a beverage.")
                Exit Sub
            End If

            If nudQuantity.Value <= 0 Then
                MessageBox.Show("Please enter a valid quantity.")
                Exit Sub
            End If


            Dim customer As String = txtName.Text
            Dim beverage As String = cmbBeverage.SelectedItem.ToString()
            Dim quantity As Integer = nudQuantity.Value
            Dim price As Integer = prices(beverage)


            Dim subtotal As Decimal = price * quantity
            Dim discount As Decimal = 0

            If chkDiscount.Checked Then
                discount = subtotal * 0.1D
            End If

            Dim finalTotal As Decimal = subtotal - discount


            lblCustomer.Text = "Customer: " & customer
            lblBeverage.Text = "Beverage: " & beverage
            lblQty.Text = "Quantity: " & quantity.ToString()

            lblSubtotal.Text = "Subtotal: " & subtotal.ToString("0.00") & " PHP"
            lblDiscount.Text = "Discount: " & discount.ToString("0.00") & " PHP"
            lblFinalTotal.Text = "Final Total: " & finalTotal.ToString("0.00") & " PHP"

            MessageBox.Show("Order for " & customer & " submitted." & vbCrLf &
                            "Total: " & finalTotal.ToString("0.00") & " PHP")

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub
End Class
