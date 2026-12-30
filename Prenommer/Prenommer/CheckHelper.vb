Imports System.Text
Imports Microsoft.VisualBasic.FileIO

Public Module CheckHelper

    Public Function AnalyserFichierLibrairie(cheminFichier As String) As String
        ' 1. Sécurité : Vérification de l'entrée
        If String.IsNullOrWhiteSpace(cheminFichier) OrElse Not IO.File.Exists(cheminFichier) Then
            Return "Erreur : Chemin de fichier invalide ou inexistant."
        End If

        Dim sb As New StringBuilder()
        Dim totalLignesVidesAFin As Integer = 0
        ' On stocke temporairement les lignes vides potentielles pour ne pas polluer le SB
        ' si elles sont au milieu du fichier.

        Try
            Using parser As New TextFieldParser(cheminFichier, Encoding.UTF8)
                parser.TextFieldType = FieldType.FixedWidth
                ' Largeurs de colonnes définies par l'utilisateur
                parser.SetFieldWidths(18, 90, 120, 120, 120, 120, 120, 120, 120, 120, 120, 120, 120, 120, 120, 1200, 200)

                ' Optionnel : permet de sauter les erreurs de formatage sans arrêter la lecture
                parser.TrimWhiteSpace = True

                While Not parser.EndOfData
                    Try
                        Dim fields As String() = parser.ReadFields()

                        If fields Is Nothing OrElse fields.All(Function(f) String.IsNullOrWhiteSpace(f)) Then
                            totalLignesVidesAFin += 1
                            ' On n'ajoute pas tout de suite au StringBuilder pour détecter la "fin" réelle
                        Else
                            ' Si on trouve une ligne pleine, on valide les lignes vides précédentes comme étant "au milieu"
                            If totalLignesVidesAFin > 0 Then
                                For i As Integer = 1 To totalLignesVidesAFin
                                    sb.AppendLine("[Ligne vide]")
                                Next
                                totalLignesVidesAFin = 0
                            End If
                            sb.AppendLine(String.Join(" | ", fields))
                        End If

                    Catch ex As MalformedLineException
                        sb.AppendLine($"⚠️ Erreur formatage ligne {parser.ErrorLineNumber}: {ex.Message}")

                        ' CORRECTIF : On utilise ReadLine pour forcer le passage à la ligne suivante
                        ' puisque ReadFields a échoué.
                        parser.ReadLine()
                    End Try
                End While
            End Using

            ' Alerte finale sur les lignes vides en fin de fichier
            If totalLignesVidesAFin > 1 Then
                sb.AppendLine($"⚠️ Attention : {totalLignesVidesAFin} lignes vides détectées en fin de fichier.")
            End If

        Catch ex As Exception
            Return $"Erreur critique lors de l'accès au fichier : {ex.Message}"
        End Try

        Return sb.ToString()
    End Function

End Module