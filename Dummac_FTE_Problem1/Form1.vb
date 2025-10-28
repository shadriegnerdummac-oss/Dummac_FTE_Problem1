Public Class Form1
    Public artwork As Object
    Public Status As Object


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbCategory.Items.AddRange(New String() {"Painting", "Sculpture", "Digital Art", "Photograpy", "Crafts"})
    End Sub

    Private Sub btnAnalyze_Click(sender As Object, e As EventArgs) Handles btnAnalyze.Click

        MessageBox.Show("Analyzing...")
        MessageBox.Show("Total no. of artworks recorded: ")
    End Sub
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click


        Dim ArtworkTitle As String = txtTitle.Text.Trim()
        Dim ArtistName As String = txtName.Text.Trim()
        Dim ArtPrice As Integer = txtPrice.Text.Trim()

        If String.IsNullOrEmpty(ArtworkTitle) Then
            MessageBox.Show("No Artwork Title", "Invalid")
            Return
        End If

        If String.IsNullOrEmpty(ArtistName) Then
            MessageBox.Show("No Artist Name", "Invalid")
            Return
        End If

        If String.IsNullOrEmpty(ArtPrice) Then
            MessageBox.Show("Invalid")
            Return
        End If

        Dim Category As String = cmbCategory.SelectedItem.ToString()
        'If artwork.Contains(ArtworkTitle) Then
        'artwork(ArtworkTitle) = status
        'ElseIf artwork.Contains(ArtistName) Then
        'artwork(ArtistName) = status
        'ElseIf artwork.Contains(ArtPrice) Then
        'artwork(ArtPrice) = status
        'End If

        Dim info As String = $"{ArtworkTitle} {ArtistName} {Category} {ArtPrice}"
        'Output.Items.Add(info)

        MessageBox.Show($"ArtPiece Add for Title: {ArtworkTitle} ,Artist Name: {ArtistName} ,Type: {Category} ,Price: {ArtPrice}")

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        MessageBox.Show("Cleared...")
    End Sub
End Class
