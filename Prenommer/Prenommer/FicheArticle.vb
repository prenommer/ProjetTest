Imports System.Runtime.InteropServices

'Public Class FicheArticle '<-- CHANGEMENT ICI

' 1. La Structure Binaire (Article_Binary)
' Elle gère le mapping direct des octets grâce au Marshalling.
<StructLayout(LayoutKind.Sequential, Pack:=1)>
Public Structure Article_Binary

    ' Tous les champs sont des tableaux de Byte pour gérer l'encodage UTF-8
    ' Ceci était déjà correct : ByValArray sur Byte()
    <MarshalAs(UnmanagedType.ByValArray, SizeConst:=18)> Public Title As Byte()
    <MarshalAs(UnmanagedType.ByValArray, SizeConst:=90)> Public Name As Byte()

    ' CORRECTION REQUISE : Tous les champs Byte() DOIVENT utiliser ByValArray
    <MarshalAs(UnmanagedType.ByValArray, SizeConst:=120)> Public Charge As Byte()
    <MarshalAs(UnmanagedType.ByValArray, SizeConst:=120)> Public Institute As Byte()
    <MarshalAs(UnmanagedType.ByValArray, SizeConst:=120)> Public Celebration As Byte()
    <MarshalAs(UnmanagedType.ByValArray, SizeConst:=120)> Public Birth As Byte()
    <MarshalAs(UnmanagedType.ByValArray, SizeConst:=120)> Public Death As Byte()
    <MarshalAs(UnmanagedType.ByValArray, SizeConst:=120)> Public Otherparties As Byte()
    <MarshalAs(UnmanagedType.ByValArray, SizeConst:=120)> Public Othernames As Byte()
    <MarshalAs(UnmanagedType.ByValArray, SizeConst:=120)> Public Venerable As Byte()
    <MarshalAs(UnmanagedType.ByValArray, SizeConst:=120)> Public Beatified As Byte()
    <MarshalAs(UnmanagedType.ByValArray, SizeConst:=120)> Public Canonized As Byte()
    <MarshalAs(UnmanagedType.ByValArray, SizeConst:=120)> Public Heading As Byte()
    <MarshalAs(UnmanagedType.ByValArray, SizeConst:=120)> Public Patron As Byte()
    <MarshalAs(UnmanagedType.ByValArray, SizeConst:=120)> Public Link As Byte()
    <MarshalAs(UnmanagedType.ByValArray, SizeConst:=120)> Public Image As Byte()
    <MarshalAs(UnmanagedType.ByValArray, SizeConst:=1200)> Public Biography As Byte()
    <MarshalAs(UnmanagedType.ByValArray, SizeConst:=200)> Public Origin As Byte()

End Structure

