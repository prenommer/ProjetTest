Friend Module GlobalLogs

    ' Variables accessibles partout dans l'application
    Public ReadOnly LogFolder As String = IO.Path.Combine(AppContext.BaseDirectory, "Logs")
    Public ReadOnly LogFilePath As String = IO.Path.Combine(LogFolder, "logfile.txt")

    ''' <summary>
    ''' Enregistre une ligne de log de n'importe où dans l'application
    ''' </summary>
    Public Sub EcrireLog(message As String)
        Try
            ' Vérification automatique du dossier
            If Not IO.Directory.Exists(LogFolder) Then
                IO.Directory.CreateDirectory(LogFolder)
            End If

            Dim ligneLog As String = $"{Date.Now:yyyy-MM-dd HH:mm:ss} - {message}"

            Using writer As New IO.StreamWriter(LogFilePath, True, Text.Encoding.UTF8)
                writer.WriteLine(ligneLog)
            End Using
        Catch ex As Exception
            Debug.WriteLine("Erreur log : " & ex.Message)
        End Try
    End Sub

End Module