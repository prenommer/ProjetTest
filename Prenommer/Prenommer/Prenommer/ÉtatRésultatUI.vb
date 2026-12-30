Public Enum ÉtatRésultatUI
    Succès
    Erreur
    Incomplet
End Enum

Public Class RésultatFragment
    Public Property État As ÉtatRésultatUI
    Public Property Message As String

    Public Sub New(état As ÉtatRésultatUI, Optional message As String = "")

        Me.État = état
        Me.Message = message

    End Sub
End Class