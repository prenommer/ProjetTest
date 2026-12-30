Imports System.IO
Imports System.Text
Imports System.Windows

Public Class Create

    Public Declare Function PathFileExists Lib "shlwapi.dll" Alias "PathFileExistsA" (pszPath As String) As Long
    Public Property CursorsWaitCursor As Cursor
    Public Property Path As String
    Public Property StrShortPath As String
    Public Property Extension As String
    Public Property Library As String
    Public Property GetExtension As String
    Public Property FullPath As String
    Public Property Ligne As Integer
    Public Property NumberOfLine As Integer

    Private WithEvents CreateFileButton As New Button
    Public Property fs As String
    Public Property uptodate As Boolean = False

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try

            ' Construit le chemin complet à partir du chemin relatif
            Dim fullPath As String = IO.Path.Combine(AppContext.BaseDirectory, "librairie.ico")

            ' Vérifie si le fichier existe
            If File.Exists(fullPath) Then
                ' Charge l'icône associée
                Dim icn As Icon = Icon.ExtractAssociatedIcon(fullPath)
                Icon = icn
            Else
                MessageBox.Show("Fichier icône introuvable :  " & fullPath)
            End If

            UseWaitCursor = False
            StrShortPath = IO.Path.Combine(AppContext.BaseDirectory, "Librairies")

            ' Sécurité : si le dossier n'existe pas, on le crée automatiquement
            If Not Directory.Exists(StrShortPath) Then
                Directory.CreateDirectory(StrShortPath)
            End If

            Label1.Text = StrShortPath

            Button2.Enabled = False
            Button5.Enabled = False
            Button4.Enabled = False
            Button7.Enabled = False

            Initialise()
            Path = Label1.Text

            ListView1.View = Forms.View.Details
            ListView1.GridLines = True
            Dim columnHeader As ColumnHeader = ListView1.Columns.Add("Librairies", 200, CType(HorizontalAlignment.Left, Forms.HorizontalAlignment))
            Dim columnHeader1 As ColumnHeader = ListView1.Columns.Add("Taille", 125, CType(HorizontalAlignment.Left, Forms.HorizontalAlignment))
            Dim columnHeader2 As ColumnHeader = ListView1.Columns.Add("Date de création", 150, CType(HorizontalAlignment.Left, Forms.HorizontalAlignment))

            ExtractAssociatedIcon()
            ImageList1.Images.Add("librairie.ico", Icon.ExtractAssociatedIcon(IO.Path.Combine(AppContext.BaseDirectory, "librairie.ico")))
            ListView1.Refresh()

            Dim comptage As Integer = ListView1.Items.Count

            Select Case ListView1.Items.Count

                Case 0
                    TabPage1.Text = " Aucun fichier de données "

                Case 1
                    TabPage1.Text = comptage & " fichier de données "

                Case Else
                    TabPage1.Text = comptage & " fichiers de données "
            End Select

            ListView1.ShowItemToolTips = True
            For Each item As ListViewItem In ListView1.Items
                item.ToolTipText = item.Text
            Next

            Button5.Enabled = False

            ' Assurer que le ListView n'affiche pas le WaitCursor même si défini dans le designer
            ListView1.UseWaitCursor = False
            ListView1.Cursor = Cursors.Default

        Catch ex As Exception
            MessageBox.Show("Erreur lors du chargement de l'icône : " & ex.Message)
        End Try

    End Sub

    Private Sub Initialise()

        Button4.Enabled = True

        ListView1.Items.Clear()
        ListView1.ArrangeIcons()

        ListView1.SmallImageList = Nothing
        ImageList1.Images.Clear()

    End Sub

    Public Sub ListView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListView1.SelectedIndexChanged

        Button4.Enabled = True

        If ListView1.SelectedItems.Count > 0 Then
            Label1.Text = StrShortPath
            Label5.Text = ListView1.SelectedItems(0).Text
            RichTextBox1.Text = ""
            Button2.Enabled = True
            Button7.Enabled = True
        End If

        ' On verifie d'abord s'il y a eu une ligne selectionnée.
        If ListView1.SelectedIndices.Count > 0 Then

            Ligne = CInt(ListView1.SelectedIndices(0).ToString()) ' Recuperation de la ligne selectionnée.

            ' Récuperation de données se trouvant dans la première colonne et le mettre dans mon textbox1.
            TextBox1.Text = ListView1.Items(Ligne).SubItems(0).Text

        End If

    End Sub

    Private Sub Create_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Dim reponse As DialogResult = Forms.MessageBox.Show("Voulez-vous vraiment quitter ?",
                                                  "Confirmation",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question)

        ' Si l'utilisateur clique sur Non, on annule la fermeture
        If reponse = DialogResult.No Then
            e.Cancel = True
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Close()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click

        Try
            If ListView1.SelectedItems.Count > 0 Then
                Dim selectedItem As ListViewItem = ListView1.SelectedItems(0)
                Dim fullPath As String = selectedItem.Text
                Dim fileName As String = IO.Path.GetFileName(fullPath)
                Dim fileExtension As String = IO.Path.GetExtension(fullPath)
                MessageBox.Show(messageBoxText:=$"Nom du fichier : {fileName}{Environment.NewLine}Extension du fichier : {fileExtension}", "Prénommer")
            End If

            If ListView1.SelectedItems.Count = 0 Then
                MsgBox("Vous devez sélectionner un élément pour pouvoir le supprimer !",
               MsgBoxStyle.Exclamation,
               "Prenommer")
                Return
            End If

            Main.BringToFront()

            Dim sFichier As ListViewItem = ListView1.SelectedItems(0)
            Try
                Using sw As New StreamWriter(IO.Path.Combine(AppContext.BaseDirectory, "Logs", "ListView.txt"))
                    For Each lvi As ListViewItem In ListView1.Items
                        Dim line As String = ""
                        For Each item As ListViewItem.ListViewSubItem In lvi.SubItems
                            line &= item.Text & "|"
                        Next
                        If line.Length > 0 Then line = line.Remove(line.Length - 1, 1)
                        sw.WriteLine(line)
                    Next
                End Using

            Catch ex As IOException
                MsgBox("""" & sFichier.Text & """ déjà ouvert" & Environment.NewLine & ex.Message)
            Catch ex As Exception
                MsgBox("Erreur inconnue" & Environment.NewLine & ex.Message)
                Forms.MessageBox.Show("Erreur inconnue" & Environment.NewLine & ex.Message)
            End Try

            Dim NumeroDeLigne As Integer = ListView1.SelectedIndices(0)

            Dim targetFile As String = IO.Path.Combine(AppContext.BaseDirectory, "Librairies", sFichier.Text)
            FileIO.FileSystem.DeleteFile(targetFile,
        FileIO.UIOption.AllDialogs,
        FileIO.RecycleOption.SendToRecycleBin,
        FileIO.UICancelOption.DoNothing)

        Catch ex As Exception
            Forms.MessageBox.Show($"Une erreur s'est produite lors de la suppression du fichier : {ex.Message}")
        End Try

        MsgBox($"Le fichier {IO.Path.GetFileName(FullPath)} a été supprimé avec succès.",
           MsgBoxStyle.Information,
           My.Application.Info.Title)

        ' Réinitialiser les contrôles
        TextBox1.Text = ""
        Button6_Click(Button6, Nothing)
        ' Supprimer les éléments sélectionnés du ListView Create
        For Each selectedItem As ListViewItem In ListView1.SelectedItems.Cast(Of ListViewItem)().ToList()
            selectedItem.Remove()
        Next

        ' Ajouter l'icône si elle n'existe pas déjà
        If Not ImageList1.Images.ContainsKey("librairie.ico") Then
            Try
                ImageList1.Images.Add("librairie.ico", Icon.ExtractAssociatedIcon(IO.Path.Combine(AppContext.BaseDirectory, "librairie.ico")))
            Catch ex As Exception
            End Try
        End If

        ' Synchroniser avec Main
        Main.ListView1.Items.Clear()

        For Each item As ListViewItem In ListView1.Items
            Dim newItem As New ListViewItem(item.Text)
            newItem.SubItems.AddRange(item.SubItems.Cast(Of ListViewItem.ListViewSubItem)().Select(Function(subItem) subItem.Text).ToArray())
            newItem.ImageKey = "librairie.ico"
            Main.ListView1.Items.Add(newItem)
        Next

        ListView1.Refresh()
        Main.ListView1.Refresh()

        Main.ToolStripStatusLabel1.Text = Main.ListView1.Items.Count & " librairies chargées"

        Dim comptage As Integer = ListView1.Items.Count
        Select Case ListView1.Items.Count

            Case 0
                TabPage1.Text = " Aucun fichier de données "

            Case 1
                TabPage1.Text = comptage & " fichier de données "

            Case Else
                TabPage1.Text = comptage & " fichiers de données "

        End Select

        ' Ramener les deux formulaires au premier plan sans les repositionner
        Dim mainFormInstance As Main = Nothing
        For Each f As Form In Forms.Application.OpenForms
            If TypeOf f Is Main Then
                mainFormInstance = DirectCast(f, Main)
                Exit For
            End If
        Next

        If mainFormInstance IsNot Nothing Then
            Try
                If mainFormInstance.WindowState = FormWindowState.Minimized Then
                    mainFormInstance.WindowState = FormWindowState.Normal
                End If
                mainFormInstance.Visible = True
                mainFormInstance.TopMost = True
                mainFormInstance.TopMost = False
                mainFormInstance.Activate()
            Catch

            End Try
        End If

        Try
            If WindowState = FormWindowState.Minimized Then WindowState = FormWindowState.Normal
            Visible = True
            TopMost = True
            TopMost = False
            Activate()
        Catch
        End Try
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click

        Dim compteur As Integer = ListView1.Items.Count
        If uptodate Then
            MsgBox("Il y a " & compteur & " répertoires médias dans le dossier Librairies !", MsgBoxStyle.Information, My.Application.Info.Title)
        End If

        MsgBox("Actualisation des données", MsgBoxStyle.Information, My.Application.Info.Title)

        Initialise()

        MsgBox("Fichiers des librairies actualisés (" & compteur & " médias) !", MsgBoxStyle.Information, My.Application.Info.Title)

        ListView1.BeginUpdate()
        ListView1.Items.Clear()
        If Not Computer.FileSystem.FileExists(Path) Then
            For Each fileName As String In Directory.GetFiles(Path)
                ImageList1.Images.Add(Icon.ExtractAssociatedIcon(fileName))
                Dim listViewItem = ListView1.Items.Add(IO.Path.GetFileName(fileName), 0)
            Next
        End If
        ListView1.EndUpdate()

        ExtractAssociatedIcon()
        ListView1.Refresh()

        TextBox1.Text = ""

        Label1.Text = StrShortPath
        Button7.Enabled = True
        Button2.Enabled = False

        Main.Visible = True

    End Sub

    Public Sub ExtractAssociatedIcon()

        Button6.Enabled = True
        ImageList1.Images.Clear()
        ListView1.SmallImageList = ImageList1

        Dim dirInfo As DirectoryInfo
        Dim fileInfo As FileInfo

        ListView1.BeginUpdate()
        ListView1.Items.Clear()

        dirInfo = New DirectoryInfo(StrShortPath)

        For Each fileInfo In dirInfo.GetFiles
            If Not String.IsNullOrEmpty(fileInfo.Extension) Then

                ' Ajouter l'icône à l'ImageList et obtenir l'index.
                Dim iconIndex As Integer = AddIconToImageList(fileInfo.FullName)

                Dim listViewItem = ListView1.Items.Add(fileInfo.Name, iconIndex)
                Dim listViewSubItem = listViewItem.SubItems.Add(fileInfo.Length & " octets")
                Dim listViewSubItem1 = listViewItem.SubItems.Add(fileInfo.CreationTime.ToString())
            End If
        Next

        ListView1.Sorting = SortOrder.Ascending
        ListView1.EndUpdate()

    End Sub

    Public Function AddIconToImageList(filePath As String) As Integer

        Try
            Dim defaultIcon As Icon = IconExtractor.GetDefaultIcon()

            If defaultIcon IsNot Nothing Then

                ' Ajouter l'icône à l'ImageList et renvoyer l'index.
                ImageList1.Images.Add(defaultIcon.ToBitmap())
                Return ImageList1.Images.Count - 1
            Else
                ' Retourner un index d'image par défaut si l'icône n'est pas disponible.
                Return 0
            End If
        Catch ex As Exception
            ' En cas d'erreur, retourner un index d'image par défaut.
            Return 0
        End Try

    End Function

    Public Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click

        If ListView1.SelectedItems.Count = 0 Then
            MsgBox("Vous devez sélectionner un élément pour pouvoir le modifier !", CType(vbYes, MsgBoxStyle), "Erreur")
            Exit Sub

        Else

            If ListView1.SelectedItems.Count > 0 Then
                ChercheItem = ListView1.SelectedItems(0).Text
            End If

            Dim ArticleRecherché As String
            ArticleRecherché = IO.Path.GetFileNameWithoutExtension(ChercheItem)
            MsgBox(ArticleRecherché)

            If CBool(PathFileExists(StrShortPath & "\Index\" & ArticleRecherché & ".article")) Then
                MsgBox("L'objet " & ArticleRecherché & ".article" & " est un réperoire ou fichier valide")
                Exit Sub
            Else

                NumberOfLine = ListView1.SelectedIndices(0)

                Dim Msg As String, Style, Title As String, Response As Double, MyString As String
                Msg = "Indexer le fichier ?" & ListView1.Items(ListView1.FocusedItem.Index).Text & " ?"
                Style = CStr(vbYesNo + vbCritical + vbDefaultButton2)
                Title = My.Application.Info.Title
                Response = CDbl(CStr(MsgBox(Msg, CType(Style, MsgBoxStyle), Title)))
                MyString = If(Response = vbYes, "Oui", "Non")

                If MyString Is "Oui" Then
                    Cursor = Cursors.WaitCursor

                    If Not Computer.FileSystem.DirectoryExists("Index") Then
                        Computer.FileSystem.CreateDirectory("Index")
                    End If

                    Dim fileWExt As String = IO.Path.GetFileNameWithoutExtension(ListView1.Items(ListView1.FocusedItem.Index).Text)

                    Dim path As String = StrShortPath & "\Index\" & fileWExt & ".article"
                    Dim fs As FileStream = File.Create(path)
                    fs.Close()

                    MsgBox("Fichier article créé !")

                    Dim resultat As String
                    Main.ToolStripComboBox1.Items.Clear()
                    Dim fileNames = Computer.FileSystem.GetFiles(StrShortPath & "\Index\", FileIO.SearchOption.SearchAllSubDirectories, "*.*")
                    For Each fileName As String In fileNames
                        resultat = IO.Path.GetFileName(fileName)
                        Dim v = Main.ToolStripComboBox1.Items.Add(resultat)
                    Next

                    Button7.Enabled = False

                    Dim ContrôleLV As ListView = Main.ListView1

                    Dim index As Integer
                    If ListView1.SelectedIndices.Count <> 0 Then
                        index = ListView1.SelectedIndices(0)
                        Forms.MessageBox.Show(index.ToString)
                    End If

                    selectionné = ListView1.Items(ListView1.FocusedItem.Index).Text

                    If ListView1.Items(Ligne).Selected Then
                        Dim listViewSubItem = ContrôleLV.Items(Main.ListView1.Items.Count - 1).SubItems.Add(selectionné)
                    End If
                    MsgBox(Ligne)
                    ContrôleLV.Refresh()

                    TextBox1.Text = ""

                    Cursor = Cursors.Default

                ElseIf MyString Is "Non" Then
                    Exit Sub

                End If
            End If
        End If

        Button2.Enabled = True
        Cursor = Cursors.Default

    End Sub

    Public Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Try

            Dim chaine As String = TextBox1.Text.Trim()

            ' 1. Sauvegarde de la ListView actuelle dans le fichier texte de configuration
            Dim configPath As String = IO.Path.Combine(AppContext.BaseDirectory, "Logs", "ListView.txt")
            Using sw As New StreamWriter(configPath, False, Encoding.UTF8)
                For Each lvi As ListViewItem In ListView1.Items
                    Dim line As String = ""
                    For Each item As ListViewItem.ListViewSubItem In lvi.SubItems
                        line &= item.Text & "|"
                    Next
                    If line.Length > 0 Then
                        line = line.Remove(line.Length - 1, 1)
                        sw.WriteLine(line)
                    End If
                Next
            End Using

            Button7.Enabled = True

            ' 2. Validation de la saisie
            If chaine.Length < 11 Then
                MsgBox("Le nom est trop court !", MsgBoxStyle.Exclamation, "Erreur")
                TextBox1.Text = ""
                Exit Sub
            End If

            If Not GetIsValidName(chaine) Then
                MsgBox("NOM DU FICHIER INVALIDE !", MsgBoxStyle.Critical)
                Exit Sub
            End If

            ' 3. Normalisation de l'extension (.librairie)
            If Not chaine.EndsWith(".librairie", StringComparison.OrdinalIgnoreCase) Then
                MsgBox("Correction automatique de l'extension en .librairie")
                Dim fileName As String = IO.Path.GetFileNameWithoutExtension(chaine)
                chaine = fileName & ".librairie"
                TextBox1.Text = chaine
            End If

            GetExtension = "librairie"

            ' 4. Vérification de l'existence du fichier physique
            Dim folderPath As String = IO.Path.Combine(AppContext.BaseDirectory, "Librairies")
            Dim NewFile As String = IO.Path.Combine(folderPath, chaine)

            If File.Exists(NewFile) Then

                MsgBox("Le nom du fichier à créer existe déjà !", MsgBoxStyle.Exclamation)
                Cursor = Cursors.WaitCursor
                TextBox1.Text = ""
                TextBox1.Focus()
                Exit Sub

            Else
                MsgBox("Le fichier n'existe pas, création en cours...")

                ' Ajouter le fichier dans la ListView locale
                Dim listViewItem = ListView1.Items.Add(TextBox1.Text)

                ' Création physique du fichier
                If Not File.Exists(NewFile) Then
                    Using sw As New StreamWriter(NewFile, True, Encoding.UTF8)
                        ' Fichier créé vide
                    End Using
                End If

                If ListView1.Items.Count > 0 Then

                    ListView1.EnsureVisible(ListView1.Items.Count - 1)

                End If

                ' Nettoyage des lignes vides (Regex)
                File.WriteAllText(NewFile, RegularExpressions.Regex.Replace(File.ReadAllText(NewFile), "(?m)^\s+^", ""))

                Button5.Enabled = False
                Button6.Enabled = True
                Library = TextBox1.Text
                Extension = GetExtension
                uptodate = True

                Button6.PerformClick()

                ' Gestion de l'icône
                Dim iconPath As String = IO.Path.Combine(AppContext.BaseDirectory, "librairie.ico")
                If File.Exists(iconPath) AndAlso Not ImageList1.Images.ContainsKey("librairie.ico") Then
                    ImageList1.Images.Add("librairie.ico", Icon.ExtractAssociatedIcon(iconPath))
                End If

                ' 5. Synchronisation avec le formulaire Main (CORRIGÉ)
                Main.ListView1.Items.Clear()

                For Each item As ListViewItem In ListView1.Items
                    Dim newItem As New ListViewItem(item.Text)

                    ' On extrait et on passe le premier sous-élément (qui est item.Text lui-même)
                    Dim subItemsText = item.SubItems.Cast(Of ListViewItem.ListViewSubItem)().Skip(1).Select(Function(subItem) subItem.Text).ToArray()
                    newItem.SubItems.AddRange(subItemsText)

                    newItem.ImageKey = "librairie.ico"
                    Main.ListView1.Items.Add(newItem)
                Next

                ' Rafraîchir l'affichage du Main
                Main.ListView1.Refresh()

                TextBox1.Text = ""
                Main.ToolStripStatusLabel1.Text = Main.ListView1.Items.Count & " librairies chargées"

                ' Mise à jour des onglets
                Dim comptage As Integer = ListView1.Items.Count
                Select Case comptage

                    Case 0
                        TabPage1.Text = " Aucun fichier de données "

                    Case 1
                        TabPage1.Text = comptage & " fichier de données "

                    Case Else
                        TabPage1.Text = comptage & " fichiers de données "

                End Select

            End If

            ListView1.Sorting = SortOrder.Ascending
            Button7.Enabled = False

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            Cursor = Cursors.Default
        End Try

        Main.Visible = True

    End Sub

    Public Function FileExists(sSource As String) As Boolean

        FileExists = PathFileExists(sSource) = 1

    End Function

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

        Button5.Enabled = True
        If TextBox1.Text = "" Then Button5.Enabled = False

    End Sub

    Private Function GetIsValidName(strFileName As String) As Boolean

        Dim lngI As Long
        Const strInterdit As String = "\/: *?""<>|"

        For lngI = 1 To Len(strInterdit)
            If CBool(InStr(strFileName, Mid$(strInterdit, CInt(lngI), &H1))) Then
                GetIsValidName = True
                Exit For
            End If
        Next lngI
        GetIsValidName = Not GetIsValidName

    End Function

    Private Sub GroupBox1_Paint(sender As Object, e As PaintEventArgs) Handles GroupBox1.Paint

        Dim g As Graphics = e.Graphics
        Dim pen As New Pen(Color.LightGray, 2.0)

        g.DrawRectangle(pen, New Drawing.Rectangle(TextBox1.Location,
                     TextBox1.Size))
        pen.Dispose()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        Dim tmpContenu As String = ""

        For Each I As ListViewItem In ListView1.Items
            tmpContenu = tmpContenu & I.Text & vbCrLf
        Next

        RichTextBox1.Text = tmpContenu

        Dim TextRecherche As String = Label5.Text

        RichTextBox1.WordWrap = False
        RichTextBox1.SelectAll()
        RichTextBox1.SelectionBackColor = RichTextBox1.BackColor

        Dim indexof As Integer = RichTextBox1.Find(TextRecherche,
        RichTextBoxFinds.WholeWord)
        If indexof >= 0 Then
            Dim idxline As Integer = RichTextBox1.GetLineFromCharIndex(indexof)
            RichTextBox1.SelectionStart = indexof
            RichTextBox1.SelectionLength = RichTextBox1.Lines(idxline).Length
            RichTextBox1.SelectionBackColor = Color.Yellow
        End If

        Dim message, title, defaultValue As String
        Dim myValue As Object

        message = "Entrez une valeur avec extension (.librairie)"

        title = "Zone de saisie"
        defaultValue = ".librairie"

        myValue = InputBox(message, title, defaultValue)
        If myValue Is "" Then
            Exit Sub
        End If

        Dim fileExtension As String = IO.Path.GetExtension(CStr(myValue))
        If fileExtension <> ".librairie" Then
            MsgBox("L’extension de nom de fichier ne correspond pas au format de fichier réel. Le fichier a une extension de nom de fichier .librairie")
            Exit Sub
        End If

        Dim fileWExt As String = IO.Path.GetFileNameWithoutExtension(CStr(myValue))
        If fileWExt = "" Then Exit Sub

        If Computer.FileSystem.FileExists(CStr(myValue)) Then Return

        If Not GetIsValidName(CStr(myValue)) Then Exit Sub

        ' Renommer le fichier de façon sûre.
        Dim sourcePath As String = IO.Path.Combine(AppContext.BaseDirectory, "Librairies", Label5.Text)
        Dim newName As String = IO.Path.GetFileName(CStr(myValue))

        ' Vérifier l'extension attendue
        If IO.Path.GetExtension(newName).ToLower() <> ".librairie" Then
            MsgBox("L'extension doit être .librairie", vbExclamation, "Erreur")
            Exit Sub
        End If

        ' Construire le chemin de destination et vérifier qu'un fichier du même nom n'existe pas
        Dim destPath As String = IO.Path.Combine(StrShortPath, newName)

        If File.Exists(destPath) Then
            MsgBox("Un fichier du même nom existe déjà.", vbExclamation, "Erreur")
            Exit Sub
        End If

        ' Effectuer le renommage dans un bloc Try/Catch
        Try
            Computer.FileSystem.RenameFile(sourcePath, newName)
        Catch ex As Exception
            MsgBox("Erreur lors du renommage : " & ex.Message, vbCritical, "Erreur")
            Exit Sub
        End Try

        ' Mettre à jour le texte de l'élément sélectionné dans le formulaire Create.
        For Each item As ListViewItem In ListView1.Items
            If item.Text = Label5.Text Then
                item.Text = CStr(myValue)
                Exit For
            End If
        Next

        Button6_Click(Button6, Nothing)
        RichTextBox1.Text = ""

        ImageList1.Images.Add("librairie.ico", Icon.ExtractAssociatedIcon(IO.Path.Combine(AppContext.BaseDirectory, "librairie.ico")))

        ' Supprimer tous les éléments du ListView dans le formulaire principal (Main).
        Main.ListView1.Items.Clear()

        'Parcourir les éléments du ListView dans le formulaire actuel.
        For Each item As ListViewItem In ListView1.Items

            ' Ajouter un nouvel élément à Main.ListView1 avec les mêmes données.
            Dim newItem As New ListViewItem(item.Text)
            newItem.SubItems.AddRange(item.SubItems.Cast(Of ListViewItem.ListViewSubItem)().Select(Function(subItem) subItem.Text).ToArray())

            ' Attribuer une icône à l'élément.
            newItem.ImageKey = "librairie.ico" ' Utilisez le nom de l'image dans l'ImageList.

            ' Ajouter l'élément à Main.ListView1.
            Main.ListView1.Items.Add(newItem)
        Next

        ' Rafraîchir le ListView dans le formulaire principal.
        Main.ListView1.Refresh()

        TextBox1.Text = ""
        Main.ToolStripStatusLabel1.Text = Main.ListView1.Items.Count & " librairies chargées"

        Dim comptage As Integer = ListView1.Items.Count
        Select Case ListView1.Items.Count

            Case 0
                TabPage1.Text = " Aucun fichier de données "

            Case 1
                TabPage1.Text = comptage & " fichier de données "

            Case Else
                TabPage1.Text = comptage & " fichiers de données "
        End Select

        Main.Visible = True

    End Sub

    Public Function IsValidFileNameOrPath(name As String) As Boolean

        ' Détermine si le nom est Nothing.
        If name Is Nothing Then
            Return False
        End If

        ' Détermine s'il y a de mauvais caractères dans le nom.
        For Each badChar As Char In IO.Path.GetInvalidPathChars
            If InStr(name, badChar) > 0 Then
                Return False
            End If
        Next

        ' Le nom passe la validation de base.
        Return True

    End Function

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        Dim LibrairiesPath As String = IO.Path.Combine(AppContext.BaseDirectory, "Librairies")

        ' Vérifier s'il y a un élément sélectionné dans le formulaire Create.
        If ListView1.SelectedItems.Count > 0 Then

            ' Récupérer l'élément sélectionné dans le formulaire Create.
            Dim selectedItem As ListViewItem = ListView1.SelectedItems(0)

            ' Demander à l'utilisateur le dossier de destination.
            Dim destinationFolder As String = ""
            Using folderBrowser As New FolderBrowserDialog()
                If folderBrowser.ShowDialog() = DialogResult.OK Then
                    destinationFolder = folderBrowser.SelectedPath
                Else
                    Exit Sub ' L'utilisateur a annulé la sélection du dossier.
                End If
            End Using

            ' Construire le chemin du fichier source.
            Dim sourceFilePath As String = IO.Path.Combine(LibrairiesPath, selectedItem.Text)

            ' Construire le chemin du fichier de destination.
            Dim destinationFilePath As String = IO.Path.Combine(destinationFolder, selectedItem.Text)

            ' Déplacer le fichier.
            Try
                File.Move(sourceFilePath, destinationFilePath)

                ' Supprimer l'élément du ListView dans le formulaire Main.
                Dim itemToRemove As ListViewItem = Main.ListView1.Items.Cast(Of ListViewItem)().FirstOrDefault(Function(item) item.Text = selectedItem.Text)
                If itemToRemove IsNot Nothing Then
                    Main.ListView1.Items.Remove(itemToRemove)
                End If

                ' Supprimer l'élément du ListView dans le formulaire Create.
                ListView1.Items.Remove(selectedItem)

                If Computer.FileSystem.DirectoryExists(LibrairiesPath) Then
                    ListView1.Items.Clear()
                    For Each fileName As String In Directory.GetFiles(LibrairiesPath)
                        ImageList1.Images.Add(Icon.ExtractAssociatedIcon(fileName))
                        Dim listViewItem = ListView1.Items.Add(IO.Path.GetFileName(fileName), 0)
                    Next
                End If

                TextBox1.Text = ""

                For i As Integer = 0 To Main.ListView1.Items.Count - 1
                    Main.ListView1.Items(i).BackColor = If(CBool(i Mod 2), Color.LightBlue, Color.White)
                Next

                Main.ToolStripStatusLabel1.Text = ListView1.Items.Count & " librairies chargées"
                Dim comptage As Integer = ListView1.Items.Count
                Select Case ListView1.Items.Count

                    Case 0
                        TabPage1.Text = " Aucun fichier de données "

                    Case 1
                        TabPage1.Text = comptage & " fichier de données "

                    Case Else
                        TabPage1.Text = comptage & " fichiers de données "

                End Select

                Main.Visible = True

            Catch ex As Exception
                ' Gérer les erreurs de déplacement de fichier.
                MessageBox.Show("Erreur lors du déplacement du fichier : " & ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error)
            End Try
        Else
            ' Aucun élément sélectionné dans le formulaire Create.
            MessageBox.Show("Aucun fichier sélectionné.", "Avertissement", MessageBoxButton.OK, MessageBoxImage.Warning)
        End If

    End Sub

    Private Sub ListView1_DrawItem(sender As Object, e As DrawListViewItemEventArgs) Handles ListView1.DrawItem

        e.DrawDefault = True

        If e.ItemIndex Mod 2 = 1 Then
            e.Item.BackColor = Color.FromArgb(230, 230, 255)
            e.Item.UseItemStyleForSubItems = True
        End If

    End Sub

    Private Sub ListView1_DrawColumnHeader(sender As Object, e As DrawListViewColumnHeaderEventArgs) Handles ListView1.DrawColumnHeader

        e.DrawDefault = True

    End Sub

    Public Sub SetFileIconAssociation(extension As String, iconPath As String, iconIndex As Integer)

        ' Exemple de clé de registre pour .librairie.
        Dim keyPath As String = $"Software\Classes\.librairie\DefaultIcon"

        ' Modifier la clé du registre pour définir l'icône.
        Computer.Registry.SetValue(keyPath, "", $"{iconPath},{iconIndex}")

    End Sub

    Public Sub CreateFileButton_Click(sender As Object, e As EventArgs) Handles CreateFileButton.Click

        ' Votre code pour créer le fichier.
        Button5.PerformClick()

        ' Spécifiez le motif du nom du fichier (avec le caractère générique *).
        Dim filePattern As String = IO.Path.Combine(AppContext.BaseDirectory, "Librairies", "*.librairie")

        ' Recherchez tous les fichiers correspondant au motif dans le répertoire.
        Dim matchingFiles() As String = Directory.GetFiles(IO.Path.GetDirectoryName(filePattern), IO.Path.GetFileName(filePattern))

        If matchingFiles.Length > 0 Then
            ' Ajoutez chaque fichier correspondant à la liste partagée.
            For Each filePath As String In matchingFiles
                AddFile(filePath)

                ' Associez l'icône à l'extension .librairie.
                SetFileIconAssociation(".librairie", IO.Path.Combine(AppContext.BaseDirectory, "librairie.ico"), 0)

                ' Ajoutez l'élément au ListView1 de CreateForm avec le nom du fichier comme texte.
                Dim newItem As New ListViewItem(IO.Path.GetFileName(filePath))
                ListView1.Items.Add(newItem)

                ' Mise à jour du ListView1 dans MainForm.
                Dim mainFormInstance As New Main()
                mainFormInstance.UpdateFileList()
            Next
        Else
            MessageBox.Show("Aucun fichier correspondant trouvé.")
        End If

    End Sub

    ' Fonction pour créer le fichier texte des fichiers librairie.
    Public Sub CreateLibrairieFileList()

        ' Arrêter l'application immédiatement.
        Environment.Exit(0)

        ' Spécifiez le répertoire où se trouvent les fichiers librairie.
        Dim directoryPath As String = IO.Path.Combine(AppContext.BaseDirectory, "Librairies")

        ' Vérifiez si le répertoire existe.
        If Not Directory.Exists(directoryPath) Then
            ' Affichez un message si le répertoire n'existe pas.
            MessageBox.Show($"Le répertoire {directoryPath} n'existe pas.", "Répertoire inexistant", MessageBoxButton.OK, MessageBoxImage.Information)
            Return
        End If

        ' Obtenez la liste des fichiers avec l'extension .librairie dans le répertoire.
        Dim librairieFiles As String() = Directory.GetFiles(directoryPath, "*.librairie")

        ' Vérifiez si des fichiers .librairie existent.
        If librairieFiles.Length = 0 Then
            ' Affichez un message si aucun fichier .librairie n'est trouvé.
            MessageBox.Show($"Aucun fichier .librairie trouvé dans {directoryPath}.", "Aucun fichier trouvé", MessageBoxButton.OK, MessageBoxImage.Information)
            Return
        End If

        ' Spécifiez le chemin complet pour le fichier texte.
        Dim filePath As String = IO.Path.Combine(AppContext.BaseDirectory, "Logs", "LibFileList.txt")
        ' Créez un objet StreamWriter pour écrire dans le fichier.
        Using writer As New StreamWriter(filePath)
            ' Parcourez la liste des fichiers .librairie.
            For Each librairieFile As String In librairieFiles
                ' Ajoutez le nom du fichier à la liste.
                writer.WriteLine(IO.Path.GetFileName(librairieFile))
            Next
        End Using

        ' Affichez un message pour indiquer que la création du fichier est terminée.
        MessageBox.Show($"La liste des fichiers librairie a été enregistrée dans {filePath}", "Fichier créé", MessageBoxButton.OK, MessageBoxImage.Information)

    End Sub

    Private Sub ListView1_Click(sender As Object, e As EventArgs) Handles ListView1.Click

        If ListView1.SelectedItems.Count > 0 Then
            ' Récupérer l'élément sélectionné.
            Dim selectedItem As ListViewItem = ListView1.SelectedItems(0)

            ' Afficher le texte de l'élément dans une boîte de message.
            TextBox1.Clear()
            Forms.MessageBox.Show("Élément sélectionné : " & selectedItem.Text, "Prénommer")
        End If

    End Sub

End Class