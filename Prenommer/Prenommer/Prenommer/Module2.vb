' Module2.vb
Public Module FileListManager

    ' La liste globale partagée dans toute l'application
    Public CreatedFiles As New List(Of String)

    ''' <summary>
    ''' Ajoute un fichier à la liste globale
    ''' </summary>
    Public Sub AddFile(filePath As String)
        If Not String.IsNullOrWhiteSpace(filePath) Then
            CreatedFiles.Add(filePath)
        End If
    End Sub

    ''' <summary>
    ''' Optionnel : Permet de réinitialiser la liste si besoin
    ''' </summary>
    Public Sub ClearFiles()
        CreatedFiles.Clear()
    End Sub

End Module

Public Module ListViewItemExtensions

    <Runtime.CompilerServices.Extension>
    Public Function Clone(item As ListViewItem) As ListViewItem
        If item Is Nothing Then Return Nothing

        ' 1. Création de la copie principale
        Dim cloneItem As New ListViewItem(item.Text) With {
            .Tag = item.Tag,
            .Checked = item.Checked,
            .ImageIndex = item.ImageIndex,
            .ImageKey = item.ImageKey,
            .ForeColor = item.ForeColor,
            .BackColor = item.BackColor,
            .Font = item.Font,
            .UseItemStyleForSubItems = item.UseItemStyleForSubItems
        }

        ' 2. On commence la boucle à 1 pour sauter SubItems(0) (qui est le texte principal)
        For i As Integer = 1 To item.SubItems.Count - 1
            Dim subItem As ListViewItem.ListViewSubItem = item.SubItems(i)

            ' Copie complète du sous-élément avec son style
            Dim cloneSubItem As New ListViewItem.ListViewSubItem(cloneItem, subItem.Text) With {
                .Tag = subItem.Tag,
                .ForeColor = subItem.ForeColor,
                .BackColor = subItem.BackColor,
                .Font = subItem.Font
            }

            cloneItem.SubItems.Add(cloneSubItem)
        Next

        Return cloneItem
    End Function

End Module