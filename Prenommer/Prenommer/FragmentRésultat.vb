Public Class FragmentRésultat

    Public Property État As ÉtatRésultatUI
    Public Property Message As String

    Public Sub New(étatParam As ÉtatRésultatUI, messageParam As String)
        État = étatParam
        Message = messageParam
    End Sub

End Class