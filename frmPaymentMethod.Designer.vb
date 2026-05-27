<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPaymentMethod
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
        Me.btnSubmit = New System.Windows.Forms.Button()
        Me.cmbPaymentMethod = New System.Windows.Forms.ComboBox()
        Me.lblPayment = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblPekoCafe = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnSubmit
        '
        Me.btnSubmit.BackColor = System.Drawing.Color.Linen
        Me.btnSubmit.Location = New System.Drawing.Point(888, 486)
        Me.btnSubmit.Name = "btnSubmit"
        Me.btnSubmit.Size = New System.Drawing.Size(126, 32)
        Me.btnSubmit.TabIndex = 39
        Me.btnSubmit.Text = "SUBMIT"
        Me.btnSubmit.UseVisualStyleBackColor = False
        '
        'cmbPaymentMethod
        '
        Me.cmbPaymentMethod.FormattingEnabled = True
        Me.cmbPaymentMethod.Items.AddRange(New Object() {"Online Payment", "Pay at Counter"})
        Me.cmbPaymentMethod.Location = New System.Drawing.Point(624, 486)
        Me.cmbPaymentMethod.Name = "cmbPaymentMethod"
        Me.cmbPaymentMethod.Size = New System.Drawing.Size(246, 28)
        Me.cmbPaymentMethod.TabIndex = 38
        '
        'lblPayment
        '
        Me.lblPayment.AutoSize = True
        Me.lblPayment.BackColor = System.Drawing.Color.Transparent
        Me.lblPayment.Font = New System.Drawing.Font("Sylfaen", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPayment.Location = New System.Drawing.Point(627, 419)
        Me.lblPayment.Name = "lblPayment"
        Me.lblPayment.Size = New System.Drawing.Size(253, 42)
        Me.lblPayment.TabIndex = 37
        Me.lblPayment.Text = "Payment Method"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(1002, 330)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(171, 24)
        Me.Label3.TabIndex = 36
        Me.Label3.Text = "parents connect."
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(1002, 306)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(422, 24)
        Me.Label2.TabIndex = 35
        Me.Label2.Text = "A cozy space where coffee lovers and pet"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Bradley Hand ITC", 72.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Tan
        Me.Label1.Location = New System.Drawing.Point(832, 138)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(347, 179)
        Me.Label1.TabIndex = 34
        Me.Label1.Text = "Cafe"
        '
        'lblPekoCafe
        '
        Me.lblPekoCafe.AutoSize = True
        Me.lblPekoCafe.BackColor = System.Drawing.Color.Transparent
        Me.lblPekoCafe.Font = New System.Drawing.Font("Bradley Hand ITC", 72.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPekoCafe.ForeColor = System.Drawing.Color.PaleVioletRed
        Me.lblPekoCafe.Location = New System.Drawing.Point(500, 129)
        Me.lblPekoCafe.Name = "lblPekoCafe"
        Me.lblPekoCafe.Size = New System.Drawing.Size(356, 179)
        Me.lblPekoCafe.TabIndex = 32
        Me.lblPekoCafe.Text = "Peko"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Peko_Cafe.My.Resources.Resources.Screenshot_2025_12_23_231506_removebg_preview
        Me.PictureBox1.Location = New System.Drawing.Point(282, 138)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(202, 170)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 33
        Me.PictureBox1.TabStop = False
        '
        'frmPaymentMethod
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.AntiqueWhite
        Me.ClientSize = New System.Drawing.Size(1638, 755)
        Me.Controls.Add(Me.btnSubmit)
        Me.Controls.Add(Me.cmbPaymentMethod)
        Me.Controls.Add(Me.lblPayment)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.lblPekoCafe)
        Me.Name = "frmPaymentMethod"
        Me.Text = "PAYMENT METHOD"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnSubmit As Button
    Friend WithEvents cmbPaymentMethod As ComboBox
    Friend WithEvents lblPayment As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblPekoCafe As Label
End Class
