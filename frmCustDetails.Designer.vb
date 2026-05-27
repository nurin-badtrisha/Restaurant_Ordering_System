<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmCustDetails
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.btnAdmin = New System.Windows.Forms.Button()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.TblUserBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PCDataSet = New Peko_Cafe.PCDataSet()
        Me.lblName = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblPekoCafe = New System.Windows.Forms.Label()
        Me.btnSubmit = New System.Windows.Forms.Button()
        Me.txtPhoneNumber = New System.Windows.Forms.TextBox()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.lblPhoneNum = New System.Windows.Forms.Label()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.lblCust = New System.Windows.Forms.Label()
        Me.Tbl_UserTableAdapter = New Peko_Cafe.PCDataSetTableAdapters.tbl_UserTableAdapter()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        CType(Me.TblUserBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PCDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnAdmin
        '
        Me.btnAdmin.BackColor = System.Drawing.Color.Pink
        Me.btnAdmin.Location = New System.Drawing.Point(72, 12)
        Me.btnAdmin.Name = "btnAdmin"
        Me.btnAdmin.Size = New System.Drawing.Size(146, 45)
        Me.btnAdmin.TabIndex = 28
        Me.btnAdmin.Text = "ADMIN"
        Me.btnAdmin.UseVisualStyleBackColor = False
        '
        'txtName
        '
        Me.txtName.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblUserBindingSource, "Name", True))
        Me.txtName.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtName.Location = New System.Drawing.Point(459, 446)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(401, 32)
        Me.txtName.TabIndex = 27
        '
        'TblUserBindingSource
        '
        Me.TblUserBindingSource.DataMember = "tbl_User"
        Me.TblUserBindingSource.DataSource = Me.PCDataSet
        '
        'PCDataSet
        '
        Me.PCDataSet.DataSetName = "PCDataSet"
        Me.PCDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.BackColor = System.Drawing.Color.Transparent
        Me.lblName.Font = New System.Drawing.Font("Sylfaen", 13.0!)
        Me.lblName.Location = New System.Drawing.Point(372, 437)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(85, 35)
        Me.lblName.TabIndex = 26
        Me.lblName.Text = "Name:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(792, 286)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(171, 24)
        Me.Label3.TabIndex = 25
        Me.Label3.Text = "parents connect."
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Mongolian Baiti", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(792, 262)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(422, 24)
        Me.Label2.TabIndex = 24
        Me.Label2.Text = "A cozy space where coffee lovers and pet"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Bradley Hand ITC", 72.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Tan
        Me.Label1.Location = New System.Drawing.Point(622, 94)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(347, 179)
        Me.Label1.TabIndex = 23
        Me.Label1.Text = "Cafe"
        '
        'lblPekoCafe
        '
        Me.lblPekoCafe.AutoSize = True
        Me.lblPekoCafe.BackColor = System.Drawing.Color.Transparent
        Me.lblPekoCafe.Font = New System.Drawing.Font("Bradley Hand ITC", 72.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPekoCafe.ForeColor = System.Drawing.Color.PaleVioletRed
        Me.lblPekoCafe.Location = New System.Drawing.Point(299, 94)
        Me.lblPekoCafe.Name = "lblPekoCafe"
        Me.lblPekoCafe.Size = New System.Drawing.Size(356, 179)
        Me.lblPekoCafe.TabIndex = 21
        Me.lblPekoCafe.Text = "Peko"
        '
        'btnSubmit
        '
        Me.btnSubmit.BackColor = System.Drawing.Color.Pink
        Me.btnSubmit.Location = New System.Drawing.Point(866, 446)
        Me.btnSubmit.Name = "btnSubmit"
        Me.btnSubmit.Size = New System.Drawing.Size(171, 45)
        Me.btnSubmit.TabIndex = 20
        Me.btnSubmit.Text = "SUBMIT"
        Me.btnSubmit.UseVisualStyleBackColor = False
        '
        'txtPhoneNumber
        '
        Me.txtPhoneNumber.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblUserBindingSource, "Phone Number", True))
        Me.txtPhoneNumber.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPhoneNumber.Location = New System.Drawing.Point(459, 563)
        Me.txtPhoneNumber.Name = "txtPhoneNumber"
        Me.txtPhoneNumber.Size = New System.Drawing.Size(401, 32)
        Me.txtPhoneNumber.TabIndex = 19
        '
        'txtEmail
        '
        Me.txtEmail.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TblUserBindingSource, "Email", True))
        Me.txtEmail.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEmail.Location = New System.Drawing.Point(459, 502)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(401, 32)
        Me.txtEmail.TabIndex = 18
        '
        'lblPhoneNum
        '
        Me.lblPhoneNum.AutoSize = True
        Me.lblPhoneNum.BackColor = System.Drawing.Color.Transparent
        Me.lblPhoneNum.Font = New System.Drawing.Font("Sylfaen", 13.0!)
        Me.lblPhoneNum.Location = New System.Drawing.Point(260, 554)
        Me.lblPhoneNum.Name = "lblPhoneNum"
        Me.lblPhoneNum.Size = New System.Drawing.Size(193, 35)
        Me.lblPhoneNum.TabIndex = 17
        Me.lblPhoneNum.Text = "Phone Number: "
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.BackColor = System.Drawing.Color.Transparent
        Me.lblEmail.Font = New System.Drawing.Font("Sylfaen", 13.0!)
        Me.lblEmail.Location = New System.Drawing.Point(372, 494)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(81, 35)
        Me.lblEmail.TabIndex = 16
        Me.lblEmail.Text = "Email:"
        '
        'lblCust
        '
        Me.lblCust.AutoSize = True
        Me.lblCust.BackColor = System.Drawing.Color.Transparent
        Me.lblCust.Font = New System.Drawing.Font("Sylfaen", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCust.Location = New System.Drawing.Point(404, 358)
        Me.lblCust.Name = "lblCust"
        Me.lblCust.Size = New System.Drawing.Size(456, 42)
        Me.lblCust.TabIndex = 15
        Me.lblCust.Text = "Please fill in the details below ^^"
        '
        'Tbl_UserTableAdapter
        '
        Me.Tbl_UserTableAdapter.ClearBeforeFill = True
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Peko_Cafe.My.Resources.Resources.Screenshot_2025_12_23_231506_removebg_preview
        Me.PictureBox1.Location = New System.Drawing.Point(72, 94)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(202, 170)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 22
        Me.PictureBox1.TabStop = False
        '
        'frmCustDetails
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.AntiqueWhite
        Me.ClientSize = New System.Drawing.Size(1286, 683)
        Me.Controls.Add(Me.btnAdmin)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.lblName)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.lblPekoCafe)
        Me.Controls.Add(Me.btnSubmit)
        Me.Controls.Add(Me.txtPhoneNumber)
        Me.Controls.Add(Me.txtEmail)
        Me.Controls.Add(Me.lblPhoneNum)
        Me.Controls.Add(Me.lblEmail)
        Me.Controls.Add(Me.lblCust)
        Me.Name = "frmCustDetails"
        Me.Text = "CUSTOMER DETAILS"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.TblUserBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PCDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnAdmin As Button
    Friend WithEvents txtName As TextBox
    Friend WithEvents lblName As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblPekoCafe As Label
    Friend WithEvents btnSubmit As Button
    Friend WithEvents txtPhoneNumber As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents lblPhoneNum As Label
    Friend WithEvents lblEmail As Label
    Friend WithEvents lblCust As Label
    Friend WithEvents PCDataSet As PCDataSet
    Friend WithEvents TblUserBindingSource As BindingSource
    Friend WithEvents Tbl_UserTableAdapter As PCDataSetTableAdapters.tbl_UserTableAdapter
End Class
