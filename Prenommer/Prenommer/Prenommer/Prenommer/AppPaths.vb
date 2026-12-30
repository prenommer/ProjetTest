Imports System.IO

Public NotInheritable Class AppPaths

    ' Empêche l’instanciation
    Private Sub New()
    End Sub

    ' Dossier de base de l’application (bin\Debug ou bin\Release)
    Public Shared ReadOnly Property BasePath As String
        Get
            Return AppContext.BaseDirectory
        End Get
    End Property

    ' Dossier Librairies
    Public Shared ReadOnly Property LibrairiesPath As String
        Get
            Return Path.Combine(BasePath, "Librairies")
        End Get
    End Property

    ' Dossier Temp
    Public Shared ReadOnly Property TempPath As String
        Get
            Return Path.Combine(BasePath, "Temp")
        End Get
    End Property

    ' Dossier Images
    Public Shared ReadOnly Property ImagesPath As String
        Get
            Return Path.Combine(BasePath, "Images")
        End Get
    End Property

End Class