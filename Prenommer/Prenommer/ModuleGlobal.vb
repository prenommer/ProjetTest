Imports System.Windows.Shapes

Friend Module ModuleGlobal
    Public champs As List(Of ChampDef)
    Public cheminFichier As String

    Public Sub InitialiserChamps()
        champs = New List(Of ChampDef) From {
            New ChampDef With {.Nom = "NomComplet", .Debut = 0, .LongueurMax = 50},
            New ChampDef With {.Nom = "Missions", .Debut = 50, .LongueurMax = 100}
        }
    End Sub
End Module
