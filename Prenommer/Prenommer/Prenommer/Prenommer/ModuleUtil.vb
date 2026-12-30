Imports SB = System.Text

Friend Module ModuleUtil

    ''' <summary>
    ''' Affiche un résumé dans une MessageBox si le texte n'est pas vide.
    ''' Accepte String ou StringBuilder.
    ''' </summary>
    ''' <param name="resumeTexte">Texte ou StringBuilder à afficher</param>
    Public Sub AfficherResume(resumeTexte As Object)
        Try
            Cursor.Current = Cursors.WaitCursor
            System.Windows.Forms.Application.DoEvents()

            Dim texte As String = String.Empty

            If resumeTexte IsNot Nothing Then
                ' Debug : voir ce qu'on reçoit
                Debug.WriteLine("Type reçu : " & resumeTexte.GetType().FullName)

                texte = If(TypeOf resumeTexte Is SB.StringBuilder, CType(resumeTexte, SB.StringBuilder).ToString(), resumeTexte.ToString())

                Debug.WriteLine("Contenu reçu : """ & texte & """")
            Else
                Debug.WriteLine("resumeTexte est Nothing")
            End If

            If Not String.IsNullOrWhiteSpace(texte) Then
                System.Windows.Forms.Application.DoEvents()
                MessageBox.Show(texte, "Résumé du fichier",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                Debug.WriteLine("Aucun texte à afficher.")
            End If

        Finally
            Cursor.Current = Cursors.Default
        End Try
    End Sub

End Module