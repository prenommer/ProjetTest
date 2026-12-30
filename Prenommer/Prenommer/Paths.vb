Imports System.IO
Public Class Paths

    '-------------------------------------------
    ' 1. Chemin racine de l'application
    '-------------------------------------------
    Public Shared ReadOnly Property AppPath As String =
        AppContext.BaseDirectory


    '-------------------------------------------
    ' 2. Dossiers principaux
    '-------------------------------------------
    'Public Shared ReadOnly Property LogsPath As String =
    ' Path.Combine(AppPath, "Logs")

    ' Propriété pour le dossier des ressources graphiques (images, icônes, etc.)
    Public Shared ReadOnly Property ResourcesPath As String = Path.Combine(AppPath, "Resources")

    ' Propriété pour le dossier des fichiers de journalisation
    Public Shared ReadOnly Property LogsPath As String = Path.Combine(AppPath, "Logs")




    Public Shared ReadOnly Property DownloadsPath As String =
    Path.Combine(AppPath, "Downloads")

    Public Shared ReadOnly Property LibrariesPath As String =
        Path.Combine(AppPath, "Librairies")

    Public Shared ReadOnly Property XmlPath As String =
        Path.Combine(AppPath, "Xml")

    Public Shared ReadOnly Property HelpPath As String =
        Path.Combine(AppPath, "Aide")

    Public Shared ReadOnly Property ArchivesPath As String =
        Path.Combine(AppPath, "Archives")

    Public Shared ReadOnly Property ImagesPath As String =
        Path.Combine(AppPath, "Images")

    Public Shared ReadOnly Property TempPath As String =
        Path.Combine(AppPath, "Temp")


    '-------------------------------------------
    ' 3. Sous-dossiers de Resources
    '-------------------------------------------
    Public Shared ReadOnly Property RegistrePath As String =
        Path.Combine(ResourcesPath, "Registre")

    Public Shared ReadOnly Property JSONPath As String =
        Path.Combine(ResourcesPath, "JSON")


    '-------------------------------------------
    ' 4. Création de tous les dossiers nécessaires
    '-------------------------------------------
    Public Shared Sub EnsureFolders()

        ' Dossiers principaux
        Directory.CreateDirectory(ResourcesPath)
        Directory.CreateDirectory(DownloadsPath)
        Directory.CreateDirectory(LibrariesPath)
        Directory.CreateDirectory(XmlPath)
        Directory.CreateDirectory(HelpPath)
        Directory.CreateDirectory(ArchivesPath)
        Directory.CreateDirectory(ImagesPath)
        Directory.CreateDirectory(TempPath)

        ' Sous-dossiers
        Directory.CreateDirectory(RegistrePath)
        Directory.CreateDirectory(JSONPath)

    End Sub

End Class