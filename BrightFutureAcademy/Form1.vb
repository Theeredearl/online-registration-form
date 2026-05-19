Imports System.Text.RegularExpressions
Public Class frmStudentRegistration
    Private Sub Label10_Click(sender As Object, e As EventArgs)

    End Sub
    Private admCounter As Integer = 1
    Private Sub frmStudentRegistration_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbClass.Items.Add("Form 1")
        cmbClass.Items.Add("Form 2")
        cmbClass.Items.Add("Form 3")
        cmbClass.Items.Add("Form 4")

        dtpDOB.Value = DateTime.Today.AddYears(-14)

        txtMedical.Enabled = False
        GenerateAdmNo()
    End Sub

    Private Sub lblPrevSchool_Click(sender As Object, e As EventArgs) Handles lblPrevSchool.Click

    End Sub

    Private Sub txtAdmNo_TextChanged(sender As Object, e As EventArgs) Handles txtAdmNo.TextChanged
        Dim cursorPos As Integer = txtAdmNo.SelectionStart
        txtAdmNo.Text = txtAdmNo.Text.ToUpper()
        txtAdmNo.SelectionStart = cursorPos
    End Sub
    Private Sub txtPhone_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPhone.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> Chr(8) Then
            e.Handled = True
        End If
    End Sub

    Private Sub dtpDOB_ValueChanged(sender As Object, e As EventArgs) Handles dtpDOB.ValueChanged
        Dim today As Date = DateTime.Today
        Dim dob As Date = dtpDOB.Value
        Dim age As Integer = today.Year - dob.Year
        If dob.Date > today.AddYears(-age) Then
            age -= 1
        End If
        If age < 10 OrElse age > 24 Then
            errProvider.SetError(dtpDOB, "Student must be between 10 and 24 years old.")
        Else
            errProvider.SetError(dtpDOB, "")
        End If
    End Sub

    Private Sub chkMedical_CheckedChanged(sender As Object, e As EventArgs) Handles chkMedical.CheckedChanged
        If chkMedical.Checked Then
            txtMedical.Enabled = True
            txtMedical.Focus()
        Else
            txtMedical.Enabled = False
            txtMedical.Clear()
            errProvider.SetError(txtMedical, "")
        End If
    End Sub
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim isValid As Boolean = True

        If txtAdmNo.Text.Trim() = "" OrElse txtAdmNo.Text.Trim().Length <> 10 OrElse
       Not Char.IsLetter(txtAdmNo.Text(0)) OrElse Not Char.IsLetter(txtAdmNo.Text(1)) OrElse
       Not IsNumeric(txtAdmNo.Text.Substring(2)) Then
            errProvider.SetError(txtAdmNo, "Admission Number must be 2 letters followed by 8 digits (e.g. BF20250001)")
            isValid = False
        Else
            errProvider.SetError(txtAdmNo, "")
        End If

        If txtFullName.Text.Trim() = "" OrElse txtFullName.Text.Trim().Length < 5 OrElse IsNumeric(txtFullName.Text.Trim()) Then
            errProvider.SetError(txtFullName, "Full Name is required and must be at least 5 characters")
            isValid = False
        Else
            errProvider.SetError(txtFullName, "")
        End If

        Dim today As Date = DateTime.Today
        Dim dob As Date = dtpDOB.Value
        Dim age As Integer = today.Year - dob.Year
        If dob.Date > today.AddYears(-age) Then
            age -= 1
        End If
        If age < 10 OrElse age > 24 Then
            errProvider.SetError(dtpDOB, "Student must be between 10 and 24 years old")
            isValid = False
        Else
            errProvider.SetError(dtpDOB, "")
        End If

        If Not rbMale.Checked AndAlso Not rbFemale.Checked AndAlso Not rbOther.Checked Then
            errProvider.SetError(grpGender, "Please select a gender")
            isValid = False
        Else
            errProvider.SetError(grpGender, "")
        End If

        If cmbClass.SelectedIndex = -1 Then
            errProvider.SetError(cmbClass, "Please select a class")
            isValid = False
        Else
            errProvider.SetError(cmbClass, "")
        End If

        If txtParent.Text.Trim() = "" OrElse txtParent.Text.Trim().Length < 3 Then
            errProvider.SetError(txtParent, "Parent/Guardian name is required (min 3 characters)")
            isValid = False
        Else
            errProvider.SetError(txtParent, "")
        End If

        If txtPhone.Text.Trim() = "" OrElse txtPhone.Text.Trim().Length <> 10 OrElse
       Not (txtPhone.Text.StartsWith("07") OrElse txtPhone.Text.StartsWith("01")) Then
            errProvider.SetError(txtPhone, "Phone must be 10 digits starting with 07 or 01")
            isValid = False
        Else
            errProvider.SetError(txtPhone, "")
        End If

        If txtEmail.Text.Trim() <> "" Then
            Dim emailPattern As String = "^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"
            If Not Regex.IsMatch(txtEmail.Text.Trim(), emailPattern) Then
                errProvider.SetError(txtEmail, "Please enter a valid email address (e.g. john@gmail.com)")
                isValid = False
            Else
                errProvider.SetError(txtEmail, "")
            End If
        End If

        If chkMedical.Checked AndAlso txtMedical.Text.Trim() = "" Then
            errProvider.SetError(txtMedical, "Please describe the medical condition")
            isValid = False
        Else
            errProvider.SetError(txtMedical, "")
        End If

        If isValid Then
            MessageBox.Show("Student registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearForm()
            SaveToFile()
        ClearForm()
        End If
    End Sub
    Private Sub ClearForm()
        txtAdmNo.Clear()
        txtFullName.Clear()
        dtpDOB.Value = DateTime.Today.AddYears(-14)
        rbMale.Checked = False
        rbFemale.Checked = False
        rbOther.Checked = False
        cmbClass.SelectedIndex = -1
        txtParent.Clear()
        txtPhone.Clear()
        txtEmail.Clear()
        txtAddress.Clear()
        txtPrevSchool.Clear()
        chkMedical.Checked = False
        txtMedical.Clear()
        txtMedical.Enabled = False
        errProvider.Clear()
        GenerateAdmNo()
        admCounter += 1
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearForm()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to close?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            Me.Close()
        End If
    End Sub
    Private Sub GenerateAdmNo()
        Dim year As String = DateTime.Today.Year.ToString()
        Dim number As String = admCounter.ToString().PadLeft(4, "0"c)
        txtAdmNo.Text = "BF" & year & number
    End Sub
    Private Sub SaveToFile()
        Dim gender As String = ""
        If rbMale.Checked Then gender = "Male"
        If rbFemale.Checked Then gender = "Female"
        If rbOther.Checked Then gender = "Other"

        Dim filePath As String = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) & "\BrightFutureAcademy_Students.txt"
        Dim record As String =
            "================================" & Environment.NewLine &
            "Adm No     : " & txtAdmNo.Text & Environment.NewLine &
            "Full Name  : " & txtFullName.Text.Trim() & Environment.NewLine &
            "DOB        : " & dtpDOB.Value.ToShortDateString() & Environment.NewLine &
            "Gender     : " & gender & Environment.NewLine &
            "Class      : " & cmbClass.Text & Environment.NewLine &
            "Parent     : " & txtParent.Text.Trim() & Environment.NewLine &
            "Phone      : " & txtPhone.Text & Environment.NewLine &
            "Email      : " & txtEmail.Text.Trim() & Environment.NewLine &
            "Address    : " & txtAddress.Text.Trim() & Environment.NewLine &
            "Prev School: " & txtPrevSchool.Text.Trim() & Environment.NewLine &
            "Medical    : " & txtMedical.Text.Trim() & Environment.NewLine &
            "Registered : " & DateTime.Now.ToString() & Environment.NewLine

        IO.File.AppendAllText(filePath, record)
    End Sub
End Class
