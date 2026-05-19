<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmStudentRegistration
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
        Me.components = New System.ComponentModel.Container()
        Me.LblAdmNo = New System.Windows.Forms.Label()
        Me.LblFullname = New System.Windows.Forms.Label()
        Me.lblDOB = New System.Windows.Forms.Label()
        Me.lblClass = New System.Windows.Forms.Label()
        Me.lblParent = New System.Windows.Forms.Label()
        Me.lblPhone = New System.Windows.Forms.Label()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.lblAddress = New System.Windows.Forms.Label()
        Me.lblPrevSchool = New System.Windows.Forms.Label()
        Me.grpGender = New System.Windows.Forms.GroupBox()
        Me.rbOther = New System.Windows.Forms.RadioButton()
        Me.rbFemale = New System.Windows.Forms.RadioButton()
        Me.rbMale = New System.Windows.Forms.RadioButton()
        Me.txtAdmNo = New System.Windows.Forms.TextBox()
        Me.txtFullName = New System.Windows.Forms.TextBox()
        Me.dtpDOB = New System.Windows.Forms.DateTimePicker()
        Me.cmbClass = New System.Windows.Forms.ComboBox()
        Me.txtParent = New System.Windows.Forms.TextBox()
        Me.txtPhone = New System.Windows.Forms.TextBox()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.txtPrevSchool = New System.Windows.Forms.TextBox()
        Me.chkMedical = New System.Windows.Forms.CheckBox()
        Me.txtMedical = New System.Windows.Forms.TextBox()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.errProvider = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.grpGender.SuspendLayout()
        CType(Me.errProvider, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LblAdmNo
        '
        Me.LblAdmNo.AutoSize = True
        Me.LblAdmNo.Location = New System.Drawing.Point(12, 37)
        Me.LblAdmNo.Name = "LblAdmNo"
        Me.LblAdmNo.Size = New System.Drawing.Size(117, 13)
        Me.LblAdmNo.TabIndex = 0
        Me.LblAdmNo.Text = "ADMISSION NUMBER"
        '
        'LblFullname
        '
        Me.LblFullname.AutoSize = True
        Me.LblFullname.Location = New System.Drawing.Point(12, 77)
        Me.LblFullname.Name = "LblFullname"
        Me.LblFullname.Size = New System.Drawing.Size(67, 13)
        Me.LblFullname.TabIndex = 1
        Me.LblFullname.Text = "FULL NAME"
        '
        'lblDOB
        '
        Me.lblDOB.AutoSize = True
        Me.lblDOB.Location = New System.Drawing.Point(12, 122)
        Me.lblDOB.Name = "lblDOB"
        Me.lblDOB.Size = New System.Drawing.Size(89, 13)
        Me.lblDOB.TabIndex = 2
        Me.lblDOB.Text = "DATE OF BIRTH"
        '
        'lblClass
        '
        Me.lblClass.AutoSize = True
        Me.lblClass.Location = New System.Drawing.Point(12, 232)
        Me.lblClass.Name = "lblClass"
        Me.lblClass.Size = New System.Drawing.Size(77, 13)
        Me.lblClass.TabIndex = 3
        Me.lblClass.Text = "CLASS/FORM"
        '
        'lblParent
        '
        Me.lblParent.AutoSize = True
        Me.lblParent.Location = New System.Drawing.Point(12, 274)
        Me.lblParent.Name = "lblParent"
        Me.lblParent.Size = New System.Drawing.Size(147, 13)
        Me.lblParent.TabIndex = 4
        Me.lblParent.Text = "PARENT/GUARDIAN NAME"
        '
        'lblPhone
        '
        Me.lblPhone.AutoSize = True
        Me.lblPhone.Location = New System.Drawing.Point(12, 321)
        Me.lblPhone.Name = "lblPhone"
        Me.lblPhone.Size = New System.Drawing.Size(99, 13)
        Me.lblPhone.TabIndex = 5
        Me.lblPhone.Text = "CONTACT PHONE"
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Location = New System.Drawing.Point(12, 364)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(94, 13)
        Me.lblEmail.TabIndex = 6
        Me.lblEmail.Text = "EMAIL ADDRESS"
        '
        'lblAddress
        '
        Me.lblAddress.AutoSize = True
        Me.lblAddress.Location = New System.Drawing.Point(12, 403)
        Me.lblAddress.Name = "lblAddress"
        Me.lblAddress.Size = New System.Drawing.Size(59, 13)
        Me.lblAddress.TabIndex = 7
        Me.lblAddress.Text = "ADDRESS"
        '
        'lblPrevSchool
        '
        Me.lblPrevSchool.AutoSize = True
        Me.lblPrevSchool.Location = New System.Drawing.Point(12, 445)
        Me.lblPrevSchool.Name = "lblPrevSchool"
        Me.lblPrevSchool.Size = New System.Drawing.Size(109, 13)
        Me.lblPrevSchool.TabIndex = 8
        Me.lblPrevSchool.Text = "PREVIOUS SCHOOL"
        '
        'grpGender
        '
        Me.grpGender.Controls.Add(Me.rbOther)
        Me.grpGender.Controls.Add(Me.rbFemale)
        Me.grpGender.Controls.Add(Me.rbMale)
        Me.grpGender.Location = New System.Drawing.Point(15, 164)
        Me.grpGender.Name = "grpGender"
        Me.grpGender.Size = New System.Drawing.Size(496, 52)
        Me.grpGender.TabIndex = 11
        Me.grpGender.TabStop = False
        Me.grpGender.Text = "GENDER"
        '
        'rbOther
        '
        Me.rbOther.AutoSize = True
        Me.rbOther.Location = New System.Drawing.Point(381, 20)
        Me.rbOther.Name = "rbOther"
        Me.rbOther.Size = New System.Drawing.Size(63, 17)
        Me.rbOther.TabIndex = 2
        Me.rbOther.TabStop = True
        Me.rbOther.Text = "OTHER"
        Me.rbOther.UseVisualStyleBackColor = True
        '
        'rbFemale
        '
        Me.rbFemale.AutoSize = True
        Me.rbFemale.Location = New System.Drawing.Point(242, 20)
        Me.rbFemale.Name = "rbFemale"
        Me.rbFemale.Size = New System.Drawing.Size(67, 17)
        Me.rbFemale.TabIndex = 1
        Me.rbFemale.TabStop = True
        Me.rbFemale.Text = "FEMALE"
        Me.rbFemale.UseVisualStyleBackColor = True
        '
        'rbMale
        '
        Me.rbMale.AutoSize = True
        Me.rbMale.Location = New System.Drawing.Point(107, 20)
        Me.rbMale.Name = "rbMale"
        Me.rbMale.Size = New System.Drawing.Size(54, 17)
        Me.rbMale.TabIndex = 0
        Me.rbMale.TabStop = True
        Me.rbMale.Text = "MALE"
        Me.rbMale.UseVisualStyleBackColor = True
        '
        'txtAdmNo
        '
        Me.txtAdmNo.Location = New System.Drawing.Point(208, 29)
        Me.txtAdmNo.Name = "txtAdmNo"
        Me.txtAdmNo.Size = New System.Drawing.Size(149, 20)
        Me.txtAdmNo.TabIndex = 12
        '
        'txtFullName
        '
        Me.txtFullName.Location = New System.Drawing.Point(208, 70)
        Me.txtFullName.Name = "txtFullName"
        Me.txtFullName.Size = New System.Drawing.Size(310, 20)
        Me.txtFullName.TabIndex = 13
        '
        'dtpDOB
        '
        Me.dtpDOB.Location = New System.Drawing.Point(208, 115)
        Me.dtpDOB.Name = "dtpDOB"
        Me.dtpDOB.Size = New System.Drawing.Size(200, 20)
        Me.dtpDOB.TabIndex = 14
        '
        'cmbClass
        '
        Me.cmbClass.FormattingEnabled = True
        Me.cmbClass.Location = New System.Drawing.Point(208, 224)
        Me.cmbClass.Name = "cmbClass"
        Me.cmbClass.Size = New System.Drawing.Size(121, 21)
        Me.cmbClass.TabIndex = 15
        '
        'txtParent
        '
        Me.txtParent.Location = New System.Drawing.Point(208, 266)
        Me.txtParent.Name = "txtParent"
        Me.txtParent.Size = New System.Drawing.Size(310, 20)
        Me.txtParent.TabIndex = 16
        '
        'txtPhone
        '
        Me.txtPhone.Location = New System.Drawing.Point(208, 313)
        Me.txtPhone.Name = "txtPhone"
        Me.txtPhone.Size = New System.Drawing.Size(200, 20)
        Me.txtPhone.TabIndex = 17
        '
        'txtEmail
        '
        Me.txtEmail.Location = New System.Drawing.Point(208, 357)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(310, 20)
        Me.txtEmail.TabIndex = 18
        '
        'txtAddress
        '
        Me.txtAddress.Location = New System.Drawing.Point(208, 395)
        Me.txtAddress.MaxLength = 150
        Me.txtAddress.Multiline = True
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(100, 20)
        Me.txtAddress.TabIndex = 19
        '
        'txtPrevSchool
        '
        Me.txtPrevSchool.Location = New System.Drawing.Point(208, 437)
        Me.txtPrevSchool.Name = "txtPrevSchool"
        Me.txtPrevSchool.Size = New System.Drawing.Size(310, 20)
        Me.txtPrevSchool.TabIndex = 20
        '
        'chkMedical
        '
        Me.chkMedical.AutoSize = True
        Me.chkMedical.Location = New System.Drawing.Point(12, 492)
        Me.chkMedical.Name = "chkMedical"
        Me.chkMedical.Size = New System.Drawing.Size(136, 17)
        Me.chkMedical.TabIndex = 21
        Me.chkMedical.Text = "MEDICAL CONDITION"
        Me.chkMedical.UseVisualStyleBackColor = True
        '
        'txtMedical
        '
        Me.txtMedical.Enabled = False
        Me.txtMedical.Location = New System.Drawing.Point(208, 489)
        Me.txtMedical.Name = "txtMedical"
        Me.txtMedical.Size = New System.Drawing.Size(328, 20)
        Me.txtMedical.TabIndex = 22
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(136, 555)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(86, 44)
        Me.btnSave.TabIndex = 23
        Me.btnSave.Text = "REGISTER STUDENT"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(316, 555)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(77, 44)
        Me.btnClear.TabIndex = 24
        Me.btnClear.Text = "CLEAR FORM"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(487, 555)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(75, 44)
        Me.btnExit.TabIndex = 25
        Me.btnExit.Text = "CLOSE "
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'errProvider
        '
        Me.errProvider.ContainerControl = Me
        '
        'frmStudentRegistration
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(884, 636)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.txtMedical)
        Me.Controls.Add(Me.chkMedical)
        Me.Controls.Add(Me.txtPrevSchool)
        Me.Controls.Add(Me.txtAddress)
        Me.Controls.Add(Me.txtEmail)
        Me.Controls.Add(Me.txtPhone)
        Me.Controls.Add(Me.txtParent)
        Me.Controls.Add(Me.cmbClass)
        Me.Controls.Add(Me.dtpDOB)
        Me.Controls.Add(Me.txtFullName)
        Me.Controls.Add(Me.txtAdmNo)
        Me.Controls.Add(Me.grpGender)
        Me.Controls.Add(Me.lblPrevSchool)
        Me.Controls.Add(Me.lblAddress)
        Me.Controls.Add(Me.lblEmail)
        Me.Controls.Add(Me.lblPhone)
        Me.Controls.Add(Me.lblParent)
        Me.Controls.Add(Me.lblClass)
        Me.Controls.Add(Me.lblDOB)
        Me.Controls.Add(Me.LblFullname)
        Me.Controls.Add(Me.LblAdmNo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "frmStudentRegistration"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "BRIGHT FUTURE ACADEMY- NEW STUDENT REGISTRATION"
        Me.grpGender.ResumeLayout(False)
        Me.grpGender.PerformLayout()
        CType(Me.errProvider, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LblAdmNo As Label
    Friend WithEvents LblFullname As Label
    Friend WithEvents lblDOB As Label
    Friend WithEvents lblClass As Label
    Friend WithEvents lblParent As Label
    Friend WithEvents lblPhone As Label
    Friend WithEvents lblEmail As Label
    Friend WithEvents lblAddress As Label
    Friend WithEvents lblPrevSchool As Label
    Friend WithEvents grpGender As GroupBox
    Friend WithEvents rbMale As RadioButton
    Friend WithEvents rbOther As RadioButton
    Friend WithEvents rbFemale As RadioButton
    Friend WithEvents txtAdmNo As TextBox
    Friend WithEvents txtFullName As TextBox
    Friend WithEvents dtpDOB As DateTimePicker
    Friend WithEvents cmbClass As ComboBox
    Friend WithEvents txtParent As TextBox
    Friend WithEvents txtPhone As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents txtPrevSchool As TextBox
    Friend WithEvents chkMedical As CheckBox
    Friend WithEvents txtMedical As TextBox
    Friend WithEvents btnSave As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents errProvider As ErrorProvider
End Class
