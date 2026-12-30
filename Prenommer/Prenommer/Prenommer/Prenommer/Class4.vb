Imports System.IO

Public Class Class4

    Public Class RecentFile

        Public Property FilePath As String
        Public Property FileName As String

        Public Sub AddRecent(filePath As String)

            Me.FilePath = filePath
            'Me.FileName = Path.GetFileName(filePath)
        End Sub
    End Class

    ' Propriété pour accéder à FichiersRecentsMenuItem.
    Public Property FichiersRecentsMenuItem As ToolStripMenuItem

    ' Procédure pour mettre à jour le menu des fichiers récents.
    Public Sub UpdateRecentFilesMenu(recentFiles As List(Of String))

        FichiersRecentsMenuItem.DropDownItems.Clear()
        For Each filePath As String In recentFiles
            Dim fileName As String = Path.GetFileName(filePath)
            Dim menuItem As New ToolStripMenuItem(fileName)

            AddHandler menuItem.Click, AddressOf FichiersRecentsMenuItem_Click

            ' Stocker le VRAI chemin du fichier spécifique dans le Tag
            menuItem.Tag = filePath
            FichiersRecentsMenuItem.DropDownItems.Add(menuItem)
        Next

    End Sub

    ' Gestionnaire d'événements corrigé pour le clic.
    Private Sub FichiersRecentsMenuItem_Click(sender As Object, e As EventArgs)

        Try
            ' On récupère proprement le chemin du fichier sur lequel l'utilisateur a cliqué
            Dim filePath As String = TryCast(DirectCast(sender, ToolStripMenuItem)?.Tag, String)

            ' Sécurité : On vérifie si le chemin est valide
            If String.IsNullOrEmpty(filePath) Then
                MessageBox.Show("Le chemin du fichier est null ou vide.")
                Exit Sub
            End If

            ' On vérifie si ce fichier existe bien sur le disque dur
            If File.Exists(filePath) Then
                ' Mettre à jour le menu des fichiers récents.
                Main.SetupRecentFilesMenu()

                ' Extraire la lettre alphabétique du fichier trouvé.
                Dim fileName As String = Path.GetFileNameWithoutExtension(filePath)
                If Not String.IsNullOrEmpty(fileName) Then
                    Dim firstLetter As Char = fileName(0)

                    ' Rechercher le nœud correspondant dans le TreeView1.
                    Dim node As TreeNode = Main.FindNodeByFirstLetter(Main.TreeView1.Nodes, firstLetter)

                    ' Si le nœud est trouvé, le sélectionner.
                    If node IsNot Nothing Then
                        Main.TreeView1.SelectedNode = node
                    End If
                End If
            Else
                ' Afficher un message d'erreur si le fichier spécifique n'existe pas.
                MessageBox.Show($"Le fichier récent n'existe pas : {filePath}")
            End If

        Catch ex As Exception
            MessageBox.Show($"Une erreur s'est produite lors de la sélection : {ex.Message}")
        End Try

    End Sub

    ' Procédure simplifiée d'écriture des logs (elle utilise votre module GlobalLogs.vb externe !)
    Public Sub WriteLog(message As String)
        Try
            ' Utilise le chemin défini dans votre module GlobalLogs global
            Dim logPath As String = GlobalLogs.LogFilePath
            Dim directoryPath As String = Path.GetDirectoryName(logPath)

            ' Sécurité : si le dossier de logs n'existe pas, on le crée
            If Not Directory.Exists(directoryPath) Then
                Directory.CreateDirectory(directoryPath)
            End If

            ' Écriture du message de log
            Using writer As New StreamWriter(logPath, True)
                writer.WriteLine($"{Date.Now}: {message}")
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur lors de l'écriture dans le fichier de log : " & ex.Message)
        End Try
    End Sub
End Class