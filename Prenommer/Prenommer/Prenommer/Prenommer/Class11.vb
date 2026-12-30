Public Class Analyseur

    ''' <summary>
    ''' Analyse une seule ligne avec un séparateur fixe.
    ''' </summary>
    Public Shared Function AnalyserLigne(ligne As String, separateur As Char) As String()
        Return If(String.IsNullOrWhiteSpace(ligne), Array.Empty(Of String)(), ligne.Split({separateur}, StringSplitOptions.RemoveEmptyEntries))
    End Function

    ''' <summary>
    ''' Analyse un tableau de lignes avec un séparateur fixe.
    ''' </summary>
    Public Shared Function AnalyserLigne(lignes As String(), separateur As Char) As String()
        If lignes Is Nothing OrElse lignes.Length = 0 Then
            Return Array.Empty(Of String)()
        End If

        Dim resultat As New List(Of String)()
        For Each ligne In lignes
            resultat.AddRange(AnalyserLigne(ligne, separateur))
        Next

        Return resultat.ToArray()
    End Function

End Class