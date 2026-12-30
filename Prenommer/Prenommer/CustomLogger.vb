Imports System.IO

Public Class CustomLogger

    Private Shared ReadOnly logDirectory As String = Path.Combine(AppContext.BaseDirectory, "Logs")
    Private Shared ReadOnly logFilePath As String = Path.Combine(logDirectory, "logfile.txt")

    Public Shared Sub Log(message As String)
        Try
            If Not Directory.Exists(logDirectory) Then
                Directory.CreateDirectory(logDirectory)
            End If

            Using writer As New StreamWriter(logFilePath, True)
                writer.WriteLine($"{Date.Now}: {message}")
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur lors de l’écriture du log : " & ex.Message, "Logger", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Public Shared Sub ArchiverAnciensLogs()
        Try
            If Not File.Exists(logFilePath) Then Exit Sub

            Dim archiveName As String = $"log_{Date.Now:yyyyMMdd_HHmmss}.txt"
            Dim archivePath As String = Path.Combine(logDirectory, archiveName)

            File.Move(logFilePath, archivePath)
        Catch ex As Exception
            Log("Erreur lors de l’archivage des logs : " & ex.Message)
        End Try
    End Sub

End Class