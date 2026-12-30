Imports System.IO

Public Class PandocConverter

    Private ReadOnly pandocPath As String = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Pandoc",
        "pandoc.exe"
    )

    Private Sub ExecutePandoc(arguments As String)

        ' 1. Vérification de la présence de l'outil
        If Not File.Exists(pandocPath) Then
            Throw New FileNotFoundException($"Pandoc introuvable à l'emplacement : {pandocPath}")
        End If

        ' 2. Configuration et exécution du processus
        Dim startInfo As New ProcessStartInfo() With {
        .FileName = pandocPath,
        .Arguments = arguments,
        .UseShellExecute = False,
        .RedirectStandardOutput = True,
        .RedirectStandardError = True,
        .CreateNoWindow = True
    }

        Using process As Process = Process.Start(startInfo)
            Dim [error] As String = process.StandardError.ReadToEnd()
            process.WaitForExit()

            ' 3. Traitement des erreurs renvoyées par Pandoc
            If process.ExitCode <> 0 Then
                Throw New InvalidOperationException($"Pandoc a échoué (Code {process.ExitCode}) : {[error]}")
            End If
        End Using

    End Sub

    Public Sub ConvertMarkdownToWord(inputMarkdown As String, outputDocx As String, Optional referenceDocxPath As String = Nothing)

        Dim arguments As String = $"""{inputMarkdown}"" -f markdown -t docx -o ""{outputDocx}"""

        ' Si un modèle de référence est fourni, on l'ajoute aux arguments de Pandoc
        If Not String.IsNullOrWhiteSpace(referenceDocxPath) Then
            arguments &= $""" --reference-doc=""{referenceDocxPath}"""
        End If

        ExecutePandoc(arguments)

    End Sub

    ' Conversion Word vers Markdown
    Public Sub ConvertWordToMarkdown(inputDocx As String, outputMarkdown As String)

        Dim arguments As String = $"""{inputDocx}"" -f docx -t markdown -o ""{outputMarkdown}"""
        ExecutePandoc(arguments)

    End Sub

End Class