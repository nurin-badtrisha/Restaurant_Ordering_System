<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPekoCafe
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
        Me.btnTakeAway = New System.Windows.Forms.Button()
        Me.btnDineIn = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.lblPekoCafe = New System.Windows.Forms.Label()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnTakeAway
        '
        Me.btnTakeAway.BackColor = System.Drawing.Color.Pink
        Me.btnTakeAway.Location = New System.Drawing.Point(436, 450)
        Me.btnTakeAway.Name = "btnTakeAway"
        Me.btnTakeAway.Size = New System.Drawing.Size(443, 86)
        Me.btnTakeAway.TabIndex = 26
        Me.btnTakeAway.Text = "TAKE AWAY"
        Me.btnTakeAway.UseVisualStyleBackColor = False
        '
        'btnDineIn
        '
        Me.btnDineIn.BackColor = System.Drawing.Color.Pink
        Me.btnDineIn.Location = New System.Drawing.Point(436, 295)
        Me.btnDineIn.Name = "btnDineIn"
        Me.btnDineIn.Size = New System.Drawing.Size(443, 86)
        Me.btnDineIn.TabIndex = 25
        Me.btnDineIn.Text = "DINE IN"
        Me.btnDineIn.UseVisualStyleBackColor = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(773, 221)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(171, 24)
        Me.Label3.TabIndex = 24
        Me.Label3.Text = "parents connect."
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(773, 197)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(422, 24)
        Me.Label2.TabIndex = 23
        Me.Label2.Text = "A cozy space where coffee lovers and pet"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Bradley Hand ITC", 72.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Tan
        Me.Label1.Location = New System.Drawing.Point(603, 29)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(347, 179)
        Me.Label1.TabIndex = 22
        Me.Label1.Text = "Cafe"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Peko_Cafe.My.Resources.Resources.Screenshot_2025_12_23_231506_removebg_preview
        Me.PictureBox1.Location = New System.Drawing.Point(53, 29)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(202, 170)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 21
        Me.PictureBox1.TabStop = False
        '
        'lblPekoCafe
        '
        Me.lblPekoCafe.AutoSize = True
        Me.lblPekoCafe.BackColor = System.Drawing.Color.Transparent
        Me.lblPekoCafe.Font = New System.Drawing.Font("Bradley Hand ITC", 72.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPekoCafe.ForeColor = System.Drawing.Color.PaleVioletRed
        Me.lblPekoCafe.Location = New System.Drawing.Point(280, 29)
        Me.lblPekoCafe.Name = "lblPekoCafe"
        Me.lblPekoCafe.Size = New System.Drawing.Size(356, 179)
        Me.lblPekoCafe.TabIndex = 20
        Me.lblPekoCafe.Text = "Peko"
        '
        'frmPekoCafe
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.AntiqueWhite
        Me.ClientSize = New System.Drawing.Size(1299, 564)
        Me.Controls.Add(Me.btnTakeAway)
        Me.Controls.Add(Me.btnDineIn)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.lblPekoCafe)
        Me.Name = "frmPekoCafe"
        Me.Text = "PEKO CAFE"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnTakeAway As Button
    Friend WithEvents btnDineIn As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblPekoCafe As Label
End Class
