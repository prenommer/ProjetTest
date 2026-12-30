Imports System.Threading
Imports System.Windows.Forms

Friend Module MainModule

    Public Sub LancerMainModule()  'Main()
        ' Gestion des exceptions non gérées
        AddHandler Application.ThreadException, AddressOf GlobalUIExceptionHandler
        AddHandler AppDomain.CurrentDomain.UnhandledException, AddressOf GlobalDomainExceptionHandler

        ' Initialisation de l'application
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        ' Lancer le formulaire principal
        Application.Run(New Main()) ' ← remplace Form1 par le nom réel de ton formulaire
    End Sub

    ' Gestionnaire pour les exceptions dans l'interface utilisateur
    Public Sub GlobalUIExceptionHandler(sender As Object, e As ThreadExceptionEventArgs)

        LogException("UI Exception", e.Exception)
    End Sub

    ' Gestionnaire pour les exceptions globales (hors UI)
    Public Sub GlobalDomainExceptionHandler(sender As Object, e As UnhandledExceptionEventArgs)
        Dim ex As Exception = TryCast(e.ExceptionObject, Exception)
        If ex IsNot Nothing Then
            LogException("Domain Exception", ex)
        Else
            CustomLogger.Log("Domain Exception: Objet inconnu")
        End If
    End Sub

    ' Méthode centralisée de log
    Private Sub LogException(source As String, ex As Exception)
        Dim message As String = $"{source}:{vbCrLf}{ex.Message}{vbCrLf}{ex.StackTrace}"
        CustomLogger.Log(message)
        MessageBox.Show("Une erreur est survenue : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

End Module