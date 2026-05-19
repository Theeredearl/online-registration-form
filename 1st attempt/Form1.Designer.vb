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
        Me.txtFullName = New System.Windows.Forms.Label()
        Me.txtAdmissionNo = New System.Windows.Forms.Label()
        Me.txtDOB = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtParentName = New System.Windows.Forms.Label()
        Me.txtEmail = New System.Windows.Forms.Label()
        Me.txtPhone = New System.Windows.Forms.Label()
        Me.txtAddress = New System.Windows.Forms.Label()
        Me.grpGender = New System.Windows.Forms.GroupBox()
        Me.rbOther = New System.Windows.Forms.RadioButton()
        Me.rbMale = New System.Windows.Forms.RadioButton()
        Me.rbFemale = New System.Windows.Forms.RadioButton()
        Me.txtPreviousSchool = New System.Windows.Forms.Label()
        Me.txtAdminNo = New System.Windows.Forms.TextBox()
        Me.txtNames = New System.Windows.Forms.TextBox()
        Me.txtPrevSchool = New System.Windows.Forms.TextBox()
        Me.txtAddresses = New System.Windows.Forms.TextBox()
        Me.txtEmailAddress = New System.Windows.Forms.TextBox()
        Me.txtContactPhone = New System.Windows.Forms.TextBox()
        Me.txtParents = New System.Windows.Forms.TextBox()
        Me.dtpDOB = New System.Windows.Forms.DateTimePicker()
        Me.cmbClass = New System.Windows.Forms.ComboBox()
        Me.chkMedical = New System.Windows.Forms.CheckBox()
        Me.txtMedicalDetails = New System.Windows.Forms.TextBox()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.grpGender.SuspendLayout()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtFullName
        '
        Me.txtFullName.AutoSize = True
        Me.txtFullName.Location = New System.Drawing.Point(51, 32)
        Me.txtFullName.Name = "txtFullName"
        Me.txtFullName.Size = New System.Drawing.Size(70, 13)
        Me.txtFullName.TabIndex = 0
        Me.txtFullName.Text = "FULL NAME:"
        '
        'txtAdmissionNo
        '
        Me.txtAdmissionNo.AutoSize = True
        Me.txtAdmissionNo.Location = New System.Drawing.Point(51, 75)
        Me.txtAdmissionNo.Name = "txtAdmissionNo"
        Me.txtAdmissionNo.Size = New System.Drawing.Size(117, 13)
        Me.txtAdmissionNo.TabIndex = 1
        Me.txtAdmissionNo.Text = "ADMISSION NUMBER"
        '
        'txtDOB
        '
        Me.txtDOB.AutoSize = True
        Me.txtDOB.Location = New System.Drawing.Point(51, 116)
        Me.txtDOB.Name = "txtDOB"
        Me.txtDOB.Size = New System.Drawing.Size(92, 13)
        Me.txtDOB.TabIndex = 2
        Me.txtDOB.Text = "DATE OF BIRTH:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(49, 218)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(80, 13)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "CLASS/FORM:"
        '
        'txtParentName
        '
        Me.txtParentName.AutoSize = True
        Me.txtParentName.Location = New System.Drawing.Point(49, 267)
        Me.txtParentName.Name = "txtParentName"
        Me.txtParentName.Size = New System.Drawing.Size(150, 13)
        Me.txtParentName.TabIndex = 4
        Me.txtParentName.Text = "PARENT/GUARDIAN NAME:"
        '
        'txtEmail
        '
        Me.txtEmail.AutoSize = True
        Me.txtEmail.Location = New System.Drawing.Point(51, 360)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(94, 13)
        Me.txtEmail.TabIndex = 5
        Me.txtEmail.Text = "EMAIL ADDRESS"
        '
        'txtPhone
        '
        Me.txtPhone.AutoSize = True
        Me.txtPhone.Location = New System.Drawing.Point(51, 307)
        Me.txtPhone.Name = "txtPhone"
        Me.txtPhone.Size = New System.Drawing.Size(149, 13)
        Me.txtPhone.TabIndex = 6
        Me.txtPhone.Text = "CONTACT PHONE NUMBER"
        '
        'txtAddress
        '
        Me.txtAddress.AutoSize = True
        Me.txtAddress.Location = New System.Drawing.Point(51, 407)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(59, 13)
        Me.txtAddress.TabIndex = 7
        Me.txtAddress.Text = "ADDRESS"
        '
        'grpGender
        '
        Me.grpGender.Controls.Add(Me.rbOther)
        Me.grpGender.Controls.Add(Me.rbMale)
        Me.grpGender.Controls.Add(Me.rbFemale)
        Me.grpGender.Location = New System.Drawing.Point(54, 154)
        Me.grpGender.Name = "grpGender"
        Me.grpGender.Size = New System.Drawing.Size(491, 31)
        Me.grpGender.TabIndex = 8
        Me.grpGender.TabStop = False
        Me.grpGender.Text = "GENDER"
        '
        'rbOther
        '
        Me.rbOther.AutoSize = True
        Me.rbOther.Location = New System.Drawing.Point(401, 14)
        Me.rbOther.Name = "rbOther"
        Me.rbOther.Size = New System.Drawing.Size(63, 17)
        Me.rbOther.TabIndex = 11
        Me.rbOther.TabStop = True
        Me.rbOther.Text = "OTHER"
        Me.rbOther.UseVisualStyleBackColor = True
        '
        'rbMale
        '
        Me.rbMale.AutoSize = True
        Me.rbMale.Location = New System.Drawing.Point(91, 14)
        Me.rbMale.Name = "rbMale"
        Me.rbMale.Size = New System.Drawing.Size(54, 17)
        Me.rbMale.TabIndex = 9
        Me.rbMale.TabStop = True
        Me.rbMale.Text = "MALE"
        Me.rbMale.UseVisualStyleBackColor = True
        '
        'rbFemale
        '
        Me.rbFemale.AutoSize = True
        Me.rbFemale.Location = New System.Drawing.Point(237, 14)
        Me.rbFemale.Name = "rbFemale"
        Me.rbFemale.Size = New System.Drawing.Size(67, 17)
        Me.rbFemale.TabIndex = 10
        Me.rbFemale.TabStop = True
        Me.rbFemale.Text = "FEMALE"
        Me.rbFemale.UseVisualStyleBackColor = True
        '
        'txtPreviousSchool
        '
        Me.txtPreviousSchool.AutoSize = True
        Me.txtPreviousSchool.Location = New System.Drawing.Point(49, 453)
        Me.txtPreviousSchool.Name = "txtPreviousSchool"
        Me.txtPreviousSchool.Size = New System.Drawing.Size(109, 13)
        Me.txtPreviousSchool.TabIndex = 9
        Me.txtPreviousSchool.Text = "PREVIOUS SCHOOL"
        '
        'txtAdminNo
        '
        Me.txtAdminNo.Location = New System.Drawing.Point(248, 68)
        Me.txtAdminNo.Name = "txtAdminNo"
        Me.txtAdminNo.Size = New System.Drawing.Size(100, 20)
        Me.txtAdminNo.TabIndex = 11
        '
        'txtNames
        '
        Me.txtNames.Location = New System.Drawing.Point(248, 29)
        Me.txtNames.Name = "txtNames"
        Me.txtNames.Size = New System.Drawing.Size(354, 20)
        Me.txtNames.TabIndex = 12
        '
        'txtPrevSchool
        '
        Me.txtPrevSchool.Location = New System.Drawing.Point(248, 446)
        Me.txtPrevSchool.Name = "txtPrevSchool"
        Me.txtPrevSchool.Size = New System.Drawing.Size(307, 20)
        Me.txtPrevSchool.TabIndex = 13
        '
        'txtAddresses
        '
        Me.txtAddresses.Location = New System.Drawing.Point(248, 404)
        Me.txtAddresses.MaxLength = 150
        Me.txtAddresses.Multiline = True
        Me.txtAddresses.Name = "txtAddresses"
        Me.txtAddresses.Size = New System.Drawing.Size(270, 20)
        Me.txtAddresses.TabIndex = 14
        '
        'txtEmailAddress
        '
        Me.txtEmailAddress.Location = New System.Drawing.Point(248, 353)
        Me.txtEmailAddress.Name = "txtEmailAddress"
        Me.txtEmailAddress.Size = New System.Drawing.Size(307, 20)
        Me.txtEmailAddress.TabIndex = 15
        '
        'txtContactPhone
        '
        Me.txtContactPhone.Location = New System.Drawing.Point(248, 304)
        Me.txtContactPhone.Name = "txtContactPhone"
        Me.txtContactPhone.Size = New System.Drawing.Size(200, 20)
        Me.txtContactPhone.TabIndex = 16
        '
        'txtParents
        '
        Me.txtParents.Location = New System.Drawing.Point(248, 260)
        Me.txtParents.Name = "txtParents"
        Me.txtParents.Size = New System.Drawing.Size(354, 20)
        Me.txtParents.TabIndex = 17
        '
        'dtpDOB
        '
        Me.dtpDOB.Location = New System.Drawing.Point(248, 108)
        Me.dtpDOB.Name = "dtpDOB"
        Me.dtpDOB.Size = New System.Drawing.Size(200, 20)
        Me.dtpDOB.TabIndex = 18
        '
        'cmbClass
        '
        Me.cmbClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbClass.FormattingEnabled = True
        Me.cmbClass.Location = New System.Drawing.Point(248, 218)
        Me.cmbClass.Name = "cmbClass"
        Me.cmbClass.Size = New System.Drawing.Size(121, 21)
        Me.cmbClass.TabIndex = 19
        '
        'chkMedical
        '
        Me.chkMedical.AutoSize = True
        Me.chkMedical.Location = New System.Drawing.Point(52, 511)
        Me.chkMedical.Name = "chkMedical"
        Me.chkMedical.Size = New System.Drawing.Size(136, 17)
        Me.chkMedical.TabIndex = 20
        Me.chkMedical.Text = "MEDICAL CONDITION"
        Me.chkMedical.UseVisualStyleBackColor = True
        '
        'txtMedicalDetails
        '
        Me.txtMedicalDetails.Location = New System.Drawing.Point(258, 508)
        Me.txtMedicalDetails.Name = "txtMedicalDetails"
        Me.txtMedicalDetails.Size = New System.Drawing.Size(297, 20)
        Me.txtMedicalDetails.TabIndex = 21
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(202, 576)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(75, 23)
        Me.btnSave.TabIndex = 22
        Me.btnSave.Text = "REGISTER"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(388, 576)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(75, 23)
        Me.btnClear.TabIndex = 23
        Me.btnClear.Text = "CLEAR"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(575, 576)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(75, 23)
        Me.btnClose.TabIndex = 24
        Me.btnClose.Text = "CLOSE"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'ErrorProvider1
        '
        Me.ErrorProvider1.ContainerControl = Me
        '
        'frmStudentRegistration
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(884, 611)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.txtMedicalDetails)
        Me.Controls.Add(Me.chkMedical)
        Me.Controls.Add(Me.cmbClass)
        Me.Controls.Add(Me.dtpDOB)
        Me.Controls.Add(Me.txtParents)
        Me.Controls.Add(Me.txtContactPhone)
        Me.Controls.Add(Me.txtEmailAddress)
        Me.Controls.Add(Me.txtAddresses)
        Me.Controls.Add(Me.txtPrevSchool)
        Me.Controls.Add(Me.txtNames)
        Me.Controls.Add(Me.txtAdminNo)
        Me.Controls.Add(Me.txtPreviousSchool)
        Me.Controls.Add(Me.grpGender)
        Me.Controls.Add(Me.txtAddress)
        Me.Controls.Add(Me.txtPhone)
        Me.Controls.Add(Me.txtEmail)
        Me.Controls.Add(Me.txtParentName)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtDOB)
        Me.Controls.Add(Me.txtAdmissionNo)
        Me.Controls.Add(Me.txtFullName)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "frmStudentRegistration"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Bright Future Academy – New Student Registration"
        Me.grpGender.ResumeLayout(False)
        Me.grpGender.PerformLayout()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtFullName As Label
    Friend WithEvents txtAdmissionNo As Label
    Friend WithEvents txtDOB As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtParentName As Label
    Friend WithEvents txtEmail As Label
    Friend WithEvents txtPhone As Label
    Friend WithEvents txtAddress As Label
    Friend WithEvents grpGender As GroupBox
    Friend WithEvents rbFemale As RadioButton
    Friend WithEvents rbMale As RadioButton
    Friend WithEvents rbOther As RadioButton
    Friend WithEvents txtPreviousSchool As Label
    Friend WithEvents txtAdminNo As TextBox
    Friend WithEvents txtNames As TextBox
    Friend WithEvents txtPrevSchool As TextBox
    Friend WithEvents txtAddresses As TextBox
    Friend WithEvents txtEmailAddress As TextBox
    Friend WithEvents txtContactPhone As TextBox
    Friend WithEvents txtParents As TextBox
    Friend WithEvents dtpDOB As DateTimePicker
    Friend WithEvents cmbClass As ComboBox
    Friend WithEvents chkMedical As CheckBox
    Friend WithEvents txtMedicalDetails As TextBox
    Friend WithEvents btnSave As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnClose As Button
    Friend WithEvents ErrorProvider1 As ErrorProvider
End Class
