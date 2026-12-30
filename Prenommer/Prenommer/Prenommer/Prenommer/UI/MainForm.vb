Public Class MainForm
    Inherits Form

    Public Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try
            'Dim fichiersRecents As New FichierRecentMenuItem()
            ' Ajoutez le menu déroulant Fichiers Récents à un menu Strip principal
            Dim menuStrip As New MenuStrip()
            'menuStrip.Items.Add(fichiersRecents)
            MainMenuStrip = menuStrip
            Controls.Add(menuStrip)
        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message)
        End Try
    End Sub

End Class