' 2. La Classe Enveloppe (Article)
' Elle est utilisée dans le reste de votre application et gère la conversion UTF-8.
Public Class FicheArticle

    ' Propriétés pour l'utilisation dans l'application

    Public Property Title As String
    Public Property Name As String
    Public Property Charge As String
    Public Property Institute As String
    Public Property Celebration As String
    Public Property Birth As String
    Public Property Death As String
    Public Property Otherparties As String
    Public Property Othernames As String
    Public Property Venerable As String
    Public Property Beatified As String
    Public Property Canonized As String
    Public Property Heading As String
    Public Property Patron As String
    Public Property Link As String
    Public Property Image As String
    Public Property Biography As String
    Public Property Origin As String

    Public Shared Function FromByteArray(bytes() As Byte) As FicheArticle
        ' Conversion avec la version générique
        Dim binaryArticle As Article_Binary = ByteArrayToStructure(Of Article_Binary)(bytes)

        ' Convertir les Byte() en String avant .Trim()
        Return New FicheArticle With {
        .Title = ConvertirBytesEnString(binaryArticle.Title).Trim(),
        .Name = ConvertirBytesEnString(binaryArticle.Name).Trim(),
        .Charge = ConvertirBytesEnString(binaryArticle.Charge).Trim(),
        .Institute = ConvertirBytesEnString(binaryArticle.Institute).Trim(),
        .Celebration = ConvertirBytesEnString(binaryArticle.Celebration).Trim(),
        .Birth = ConvertirBytesEnString(binaryArticle.Birth).Trim(),
        .Death = ConvertirBytesEnString(binaryArticle.Death).Trim(),
        .Otherparties = ConvertirBytesEnString(binaryArticle.Otherparties).Trim(),
        .Othernames = ConvertirBytesEnString(binaryArticle.Othernames).Trim(),
        .Venerable = ConvertirBytesEnString(binaryArticle.Venerable).Trim(),
        .Beatified = ConvertirBytesEnString(binaryArticle.Beatified).Trim(),
        .Canonized = ConvertirBytesEnString(binaryArticle.Canonized).Trim(),
        .Heading = ConvertirBytesEnString(binaryArticle.Heading).Trim(),
        .Patron = ConvertirBytesEnString(binaryArticle.Patron).Trim(),
        .Link = ConvertirBytesEnString(binaryArticle.Link).Trim(),
        .Image = ConvertirBytesEnString(binaryArticle.Image).Trim(),
        .Biography = ConvertirBytesEnString(binaryArticle.Biography).Trim(),
        .Origin = ConvertirBytesEnString(binaryArticle.Origin).Trim()
    }
    End Function

    ' Méthode pour convertir la classe Article en tableau d'octets
    ' Helper pour convertir Byte() en String
    Private Shared Function ConvertirBytesEnString(bytes As Byte()) As String
        If bytes Is Nothing OrElse bytes.Length = 0 Then
            Return String.Empty
        End If
        ' Décodage UTF-8, en supprimant les null bytes
        Return Text.Encoding.UTF8.GetString(bytes).TrimEnd(CChar(vbNullChar))
    End Function

    Public Function ToByteArray() As Byte()

        Dim binaryArticle As New Article_Binary()

        ' Définitions des tailles (Utilisez vos valeurs exactes !)
        Const TitleSize As Integer = 18
        Const NameSize As Integer = 90
        Const DefaultSize As Integer = 120
        Const BiographySize As Integer = 1200
        Const OriginSize As Integer = 200

        ' Conversion de toutes les propriétés en Byte() de taille fixe via la méthode Private
        binaryArticle.Title = ConvertAndPad(Title, TitleSize)
        binaryArticle.Name = ConvertAndPad(Name, NameSize)
        binaryArticle.Charge = ConvertAndPad(Charge, DefaultSize)
        binaryArticle.Institute = ConvertAndPad(Institute, DefaultSize)
        binaryArticle.Celebration = ConvertAndPad(Celebration, DefaultSize)
        binaryArticle.Birth = ConvertAndPad(Birth, DefaultSize)
        binaryArticle.Death = ConvertAndPad(Death, DefaultSize) ' <-- Assurez-vous d'avoir Death dans Article_Binary
        binaryArticle.Otherparties = ConvertAndPad(Otherparties, DefaultSize)
        binaryArticle.Othernames = ConvertAndPad(Othernames, DefaultSize)
        binaryArticle.Venerable = ConvertAndPad(Venerable, DefaultSize)
        binaryArticle.Beatified = ConvertAndPad(Beatified, DefaultSize)
        binaryArticle.Canonized = ConvertAndPad(Canonized, DefaultSize)
        binaryArticle.Heading = ConvertAndPad(Heading, DefaultSize)
        binaryArticle.Patron = ConvertAndPad(Patron, DefaultSize)
        binaryArticle.Link = ConvertAndPad(Link, DefaultSize)
        binaryArticle.Image = ConvertAndPad(Image, DefaultSize)
        binaryArticle.Biography = ConvertAndPad(Biography, BiographySize)
        binaryArticle.Origin = ConvertAndPad(Origin, OriginSize)

        ' Conversion finale de la structure binaire en tableau d'octets
        Return StructureToByteArray(binaryArticle)

    End Function

    ' Méthode privée pour gérer la conversion, le remplissage et la troncature
    Private Function ConvertAndPad(value As String, size As Integer) As Byte()

        Dim utf8 As Text.Encoding = Text.Encoding.UTF8
        Dim valueBytes As Byte() = utf8.GetBytes(value)

        ' Déclaration et initialisation correcte du tableau en VB.NET
        Dim paddedArray(size - 1) As Byte

        ' Déterminer la longueur réelle à copier (gestion de la troncature)
        Dim lengthToCopy As Integer = Math.Min(valueBytes.Length, size)

        ' Copier les octets UTF-8 vers le tableau de taille fixe (laisse le reste à zéro pour le padding)
        Array.Copy(valueBytes, 0, paddedArray, 0, lengthToCopy)

        Return paddedArray
    End Function

    ' ... (Fin de Public Class Article)

End Class ' <-- UNIQUEMENT UN SEUL End Class pour fermer Public Class FicheArticle