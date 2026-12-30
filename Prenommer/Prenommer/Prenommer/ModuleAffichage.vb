Imports System.IO

Public Module ModuleAffichage

    Public Sub RemplirChamps(champs As ChampsFiche,
                             TextBoxes() As TextBox,
                             RichBox As RichTextBox)

        Dim valeurs = {
            champs.C2, champs.C1, champs.C4, champs.C15, champs.C5, champs.C7,
            champs.C9, champs.C13, champs.C18, champs.C23, champs.C24, champs.C25,
            champs.C26, champs.C28, champs.C29, champs.C33, champs.C31
        }

        For I = 0 To TextBoxes.Length - 1
            TextBoxes(I).Text = valeurs(I)
        Next

        RichBox.Text = champs.RTB
    End Sub

    Public Sub ChargerImage(code As String, picture As PictureBox)

        If String.IsNullOrEmpty(code) Then
            picture.Image = Image_16x_1
            Exit Sub
        End If

        Dim dossier As String = code.Substring(0, 1)
        Dim chemin As String = Path.Combine(AppContext.BaseDirectory, "Images", dossier, code)

        If File.Exists(chemin) Then
            Using fs As New FileStream(chemin, FileMode.Open)
                picture.Image = Image.FromStream(fs)
            End Using
        Else
            picture.Image = Image_16x_1
        End If

    End Sub

End Module