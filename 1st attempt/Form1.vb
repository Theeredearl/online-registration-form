Imports System.IO
Imports System.Text
Imports System.Text.RegularExpressions

Public Class frmStudentRegistration
    Private ReadOnly AdmissionFilePath As String = "last_admission.txt"

    Private Sub frmStudentRegistration_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbClass.Items.Add("Form 1")
        cmbClass.Items.Add("Form 2")
        cmbClass.Items.Add("Form 3")
        cmbClass.Items.Add("Form 4")

        cmbClass.SelectedIndex = -1
        txtMedicalDetails.Enabled = False
        txtAdminNo.Text = GenerateAdmissionNumber()
    End Sub

    Private Function GenerateAdmissionNumber() As String
        Dim lastNumber As Integer = 0
        Dim year As String = DateTime.Today.Year.ToString().Substring(2)

        If File.Exists(AdmissionFilePath) Then
            Dim content As String = File.ReadAllText(AdmissionFilePath).Trim()
            Integer.TryParse(content, lastNumber)
        End If

        lastNumber += 1
        File.WriteAllText(AdmissionFilePath, lastNumber.ToString())

        Return "BF" & year & lastNumber.ToString("D4")
    End Function

    Private Sub txtAdminNo_TextChanged(sender As Object, e As EventArgs) Handles txtAdminNo.TextChanged
        Dim upper As String = txtAdminNo.Text.ToUpper()
        If txtAdminNo.Text <> upper Then
            Dim pos As Integer = txtAdminNo.SelectionStart
            txtAdminNo.Text = upper
            txtAdminNo.SelectionStart = pos
        End If

        If txtAdminNo.Text.Length = 10 Then
            ErrorProvider1.SetError(txtAdminNo, "")
        End If
    End Sub

    Private Sub txtContactPhone_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtContactPhone.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtContactPhone_TextChanged(sender As Object, e As EventArgs) Handles txtContactPhone.TextChanged
        If txtContactPhone.Text.Trim().Length = 10 Then
            ErrorProvider1.SetError(txtContactPhone, "")
        End If
    End Sub

    Private Sub chkMedical_CheckedChanged(sender As Object, e As EventArgs) Handles chkMedical.CheckedChanged
        txtMedicalDetails.Enabled = chkMedical.Checked
    End Sub

    Private Sub Gender_CheckedChanged(sender As Object, e As EventArgs) _
        Handles rbMale.CheckedChanged, rbFemale.CheckedChanged, rbOther.CheckedChanged

        ErrorProvider1.Clear()

        If Not rbMale.Checked AndAlso Not rbFemale.Checked AndAlso Not rbOther.Checked Then
            ErrorProvider1.SetError(grpGender, "Please select a gender.")
        Else
            ErrorProvider1.SetError(grpGender, "")
        End If
    End Sub

    Private Function CalculateAge(dob As DateTime) As Integer
        Dim age As Integer = DateTime.Today.Year - dob.Year
        If dob > DateTime.Today.AddYears(-age) Then age -= 1
        Return age
    End Function

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        ErrorProvider1.Clear()

        If txtAdminNo.Text.Length <> 10 Then
            ErrorProvider1.SetError(txtAdminNo, "Admission number must be exactly 10 characters.")
            Exit Sub
        End If

        If txtNames.Text.Trim().Length < 5 Then
            ErrorProvider1.SetError(txtNames, "Enter a valid full name.")
            Exit Sub
        End If

        Dim age As Integer = CalculateAge(dtpDOB.Value)
        If age < 10 OrElse age > 24 Then
            ErrorProvider1.SetError(dtpDOB, "Student age must be between 10 and 24.")
            Exit Sub
        End If

        If Not rbMale.Checked AndAlso Not rbFemale.Checked AndAlso Not rbOther.Checked Then
            ErrorProvider1.SetError(grpGender, "Select a gender.")
            Exit Sub
        End If

        If cmbClass.SelectedIndex = -1 Then
            ErrorProvider1.SetError(cmbClass, "Select a class.")
            Exit Sub
        End If

        If txtParents.Text.Trim().Length < 3 Then
            ErrorProvider1.SetError(txtParents, "Enter parent/guardian name.")
            Exit Sub
        End If

        If txtContactPhone.Text.Trim().Length <> 10 Then
            ErrorProvider1.SetError(txtContactPhone, "Phone must be 10 digits.")
            Exit Sub
        End If

        If txtEmailAddress.Text.Trim() <> "" Then
            Dim emailPattern As String = "^[a-zA-Z0-9._%+\-]+@[a-zA-Z0-9.\-]+\.[a-zA-Z]{2,}$"
            If Not Regex.IsMatch(txtEmailAddress.Text.Trim(), emailPattern) Then
                ErrorProvider1.SetError(txtEmailAddress, "Invalid email.")
                Exit Sub
            End If
        End If

        If chkMedical.Checked AndAlso txtMedicalDetails.Text.Trim() = "" Then
            ErrorProvider1.SetError(txtMedicalDetails, "Enter medical details.")
            Exit Sub
        End If

        Dim gender As String = "Not specified"
        If rbMale.Checked Then gender = "Male"
        If rbFemale.Checked Then gender = "Female"
        If rbOther.Checked Then gender = "Other"

        Dim medical As String = "None"
        If chkMedical.Checked Then medical = txtMedicalDetails.Text.Trim()

        Dim summary As New StringBuilder()
        summary.AppendLine("STUDENT REGISTRATION")
        summary.AppendLine("")
        summary.AppendLine("Admission No : " & txtAdminNo.Text)
        summary.AppendLine("Full Name    : " & txtNames.Text.Trim())
        summary.AppendLine("Date of Birth: " & dtpDOB.Value.ToString("dd/MM/yyyy"))
        summary.AppendLine("Age          : " & CalculateAge(dtpDOB.Value))
        summary.AppendLine("Gender       : " & gender)
        summary.AppendLine("Class        : " & cmbClass.SelectedItem.ToString())
        summary.AppendLine("Parent       : " & txtParents.Text.Trim())
        summary.AppendLine("Phone        : " & txtContactPhone.Text)

        If txtEmailAddress.Text = "" Then
            summary.AppendLine("Email        : N/A")
        Else
            summary.AppendLine("Email        : " & txtEmailAddress.Text)
        End If

        If txtPrevSchool.Text = "" Then
            summary.AppendLine("Prev School  : N/A")
        Else
            summary.AppendLine("Prev School  : " & txtPrevSchool.Text)
        End If

        summary.AppendLine("Medical      : " & medical)

        MessageBox.Show(summary.ToString(), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Dim saveFolder As String = Application.StartupPath & "\StudentRecords\"
        If Not Directory.Exists(saveFolder) Then
            Directory.CreateDirectory(saveFolder)
        End If

        Dim fileName As String = saveFolder & txtAdminNo.Text & ".txt"
        File.WriteAllText(fileName, summary.ToString())

        ClearForm()
    End Sub

    Private Sub ClearForm()
        txtAdminNo.Text = GenerateAdmissionNumber()
        txtNames.Text = ""
        txtParents.Text = ""
        txtContactPhone.Text = ""
        txtEmailAddress.Text = ""
        txtPrevSchool.Text = ""
        txtMedicalDetails.Text = ""

        rbMale.Checked = False
        rbFemale.Checked = False
        rbOther.Checked = False

        cmbClass.SelectedIndex = -1
        chkMedical.Checked = False
        txtMedicalDetails.Enabled = False

        ErrorProvider1.Clear()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearForm()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        If MessageBox.Show("Exit?", "Confirm", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Me.Close()
        End If
    End Sub

End Class