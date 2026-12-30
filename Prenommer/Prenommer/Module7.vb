Imports System.Text.RegularExpressions

Friend Module Module7

    ' Ancienne version : prend un tableau de mots
    Public Sub AnalyserLigne(mots As String())
        If mots Is Nothing OrElse mots.Length = 0 Then
            Console.WriteLine("Tableau vide ou nul.")
            Exit Sub
        End If

        For Each mot As String In mots
            Console.WriteLine(mot)
        Next
    End Sub

    ' Nouvelle version : prend une seule chaîne
    Public Sub AnalyserLigne(ligne As String)
        If String.IsNullOrWhiteSpace(ligne) Then
            Console.WriteLine("Ligne vide ou nulle.")
            Exit Sub
        End If

        ' Nettoyer la ponctuation et découper sur espaces ou tabulations
        ' \p{P} = ponctuation Unicode, \s+ = espaces/tabulations multiples
        Dim texteNettoye As String = Regex.Replace(ligne, "[\p{P}]", " ")
        Dim mots As String() = Regex.Split(texteNettoye, "\s+",
                                           RegexOptions.IgnoreCase)

        ' Supprimer les entrées vides
        mots = mots.Where(Function(m) Not String.IsNullOrWhiteSpace(m)).ToArray()

        ' Réutiliser la version tableau
        AnalyserLigne(mots)
    End Sub

    ' Exemple d'utilisation
    Public Sub Main()
        Dim phrase As String = "Bonjour, le monde!  Ceci   est un test..."
        AnalyserLigne(phrase)
    End Sub

End Module