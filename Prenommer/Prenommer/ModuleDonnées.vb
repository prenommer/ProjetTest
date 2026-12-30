Public Module ModuleDonnées

    Public Structure ChampsFiche
        Public C2 As String
        Public C1 As String
        Public C4 As String
        Public C15 As String
        Public C5 As String
        Public C7 As String
        Public C9 As String
        Public C13 As String
        Public C18 As String
        Public C23 As String
        Public C24 As String
        Public C25 As String
        Public C26 As String
        Public C28 As String
        Public C29 As String
        Public C33 As String
        Public C31 As String
        Public RTB As String
    End Structure

    Public Function ExtraireChamps(ligne As String) As ChampsFiche
        Return New ChampsFiche With {
            .C2 = Trim(Mid(ligne, 1, 18)),
            .C1 = Trim(Mid(ligne, 19, 90)),
            .C4 = Trim(Mid(ligne, 109, 120)),
            .C15 = Trim(Mid(ligne, 229, 120)),
            .C5 = Trim(Mid(ligne, 349, 120)),
            .C7 = Trim(Mid(ligne, 469, 120)),
            .C9 = Trim(Mid(ligne, 589, 120)),
            .C13 = Trim(Mid(ligne, 709, 120)),
            .C18 = Trim(Mid(ligne, 829, 120)),
            .C23 = Trim(Mid(ligne, 949, 120)),
            .C24 = Trim(Mid(ligne, 1069, 120)),
            .C25 = Trim(Mid(ligne, 1189, 120)),
            .C26 = Trim(Mid(ligne, 1309, 120)),
            .C28 = Trim(Mid(ligne, 1429, 120)),
            .C29 = Trim(Mid(ligne, 1549, 120)),
            .C33 = Trim(Mid(ligne, 1669, 120)),
            .C31 = Trim(Mid(ligne, 1789, 1200)),
            .RTB = Trim(Mid(ligne, 2989, 200))
        }
    End Function

End Module