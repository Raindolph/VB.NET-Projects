Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form2

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Optional: populate ComboBox1 if not already added in Properties -> Items
        If TextBox1.Items.Count = 0 Then
            TextBox1.Items.AddRange(New String() {"Mr.", "Ms.", "Mrs.", "Dr.", "Prof."})
        End If

        CalculateAge()
    End Sub

    ' Automatically calculate Age when Date Of Birth changes
    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged
        CalculateAge()
    End Sub

    Private Sub CalculateAge()
        Dim dob As Date = DateTimePicker1.Value.Date
        Dim today As Date = Date.Today
        Dim age As Integer = today.Year - dob.Year

        If dob > today.AddYears(-age) Then
            age -= 1
        End If

        If age < 0 Then age = 0

        ' Update this name if your Age box is not TextBox4
        TextBox6.Text = age.ToString()
    End Sub

    ' LOAD PHOTO BUTTON
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Using dialog As New OpenFileDialog()
            dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
            If dialog.ShowDialog() = DialogResult.OK Then
                PictureBox1.Image = Image.FromFile(dialog.FileName)
                PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
            End If
        End Using
    End Sub

    ' ADD BUTTON - Displays field values in DataGridView1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Make sure every control name below matches its (Name) in Form2's Properties window
        DataGridView1.Rows.Add(
            TextBox1.Text.Trim(),
            TextBox1.Text.Trim(),
            TextBox2.Text.Trim(),
            TextBox3.Text.Trim(),
            DateTimePicker1.Value.ToShortDateString(),
            TextBox4.Text.Trim(),
            TextBox5.Text.Trim(),
            TextBox6.Text.Trim(),
            TextBox7.Text.Trim(),
            TextBox8.Text.Trim(),
            TextBox9.Text.Trim(),
            TextBox10.Text.Trim()
        )

        ClearInputs()
    End Sub

    Private Sub ClearAllTextBoxes(parent As Control)
        For Each ctrl As Control In parent.Controls
            If TypeOf ctrl Is System.Windows.Forms.TextBox Then
                DirectCast(ctrl, System.Windows.Forms.TextBox).Clear()
            ElseIf ctrl.HasChildren Then
                ClearAllTextBoxes(ctrl)
            End If
        Next
    End Sub

    Private Sub ClearInputs()
        TextBox1.SelectedIndex = -1
        TextBox1.Text = ""

        ClearAllTextBoxes(Me)

        ' Temporarily pause ValueChanged so resetting DOB doesn't overwrite cleared Age with "0"
        RemoveHandler DateTimePicker1.ValueChanged, AddressOf DateTimePicker1_ValueChanged
        DateTimePicker1.Value = Date.Today
        AddHandler DateTimePicker1.ValueChanged, AddressOf DateTimePicker1_ValueChanged

        PictureBox1.Image = Nothing
    End Sub

    ' CLOSE BUTTON
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Application.Exit()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TextBox1.SelectedIndexChanged

    End Sub

    Private Sub TextBox4_TextChanged(sender As Object, e As EventArgs) Handles TextBox4.TextChanged

    End Sub

    Private Sub TextBox6_TextChanged(sender As Object, e As EventArgs) Handles TextBox6.TextChanged

    End Sub
End Class