<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.txtStudentName = New System.Windows.Forms.TextBox()
        Me.btnAddStudent = New System.Windows.Forms.Button()
        Me.lstStudents = New System.Windows.Forms.ListBox()
        Me.cmbStatus = New System.Windows.Forms.ComboBox()
        Me.btnMark = New System.Windows.Forms.Button()
        Me.btnView = New System.Windows.Forms.Button()
        Me.lstAttendance = New System.Windows.Forms.ListBox()
        Me.SuspendLayout()
        '
        'txtStudentName
        '
        Me.txtStudentName.Location = New System.Drawing.Point(129, 65)
        Me.txtStudentName.Name = "txtStudentName"
        Me.txtStudentName.Size = New System.Drawing.Size(100, 20)
        Me.txtStudentName.TabIndex = 0
        '
        'btnAddStudent
        '
        Me.btnAddStudent.Location = New System.Drawing.Point(141, 91)
        Me.btnAddStudent.Name = "btnAddStudent"
        Me.btnAddStudent.Size = New System.Drawing.Size(75, 23)
        Me.btnAddStudent.TabIndex = 1
        Me.btnAddStudent.Text = "Add"
        Me.btnAddStudent.UseVisualStyleBackColor = True
        '
        'lstStudents
        '
        Me.lstStudents.FormattingEnabled = True
        Me.lstStudents.Location = New System.Drawing.Point(280, 64)
        Me.lstStudents.Name = "lstStudents"
        Me.lstStudents.Size = New System.Drawing.Size(120, 95)
        Me.lstStudents.TabIndex = 2
        '
        'cmbStatus
        '
        Me.cmbStatus.FormattingEnabled = True
        Me.cmbStatus.Items.AddRange(New Object() {"Present", "Absent"})
        Me.cmbStatus.Location = New System.Drawing.Point(406, 64)
        Me.cmbStatus.Name = "cmbStatus"
        Me.cmbStatus.Size = New System.Drawing.Size(121, 21)
        Me.cmbStatus.TabIndex = 3
        '
        'btnMark
        '
        Me.btnMark.Location = New System.Drawing.Point(430, 91)
        Me.btnMark.Name = "btnMark"
        Me.btnMark.Size = New System.Drawing.Size(75, 23)
        Me.btnMark.TabIndex = 1
        Me.btnMark.Text = "Set status"
        Me.btnMark.UseVisualStyleBackColor = True
        '
        'btnView
        '
        Me.btnView.Location = New System.Drawing.Point(592, 166)
        Me.btnView.Name = "btnView"
        Me.btnView.Size = New System.Drawing.Size(75, 23)
        Me.btnView.TabIndex = 1
        Me.btnView.Text = "View"
        Me.btnView.UseVisualStyleBackColor = True
        '
        'lstAttendance
        '
        Me.lstAttendance.FormattingEnabled = True
        Me.lstAttendance.Location = New System.Drawing.Point(571, 65)
        Me.lstAttendance.Name = "lstAttendance"
        Me.lstAttendance.Size = New System.Drawing.Size(120, 95)
        Me.lstAttendance.TabIndex = 2
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.cmbStatus)
        Me.Controls.Add(Me.lstAttendance)
        Me.Controls.Add(Me.lstStudents)
        Me.Controls.Add(Me.btnView)
        Me.Controls.Add(Me.btnMark)
        Me.Controls.Add(Me.btnAddStudent)
        Me.Controls.Add(Me.txtStudentName)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtStudentName As TextBox
    Friend WithEvents btnAddStudent As Button
    Friend WithEvents lstStudents As ListBox
    Friend WithEvents cmbStatus As ComboBox
    Friend WithEvents btnMark As Button
    Friend WithEvents btnView As Button
    Friend WithEvents lstAttendance As ListBox
End Class
