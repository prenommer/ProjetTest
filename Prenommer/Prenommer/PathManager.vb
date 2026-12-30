Imports System.IO

Public Module PathManager

    ' Dossier racine de l'application
    Private ReadOnly BasePath As String = AppContext.BaseDirectory

    ' ============================
    ' Chemin absolu → chemin relatif
    ' ============================
    Public Function ToRelativePath(absolutePath As String) As String
        If String.IsNullOrWhiteSpace(absolutePath) Then Return String.Empty

        Dim baseUri As New Uri(BasePath & Path.DirectorySeparatorChar)
        Dim targetUri As New Uri(absolutePath)

        Dim relativeUri As Uri = baseUri.MakeRelativeUri(targetUri)
        Dim relativePath As String = Uri.UnescapeDataString(relativeUri.ToString())

        Return relativePath.Replace("/"c, Path.DirectorySeparatorChar)
    End Function

    ' ============================
    ' Chemin relatif → chemin absolu
    ' ============================
    Public Function ToAbsolutePath(relativePath As String) As String
        If String.IsNullOrWhiteSpace(relativePath) Then Return String.Empty

        Return Path.GetFullPath(Path.Combine(BasePath, relativePath))
    End Function

    Public Function IsAbsolutePath(Path As String) As Boolean
        If String.IsNullOrWhiteSpace(Path) Then Return False
        Return IO.Path.IsPathRooted(Path)
    End Function

    Public Function IsRelativePath(Path As String) As Boolean
        If String.IsNullOrWhiteSpace(Path) Then Return False
        Return Not IO.Path.IsPathRooted(Path)
    End Function

    'Créer une fonction pour obtenir le chemin complet d'un fichier dans le dossier "Librairies"
    Public Function GetCheminLibrairie(nomFichier As String) As String
        ' Path.Combine pour créer un chemin valide
        Dim dossier As String = Path.Combine(AppContext.BaseDirectory, "Librairies")

        Return Path.Combine(dossier, nomFichier)
    End Function

End Module