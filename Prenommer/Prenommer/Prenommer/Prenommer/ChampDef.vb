Public Class ChampDef
    Public Property Nom As String
    Public Property Debut As Integer
    Public Property LongueurMax As Integer
    Public Property Index As Integer
    Public Property Horodatage As String
    Public Property Analyse As String
    Public Property Longueur As Integer
    Public Property Position As Integer
    Public Property Titre As Integer
    Public Property Mission As String
    Public Property Fete As String
    Public Property Naissance As String
    Public Property Deces As String
    Public Property Autres As String
    Public Property Noms As String
    Public Property Vertus As String
    Public Property Beatification As String
    Public Property Canonisation As String
    Public Property Titres As String
    Public Property Principal As String
    Public Property Lien As String
    Public Property Portrait As String
    Public Property Biographie As String
    Public Property Source As String

    Public ReadOnly Property Fin As Integer
        Get
            Return Debut + LongueurMax - 1
        End Get
    End Property

    Public Property NomAffiché As String

End Class