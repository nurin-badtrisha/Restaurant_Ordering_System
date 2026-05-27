<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmOrder
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.txtTotalAmount = New System.Windows.Forms.TextBox()
        Me.lstTotal = New System.Windows.Forms.ListBox()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.lblTotalAmount = New System.Windows.Forms.Label()
        Me.btnCheckOut = New System.Windows.Forms.Button()
        Me.lstPrice = New System.Windows.Forms.ListBox()
        Me.lstQuantity = New System.Windows.Forms.ListBox()
        Me.lstOrderList = New System.Windows.Forms.ListBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.txtQBeverages = New System.Windows.Forms.TextBox()
        Me.txtQDessert = New System.Windows.Forms.TextBox()
        Me.txtQMainDishes = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.cmbBeverages = New System.Windows.Forms.ComboBox()
        Me.cmbDessert = New System.Windows.Forms.ComboBox()
        Me.cmbMainDishes = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblPekoCafe = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtTotalAmount
        '
        Me.txtTotalAmount.Location = New System.Drawing.Point(1205, 955)
        Me.txtTotalAmount.Name = "txtTotalAmount"
        Me.txtTotalAmount.Size = New System.Drawing.Size(113, 26)
        Me.txtTotalAmount.TabIndex = 62
        '
        'lstTotal
        '
        Me.lstTotal.FormattingEnabled = True
        Me.lstTotal.ItemHeight = 20
        Me.lstTotal.Location = New System.Drawing.Point(1334, 660)
        Me.lstTotal.Name = "lstTotal"
        Me.lstTotal.Size = New System.Drawing.Size(230, 284)
        Me.lstTotal.TabIndex = 61
        '
        'lblTotal
        '
        Me.lblTotal.BackColor = System.Drawing.Color.Bisque
        Me.lblTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotal.Location = New System.Drawing.Point(1334, 613)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(230, 44)
        Me.lblTotal.TabIndex = 60
        Me.lblTotal.Text = "TOTAL"
        '
        'lblTotalAmount
        '
        Me.lblTotalAmount.AutoSize = True
        Me.lblTotalAmount.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalAmount.Location = New System.Drawing.Point(1002, 957)
        Me.lblTotalAmount.Name = "lblTotalAmount"
        Me.lblTotalAmount.Size = New System.Drawing.Size(197, 24)
        Me.lblTotalAmount.TabIndex = 59
        Me.lblTotalAmount.Text = "Total Amount: RM"
        '
        'btnCheckOut
        '
        Me.btnCheckOut.BackColor = System.Drawing.Color.Linen
        Me.btnCheckOut.Location = New System.Drawing.Point(1418, 952)
        Me.btnCheckOut.Name = "btnCheckOut"
        Me.btnCheckOut.Size = New System.Drawing.Size(146, 37)
        Me.btnCheckOut.TabIndex = 58
        Me.btnCheckOut.Text = "CHECK OUT "
        Me.btnCheckOut.UseVisualStyleBackColor = False
        '
        'lstPrice
        '
        Me.lstPrice.FormattingEnabled = True
        Me.lstPrice.ItemHeight = 20
        Me.lstPrice.Location = New System.Drawing.Point(1108, 660)
        Me.lstPrice.Name = "lstPrice"
        Me.lstPrice.Size = New System.Drawing.Size(230, 284)
        Me.lstPrice.TabIndex = 57
        '
        'lstQuantity
        '
        Me.lstQuantity.FormattingEnabled = True
        Me.lstQuantity.ItemHeight = 20
        Me.lstQuantity.Location = New System.Drawing.Point(895, 660)
        Me.lstQuantity.Name = "lstQuantity"
        Me.lstQuantity.Size = New System.Drawing.Size(213, 284)
        Me.lstQuantity.TabIndex = 56
        '
        'lstOrderList
        '
        Me.lstOrderList.FormattingEnabled = True
        Me.lstOrderList.ItemHeight = 20
        Me.lstOrderList.Location = New System.Drawing.Point(431, 660)
        Me.lstOrderList.Name = "lstOrderList"
        Me.lstOrderList.Size = New System.Drawing.Size(467, 284)
        Me.lstOrderList.TabIndex = 55
        '
        'Label10
        '
        Me.Label10.BackColor = System.Drawing.Color.Bisque
        Me.Label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(1108, 613)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(230, 44)
        Me.Label10.TabIndex = 54
        Me.Label10.Text = "PRICE"
        '
        'Label9
        '
        Me.Label9.BackColor = System.Drawing.Color.Bisque
        Me.Label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(895, 613)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(224, 44)
        Me.Label9.TabIndex = 53
        Me.Label9.Text = "QUANTITY"
        '
        'Label8
        '
        Me.Label8.BackColor = System.Drawing.Color.Bisque
        Me.Label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(431, 613)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(467, 44)
        Me.Label8.TabIndex = 52
        Me.Label8.Text = "ORDER LIST"
        '
        'btnAdd
        '
        Me.btnAdd.BackColor = System.Drawing.Color.Linen
        Me.btnAdd.Location = New System.Drawing.Point(1241, 525)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(146, 37)
        Me.btnAdd.TabIndex = 51
        Me.btnAdd.Text = "ADD"
        Me.btnAdd.UseVisualStyleBackColor = False
        '
        'txtQBeverages
        '
        Me.txtQBeverages.Location = New System.Drawing.Point(1082, 481)
        Me.txtQBeverages.Name = "txtQBeverages"
        Me.txtQBeverages.Size = New System.Drawing.Size(141, 26)
        Me.txtQBeverages.TabIndex = 50
        '
        'txtQDessert
        '
        Me.txtQDessert.Location = New System.Drawing.Point(1082, 419)
        Me.txtQDessert.Name = "txtQDessert"
        Me.txtQDessert.Size = New System.Drawing.Size(141, 26)
        Me.txtQDessert.TabIndex = 49
        '
        'txtQMainDishes
        '
        Me.txtQMainDishes.Location = New System.Drawing.Point(1082, 362)
        Me.txtQMainDishes.Name = "txtQMainDishes"
        Me.txtQMainDishes.Size = New System.Drawing.Size(141, 26)
        Me.txtQMainDishes.TabIndex = 48
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(1104, 321)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(95, 24)
        Me.Label7.TabIndex = 47
        Me.Label7.Text = "Quantity"
        '
        'cmbBeverages
        '
        Me.cmbBeverages.FormattingEnabled = True
        Me.cmbBeverages.Items.AddRange(New Object() {"Iced Caramel Latte", "Berry Smoothie Delight", "Matcha Green Tea Latte", "Honey Lemon Iced Tea", "Citrus Mint Sparkler", "Classic Hot Chocolate", "(NONE)"})
        Me.cmbBeverages.Location = New System.Drawing.Point(585, 479)
        Me.cmbBeverages.Name = "cmbBeverages"
        Me.cmbBeverages.Size = New System.Drawing.Size(455, 28)
        Me.cmbBeverages.TabIndex = 46
        '
        'cmbDessert
        '
        Me.cmbDessert.FormattingEnabled = True
        Me.cmbDessert.Items.AddRange(New Object() {"Fluffy Souffle Pancakes with Berries", "Pawprint Butter Cookies", "Matcha Yarn Ice Cream Scoops", "Midnight Chocolate Skillet with Vanilla Ice Cream", "Golden Waffle with Fresh Fruits and Honey Drizzle", "Classic Cheesecake with Caramel Sauce", "(NONE)"})
        Me.cmbDessert.Location = New System.Drawing.Point(585, 417)
        Me.cmbDessert.Name = "cmbDessert"
        Me.cmbDessert.Size = New System.Drawing.Size(455, 28)
        Me.cmbDessert.TabIndex = 45
        '
        'cmbMainDishes
        '
        Me.cmbMainDishes.FormattingEnabled = True
        Me.cmbMainDishes.Items.AddRange(New Object() {"Chicken Lime Fried Rice", "Lemon Butter Scallops Egg", "Seabite Rice Plate", "Midnight Chicken Rice Plate", "Caramelized Rice Egg with Fries", "Chef's Duck Rice", "(NONE)"})
        Me.cmbMainDishes.Location = New System.Drawing.Point(585, 360)
        Me.cmbMainDishes.Name = "cmbMainDishes"
        Me.cmbMainDishes.Size = New System.Drawing.Size(455, 28)
        Me.cmbMainDishes.TabIndex = 44
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(427, 479)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(119, 24)
        Me.Label6.TabIndex = 43
        Me.Label6.Text = "Beverages:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(427, 417)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(91, 24)
        Me.Label5.TabIndex = 42
        Me.Label5.Text = "Dessert:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(427, 360)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(142, 24)
        Me.Label4.TabIndex = 41
        Me.Label4.Text = "Main Dishes:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(1097, 251)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(171, 24)
        Me.Label3.TabIndex = 40
        Me.Label3.Text = "parents connect."
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(1097, 227)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(422, 24)
        Me.Label2.TabIndex = 39
        Me.Label2.Text = "A cozy space where coffee lovers and pet"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Bradley Hand ITC", 72.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Tan
        Me.Label1.Location = New System.Drawing.Point(927, 59)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(347, 179)
        Me.Label1.TabIndex = 38
        Me.Label1.Text = "Cafe"
        '
        'lblPekoCafe
        '
        Me.lblPekoCafe.AutoSize = True
        Me.lblPekoCafe.BackColor = System.Drawing.Color.Transparent
        Me.lblPekoCafe.Font = New System.Drawing.Font("Bradley Hand ITC", 72.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPekoCafe.ForeColor = System.Drawing.Color.PaleVioletRed
        Me.lblPekoCafe.Location = New System.Drawing.Point(604, 59)
        Me.lblPekoCafe.Name = "lblPekoCafe"
        Me.lblPekoCafe.Size = New System.Drawing.Size(356, 179)
        Me.lblPekoCafe.TabIndex = 36
        Me.lblPekoCafe.Text = "Peko"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Peko_Cafe.My.Resources.Resources.Screenshot_2025_12_23_231506_removebg_preview
        Me.PictureBox1.Location = New System.Drawing.Point(377, 59)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(202, 170)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 37
        Me.PictureBox1.TabStop = False
        '
        'frmOrder
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.AntiqueWhite
        Me.ClientSize = New System.Drawing.Size(1815, 1050)
        Me.Controls.Add(Me.txtTotalAmount)
        Me.Controls.Add(Me.lstTotal)
        Me.Controls.Add(Me.lblTotal)
        Me.Controls.Add(Me.lblTotalAmount)
        Me.Controls.Add(Me.btnCheckOut)
        Me.Controls.Add(Me.lstPrice)
        Me.Controls.Add(Me.lstQuantity)
        Me.Controls.Add(Me.lstOrderList)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.txtQBeverages)
        Me.Controls.Add(Me.txtQDessert)
        Me.Controls.Add(Me.txtQMainDishes)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.cmbBeverages)
        Me.Controls.Add(Me.cmbDessert)
        Me.Controls.Add(Me.cmbMainDishes)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.lblPekoCafe)
        Me.Name = "frmOrder"
        Me.Text = "ORDER"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtTotalAmount As TextBox
    Friend WithEvents lstTotal As ListBox
    Friend WithEvents lblTotal As Label
    Friend WithEvents lblTotalAmount As Label
    Friend WithEvents btnCheckOut As Button
    Friend WithEvents lstPrice As ListBox
    Friend WithEvents lstQuantity As ListBox
    Friend WithEvents lstOrderList As ListBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents btnAdd As Button
    Friend WithEvents txtQBeverages As TextBox
    Friend WithEvents txtQDessert As TextBox
    Friend WithEvents txtQMainDishes As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents cmbBeverages As ComboBox
    Friend WithEvents cmbDessert As ComboBox
    Friend WithEvents cmbMainDishes As ComboBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblPekoCafe As Label
End Class
