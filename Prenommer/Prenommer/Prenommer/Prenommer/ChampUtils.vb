Public Class ChampUtils

    ''' <summary>
    ''' Calcule la longueur utile maximale d’un champ dans une liste de lignes.
    ''' </summary>
    ''' <param name="lignes">Les lignes du fichier à analyser.</param>
    ''' <param name="champ">Le champ à analyser.</param>
    ''' <returns>La longueur utile maximale trouvée.</returns>
    Public Shared Function CalculerLongueurUtileMax(lignes As IEnumerable(Of String), champ As ChampDef) As Integer
        Dim longueurMax As Integer = 0

        For Each ligne In lignes
            If ligne.Length >= champ.Fin Then
                Dim extrait As String = ligne.Substring(champ.Debut, champ.Fin - champ.Debut + 1)
                Dim nettoye As String = extrait.TrimEnd()
                Dim longueurActuelle As Integer = nettoye.Length
                If longueurActuelle > longueurMax Then
                    longueurMax = longueurActuelle
                End If
            End If
        Next

        Return longueurMax
    End Function

End Class