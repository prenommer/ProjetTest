Imports System.Runtime.InteropServices

Public Module Module5 ' <-- CHANGEMENT : Remplacer Friend par Public

    ' La structure doit également être Public pour être accessible de l'extérieur du module

    Public Structure MaFiche
        ' Le compilateur est moins susceptible de se plaindre des Longs que des Byte()
        ' L'initialisation se fait via Marshal.
        <MarshalAs(UnmanagedType.ByValArray, SizeConst:=90)>
        Public NomBytes As Byte() ' Renommer pour éviter tout conflit avec "Name"

        Public Index As Integer
    End Structure

    Public Function ConvertirNomDepuisOctets(bytes As Byte()) As String

        If bytes Is Nothing Then
            Return String.Empty
        End If

        ' 1. Conversion et retrait explicite des NUL (corrige l'erreur de surcharge et prépare pour Trim)
        Dim nomSansNul As String = Text.Encoding.UTF8.GetString(bytes).Replace(vbNullChar, "")

        ' 2. Retourner la chaîne nettoyée
        Return nomSansNul.Trim()

    End Function

End Module