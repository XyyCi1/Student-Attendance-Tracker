Public Class Form1
    Private studentList As New List(Of String)

    Private attendanceRecord As New Dictionary(Of String, String)

    Private Sub btnAddStudent_Click(sender As Object, e As EventArgs) Handles btnAddStudent.Click
        Dim name As String = txtStudentName.Text.Trim()

        If name <> "" And Not studentList.Contains(name) Then
            studentList.Add(name)
            lstStudents.Items.Add(name)
            txtStudentName.Clear()
        Else
            MessageBox.Show("Enter a new student name.")
        End If
    End Sub

    Private Sub btnMark_Click(sender As Object, e As EventArgs) Handles btnMark.Click
        If lstStudents.SelectedItem Is Nothing Then
            MessageBox.Show("Select a student from the list.")
            Return
        End If

        If cmbStatus.SelectedItem Is Nothing Then
            MessageBox.Show("Select attendance status.")
            Return
        End If

        Dim selectedStudent As String = lstStudents.SelectedItem.ToString()
        Dim status As String = cmbStatus.SelectedItem.ToString()

        attendanceRecord(selectedStudent) = status
        MessageBox.Show($"{selectedStudent} marked as {status}.")
    End Sub

    Private Sub btnView_Click(sender As Object, e As EventArgs) Handles btnView.Click
        lstAttendance.Items.Clear()

        If attendanceRecord.Count = 0 Then
            lstAttendance.Items.Add("No attendance records yet.")
            Return
        End If

        For Each student In studentList
            Dim status As String = If(attendanceRecord.ContainsKey(student), attendanceRecord(student), "Not marked")
            lstAttendance.Items.Add($"{student}: {status}")
        Next
    End Sub

End Class

