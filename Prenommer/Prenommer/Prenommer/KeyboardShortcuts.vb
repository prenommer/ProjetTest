Friend Module KeyboardShortcuts

    ' Structure pour stocker une combinaison de touches
    Public Structure KeyAction
        Public Key As Keys
        Public Ctrl As Boolean
        Public Shift As Boolean
        Public Alt As Boolean
        Public Action As Action
    End Structure

    ' Liste des raccourcis
    Private ReadOnly Actions As New List(Of KeyAction)

    ' Ajouter un raccourci
    Public Sub AddKeyAction(key As Keys, action As Action,
                            Optional ctrl As Boolean = False,
                            Optional shift As Boolean = False,
                            Optional alt As Boolean = False)
        Actions.Add(New KeyAction With {
            .Key = key,
            .Ctrl = ctrl,
            .Shift = shift,
            .Alt = alt,
            .Action = action
        })
    End Sub

    ' Exécuter un raccourci si trouvé
    Public Function ExecuteKeyAction(e As KeyEventArgs) As Boolean
        Dim match = Actions.FirstOrDefault(Function(c) _
            c.Key = e.KeyCode AndAlso
            c.Ctrl = e.Control AndAlso
            c.Shift = e.Shift AndAlso
            c.Alt = e.Alt)

        If match.Action IsNot Nothing Then
            match.Action.Invoke()
            Return True
        End If
        Return False
    End Function

End Module