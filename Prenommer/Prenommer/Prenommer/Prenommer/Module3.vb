Imports System.IO
Imports System.Text

Friend Module Module3

    Public Property TexteLargeurDesChamps As String = TextBox1.Text
    '' <summary>
    '' Détecte automatiquement la largeur des champs à partir des premières lignes d'un fichier texte.
    '' </summary>
    '' <param name="filePath">Chemin complet du fichier</param>
    '' <param name="delimiter">Séparateur de champs (Nothing si largeur fixe)</param>
    '' <param name="maxLines">Nombre de lignes à analyser</param>
    '' <returns>Liste des largeurs de colonnes détectées</returns>

    Public Function DetectFieldWidths(filePath As String, Optional delimiter As String = Nothing, Optional maxLines As Integer = 10) As List(Of Integer)
        Dim widths As New List(Of Integer)

        'Try
        '' Vérification d'existence du fichier
        'If Not File.Exists(filePath) Then
        'Throw New FileNotFoundException("Fichier introuvable : " & filePath)
        'End If


        Try
            ' ❌ Plus besoin du If Not File.Exists(...) Then Throw ...
            ' Laissez .NET lire le fichier directement :
            Dim lines() As String = File.ReadAllLines(filePath)



            Using sr As New StreamReader(filePath, Encoding.UTF8)
                Dim lineCount As Integer = 0

                While Not sr.EndOfStream AndAlso lineCount < maxLines
                    Dim line As String = sr.ReadLine()
                    If String.IsNullOrWhiteSpace(line) Then
                        Continue While ' Ignore les lignes vides
                    End If

                    If delimiter IsNot Nothing Then
                        ' Mode séparateur
                        Dim fields = line.Split(New String() {delimiter}, StringSplitOptions.None)
                        For i As Integer = 0 To fields.Length - 1
                            Dim length As Integer = fields(i).Length
                            If widths.Count <= i Then
                                widths.Add(length)
                            ElseIf length > widths(i) Then
                                widths(i) = length
                            End If
                        Next
                    Else
                        ' Mode largeur fixe : on prend la longueur totale
                        If widths.Count = 0 OrElse line.Length > widths(0) Then
                            widths.Clear()
                            widths.Add(line.Length)
                        End If
                    End If

                    lineCount += 1
                End While
            End Using

        Catch ex As FileNotFoundException
            Console.WriteLine("Erreur : " & ex.Message)
        Catch ex As IOException
            Console.WriteLine("Erreur d'accès au fichier : " & ex.Message)
        Catch ex As Exception
            Console.WriteLine("Erreur inattendue : " & ex.Message)
        End Try

        Return widths
    End Function

    Public Sub Main()
        ' Exemple d'utilisation
        Dim chemin As String = TexteLargeurDesChamps    ' "C:\temp\exemple.csv"

        ' Exemple pour fichier CSV avec séparateur ";"
        Dim widthsCSV = DetectFieldWidths(chemin, ";")
        Console.WriteLine("Largeurs détectées (CSV) : " & String.Join(", ", widthsCSV))

        ' Exemple pour fichier à largeur fixe
        Dim widthsFixed = DetectFieldWidths(chemin, Nothing)
        Console.WriteLine("Largeur totale détectée (fixe) : " & String.Join(", ", widthsFixed))

        Console.WriteLine("Analyse terminée.")
    End Sub

End Module