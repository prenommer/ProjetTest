Imports System.IO

Public Class TreatmentLogic

    ''' <summary>
    ''' Lit un fichier texte et retourne l'ensemble de ses lignes sous forme de liste.
    ''' </summary>
    Public Function LireLibrairie(cheminFichier As String) As List(Of String)
        ' File.ReadAllLines gère le flux, l'ouverture/fermeture et la lecture.
        ' Si une erreur survient, elle remonte naturellement vers ChargerLibrairie.
        Return New List(Of String)(File.ReadAllLines(cheminFichier))
    End Function

End Class