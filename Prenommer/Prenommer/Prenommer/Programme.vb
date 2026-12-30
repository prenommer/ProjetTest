Imports System.IO
Imports System.Runtime.InteropServices

Friend Module Programme
    Public Sub Main()
        ' Génération d'un fichier binaire de test
        GenererFichierTest("donnees.bin")

        ' Taille exacte d'un enregistrement
        Dim tailleEnregistrement As Integer = Marshal.SizeOf(GetType(Enregistrement))

        ' Déclaration de buf dans Main
        Dim buf(tailleEnregistrement - 1) As Byte

        ' Lecture d'un enregistrement depuis le fichier
        Using fs As New FileStream("donnees.bin", FileMode.Open, FileAccess.Read)
            fs.Read(buf, 0, buf.Length)
        End Using

        ' Appel de la procédure avec buf en paramètre
        AfficherEnregistrement(buf)
    End Sub

    ' Procédure qui reçoit buf en paramètre
    Public Sub AfficherEnregistrement(data() As Byte)
        Dim rec As Enregistrement = BytesToStructure(Of Enregistrement)(data)
        Console.WriteLine($"Nom: {rec.Nom.Trim()}, Âge: {rec.Age.Trim()}, Code: {rec.Code.Trim()}")
    End Sub

    ' Génère un fichier binaire avec un enregistrement fictif
    Private Sub GenererFichierTest(chemin As String)
        Dim enregistrements As Enregistrement() = {
            New Enregistrement With {.Nom = "Dupont Jean", .Age = "025", .Code = "A123"}
        }

        Using fs As New FileStream(chemin, FileMode.Create, FileAccess.Write)
            For Each rec In enregistrements
                Dim taille As Integer = Marshal.SizeOf(rec)
                Dim buf(taille - 1) As Byte
                Dim ptr As IntPtr = Marshal.AllocHGlobal(taille)
                Marshal.StructureToPtr(rec, ptr, True)
                Marshal.Copy(ptr, buf, 0, taille)
                Marshal.FreeHGlobal(ptr)
                fs.Write(buf, 0, buf.Length)
            Next
        End Using
    End Sub

End Module