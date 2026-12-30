Option Infer On

' --- Interface et Système ---
' --- Données et Collections ---
Imports System.Collections.ObjectModel
Imports System.Collections.Specialized
Imports System.ComponentModel
Imports System.Drawing.Imaging
Imports System.Globalization
Imports System.IO
' --- Web et Réseau ---
Imports System.Net
Imports System.Net.Http
Imports System.Runtime.InteropServices ' Pour vos SendMessage
'Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Threading
Imports System.Windows.Forms ' <--- LE choix pour l'interface
Imports System.Xml
Imports DocumentFormat.OpenXml
' --- Traitement de Documents (OpenXML) ---
Imports DocumentFormat.OpenXml.Packaging
Imports DocumentFormat.OpenXml.Wordprocessing
' --- Conversion Markdown ---
Imports Markdig
Imports Microsoft.VisualBasic.FileIO
Imports Microsoft.Win32
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq
' --- Vos classes personnalisées ---
Imports Prenommer.Class2
Imports Serilog
Imports A = DocumentFormat.OpenXml.Drawing
Imports DW = DocumentFormat.OpenXml.Drawing.Wordprocessing
Imports PIC = DocumentFormat.OpenXml.Drawing.Pictures
Imports Run = DocumentFormat.OpenXml.Wordprocessing.Run
Imports RunProperties = DocumentFormat.OpenXml.Wordprocessing.RunProperties
Imports Table = DocumentFormat.OpenXml.Wordprocessing.Table
Imports Word = Microsoft.Office.Interop.Word

Public Class Main

    ' --- CONFIGURATION DES LIENS ---
    Private Const URL_PAGE_TELECHARGEMENT As String = "https://votre-site-web.com/telecharger"

    Private ReadOnly AppDownloadsPath As String =
    Path.Combine(AppContext.BaseDirectory, "Téléchargements")

    'Constantes pour les messages
    Private Const MESSAGE_PROCESS_COMPLETED As String = "Le processus s'est terminé avec succès."
    Private Const MESSAGE_ERROR_OCCURRED As String = "Une erreur est survenue lors de l'exécution."
    Private Const MESSAGE_FILE_NOT_FOUND As String = "Le fichier n'a pas été trouvé."
    Private Const MESSAGE_DIRECTORY_NOT_FOUND As String = "Le répertoire n'a pas été trouvé."
    Private Const MESSAGE_IO_ERROR As String = "Erreur d'entrée/sortie."
    Private Const MESSAGE_GENERIC_ERROR As String = "Une erreur s'est produite. Veuillez contacter le support technique."

    'Variable pour suivre si le formulaire est en cours de fermeture
    Private isFormClosing As Boolean = False

    'Déclarez FichiersRecentsMenuItem au niveau de la classe.
    Public WithEvents FichiersRecentsMenuItem As ToolStripMenuItem

    Private Property EffacerFichiersRecentsMenuItem As ToolStripMenuItem

    'Déclarez cette variable au niveau de la classe/formulaire.
    Private filePath As String

    Private clickedMenuItem As ToolStripMenuItem
    Public Property Var1 As String
    Public Property TexteChaine As String
    Public Property OuvrirFichier As String
    Public Property OuvrirXML As String
    Public Property OuvrirTemporaire As String
    Public Property Sfichier As String
    Public Property Helpfile As String
    Public Property FileXml As String
    Public Property Listem As String
    Public Property EXTListem As String
    Public Property AuxFile As String
    Public Property Json As String
    Public Property Account As Fich

    Public lstOfStrings(17) As String
    Public Property FileOne As String
    Public Property Foo As String
    Public Property OMyFile As String
    Public Property Filepath1 As String
    Public Property Fiche As Boolean

    Public Event SauvegarderEtat As EventHandler

    Public Event RestaurerEtat As EventHandler
    Private Property RecentFiles As List(Of String)
    Public Property StrFile As String
    Public Property LogDirectory As String

    Private selectedFilePath As String

    Private inExceptionHandling As Boolean = False

    Private isAdmin As Boolean = True

    Private TextBoxOriginal As TextBox
    Private TextBoxNew As TextBox
    Private modifiedNodeText As String = String.Empty

    Private SelectedRootNode As TreeNode

    'Définir les constantes de version
    Private Const VERSION_MAJOR As Integer = 3
    Private Const VERSION_MINOR As Integer = 8
    Private Const VERSION_PATCH As Integer = 0
    Private Const VERSION_BUILD As Integer = 0
    Private Const VERSION_RC As String = "" ' Mettez "" pour la version stable

    Public Property WdDoc As Object
    Private isProcessing As Boolean = False ' > False

    Private ReadOnly WorkingDirectory As String = Path.Combine(AppContext.BaseDirectory, "Téléchargements")

    'Constantes pour les messages
    Public Property OutputFile As String
    Public Property ImageFileName As String

    Private activControl As System.Windows.Forms.Control

    'Déclarez une variable pour mémoriser le nœud récemment créé
    Private recentNode As TreeNode

    Private previousText As String = String.Empty

    Private textHistory As New Stack(Of String)()

    'Dictionnaire pour stocker l'historique de chaque contrôle
    Private controlHistories As New Dictionary(Of System.Windows.Forms.Control, Stack(Of String))()

    Private controlUndoHistories As New Dictionary(Of System.Windows.Forms.Control, Stack(Of String))()
    Private controlRedoHistories As New Dictionary(Of System.Windows.Forms.Control, Stack(Of String))()

    Private lastAction As String

    Private isUpdating As Boolean = False

    Private cheminFichier As String

    Public nativeImage As Image

    Private listeDeDonnees As New List(Of String)()

    Private hlpProviderMain As New HelpProvider()

    Public nomPrenom As String

    Private EnCreationFiche As Boolean = False
    Private IndexFicheEnCours As Integer = -1
    Private IsRestoringSelection As Boolean = False

    Public Property sbuilder As Object
    'Évite un nom en conflit avec System.Text.StringBuilder
    Public Property SbObject As Object

    Private gestion As New GestionFichierJson()

    Private TextBoxes() As TextBox = {
        TextBox1, TextBox2, TextBox4, TextBox5, TextBox7, TextBox9,
        TextBox13, TextBox15, TextBox18, TextBox23, TextBox24,
        TextBox25, TextBox26, TextBox28, TextBox29, TextBox31, TextBox33
    }

    Private Shared _dernierClicQuitter As Date

    ' Déclaration en haut de la classe (accessible partout)
    Private cheminDuFichierDocx As String = ""

    ' On crée un témoin pour savoir si on est en train de mettre à jour
    Private estEnTrainDeMettreAJour As Boolean = False

    Private isUpdateStarted As Boolean = False

    Public LogPath As String ' Cette variable sera accessible partout

    ' Permet de propager un ordre d'arrêt aux tâches de fond
    Private _cts As CancellationTokenSource

    Private EstEnCoursDeChargement As Boolean = True

    Public Property subst As String

    Public Property markdownPath As String

    Private _chargementEnCours As Boolean = False

    ' 1. Déclarations des fonctions naves Win32 (à placer dans votre Form, en dehors des sous-procédures)
    <DllImport("user32.dll", SetLastError:=True)>
    Private Shared Function OpenClipboard(hWnd As IntPtr) As Boolean
    End Function

    <DllImport("user32.dll", SetLastError:=True)>
    Private Shared Function EmptyClipboard() As Boolean
    End Function

    <DllImport("user32.dll", SetLastError:=True)>
    Private Shared Function CloseClipboard() As Boolean
    End Function

    Public Sub New()

        'Appeler InitializeComponent pour créer et initialiser tous les contrôles du formulaire
        InitializeComponent()

        Dim liste As System.Windows.Forms.Control() = {
    TextBox2, TextBox4, TextBox5, TextBox7, TextBox9,
    TextBox13, TextBox15, TextBox18, TextBox23,
    TextBox24, TextBox25, TextBox26, TextBox28,
    TextBox29, TextBox31, TextBox33
}

        For Each ctrl As System.Windows.Forms.Control In liste
            Dim txt = TryCast(ctrl, TextBox)
            If txt IsNot Nothing Then
                AddHandler txt.GotFocus, AddressOf Txt_GotFocus
                AddHandler txt.LostFocus, AddressOf Txt_LostFocus
            End If
        Next

        'Désactiver des fonctionnalités non finies (si applicable)
        DésactiverFonctionnalitésNonFinies()

        'Associer l'événement Click au menu "Enregistrer"
        AddHandler EnregistrerToolStripButton.Click, AddressOf Enregistrer
        EnregistrerToolStripButton.Enabled = True
        EnregistrerToolStripButton.Visible = True

        ''Configurer et associer l'événement Click pour "GénérerUnFichierODTÀPartirDunDocumentDOCXToolStripMenuItem"
        'AddHandler GénérerUnFichierODTÀPartirDunDocumentDOCXToolStripMenuItem.Click, AddressOf GénérerUnFichierODTÀPartirDunDocumentDOCXToolStripMenuItem_Click
        'GénérerUnFichierODTÀPartirDunDocumentDOCXToolStripMenuItem.Enabled = True
        'GénérerUnFichierODTÀPartirDunDocumentDOCXToolStripMenuItem.Visible = True

        'Autres initialisations nécessaires...
    End Sub

    Private Sub ConvertirDuTexteMarkdownEnDOCXToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ConvertirDuTexteMarkdownEnDOCXToolStripMenuItem.Click

        Try

            OpenFileDialog.Multiselect = False
            OpenFileDialog.Filter = "Fichiers Markdown (*.md)|*.md"
            OpenFileDialog.Title = "Sélectionnez un fichier Markdown"

            If OpenFileDialog.ShowDialog() = DialogResult.OK Then
                Dim fileName As String = Path.GetFileName(OpenFileDialog.FileName)
                Dim filePath As String = OpenFileDialog.FileName
                MessageBox.Show(fileName & " - " & filePath)

                Dim markdownPath As String = OpenFileDialog.FileName
                Dim docxPath As String = Path.ChangeExtension(markdownPath, ".docx")
                Dim referenceDocxPath As String = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) & "\Documents\style_reference.docx"

                'Validation des chemins
                If Not File.Exists(markdownPath) Then
                    MessageBox.Show($"Le fichier Markdown sélectionné n'existe pas : {markdownPath}",
                                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If
                If Not File.Exists(referenceDocxPath) Then
                    MessageBox.Show($"Le fichier de style de référence n'existe pas : {markdownPath}",
                                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                'Lancer la conversion
                Dim converter As New PandocConverter()
                converter.ConvertMarkdownToWord(markdownPath, docxPath, referenceDocxPath)

                MsgBox($"Conversion réussie : {docxPath}")
            Else
                MsgBox("Aucun fichier sélectionné.")
            End If
        Catch ex As Exception
            MsgBox($"Erreur lors de la conversion : {ex.Message}")
        Finally
            'Cette ligne s'exécute dès que l'exception se produit ou non.
            MessageBox.Show("L'exécution du processus est terminée.", "Prenommer", MessageBoxButtons.OK, MessageBoxIcon.Information)

        End Try

    End Sub

    Public Sub EnsureUtf8Encoding(filePath As String)

        If File.Exists(filePath) Then
            Dim content As String = File.ReadAllText(filePath, Encoding.Default)
            File.WriteAllText(filePath, content, Encoding.UTF8)
            MsgBox($"Le fichier {filePath} a été converti en UTF-8.")
        Else
            MsgBox($"Le fichier spécifié n'existe pas : {filePath}")
        End If

    End Sub

    Public Sub ConvertToUtf8(filePath As String)

        If File.Exists(filePath) Then
            Dim content As String = File.ReadAllText(filePath, Encoding.Default)
            File.WriteAllText(filePath, content, Encoding.UTF8)
            MsgBox($"Le fichier {filePath} a été converti en UTF-8.")
        Else
            MsgBox($"Le fichier spécifié n'existe pas : {filePath}")
        End If

    End Sub

    Private Sub ExecutePandoc(arguments As String)

        Try

            Dim pandocPath = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
    "Pandoc",
    "pandoc.exe")

            If Not File.Exists(pandocPath) Then
                MsgBox("Pandoc introuvable.")
                Exit Sub
            End If

            Dim process As New Process With {
    .StartInfo = New ProcessStartInfo(pandocPath) With {
    .Arguments = arguments,
    .UseShellExecute = False,
    .RedirectStandardOutput = True,
    .RedirectStandardError = True,
    .CreateNoWindow = True
}
}

            process.Start()
            process.StandardOutput.ReadToEnd()
            Dim [error] = process.StandardError.ReadToEnd()
            process.WaitForExit()

            If Not String.IsNullOrEmpty([error]) Then
                Throw New InvalidOperationException($"Erreur Pandoc : {[error]}")
            End If
        Catch ex As Exception
            ' Passer "ex" comme InnerException pour préserver la trace complète
            Throw New InvalidOperationException($"Erreur lors de l'exécution de Pandoc : {ex.Message}", ex)
        End Try

    End Sub

    Public Sub ConvertMarkdownToWord(inputMarkdown As String, outputDocx As String, Optional referenceDocx As String = Nothing)

        Dim arguments As String = $"""{inputMarkdown}"" -f markdown -t docx -o ""{outputDocx}"""

        If Not String.IsNullOrWhiteSpace(referenceDocx) Then
            arguments &= $""" --reference-doc=""{referenceDocx}"""
        End If

        ' On appelle simplement la Sub
        ExecutePandoc(arguments)

    End Sub

    Public Sub DésactiverFonctionnalitésNonFinies()

        'Désactiver les options MD ↔ HTML
        ConvertirDuTexteMarkdownEnHTML.Visible = False
        ConvertirDuTexteMarkdownEnHTML.Enabled = False

        ConvertirDuTexteMarkdownEnDOCXToolStripMenuItem.Visible = True
        CréerUnDocumentMarkDownMDToolStripMenuItem.Visible = True
        CréerUnDocumentMarkDownMDToolStripMenuItem.Enabled = True

        'Définir les propriétés au chargement du formulaire

    End Sub

    Private Sub ConvertMarkdownMenu_Click(sender As Object, e As EventArgs) Handles ConvertirDuTexteMarkdownEnHTML.Click

        If isProcessing Then Return ' Évite un double appel
        isProcessing = True

        Try
            MsgBox("Menu Convertir Markdown en HTML détecté !")

            ' Exemple de conversion Markdown
            Dim markdownText As String = "# Exemple Markdown"
            Dim htmlText As String = ConvertMarkdownToHtml(markdownText)
            MsgBox($"HTML généré : {htmlText}")
        Catch ex As Exception
            MsgBox($"Erreur : {ex.Message}")
        Finally
            isProcessing = False
        End Try

    End Sub

    Public Sub InitializeCustomComponents()

        'AddHandler CréerUnDocumentAuFormatOOXMLToolStripMenuItem.Click, AddressOf CréerUnDocumentAuFormatOOXMLToolStripMenuItem_Click
        'AddHandler GénérerUnFichierODTÀPartirDunDocumentDOCXToolStripMenuItem.Click, AddressOf GénérerUnFichierODTÀPartirDunDocumentDOCXToolStripMenuItem_Click

        ' Ajouter d'autres personnalisations ici, si nécessaire
        AddHandler EnregistrerToolStripButton.Click, AddressOf EnregistrerToolStripButton_Click

        ' Vous pouvez ensuite ajouter des sous-menus ou d'autres options ici si nécessaire.

    End Sub

    Private Sub EnregistrerToolStripButton_Click(sender As Object, e As EventArgs)

        Try

            EnregistrerXML()
            'Enregistrer(sender, e)

            ' Votre code pour enregistrer les données ici
            ' Par exemple, sauvegarder dans un fichier ou une base de données

            MessageBox.Show("Les données ont été enregistrées avec succès.")
        Catch ex As Exception
            MessageBox.Show("Une erreur est survenue lors de l'enregistrement des données : " & ex.Message)
        End Try

    End Sub

    Public Sub EnregistrerXML()
        Try
            Dim xmlDoc As New XmlDocument()

            ' Création de l'en-tête XML
            Dim declaration As XmlDeclaration = xmlDoc.CreateXmlDeclaration("1.0", "UTF-8", Nothing)
            xmlDoc.AppendChild(declaration)

            ' Racine principale
            Dim racine As XmlElement = xmlDoc.CreateElement("Prénommer")
            xmlDoc.AppendChild(racine)

            ' Nœud de la fiche
            Dim noeudFiche As XmlElement = xmlDoc.CreateElement("Fiche")
            racine.AppendChild(noeudFiche)

            ' 1. On crée l'objet de configuration avec un nom UNIQUE (ex: xmlConfig)
            Dim xmlConfig As New XmlWriterSettings With {
                .Encoding = New UTF8Encoding(True), ' Le fameux BOM
                .Indent = True
            }

            Try
                ' 2. On utilise "xmlConfig" dans le Create, et non le mot "Settings"
                Using xWriter As XmlWriter = XmlWriter.Create(OuvrirFichier, xmlConfig)

                    xWriter.WriteStartDocument()
                    xWriter.WriteStartElement("Prénommer")
                    xWriter.WriteStartElement("Fiche")

                    ' 2. On appelle la méthode .WriteElementString sur "xWriter"
                    xWriter.WriteElementString("Title", TextBox2.Text)
                    xWriter.WriteElementString("Name", TextBox1.Text)
                    xWriter.WriteElementString("Charge", TextBox4.Text)
                    xWriter.WriteElementString("Religious", TextBox15.Text)
                    xWriter.WriteElementString("Celebration", TextBox5.Text)
                    xWriter.WriteElementString("Birth", TextBox7.Text)
                    xWriter.WriteElementString("Death", TextBox9.Text)
                    xWriter.WriteElementString("OtherCelebrations", TextBox13.Text)
                    xWriter.WriteElementString("OtherNames", TextBox18.Text)
                    xWriter.WriteElementString("Venerable", TextBox23.Text)
                    xWriter.WriteElementString("Beatification", TextBox24.Text)
                    xWriter.WriteElementString("Canonization", TextBox25.Text)
                    xWriter.WriteElementString("MainTitle", TextBox26.Text)
                    xWriter.WriteElementString("Patron", TextBox28.Text)
                    xWriter.WriteElementString("Link", TextBox29.Text)
                    xWriter.WriteElementString("Picture", TextBox33.Text)
                    xWriter.WriteElementString("Origin", RichTextBox1.Text)

                    xWriter.WriteEndElement() ' Fin de Fiche
                    xWriter.WriteEndDocument() ' Fin de Prénommer

                End Using

                MessageBox.Show("Fiche enregistrée avec succès !", "Prénommer", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Catch ex As Exception
                MessageBox.Show("Erreur lors de la sauvegarde : " & ex.Message)
            End Try

            ' --- Sauvegarde du fichier ---
            ' On utilise le nom dans TextBox1 pour nommer le fichier .xml
            Dim nomFichier As String = TextBox1.Text.Trim() & ".xml"
            Dim dossierLibrairies As String = Path.Combine(AppContext.BaseDirectory, "Téléchargements")

            ' On s'assure que le dossier existe
            If Not Directory.Exists(dossierLibrairies) Then Directory.CreateDirectory(dossierLibrairies)

            Dim cheminComplet As String = Path.Combine(dossierLibrairies, nomFichier)
            xmlDoc.Save(cheminComplet)

            MessageBox.Show("Fiche XML enregistrée avec succès sous : " & nomFichier, "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Erreur lors de la création du XML : " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Décode l'UTF-8 Web et nettoie le texte pour l'affichage et le document Word.
    ''' </summary>
    Private Function FormaterTexte(texteBrut As String) As String
        If String.IsNullOrWhiteSpace(texteBrut) Then Return ""

        ' 1. Décodage (ex: %C3%A9 -> é)
        Dim resultat As String = WebUtility.UrlDecode(texteBrut)

        ' 2. Remplacement des underscores par des espaces
        ''resultat = resultat.Replace("_", " ")

        ' 3. Nettoyage des espaces doubles (optionnel, pour faire propre)
        ''resultat = System.Text.RegularExpressions.Regex.Replace(resultat, "\s+", " ").Trim()

        Return resultat
    End Function

    Private Sub btnGenererWord_Click(sender As Object, e As EventArgs) Handles btnGenererWord.Click

        ' 1. On annonce le début du travail

        If TextBox1.Text.Trim() = "" Then
            MessageBox.Show("Le champ 'Nom' (TextBox1) ne peut pas être vide pour générer le document.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Cursor.Current = Cursors.WaitCursor
        ToolStripStatusLabel1.Text = ""
        ToolStripStatusLabel1.Text = "Génération du document en cours..."
        Refresh() ' Force l'affichage immédiat

        Try
            ' 1. DÉFINITION DU CHEMIN DE DESTINATION (Debug\Téléchargements)
            Dim dossierTelechargements As String = Path.Combine(AppContext.BaseDirectory, "Téléchargements")

            ' Sécurité : si le dossier n'existe pas, on le crée automatiquement
            If Not Directory.Exists(dossierTelechargements) Then
                Directory.CreateDirectory(dossierTelechargements)
            End If

            ' Nom du fichier basé sur TextBox1 (le Nom)
            Dim zNomFichierDocx As String = Path.Combine(dossierTelechargements, TextBox1.Text.Trim() & ".docx")

            ' 2. DÉTERMINATION DU DOSSIER D'IMAGES DYNAMIQUE (via ListView1)
            Dim nomDossier As String = TextBox1.Text.Substring(0, 1).Trim()
            If ListView1.SelectedItems.Count > 0 Then
                ' On extrait "A" de "A.librairie"
                nomDossier = ListView1.SelectedItems(0).Text.Split("."c)(0)
            End If

            Dim zCheminImage As String = Path.Combine(AppContext.BaseDirectory, "Images", nomDossier, TextBox33.Text.Trim())

            ' 2. DÉTERMINATION DU DOSSIER D'IMAGES DYNAMIQUE (via ListView1)
            nomDossier = TextBox1.Text.Substring(0, 1).Trim()
            If ListView1.SelectedItems.Count > 0 Then
                ' On extrait "A" de "A.librairie"
                nomDossier = ListView1.SelectedItems(0).Text.Split("."c)(0)
            End If

            zCheminImage = Path.Combine(AppContext.BaseDirectory, "Images", nomDossier, TextBox33.Text.Trim())

            ' 3. CRÉATION DU DOCUMENT WORD
            Using wordDoc As WordprocessingDocument = WordprocessingDocument.Create(zNomFichierDocx, WordprocessingDocumentType.Document)
                Dim mainPart As MainDocumentPart = wordDoc.AddMainDocumentPart()
                mainPart.Document = New Document(New Body())
                Dim body As Body = mainPart.Document.Body

                ' --- A. TITRE NOM (CENTRÉ) ---
                Dim paraTitre As New Paragraph(
                    New ParagraphProperties(New Justification() With {.Val = JustificationValues.Center}),
                    New Run(
                        New RunProperties(New Bold(), New FontSize() With {.Val = "36"}),
                        New Text(TextBox1.Text.Trim())
                    )
                )
                body.Append(paraTitre)
                body.Append(New Paragraph(New Run(New Break()))) ' Espace sous le titre

                ' --- B. TABLEAU DES DONNÉES (SANS BORDURES) ---
                Dim maTable As New Table()
                Dim tableProps As New TableProperties(
                    New TableBorders(
                        New TopBorder() With {.Val = BorderValues.None},
                        New BottomBorder() With {.Val = BorderValues.None},
                        New LeftBorder() With {.Val = BorderValues.None},
                        New RightBorder() With {.Val = BorderValues.None},
                        New InsideHorizontalBorder() With {.Val = BorderValues.None},
                        New InsideVerticalBorder() With {.Val = BorderValues.None}
                    )
                )
                maTable.AppendChild(tableProps)
                body.Append(maTable)

                ' Exemple d'utilisation dans votre bouton de génération
                Dim sourcePropre As String = FormaterTexte(RichTextBox1.Text)

                ' Remplissage de toutes les lignes dans l'ordre
                AjouterUneLigneAuTableau(maTable, "Titre", TextBox2.Text)
                AjouterUneLigneAuTableau(maTable, "Nom", TextBox1.Text)
                AjouterUneLigneAuTableau(maTable, "Fonction", TextBox4.Text)
                AjouterUneLigneAuTableau(maTable, "Religieux", TextBox15.Text)
                AjouterUneLigneAuTableau(maTable, "Célébration", TextBox5.Text)
                AjouterUneLigneAuTableau(maTable, "Naissance", TextBox7.Text)
                AjouterUneLigneAuTableau(maTable, "Décès", TextBox9.Text)
                AjouterUneLigneAuTableau(maTable, "Autres Célébrations", TextBox13.Text)
                AjouterUneLigneAuTableau(maTable, "Autres Noms", TextBox18.Text)
                AjouterUneLigneAuTableau(maTable, "Vénérable", TextBox23.Text)
                AjouterUneLigneAuTableau(maTable, "Béatification", TextBox24.Text)
                AjouterUneLigneAuTableau(maTable, "Canonisation", TextBox25.Text)
                AjouterUneLigneAuTableau(maTable, "Titre Principal", TextBox26.Text)
                AjouterUneLigneAuTableau(maTable, "Patronage", TextBox28.Text)
                AjouterUneLigneAuTableau(maTable, "Lien", TextBox29.Text)
                AjouterUneLigneAuTableau(maTable, "Image (Nom)", TextBox33.Text)
                AjouterUneLigneAuTableau(maTable, "Biographie", TextBox31.Text)
                AjouterUneLigneAuTableau(maTable, "Source", sourcePropre & Environment.NewLine)

                ' --- C. ESPACE ET IMAGE ---
                body.Append(New Paragraph(New Run(New Break())))

                If File.Exists(zCheminImage) Then
                    Dim runPourImage As New Run()
                    body.Append(New Paragraph(runPourImage))
                    AjouterImageAuDoc(mainPart, zCheminImage, runPourImage)
                End If

                ' --- D. PIED DE PAGE (Généré le...) ---
                Dim dateHeure As String = Date.Now.ToString("dd/MM/yyyy HH:mm:ss")
                Dim paraFooter As New Paragraph(
                    New ParagraphProperties(New Justification() With {.Val = JustificationValues.Right}),
                    New Run(
                        New RunProperties(New Italic(), New FontSize() With {.Val = "18"}),
                        New Text("Prenommer - Généré le " & dateHeure)
                    )
                )
                body.Append(paraFooter)

                ' Sauvegarde finale
                mainPart.Document.Save()
            End Using

            ' 2. Juste avant le End Sub, après le "End Using"
            ToolStripStatusLabel1.ForeColor = System.Drawing.Color.DarkGreen
            ToolStripStatusLabel1.Text = "Fiche générée avec succès dans le dossier Téléchargements !"
            Cursor.Current = Cursors.Default

            cheminDuFichierDocx = Path.Combine(AppContext.BaseDirectory, "Téléchargements", TextBox1.Text.Trim() & ".docx")

            Try
                ' 1. On vérifie si le fichier existe vraiment sur le disque
                If File.Exists(cheminDuFichierDocx) Then

                    ' On utilise explorer.exe pour "propulser" le fichier vers Word
                    ' On entoure le chemin de guillemets triples pour gérer les espaces et parenthèses
                    Dim psi As New ProcessStartInfo With {
                        .FileName = "explorer.exe",
                        .Arguments = """" & cheminDuFichierDocx & """"
                    }

                    Process.Start(psi)

                Else
                    MessageBox.Show("Le fichier n'existe pas physiquement à cet endroit : " & vbCrLf & cheminDuFichierDocx)
                End If
            Catch ex As Exception
                MessageBox.Show("Erreur critique : " & ex.Message)
            End Try

        Catch ex As Exception
            ' On utilise "ex" (ou "exc", peu importe le nom choisi)
            ToolStripStatusLabel1.ForeColor = System.Drawing.Color.Red
            ToolStripStatusLabel1.Text = "Erreur : " & ex.Message

            ' Optionnel : si vous voulez quand même une alerte sonore ou visuelle forte
            ' Console.Beep() 
        End Try

    End Sub

    Private Sub AjouterImageAuDoc(mainPart As MainDocumentPart, cheminImage As String, parentElement As OpenXmlElement)
        ' 1. On crée un ID unique pour cette image pour éviter les conflits
        Dim relId As String = "ID" & Date.Now.Ticks.ToString().Substring(10)

        ' 2. On importe l'image dans les ressources du document
        Using stream As New FileStream(cheminImage, FileMode.Open)
            Dim imagePart As ImagePart = mainPart.AddImagePart(ImagePartType.Jpeg, relId)
            imagePart.FeedData(stream)
        End Using

        ' 3. On construit l'objet graphique (avec vos dimensions corrigées)
        Dim element As New Drawing(
        New DW.Inline(
            New DW.Extent() With {.Cx = 2000000L, .Cy = 2700000L},
            New DW.DocProperties() With {.Id = 1UI, .Name = "Photo"},
            New DW.NonVisualGraphicFrameDrawingProperties(New A.GraphicFrameLocks() With {.NoChangeAspect = True}),
            New A.Graphic(
                New A.GraphicData(
                    New PIC.Picture(
                        New PIC.NonVisualPictureProperties(
                            New PIC.NonVisualDrawingProperties() With {.Id = 2UI, .Name = "Img"},
                            New PIC.NonVisualPictureDrawingProperties()),
                        New PIC.BlipFill(
                            New A.Blip() With {.Embed = relId},
                            New A.Stretch(New A.FillRectangle())),
                        New PIC.ShapeProperties(
                            New A.Transform2D(
                                New A.Offset() With {.X = 0L, .Y = 0L},
                                New A.Extents() With {.Cx = 2000000L, .Cy = 2700000L}),
                            New A.PresetGeometry() With {.Preset = A.ShapeTypeValues.Rectangle}))
                ) With {.Uri = "http://schemas.openxmlformats.org/drawingml/2006/picture"}
            )
        )
    )

        ' 4. On l'attache au document
        parentElement.AppendChild(element)
    End Sub

    Private Function IsTreeOrList(ctrl As System.Windows.Forms.Control) As Boolean

        Return Not ((TypeOf ctrl IsNot TreeView) AndAlso (TypeOf ctrl IsNot ListView))

    End Function

    Private Sub InitialiserTextBoxes()

        Dim textBoxes As System.Windows.Forms.Control() = {
        TextBox1, TextBox2, TextBox4, TextBox5, TextBox7, TextBox9,
        TextBox13, TextBox15, TextBox18, TextBox23, TextBox24,
        TextBox25, TextBox26, TextBox28, TextBox29, TextBox31, TextBox33
    }

        For Each ctrl As System.Windows.Forms.Control In textBoxes
            Dim txt = TryCast(ctrl, TextBox)
            If txt IsNot Nothing Then
                AddHandler txt.Enter, AddressOf TextBox_Enter
                AddHandler txt.Leave, AddressOf TextBox_Leave
                AddHandler txt.Click, AddressOf TextBox_Click
            End If
        Next

    End Sub

    Private Sub TextBox_Enter(sender As Object, e As EventArgs)

        Dim tb As TextBox = TryCast(sender, TextBox)

        If tb IsNot Nothing Then
            tb.BackColor = System.Drawing.Color.LightGray
            tb.SelectAll() ' Sélectionne tout le texte
        End If

    End Sub

    Private Sub TextBox_Leave(sender As Object, e As EventArgs)

        Dim tb As TextBox = TryCast(sender, TextBox)

        If tb IsNot Nothing Then
            tb.BackColor = System.Drawing.Color.White
        End If

    End Sub

    Private Sub TextBox_Click(sender As Object, e As EventArgs)
        ' 1. On tente la conversion sécurisée
        Dim tb As TextBox = TryCast(sender, TextBox)

        ' 2. On vérifie TOUJOURS si TryCast a réussi (si tb n'est pas vide)
        If tb IsNot Nothing Then
            tb.Select() ' Place le curseur dans la zone
            tb.SelectionStart = tb.Text.Length ' Place le curseur à la fin du texte
        End If
    End Sub

    Private Sub AnnulerToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AnnulerToolStripMenuItem.Click
        TextBox31.Undo()
        TextBox31.Select()
        EnableOrDisableControls()
    End Sub

    Private Sub RétablirToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RétablirToolStripMenuItem.Click
        TextBox31.Redo()
        TextBox31.Select()
        EnableOrDisableControls()
    End Sub

    Private Sub EnableOrDisableControls()
        AnnulerToolStripMenuItem.Enabled = TextBox31.CanUndo
        RétablirToolStripMenuItem.Enabled = TextBox31.CanRedo
    End Sub

    Private Sub menuTraitement_Click(sender As Object, e As EventArgs)
        Dim f As New Traitement
        f.Show()
    End Sub

    ' Gestionnaire de l'événement Load du formulaire
    Private Sub Main_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try

            Application.DoEvents() ' Permet de s'assurer que le SplashScreen est bien dessiné
            Thread.Sleep(1000)

            ' 1. Définir le chemin du dossier Logs
            Dim logFolderPath As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs")

            ' 2. S'assurer que le dossier existe physiquement
            If Not Directory.Exists(logFolderPath) Then
                Directory.CreateDirectory(logFolderPath)
            End If

            ' 3. Définir le chemin du fichier de log
            Dim logFilePath As String = Path.Combine(logFolderPath, "log-.txt")

            ' 4. Initialiser Serilog
            Log.Logger = New LoggerConfiguration() _
                .MinimumLevel.Debug() _
                .WriteTo.File(logFilePath, rollingInterval:=RollingInterval.Day) _
                .CreateLogger()

            ' 5. Écrire le log de test
            Log.Information("Test : Initialisation réussie du dossier Logs.")

        Catch ex As Exception
            MessageBox.Show("Erreur lors de la création du log : " & ex.Message)
        End Try

        Try

            KeyPreview = True ' Important pour intercepter avant les contrôles enfants

            DoubleBuffered = True

            EstEnCoursDeChargement = True

            ' Pour le cacher sans changer sa propriété Visible
            btnGenererWord.Location = New System.Drawing.Point(-200, -200)

            ' Définition des raccourcis
            AddKeyAction(Keys.Up, Sub() ToolStripButton2.PerformClick())
            AddKeyAction(Keys.Down, Sub() ToolStripButton3.PerformClick())
            AddKeyAction(Keys.Right, Sub() TreeView1_KeyDown(TreeView1, New KeyEventArgs(Keys.Right)))
            AddKeyAction(Keys.Left, Sub() TreeView1_KeyDown(TreeView1, New KeyEventArgs(Keys.Left)))
            AddKeyAction(Keys.Delete, Sub() EffacerFichiersRecents(), ctrl:=True) ' Ctrl+Delete
            AddKeyAction(Keys.F5, Sub() RafraichirAffichage())

            AddHandler menuTraitement.Click, AddressOf menuTraitement_Click

            For Each ctrl As System.Windows.Forms.Control In {
    TextBox1, TextBox2, TextBox4, TextBox5, TextBox7, TextBox9,
    TextBox13, TextBox15, TextBox18, TextBox23, TextBox24,
    TextBox25, TextBox26, TextBox28, TextBox29, TextBox31, TextBox33
}
                If TypeOf ctrl Is TextBox Then
                    ctrl.BackColor = System.Drawing.Color.White
                End If
            Next

            RichTextBox1.BackColor = System.Drawing.Color.White

            EnableOrDisableControls()

            ' Cela écrit automatiquement la version de l'Assembly dans la barre de titre
            Text = "Prenommer - Version " & My.Application.Info.Version.ToString()

            PictureBox3.Visible = True

            InitialiserTextBoxes()

            'Associe la touche Échap au bouton Annuler
            CancelButton = btnAnnuler
            btnAnnuler.DialogResult = DialogResult.Cancel 'Optionnel mais utile en ShowDialog()

            Dim VérificationetsauvegardefichiersToolStripMenuItem As New ToolStripMenuItem With {
                .Name = "VérificationetsauvegardefichiersToolStripMenuItem",
                .Text = "Vérification et sauvegarde fichiers"
            }
            OutilsToolStripMenuItem.DropDownItems.Add(VérificationetsauvegardefichiersToolStripMenuItem)

            AddHandler VérificationetsauvegardefichiersToolStripMenuItem.Click, AddressOf VerifierFichier

            Dim root As String = Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments)

            Dim folder As String = IO.Path.Combine(root, "Prenommer_Logs")

            If Not Directory.Exists(folder) Then Directory.CreateDirectory(folder)

            ' On fixe la variable globale une fois pour toutes
            LogPath = IO.Path.Combine(folder, "logfile.txt")





            ' Configurer le HelpProvider
            Dim helpFilePath As String = IO.Path.Combine(AppContext.BaseDirectory, "Prenommer.chm")

            ' Vérifier que le fichier existe et l'assigner
            If File.Exists(helpFilePath) Then
                HelpProvider1.HelpNamespace = helpFilePath
            Else
                ' Message optionnel pour le débogage si le fichier est absent
                Debug.WriteLine("Fichier d'aide introuvable à : " & helpFilePath)
            End If



            'Configurer le HelpProvider
            ''Dim helpFilePath = IO.Path.Combine(
            ''AppContext.BaseDirectory,
            ''"Aide",
            ''"Prenommer.chm")

            ''If Not File.Exists(helpFilePath) Then
            ''MsgBox("Fichier d'aide introuvable.")
            ''Else
            ''hlpProviderMain.HelpNamespace = helpFilePath
            ''End If




            'Configuration du TreeView
            TreeView1.HideSelection = False ' Important pour que la sélection reste visible quand le contrôle perd le focus

            ToolStripMenuItem9.Visible = True
            ToolStripMenuItem9.Enabled = True

            'Définir le texte du ToolTip
            ToolTipVersion.SetToolTip(StatusStrip1, $"Version {GetAppVersion()}")

            'Initialisation nécessaire si vous utilisez WithEvents

            'Configurez les propriétés de LabelNotification
            ConfigureLabelNotification()

            'Assurez-vous que le TreeView est complètement chargé avant de sélectionner un nœud
            TreeView1.ExpandAll()

            'Associer les événements (si cela n'est pas déjà fait dans le concepteur)
            AddHandler TextBox5.LostFocus, AddressOf TextBox5_LostFocus

            'Gestion des exceptions non gérées
            AddHandler Application.ThreadException, AddressOf GlobalUIExceptionHandler
            AddHandler AppDomain.CurrentDomain.UnhandledException, AddressOf GlobalDomainExceptionHandler

            ' --- CORRECTION FINALE 2026 (Terrain Neutre) ---
            ' 1. Définir le dossier dans Documents Publics (Accessible à TOUS sans erreur)
            Dim logDirectory As String = IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments), "Prenommer")

            ' 2. Créer le dossier s'il n'existe pas
            If Not Directory.Exists(logDirectory) Then
                Directory.CreateDirectory(logDirectory)
            End If

            ' 3. Définir le chemin du fichier log
            Dim logFilePath As String = IO.Path.Combine(logDirectory, "logfile.txt")

            ' 4. Créer le fichier s'il n'existe pas
            If Not File.Exists(logFilePath) Then
                File.Create(logFilePath).Dispose()
            End If

            Try
                'Initialisez un StringBuilder pour le contenu Markdown
                Dim markdownContent As New StringBuilder()

                Dim markdownImage = GetImageMarkdown("TextBox1.Text")
                markdownContent.AppendLine($"- **Représentation** : {markdownImage}")

                'Obtenez le chemin du répertoire de ressources relatif à l'emplacement de l'exécutable
                logDirectory = IO.Path.Combine(AppContext.BaseDirectory, "Logs")

                'Vérifiez si le répertoire existe, sinon créez-le.
                If Not Directory.Exists(logDirectory) Then
                    Directory.CreateDirectory(logDirectory)
                End If

                'Définissez le chemin complet du fichier journal.
                logFilePath = IO.Path.Combine(logDirectory, "logfile.txt")

                'Vérifiez si le fichier journal existe, sinon créez-le et écrivez les informations initiales.
                If Not File.Exists(logFilePath) Then
                    Using fs As FileStream = File.Create(logFilePath)
                        ' Vous pouvez éventuellement effectuer d'autres opérations sur le flux ici si nécessaire.
                        Using writer As New StreamWriter(fs)
                            writer.WriteLine($"Date : {Date.Now}")
                            writer.WriteLine("Application started.")
                        End Using
                    End Using
                End If

            Catch ex As Exception
                'Affichez les détails de l'erreur.
                CustomLogger.Log("Exception caught: " & ex.Message & " Stack Trace: " & ex.StackTrace)
                MessageBox.Show($"Erreur lors de la création du fichier : {ex.Message}")
            End Try

            TracingTest("logFilePath")

            'Placez ce code dans la méthode Main() de votre application.
            AddHandler AppDomain.CurrentDomain.FirstChanceException, Sub(exceptionSender, exceptionEventArgs)
                                                                         If Not inExceptionHandling Then
                                                                             Try
                                                                                 inExceptionHandling = True
                                                                                 Dim ex As Exception = exceptionEventArgs.Exception
                                                                                 If Not (TypeOf ex Is FileNotFoundException AndAlso ex.Message.Contains("System.XmlSerializers")) Then
                                                                                     Dim msg As New StringBuilder()
                                                                                     msg.AppendLine("Date : " & Date.UtcNow)
                                                                                     msg.AppendLine(ex.GetType().FullName)
                                                                                     msg.AppendLine(ex.Message)
                                                                                     msg.AppendLine(ex.StackTrace)
                                                                                     msg.AppendLine()

                                                                                     Dim desktopPath As String = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
                                                                                     If String.IsNullOrWhiteSpace(desktopPath) Then
                                                                                         Throw New InvalidOperationException("Impossible d'obtenir le chemin du bureau. Vérifiez les permissions et l'environnement Windows.")
                                                                                     End If

                                                                                     ' Le dossier de l'application est toujours disponible
                                                                                     Dim directoryPath As String = AppContext.BaseDirectory

                                                                                     Try

                                                                                         ' --- CORRECTION 2026 POUR APPDATA ---
                                                                                         ' 1. Définir le dossier dans AppData/Local/Prenommer
                                                                                         logDirectory = IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Prenommer")

                                                                                         ' 2. Créer le dossier s'il n'existe pas
                                                                                         If Not Directory.Exists(logDirectory) Then
                                                                                             Directory.CreateDirectory(logDirectory)
                                                                                         End If

                                                                                         ' 3. Définir le chemin du fichier log
                                                                                         logFilePath = IO.Path.Combine(logDirectory, "logfile.txt")

                                                                                         ' 4. Créer le fichier s'il n'existe pas (Windows acceptera ici sans erreur)
                                                                                         If Not File.Exists(logFilePath) Then
                                                                                             File.Create(logFilePath).Dispose()
                                                                                         End If

                                                                                     Catch excep As Exception
                                                                                         'Affichez les détails de l'erreur.
                                                                                         MessageBox.Show($"Erreur lors de la création du fichier : {excep.Message}")
                                                                                     End Try

                                                                                     Try
                                                                                         File.AppendAllText(logFilePath, msg.ToString())
                                                                                     Catch exc As Exception
                                                                                         MessageBox.Show("Échec de l'écriture dans le fichier journal : " & exc.ToString())
                                                                                     End Try

                                                                                 End If
                                                                             Finally
                                                                                 inExceptionHandling = False
                                                                             End Try
                                                                         End If
                                                                     End Sub

            Icon = beos

            Dim path As String = IO.Path.Combine(AppContext.BaseDirectory, "Librairies")
            If Not Directory.Exists(path) Then
                Directory.CreateDirectory(path)
            End If

            Dim chemin As String = IO.Path.Combine(AppContext.BaseDirectory, "Xml")
            If Not Directory.Exists(chemin) Then
                Directory.CreateDirectory(chemin)
            End If

            Dim Helpfile As String = IO.Path.Combine(AppContext.BaseDirectory, "Aide")
            If Not Directory.Exists(Helpfile) Then
                Directory.CreateDirectory(Helpfile)
            End If

            Dim records As String = IO.Path.Combine(AppContext.BaseDirectory, "Archives")
            If Not Directory.Exists(records) Then
                Directory.CreateDirectory(records)
            End If

            'Appeler la méthode pour initialiser le menu des fichiers récents
            InitializeForm()

            'Configurer le menu "Fichiers récents" au lancement de l'application.
            SetupRecentFilesMenu()

            'Appel de la fonction pour les opérations sur le registre.
            RegistryFunction()

            'Initialiser FichiersRecentsMenuItem.
            FichiersRecentsMenuItem = New ToolStripMenuItem("Fichiers récents")

            'Vérifier si la collection RecentFiles est initialisée
            If My.Settings.RecentFiles Is Nothing Then
                My.Settings.RecentFiles = New StringCollection()
            End If

            ToolStripStatusLabel1.Text = "" : ToolStripStatusLabel4.Text = "" : ToolStripStatusLabel7.Text = ""
            TreeView1.Hide()
            TreeView1.DrawMode = TreeViewDrawMode.OwnerDrawText

            Try
                ' 📍 Récupère le dossier où se trouve l'exécutable
                Dim exeDir As String = AppContext.BaseDirectory

                ' 📍 Définit le chemin du dossier "Aide"
                Dim aideDir As String = IO.Path.Combine(exeDir, "Aide")

                ' 📍 Crée le dossier s'il n'existe pas
                Directory.CreateDirectory(aideDir)

            Catch ex As Exception
                Console.WriteLine("Erreur : " & ex.Message)
            End Try

            Dim tempPath As String = IO.Path.Combine(AppContext.BaseDirectory, "Temp")
            If Not Computer.FileSystem.DirectoryExists(tempPath) Then
                Computer.FileSystem.CreateDirectory(tempPath)
            End If

            Dim pathway As String = IO.Path.Combine(AppContext.BaseDirectory, "Images")
            If Not Directory.Exists(pathway) Then
                'Le dossier "Images" n'existe pas, demander à l'utilisateur s'il doit être recréé
                Dim msgBoxResult = MsgBox("Le dossier Images n'existe pas. Voulez-vous le recréer ?", vbYesNo, "Prenommer")
                If msgBoxResult = MsgBoxResult.Yes Then
                    Try
                        Directory.CreateDirectory(pathway)
                        MsgBox("Le dossier Images a été créé avec succès.", vbInformation, "Prenommer")
                    Catch ex As Exception
                        MsgBox("Erreur lors de la création du dossier Images : " & ex.Message, vbExclamation, "Erreur")
                    End Try
                End If
            End If

            ListView1.BeginUpdate()
            If Not Computer.FileSystem.FileExists(path) Then
                For Each fileName As String In Directory.GetFiles(path)
                    ImageList1.Images.Add(Icon.ExtractAssociatedIcon(fileName))
                    If IO.Path.GetExtension(fileName) = ".librairie" Then
                        Dim listViewItem = ListView1.Items.Add(IO.Path.GetFileName(fileName), 0)
                        ListView1.Refresh()
                    End If
                Next
            End If
            ListView1.EndUpdate()

            Dim resultat As String
            ToolStripComboBox1.Items.Clear()

            ' 1. On prépare le chemin proprement avec IO.Path.Combine (pour éviter les erreurs de "\" )
            Dim dossierXml As String = IO.Path.Combine(AppContext.BaseDirectory, "Xml")

            ' 2. On récupère les fichiers en précisant explicitement l'option de recherche
            Dim fileNames As ReadOnlyCollection(Of String) =
    Computer.FileSystem.GetFiles(
        dossierXml,
        FileIO.SearchOption.SearchTopLevelOnly,
        "*.xml") ' J'ai mis *.xml, mais vous pouvez laisser *.* si besoin

            For Each fileName As String In fileNames
                resultat = IO.Path.GetFileName(fileName)
                ToolStripComboBox1.Items.Add(resultat)
                ListBox1.Items.Add(resultat)
            Next

            ToolStripStatusLabel1.Text = ListView1.Items.Count & " librairies chargées"
            ToolStripStatusLabel3.Text = "Aucun fichier sélectionné"
            ToolStripStatusLabel5.Text = ""

            ToolStripStatusLabel3.Image = If(ToolStripStatusLabel3.Text = "Aucun fichier sélectionné", DocumentError_16x, DocumentOK_16x)

            ComboBox1.Items.AddRange(New Object() {"Bienheureuse ", "Bienheureuses ", "Bienheureux ", "Fête mariale ", "Fête religieuse ", "Saint ", "Sainte ", "Saintes ", "Saints ", "Sanctuaire marial ", "Servante de Dieu ", "Servantes de Dieu ", "Servants de Dieu ", "Serviteur de Dieu ", "Serviteurs de Dieu ", "Témoin de la foi ", "Vénérable ", "Vénérables "})
            ComboBox2.Items.AddRange(New Object() {"A.A. | Assomptionnistes (Congrégation des Augustins de l'Assomption)", "B. | Barnabites (Clercs réguliers de Saint-Paul)", "Brig. | Brigittin(e)s (Frères et Sœurs du Saint-Sauveur et de Sainte Brigitte)", "C.I.C.M | Scheutistes (Congrégation du Cœur Immaculé de Marie)", "C.J.M | Eudistes (Congrégation de Jésus et Marie)", "Clar. | Clarisses", "C.M. | Lazaristes (Congrégation de la Mission)", "C.M.F. | Missionnaires Clarétains", "C.P. | Passionistes (Congrégation de la Passion de Jésus-Christ)", "C.Ss.R. | Rédemptoristes ou Liguoriens (Congrégation du Très Saint Rédempteur)", "F.C. | Fils de la charité", "F.D.M. | Frères de Notre-Dame de Miséricorde", "F.d.S. | Filles de la Sagesse de Saint-Laurent-sur-Sèvre", "F.E.C. / F.S.C. | Lasalliens (Frères des Écoles Chrétiennes)", "F.M.M. | Franciscaines Missionnaires de Marie (de Rome)", "F.M.S. | Frères Maristes (Petits Frères de Marie)", "I.C.M. | Missionnaires du Cœur Immaculé de Marie", "L.S.N.S. | Apostolines du Très Saint-Sacrement (Dames de Sainte-Julienne)", "M.Afr. | Pères Blancs (Société des Missionnaires d'Afrique)", "M.R. | Société de Marie Réparatrice", "M.S.C. | Missionnaires du Sacré-Cœur de Jésus", "M.S.F. | Missionnaires de la Sainte-Famille", "O.Bas. | Basiliens", "O.C. | Grands carmes (Carmes de l’Antique Observance, Carmélites de la Primitive Observance)", "O.Cart. | Chartreux, chartreuses (ou chartreusines)", "O.C.D. | Carmes Déchaux, carmélites déchaussées", "O.Cist. | Cisterciens, cisterciennes", "O.C.S.O. | Trappistes, trappistines (Ordre Cistercien de la Stricte Observance)", "O.D.V. | Visitandines (Ordre de la Visitation)", "O.F.M. | Franciscain(e)s (sauf clarisses) (Ordre des Frères Mineurs)", "O.F.M.Conv. | Franciscains conventuels (Ordre des Frères Mineurs conventuels)", "O.F.M.Cap. | Capucins (Frères Mineurs Capucins)", "O.H. | Ordre Hospitalier de Saint-Jean de Dieu (Frères de Saint Jean de Dieu)", "O. de M. | Mercédaires (Ordre de Notre-Dame de la Miséricorde)", "O.M.I. | Missionnaires Oblats de Marie Immaculée", "O.M. | Minimes (Ordre des Minimes)", "O.P. | Dominicains, Frères Prêcheurs (Ordre de Prédicateurs)", "O.Praem. | Prémontrés (Chanoines Réguliers de Prémontré)", "Orat. | Oratoriens (Confédération de l’Oratoire de Saint-Philippe Néri)", "O.S.A. | Augustin(e)s (Ordre de Saint-Augustin ou des Augustins)", "O.S.B. | Bénédictin(e)s (Ordre de Saint-Benoît)", "O.S.B.Cam. | Camaldules (Congrégation Bénédictine des Moines-ermites Camaldules)", "O.S.B.Cél. | Célestins (Congrégation Bénédictine des Célestins)", "O.S.B.Sil. | Silvestrins (Congrégation Bénédictine des Silvestrins)", "O.S.B.Val. | Vallombrosans (Congrégation Bénédictine de Vallombreuse)", "O.S.B.Hum. | Humiliés (Congrégation Bénédictine de l’Humiliation)", "O.S.B.Mont | Montevirginiens (Congrégation Bénédictine de Monte Virgine)", "O.S.B.Oliv. | Olivétains (Congrégation Bénédictine de Monte Oliveto)", "O.S.M. | Servites (Ordre des Serviteurs de Marie)", "O.SS.T. | Trinitaires (Ordre de la Très-Sainte-Trinité)", "Paul. | Paulistes (Ordre de Saint-Paul l’Ermite)", "P.F.J. | Petits Frères de Jésus du Père de Foucauld", "P.I.M.E. | Institut pontifical pour les missions étrangères", "P.S.S. | Sulpiciens (Prêtres de Saint-Sulpice)", "R.S.C.J. | Religieuses du Sacré-Cœur de Jésus (Société du Sacré-Cœur de Jésus)", "Sal. / S.D.B. | Salésiens (Congrégation des Salésiens de Don Bosco)", "S.C. | Crucistes (Congrégation de la Sainte-Croix)", "S.C.J. | Prêtres du Sacré-Cœur de Jésus", "S.D.S. | Salvatoriens (Société du Divin Sauveur)", "S.G. | Frères de Saint-Gabriel (Frères de l'Instruction Chrétienne de Saint-Gabriel)", "S.P. | Piaristes (Congrégation des écoles pies)", "S.J. ou d.C.d.G. | Jésuites (Compagnie de Jésus)", "S.M. | Pères Maristes (Société de Marie)", "S.M.A. | Société des Missions Africaines", "S.M.M. | Missionnaires Montfortains", "SS.CC. | Congrégation des Sacrés-Cœurs de Jésus et de Marie ou Pères et religieuses du Sacré-Cœur de Picpus (Picpuciens)", "S.U.S.C. | Religieuses de la Sainte-Union des Sacrés-Cœurs", "Urs. | Ursulines (Ordre de Sainte-Ursule)"})
            DateTimePicker1.CustomFormat = "d MMMM"
            DateTimePicker1.Value = Now()
            TextBox5.Text = ""

            For Each txt In {TextBox1, TextBox2, TextBox4, TextBox5, TextBox7, TextBox9, TextBox13, TextBox15, TextBox18, TextBox23, TextBox24, TextBox25, TextBox26, TextBox28, TextBox29, TextBox31, TextBox33}
                txt.ReadOnly = True
            Next
            RichTextBox1.ReadOnly = True

            lit = 0 : modifié = 0 : sauvé = 0 : ajouté = 0 : supprimé = 0
            ListeToolStripMenuItem.Enabled = False : ModifierToolStripMenuItem1.Enabled = False : NouvelleficheToolStripMenuItem.Enabled = False : SupprimerToolStripMenuItem.Enabled = False
            NouveauToolStripButton.Enabled = False : EnregistrerToolStripButton.Enabled = False : ListeToolStripBouton.Enabled = False : ToolStripButton5.Enabled = False
            ComboBox1.Enabled = False : ComboBox2.Enabled = False : DateTimePicker1.Enabled = False : GenererunfichierdocxToolStripMenuItem.Enabled = True : btnAnnuler.Enabled = False
            ComboBox2.DrawMode = DrawMode.OwnerDrawFixed

            Dim dossierLibrairies As String = IO.Path.Combine(AppContext.BaseDirectory, "Librairies")

            If Not Directory.Exists(dossierLibrairies) Then
                Directory.CreateDirectory(dossierLibrairies)
            End If

            Dim numbers As Long
            Dim di As New DirectoryInfo(IO.Path.Combine(AppContext.BaseDirectory, "Librairies"))
            Dim fiArr As FileInfo() = di.GetFiles()
            Dim fri As FileInfo
            For Each fri In fiArr
                numbers = CLng(numbers + (fri.Length / 3188))
            Next fri
            ToolStripStatusLabel6.Text = $"Affichage du nombre total d'enregistrements : {numbers}"

            'Appeler la fonction pour récupérer le rôle de l'utilisateur
            Dim userRole As String = GetCurrentUserRole()

            'Afficher ou masquer le menu en fonction du rôle de l'utilisateur
            'menuTraitement.Visible = userRole = "Admin"
            menuTraitement.Visible = True

        Catch exc As FileNotFoundException
            'Le fichier spécifié est introuvable
            UpdateLabelNotification($"Le fichier n'a pas été trouvé : '{exc.Message}'")
        Catch exc As DirectoryNotFoundException
            'Le répertoire spécifié est introuvable
            'UpdateLabelNotification($"Le répertoire n'a pas été trouvé : '{exc.Message}'")
            UpdateLabelNotification($"Le répertoire n'a pas été trouvé : {exc.Message}")
        Catch exc As IOException
            'Error d'entrée/sortie
            UpdateLabelNotification($"Erreur d'entrée/sortie : '{exc.Message}'")
        Catch exc As Exception
            'Logguer l'exception pour le débogage
            CustomLogger.Log("Exception caught: " & exc.Message & " Stack Trace: " & exc.StackTrace)
            'Afficher un message générique pour l'utilisateur
            UpdateLabelNotification("Une erreur s'est produite. Veuillez contacter le support technique.")
        Finally
            'Mise à jour du Label dynamique
            UpdateLabelNotification(MESSAGE_PROCESS_COMPLETED)
        End Try
    End Sub

    <STAThread()>
    Public Shared Sub ExecuterMain()  'Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New Main)
    End Sub

    Private Sub Main_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown

        EstEnCoursDeChargement = False

        Refresh()
        ' On lance la vérification dans une procédure séparée pour ne pas encombrer le démarrage
        VerifierMiseAJour()

    End Sub

    Private Sub VerifierMiseAJour()
        ' --- CONFIGURATION ---
        ' Remplacez par votre VRAIE URL Raw de GitHub
        Dim urlGithub As String = "https://raw.githubusercontent.com/prenommer/Prenommer_Updates/refs/heads/main/version.txt"

        Try
            ' On utilise WebClient pour lire le fichier sur Internet
            Using client As New WebClient()
                ' On télécharge la chaîne de caractères (ex: "3.8.0.0")
                Dim versionServeurRaw As String = client.DownloadString(urlGithub)

                ' --- VOTRE LIGNE (Nettoyée pour éviter l'erreur de longueur) ---
                Dim vServeur As New System.Version(versionServeurRaw.Trim())

                ' On récupère la version locale de l'application
                Dim vLocale As System.Version = My.Application.Info.Version

                If vServeur > vLocale Then
                    MessageBox.Show("Une mise à jour est disponible !" & vbCrLf &
                                "Version actuelle : " & vLocale.ToString() & vbCrLf &
                                "Nouvelle version : " & vServeur.ToString(),
                                "Mise à jour", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    ' Optionnel : ne rien afficher si c'est à jour pour ne pas déranger l'utilisateur
                    ' MessageBox.Show("Logiciel à jour.")
                End If
            End Using

        Catch ex As Exception
            ' Si pas d'internet ou erreur URL, on échoue silencieusement ou on avertit
            MessageBox.Show("Impossible de vérifier les mises à jour : " & ex.Message)
        End Try
    End Sub

    Private Async Function DownloadFileFromURL(url As String, destination As String) As Task(Of Boolean)
        ' Utilisation de HttpClient (plus moderne que WebClient)
        Using client As New HttpClient()
            Try
                ' On récupère les données de l'URL
                Dim response As HttpResponseMessage = Await client.GetAsync(url)

                ' On vérifie si le serveur a bien répondu (Code 200 OK)
                If response.IsSuccessStatusCode Then
                    ' On lit le contenu sous forme de tableau de bytes
                    Dim content As Byte() = Await response.Content.ReadAsByteArrayAsync()

                    ' On écrit le fichier sur le disque
                    File.WriteAllBytes(destination, content)
                    Return True
                Else
                    Return False
                End If
            Catch ex As Exception
                ' On peut loguer l'erreur ici si besoin
                Debug.WriteLine("Erreur de téléchargement : " & ex.Message)
                Return False
            End Try
        End Using
    End Function

    Public Sub SelectNodeByText(nodeText As String)
        TreeView1.SelectedNode = Nothing 'Désélectionne tout

        Dim nodeToSelect = FindNodeByText(TreeView1.Nodes, nodeText)

        If nodeToSelect IsNot Nothing Then
            TreeView1.SelectedNode = nodeToSelect
            nodeToSelect.EnsureVisible()
            TreeView1.Focus()

            '🔥 Forcer la mise en surbrillance manuellement
            nodeToSelect.BackColor = System.Drawing.Color.Yellow

        Else
            MessageBox.Show("Nœud non trouvé : " & nodeText)
        End If
    End Sub

    Public Shared ReadOnly Property AppVersion As String
        Get
            Dim version As String = $"{VERSION_MAJOR}.{VERSION_MINOR}.{VERSION_PATCH}.{VERSION_BUILD}"
            If Not String.IsNullOrEmpty(VERSION_RC) Then
                version &= $"-{VERSION_RC}"
            End If

            Return version
        End Get
    End Property

    Public Property FolderBrowserImport As Object
    Public Property NewNode As TreeNode
    Public Property sb As Object

    Private Sub ConfigureLabelNotification()
        'Assurez-vous que LabelNotification existe
        If LabelNotification IsNot Nothing Then
            LabelNotification.Text = ""
            LabelNotification.Visible = False
            LabelNotification.ForeColor = System.Drawing.Color.Red
            LabelNotification.Font = New System.Drawing.Font(LabelNotification.Font.FontFamily, LabelNotification.Font.Size)
        End If
    End Sub

    Private Sub UpdateLabelNotification(message As String)
        If LabelNotification IsNot Nothing Then
            LabelNotification.Text = message
            LabelNotification.Visible = True
        Else
            MessageBox.Show("LabelNotification n'existe pas sur le formulaire.")
        End If
    End Sub

    'Gestionnaire d'exception global adapté
    Private Sub GlobalExceptionHandler(sender As Object, e As ThreadExceptionEventArgs)
        Dim ex As Exception = e.Exception
        CustomLogger.Log("Unhandled UI Exception: " & ex.Message & vbCrLf & ex.StackTrace)
    End Sub

    Private Sub InitializeForm()
        'Initialiser FichiersRecentsMenuItem
        FichiersRecentsMenuItem = New ToolStripMenuItem("Fichiers récents")

        'Ajouter les éléments au menu
        FichiersRecentsMenuItem.DropDownItems.Add(New ToolStripSeparator())

        ' Ajouter Effacer fichiers récents
        Dim EffacerFichiersRecentsMenuItem As New ToolStripMenuItem("Effacer fichiers récents")
        AddHandler EffacerFichiersRecentsMenuItem.Click, AddressOf EffacerFichiersRecentsMenuItem_Click
        EffacerFichiersRecentsMenuItem.Name = "EffacerFichiersRecentsMenuItem"
        FichiersRecentsMenuItem.DropDownItems.Add(EffacerFichiersRecentsMenuItem)

        'Associe l'événement Click des boutons
    End Sub

    Public Function GetCurrentUserRole() As String

        'Récupérer le nom d'utilisateur actuel
        Dim currentUser As String = GetUserName()

        'Vérifier si l'utilisateur actuel est l'administrateur
        If currentUser.ToLower() = "admin" Then
            Return "Admin"
        Else
            'Si ce n'est pas l'administrateur, retourner un rôle par défaut
            Return "DefaultRole"
        End If

    End Function

    Private Sub ÀproposdeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ÀproposdeToolStripMenuItem.Click

        Dim number As Integer = 4
        Select Case number
            Case 1

            Case 2

            Case 3

            Case Else

                Dim message As String = "LIBRAIRIE DES SAINTS" & vbCrLf &
                                "----------------------------" & vbCrLf &
                                "Un sanctuaire numérique dédié à la vie des Saints et des Martyrs." & vbCrLf & vbCrLf &
                                "Développé avec soin par Claude (2027)."
                MsgBox(message, MsgBoxStyle.Information, "À propos")

                Dim oForm As About
                oForm = New About()
                oForm.Show()
        End Select

    End Sub

    Private Sub RaccourcisClavierToolStripMenuParamètres_Click(sender As Object, e As EventArgs)

        MessageBox.Show("Gestionnaire des raccourcis clavier ouvert.")

    End Sub

    Private Sub QuitterToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles QuitterToolStripMenuItem.Click

        Close() ' NE SURTOUT RIEN METTRE D'AUTRE ICI

    End Sub

    'Gestionnaire de l'événement FormClosing du formulaire
    Private Sub Main_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        ' Si on est en train de mettre à jour, on ferme DIRECTEMENT sans question
        If isUpdating Then Return

        ' --- 1. SÉCURITÉ ANTI-DOUBLON ---
        If isFormClosing Then Return
        If (Date.Now - _dernierClicQuitter).TotalMilliseconds < 800 Then
            e.Cancel = True
            Return
        End If
        _dernierClicQuitter = Date.Now

        ' Si on est en train de mettre à jour, on ne pose pas de question
        If estEnTrainDeMettreAJour Then
            Return ' On laisse fermer normalement
        End If

        ' --- 2. LA QUESTION PRINCIPALE ---
        If MessageBox.Show("Voulez-vous vraiment quitter l'application ?", "Fermeture", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            e.Cancel = True
            _dernierClicQuitter = Date.MinValue
            Return ' On sort car l'utilisateur veut rester
        End If

        ' --- SI ON EST ICI, ON FERME ! ---
        isFormClosing = True

        ' --- 3. BLOC PRESSE-PAPIERS ---
        Try
            If MessageBox.Show("Voulez-vous effacer le texte du Presse-papiers ?", "Sécurité", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                ' Vider le presse-papiers de manière native Win32 (sans passer par .NET COM / DataObject)
                If OpenClipboard(Handle) Then
                    EmptyClipboard()
                    CloseClipboard()
                End If
            End If
        Catch ex As Exception
            Debug.WriteLine("Erreur Presse-papiers : " & ex.Message)
        End Try

        ' --- 4. BLOC FICHIERS TEMPORAIRES ---
        Try
            Dim pathTemp As String = Path.Combine(AppContext.BaseDirectory, "Temp")
            If Directory.Exists(pathTemp) Then
                ' On vérifie s'il y a des fichiers à l'intérieur avant de poser la question
                If Directory.GetFiles(pathTemp).Length > 0 Then
                    Dim msgTemp = "Voulez-vous supprimer les fichiers temporaires ?" & vbCrLf & "(Utile pour récupérer des librairies en cas de souci)"
                    If MessageBox.Show(msgTemp, "Nettoyage", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
                        For Each f In Directory.GetFiles(pathTemp)
                            File.Delete(f)
                        Next
                    End If
                End If
            End If
        Catch ex As Exception
            Debug.WriteLine("Erreur Dossier Temp : " & ex.Message)
        End Try

        ' --- 5. FINITIONS (LOGS, SETTINGS) ---
        Try
            ' Sauvegarde des paramètres de l'application
            My.Settings.Save()

            ' Enregistre uniquement le démarrage ici
            EcrireLog("Démarrage de l'application Prenommer.")

        Catch ex As Exception
            Debug.WriteLine("Erreur au démarrage : " & ex.Message)
        End Try

        ' Windows ferme maintenant le formulaire tout seul.
    End Sub

    Public Sub CleanupResources()

        For Each process As Process In Process.GetProcessesByName("WINWORD")
            Try
                process.Kill() 'Tuer le processus Word
            Catch ex As Exception
                MsgBox($"Impossible de fermer le processus Word : {ex.Message}")
            End Try
        Next

    End Sub

    Private Sub CréerunfichierToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CréerunfichierToolStripMenuItem.Click

        Dim oForm As Create
        oForm = New Create()

        InitializeEvents()
        ListView1.SelectedItems.Clear()
        ToolStripStatusLabel3.Text = "Aucun fichier sélectionné"
        ToolStripStatusLabel3.Image = DocumentError_16x

        oForm.Owner = Me
        oForm.Show()

    End Sub

    Public Sub ReplaceFile(FileToMoveAndDelete As String, FileToReplace As String, BackupOfFileToReplace As String)

        'Remplacer le fichier.
        File.Replace(FileToMoveAndDelete, FileToReplace, BackupOfFileToReplace, False)

    End Sub

    Public Sub ListView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListView1.SelectedIndexChanged

        ' --- SÉCURITÉ CHARGEMENT INITIAL ---
        ' Si l'application est en train de démarrer, on ignore les changements de sélection
        If EstEnCoursDeChargement Then Exit Sub
        ' ------------------------------------

        ' 1. Sécurisation de l'expéditeur (sender) comme vu précédemment
        Dim lv As ListView = TryCast(sender, ListView)
        If lv Is Nothing Then Exit Sub

        ' 2. Gestion du mode création de fiche (votre code d'origine)
        If EnCreationFiche Then
            If IndexFicheEnCours >= 0 AndAlso IndexFicheEnCours < lv.Items.Count Then
                IsRestoringSelection = True
                lv.SelectedIndices.Clear()
                lv.Items(IndexFicheEnCours).Selected = True
                lv.Select()
                IsRestoringSelection = False
            End If
            Exit Sub
        End If

        ' 3. BLOCAGE SÉCURITÉ : Si aucun élément n'est sélectionné, on arrête tout proprement
        If lv.SelectedItems.Count = 0 Then Exit Sub

        ' 4. Initialisation des variables d'état
        lit = 1 : modifié = 0 : sauvé = 0 : ajouté = 0 : supprimé = 0

        ' Gestion des menus (Interface)
        ListeToolStripMenuItem.Enabled = True
        ModifierToolStripMenuItem1.Enabled = False
        NouvelleficheToolStripMenuItem.Enabled = False
        SupprimerToolStripMenuItem.Enabled = False

        NouveauToolStripButton.Enabled = False
        EnregistrerToolStripButton.Enabled = False
        ListeToolStripBouton.Enabled = True
        ToolStripButton5.Enabled = False

        ' 5. Récupération propre du nom de fichier sélectionné
        Dim fichierSelectionne As String = lv.SelectedItems(0).Text
        EXTListem = Path.GetFileName(fichierSelectionne)
        Listem = Path.GetFileNameWithoutExtension(fichierSelectionne)

        ' 6. Processus de création du fichier temporaire (Corrigé et sécurisé)
        Dim basePath As String = Path.Combine(AppContext.BaseDirectory, "Temp")

        ' On s'assure que le dossier Temp existe pour éviter un plantage
        If Not Directory.Exists(basePath) Then Directory.CreateDirectory(basePath)

        Dim destinationPath As String
        Do
            Dim uniqueId As String = Guid.NewGuid().ToString("N")
            ' Correction ici : on combine directement basePath avec le nom du fichier
            destinationPath = Path.Combine(basePath, $"{uniqueId}-{Listem}.tmp")
        Loop While File.Exists(destinationPath)

        Dim sourcePath As String = Path.Combine(AppContext.BaseDirectory, "Librairies", EXTListem)

        Try
            Computer.FileSystem.CopyFile(sourcePath, destinationPath, UIOption.OnlyErrorDialogs, UICancelOption.DoNothing)
        Catch ex As Exception
            MessageBox.Show("Erreur lors de la création du fichier temporaire : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub ' On arrête si la copie échoue
        End Try

        ' 7. Mise à jour de l'interface (Plus besoin du Substring risqué !)
        ToolStripStatusLabel3.Text = $"{fichierSelectionne} : Fichier ouvert"
        ToolStripStatusLabel3.Image = DocumentOK_16x

        ' 8. Vérification si le fichier est déjà ouvert par un autre processus
        Dim sFichier As String = sourcePath ' C'est le même chemin que sourcePath !
        Try
            Using FS As FileStream = File.Open(sFichier, FileMode.Open, FileAccess.Read, FileShare.None)
                ' Le bloc 'Using' ferme et libère automatiquement le fichier dès qu'on en sort
            End Using
        Catch ex As IOException
            MsgBox($"""{EXTListem}"" est déjà ouvert par une autre instance ou un autre programme." & Environment.NewLine & ex.Message, MsgBoxStyle.Critical)
        Catch ex As Exception
            MessageBox.Show("Erreur inconnue lors du test d'ouverture : " & ex.Message)
        End Try

        ' 9. Nettoyage et initialisation des contrôles visuels
        ListBox2.Items.Clear()
        TreeView1.Nodes.Clear()
        TreeView1.Enabled = True

        ' C'est ici que l'on intègre la recherche automatique dans le TreeView !
        ' On cherche le nom de la librairie (sans l'extension) dans le TreeView
        If TreeView1.Nodes.Count > 0 Then
            Dim foundNode As TreeNode = FindNodeByText(TreeView1.Nodes, Listem)
            If foundNode IsNot Nothing Then
                TreeView1.SelectedNode = foundNode
                TreeView1.Focus()
            End If
        End If

        InitializeEvents()

        ToolStripTextBox1.Text = ""
        ListeToolStripMenuItem.Enabled = True
        ListeToolStripBouton.Enabled = True

    End Sub

    Private Sub SupprToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SupprToolStripMenuItem.Click

        Try

            ' 1. On vérifie d'abord si RIEN n'est sélectionné
            If ListView1.SelectedItems.Count = 0 Then
                MessageBox.Show("Vous devez sélectionner un élément pour pouvoir le supprimer !",
                    "Action impossible",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation)
                Exit Sub ' On arrête tout ici
            End If

            ' 2. Si on arrive ici, c'est qu'il y a forcément une sélection
            ' Pas besoin de "Else" ou de "ElseIf", le code continue naturellement
            Var1 = ListView1.SelectedItems(0).Text

            If TreeView1.Nodes.Count = Nothing Then

                Dim FileToDelete As String = Path.Combine(AppContext.BaseDirectory, "Librairies", Var1)
                MsgBox("Fichier à supprimer : " & FileToDelete)

                If File.Exists(FileToDelete) Then
                    FileSystem.DeleteFile(FileToDelete, UIOption.AllDialogs, RecycleOption.SendToRecycleBin, UICancelOption.DoNothing)

                    MessageBox.Show("Fichier " & FileToDelete & " supprimé, placé dans la corbeille !")

                    ListView1.BeginUpdate()
                    ListView1.Items.Clear()

                    Dim librairiesPath As String = Path.Combine(AppContext.BaseDirectory, "Librairies")

                    If Directory.Exists(librairiesPath) Then
                        For Each fileName As String In Directory.GetFiles(librairiesPath)
                            ImageList1.Images.Add(Icon.ExtractAssociatedIcon(fileName))
                            Dim listViewItem = ListView1.Items.Add(Path.GetFileName(fileName), 0)
                        Next
                    End If

                    ToolStripStatusLabel1.Text = ListView1.Items.Count & " librairies chargées"
                    ToolStripStatusLabel3.Text = "Aucun fichier sélectionné"
                    ListView1.EndUpdate()
                    ListView1.Refresh()

                End If
            Else
                MessageBox.Show("Sélectionnez exclusivement le fichier librairie que vous souhaitez supprimer. Ne développez pas cette librairie.")
                Exit Sub
            End If

            If IsDisposed OrElse Disposing Then
                'Le formulaire parent est fermé ou en cours de fermeture.
                Return
            End If

            If ListView1 IsNot Nothing AndAlso ToolStripTextBox1 IsNot Nothing Then
                ToolStripTextBox1.Text = CStr(ListView1.Items.Count)
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            MessageBox.Show("Stack Trace :  " & vbCrLf & ex.StackTrace)
        Finally
            MessageBox.Show("L'exécution du processus est terminée.")
            Refresh()
        End Try

    End Sub

    Public Sub InitializeEvents()

        Dim Var1 As String

        Cursor = Cursors.WaitCursor
        ToolStripTextBox1.Text = ""

        ToolStripStatusLabel3.Text = "Ouverture en cours..."
        ToolStripStatusLabel4.Text = "INITIALISATION"

        If ListView1.SelectedItems.Count > 0 Then
            Var1 = ListView1.SelectedItems(0).Text
        Else
            Cursor = Cursors.Default
            Exit Sub
        End If

        TextBox5.Enabled = True

        Try
            ClearTextBoxes(TextBox1, TextBox2, TextBox4, TextBox5, TextBox7, TextBox9, TextBox13, TextBox15, TextBox18, TextBox23, TextBox24, TextBox25, TextBox26, TextBox28, TextBox29, TextBox31, TextBox33)
            RichTextBox1.Clear()

            PictureBox1.Image = Nothing
            PictureBox1.ImageLocation = ""

            TreeView1.BeginUpdate()
            TreeView1.SelectedNode = Nothing
            TreeView1.Nodes.Clear()
            TreeView1.EndUpdate()

            ToolStripTextBox1.Text = ""

            Cursor = Cursors.Default

        Catch ex As Exception
            MessageBox.Show("Une erreur s'est produite lors de la réinitialisation des contrôles : " & ex.Message)
        End Try

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        ToolStripStatusLabel2.Text = Date.Now.ToString("dd/MM/yyyy | HH: mm:ss")

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged

        TextBox2.Text = CStr(ComboBox1.Items(ComboBox1.SelectedIndex))

        ComboBox1.Items.Clear()
        ComboBox1.Items.AddRange(New Object() {"Bienheureuse ", "Bienheureuses ", "Bienheureux ", "Fête mariale ", "Fête religieuse ", "Saint ", "Sainte ", "Saintes ", "Saints ", "Sanctuaire marial ", "Servante de Dieu ", "Servantes de Dieu ", "Servants de Dieu ", "Serviteur de Dieu ", "Serviteurs de Dieu ", "Témoin de la foi ", "Vénérable ", "Vénérables "})

    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged

        TextBox15.Text = CStr(ComboBox2.Items(ComboBox2.SelectedIndex))

        ComboBox2.Items.Clear()
        ComboBox2.Items.AddRange(New Object() {"A.A. | Assomptionnistes (Congrégation des Augustins de l'Assomption)", "B. | Barnabites (Clercs réguliers de Saint-Paul)", "Brig. | Brigittin(e)s (Frères et Sœurs du Saint-Sauveur et de Sainte Brigitte)", "C.I.C.M | Scheutistes (Congrégation du Cœur Immaculé de Marie)", "C.J.M | Eudistes (Congrégation de Jésus et Marie)", "Clar. | Clarisses", "C.M. | Lazaristes (Congrégation de la Mission)", "C.M.F. | Missionnaires Clarétains", "C.P. | Passionistes (Congrégation de la Passion de Jésus-Christ)", "C.Ss.R. | Rédemptoristes ou Liguoriens (Congrégation du Très Saint Rédempteur)", "F.C. | Fils de la charité", "F.D.M. | Frères de Notre-Dame de Miséricorde", "F.d.S. | Filles de la Sagesse de Saint-Laurent-sur-Sèvre", "F.E.C. / F.S.C. | Lasalliens (Frères des Écoles Chrétiennes)", "F.M.M. | Franciscaines Missionnaires de Marie (de Rome)", "F.M.S. | Frères Maristes (Petits Frères de Marie)", "I.C.M. | Missionnaires du Cœur Immaculé de Marie", "L.S.N.S. | Apostolines du Très Saint-Sacrement (Dames de Sainte-Julienne)", "M.Afr. | Pères Blancs (Société des Missionnaires d'Afrique)", "M.R. | Société de Marie Réparatrice", "M.S.C. | Missionnaires du Sacré-Cœur de Jésus", "M.S.F. | Missionnaires de la Sainte-Famille", "O.Bas. | Basiliens", "O.C. | Grands carmes (Carmes de l’Antique Observance, Carmélites de la Primitive Observance)", "O.Cart. | Chartreux, chartreuses (ou chartreusines)", "O.C.D. | Carmes Déchaux, carmélites déchaussées", "O.Cist. | Cisterciens, cisterciennes", "O.C.S.O. | Trappistes, trappistines (Ordre Cistercien de la Stricte Observance)", "O.D.V. | Visitandines (Ordre de la Visitation)", "O.F.M. | Franciscain(e)s (sauf clarisses) (Ordre des Frères Mineurs)", "O.F.M.Conv. | Franciscains conventuels (Ordre des Frères Mineurs conventuels)", "O.F.M.Cap. | Capucins (Frères Mineurs Capucins)", "O.H. | Ordre Hospitalier de Saint-Jean de Dieu (Frères de Saint Jean de Dieu)", "O. de M. | Mercédaires (Ordre de Notre-Dame de la Miséricorde)", "O.M.I. | Missionnaires Oblats de Marie Immaculée", "O.M. | Minimes (Ordre des Minimes)", "O.P. | Dominicains, Frères Prêcheurs (Ordre de Prédicateurs)", "O.Praem. | Prémontrés (Chanoines Réguliers de Prémontré)", "Orat. | Oratoriens (Confédération de l’Oratoire de Saint-Philippe Néri)", "O.S.A. | Augustin(e)s (Ordre de Saint-Augustin ou des Augustins)", "O.S.B. | Bénédictin(e)s (Ordre de Saint-Benoît)", "O.S.B.Cam. | Camaldules (Congrégation Bénédictine des Moines-ermites Camaldules)", "O.S.B.Cél. | Célestins (Congrégation Bénédictine des Célestins)", "O.S.B.Sil. | Silvestrins (Congrégation Bénédictine des Silvestrins)", "O.S.B.Val. | Vallombrosans (Congrégation Bénédictine de Vallombreuse)", "O.S.B.Hum. | Humiliés (Congrégation Bénédictine de l’Humiliation)", "O.S.B.Mont | Montevirginiens (Congrégation Bénédictine de Monte Virgine)", "O.S.B.Oliv. | Olivétains (Congrégation Bénédictine de Monte Oliveto)", "O.S.M. | Servites (Ordre des Serviteurs de Marie)", "O.SS.T. | Trinitaires (Ordre de la Très-Sainte-Trinité)", "Paul. | Paulistes (Ordre de Saint-Paul l’Ermite)", "P.F.J. | Petits Frères de Jésus du Père de Foucauld", "P.I.M.E. | Institut pontifical pour les missions étrangères", "P.S.S. | Sulpiciens (Prêtres de Saint-Sulpice)", "R.S.C.J. | Religieuses du Sacré-Cœur de Jésus (Société du Sacré-Cœur de Jésus)", "Sal. / S.D.B. | Salésiens (Congrégation des Salésiens de Don Bosco)", "S.C. | Crucistes (Congrégation de la Sainte-Croix)", "S.C.J. | Prêtres du Sacré-Cœur de Jésus", "S.D.S. | Salvatoriens (Société du Divin Sauveur)", "S.G. | Frères de Saint-Gabriel (Frères de l'Instruction Chrétienne de Saint-Gabriel)", "S.P. | Piaristes (Congrégation des écoles pies)", "S.J. ou d.C.d.G. | Jésuites (Compagnie de Jésus)", "S.M. | Pères Maristes (Société de Marie)", "S.M.A. | Société des Missions Africaines", "S.M.M. | Missionnaires Montfortains", "SS.CC. | Congrégation des Sacrés-Cœurs de Jésus et de Marie ou Pères et religieuses du Sacré-Cœur de Picpus (Picpuciens)", "S.U.S.C. | Religieuses de la Sainte-Union des Sacrés-Cœurs", "Urs. | Ursulines (Ordre de Sainte-Ursule)"})

    End Sub

    Private Sub ClearTextBoxes(ParamArray boxes() As TextBox)

        For Each txt In boxes
            txt.Clear()
        Next

    End Sub

    Private Sub SetReadOnlyTextBoxes(readOnlyState As Boolean, ParamArray ROboxes() As TextBox)

        For Each txt In ROboxes
            txt.ReadOnly = readOnlyState
        Next

    End Sub

    Private Sub NouvelleficheToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles NouvelleficheToolStripMenuItem.Click

        EnCreationFiche = True

        IndexFicheEnCours = If(ListView1.SelectedIndices.Count > 0, ListView1.SelectedIndices(0), -1)

        'Réinitialiser PictureBox1 à une image neutre
        PictureBox3.Visible = False
        PictureBox1.Image = Image_16x_1
        ClearTextBoxes(TextBox1, TextBox2, TextBox4, TextBox5, TextBox7, TextBox9, TextBox13, TextBox15, TextBox18, TextBox23, TextBox24, TextBox25, TextBox26, TextBox28, TextBox29, TextBox31, TextBox33)
        RichTextBox1.Clear()

        ToolStripStatusLabel4.Text = "CRÉATION d’enregistrement (écriture dans le fichier)"

        Dim bibliotheque As New FicheArticle
        Dim NumeroDeLigne As Integer

        bNeedsFurtherProcessing = True
        'Lecture du fichier.
        lit = 0 : modifié = 0 : sauvé = 1 : ajouté = 0 : supprimé = 0

        'Afficher les options de menu appropriées.
        ListeToolStripMenuItem.Enabled = False : ModifierToolStripMenuItem1.Enabled = False : NouvelleficheToolStripMenuItem.Enabled = False : SupprimerToolStripMenuItem.Enabled = False
        NouveauToolStripButton.Enabled = False : EnregistrerToolStripButton.Enabled = True : ListeToolStripBouton.Enabled = False : ToolStripButton5.Enabled = False

        'Si aucun élément n'est sélectionné.
        If ListView1.SelectedItems.Count = 0 Then
            MessageBox.Show("Vous devez sélectionner un élément pour pouvoir le modifier !",
                "Élément manquant",
                MessageBoxButtons.OK,
                MessageBoxIcon.Exclamation)
        Else
            MessageBox.Show("Veuillez saisir un nom qui n'apparaît pas dans la zone de liste.")

            ComboBox1.Enabled = True : ComboBox2.Enabled = True : DateTimePicker1.Enabled = True

            SetReadOnlyTextBoxes(False, TextBox1, TextBox2, TextBox4, TextBox5, TextBox7, TextBox9, TextBox13, TextBox15, TextBox18, TextBox23, TextBox24, TextBox25, TextBox26, TextBox28, TextBox29, TextBox31, TextBox33)
            RichTextBox1.ReadOnly = False

            NumeroDeLigne = ListView1.SelectedIndices(0)
            OuvrirFichier = Path.Combine(AppContext.BaseDirectory, "Librairies", ListView1.Items(NumeroDeLigne).Text)

            For I As Integer = 0 To ListView1.Items.Count - 1
                If ListView1.Items(I).Index = NumeroDeLigne Then
                    ListView1.Items(I).Selected = True
                End If
            Next

            InitializeEvents()

            Application.DoEvents()

            UpdateAutoComplete()

        End If
    End Sub

    Private Function RemoveDiacritics(input As String) As String

        Dim normalizedString As String = input.Normalize(NormalizationForm.FormD)
        Dim stringBuilder As New StringBuilder()

        For Each c As Char In normalizedString
            If CharUnicodeInfo.GetUnicodeCategory(c) <> UnicodeCategory.NonSpacingMark Then
                stringBuilder.Append(c)
            End If
        Next

        Return stringBuilder.ToString().Normalize(NormalizationForm.FormC)

    End Function

    Private Function GetTempXmlPath(fileName As String) As String
        If String.IsNullOrWhiteSpace(fileName) Then
            Throw New ArgumentException("Le nom de fichier ne peut pas être vide.", NameOf(fileName))
        End If

        Return Path.Combine(AppContext.BaseDirectory, "Temp", Path.GetFileNameWithoutExtension(fileName) & ".xml")
    End Function

    Private Sub DeleteTempXmlFile(fileName As String)
        Try
            Dim tempFilePath As String = GetTempXmlPath(fileName)
            If File.Exists(tempFilePath) Then
                Computer.FileSystem.DeleteFile(tempFilePath, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin, UICancelOption.DoNothing)
            End If
        Catch ex As Exception
            Debug.WriteLine("Impossible de supprimer le fichier temporaire :  " & ex.Message)
        End Try
    End Sub

    Private Sub ViderChampsEtListes()

        ' On vide les TextBox
        ClearTextBoxes(TextBox1, TextBox2, TextBox4, TextBox5, TextBox7, TextBox9, TextBox13, TextBox15, TextBox18, TextBox23, TextBox24, TextBox25, TextBox26, TextBox28, TextBox29, TextBox31, TextBox33)
        RichTextBox1.Clear()

        ' On vide la variable qui stocke le résultat du fichier
        FileOne = String.Empty

        ' Si vous devez aussi vider la ListBox2 avant de la recalculer :
        ListBox2.Items.Clear()
    End Sub




    Private Sub ChargerLibrairieDansTreeView(rootNode As TreeNode, listeDeFiches As IEnumerable(Of Fiche))
        If rootNode Is Nothing Then Exit Sub

        TreeView1.BeginUpdate()
        Try
            rootNode.Nodes.Clear()

            If listeDeFiches Is Nothing Then Exit Sub

            Dim idsDejaVus As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            Dim nomsDejaVus As New HashSet(Of String)(StringComparer.CurrentCultureIgnoreCase)
            Dim nouveauxNoeuds As New List(Of TreeNode)()

            For Each fiche As Fiche In listeDeFiches
                If fiche Is Nothing OrElse String.IsNullOrEmpty(fiche.Nom) Then
                    Console.WriteLine("Fiche vide ou invalide")
                    Continue For
                End If

                Dim idValide As Boolean = Not String.IsNullOrEmpty(fiche.IDUnique)
                Dim doublonId As Boolean = idValide AndAlso idsDejaVus.Contains(fiche.IDUnique)
                Dim doublonNom As Boolean = nomsDejaVus.Contains(fiche.Nom)

                If Not doublonId AndAlso Not doublonNom Then
                    Dim node As New TreeNode(fiche.Nom) With {
                    .Name = fiche.IDUnique
                }
                    nouveauxNoeuds.Add(node)

                    If idValide Then idsDejaVus.Add(fiche.IDUnique)
                    nomsDejaVus.Add(fiche.Nom)

                    Console.WriteLine("Fiche ajoutée sous 'Librairie' : " & fiche.Nom)
                Else
                    Console.WriteLine("Fiche déjà ajoutée : " & fiche.Nom)
                End If
            Next

            If nouveauxNoeuds.Count > 0 Then
                rootNode.Nodes.AddRange(nouveauxNoeuds.ToArray())
                rootNode.Expand()
            End If
        Finally
            TreeView1.EndUpdate()
        End Try
    End Sub

    Private Sub ListeToolStripMenuItem10_Click(sender As Object, e As EventArgs) Handles ListeToolStripMenuItem.Click
        If ListView1.SelectedItems.Count = 0 Then
            MessageBox.Show("Vous devez sélectionner un élément pour pouvoir le lire !",
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        Dim numeroDeLigne As Integer = ListView1.SelectedIndices(0)
        Dim nomFichier As String = ListView1.Items(numeroDeLigne).Text
        OuvrirFichier = Path.Combine(AppContext.BaseDirectory, "Librairies", nomFichier)
        OuvrirXML = Path.Combine(AppContext.BaseDirectory, "Temp", Path.GetFileNameWithoutExtension(nomFichier) & ".xml")

        If Not File.Exists(OuvrirFichier) Then
            MessageBox.Show("Fichier introuvable ou chemin invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim infoFichier As New FileInfo(OuvrirFichier)
        If infoFichier.Length < 3188 Then
            MessageBox.Show("La longueur du fichier n'excède pas 3188 octets ; l'application n'examine que les fichiers pourvus d'au moins un enregistrement.",
                        "Prénommer", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        ListeToolStripMenuItem.Enabled = False
        ListeToolStripBouton.Enabled = False
        ComboBox1.Enabled = False
        ComboBox2.Enabled = False
        DateTimePicker1.Enabled = False
        ToolStripStatusLabel4.Text = "LECTURE d'enregistrement (lecture du fichier)"
        Cursor = Cursors.WaitCursor

        Dim rootNode As TreeNode = Nothing

        Try
            ' 1. Lecture unique du fichier
            Dim lignesBrutes() As String = File.ReadAllLines(OuvrirFichier, Encoding.UTF8)
            Dim lignesUtiles As List(Of String) = lignesBrutes.Where(Function(l) Not String.IsNullOrEmpty(l)).ToList()
            ToolStripTextBox1.Text = CStr(lignesUtiles.Count)

            ' 2. Préparation du TreeView et de ListBox2 sans redessin intermédiaire
            TreeView1.Visible = True
            TreeView1.BeginUpdate()
            ListBox2.BeginUpdate()
            Try
                TreeView1.Nodes.Clear()
                ListBox2.Items.Clear()

                rootNode = New TreeNode("Librairie") With {
                .Name = "IdentifiantUniqueDeLaFiche"
            }
                TreeView1.Nodes.Add(rootNode)

                ' ---> ICI : création de la liste des nœuds enfants avec .Tag = ligne
                Dim nouveauxNoeuds As New List(Of TreeNode)()
                For Each ligne In lignesUtiles
                    If ligne.Length >= 3188 Then
                        Dim nomFiche As String = Trim(Mid(ligne, 19, 90))
                        If Not String.IsNullOrEmpty(nomFiche) Then
                            Dim noeud As New TreeNode(nomFiche) With {
                            .Tag = ligne
                        }
                            nouveauxNoeuds.Add(noeud)
                            ListBox2.Items.Add(nomFiche)
                        End If
                    End If
                Next

                ' ---> JUSTE APRÈS : rattachement groupé des enfants à rootNode
                If nouveauxNoeuds.Count > 0 Then
                    rootNode.Nodes.AddRange(nouveauxNoeuds.ToArray())
                End If

                TreeView1.Sort()
                TreeView1.ExpandAll()

                _chargementEnCours = True
                Try
                    If rootNode.Nodes.Count > 0 Then
                        TreeView1.SelectedNode = rootNode.Nodes(0)
                        rootNode.Nodes(0).EnsureVisible()
                        AfficherLigneDansChamps(CStr(rootNode.Nodes(0).Tag))
                    End If
                Finally
                    _chargementEnCours = False
                End Try
            Finally
                ListBox2.EndUpdate()
                TreeView1.EndUpdate()
            End Try

        Catch ex As Exception
            MessageBox.Show("Erreur lors de la lecture : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ListBox2.EndUpdate()
            TreeView1.EndUpdate()
            Cursor = Cursors.Default
            ListeToolStripMenuItem.Enabled = True
            ListeToolStripBouton.Enabled = True
            ComboBox1.Enabled = True
            ComboBox2.Enabled = True
            DateTimePicker1.Enabled = True
            ToolStripProgressBar1.Value = 0
            _chargementEnCours = False
        End Try

        Debug.WriteLine("Fin procédure - TreeView1.Nodes.Count : " & TreeView1.Nodes.Count)


    End Sub



    '' Gestionnaire d'événement pour le clic sur le menu "Liste"

    '==========================================================================================================================
    Private Sub MettreAJourImageFiche()
        Dim literal As String = TextBox33.Text.Trim()

        If String.IsNullOrEmpty(literal) Then
            PictureBox1.Image = Image_16x_1
            Exit Sub
        End If

        Dim premiereLettre As String = literal.Substring(0, 1)
        Dim cheminImage As String = Path.Combine(AppContext.BaseDirectory, "Images", premiereLettre, literal)

        If File.Exists(cheminImage) Then
            Try
                Using fs As New FileStream(cheminImage, FileMode.Open, FileAccess.Read)
                    PictureBox1.Image = Image.FromStream(fs)
                End Using
            Catch ex As Exception
                PictureBox1.Image = Image_16x_1
                MessageBox.Show("Erreur lors de l'ouverture de l'image : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            PictureBox1.Image = Image_16x_1
        End If
    End Sub
    '===========================================================================================================================


    Private Sub AfficherLigneDansChamps(ligne As String)
        If String.IsNullOrEmpty(ligne) Then Exit Sub

        TextBox2.Text = ExtraireChamp(ligne, 0, 18)
        TextBox1.Text = ExtraireChamp(ligne, 18, 90)
        TextBox4.Text = ExtraireChamp(ligne, 108, 120)
        TextBox15.Text = ExtraireChamp(ligne, 228, 120)
        TextBox5.Text = ExtraireChamp(ligne, 348, 120)
        TextBox7.Text = ExtraireChamp(ligne, 468, 120)
        TextBox9.Text = ExtraireChamp(ligne, 588, 120)
        TextBox13.Text = ExtraireChamp(ligne, 708, 120)
        TextBox18.Text = ExtraireChamp(ligne, 828, 120)
        TextBox23.Text = ExtraireChamp(ligne, 948, 120)
        TextBox24.Text = ExtraireChamp(ligne, 1068, 120)
        TextBox25.Text = ExtraireChamp(ligne, 1188, 120)
        TextBox26.Text = ExtraireChamp(ligne, 1308, 120)
        TextBox28.Text = ExtraireChamp(ligne, 1428, 120)
        TextBox29.Text = ExtraireChamp(ligne, 1548, 120)
        TextBox33.Text = ExtraireChamp(ligne, 1668, 120)
        TextBox31.Text = ExtraireChamp(ligne, 1788, 1200)
        RichTextBox1.Text = ExtraireChamp(ligne, 2988, 200)

        AfficherImageDepuisChamp()
    End Sub



    Private Sub AfficherImageDepuisChamp()
        If _chargementEnCours Then Exit Sub

        Dim nomImage As String = If(TextBox33.Text, String.Empty).Trim()
        nomImage = Path.GetFileName(nomImage)

        If String.IsNullOrEmpty(nomImage) Then
            PictureBox1.Image = Image_16x_1
            Exit Sub
        End If

        Dim sousDossier As String = nomImage.Substring(0, 1).ToUpperInvariant()
        Dim cheminImage As String = Path.Combine(AppContext.BaseDirectory, "Images", sousDossier, nomImage)

        If Not File.Exists(cheminImage) Then
            PictureBox1.Image = Image_16x_1
            Exit Sub
        End If

        Try
            Using fs As New FileStream(cheminImage, FileMode.Open, FileAccess.Read, FileShare.Read)
                Using imgTemp As Image = Image.FromStream(fs)
                    PictureBox1.Image = New Bitmap(imgTemp)
                End Using
            End Using
        Catch ex As Exception
            PictureBox1.Image = Image_16x_1
            Dim msg As String = "Filename: " & cheminImage &
            Environment.NewLine & Environment.NewLine &
            "Exception : " & ex.Message
            MessageBox.Show(msg, "Erreur lors de l'ouverture du fichier image.", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub ListeToolStripMenuItem11_Click(sender As Object, e As EventArgs) Handles ListeToolStripMenuItem.Click


        Dim rootNode As TreeNode = Nothing '============================


        ListeToolStripMenuItem.Enabled = False
        ListeToolStripBouton.Enabled = False

        ToolStripStatusLabel4.Text = "LECTURE d'enregistrement (lecture du fichier)"

        Dim bibliotheque As New FicheArticle
        Dim NumeroDeLigne As Integer

        OuvrirFichier = Path.Combine(AppContext.BaseDirectory, "Librairies", ListView1.Items(NumeroDeLigne).Text)
        OuvrirXML = Path.Combine(AppContext.BaseDirectory, "Temp", Path.GetFileNameWithoutExtension(ListView1.Items(NumeroDeLigne).Text) & ".xml")

        lit = 0 : modifié = 1 : sauvé = 0 : ajouté = 1 : supprimé = 1
        ListeToolStripMenuItem.Enabled = False : ModifierToolStripMenuItem1.Enabled = True : NouvelleficheToolStripMenuItem.Enabled = True : SupprimerToolStripMenuItem.Enabled = True
        NouveauToolStripButton.Enabled = True : EnregistrerToolStripButton.Enabled = False : ListeToolStripBouton.Enabled = False : ToolStripButton5.Enabled = True : btnAnnuler.Enabled = True

        Dim myFile As New FileInfo(Path.Combine(AppContext.BaseDirectory, "Librairies", ListView1.SelectedItems(0).Text.ToString()))
        Dim sizeInBytes As Long = myFile.Length
        If sizeInBytes < 3188 Then
            MessageBox.Show("La longueur du fichier n'excède pas 3188 octets (3.188000 Ko) — depuis décembre 1998, l'organisme international IEC a standardisé ces unités : un kilooctet (ko ou kB) = 1000 octets — plus exactement " & sizeInBytes & " octets ; l'application n'examine que les fichiers pourvus d'au moins un enregistrement.", "Prénommer")
            Exit Sub
        End If

        'Si aucun élément n'est sélectionné.
        If ListView1.SelectedItems.Count = 0 Then
            MessageBox.Show("Vous devez sélectionner un élément pour pouvoir le lire !",
                "Erreur",
                MessageBoxButtons.OK,
                MessageBoxIcon.Exclamation)
        Else
            TreeView1.Visible = True
            'Si un élément est sélectionné.
            Cursor = Cursors.WaitCursor

            'Désactiver les contrôles pendant le chargement des données 
            ComboBox1.Enabled = False : ComboBox2.Enabled = False : DateTimePicker1.Enabled = False

            ListeToolStripMenuItem.Enabled = False
            ListeToolStripBouton.Enabled = False

            NumeroDeLigne = ListView1.SelectedIndices(0)

            OuvrirFichier = Path.Combine(AppContext.BaseDirectory, "Librairies", ListView1.Items(NumeroDeLigne).Text)
            OuvrirXML = Path.Combine(AppContext.BaseDirectory, "Temp", Path.GetFileNameWithoutExtension(ListView1.Items(NumeroDeLigne).Text) & ".xml")

            ToolStripProgressBar1.Minimum = 0

            'Effacer tous les nœuds existants dans TreeView1 avant d'ajouter de nouveaux nœuds
            TreeView1.Nodes.Clear()
            Console.WriteLine("Nœuds existants effacés")

            'Créer un nouveau nœud "Librairie"
            rootNode = New TreeNode("Librairie") With {
            .Name = "IdentifiantUniqueDeLaFiche"
            }
            TreeView1.Nodes.Add(rootNode)
            Console.WriteLine("Nœud 'Librairie' ajouté")

            'Sauvegarder l'identifiant de la fiche
            My.Settings.LastAddedFicheID = rootNode.Name
            My.Settings.Save()
            Console.WriteLine("Identifiant de la fiche sauvegardé")

            'Effacer tous les nœuds enfants existants avant d'ajouter les nouvelles fiches
            rootNode.Nodes.Clear()
            Console.WriteLine("Nœuds enfants de 'Librairie' effacés")


            '---------------------------
            ' Obtenir la liste des fiches
            Dim listeDeFiches As IEnumerable(Of Fiche) = ObtenezLaListeDeFiches()
            ChargerLibrairieDansTreeView(rootNode, listeDeFiches)
            '---------------------------



            '' Obtenir la liste des fiches
            'Dim listeDeFiches As IEnumerable(Of Fiche) = ObtenezLaListeDeFiches()
            'If listeDeFiches IsNot Nothing AndAlso listeDeFiches.Any() Then
            'For Each fiche As Fiche In listeDeFiches
            'If fiche IsNot Nothing AndAlso Not String.IsNullOrEmpty(fiche.Nom) Then
            '' Vérifiez si le nœud existe déjà avant de l'ajouter
            'Dim nodeExists As Boolean = False
            'For Each node As TreeNode In rootNode.Nodes
            'If node.Name = fiche.IDUnique OrElse node.Text = fiche.Nom Then
            'nodeExists = True
            'Exit For
            'End If
            '   Next

            '   If Not nodeExists Then
            '  Dim node As New TreeNode(fiche.Nom) With {
            ' .Name = fiche.IDUnique
            '    }
            'rootNode.Nodes.Add(node)
            'Console.WriteLine("Fiche ajoutée sous 'Librairie' : " & fiche.Nom)
            'Else
            'Console.WriteLine("Fiche déjà ajoutée : " & fiche.Nom)
            'End If
            '   Else
            '  Console.WriteLine("Fiche vide ou invalide")
            'End If
            '   Next

            RechercherEtSelectionnerNoeudDansCollection(TreeView1.Nodes, TextBox1.Text)

            If rootNode.Nodes.Count > 0 Then
                'Réinitialiser les couleurs des nœuds
                For Each node As TreeNode In rootNode.Nodes
                    node.BackColor = System.Drawing.Color.White
                Next

                'Rechercher la fiche (normalisation des chaînes)
                Dim targetNode As TreeNode = Nothing
                Dim searchText = RemoveDiacritics(TextBox1.Text)

                For Each node As TreeNode In rootNode.Nodes
                    If RemoveDiacritics(node.Text) = searchText Then
                        targetNode = node
                        Exit For
                    End If
                Next

                'Sélectionner et surligner la fiche trouvée
                If targetNode IsNot Nothing Then
                    MsgBox("Fiche surlignée : " & targetNode.Text)
                    TreeView1.SelectedNode = targetNode
                    targetNode.BackColor = System.Drawing.Color.Yellow
                    targetNode.EnsureVisible()
                Else
                    MsgBox("Fiche introuvable")
                End If
            End If

            ''Else
            '=====MessageBox.Show("La liste de fiches est vide ou n'a pas pu être chargée.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Information)
            '=====Console.WriteLine("Message d'erreur affiché")
        End If

        'Sauvegarder les références nécessaires aux nœuds avant le tri
        rootNode = If(TreeView1.Nodes.Count > 0, TreeView1.Nodes(0), Nothing)   '========================= rootNode = If(TreeView1.Nodes.Count > 0, TreeView1.Nodes(0), Nothing)  
        TreeView1.Sort()


        ToolStripProgressBar1.Maximum = TreeView1.Nodes.Count
        ToolStripProgressBar1.Step = 1

        'Utilisez Task.Run pour exécuter la logique bloquante sur un thread du pool de threads
        'Dim result As Tuple(Of List(Of String), List(Of Fiche)) = Await Tasks.Task.Run(Function()
        'Return ChargerDonneesFichier(OuvrirFichier) 'Passez les paramètres nécessaires
        'End Function)

        Try
            If String.IsNullOrEmpty(OuvrirFichier) OrElse Not File.Exists(OuvrirFichier) Then
                MessageBox.Show("Fichier introuvable ou chemin invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            Dim readText() As String = File.ReadAllLines(OuvrirFichier, Encoding.UTF8)
            Dim s As String
            For Each s In readText
                If s.Length >= 3188 Then
                    TextBox2.Text = Trim(Mid(s, 1, 18))
                    TextBox1.Text = Trim(Mid(s, 19, 90))
                    TextBox4.Text = Trim(Mid(s, 109, 120))
                    TextBox15.Text = Trim(Mid(s, 229, 120))
                    TextBox5.Text = Trim(Mid(s, 349, 120))
                    TextBox7.Text = Trim(Mid(s, 469, 120))
                    TextBox9.Text = Trim(Mid(s, 589, 120))
                    TextBox13.Text = Trim(Mid(s, 709, 120))
                    TextBox18.Text = Trim(Mid(s, 829, 120))
                    TextBox23.Text = Trim(Mid(s, 949, 120))
                    TextBox24.Text = Trim(Mid(s, 1069, 120))
                    TextBox25.Text = Trim(Mid(s, 1189, 120))
                    TextBox26.Text = Trim(Mid(s, 1309, 120))
                    TextBox28.Text = Trim(Mid(s, 1429, 120))
                    TextBox29.Text = Trim(Mid(s, 1549, 120))
                    TextBox33.Text = Trim(Mid(s, 1669, 120))
                    TextBox31.Text = Trim(Mid(s, 1789, 1200))
                    RichTextBox1.Text = Trim(Mid(s, 2989, 200))
                    'Ajouter le nœud à TreeView1 et ListBox2
                    Dim node As TreeNode = TreeView1.Nodes(0)
                    TreeView1.Nodes(0).Nodes.Add(New TreeNode(Trim(TextBox1.Text)))
                    ListBox2.Items.Add(TextBox1.Text)
                    ToolStripProgressBar1.PerformStep()
                End If
            Next

            Dim li As List(Of String) = File.ReadAllLines(OuvrirFichier).ToList()
            If String.IsNullOrEmpty(li.Last()) Then
                li.RemoveAt(li.Count - 1)
            End If
            File.WriteAllLines(OuvrirFichier, li.ToArray())

        Catch ext As IndexOutOfRangeException
            MessageBox.Show(ext.Message)
            MessageBox.Show("Stack Trace : " & vbCrLf & ext.StackTrace)
        Catch exc As ArgumentOutOfRangeException
            MessageBox.Show(exc.Message)
            MessageBox.Show("Stack Trace : " & vbCrLf & exc.StackTrace)
        End Try

        Cursor = Cursors.Default
        ''End If

        Dim treeNodes As TreeNode() = TreeView1.Nodes.Cast(Of TreeNode)().Where(Function(r) r.Text Is TextBox1.Text).ToArray()
        Dim C As New Class5

        C.SauveTreeView(TreeView1, OuvrirXML)
        C.ChargeTreeView(TreeView1, OuvrirXML)

        Dim FichierInfo As New FileInfo(OuvrirFichier)
        Dim TailleFichier As Integer = CInt(FichierInfo.Length)

        If TailleFichier > 0 Then
            Dim nodeText As String = Trim(TextBox1.Text)
            Dim ctl As System.Windows.Forms.Control = ActiveControl
            Dim treeView As TreeView = TryCast(ctl, TreeView)

            If treeView Is Nothing Then
                treeView = If(treeView, New TreeView())
            End If

            Dim searchText As String = "TexteRecherché" 'Déclare et initialise la chaîne recherchée
            'Dim rootNode As TreeNode = treeView.TopNode 'Obtenez le nœud racine du TreeView, s'il existe
            '=========================
            rootNode = treeView.TopNode 'Obtenez le nœud racine du TreeView, s'il existe
            '=========================


            If treeView.Nodes.Count > 0 Then
                Dim textToFind As String = Listem

                If String.IsNullOrEmpty(textToFind) AndAlso ListView1.SelectedItems.Count > 0 Then
                    textToFind = Path.GetFileNameWithoutExtension(ListView1.SelectedItems(0).Text)
                End If

                ' --- SÉCURITÉ TIMING AMÉLIORÉE ---
                ' 1. Force le TreeView à traiter tous les événements visuels en attente
                treeView.Refresh()
                Application.DoEvents() ' Laisse un court instant à Windows pour finir de remplir les contrôles
                ' ---------------------------------

                ' ÉTAPE 2 : On lance la recherche
                Dim foundNode As TreeNode = FindNodeByText(treeView.Nodes, textToFind)

                If foundNode IsNot Nothing Then
                    treeView.SelectedNode = foundNode
                    treeView.Focus()
                    ' On s'assure que le nœud est visible si l'arbre est grand
                    foundNode.EnsureVisible()
                Else
                    ' Au lieu d'un message intrusif qui coupe le flux, on peut utiliser une option plus douce :
                    ' Si le nœud n'est vraiment pas là, on sélectionne simplement le premier nœud par défaut
                    If treeView.Nodes.Count > 0 Then
                        treeView.SelectedNode = treeView.Nodes(0)
                    End If

                    ' Laissez ce message uniquement si vous avez absolument besoin de savoir 
                    ' si un fichier est réellement manquant dans l'arbre.
                    ' MessageBox.Show($"Le nœud associé à la librairie '{textToFind}' n'a pas été trouvé.", "Prenommer")
                End If
            End If

            If treeView.Nodes.Count > 0 Then
                Console.WriteLine($"Nombre de nœuds racines : {treeView.Nodes.Count}")
                Console.WriteLine($"Nom du premier nœud racine : {treeView.Nodes(0).Text}")
            End If

            If treeView.Nodes.Count > 0 Then
                rootNode = treeView.Nodes(0) ' Assurez-vous que le nœud racine est accessible
                If rootNode IsNot Nothing AndAlso rootNode.Text = "Librairie" Then
                    Dim targetNode As TreeNode = FindNodeByText(rootNode.Nodes, searchText)
                    If targetNode IsNot Nothing Then
                        MsgBox($"Nœud trouvé : {targetNode.Text}")
                    Else
                        Console.WriteLine("Aucun nœud trouvé.")
                    End If
                Else
                    MsgBox("Le nœud racine attendu ('Librairie') n'a pas été trouvé.")
                End If
            End If

            If TreeView1 Is Nothing Then
                MsgBox("Le TreeView n'a pas été initialisé.")
            ElseIf TreeView1.Nodes.Count = 0 Then
                MsgBox("Le TreeView est vide. Aucun nœud disponible.")
            End If

            TreeView1.Focus()
            TextBox31.Clear()
        End If

        Dim lines() As String = File.ReadAllLines(OuvrirFichier, Encoding.UTF8)
        Dim newLines As New List(Of String)
        For Each line As String In lines
            If Not String.IsNullOrEmpty(line) Then
                newLines.Add(line)
            End If
        Next
        File.WriteAllLines(OuvrirFichier, newLines.ToArray(), Encoding.UTF8)

        Dim foo = If(TreeView1.SelectedNode IsNot Nothing, TreeView1.SelectedNode.Text, String.Empty)

        ' On ne continue que si foo n'est pas vide
        If Not String.IsNullOrEmpty(foo) AndAlso ListBox2.Items IsNot Nothing Then

            For i As Integer = 0 To ListBox2.Items.Count - 1
                If ListBox2.Items(i).ToString() = foo Then

                    If File.Exists(OuvrirFichier) Then
                        Dim monfichier() As String = File.ReadAllLines(OuvrirFichier, Encoding.UTF8)

                        ' Sécurité de l'index
                        If i < monfichier.Length Then
                            FileOne = monfichier(i)

                            ' C'est ici que vous remplissez vos TextBox avec le contenu de FileOne
                            ' Exemple : TxtDescription.Text = FileOne

                            Exit For
                        Else
                            ' Si l'index est hors limite, l'écran reste vide et sécurisé
                            FileOne = String.Empty
                        End If
                    End If

                End If
            Next
        End If

        Dim readTexte() As String = File.ReadAllLines(OuvrirFichier, Encoding.UTF8)
        Dim t As String

        'Vérifiez si TreeView1.SelectedNode n'est pas Nothing
        If TreeView1.SelectedNode Is Nothing Then
            MsgBox("Aucun nœud sélectionné dans le TreeView.")
            ToolStripProgressBar1.Value = 0
            Exit Sub
        End If

        For Each t In readTexte
            'Vérifiez si t et FileOne ne sont pas Nothing
            If t IsNot Nothing AndAlso FileOne IsNot Nothing Then
                If t.Contains(TreeView1.SelectedNode.Text) And t.Equals(value:=FileOne.ToString) Then
                    TextBox2.Text = Trim(Mid(t, 1, 18))
                    TextBox1.Text = Trim(Mid(t, 19, 90))
                    TextBox4.Text = Trim(Mid(t, 109, 120))
                    TextBox15.Text = Trim(Mid(t, 229, 120))
                    TextBox5.Text = Trim(Mid(t, 349, 120))
                    TextBox7.Text = Trim(Mid(t, 469, 120))
                    TextBox9.Text = Trim(Mid(t, 589, 120))
                    TextBox13.Text = Trim(Mid(t, 709, 120))
                    TextBox18.Text = Trim(Mid(t, 829, 120))
                    TextBox23.Text = Trim(Mid(t, 949, 120))
                    TextBox24.Text = Trim(Mid(t, 1069, 120))
                    TextBox25.Text = Trim(Mid(t, 1189, 120))
                    TextBox26.Text = Trim(Mid(t, 1309, 120))
                    TextBox28.Text = Trim(Mid(t, 1429, 120))
                    TextBox29.Text = Trim(Mid(t, 1549, 120))
                    TextBox33.Text = Trim(Mid(t, 1669, 120))
                    TextBox31.Text = Trim(Mid(t, 1789, 1200))
                    RichTextBox1.Text = Trim(Mid(t, 2989, 200))
                    Exit For
                End If
            End If
        Next

        If String.IsNullOrEmpty(TextBox33.Text) Then
            PictureBox1.Image = Image_16x_1
        End If

        Dim literal As String = TextBox33.Text

        'Vérifiez que la chaîne n'est pas vide ou n'a pas moins d'un caractère
        If Not String.IsNullOrEmpty(literal) AndAlso literal.Length >= 1 Then
            subst = literal.Substring(0, 1)
            Dim folder As String = Path.Combine(AppContext.BaseDirectory, "Images", subst)
            Dim filename As String = Path.Combine(folder, literal)

            If File.Exists(filename) Then
                Try
                    Using fs As FileStream = File.OpenRead(filename)
                        PictureBox1.Image = Image.FromStream(fs)
                    End Using
                Catch ex As Exception
                    Dim msg As String = "Erreur lors de l'ouverture du fichier image." & Environment.NewLine &
                    "Nom de fichier : " & filename & Environment.NewLine &
                    "Exception : " & ex.ToString
                    MessageBox.Show(msg, "Erreur")
                End Try
            Else
                MessageBox.Show("Le fichier image '" & literal & "' n'existe pas dans le dossier spécifié.", "Fichier manquant", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If

        Dim NbLine As Integer = 0
        Dim SR As New StreamReader(OuvrirFichier)
        While Not SR.EndOfStream
            Dim v5 = SR.ReadLine()
            NbLine += 1
        End While
        SR.Close()

        'Mettre à jour l'interface utilisateur avec le nombre de lignes
        ToolStripTextBox1.Text = CStr(NbLine)

        'Mettre à jour la barre de progression
        ToolStripProgressBar1.Value = 0

        TreeView1.ExpandAll()

        PictureBox3.Visible = False

        Computer.FileSystem.DeleteFile(Path.Combine(AppContext.BaseDirectory, "Temp", Path.GetFileNameWithoutExtension(ListView1.Items(NumeroDeLigne).Text) & ".xml"),
UIOption.OnlyErrorDialogs,
RecycleOption.SendToRecycleBin,
UICancelOption.ThrowException)

        ListeToolStripMenuItem.Enabled = True
        ListeToolStripBouton.Enabled = True

    End Sub

    Private Sub ListeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ListeToolStripMenuItem.Click
        If ListView1.SelectedItems.Count = 0 Then
            MessageBox.Show("Vous devez sélectionner un élément pour pouvoir le lire !",
                        "Erreur",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        ListeToolStripMenuItem.Enabled = False
        ListeToolStripBouton.Enabled = False
        ToolStripStatusLabel4.Text = "LECTURE d'enregistrement (lecture du fichier)"

        Dim indexSelection As Integer = ListView1.SelectedIndices(0)
        Dim nomFichierLibrairie As String = ListView1.Items(indexSelection).Text
        OuvrirFichier = Path.Combine(AppContext.BaseDirectory, "Librairies", nomFichierLibrairie)
        OuvrirXML = Path.Combine(AppContext.BaseDirectory, "Temp", Path.GetFileNameWithoutExtension(nomFichierLibrairie) & ".xml")

        If Not File.Exists(OuvrirFichier) Then
            MessageBox.Show("Fichier introuvable ou chemin invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ListeToolStripMenuItem.Enabled = True
            ListeToolStripBouton.Enabled = True
            Exit Sub
        End If

        Dim myFile As New FileInfo(OuvrirFichier)
        If myFile.Length < 3188 Then
            MessageBox.Show("La longueur du fichier n'excède pas 3188 octets ; l'application n'examine que les fichiers pourvus d'au moins un enregistrement.", "Prénommer")
            ListeToolStripMenuItem.Enabled = True
            ListeToolStripBouton.Enabled = True
            Exit Sub
        End If

        _chargementEnCours = True
        Cursor = Cursors.WaitCursor

        Try
            ComboBox1.Enabled = False : ComboBox2.Enabled = False : DateTimePicker1.Enabled = False
            lit = 0 : modifié = 1 : sauvé = 0 : ajouté = 1 : supprimé = 1
            ModifierToolStripMenuItem1.Enabled = True : NouvelleficheToolStripMenuItem.Enabled = True : SupprimerToolStripMenuItem.Enabled = True
            NouveauToolStripButton.Enabled = True : EnregistrerToolStripButton.Enabled = False : ToolStripButton5.Enabled = True : btnAnnuler.Enabled = True

            TreeView1.Visible = True
            TreeView1.Nodes.Clear()

            Dim rootNode As New TreeNode("Librairie") With {
            .Name = "IdentifiantUniqueDeLaFiche"
        }
            TreeView1.Nodes.Add(rootNode)

            My.Settings.LastAddedFicheID = rootNode.Name
            My.Settings.Save()

            Dim listeDeFiches As IEnumerable(Of Fiche) = ObtenezLaListeDeFiches()
            ChargerLibrairieDansTreeView(rootNode, listeDeFiches)



            ' --- REPLI : si ChargerLibrairieDansTreeView n'a rien ajouté à rootNode ---
            If rootNode.Nodes.Count = 0 Then
                For Each ligneFichier As String In File.ReadAllLines(OuvrirFichier, Encoding.UTF8)
                    If ligneFichier.Length >= 3188 Then
                        Dim libelleNoeud As String = ExtraireChamp(ligneFichier, 18, 90)
                        If String.IsNullOrEmpty(libelleNoeud) Then
                            libelleNoeud = ExtraireChamp(ligneFichier, 0, 18)
                        End If
                        Dim noeud As New TreeNode(libelleNoeud) With {
                        .Tag = ligneFichier
                    }
                        rootNode.Nodes.Add(noeud)
                    End If
                Next
            End If
            ' -------------------------------------------------------------------------



            TreeView1.Sort()
            TreeView1.ExpandAll()

            Dim nbLignes As Integer = File.ReadAllLines(OuvrirFichier, Encoding.UTF8).Length
            ToolStripTextBox1.Text = nbLignes.ToString()
            ToolStripProgressBar1.Value = 0
            PictureBox3.Visible = False

            Dim premierEnfant As TreeNode = If(rootNode.Nodes.Count > 0, rootNode.Nodes(0), Nothing)
            If premierEnfant IsNot Nothing Then
                TreeView1.SelectedNode = premierEnfant
                premierEnfant.EnsureVisible()
            End If
        Finally
            _chargementEnCours = False
            Cursor = Cursors.Default
            ListeToolStripMenuItem.Enabled = True
            ListeToolStripBouton.Enabled = True
        End Try

        If TreeView1.SelectedNode IsNot Nothing AndAlso TreeView1.SelectedNode.Level > 0 Then
            Dim ligneCourante As String = TryCast(TreeView1.SelectedNode.Tag, String)
            If Not String.IsNullOrEmpty(ligneCourante) Then
                AfficherLigneDansChamps(ligneCourante)
            End If
        End If

        TreeView1.Focus()
    End Sub

    Private Sub HighlightLastRecord()

        'Déclarez et initialisez rootNode
        If TreeView1.Nodes.Count > 0 Then
            Dim rootNode As TreeNode = TreeView1.Nodes(0) ' Premier nœud racine du TreeView

            'Réinitialiser les couleurs des nœuds
            For Each node As TreeNode In rootNode.Nodes
                node.BackColor = System.Drawing.Color.White
            Next

            'Rechercher la fiche (normalisation des chaînes)
            Dim searchText As String = RemoveDiacritics(TextBox1.Text)
            Dim targetNode As TreeNode = FindNodeByText(rootNode.Nodes, searchText)

            'Sélectionner et surligner la fiche trouvée
            If targetNode IsNot Nothing Then
                TreeView1.SelectedNode = targetNode
                targetNode.BackColor = System.Drawing.Color.Yellow
                targetNode.EnsureVisible()
            Else
                MsgBox("Fiche introuvable")
            End If
        Else
            MsgBox("Aucun nœud racine trouvé dans le TreeView")
        End If

    End Sub

    'Exemple de définition de la méthode ListeDeFiches
    Private Function ObtenezLaListeDeFiches() As IEnumerable(Of Fiche)

        'Implémentez ici la logique pour obtenir les fiches, par exemple à partir d'une base de données ou d'un fichier.
        'Par exemple, vous pourriez avoir une collection statique pour l'exemple :

        Dim fiches As New List(Of Fiche) From {
        New Fiche() With {.IDUnique = "", .Nom = ""},
        New Fiche() With {.IDUnique = "", .Nom = ""}
        }

        'Ajoutez autant de fiches que nécessaire
        Return fiches

    End Function

    Private Sub SaveData()

        Try
            'Valider les contrôles
            If Validate() Then
                'Code pour sauvegarder les données ici...
                '(Exemple de code qui écrit des données ou appelle une méthode spécifique)

                MessageBox.Show("Données enregistrées avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Certains champs sont invalides. Veuillez vérifier les informations.", "Erreur de validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MessageBox.Show("Erreur lors de la sauvegarde des données : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub DesactiverTextBoxesSpecifiques()

        Dim textBoxes() As TextBox = {TextBox1, TextBox2, TextBox4, TextBox5, TextBox7, TextBox9, TextBox13, TextBox15, TextBox18, TextBox23, TextBox24, TextBox25, TextBox26, TextBox28, TextBox29, TextBox31, TextBox33}

        'Désactiver uniquement les TextBox spécifiés
        For Each txtBox As TextBox In textBoxes
            txtBox.Enabled = False
        Next

    End Sub

    Private Sub ActiverTextBoxesSpecifiques()

        Dim textBoxes() As TextBox = {TextBox1, TextBox2, TextBox4, TextBox5, TextBox7, TextBox9, TextBox13, TextBox15, TextBox18, TextBox23, TextBox24, TextBox25, TextBox26, TextBox28, TextBox29, TextBox31, TextBox33}

        'Activer uniquement les TextBox spécifiés
        For Each txtBox As TextBox In textBoxes
            txtBox.Enabled = True
        Next

    End Sub

    Public Async Sub Enregistrer(sender As Object, e As EventArgs)
        EnCreationFiche = False
        IndexFicheEnCours = -1
        IsRestoringSelection = True

        MsgBox("Événement 'Enregistrer' détecté.")
        'Code de sauvegarde des données

        CurrentNode = New TreeNode(TextBox1.Text)

        'Placez ici le code pour récupérer ou définir le nœud en utilisant TextBox1.Text
        'Vérifier si l'enregistrement concerne une nouvelle fiche
        Dim isNewEntry As Boolean = True ' Ajustez cette variable selon votre logique

        Dim nodeToSelect = FindNodeByText(TreeView1.Nodes, TextBox1.Text)

        If nodeToSelect IsNot Nothing Then
            CurrentNode = nodeToSelect
        Else
            'Afficher le message uniquement si ce n'est pas une nouvelle entrée
            If Not isNewEntry Then
                MsgBox("Aucun nœud trouvé avec ce texte. Vérifiez l’entrée.")
            End If
        End If

        'Afficher le texte du nœud actuel pour le débogage
        If CurrentNode IsNot Nothing Then
            MsgBox(CurrentNode.Text) 'Ce message ne s'affichera qu'en mode debug
        Else
            MsgBox("Le nœud est vide ou non initialisé !")
        End If

        'Assurez-vous de stocker le nœud avant toute autre opération
        If nodeToSelect IsNot Nothing Then
            CurrentNode = nodeToSelect ' Stockez le nœud avant toute autre opération
        End If

        Try

            If MessageBox.Show("Êtes-vous sûr de vouloir enregistrer les modifications ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Try
                    'Logique d'enregistrement des données uniquement si la réponse est Oui
                    'Insérer ici le code de sauvegarde effectif
                    MessageBox.Show("Enregistrement effectué avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Catch ex As Exception
                    'Gestion de l'exception
                    MessageBox.Show("Erreur lors de l'enregistrement des données : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            Else
                'Si l'utilisateur a cliqué sur Non, sortir de la procédure ou afficher un message d'annulation
                MessageBox.Show("Enregistrement annulé par l'utilisateur.", "Annulation", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            SaveData()

            ToolStripStatusLabel4.Text = "CREATION d'enregistrement (écriture dans le fichier)"

            Dim bibliotheque As New FicheArticle
            Dim NumeroDeLigne As Integer

            lit = 0 : modifié = 1 : sauvé = 0 : ajouté = 1 : supprimé = 1
            ListeToolStripMenuItem.Enabled = True : ModifierToolStripMenuItem1.Enabled = True : NouvelleficheToolStripMenuItem.Enabled = True : SupprimerToolStripMenuItem.Enabled = True
            NouveauToolStripButton.Enabled = True : EnregistrerToolStripButton.Enabled = False : ListeToolStripBouton.Enabled = False : ToolStripButton5.Enabled = True

            'Si aucun élément n'est sélectionné dans ListView1
            If ListView1.SelectedItems.Count = 0 Then
                'Afficher un message d'erreur si aucun élément n'est sélectionné
                MsgBox("Vous devez sélectionner un élément pour pouvoir le modifier !", vbExclamation, "Erreur")
                Exit Sub
            End If

            'Réinitialiser la couleur de fond de TextBox1 à sa couleur par défaut
            TextBox1.BackColor = SystemColors.Control
            'Ajouter ici les actions supplémentaires pour modifier la fiche sélectionnée

            'Si aucun élément n'est sélectionné.
            If ListBox2.Items.Contains(Trim(TextBox1.Text)) Or String.IsNullOrEmpty(Trim(TextBox1.Text)) Then
                TextBox1.BackColor = System.Drawing.Color.FromArgb(255, 255, 192)
                TextBox1.Focus()
                TextBox1.Clear()
                EnregistrerToolStripButton.Enabled = True : NouveauToolStripButton.Enabled = False : ToolStripButton5.Enabled = False : NouvelleficheToolStripMenuItem.Enabled = False : ModifierToolStripMenuItem1.Enabled = False
                Exit Sub
            End If

            'Désactiver les contrôles pendant la sauvegarde des données
            ComboBox1.Enabled = False : ComboBox2.Enabled = False : DateTimePicker1.Enabled = False : TextBox5.Enabled = False
            ListBox2.Items.Clear()

            NumeroDeLigne = ListView1.SelectedIndices(0)
            OuvrirFichier = Path.Combine(AppContext.BaseDirectory, "Librairies", ListView1.Items(NumeroDeLigne).Text)

            Dim MonFichier As New FileInfo(OuvrirFichier)

            With bibliotheque
                .Title = TextBox2.Text
                .Name = TextBox1.Text
                .Charge = TextBox4.Text
                .Institute = TextBox15.Text
                .Celebration = TextBox5.Text
                .Birth = TextBox7.Text
                .Death = TextBox9.Text
                .Otherparties = TextBox13.Text
                .Othernames = TextBox18.Text
                .Venerable = TextBox23.Text
                .Beatified = TextBox24.Text
                .Canonized = TextBox25.Text
                .Heading = TextBox26.Text
                .Patron = TextBox28.Text
                .Link = TextBox29.Text
                .Image = TextBox33.Text
                .Biography = TextBox31.Text
                .Origin = RichTextBox1.Text
            End With

            If bIsModified And Not bNeedsFurtherProcessing And MonFichier.Length > 0 Then

                Dim fileName As String = OuvrirFichier
                Dim lignes As String() = File.ReadAllLines(fileName, Encoding.UTF8)
                Dim found As Integer = -1

                For i As Integer = 0 To lignes.Length - 1
                    If lignes(i).Contains(Trim(lstOfStrings(1))) Then
                        found = i
                        Exit For
                    End If
                Next

                'Modifier - Si vous souhaitez modifier une ligne dans un fichier, vous devez lire l'intégralité du fichier et le réécrire avec la ligne modifiée.

                RaiseEvent SauvegarderEtat(Me, EventArgs.Empty)
                Dim lines As String() = File.ReadAllLines(OuvrirFichier, Encoding.UTF8)
                lines(found) = bibliotheque.Title.PadRight(18, " "c).ToString & bibliotheque.Name.PadRight(90, " "c).ToString & bibliotheque.Charge.PadRight(120, " "c).ToString & bibliotheque.Institute.PadRight(120, " "c).ToString & bibliotheque.Celebration.PadRight(120, " "c).ToString & bibliotheque.Birth.PadRight(120, " "c).ToString & bibliotheque.Death.PadRight(120, " "c).ToString & bibliotheque.Otherparties.PadRight(120, " "c).ToString & bibliotheque.Othernames.PadRight(120, " "c).ToString & bibliotheque.Venerable.PadRight(120, " "c).ToString & bibliotheque.Beatified.PadRight(120, " "c).ToString & bibliotheque.Canonized.PadRight(120, " "c).ToString & bibliotheque.Heading.PadRight(120, " "c).ToString & bibliotheque.Patron.PadRight(120, " "c).ToString & bibliotheque.Link.PadRight(120, " "c).ToString & bibliotheque.Image.PadRight(120, " "c).ToString & bibliotheque.Biography.PadRight(1200, " "c).ToString & bibliotheque.Origin.PadRight(200, " "c).ToString

                Dim result As DialogResult = MessageBox.Show("Enregistrer les données modifiées ?", "Prénommer", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
                If result = DialogResult.OK Then
                    Computer.FileSystem.DeleteFile(OuvrirFichier)
                    File.WriteAllLines(OuvrirFichier, lines, Encoding.UTF8)
                    Using fStream As New FileStream(OuvrirFichier, FileMode.Open, FileAccess.ReadWrite, FileShare.None)
                        fStream.SetLength(fStream.Length - Environment.NewLine.Length)
                    End Using

                Else

                    RaiseEvent RestaurerEtat(Me, EventArgs.Empty)
                    RaiseEvent SauvegarderEtat(Me, EventArgs.Empty)
                End If
                bIsModified = False

            Else
                'Nouvelle fiche
                Dim fileName As String = OuvrirFichier
                Dim bt As New FicheArticle With {
    .Title = TextBox2.Text,
    .Name = TextBox1.Text,
    .Charge = TextBox4.Text,
    .Institute = TextBox15.Text,
    .Celebration = TextBox5.Text,
    .Birth = TextBox7.Text,
    .Death = TextBox9.Text,
    .Otherparties = TextBox13.Text,
    .Othernames = TextBox18.Text,
    .Venerable = TextBox23.Text,
    .Beatified = TextBox24.Text,
    .Canonized = TextBox25.Text,
    .Heading = TextBox26.Text,
    .Patron = TextBox28.Text,
    .Link = TextBox29.Text,
    .Image = TextBox33.Text,
    .Biography = TextBox31.Text,
    .Origin = RichTextBox1.Text
    }

                Using fs As New FileStream(fileName, FileMode.Append)
                    Using writer As New StreamWriter(fs, Encoding.UTF8)
                        If fs.Length > 0 Then writer.WriteLine()
                        writer.Write($"{bt.Title,-18}{bt.Name,-90}{bt.Charge,-120}{bt.Institute,-120}{bt.Celebration,-120}{bt.Birth,-120}{bt.Death,-120}{bt.Otherparties,-120}{bt.Othernames,-120}{bt.Venerable,-120}{bt.Beatified,-120}{bt.Canonized,-120}{bt.Heading,-120}{bt.Patron,-120}{bt.Link,-120}{bt.Image,-120}{bt.Biography,-1200}{bt.Origin,-200}")
                    End Using
                End Using

                bNeedsFurtherProcessing = False

            End If

            ListBox2.Items.Clear()

            ListeToolStripMenuItem.Enabled = True
            ListeToolStripBouton.Enabled = True

            SetReadOnlyTextBoxes(True, TextBox1, TextBox2, TextBox4, TextBox5, TextBox7, TextBox9, TextBox13, TextBox15, TextBox18, TextBox23, TextBox24, TextBox25, TextBox26, TextBox28, TextBox29, TextBox31, TextBox33)
            RichTextBox1.ReadOnly = True

            'Nettoyer les lignes vides inutiles à la fin du fichier
            Dim chain As List(Of String) = File.ReadAllLines(OuvrirFichier).ToList()
            For i As Integer = chain.Count - 1 To 0 Step -1
                If String.IsNullOrWhiteSpace(chain(i)) Then
                    If i < chain.Count - 1 AndAlso IsNumeric(chain(i + 1).Trim().Split(" "c)(0)) Then
                        chain.RemoveAt(i)
                    End If
                End If
            Next
            Await Tasks.Task.Run(Sub()
                                     File.WriteAllLines(OuvrirFichier, chain, Encoding.UTF8)
                                 End Sub)
            If chain.Count > 0 Then chain.Add("")

            InitializeEvents()

            ListeToolStripMenuItem.PerformClick()

            ListeToolStripMenuItem.Enabled = False
            ListeToolStripBouton.Enabled = False

            userInput = TextBox1.Text.Trim()
            'Mettre à jour l'affichage en fonction de l'état (modification ou nouvelle fiche)
            If bIsModified Then 'Modification
                SelectNodeByText(CurrentNode.Text)
                SelectionNode()
            ElseIf bNeedsFurtherProcessing Then 'Nouvelle fiche
                SelectNodeByText(userInput)
                SelectionNode()
            End If

        Catch ex As IOException
            'Attrapez l'IOException générée si la partie spécifiée du fichier est verrouillée.
            MessageBox.Show($"{ex.GetType().Name}: L'opération d'écriture pourrait ne pas être effectuée parce que la partie spécifiée du fichier est verrouillée.")
        Catch ex As NullReferenceException
            MessageBox.Show("NullReferenceException: " & ex.Message)
            MessageBox.Show("Stack Trace: " & vbCrLf & ex.StackTrace)
        Catch ex As Exception
            'Code qui réagit à toute autre exception.
            'Afficher le message de l'exception.
            MessageBox.Show(ex.Message)
        Finally
            'Code qui s'exécute toujours, qu'une exception soit levée ou non.
            LabelNotification.Text = "L'exécution du processus est terminée."
            LabelNotification.Visible = True

        End Try

    End Sub

    Private Sub SelectionNode()
        '*** PARTIE 1 : Votre code existant pour récupérer OuvrirFichier et FileOne ***
        Dim NombreDeLignes As Integer
        NombreDeLignes = ListView1.SelectedIndices(0)

        OuvrirFichier = Path.Combine(AppContext.BaseDirectory, "Librairies", ListView1.Items(NombreDeLignes).Text)

        Dim foo As String
        If TreeView1.SelectedNode IsNot Nothing Then
            foo = TreeView1.SelectedNode.Text
            For i As Integer = 0 To ListBox2.Items.Count - 1
                If ListBox2.Items(i).ToString = foo Then
                    Dim monfichier() As String = File.ReadAllLines(OuvrirFichier, Encoding.UTF8)
                    FileOne = monfichier(i).ToString
                End If
            Next
        Else
            'Gérer le cas où aucun nœud n'est sélectionné. 
            'Vous pouvez afficher un message d'erreur, ne rien faire, ou autre.

            MessageBox.Show("Veuillez sélectionner un nœud dans l'arborescence.",
                                             "Erreur de sélection",
                                             MessageBoxButtons.OK,
                                             MessageBoxIcon.Warning)
        End If

        If TreeView1.SelectedNode IsNot Nothing Then
            Dim readTexte() As String = File.ReadAllLines(OuvrirFichier, Encoding.UTF8)
            Dim t As String
            For Each t In readTexte
                If t.Contains(TreeView1.SelectedNode.Text) AndAlso t.Equals(FileOne.ToString) Then
                    TextBox2.Text = Trim(Mid(t, 1, 18))
                    TextBox1.Text = Trim(Mid(t, 19, 90))
                    TextBox4.Text = Trim(Mid(t, 109, 120))
                    TextBox15.Text = Trim(Mid(t, 229, 120))
                    TextBox5.Text = Trim(Mid(t, 349, 120))
                    TextBox7.Text = Trim(Mid(t, 469, 120))
                    TextBox9.Text = Trim(Mid(t, 589, 120))
                    TextBox13.Text = Trim(Mid(t, 709, 120))
                    TextBox18.Text = Trim(Mid(t, 829, 120))
                    TextBox23.Text = Trim(Mid(t, 949, 120))
                    TextBox24.Text = Trim(Mid(t, 1069, 120))
                    TextBox25.Text = Trim(Mid(t, 1189, 120))
                    TextBox26.Text = Trim(Mid(t, 1309, 120))
                    TextBox28.Text = Trim(Mid(t, 1429, 120))
                    TextBox29.Text = Trim(Mid(t, 1549, 120))
                    TextBox33.Text = Trim(Mid(t, 1669, 120))
                    TextBox31.Text = Trim(Mid(t, 1789, 1200))
                    RichTextBox1.Text = Trim(Mid(t, 2989, 200))
                    Exit For 'Ajoutez un Exit For ici une fois la ligne trouvée
                End If
            Next
        End If
        '*** FIN DE LA PARTIE 1 ***

        '*** PARTIE 2 : Le nouveau code simplifié pour le PictureBox (CORRIGÉ EN VB.NET) ***
        'Libérer les ressources de l'image précédente si elle existe
        If PictureBox1.Image IsNot Nothing Then
            PictureBox1.Image.Dispose()
            PictureBox1.Image = Nothing
        End If

        If Not String.IsNullOrWhiteSpace(TextBox33.Text) Then
            subst = TextBox33.Text.Substring(0, 1)
            Dim imagePath As String = Path.Combine(AppContext.BaseDirectory, "Images", subst, TextBox33.Text)

            Console.WriteLine($"Chemin de l'image : '{imagePath}'")

            Try
                If File.Exists(imagePath) Then
                    PictureBox1.Image = Image.FromFile(imagePath)
                Else
                    MessageBox.Show($"Le fichier image '{imagePath}' n'existe pas.",
                      "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning,
                      MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly)
                    PictureBox1.Image = Image_16x_1 ' Assurez-vous que Image_16x_1 est défini
                End If
            Catch ex As ArgumentException
                MessageBox.Show($"Erreur de format d'image pour '{imagePath}': {ex.Message}",
                      "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error,
                      MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly)
                PictureBox1.Image = Image_16x_1
            Catch ex As OutOfMemoryException
                MessageBox.Show($"Impossible de charger l'image '{imagePath}'. Fichier corrompu ou trop volumineux.",
                      "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error,
                      MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly)
                PictureBox1.Image = Image_16x_1
            Catch ex As Exception
                MessageBox.Show($"Erreur inattendue lors du chargement de '{imagePath}': {ex.Message}",
                      "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error,
                      MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly)
            End Try
        Else
            PictureBox1.Image = Image_16x_1
        End If
        '*** FIN DE LA PARTIE 2 ***
    End Sub

    <DllImport("user32.dll", CharSet:=CharSet.Auto, SetLastError:=True)>
    Private Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr
    End Function

    Private Const WM_LBUTTONDOWN As Integer = &H201
    Private Const WM_LBUTTONUP As Integer = &H202

    Private Sub ForcerSelectionNode(node As TreeNode)

        If node IsNot Nothing Then
            TreeView1.SelectedNode = node 'Sélection du nœud directement
            TreeView1.Focus() 'Force le focus sur le TreeView
            TreeView1.Refresh() 'Rafraîchit l'affichage
        End If

    End Sub

    Private Sub RechercherEtSelectionnerNoeudDansCollection(parentNode As TreeNodeCollection, texteRecherche As String)

        For Each NodX As TreeNode In parentNode
            If NodX.Text = texteRecherche Then
                TreeView1.SelectedNode = NodX   'Sélection du nœud correspondant
                TreeView1.Focus()               'Mise au focus sur le TreeView
                Exit Sub                        'Arrêt de la recherche une fois trouvé
            End If

            'Recherche dans les enfants du nœud actuel
            If NodX.Nodes.Count > 0 Then
                RechercherEtSelectionnerNoeudDansCollection(NodX.Nodes, texteRecherche)
            End If
        Next

    End Sub

    Private Sub HighlightNode(treeView As TreeView, targetNode As TreeNode)

        'Réinitialiser les couleurs de tous les nœuds récursivement
        ResetNodeColors(treeView.Nodes)

        'Surligner le nœud cible
        If targetNode IsNot Nothing Then
            targetNode.BackColor = System.Drawing.Color.Yellow
            treeView.SelectedNode = targetNode
            targetNode.EnsureVisible()
        End If

    End Sub

    'Méthode pour réinitialiser les couleurs des nœuds (récursive)
    Private Sub ResetNodeColors(nodes As TreeNodeCollection)

        For Each node As TreeNode In nodes
            'Réinitialiser les couleurs du nœud actuel
            node.BackColor = System.Drawing.Color.White
            node.ForeColor = System.Drawing.Color.Black

            'Si le nœud a des enfants, réinitialiser leurs couleurs également
            If node.Nodes.Count > 0 Then
                ResetNodeColors(node.Nodes) ' Appel récursif pour les sous-nœuds
            End If
        Next

    End Sub

    Private Sub ModifierToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ModifierToolStripMenuItem1.Click

        EnCreationFiche = False

        IndexFicheEnCours = If(ListView1.SelectedIndices.Count > 0, ListView1.SelectedIndices(0), -1)

        ToolStripStatusLabel4.Text = "MODIFICATION d'enregistrement (correction dans le fichier)"

        bIsModified = True

        Dim NumeroDeLigne As Integer

        lit = 0 : modifié = 0 : sauvé = 1 : ajouté = 0 : supprimé = 0
        ListeToolStripMenuItem.Enabled = False : ModifierToolStripMenuItem1.Enabled = False : NouvelleficheToolStripMenuItem.Enabled = False : SupprimerToolStripMenuItem.Enabled = False
        NouveauToolStripButton.Enabled = False : EnregistrerToolStripButton.Enabled = True : ListeToolStripBouton.Enabled = False : ToolStripButton5.Enabled = False

        'Si aucun élément n'est sélectionné.
        If ListView1.SelectedItems.Count = 0 Then
            MessageBox.Show("Vous devez sélectionner un élément pour pouvoir le modifier !", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Else
            ComboBox1.Enabled = True : ComboBox2.Enabled = True : DateTimePicker1.Enabled = True

            SetReadOnlyTextBoxes(False, TextBox1, TextBox2, TextBox4, TextBox5, TextBox7, TextBox9, TextBox13, TextBox15, TextBox18, TextBox23, TextBox24, TextBox25, TextBox26, TextBox28, TextBox29, TextBox31, TextBox33)
            RichTextBox1.ReadOnly = False

            NumeroDeLigne = ListView1.SelectedIndices(0)
            OuvrirFichier = Path.Combine(AppContext.BaseDirectory, "Librairies", ListView1.Items(NumeroDeLigne).Text)

            lstOfStrings = {TextBox2.Text, TextBox1.Text, TextBox4.Text, TextBox15.Text, TextBox5.Text, TextBox7.Text, TextBox9.Text, TextBox13.Text, TextBox18.Text, TextBox23.Text, TextBox24.Text, TextBox25.Text, TextBox26.Text, TextBox28.Text, TextBox29.Text, TextBox33.Text, TextBox31.Text, RichTextBox1.Text}

            ListBox2.Items.Clear()

        End If

    End Sub

    Private Sub SupprimerToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SupprimerToolStripMenuItem.Click

        Dim NombreDeLignes As Integer
        Dim NumeroDeLigne As Integer

        EnCreationFiche = False

        ToolStripStatusLabel4.Text = "SUPPRESSION d'enregistrement (effacement dans le fichier)"

        lit = 0 : modifié = 0 : sauvé = 0 : ajouté = 0 : supprimé = 1
        ListeToolStripMenuItem.Enabled = False : ModifierToolStripMenuItem1.Enabled = False : NouvelleficheToolStripMenuItem.Enabled = False : SupprimerToolStripMenuItem.Enabled = True
        NouveauToolStripButton.Enabled = False : EnregistrerToolStripButton.Enabled = False : ListeToolStripBouton.Enabled = False : ToolStripButton5.Enabled = False

        If ListView1.SelectedItems.Count > 0 Then

            If TreeView1.Nodes.Count = 1 Then
                Dim message As String =
"Conseil : supprimez de préférence le fichier à l’aide de l’Explorateur de fichiers ou à partir du menu principal Fichiers de Prénommer, sélectionnez le sous-menu Supprimer."
                Dim caption As String = "Prénommer"
                MessageBox.Show(message, caption,
                     MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

            ComboBox1.Enabled = False : ComboBox2.Enabled = False : DateTimePicker1.Enabled = False

            NombreDeLignes = ListView1.SelectedIndices(0) 'Index de l'élément sélectionné dans ListView1

            Dim result = MessageBox.Show($"Vous êtes sur le point de  supprimer l'enregistrement : {TextBox1.Text.Trim} {vbCrLf} Êtes-vous sûr de vouloir continuer ?", "Confirmation de suppression", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

            If result = vbOK Then

                Position = TreeView1.SelectedNode.Index

                For i As Integer = 0 To ListBox2.Items.Count - 1
                    If ListBox2.Items(i).ToString.Contains(Trim(TextBox1.Text)) Then
                        IndexEnreg = i
                        Exit For
                    End If
                Next

                ListBox2.SelectedItems.Clear()

                OuvrirFichier = Path.Combine(AppContext.BaseDirectory, "Librairies", ListView1.Items(NombreDeLignes).Text)
                OuvrirTemporaire = Path.Combine(AppContext.BaseDirectory, "Temp", Path.GetFileNameWithoutExtension(ListView1.Items(NombreDeLignes).Text) & ".tmp")

                Dim fileName As String = OuvrirFichier
                Dim someString As String = Trim(TextBox1.Text)
                Dim lignes As String() = File.ReadAllLines(fileName, Encoding.UTF8)
                Dim found As Integer = -1

                For i As Integer = 0 To lignes.Length - 1
                    If lignes(i).Contains(someString) Then
                        found = i
                        Exit For
                    End If
                Next

                Dim delLine As Integer = found + 1
                Dim lines As List(Of String) = File.ReadAllLines(OuvrirFichier, Encoding.UTF8).ToList
                lines.RemoveAt(delLine - 1)
                File.WriteAllText(OuvrirTemporaire, String.Join(Environment.NewLine, lines), Encoding.UTF8)

                Try

                    Computer.FileSystem.DeleteFile(
OuvrirFichier,
UIOption.OnlyErrorDialogs,
RecycleOption.SendToRecycleBin,
UICancelOption.DoNothing)

                Catch ex As Exception
                    Dim msgBoxResult = MsgBox(ex.Message)
                End Try

                Computer.FileSystem.RenameFile(OuvrirTemporaire, ListView1.Items(NombreDeLignes).Text)

            Else

                Exit Sub

            End If

        End If

        Dim FileToMove As String = Path.Combine(AppContext.BaseDirectory, "Temp", ListView1.Items(NombreDeLignes).Text)
        Dim MoveLocation As String = Path.Combine(AppContext.BaseDirectory, "Librairies", ListView1.Items(NombreDeLignes).Text)

        If File.Exists(FileToMove) Then
            File.Move(FileToMove, MoveLocation)
        End If

        InitializeEvents()

        NumeroDeLigne = ListView1.SelectedIndices(0)
        OuvrirFichier = Path.Combine(AppContext.BaseDirectory, "Librairies", ListView1.Items(NumeroDeLigne).Text)
        OuvrirXML = Path.Combine(AppContext.BaseDirectory, "Temp", Path.GetFileNameWithoutExtension(ListView1.Items(NumeroDeLigne).Text) & ".xml")

        Dim root = New TreeNode("Librairie")
        Dim v = TreeView1.Nodes.Add(root)

        ListBox2.Items.Clear()

        Dim readText() As String = File.ReadAllLines(OuvrirFichier, Encoding.UTF8)
        Dim s As String
        For Each s In readText
            TextBox2.Text = Trim(Mid(s, 1, 18))
            TextBox1.Text = Trim(Mid(s, 19, 90))
            TextBox4.Text = Trim(Mid(s, 109, 120))
            TextBox15.Text = Trim(Mid(s, 229, 120))
            TextBox5.Text = Trim(Mid(s, 349, 120))
            TextBox7.Text = Trim(Mid(s, 469, 120))
            TextBox9.Text = Trim(Mid(s, 589, 120))
            TextBox13.Text = Trim(Mid(s, 709, 120))
            TextBox18.Text = Trim(Mid(s, 829, 120))
            TextBox23.Text = Trim(Mid(s, 949, 120))
            TextBox24.Text = Trim(Mid(s, 1069, 120))
            TextBox25.Text = Trim(Mid(s, 1189, 120))
            TextBox26.Text = Trim(Mid(s, 1309, 120))
            TextBox28.Text = Trim(Mid(s, 1429, 120))
            TextBox29.Text = Trim(Mid(s, 1549, 120))
            TextBox33.Text = Trim(Mid(s, 1669, 120))
            TextBox31.Text = Trim(Mid(s, 1789, 1200))
            RichTextBox1.Text = Trim(Mid(s, 2989, 200))

            Dim node As TreeNode = TreeView1.Nodes(0)
            TreeView1.Nodes(0).Nodes.Add(New TreeNode(Trim(TextBox1.Text)))
            ListBox2.Items.Add(TextBox1.Text)
        Next

        TreeView1.ExpandAll()
        TreeView1.Sort()

        Dim C As New Class5
        C.SauveTreeView(TreeView1, OuvrirXML)
        C.ChargeTreeView(TreeView1, OuvrirXML)

        Dim FichierInfo As New FileInfo(OuvrirFichier)
        Dim TailleFichier As Integer = CInt(FichierInfo.Length)

        If Not TailleFichier = 0 Then
            TreeView1.Focus()

            'Vérifier s'il y a des nœuds dans le TreeView
            If TreeView1.Nodes.Count > 0 Then
                'Vérifier si le premier nœud parent a des sous-nœuds
                If TreeView1.Nodes(0).Nodes.Count > 0 Then
                    'Sélectionner le premier sous-nœud du premier nœud parent
                    TreeView1.SelectedNode = TreeView1.Nodes(0).Nodes(0)
                Else
                    'Si aucun sous-nœud n'existe, sélectionner le premier nœud parent
                    TreeView1.SelectedNode = TreeView1.Nodes(0)
                End If
            Else
                'Si aucun nœud n'existe, afficher un message ou exécuter une autre logique
                MessageBox.Show("Aucun nœud disponible pour la sélection.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

            'Clear le TextBox après la sélection
            TextBox31.Clear()
        End If

        Dim foo As String
        foo = TreeView1.SelectedNode.Text
        For i As Integer = 0 To ListBox2.Items.Count - 1
            If ListBox2.Items(i).ToString = foo Then
                Dim monfichier() As String = File.ReadAllLines(OuvrirFichier, Encoding.UTF8)
                FileOne = monfichier(i).ToString
            End If
        Next

        If TreeView1.SelectedNode IsNot Nothing Then
            Dim readTexte() As String = File.ReadAllLines(OuvrirFichier, Encoding.UTF8)
            Dim u As String
            For Each u In readTexte
                If u.Contains(TreeView1.SelectedNode.Text) And u.Equals(value:=FileOne.ToString) Then
                    TextBox2.Text = Trim(Mid(u, 1, 18))
                    TextBox1.Text = Trim(Mid(u, 19, 90))
                    TextBox4.Text = Trim(Mid(u, 109, 120))
                    TextBox15.Text = Trim(Mid(u, 229, 120))
                    TextBox5.Text = Trim(Mid(u, 349, 120))
                    TextBox7.Text = Trim(Mid(u, 469, 120))
                    TextBox9.Text = Trim(Mid(u, 589, 120))
                    TextBox13.Text = Trim(Mid(u, 709, 120))
                    TextBox18.Text = Trim(Mid(u, 829, 120))
                    TextBox23.Text = Trim(Mid(u, 949, 120))
                    TextBox24.Text = Trim(Mid(u, 1069, 120))
                    TextBox25.Text = Trim(Mid(u, 1189, 120))
                    TextBox26.Text = Trim(Mid(u, 1309, 120))
                    TextBox28.Text = Trim(Mid(u, 1429, 120))
                    TextBox29.Text = Trim(Mid(u, 1549, 120))
                    TextBox33.Text = Trim(Mid(u, 1669, 120))
                    TextBox31.Text = Trim(Mid(u, 1789, 1200))
                    RichTextBox1.Text = Trim(Mid(u, 2989, 200))
                    Exit For
                End If
            Next
        End If

        If String.IsNullOrEmpty(TextBox33.Text) Then
            PictureBox1.Image = Image_16x_1
        Else
            Dim literal As String = TextBox33.Text
            subst = literal.Substring(0, 1)
            PictureBox1.ImageLocation = Path.Combine(AppContext.BaseDirectory, "Images", subst)

            Dim id As String = TextBox33.Text
            Dim folder As String = Path.Combine(AppContext.BaseDirectory, "Images", subst)
            Dim filename As String = Path.Combine(folder, id)
            Try

                Using fs As FileStream = File.OpenRead(filename)
                    PictureBox1.Image = Image.FromStream(fs)
                End Using

            Catch ex As Exception
                Dim msg As String = "Nom de fichier : " & filename &
Environment.NewLine & Environment.NewLine &
                       "Exception : " & ex.ToString
                MessageBox.Show(msg, "Erreur lors de l'ouverture du fichier image.")
            End Try

        End If

        SetReadOnlyTextBoxes(True, TextBox1, TextBox2, TextBox4, TextBox5, TextBox7, TextBox9, TextBox13, TextBox15, TextBox18, TextBox23, TextBox24, TextBox25, TextBox26, TextBox28, TextBox29, TextBox31, TextBox33)
        RichTextBox1.ReadOnly = True

        NouveauToolStripButton.Enabled = True : ToolStripButton5.Enabled = True : NouvelleficheToolStripMenuItem.Enabled = True : ModifierToolStripMenuItem1.Enabled = True

        Dim NbLine As Integer = 0
        Dim filePath As String = OuvrirFichier 'Assurez-vous que ce chemin est correct

        If File.Exists(filePath) Then
            Using SR As New StreamReader(filePath)
                While Not SR.EndOfStream
                    Dim v5 = SR.ReadLine()
                    If Not String.IsNullOrWhiteSpace(v5) Then
                        NbLine += 1
                    End If
                End While
            End Using
        Else
            MessageBox.Show("Le fichier spécifié n'existe pas.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

        'Mettre à jour le compteur après chaque suppression
        ToolStripTextBox1.Text = CStr(CompterTousLesEnfants(TreeView1.Nodes(0)))

        If Not TailleFichier = 0 Then
            TreeView1.Focus()

            If TreeView1.Nodes.Count > 0 Then
                'Si le TreeView a des nœuds
                Dim SelectedRootNode = TreeView1.Nodes(0) ' Premier nœud parent

                If SelectedRootNode.Nodes.Count > 0 Then
                    'Sélectionner le premier sous-nœud s'il y en a
                    TreeView1.SelectedNode = SelectedRootNode.Nodes(0)
                Else
                    'Sinon, sélectionner le nœud parent lui-même
                    TreeView1.SelectedNode = SelectedRootNode
                End If

                TextBox31.Clear()
            Else
                'Si aucun nœud n'existe, afficher un message ou exécuter une autre logique
                MessageBox.Show("Aucun nœud disponible pour la sélection.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End If

        If TreeView1.Nodes.Count > 0 Then
            Dim SelectedRootNode = TreeView1.Nodes(0) 'Premier nœud parent "Librairies"

            If SelectedRootNode.Nodes.Count = 0 Then
                'Si "Librairies" n'a plus de sous-nœuds, on le supprime lui-même
                TreeView1.Nodes.Remove(SelectedRootNode)
            End If
        End If

    End Sub

    Public Function CompterTousLesEnfants(noeud As TreeNode) As Integer

        Dim total As Integer = noeud.Nodes.Count
        For Each enfant As TreeNode In noeud.Nodes
            total += CompterTousLesEnfants(enfant)
        Next
        Return total

    End Function

    'Recursive function to find a control by name anywhere in the form
    Private Function FindControlRecursive(parent As System.Windows.Forms.Control, name As String) As System.Windows.Forms.Control
        For Each ctrl As System.Windows.Forms.Control In parent.Controls
            If ctrl.Name.Equals(name, StringComparison.OrdinalIgnoreCase) Then
                Return ctrl
            End If
            'Search inside child containers
            Dim found As System.Windows.Forms.Control = FindControlRecursive(ctrl, name)
            If found IsNot Nothing Then
                Return found
            End If
        Next
        Return Nothing
    End Function


    Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs) Handles ToolStripButton2.Click
        ' UP - PREVIOUS
        If TreeView1.SelectedNode Is Nothing Then Exit Sub

        Dim prevNode As TreeNode = TreeView1.SelectedNode.PrevVisibleNode
        If prevNode Is Nothing Then Exit Sub

        TreeView1.SelectedNode = prevNode

        If prevNode.Level = 0 OrElse prevNode.Text = "Librairie" Then
            Exit Sub
        End If

        Dim ligne As String = TryCast(prevNode.Tag, String)
        If Not String.IsNullOrEmpty(ligne) Then
            AfficherLigneDansChamps(ligne)
        End If
    End Sub

    Private Sub ToolStripButton3_Click(sender As Object, e As EventArgs) Handles ToolStripButton3.Click
        If _chargementEnCours OrElse TreeView1.SelectedNode Is Nothing Then Exit Sub

        Dim nextNode As TreeNode = TreeView1.SelectedNode.NextVisibleNode
        If nextNode Is Nothing Then Exit Sub

        TreeView1.SelectedNode = nextNode

        If nextNode.Level > 0 AndAlso nextNode.Text <> "Librairie" Then
            Dim ligne As String = TryCast(nextNode.Tag, String)
            If Not String.IsNullOrEmpty(ligne) Then
                AfficherLigneDansChamps(ligne)
            End If
        End If
    End Sub

    Private Sub ToolStripMenuItem2_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem2.Click
        Dim st As String
        Dim ndl As Integer

        If ListView1.SelectedItems.Count = 0 Then
            MsgBox("Vous devez sélectionner un élément pour pouvoir afficher les propriétés de celui-ci !",
                                          MsgBoxStyle.OkOnly Or MsgBoxStyle.Exclamation, "Erreur")
        Else
            ndl = ListView1.SelectedIndices(0)
            Dim Ofile As String = Path.Combine(AppContext.BaseDirectory, "Librairies", ListView1.Items(ndl).Text)

            Dim info As FileInfo = Computer.FileSystem.GetFileInfo(Ofile)

            st = "Dossier : " + info.DirectoryName + vbCrLf
            st = st + "Nom complet : " + info.FullName + vbCrLf
            st = st + "Nom du fichier : " + info.Name + vbCrLf
            st = st + "Taille du fichier : " + info.Length.ToString + " octets" + vbCrLf
            st = st + "Attributs : " + info.Attributes.ToString + vbCrLf
            st = st + "Date de création : " + CStr(info.CreationTime) + vbCrLf
            st = st + "Dernier accès : " + CStr(info.LastAccessTime) + vbCrLf
            st = st + "Dernière sauvegarde : " + CStr(info.LastWriteTime) + vbCrLf
            MessageBox.Show(st, My.Application.Info.Title)
        End If

    End Sub

    Private Sub ListeToolStripButton_Click(sender As Object, e As EventArgs) Handles ListeToolStripBouton.Click

        TreeView1.Visible = True

        ToolStripButton1.Enabled = True
        ToolStripButton4.Enabled = True

        ListeToolStripMenuItem.PerformClick()

    End Sub

    Private Sub NouveauToolStripButton_Click(sender As Object, e As EventArgs) Handles NouveauToolStripButton.Click

        NouvelleficheToolStripMenuItem.PerformClick()

    End Sub

    Private Sub TextBox31_TextChanged(sender As Object, e As EventArgs) Handles TextBox31.TextChanged

        EnableOrDisableControls()

        bIsModified = True

        Dim testString As String = TextBox31.Text

        Dim testLen As Integer = Len(testString)
        ToolStripStatusLabel5.Text = $"{Len(TextBox31.Text)} bytes"

    End Sub

    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged

        If lit = 0 Then
            TextBox5.Text = DateTimePicker1.Value.ToString("d MMMM")
        End If

    End Sub

    Private Sub ToolStripButton5_Click(sender As Object, e As EventArgs) Handles ToolStripButton5.Click

        ModifierToolStripMenuItem1.PerformClick()

    End Sub

    Private Sub PictureBox1_DoubleClick(sender As Object, e As EventArgs) Handles PictureBox1.DoubleClick

        If EnregistrerToolStripButton.Enabled Then

            PictureBox1.Image = GetImgOFD(Me, PictureBox1)
            TextBox33.Text = Path.GetFileName(FileNameImage)
        Else
            MsgBox("Important : veuillez modifier ou éditer les données de l'enregistreement sélectionné !")
            Exit Sub
        End If

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

        'Vérifier si une image est actuellement chargée dans le PictureBox
        If IsNothing(PictureBox1.Image) OrElse PictureBox1.Image Is Image_16x_1 Then
            MessageBox.Show("Aucune image disponible à afficher.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        'Charger le fichier image en fonction de TextBox33
        Dim literal As String = TextBox33.Text
        subst = If(literal.Length > 0, literal.Substring(0, 1), "")
        Dim Sfichier As String = Path.Combine(AppContext.BaseDirectory, "Images", subst, TextBox33.Text)

        'Vérifier si le fichier existe
        If Not File.Exists(Sfichier) Then
            MessageBox.Show("Le fichier image spécifié n'existe pas.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        'Créer une nouvelle instance de la fenêtre popup et afficher l'image
        Dim frm As New Popup()
        Try
            Dim MyImage As New Bitmap(Sfichier)
            frm.PictureBox1.Image = MyImage
            frm.PictureBox1.SizeMode = PictureBoxSizeMode.Zoom 'Ajuster selon vos besoins
            frm.ShowDialog(Me)
        Catch ex As Exception
            MessageBox.Show("Erreur lors du chargement de l'image : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub ToolStripMenuItem5_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem5.Click

        'On quitte TOTALEMENT l'application.
        Close()

    End Sub

    Private Sub ToolStripMenuItem4_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem4.Click

        'On cache la fenêtre.
        Hide()

    End Sub

    Private Sub ToolStripMenuItem3_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem3.Click

        'On affiche la fenêtre.
        Show()

    End Sub

    Private Sub AfficherLaideToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AfficherLaideToolStripMenuItem.Click
        Try
            ' Retrait du dossier "Aide" : le PDF est a la racine
            Dim pdfPath As String = Path.Combine(AppContext.BaseDirectory, "Prenommer.pdf")

            If File.Exists(pdfPath) Then
                Dim psi As New ProcessStartInfo() With {
                .FileName = pdfPath,
                .UseShellExecute = True
            }
                Process.Start(psi)
            Else
                MessageBox.Show("Le fichier d'aide PDF est introuvable a l'adresse suivante :" & vbCrLf & pdfPath,
                            "Fichier d'aide manquant",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MessageBox.Show($"Erreur lors de l'ouverture du fichier d'aide : {ex.Message}",
                        "Erreur",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub TreeView1_KeyDown(sender As Object, e As KeyEventArgs) Handles TreeView1.KeyDown
        Select Case e.KeyCode
            Case Keys.Down
                GérerDescente()
            Case Keys.Up
                GérerMontée()
            Case Keys.Home
                AllerAuDébut()
            Case Keys.End
                AllerÀLaFin()
            Case Else
                ' Do nothing for other keys
        End Select
    End Sub

    Private Sub AllerAuDébut()

        Dim TotalNodesInTree As Integer = TreeView1.GetNodeCount(True)
        Dim NombreDeLignes As Integer

        If TreeView1.SelectedNode.Level = 0 Or TreeView1.SelectedNode.Text = "Librairie" Then Exit Sub
        If ListView1.SelectedItems.Count > 0 Then
            NombreDeLignes = ListView1.SelectedIndices(0)
            OuvrirFichier = Path.Combine(AppContext.BaseDirectory, "Librairies", ListView1.Items(NombreDeLignes).Text)

            Dim firstNode As TreeNode = TreeView1.Nodes(0).Nodes(0)

            For i As Integer = 0 To ListBox2.Items.Count - 1
                Foo = firstNode.Text
                If ListBox2.Items(i).ToString = Foo Then
                    Dim monfichier() As String = File.ReadAllLines(OuvrirFichier, Encoding.UTF8)
                    FileOne = monfichier(i).ToString
                End If
            Next

            Dim readTexte() As String = File.ReadAllLines(OuvrirFichier, Encoding.UTF8)
            Dim v As String

            For Each v In readTexte
                If v.Contains(firstNode.Text) And v.Equals(value:=FileOne.ToString) Then
                    TextBox2.Text = Trim(Mid(v, 1, 18))
                    TextBox1.Text = Trim(Mid(v, 19, 90))
                    TextBox4.Text = Trim(Mid(v, 109, 120))
                    TextBox15.Text = Trim(Mid(v, 229, 120))
                    TextBox5.Text = Trim(Mid(v, 349, 120))
                    TextBox7.Text = Trim(Mid(v, 469, 120))
                    TextBox9.Text = Trim(Mid(v, 589, 120))
                    TextBox13.Text = Trim(Mid(v, 709, 120))
                    TextBox18.Text = Trim(Mid(v, 829, 120))
                    TextBox23.Text = Trim(Mid(v, 949, 120))
                    TextBox24.Text = Trim(Mid(v, 1069, 120))
                    TextBox25.Text = Trim(Mid(v, 1189, 120))
                    TextBox26.Text = Trim(Mid(v, 1309, 120))
                    TextBox28.Text = Trim(Mid(v, 1429, 120))
                    TextBox29.Text = Trim(Mid(v, 1549, 120))
                    TextBox33.Text = Trim(Mid(v, 1669, 120))
                    TextBox31.Text = Trim(Mid(v, 1789, 1200))
                    RichTextBox1.Text = Trim(Mid(v, 2989, 200))
                End If
            Next

            If TextBox33.Text = "" Then
                PictureBox1.Image = Image_16x_1
            Else
                Dim literal As String = TextBox33.Text
                subst = literal.Substring(0, 1)
                PictureBox1.ImageLocation = Path.Combine(AppContext.BaseDirectory, "Images", subst, TextBox33.Text)

                Dim id As String = TextBox33.Text
                Dim folder As String = Path.Combine(AppContext.BaseDirectory, "Images", subst)
                Dim filename As String = Path.Combine(folder, id)
                Try
                    Using fs As New FileStream(filename, FileMode.Open)
                        PictureBox1.Image = New Bitmap(Image.FromStream(fs))
                    End Using
                Catch ex As Exception
                    Dim msg As String = "Filename: " & filename &
                Environment.NewLine & Environment.NewLine &
                "Exception : " & ex.ToString
                    MessageBox.Show(msg, "Erreur lors de l'ouverture du fichier image.")
                End Try

            End If

        End If
    End Sub

    Private Sub GérerDescente()

        If TreeView1.SelectedNode Is Nothing Then Return

        Dim TotalNodesInTree As Integer = TreeView1.GetNodeCount(True)
        Dim NombreDeLignes As Integer

        If TreeView1.SelectedNode.Level = 0 Or TreeView1.SelectedNode.Text = "Librairie" Then Return

        If TreeView1.SelectedNode.Index + 1 > ListBox2.Items.Count - 1 Then Return

        If ListView1.SelectedItems.Count > 0 Then

            NombreDeLignes = ListView1.SelectedIndices(0)
            OuvrirFichier = Path.Combine(AppContext.BaseDirectory, "Librairies", ListView1.Items(NombreDeLignes).Text)

            Dim lastNode As TreeNode = TreeView1.Nodes(TreeView1.Nodes.Count - 1).Nodes(TreeView1.Nodes(TreeView1.Nodes.Count - 1).Nodes.Count - 1)

            For i As Integer = 0 To ListBox2.Items.Count - 1
                Foo = TreeView1.Nodes(0).Nodes(TreeView1.SelectedNode.Index + 1).Text
                If ListBox2.Items(i).ToString = Foo Then
                    Dim monfichier() As String = File.ReadAllLines(OuvrirFichier, Encoding.UTF8)
                    FileOne = monfichier(i).ToString
                End If
            Next

            Dim readTexte() As String = File.ReadAllLines(OuvrirFichier, Encoding.UTF8)
            Dim t As String
            For Each t In readTexte
                If lastNode.IsSelected Then Exit Sub
                If t.Contains(TreeView1.Nodes(0).Nodes(TreeView1.SelectedNode.Index + 1).Text) And t.Equals(value:=FileOne.ToString) Then
                    TextBox2.Text = Trim(Mid(t, 1, 18))
                    TextBox1.Text = Trim(Mid(t, 19, 90))
                    TextBox4.Text = Trim(Mid(t, 109, 120))
                    TextBox15.Text = Trim(Mid(t, 229, 120))
                    TextBox5.Text = Trim(Mid(t, 349, 120))
                    TextBox7.Text = Trim(Mid(t, 469, 120))
                    TextBox9.Text = Trim(Mid(t, 589, 120))
                    TextBox13.Text = Trim(Mid(t, 709, 120))
                    TextBox18.Text = Trim(Mid(t, 829, 120))
                    TextBox23.Text = Trim(Mid(t, 949, 120))
                    TextBox24.Text = Trim(Mid(t, 1069, 120))
                    TextBox25.Text = Trim(Mid(t, 1189, 120))
                    TextBox26.Text = Trim(Mid(t, 1309, 120))
                    TextBox28.Text = Trim(Mid(t, 1429, 120))
                    TextBox29.Text = Trim(Mid(t, 1549, 120))
                    TextBox33.Text = Trim(Mid(t, 1669, 120))
                    TextBox31.Text = Trim(Mid(t, 1789, 1200))
                    RichTextBox1.Text = Trim(Mid(t, 2989, 200))
                    Exit For
                End If
            Next
        End If

        If String.IsNullOrEmpty(TextBox33.Text) Then
            PictureBox1.Image = Image_16x_1
        Else
            Dim literal As String = TextBox33.Text
            subst = literal.Substring(0, 1)
            PictureBox1.ImageLocation = Path.Combine(AppContext.BaseDirectory, "Images", subst, TextBox33.Text)

            Dim id As String = TextBox33.Text
            Dim folder As String = Path.Combine(AppContext.BaseDirectory, "Images", subst)
            Dim filename As String = Path.Combine(folder, id)
            Try
                Using fs As New FileStream(filename, FileMode.Open)
                    PictureBox1.Image = New Bitmap(Image.FromStream(fs))
                End Using
            Catch ex As Exception
                Dim msg As String = "Filename: " & filename &
                        Environment.NewLine & Environment.NewLine &
                        "Exception : " & ex.ToString
                MessageBox.Show(msg, "Erreur lors de l'ouverture du fichier image.")
            End Try

        End If

    End Sub

    Private Sub GérerMontée()

        If TreeView1.SelectedNode Is Nothing Then Return
        If TreeView1.SelectedNode.Level = 0 Or TreeView1.SelectedNode.Text = "Librairie" Then Return
        If TreeView1.SelectedNode.Index = 0 Then Return

        If ListView1.SelectedItems.Count > 0 Then

            Dim NombreDeLignes As Integer = ListView1.SelectedIndices(0)
            OuvrirFichier = Path.Combine(AppContext.BaseDirectory, "Librairies", ListView1.Items(NombreDeLignes).Text)

            Dim firstNode As TreeNode = TreeView1.Nodes(0).Nodes(0)

            For i As Integer = 0 To ListBox2.Items.Count - 1
                Foo = TreeView1.Nodes(0).Nodes(TreeView1.SelectedNode.Index - 1).Text
                If ListBox2.Items(i).ToString = Foo Then
                    Dim monfichier() As String = File.ReadAllLines(OuvrirFichier, Encoding.UTF8)
                    FileOne = monfichier(i).ToString
                End If
            Next

            Dim readTexte() As String = File.ReadAllLines(OuvrirFichier, Encoding.UTF8)

            For Each u As String In readTexte
                If firstNode.IsSelected Then Exit Sub
                If u.Contains(TreeView1.Nodes(0).Nodes(TreeView1.SelectedNode.Index - 1).Text) AndAlso
               u.Equals(FileOne.ToString) Then

                    TextBox2.Text = Trim(Mid(u, 1, 18))
                    TextBox1.Text = Trim(Mid(u, 19, 90))
                    TextBox4.Text = Trim(Mid(u, 109, 120))
                    TextBox15.Text = Trim(Mid(u, 229, 120))
                    TextBox5.Text = Trim(Mid(u, 349, 120))
                    TextBox7.Text = Trim(Mid(u, 469, 120))
                    TextBox9.Text = Trim(Mid(u, 589, 120))
                    TextBox13.Text = Trim(Mid(u, 709, 120))
                    TextBox18.Text = Trim(Mid(u, 829, 120))
                    TextBox23.Text = Trim(Mid(u, 949, 120))
                    TextBox24.Text = Trim(Mid(u, 1069, 120))
                    TextBox25.Text = Trim(Mid(u, 1189, 120))
                    TextBox26.Text = Trim(Mid(u, 1309, 120))
                    TextBox28.Text = Trim(Mid(u, 1429, 120))
                    TextBox29.Text = Trim(Mid(u, 1549, 120))
                    TextBox33.Text = Trim(Mid(u, 1669, 120))
                    TextBox31.Text = Trim(Mid(u, 1789, 1200))
                    RichTextBox1.Text = Trim(Mid(u, 2989, 200))
                    Exit For
                End If
            Next

            If TextBox33.Text = "" Then
                PictureBox1.Image = Image_16x_1
            Else
                Dim literal As String = TextBox33.Text
                subst = literal.Substring(0, 1)
                PictureBox1.ImageLocation = Path.Combine(AppContext.BaseDirectory, "Images", subst, TextBox33.Text)

                Dim id As String = TextBox33.Text
                Dim folder As String = Path.Combine(AppContext.BaseDirectory, "Images", subst)
                Dim filename As String = Path.Combine(folder, id)

                Try
                    Using fs As New FileStream(filename, FileMode.Open)
                        PictureBox1.Image = New Bitmap(Image.FromStream(fs))
                    End Using
                Catch ex As Exception
                    Dim msg As String = "Filename: " & filename &
                                    Environment.NewLine & Environment.NewLine &
                                    "Exception : " & ex.ToString
                    MessageBox.Show(msg, "Erreur lors de l'ouverture du fichier image.")
                End Try
            End If

        End If

    End Sub

    Private Sub AllerÀLaFin()

        If TreeView1.SelectedNode Is Nothing Then Return
        If TreeView1.SelectedNode.Level = 0 Or TreeView1.SelectedNode.Text = "Librairie" Then Return

        If ListView1.SelectedItems.Count > 0 Then

            Dim NombreDeLignes As Integer = ListView1.SelectedIndices(0)
            OuvrirFichier = Path.Combine(AppContext.BaseDirectory, "Librairies", ListView1.Items(NombreDeLignes).Text)

            ' --- Le dernier nœud de ton niveau 1 ---
            Dim lastIndex As Integer = TreeView1.Nodes(0).Nodes.Count - 1
            Dim lastNode As TreeNode = TreeView1.Nodes(0).Nodes(lastIndex)

            ' --- Recherche dans ListBox2 ---
            For i As Integer = 0 To ListBox2.Items.Count - 1
                Foo = lastNode.Text
                If ListBox2.Items(i).ToString = Foo Then
                    Dim monfichier() As String = File.ReadAllLines(OuvrirFichier, Encoding.UTF8)
                    FileOne = monfichier(i).ToString
                End If
            Next

            ' --- Lecture du fichier ---
            Dim readTexte() As String = File.ReadAllLines(OuvrirFichier, Encoding.UTF8)

            For Each ligne As String In readTexte
                If ligne.Contains(lastNode.Text) AndAlso ligne.Equals(FileOne.ToString) Then

                    TextBox2.Text = Trim(Mid(ligne, 1, 18))
                    TextBox1.Text = Trim(Mid(ligne, 19, 90))
                    TextBox4.Text = Trim(Mid(ligne, 109, 120))
                    TextBox15.Text = Trim(Mid(ligne, 229, 120))
                    TextBox5.Text = Trim(Mid(ligne, 349, 120))
                    TextBox7.Text = Trim(Mid(ligne, 469, 120))
                    TextBox9.Text = Trim(Mid(ligne, 589, 120))
                    TextBox13.Text = Trim(Mid(ligne, 709, 120))
                    TextBox18.Text = Trim(Mid(ligne, 829, 120))
                    TextBox23.Text = Trim(Mid(ligne, 949, 120))
                    TextBox24.Text = Trim(Mid(ligne, 1069, 120))
                    TextBox25.Text = Trim(Mid(ligne, 1189, 120))
                    TextBox26.Text = Trim(Mid(ligne, 1309, 120))
                    TextBox28.Text = Trim(Mid(ligne, 1429, 120))
                    TextBox29.Text = Trim(Mid(ligne, 1549, 120))
                    TextBox33.Text = Trim(Mid(ligne, 1669, 120))
                    TextBox31.Text = Trim(Mid(ligne, 1789, 1200))
                    RichTextBox1.Text = Trim(Mid(ligne, 2989, 200))

                    Exit For
                End If
            Next

            ' --- Gestion de l’image ---
            If TextBox33.Text = "" Then
                PictureBox1.Image = Image_16x_1
            Else
                Dim literal As String = TextBox33.Text
                subst = literal.Substring(0, 1)
                PictureBox1.ImageLocation = Path.Combine(AppContext.BaseDirectory, "Images", subst, TextBox33.Text)

                Dim id As String = TextBox33.Text
                Dim folder As String = Path.Combine(AppContext.BaseDirectory, "Images", subst)
                Dim filename As String = Path.Combine(folder, id)

                Try
                    Using fs As New FileStream(filename, FileMode.Open)
                        PictureBox1.Image = New Bitmap(Image.FromStream(fs))
                    End Using
                Catch ex As Exception
                    Dim msg As String = "Filename: " & filename &
                                    Environment.NewLine & Environment.NewLine &
                                    "Exception : " & ex.ToString
                    MessageBox.Show(msg, "Erreur lors de l'ouverture du fichier image.")
                End Try
            End If

        End If

    End Sub

    'Liste des touches à ignorer
    Private ReadOnly IgnoredKeys As New HashSet(Of Keys) From {
    Keys.KeyCode,
    Keys.Modifiers,
    Keys.None,
    Keys.LButton,
    Keys.RButton
    }

    Private Shared Sub CopyDirectory(sourcePath As String, destPath As String)

        If File.Exists(sourcePath) Then

            File.Copy(sourcePath, destPath, overwrite:=False)
            MsgBox("Fichier copié vers " & destPath)

        End If

    End Sub

    Public Sub GenererunfichierxmlToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GenererunfichierxmlToolStripMenuItem.Click
        If TextBox1.Text = "" Then
            MessageBox.Show("La zone de texte n'existe pas.")
            Exit Sub
        Else
            MessageBox.Show("La zone de texte existe.")
        End If

        If ListView1.SelectedItems.Count > 0 Then
            MsgBox("Générer un fichier XML.")

            ' Créer le XmlDocument.
            Dim XmlDoc As New XmlDocument()

            XmlDoc.LoadXml("<Prénommer></Prénommer>")

            Dim elemFiche As XmlElement

            Dim elemTitle As XmlElement
            elemTitle = XmlDoc.CreateElement("Title")
            elemTitle.InnerText = TextBox2.Text

            Dim elemName As XmlElement
            elemName = XmlDoc.CreateElement("Name")
            elemName.InnerText = TextBox1.Text

            Dim elemCharge As XmlElement
            elemCharge = XmlDoc.CreateElement("Charge")
            elemCharge.InnerText = TextBox4.Text

            Dim elemInstitute As XmlElement
            elemInstitute = XmlDoc.CreateElement("Institute")
            elemInstitute.InnerText = TextBox15.Text

            Dim elemCelebration As XmlElement
            elemCelebration = XmlDoc.CreateElement("Celebration")
            elemCelebration.InnerText = TextBox5.Text

            Dim elemBirth As XmlElement
            elemBirth = XmlDoc.CreateElement("Birth")
            elemBirth.InnerText = TextBox7.Text

            Dim elemDeath As XmlElement
            elemDeath = XmlDoc.CreateElement("Death")
            elemDeath.InnerText = TextBox9.Text

            Dim elemOtherparties As XmlElement
            elemOtherparties = XmlDoc.CreateElement("Otherparties")
            elemOtherparties.InnerText = TextBox13.Text

            Dim elemOthernames As XmlElement
            elemOthernames = XmlDoc.CreateElement("Othernames")
            elemOthernames.InnerText = TextBox18.Text

            Dim elemVenerable As XmlElement
            elemVenerable = XmlDoc.CreateElement("Venerable")
            elemVenerable.InnerText = TextBox23.Text

            Dim elemBeatified As XmlElement
            elemBeatified = XmlDoc.CreateElement("Beatified")
            elemBeatified.InnerText = TextBox24.Text

            Dim elemCanonized As XmlElement
            elemCanonized = XmlDoc.CreateElement("Canonized")
            elemCanonized.InnerText = TextBox25.Text

            Dim elemHeading As XmlElement
            elemHeading = XmlDoc.CreateElement("Heading")
            elemHeading.InnerText = TextBox26.Text

            Dim elemPatron As XmlElement
            elemPatron = XmlDoc.CreateElement("Patron")
            elemPatron.InnerText = TextBox28.Text

            Dim elemLink As XmlElement
            elemLink = XmlDoc.CreateElement("Link")
            elemLink.InnerText = TextBox29.Text

            Dim elemBiography As XmlElement
            elemBiography = XmlDoc.CreateElement("Biography")
            elemBiography.InnerText = TextBox31.Text

            Dim elemImage As XmlElement
            elemImage = XmlDoc.CreateElement("Image")
            elemImage.InnerText = TextBox33.Text

            Dim elemOrigin As XmlElement
            elemOrigin = XmlDoc.CreateElement("Origin")
            elemOrigin.InnerText = RichTextBox1.Text

            elemFiche = XmlDoc.CreateElement("Fiche")

            Dim xmlNode = elemFiche.AppendChild(elemTitle)
            Dim xmlNode1 = elemFiche.AppendChild(elemName)
            Dim xmlNode2 = elemFiche.AppendChild(elemCharge)
            Dim xmlNode3 = elemFiche.AppendChild(elemInstitute)
            Dim xmlNode4 = elemFiche.AppendChild(elemCelebration)
            Dim xmlNode5 = elemFiche.AppendChild(elemBirth)
            Dim xmlNode6 = elemFiche.AppendChild(elemDeath)
            Dim xmlNode7 = elemFiche.AppendChild(elemOtherparties)
            Dim xmlNode8 = elemFiche.AppendChild(elemOthernames)
            Dim xmlNode9 = elemFiche.AppendChild(elemVenerable)
            Dim xmlNode10 = elemFiche.AppendChild(elemBeatified)
            Dim xmlNode11 = elemFiche.AppendChild(elemCanonized)
            Dim xmlNode12 = elemFiche.AppendChild(elemHeading)
            Dim xmlNode13 = elemFiche.AppendChild(elemPatron)
            Dim xmlNode14 = elemFiche.AppendChild(elemLink)
            Dim xmlNode15 = elemFiche.AppendChild(elemBiography)
            Dim xmlNode16 = elemFiche.AppendChild(elemImage)
            Dim xmlNode17 = elemFiche.AppendChild(elemOrigin)

            Dim xmlNode18 = XmlDoc.DocumentElement.AppendChild(elemFiche)

            Dim settings As New XmlWriterSettings With {
        .Indent = True
    }

            'Enregistrez le document dans un fichier et indentez automatiquement la sortie.

            Dim writer As XmlWriter = XmlWriter.Create(Path.Combine(AppContext.BaseDirectory, "Xml", TextBox1.Text & ".xml"), settings)
            XmlDoc.Save(writer)
            MsgBox("Génération et enregistrement du fichier xml standard réussis.")

            ToolStripComboBox1.Items.Add(TextBox1.Text & ".xml")

        Else
            MsgBox("Afin de créer un fichier xml standard, vous devez sélectionner un document d'un fichier librairie !")
        End If

    End Sub

    Public Sub LireunfichierxmlToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LireunfichierxmlToolStripMenuItem.Click

        Try

            'Création d'une nouvelle instance du membre xmldocument.
            Dim XmlDoc As New XmlDocument()
            Dim filePath As String = ""

            If String.IsNullOrEmpty(ToolStripComboBox1.Text) Then
                MsgBox("Aucun fichier .xml sélectionné.")
                Exit Sub
            End If

            If ListView1.SelectedItems.Count > 0 Then

                MsgBox("Lire ou créer une fiche à partir d'un fichier XML. Vous devez, au préalable, sélectionner un fichier librairie.")

                FileXml = ToolStripComboBox1.SelectedItem.ToString()
                filePath = Path.Combine(AppContext.BaseDirectory, "Xml", FileXml)

                MessageBox.Show(FileXml)

                Dim fullFileName As String = ListView1.SelectedItems(0).Text
                Dim fileNameWithoutExtension As String = Path.GetFileNameWithoutExtension(fullFileName)

                If ListView1.SelectedItems.Count > 0 Then
                    Dim var1 As String
                    var1 = ListView1.SelectedItems(0).Text
                    MessageBox.Show(var1)
                End If

                Dim NbLine As Integer = 0
                Dim SR As New StreamReader(Path.Combine(AppContext.BaseDirectory, "Librairies", fullFileName))
                While Not SR.EndOfStream
                    Dim v5 = SR.ReadLine()
                    NbLine += 1
                End While
                SR.Close()

                Dim TotalNodesInTree As Integer = CInt(CStr(NbLine))
                MessageBox.Show("Nombre total de nœuds dans l'arborescence = " & TotalNodesInTree.ToString())
                For Each tn As TreeNode In TreeView1.Nodes
                    For Each child As TreeNode In tn.Nodes
                        If String.Equals(child.Text.Trim(), Path.GetFileNameWithoutExtension(FileXml), StringComparison.OrdinalIgnoreCase) Then
                            'Le nom du fichier XML est en doublon.
                            MsgBox(child.Text & " : Doublon, veuillez renommer le nom du fichier xml en lui adjoignant une numérotation entre parenthèses ou crochets par exemple !")
                            Exit Sub
                        End If
                    Next
                Next

                NouveauToolStripButton.PerformClick()

                Using fileStream As FileStream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.None)
                    'Lire le fichier dans un MemoryStream.
                    Dim memoryStream As New MemoryStream()
                    fileStream.CopyTo(memoryStream)

                    'Charger le document XML depuis la mémoire tampon.
                    memoryStream.Seek(0, SeekOrigin.Begin)
                    XmlDoc.Load(memoryStream)
                End Using

                MsgBox(Path.Combine(AppContext.BaseDirectory, "Xml", FileXml))

                Dim element As XmlNodeList
                element = XmlDoc.DocumentElement.GetElementsByTagName("Fiche")

                Dim noeud, noeudEnf As XmlNode

                For Each noeud In element
                    For Each noeudEnf In noeud.ChildNodes
                        If noeudEnf.LocalName = "Title" Then
                            TextBox2.Text = noeudEnf.InnerText
                        ElseIf noeudEnf.LocalName = "Name" Then
                            TextBox1.Text = noeudEnf.InnerText
                        ElseIf noeudEnf.LocalName = "Charge" Then
                            TextBox4.Text = noeudEnf.InnerText
                        ElseIf noeudEnf.LocalName = "Institute" Then
                            TextBox15.Text = noeudEnf.InnerText
                        ElseIf noeudEnf.LocalName = "Celebration" Then
                            TextBox5.Text = noeudEnf.InnerText
                        ElseIf noeudEnf.LocalName = "Birth" Then
                            TextBox7.Text = noeudEnf.InnerText
                        ElseIf noeudEnf.LocalName = "Death" Then
                            TextBox9.Text = noeudEnf.InnerText
                        ElseIf noeudEnf.LocalName = "Otherparties" Then
                            TextBox13.Text = noeudEnf.InnerText
                        ElseIf noeudEnf.LocalName = "Othernames" Then
                            TextBox18.Text = noeudEnf.InnerText
                        ElseIf noeudEnf.LocalName = "Venerable" Then
                            TextBox23.Text = noeudEnf.InnerText
                        ElseIf noeudEnf.LocalName = "Beatified" Then
                            TextBox24.Text = noeudEnf.InnerText
                        ElseIf noeudEnf.LocalName = "Canonized" Then
                            TextBox25.Text = noeudEnf.InnerText
                        ElseIf noeudEnf.LocalName = "Heading" Then
                            TextBox26.Text = noeudEnf.InnerText
                        ElseIf noeudEnf.LocalName = "Patron" Then
                            TextBox28.Text = noeudEnf.InnerText
                        ElseIf noeudEnf.LocalName = "Link" Then
                            TextBox29.Text = noeudEnf.InnerText
                        ElseIf noeudEnf.LocalName = "Biography" Then
                            TextBox31.Text = noeudEnf.InnerText
                        ElseIf noeudEnf.LocalName = "Image" Then
                            TextBox33.Text = noeudEnf.InnerText
                        ElseIf noeudEnf.LocalName = "Origin" Then
                            RichTextBox1.Text = noeudEnf.InnerText
                        End If
                    Next
                Next
            End If

            MsgBox("Important ! Enregistrement du Xml.")

            'Mettre à jour le TreeView avec le nouveau nœud.
            TreeView1.ExpandAll()
            TreeView1.Sort()

            'Après avoir terminé avec le fichier, fermez-le explicitement.
            XmlDoc.Save(filePath)
            XmlDoc = Nothing 'Assurez-vous de libérer la référence au document XML.

            If FileXml IsNot Nothing Then
                Computer.FileSystem.DeleteFile(Path.Combine(AppContext.BaseDirectory, "Xml", FileXml))
            End If

            Dim resultat As String
            ToolStripComboBox1.Items.Clear()
            ListBox1.Items.Clear()

            Dim fileNames As ReadOnlyCollection(Of String) =
    Computer.FileSystem.GetFiles(
        Path.Combine(AppContext.BaseDirectory, "Xml"),
        FileIO.SearchOption.SearchAllSubDirectories,
        "*.*")

            For Each fileName As String In fileNames
                resultat = Path.GetFileName(fileName)
                ToolStripComboBox1.Items.Add(resultat)
                ListBox1.Items.Add(resultat)
            Next

            ListeToolStripBouton.PerformClick()
            ToolStripComboBox1.Text = ""

        Catch ex As IOException
            'Le fichier est en cours d'utilisation par un autre processus.
            'Vous pouvez traiter cette situation comme nécessaire.
            MessageBox.Show($"Le fichier est en cours d'utilisation : {ex.Message}")
        End Try

    End Sub

    Private Sub TreeView1_MouseMove(sender As Object, e As MouseEventArgs) Handles TreeView1.MouseMove

        'Récupération du TreeNode survolé.
        Dim currentNode As TreeNode = TreeView1.GetNodeAt(e.X, e.Y)

    End Sub

    Public Sub FindMySpecificString(searchString As String)

        'Assurez-vous que vous avez une chaîne appropriée à rechercher.

        If Not String.IsNullOrEmpty(searchString) Then
            'Trouver l'élément dans la liste et stocker l'index de l'élément.
            IndexEnreg = ListBox2.FindStringExact(searchString)

            'Déterminez si un index valide est renvoyé. Sélectionnez l'élément s'il est valide.
            If IndexEnreg <> -1 Then
                ListBox2.SetSelected(IndexEnreg, True)
            Else
                MessageBox.Show("La chaîne de recherche ne correspond à aucun élément de la zone de liste.")
            End If
        End If

    End Sub

    Public Sub TreeView1_MouseDown(sender As Object, e As MouseEventArgs) Handles TreeView1.MouseDown

        Dim hit = TreeView1.HitTest(e.X, e.Y)

        If hit.Node Is Nothing Then
            TreeView1.SelectedNode = Nothing
        End If

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim i As Integer = 1
        For Each ItList As String In ListBox2.Items
            Call MessageBox.Show(ItList.ToString, "Element " & i.ToString, MessageBoxButtons.OK)
            i += 1
        Next

    End Sub

    Public Sub PrintDocumentUsingShellExecute(szPrinter As String, szDocumentPath As String)

        Dim szDefaultPrinter As New StringBuilder(256)
        Dim bufferSize As Integer = szDefaultPrinter.Capacity

        'Obtenir l'imprimante par défaut.
        GetDefaultPrinter(szDefaultPrinter, bufferSize)

        'Changer l'imprimante par défaut.
        If String.Compare(szPrinter, szDefaultPrinter.ToString(), True) <> 0 Then
            SetDefaultPrinter(szPrinter)
        End If

        'Envoyer le document à l'impression.
        Dim printProcess As New Process
        printProcess.StartInfo.FileName = szDocumentPath
        printProcess.StartInfo.Verb = "Print"
        printProcess.StartInfo.CreateNoWindow = True
        printProcess.Start()

        'Remettre l'imprimante par défaut.
        If String.Compare(szPrinter, szDefaultPrinter.ToString()) <> 0 Then
            SetDefaultPrinter(szDefaultPrinter.ToString())
        End If

    End Sub

    Public Sub ToolStripMenuItem6_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem6.Click

        Dim file As StreamWriter

        If String.IsNullOrEmpty(TextBox1.Text) Then
            MsgBox("Impossible d'accéder à un dossier ou à l'un de ses composants.")
            Exit Sub
        End If

        If Not String.IsNullOrEmpty(TextBox1.Text) Then

            file = Computer.FileSystem.OpenTextFileWriter(Path.Combine(AppContext.BaseDirectory, "Téléchargements", TextBox1.Text & ".txt"), True)
            file.WriteLine(TextBox2.Text + " " + TextBox1.Text + vbCrLf)
            file.WriteLine(TextBox4.Text + vbCrLf)
            file.WriteLine(TextBox15.Text + vbCrLf)
            file.WriteLine(TextBox5.Text + vbCrLf)
            file.WriteLine(TextBox7.Text + vbCrLf)
            file.WriteLine(TextBox9.Text + vbCrLf)
            file.WriteLine(TextBox13.Text + vbCrLf)
            file.WriteLine(TextBox18.Text + vbCrLf)
            file.WriteLine(TextBox23.Text + vbCrLf)
            file.WriteLine(TextBox24.Text + vbCrLf)
            file.WriteLine(TextBox25.Text + vbCrLf)
            file.WriteLine(TextBox26.Text + vbCrLf)
            file.WriteLine(TextBox28.Text + vbCrLf)
            file.WriteLine(TextBox29.Text + vbCrLf)
            file.WriteLine(TextBox33.Text + vbCrLf)
            file.WriteLine(TextBox31.Text + vbCrLf)
            file.WriteLine(RichTextBox1.Text + vbCrLf)

            file.WriteLine(" ")
            file.Write("Date : ")
            file.WriteLine(Date.Now)

            file.Close()

            MsgBox("L'exécution du processus est terminée.")

        Else

            Exit Sub

        End If

    End Sub

    Private Sub ToolStripMenuItem7_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem7.Click

        Dim write As StreamWriter

        Try

            If String.IsNullOrEmpty(TextBox1.Text) Then
                MsgBox("Impossible d'accéder à un dossier ou à l'un de ses composants.")
                Exit Sub
            End If

            If Not String.IsNullOrEmpty(TextBox1.Text) Then

                Dim fic = Path.Combine(AppContext.BaseDirectory, "Téléchargements", TextBox1.Text & ".rtf")

                write = File.CreateText(fic)

                write.WriteLine((TextBox2.Text + " ") & (TextBox1.Text + vbCrLf))
                write.WriteLine(TextBox4.Text + vbCrLf)
                write.WriteLine(TextBox15.Text + vbCrLf)
                write.WriteLine(TextBox5.Text + vbCrLf)
                write.WriteLine(TextBox7.Text + vbCrLf)
                write.WriteLine(TextBox9.Text + vbCrLf)
                write.WriteLine(TextBox13.Text + vbCrLf)
                write.WriteLine(TextBox18.Text + vbCrLf)
                write.WriteLine(TextBox23.Text + vbCrLf)
                write.WriteLine(TextBox24.Text + vbCrLf)
                write.WriteLine(TextBox25.Text + vbCrLf)
                write.WriteLine(TextBox26.Text + vbCrLf)
                write.WriteLine(TextBox28.Text + vbCrLf)
                write.WriteLine(TextBox29.Text + vbCrLf)
                write.WriteLine(TextBox33.Text + vbCrLf)
                write.WriteLine(TextBox31.Text + vbCrLf)
                write.WriteLine(RichTextBox1.Text + vbCrLf)

                write.WriteLine(" ")
                write.Write("Date : ")
                write.WriteLine(Date.Now)

                write.Close()

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            MessageBox.Show("L'exécution du processus est terminée.")

        End Try

    End Sub

    Public Function GetUserName() As String
        If TypeOf User.CurrentPrincipal Is System.Security.Principal.WindowsPrincipal Then
            'L'application utilise l'authentification Windows.
            'Le format du nom est DOMAIN\USERNAME.
            Dim parts() As String = Split(User.Name, "\")
            Dim username As String = parts(1)
            Return username
        Else
            'L'application utilise une authentification personnalisée.
            Return User.Name
        End If
    End Function

    Public Sub ConsulterMisesJourToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ConsulterMisesJourToolStripMenuItem.Click
        ' 1. On récupère la version RÉELLE du logiciel (3.8.0.0 si vous l'avez bien changé)
        Dim versionActuelle As String = My.Application.Info.Version.ToString()

        ' 2. On définit quelle est la version "cible" (celle qui est dans C:\Output)
        Dim versionDisponible As String = "3.8.2.0"

        ' 3. On compare
        If versionActuelle < versionDisponible Then
            ' Si on est en dessous de la 3.8, on lance la mise à jour
            MsgBox("Une nouvelle version est disponible (" & versionDisponible & "). Installation en cours...", vbInformation)
            TéléchargerEtInstallerMiseAJour()
        Else
            ' Si on est déjà en 3.8.0.0
            MsgBox("Vous utilisez déjà la version la plus récente : " & versionActuelle, vbInformation, "Logiciel à jour")
        End If
    End Sub

    Public Function NormaliserVersion(version As String) As String

        Dim segments() As String = version.Split(CChar("."))
        Return segments(0) & "." & segments(1) 'Conserver les deux premiers segments

    End Function

    ' Notez qu'on a enlevé "Async" et "Task(Of String)"
    Private Function RécupérerVersionEnLigne() As String
        Try
            ' 1. On récupère dynamiquement le dossier où se trouve votre application actuellement
            Dim dossierApplication As String = AppContext.BaseDirectory

            ' 2. On combine ce dossier avec le nom du fichier
            Dim chemin As String = Path.Combine(dossierApplication, "version.txt")

            If File.Exists(chemin) Then
                Return File.ReadAllText(chemin).Trim()
            End If
        Catch ex As Exception
            MsgBox("Impossible de récupérer la version en ligne : " & ex.Message, vbCritical, "Prénommer")
        End Try
        Return ""
    End Function

    Private Function ReadVersionFromFile(chemin As String) As String
        ' On ignore le paramètre "chemin" car on va lire la version REELLE du logiciel
        Try
            ' 🎯 On récupère la version de l'Assembly (celle réglée dans les propriétés du projet)
            Dim vLocale As String = My.Application.Info.Version.ToString()

            If Not String.IsNullOrEmpty(vLocale) Then
                Return vLocale
            End If
        Catch ex As Exception
            Debug.WriteLine("Erreur lors de la lecture de la version : " & ex.Message)
        End Try

        Return "0.0.0.0"
    End Function

    Public Sub TéléchargerEtInstallerMiseAJour()
        ' Si on a déjà lancé la mise à jour, on sort !
        If isUpdateStarted Then Exit Sub

        ' SOLUTION : On utilise le dossier temporaire officiel de Windows de l'utilisateur
        Dim dossierTemp As String = Path.GetTempPath()
        Dim cheminFinal As String = Path.Combine(dossierTemp, "prenommer_setup.exe")

        Try
            ' /!\ ATTENTION /!\ 
            ' Avant cette étape "Process.Start", votre code doit d'abord avoir TÉLÉCHARGÉ 
            ' le fichier depuis internet et l'avoir enregistré dans "cheminFinal".

            If File.Exists(cheminFinal) Then
                ' On active le verrou tout de suite
                isUpdateStarted = True
                isUpdating = True ' Votre drapeau pour la fermeture

                ' On lance l'installeur
                Process.Start(cheminFinal)

                ' On ferme l'application proprement pour laisser place à l'installeur
                Application.Exit()
            Else
                ' Message d'erreur mis à jour avec le bon chemin dynamique
                MsgBox("L'installeur est introuvable dans le dossier temporaire.", vbCritical)
            End If
        Catch ex As Exception
            isUpdateStarted = False ' En cas d'erreur, on redonne la main
            MsgBox("Erreur : " & ex.Message)
        End Try
    End Sub

    Public Function GetDownloadsPath() As String

        Try
            Dim key As RegistryKey = Registry.CurrentUser.OpenSubKey("Software\Microsoft\Windows\CurrentVersion\Explorer\Shell Folders")
            Dim downloadsPath As String = key.GetValue("Desktop").ToString().Replace("Desktop", "Downloads")
            Return downloadsPath
        Catch ex As Exception
            MessageBox.Show("Impossible de récupérer le dossier Téléchargements : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return ""
        End Try

    End Function

    Private Sub UpdateAutoComplete()

        'Effacer la liste de saisie semi-automatique actuelle.
        TextBox1.AutoCompleteCustomSource.Clear()

        'Début modification du code.
        Dim col As New AutoCompleteStringCollection

        For Each Str As String In ListBox2.Items
            Dim v = col.Add(Str)
        Next
        TextBox1.AutoCompleteCustomSource = col
        TextBox1.AutoCompleteMode = AutoCompleteMode.Suggest
        TextBox1.AutoCompleteSource = AutoCompleteSource.CustomSource
        'Fin de modification du code.

    End Sub

    'Gestionnaire de l'événement LostFocus du TextBox5
    Private isHandlingLostFocus As Boolean = False

    Private Sub TextBox5_LostFocus(sender As Object, e As EventArgs) Handles TextBox5.LostFocus

        If isHandlingLostFocus Then Exit Sub
        isHandlingLostFocus = True

        Dim dateString As String = TextBox5.Text.Trim()
        Dim provider As New CultureInfo("fr-FR")
        TextBox5.BackColor = System.Drawing.Color.White

        If String.IsNullOrEmpty(dateString) Then
            ' 1. Cas où le champ est vide
            MyTextBox.Text = "La date est vide. Veuillez entrer une date."
            TextBox5.BackColor = System.Drawing.Color.MistyRose

        Else
            Dim formats As String() = {"d MMMM", "dd MMMM"}
            Dim dt As Date
            Dim validDate As Boolean = Date.TryParseExact(dateString, formats, provider, DateTimeStyles.None, dt)

            ' Validation spéciale pour "29 février"
            If Not validDate AndAlso dateString.Equals("29 février", StringComparison.OrdinalIgnoreCase) Then
                validDate = True
            End If

            If Not validDate Then
                ' 2. Cas où la date est renseignée mais invalide
                MyTextBox.Text = "Date non valide. Format attendu : 1 janvier ou 01 janvier."
                TextBox5.BackColor = System.Drawing.Color.MistyRose
                ' Ne pas remettre le focus ici pour éviter la boucle

            Else
                ' 3. CAS VALIDE : On efface l'erreur et on remet la couleur d'origine
                MyTextBox.Text = ""
                TextBox5.BackColor = System.Drawing.Color.White
            End If
        End If

        isHandlingLostFocus = False

        Wait(1) 'Attendre 1 seconde pour éviter les boucles de focus
        MyTextBox.Text = String.Empty 'Effacer le message après la validation

    End Sub

    Private Sub Wait(seconds As Integer)

        For i As Integer = 0 To seconds * 100
            Thread.Sleep(5)
            Application.DoEvents()
        Next

    End Sub

    Private Sub ListView1_DrawItem(sender As Object, e As DrawListViewItemEventArgs) Handles ListView1.DrawItem

        e.DrawDefault = True

        If e.ItemIndex Mod 2 = 1 Then

            e.Item.BackColor = System.Drawing.Color.FromArgb(230, 230, 255)
            e.Item.UseItemStyleForSubItems = True

        End If

    End Sub

    Private Sub ListView1_DrawColumnHeader(sender As Object, e As DrawListViewColumnHeaderEventArgs) Handles ListView1.DrawColumnHeader

        e.DrawDefault = True

    End Sub

    Private Sub RichTextBox2_Click(sender As Object, e As EventArgs)

        Try
            Process.Start("https://creativecommons.org/licenses/by/4.0/legalcode.fr")
        Catch ex As Exception
            MessageBox.Show("Impossible de charger la page Web." & vbCrLf & ex.Message)
        End Try

    End Sub

    Private Sub TreeView1_DrawNode(sender As Object, e As DrawTreeNodeEventArgs) Handles TreeView1.DrawNode

        TreeView1.ShowPlusMinus = True
        TreeView1.ShowLines = True
        TreeView1.ShowRootLines = True

        'Définir la zone de dessin pour le nœud
        Dim r As New System.Drawing.Rectangle(e.Bounds.Left, e.Bounds.Top, TreeView1.ClientSize.Width, e.Bounds.Height)

        If (e.State And TreeNodeStates.Selected) <> 0 Then
            'Remplir le fond du nœud sélectionné avec une couleur jaune
            e.Graphics.FillRectangle(Brushes.Yellow, r)
            TextRenderer.DrawText(e.Graphics, e.Node.Text, TreeView1.Font, e.Bounds,
    System.Drawing.Color.Black, TextFormatFlags.VerticalCenter)
        Else
            'Remplir le fond du nœud non sélectionné avec la couleur de la fenêtre
            e.Graphics.FillRectangle(SystemBrushes.Window, r)
            TextRenderer.DrawText(e.Graphics, e.Node.Text, TreeView1.Font, e.Bounds,
    SystemColors.WindowText, TextFormatFlags.VerticalCenter)
        End If

    End Sub

    Private Sub FillRectangle(e As PaintEventArgs)

        'Create solid brush.
        Dim blueBrush As New SolidBrush(System.Drawing.Color.Blue)

        'Create rectangle.
        Dim rect As New System.Drawing.Rectangle(0, 0, 200, 200)

        'Fill rectangle to screen.
        e.Graphics.FillRectangle(blueBrush, rect)

    End Sub

    Private Sub RechercherdanslesfichiersToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RechercherdanslesfichiersToolStripMenuItem.Click

        Dim frm As New Class3
        frm.Show()

    End Sub

    Private Sub LogMessage(message As String)
        Try
            ' 1. On définit le dossier dans AppData/Local/Prenommer
            Dim logDirectory As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Prenommer")

            ' 2. On s'assure que le dossier existe (Windows le créera s'il manque)
            If Not Directory.Exists(logDirectory) Then
                Directory.CreateDirectory(logDirectory)
            End If

            ' 3. Le chemin du fichier log est maintenant propre
            Dim logFilePath As String = Path.Combine(logDirectory, "logfile.txt")

            ' 4. On écrit le message
            Using writer As New StreamWriter(logFilePath, True)
                writer.WriteLine(Date.Now.ToString("yyyy-MM-dd HH:mm:ss") & " - " & message)
            End Using
        Catch ex As Exception
            ' On évite de faire planter le programme si le log échoue
        End Try
    End Sub

    Private Sub TreeView1_BeforeSelect(sender As Object, e As TreeViewCancelEventArgs) Handles TreeView1.BeforeSelect
        If _chargementEnCours OrElse e.Node Is Nothing Then Exit Sub

        ' Si l'utilisateur clique sur le nœud racine "Librairie"
        If e.Node.Level = 0 OrElse e.Node.Text = "Librairie" Then
            e.Cancel = True

            ' Optionnel : sélectionner automatiquement le premier enfant s'il existe
            If e.Node.Nodes.Count > 0 Then
                TreeView1.SelectedNode = e.Node.Nodes(0)
            End If
        End If
    End Sub

    Private Sub SafeSetClipboardText(text As String)

        Dim attempts As Integer = 10 'Augmenter le nombre de tentatives
        Dim delay As Integer = 200   'Augmenter le délai à 200 ms

        For i As Integer = 1 To attempts
            Try
                Clipboard.SetDataObject(text)
                LogMessage("Texte copié dans le presse-papiers : " & text)
                Exit For 'Si l'opération réussit, sortez de la boucle
            Catch ex As COMException
                LogMessage("Erreur lors de l'accès au presse-papiers (tentative " & i & " sur " & attempts & ") : " & ex.Message)
                If i = attempts Then
                    'Si c'était la dernière tentative, affichez un message d'erreur
                    MessageBox.Show("Erreur lors de l'accès au presse-papiers : " & ex.Message)
                Else
                    'Attendez avant de réessayer
                    Thread.Sleep(delay)
                End If
            Catch ex As Exception
                'Gestion d'autres types d'exception potentiels
                LogMessage("Erreur inattendue lors de l'accès au presse-papiers : " & ex.Message)
                MessageBox.Show("Erreur inattendue lors de l'accès au presse-papiers : " & ex.Message)
                Exit For
            End Try
        Next

    End Sub

    Private Function SafeGetClipboardText() As String

        Dim attempts As Integer = 10 'Augmenter le nombre de tentatives
        Dim delay As Integer = 200   'Augmenter le délai à 200 ms
        Dim clipboardText As String = String.Empty

        For i As Integer = 1 To attempts
            Try
                clipboardText = Clipboard.GetText()
                LogMessage("Texte récupéré du presse-papiers : " & clipboardText)
                Exit For 'Si l'opération réussit, sortez de la boucle
            Catch ex As COMException
                LogMessage("Erreur lors de l'accès au presse-papiers (tentative " & i & " sur " & attempts & ") : " & ex.Message)
                If i = attempts Then
                    'Si c'était la dernière tentative, affichez un message d'erreur
                    MessageBox.Show("Erreur lors de l'accès au presse-papiers : " & ex.Message)
                Else
                    'Attendez avant de réessayer
                    Thread.Sleep(delay)
                End If
            Catch ex As Exception
                'Gestion d'autres types d'exception potentiels
                LogMessage("Erreur inattendue lors de l'accès au presse-papiers : " & ex.Message)
                MessageBox.Show("Erreur inattendue lors de l'accès au presse-papiers : " & ex.Message)
                Exit For
            End Try
        Next

        Return clipboardText

    End Function

    Private Sub CopierToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CopierToolStripMenuItem.Click

        Dim ctl As System.Windows.Forms.Control = ActiveControl

        If TypeOf ctl Is TextBoxBase Then

            Dim textBox As TextBoxBase = DirectCast(ctl, TextBoxBase)
            If Not String.IsNullOrEmpty(textBox.SelectedText) Then
                TrySetClipboardText(textBox.SelectedText)
            End If

        ElseIf TypeOf ctl Is RichTextBox Then

            Dim richTextBox As RichTextBox = DirectCast(ctl, RichTextBox)
            If Not String.IsNullOrEmpty(richTextBox.SelectedText) Then
                TrySetClipboardText(richTextBox.SelectedText)
            End If

        ElseIf TypeOf ctl Is TreeView Then

            Dim treeView As TreeView = DirectCast(ctl, TreeView)
            If treeView.SelectedNode IsNot Nothing Then
                TrySetClipboardText(treeView.SelectedNode.Text)
            End If

        ElseIf TypeOf ctl Is ListView Then

            Dim listView As ListView = DirectCast(ctl, ListView)
            If listView.SelectedItems.Count > 0 Then
                TrySetClipboardText(listView.SelectedItems(0).Text)
            End If

        End If

    End Sub

    'Méthode pour essayer de définir le texte dans le presse-papiers
    Private Sub TrySetClipboardText(text As String)
        Dim maxRetries As Integer = 10
        Dim delay As Integer = 100 ' millisecondes

        'On crée et configure le thread en STA pour clipboard
        Dim clipboardThread As New Thread(
            Sub()
                Dim success As Boolean = False
                Dim attempts As Integer = 0

                While Not success AndAlso attempts < maxRetries
                    Try
                        Computer.Clipboard.SetText(text)
                        success = True
                    Catch ex As Exception
                        attempts += 1
                        Thread.Sleep(delay)
                    End Try
                End While

                If Not success Then
                    MessageBox.Show(
                        "Impossible de copier le texte dans le presse-papier après plusieurs tentatives.",
                        "Erreur",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    )
                End If
            End Sub)

        clipboardThread.SetApartmentState(ApartmentState.STA)
        clipboardThread.Start()

    End Sub

    Private Sub TrySetClipboardDataObject(data As String)

        Dim thread As New Thread(Sub() SetClipboardDataObject(data))
        thread.SetApartmentState(ApartmentState.STA)
        thread.Start()
        thread.Join()

    End Sub

    Private Sub SetClipboardDataObject(data As String)

        Dim retryCount As Integer = 5
        Dim success As Boolean = False
        Dim lastException As Exception = Nothing

        For i As Integer = 1 To retryCount
            Try
                Clipboard.SetDataObject(data)
                success = True
                Exit For
            Catch ex As COMException
                lastException = ex
                Thread.Sleep(100)
            End Try
        Next

        If Not success Then
            ' InvalidOperationException ou ExternalException est plus précis qu'une Exception brute
            Throw New ExternalException("Échec de la définition des données du presse-papiers après plusieurs tentatives.", lastException)
        End If

    End Sub

    Private Sub CouperToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CouperToolStripMenuItem.Click

        Dim ctl As System.Windows.Forms.Control = ActiveControl

        If TypeOf ctl Is TextBoxBase Then

            Dim textBox As TextBoxBase = DirectCast(ctl, TextBoxBase)

            If textBox.SelectionLength > 0 Then
                TrySetClipboardText(textBox.SelectedText)
                textBox.SelectedText = ""
            End If

        End If

    End Sub

    'Méthode pour essayer de définir le texte dans le presse-papiers
    'Événement Coller
    Private Sub CollerToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CollerToolStripMenuItem.Click

        Dim ctl As System.Windows.Forms.Control = ActiveControl

        If TypeOf ctl Is TextBoxBase Then

            Dim textBox As TextBoxBase = DirectCast(ctl, TextBoxBase)
            textBox.Paste()

        ElseIf TypeOf ctl Is RichTextBox Then

            Dim richTextBox As RichTextBox = DirectCast(ctl, RichTextBox)
            richTextBox.Paste()

        End If

    End Sub

    'Événement Sélectionner Tout
    Private Sub SélectionnerToutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SélectionnerToutToolStripMenuItem.Click
        'Événement Sélectionner Tout

        Dim ctl As System.Windows.Forms.Control = ActiveControl

        If TypeOf ctl Is TextBoxBase Then

            Dim textBox As TextBoxBase = DirectCast(ctl, TextBoxBase)
            textBox.SelectAll()

        ElseIf TypeOf ctl Is RichTextBox Then

            Dim richTextBox As RichTextBox = DirectCast(ctl, RichTextBox)
            richTextBox.SelectAll()

        End If

    End Sub

    Private Sub SelectAllTreeNodes(nodes As TreeNodeCollection)

        For Each node As TreeNode In nodes
            node.BackColor = SystemColors.Highlight
            node.ForeColor = SystemColors.HighlightText
            If node.Nodes.Count > 0 Then
                SelectAllTreeNodes(node.Nodes)
            End If
        Next

    End Sub

    'Événement Sélectionner Tout pour TreeView
    Private Sub SelectAllNodes(nodes As TreeNodeCollection)

        For Each node As TreeNode In nodes
            node.BackColor = SystemColors.Highlight
            node.ForeColor = SystemColors.HighlightText
            If node.Nodes.Count > 0 Then
                SelectAllNodes(node.Nodes)
            End If
        Next

    End Sub

    'Événement Créer un document JSON
    Public Sub CreerundocumentjsonToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CreerundocumentjsonToolStripMenuItem.Click

        Try
            ' Vérifier si la fiche est vide
            If FicheEstVide() Then
                MessageBox.Show("La fiche est vide. Aucun fichier JSON ne sera créé.",
                            "Information",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)
                Exit Sub
            End If

            ' Lecture des valeurs des TextBox
            Dim nom As String = TextBox1.Text.Trim()
            Dim titre As String = TextBox2.Text.Trim()
            Dim charge As String = TextBox4.Text.Trim()
            Dim institut As String = TextBox15.Text.Trim()
            Dim celebration As String = TextBox5.Text.Trim()
            Dim naissance As String = TextBox7.Text.Trim()
            Dim deces As String = TextBox9.Text.Trim()
            Dim autresfetes As String = TextBox13.Text.Trim()
            Dim autresnoms As String = TextBox18.Text.Trim()
            Dim venerable As String = TextBox23.Text.Trim()
            Dim beatification As String = TextBox24.Text.Trim()
            Dim canonisation As String = TextBox25.Text.Trim()
            Dim titreprincipal As String = TextBox26.Text.Trim()
            Dim patron As String = TextBox28.Text.Trim()
            Dim lien As String = TextBox29.Text.Trim()
            Dim image As String = TextBox33.Text.Trim()
            Dim biographie As String = TextBox31.Text.Trim()
            Dim origine As String = RichTextBox1.Text.Trim()

            ' Créer une instance de GestionFichierJson
            Dim gestion As New GestionFichierJson()

            ' Remplir la structure
            gestion.RemplirDonnees(titre, nom, charge, institut, celebration, naissance, deces, autresfetes, autresnoms, venerable, beatification, canonisation, titreprincipal, patron, lien, image, biographie, origine)

            ' Normalisation du nom
            Dim nomFichier As String = TextBox1.Text.Trim()
            'nomFichier = nomFichier.Replace(".json", "")

            ' Chemin final
            Dim filePath As String = Path.Combine(AppContext.BaseDirectory, "Téléchargements", nomFichier & ".json")

            ' Sauvegarder en JSON
            gestion.SauvegarderJson(filePath)

        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message,
                "Erreur",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub

    Public Function IsJsonValid(json As String) As Boolean
        Try
            JToken.Parse(json)
            Return True
        Catch
            Return False
        End Try
    End Function

    Public Sub LireundocumentjsonToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LireundocumentjsonToolStripMenuItem.Click

        Dim ofd As New System.Windows.Forms.OpenFileDialog With {
            .Title = "Choisir un fichier JSON",
            .Filter = "Fichiers JSON|*.json|Fichiers XML|*.xml|Fichiers texte|*.txt|Tous les fichiers|*.*"
        }

        Dim result As DialogResult = ofd.ShowDialog()

        If result = DialogResult.OK Then
            ChargerFichier(ofd.FileName)
        End If
    End Sub

    Private Sub ChargerFichier(filePath As String)
        Try
            Dim contenu As String = File.ReadAllText(filePath)
            Dim extension As String = Path.GetExtension(filePath).ToLower()

            MessageBox.Show("Extension détectée : " & extension)

            Dim viewer As New UniversalViewerForm()
            viewer.LoadContent(contenu, extension, Path.GetFileName(filePath))
            viewer.ShowDialog(Me)

            MsgBox("Texte dans VieverBox : " & viewer.ViewerBox.Text.Length)

        Catch ex As IOException
            MessageBox.Show("Erreur de lecture/écriture: " & ex.Message)
        Catch ex As JsonException
            MessageBox.Show("Erreur de format JSON: " & ex.Message)
        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message)
        Finally
            MessageBox.Show("L'exécution du processus est terminée.") ' Vous êtes invité à enregistrer les modifications apportées au nouveau document.")
        End Try
    End Sub

    Public Sub New(param As String)

        'This call is required by the designer
        InitializeComponent()
        'Initialisation de l'élément de menu
        tsmiSupprimerlesfichiersJSON = New ToolStripMenuItem("Supprimer les fichiers JSON")

    End Sub

    Private Sub tsmiSupprimerlesfichiersJSON_Click(sender As Object, e As EventArgs) Handles tsmiSupprimerlesfichiersJSON.Click

        Dim directoryName As String = Path.Combine(AppContext.BaseDirectory, "Téléchargements")
        'Suppression des fichiers JSON
        For Each deleteFile In Directory.GetFiles(directoryName, "*.json", IO.SearchOption.TopDirectoryOnly)
            File.Delete(deleteFile)
        Next
        MsgBox("Tous les fichiers JSON ont été supprimés.")

        'Compte des répertoires contenant des fichiers JSON
        Dim count As Integer = Directory.EnumerateFiles(directoryName, "*.json", IO.SearchOption.AllDirectories).Count()
        MsgBox("Nombre de fichiers JSON restants : " & count)

    End Sub

    Public Function ListeDossiers(Chemin As String) As Integer

        Return Directory.EnumerateFiles(Chemin, "*.json", IO.SearchOption.AllDirectories).Count()

    End Function

    Private Sub PictureBox1_LoadCompleted(sender As Object, e As AsyncCompletedEventArgs) Handles PictureBox1.LoadCompleted

        If e.Error IsNot Nothing Or PictureBox1.Image.Equals(PictureBox1.ErrorImage) Then
            MessageBox.Show("Une erreur s'est produite lors du chargement de l'image.")
        End If

    End Sub

    Public Sub ToolStripStatusLabel6_MouseMove(sender As Object, e As MouseEventArgs) Handles ToolStripStatusLabel6.MouseMove

        Dim numbers As Long

        Dim di As New DirectoryInfo(Path.Combine(AppContext.BaseDirectory, "Librairies"))
        Dim fiArr As FileInfo() = di.GetFiles()
        Dim fri As FileInfo
        For Each fri In fiArr
            numbers = CLng(numbers + (fri.Length / 3188))
        Next fri
        ToolStripStatusLabel6.Text = "Affichage du nombre total d'enregistrements : " & numbers

    End Sub

    Private Sub ComboBox2_DrawItem(sender As Object, e As DrawItemEventArgs) Handles ComboBox2.DrawItem
        If e.Index < 0 Then
            Return
        End If
        Dim text As String = ComboBox2.GetItemText(ComboBox2.Items(e.Index))
        e.DrawBackground()

        Using br As New SolidBrush(e.ForeColor)
            e.Graphics.DrawString(text, e.Font, br, e.Bounds)
        End Using

        If (e.State And DrawItemState.Selected) = DrawItemState.Selected Then
            ToolTip1.Show(text, ComboBox2, e.Bounds.Right, e.Bounds.Bottom)
        End If

        e.DrawFocusRectangle()
    End Sub

    Private Sub ComboBox2_DropDownClosed(sender As Object, e As EventArgs) Handles ComboBox2.DropDownClosed
        ToolTip1.Hide(ComboBox2)
    End Sub

    'Cet événement se déclenche chaque fois que le texte de TextBox1 change.
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        bIsModified = True
        'Indique que le contenu a été modifié.
    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged
        bIsModified = True
    End Sub

    Private Sub TextBox4_TextChanged(sender As Object, e As EventArgs) Handles TextBox4.TextChanged

        bIsModified = True

    End Sub

    Public Sub ConvertWordToPDF(filename As Object, directoryPath As String)

        Dim wordApplication As New Word.Application
        Dim wordDocument As Word.Document = Nothing
        Dim outputFilename As String

        Try

            Cursor = Cursors.WaitCursor

            wordDocument = wordApplication.Documents.Open(filename)
            outputFilename = Path.ChangeExtension(CStr(filename), "pdf")

            wordDocument.ExportAsFixedFormat(outputFilename, WdExportFormat.wdExportFormatPDF, True, WdExportOptimizeFor.wdExportOptimizeForOnScreen, WdExportRange.wdExportAllDocument, 0, 0, WdExportItem.wdExportDocumentContent, True, True, WdExportCreateBookmarks.wdExportCreateNoBookmarks, True, True, False)

            Cursor = Cursors.Default

        Catch ex As Exception
            'Afficher le message de l'exception.
            MessageBox.Show(ex.Message)

            'Affiche la trace de la pile, qui est une liste des méthodes en cours d'exécution.
            MessageBox.Show("Stack Trace : " & vbCrLf & ex.StackTrace)
        Finally
            If wordDocument IsNot Nothing Then
                wordDocument.Close(False)
                wordDocument = Nothing
            End If

            If wordApplication IsNot Nothing Then
                wordApplication.Quit()
                wordApplication = Nothing
            End If
        End Try

    End Sub

    Private Sub CréerundocumentauformatPDFToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CréerundocumentauformatPDFToolStripMenuItem.Click

        Dim docxPath As String = Path.Combine(AppContext.BaseDirectory, "Téléchargements", TextBox1.Text.Trim() & ".docx")
        Dim pdfDirectory As String = Path.Combine(AppContext.BaseDirectory, "Téléchargements") ' Par exemple, le même dossier que le .docx

        'Vérifiez l'existence du fichier .docx
        If Computer.FileSystem.FileExists(docxPath) Then
            MessageBox.Show("Le fichier document existe.", "Prenommer", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            MessageBox.Show("Le fichier document n'existe pas. En choisissant de créer un fichier .docx, les données du document pourront alors être exportées vers le nouveau fichier.", "Prenommer", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        'Convertir le document Word en PDF
        ConvertWordToPDF(docxPath, pdfDirectory)

        ToolStripStatusLabel1.ForeColor = System.Drawing.Color.DarkGreen
        ToolStripStatusLabel1.Text = "Fiche générée avec succès dans le dossier Téléchargements !"

        MessageBox.Show("L'exécution du processus est terminée.", "Prenommer")

    End Sub

    Private Sub TextBox15_TextChanged(sender As Object, e As EventArgs) Handles TextBox15.TextChanged

        bIsModified = True

    End Sub

    Private Sub TextBox5_TextChanged(sender As Object, e As EventArgs) Handles TextBox5.TextChanged

        bIsModified = True

    End Sub

    Private Sub TextBox7_TextChanged(sender As Object, e As EventArgs) Handles TextBox7.TextChanged

        bIsModified = True

    End Sub

    Private Sub TextBox9_TextChanged(sender As Object, e As EventArgs) Handles TextBox9.TextChanged

        bIsModified = True

    End Sub

    Private Sub TextBox13_TextChanged(sender As Object, e As EventArgs) Handles TextBox13.TextChanged

        bIsModified = True

    End Sub

    Private Sub TextBox18_TextChanged(sender As Object, e As EventArgs) Handles TextBox18.TextChanged

        bIsModified = True

    End Sub

    Private Sub TextBox23_TextChanged(sender As Object, e As EventArgs) Handles TextBox23.TextChanged

        bIsModified = True

    End Sub

    Private Sub TextBox24_TextChanged(sender As Object, e As EventArgs) Handles TextBox24.TextChanged

        bIsModified = True

    End Sub

    Private Sub TextBox25_TextChanged(sender As Object, e As EventArgs) Handles TextBox25.TextChanged

        bIsModified = True

    End Sub

    Private Sub TextBox26_TextChanged(sender As Object, e As EventArgs) Handles TextBox26.TextChanged

        bIsModified = True

    End Sub

    Private Sub TextBox28_TextChanged(sender As Object, e As EventArgs) Handles TextBox28.TextChanged

        bIsModified = True

    End Sub

    Private Sub TextBox29_TextChanged(sender As Object, e As EventArgs) Handles TextBox29.TextChanged

        bIsModified = True

    End Sub

    Private Sub TextBox33_TextChanged(sender As Object, e As EventArgs) Handles TextBox33.TextChanged

        bIsModified = True

    End Sub

    Private Sub RichTextBox1_TextChanged(sender As Object, e As EventArgs) Handles RichTextBox1.TextChanged

        bIsModified = True

    End Sub

    Public p As New Process
    Private app As Object
    Private htmlContent As String

    Private Sub RichTextBox1_LinkClicked(sender As Object, e As LinkClickedEventArgs) Handles RichTextBox1.LinkClicked

        If CheckForInternetConnection() Then

            Try
                'Utilise le navigateur par défaut
                Process.Start(e.LinkText)
            Catch ex As Exception
                MessageBox.Show("Impossible d'ouvrir le lien : " & ex.Message)
            End Try
        Else
            MessageBox.Show("Vous n'êtes pas connecté à Internet.")
        End If

    End Sub

    Public Sub StopWebProcess()

        p.Kill()

    End Sub

    Public Shared Async Function CheckForInternetConnectionAsync() As Task(Of Boolean)

        Try
            Using client As New HttpClient()
                Dim response = Await client.GetAsync("https://www.google.com")
                Return response.IsSuccessStatusCode
            End Using
        Catch
            Return False
        End Try

    End Function

    Public Async Sub VérifierConnexionInternet()

        Dim estConnecté As Boolean = Await CheckForInternetConnectionAsync()

        If estConnecté Then
            MessageBox.Show("Connexion Internet disponible.")
        Else
            MessageBox.Show("Pas de connexion Internet.")
        End If

    End Sub

    Public Function TestInternetConnection() As Boolean

        Try
            Using ping As New NetworkInformation.Ping()
                Dim pingReply = ping.Send("google.com", 3000) 'Délai d'attente de 3000 ms (3 secondes)
                If pingReply.Status = NetworkInformation.IPStatus.Success Then
                    Return True
                End If
            End Using
        Catch ex As Exception
            'Vous pouvez éventuellement ajouter une gestion de l'exception ici, par exemple.
            MessageBox.Show("Erreur : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return False

    End Function

    Public Shared Function CheckForInternetConnection() As Boolean

        Try
            Using client = New WebClient()
                Using stream = client.OpenRead("https://www.google.com")
                    Return True
                End Using
            End Using
        Catch
            Return False
        End Try

    End Function

    Private Sub TextBox31_KeyUp(sender As Object, e As KeyEventArgs)

        If (e.KeyValue = 13 Or e.KeyValue = 10) And TextBox31.ReadOnly Then

            Exit Sub

        ElseIf (e.KeyValue = 13 Or e.KeyValue = 10) And Not TextBox31.ReadOnly Then

            MessageBox.Show("Attention : Saut de ligne ou retour chariot décelé dans cette zone de texte. Utilisez la souris pour répondre au bouton affiché dans la boîte de message.", "Correction automatique de la mise en forme", MessageBoxButtons.OK)
            TextBox31.Text = New [String](TextBox31.Text.Where(Function(ch, i) i < TextBox31.Text.Length - 2).ToArray())
            TextBox31.SelectionStart = TextBox31.Text.Length

        End If

    End Sub

    Private Sub RichTextBox1_MouseHover(sender As Object, e As EventArgs) Handles RichTextBox1.MouseHover

        Dim s As String = Trim(RichTextBox1.Text)

        If Not String.IsNullOrEmpty(s) And RichTextBox1.ReadOnly Then
            Dim _uri As String = s
            If Not Uri.IsWellFormedUriString(_uri, UriKind.RelativeOrAbsolute) Then
                MessageBox.Show("L'URL n'est pas considérée comme valide.", "Prénommer", MessageBoxButtons.OK)
                RichTextBox1.Focus()
                RichTextBox1.Select(0, RichTextBox1.Text.Length)
            End If
        End If

    End Sub

    Private Function GetFormTitle(f As Form) As String
        If f Is Nothing OrElse f.IsDisposed Then Return String.Empty

        ' Si on n'est pas sur le thread UI, Invoke exécute directement la fonction sur le thread UI
        Return If(f.InvokeRequired, CStr(f.Invoke(Function() f.Text)), f.Text)
    End Function

    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click

        Try
            Process.Start("https://www.wikipedia.org")

        Catch ex As Exception
            MessageBox.Show("Impossible de charger la page Web." & vbCrLf & ex.Message)
        End Try

    End Sub

    Private Sub PictureBox4_MouseEnter(sender As Object, e As EventArgs) Handles PictureBox4.MouseEnter

        PictureBox4.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox4.Cursor = Cursors.Hand

    End Sub

    Private Sub PictureBox4_MouseLeave(sender As Object, e As EventArgs) Handles PictureBox4.MouseLeave

        PictureBox4.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox4.Cursor = Cursors.Default

    End Sub

    Private Sub UpdateTextPosition()

        Dim g As Graphics = CreateGraphics()
        Dim startingPoint As Double = (Width / 2) - (g.MeasureString(Text.Trim(), Font).Width / 2)
        Dim widthOfASpace As Double = g.MeasureString(" ", Font).Width
        Dim tmp As String = " "
        Dim tmpWidth As Double = 0

        While (tmpWidth + widthOfASpace) < startingPoint
            tmp += " "
            tmpWidth += widthOfASpace
        End While

        Text = tmp + Text.Trim()

    End Sub

    Private Sub TreeView1_AfterExpand(sender As Object, e As TreeViewEventArgs) Handles TreeView1.AfterExpand

        Dim Url As String = WebUtility.UrlDecode(RichTextBox1.Text)

        RichTextBox1.ReadOnly = False
        RichTextBox1.Text = Url
        RichTextBox1.ReadOnly = True

    End Sub

    Private Sub PictureBox1_MouseHover(sender As Object, e As EventArgs) Handles PictureBox1.MouseHover

        If PictureBox1.Image IsNot Nothing Then
            'Créer une copie explicite de l'image comme Bitmap
            Using img As New Bitmap(PictureBox1.Image)
                Using copy As New Bitmap(img.Width, img.Height)
                    Using ia As New ImageAttributes()

                        'Définir la matrice pour passer l'image en niveaux de gris
                        Dim cm As New ColorMatrix(New Single()() {
            New Single() {0.3, 0.3, 0.3, 0, 0},
            New Single() {0.59, 0.59, 0.59, 0, 0},
            New Single() {0.11, 0.11, 0.11, 0, 0},
            New Single() {0, 0, 0, 1, 0},
            New Single() {0, 0, 0, 0, 1}
        })

                        ia.SetColorMatrix(cm)

                        'Utiliser Graphics pour dessiner l'image
                        Using g As Graphics = Graphics.FromImage(copy)
                            g.DrawImage(
                img,
                New System.Drawing.Rectangle(0, 0, img.Width, img.Height),
                0, 0, img.Width, img.Height,
                GraphicsUnit.Pixel, ia
            )
                        End Using

                        'Mettre à jour l'image du PictureBox
                        PictureBox1.Image = New Bitmap(copy)
                    End Using
                End Using
            End Using
        Else
            'Gérer le cas où aucune image n'est présente
            Return
        End If

    End Sub

    Private Sub ContacteznousToolStripMenuItem_Click(sender As Object, e As EventArgs)

        Dim oForm As Contactform
        oForm = New Contactform()
        oForm.Show()

    End Sub

    'Fonction pour nettoyer le nom du fichier en supprimant les caractères non valides
    Private Function NettoyerNomFichier(nom As String) As String

        Dim invalidCharsPattern As String = Regex.Escape(New String(Path.GetInvalidFileNameChars()))
        Dim regexInstance As New Regex("[" & invalidCharsPattern & "]")  ' Correction du nom de variable

        Return regexInstance.Replace(nom, "_")  ' Correction de l'appel à Replace

    End Function

    Public Sub GenererunfichierdocxToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GenererunfichierdocxToolStripMenuItem.Click
        Try

            btnGenererWord.PerformClick() ' Simule un clic sur le bouton pour générer le document Word
            Refresh()

        Catch ex As Exception
            MessageBox.Show("Erreur critique : " & ex.Message)
        End Try

    End Sub

    Private Sub ODTToolStripMenuItem_Click(sender As Object, e As EventArgs)

        Dim myStream As Stream = Nothing
        Dim OpenFileDialog1 As New System.Windows.Forms.OpenFileDialog With {
.InitialDirectory = "c:\",
.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*",
.FilterIndex = 2,
.RestoreDirectory = True
}

        If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
            Try
                myStream = OpenFileDialog1.OpenFile()
                If myStream IsNot Nothing Then
                    ' Insérez le code pour lire le flux ici.
                End If
            Catch Ex As Exception
                MessageBox.Show("Impossible de lire le fichier à partir du disque. Erreur d'origine : " & Ex.Message)
            Finally
                'Vérifiez ceci à nouveau, car nous devons nous assurer que nous n'avons pas lancé d'exception à l'ouverture.
                myStream?.Close()
            End Try
        End If

    End Sub

    Public Function CheckExistItem(listText As String) As Boolean

        For Each item As ListViewItem In ListView1.Items
            If item.ToString = listText Then
                Return True
                ' S'il existe.
            End If
        Next

        Return False
        'S'il n'existe pas après avoir parcouru tous les éléments.

    End Function

    Public Sub CréerUnDocumentMarkDownMDToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CréerUnDocumentMarkDownMDToolStripMenuItem.Click
        Try
            ' 1. Définition du dossier de destination des projets (.md et images)
            ' Chemin : [Dossier App]\Téléchargements\MesProjetsMD
            Dim projectsFolder As String = Path.Combine(AppContext.BaseDirectory, "Téléchargements", "MesProjetsMD")

            ' Création sécurisée du dossier s'il n'existe pas
            If Not Directory.Exists(projectsFolder) Then
                Directory.CreateDirectory(projectsFolder)
            End If

            ' 2. Vérification de la sélection TreeView (Optionnel selon vos besoins)
            ' Remarque : Ajustez cette condition si vous voulez interdire la création sans sélection
            If TreeView1.SelectedNode Is Nothing Then
                MsgBox("Aucun élément sélectionné dans l'arbre.", MsgBoxStyle.Exclamation)
                ' Si vous voulez stopper l'exécution si rien n'est sélectionné, décommentez la ligne suivante :
                ' Exit Sub
            End If

            ' 3. Préparation du nom et du chemin du fichier Markdown
            Dim nomNettoyé As String = CleanFileName(TextBox1.Text.Trim())
            Dim titreNettoyé As String = CleanFileName(TextBox2.Text.Trim())
            Dim fileName As String = $"{titreNettoyé}_{nomNettoyé}.md"

            ' Définition systématique de markdownPath
            Dim markdownPath As String = Path.Combine(projectsFolder, fileName)


            ' 4. Gestion de l'image (si un nom/chemin d'image est fourni)
            Dim rawImageInput As String = TextBox33.Text.Trim()
            Dim justFileName As String = ""

            If Not String.IsNullOrEmpty(rawImageInput) Then
                ' On extrait uniquement le nom du fichier (ex: "photo.jpg") au cas où l'utilisateur entre un chemin complet
                justFileName = Path.GetFileName(rawImageInput)

                ' On détermine la sous-chemise (ex: "C" si l'image commence par C)
                Dim subFolder As String = ""
                If justFileName.Length > 0 Then
                    subFolder = justFileName.Substring(0, 1).ToUpper() ' ex: "C"
                End If

                ' Chemin source réel : [Dossier App]\Images\[Sous-dossier]\photo.jpg
                Dim imageSourcePath As String = Path.Combine(AppContext.BaseDirectory, "Images", subFolder, justFileName)

                ' Si l'image n'est pas rangée dans une sous-lettre, décommentez la ligne ci-dessous à la place :
                ' Dim imageSourcePath As String = Path.Combine(AppContext.BaseDirectory, "Images", justFileName)

                ' Destination : [Dossier App]\Téléchargements\MesProjetsMD\photo.jpg
                Dim imageTargetPath As String = Path.Combine(projectsFolder, justFileName)

                ' Copie sécurisée de l'image
                Try
                    If File.Exists(imageSourcePath) Then
                        ' On copie l'image vers le dossier de destination (overwrite = true)
                        File.Copy(imageSourcePath, imageTargetPath, True)
                    Else
                        MsgBox($"Attention : L'image source est introuvable ici :" & vbCrLf & imageSourcePath, MsgBoxStyle.Critical)
                    End If
                Catch exImage As Exception
                    MsgBox($"Erreur lors de la copie de l'image : {exImage.Message}", MsgBoxStyle.Critical)
                End Try
            End If

            ' 5. Construction du contenu Markdown
            Dim sb As New StringBuilder()
            sb.AppendLine($"# {TextBox2.Text.Trim()} {TextBox1.Text.Trim()}")
            sb.AppendLine()
            sb.AppendLine("## Informations générales")
            sb.AppendLine()
            sb.AppendLine($"- **Nom complet** : {TextBox1.Text.Trim()}")
            sb.AppendLine($"- **Titre** : {TextBox2.Text.Trim()}")
            sb.AppendLine($"- **Charge** : {TextBox4.Text.Trim()}")
            sb.AppendLine($"- **Institut** : {TextBox15.Text.Trim()}")
            sb.AppendLine($"- **Célébration** : {TextBox5.Text.Trim()}")
            sb.AppendLine($"- **Naissance** : {TextBox7.Text.Trim()}")
            sb.AppendLine($"- **Décès** : {TextBox9.Text.Trim()}")
            sb.AppendLine($"- **Autres fêtes** : {TextBox13.Text.Trim()}")
            sb.AppendLine($"- **Autres noms** : {TextBox18.Text.Trim()}")
            sb.AppendLine($"- **Vénérable** : {TextBox23.Text.Trim()}")
            sb.AppendLine($"- **Béatification** : {TextBox24.Text.Trim()}")
            sb.AppendLine($"- **Canonisation** : {TextBox25.Text.Trim()}")
            sb.AppendLine($"- **Titre principal** : {TextBox26.Text.Trim()}")
            sb.AppendLine($"- **Patron** : {TextBox28.Text.Trim()}")
            sb.AppendLine($"- **Lien** : {TextBox29.Text.Trim()}")

            ' Si une image a été spécifiée, on insère le lien Markdown relatif
            If Not String.IsNullOrEmpty(justFileName) Then
                Dim markdownLink As String = justFileName.Replace(" ", "%20")
                sb.AppendLine($"- **Représentation** : ![Image](./{markdownLink})")
            End If

            sb.AppendLine($"- **Biographie** : {TextBox31.Text.Trim()}")
            sb.AppendLine($"- **Origine** : {RichTextBox1.Text.Trim()}")
            sb.AppendLine($"- **Date** : {Date.Now:dd/MM/yyyy}")

            ' 6. Écriture du fichier Markdown
            File.WriteAllText(markdownPath, sb.ToString(), Encoding.UTF8)

            ' Message de succès
            MsgBox($"Fichier créé avec succès !" & vbCrLf & "Emplacement : " & markdownPath, MsgBoxStyle.Information)

        Catch ex As Exception
            MsgBox($"Erreur lors de la création : {ex.Message}", MsgBoxStyle.Critical)
        End Try
    End Sub

    ''' <summary>
    ''' Nettoie le nom du fichier pour éviter les caractères interdits par Windows
    ''' </summary>
    Private Function CleanFileName(name As String) As String
        If String.IsNullOrWhiteSpace(name) Then Return "SansNom"
        Dim invalidChars As String = New String(Path.GetInvalidFileNameChars()) & New String(Path.GetInvalidPathChars())
        For Each c In invalidChars
            name = name.Replace(c, "_"c)
        Next
        Return name
    End Function

    'Fonction pour générer le contenu HTML
    Private Function GetImageMarkdown(imageName As String) As String

        If String.IsNullOrWhiteSpace(imageName) Then
            Return "![Image non disponible](#)"
        End If

        'Nettoyer le nom du fichier
        Dim ImageFileName As String = imageName.Trim().Replace(" ", "_") & ".jpg"
        Dim imagePath As String = $"./{ImageFileName}" ' Utilisation d'un chemin relatif

        'Vérifier si l'image existe dans le répertoire Documents
        Dim absolutePath As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Documents", ImageFileName)

        If Not File.Exists(absolutePath) Then
            Return "![Image non disponible](#)"
        End If

        'Retourner le Markdown pour l'image
        Return $"![Représentation]({imagePath})"

    End Function

    Public Function GenerateHTML() As String

        Dim sb As New StringBuilder()

        'Ajoutez le code HTML ici
        sb.AppendLine("<!DOCTYPE html>")
        sb.AppendLine("<html>")
        sb.AppendLine("<head>")
        sb.AppendLine("<style>")
        sb.AppendLine(".tooltip { position: relative; display: inline-block; }")
        sb.AppendLine(".tooltip .tooltiptext { visibility: hidden; width: 120px; background-color: #555; color: #fff; text-align: center; border-radius: 5px; padding: 5px 0; position: absolute; z-index: 1; bottom: 125%; left: 50%; margin-left: -60px; opacity: 0; transition: opacity 0.3s; }")
        sb.AppendLine(".tooltip:hover .tooltiptext { visibility: visible; opacity: 1; }")
        sb.AppendLine("</style>")
        sb.AppendLine("</head>")
        sb.AppendLine("<body>")
        sb.AppendLine("<div class='tooltip'>")
        sb.AppendLine("<img src='C:\Users\admin\Documents\TextBox33.Text' alt='Prenommer'>")
        sb.AppendLine("<span class='tooltiptext'>Texte au survol</span>")
        sb.AppendLine("</div>")
        sb.AppendLine("</body>")
        sb.AppendLine("</html>")

        Return sb.ToString()

    End Function

    Private Function IsValidFileName(fileName As String) As Boolean

        Return Not String.IsNullOrWhiteSpace(fileName) AndAlso fileName.All(Function(c) Char.IsLetterOrDigit(c) OrElse c = "_" OrElse c = "-")

    End Function

    Private Sub SaveFile()

        Dim rawFileName As String = TextBox1.Text.Trim()

        If Not IsValidFileName(rawFileName) Then
            MessageBox.Show("Nom de fichier invalide. Veuillez entrer un nom de fichier valide.")
            Return
        End If

        Dim fileName As String = $"{rawFileName}.md"
        'Sauvegarde du fichier
        ' ...

    End Sub

    Private Sub NettoyerLignesVides(filePath As String)

        Try
            'Lire toutes les lignes non vides et les réécrire
            Dim lignes = File.ReadAllLines(filePath).Where(Function(l) Not String.IsNullOrWhiteSpace(l)).ToArray()
            File.WriteAllLines(filePath, lignes, Encoding.UTF8)
        Catch ex As Exception
            'Enregistrer les erreurs liées au nettoyage dans le fichier d'erreurs
            File.AppendAllText("audit_erreurs.txt", $"Erreur lors du nettoyage de {filePath} : {ex.Message}{Environment.NewLine}")
        End Try

    End Sub

    Public Sub VerifierFichier(sender As Object, e As EventArgs)

        MessageBox.Show("Le menu Vérification et sauvegarde fichiers a été activé.")

        Try

            'Définir les chemins pour les répertoires et le fichier d'erreurs
            Dim directoryPath As String = Path.Combine(AppContext.BaseDirectory, "Librairies")
            Dim backupPath As String = Path.Combine(AppContext.BaseDirectory, "Librairies_Backup")
            Dim erreurs As New List(Of String)()

            If Not Directory.Exists(backupPath) Then
                Directory.CreateDirectory(backupPath)
            End If

            'Sauvegarder les fichiers si besoin
            If Directory.Exists(directoryPath) Then
                SauvegarderRepertoire(directoryPath, backupPath)
            Else
                MsgBox($"Le répertoire {directoryPath} n'existe pas.")
                Return
            End If

            'Vérification des fichiers
            For Each filePath As String In Directory.GetFiles(directoryPath, "*.librairie")
                Dim lignes = File.ReadAllLines(filePath, Encoding.UTF8)
                If Not VerifierContenuLibrairie(lignes, filePath, erreurs) Then
                    erreurs.Add($"Erreur détectée dans : {Path.GetFileName(filePath)}")
                End If
            Next

            'Écrire les erreurs dans un fichier
            Dim erreursPath As String = Path.Combine(directoryPath, "audit_erreurs.txt")
            If erreurs.Count > 0 Then
                File.WriteAllLines(erreursPath, erreurs)
                MessageBox.Show($"Audit terminé avec {erreurs.Count} erreurs. Voir audit_erreurs.txt.", "Audit terminé", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                If File.Exists(erreursPath) Then
                    File.Delete(erreursPath)
                End If
                MessageBox.Show("Audit terminé : aucun problème détecté. Pas de fichier généré.", "Audit terminé", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

            'Corriger les fichiers de librairies
        Catch ex As Exception
            MsgBox($"Une erreur s'est produite : {ex.Message}")
        End Try

    End Sub

    Private Sub CorrigerFichiersLibrairies(directoryPath As String)

        'Définir le chemin du répertoire principal
        Dim mainDirectoryPath As String = Path.Combine(AppContext.BaseDirectory, "Logs")

        'Définir le chemin pour stocker les fichiers corrigés
        Dim correctionsPath As String = Path.Combine(mainDirectoryPath, "Librairies_Corriges")

        'Créer le répertoire des corrections s'il n'existe pas
        If Not Directory.Exists(correctionsPath) Then
            Directory.CreateDirectory(correctionsPath)
        End If

        'Boucle pour parcourir chaque fichier de librairie
        For Each filePath As String In Directory.GetFiles(directoryPath, "*.librairie")
            Try
                'Lire le contenu du fichier
                Dim content As String = File.ReadAllText(filePath)
                'Vérification des erreurs
                If DetecterErreurs(content) Then
                    'Copier le fichier dans le répertoire des corrections
                    Dim correctedFilePath As String = Path.Combine(correctionsPath, Path.GetFileName(filePath))
                    File.Copy(filePath, correctedFilePath, True)

                    'Appliquer les corrections
                    content = CorrigerContenu(content)

                    'Réécrire le fichier corrigé
                    File.WriteAllText(correctedFilePath, content, Encoding.UTF8)
                    MsgBox($"Correction appliquée au fichier : {Path.GetFileName(filePath)}", MsgBoxStyle.Information)
                End If
            Catch ex As Exception
                MsgBox($"Erreur lors de la correction du fichier {Path.GetFileName(filePath)} : {ex.Message}", MsgBoxStyle.Critical)
            End Try
        Next

        MsgBox("Processus de correction terminé.", MsgBoxStyle.Information)

    End Sub

    Private Function DetecterErreurs(content As String) As Boolean

        'Exemple de détection d'erreurs : vérifier la longueur de certaines lignes
        If content.Length < 50 Then
            Return True 'Simule une erreur
        End If
        Return False

    End Function

    Private Function CorrigerContenu(content As String) As String
        'Exemple : Appliquer des corrections simples (ajout d'une ligne de correction)
        Return content & vbCrLf & "Correction appliquée automatiquement."
    End Function

    Private Function DiviserLigneEnChamps(ligne As String) As String()
        Dim champs As New List(Of String)()
        Dim position As Integer = 0

        For Each longueur In LongueursChamps
            If position + longueur > ligne.Length Then
                'Si la ligne est plus courte que prévu, ajouter un champ vide
                champs.Add(String.Empty)
            Else
                'Extraire le champ selon sa longueur
                champs.Add(ligne.Substring(position, longueur).Trim())
            End If
            position += longueur
        Next

        Return champs.ToArray()

    End Function

    Private Function ExtraireChamp(ligne As String, indexDebut As Integer, longueur As Integer) As String
        If String.IsNullOrEmpty(ligne) Then Return String.Empty
        If indexDebut < 0 OrElse indexDebut >= ligne.Length Then Return String.Empty

        Dim longueurUtile As Integer = System.Math.Min(longueur, ligne.Length - indexDebut)
        Return ligne.Substring(indexDebut, longueurUtile).Trim()
    End Function

    Private Function VerifierContenuLibrairie(lignes As String(), filePath As String, erreurs As List(Of String)) As Boolean

        Dim contenuCorrect As Boolean = True

        For i As Integer = 0 To lignes.Length - 1
            Dim ligne = lignes(i)
            Dim ligneNumero = i + 1

            'Vérification des lignes vides
            If String.IsNullOrWhiteSpace(ligne) Then
                erreurs.Add($"Fichier {Path.GetFileName(filePath)} - Ligne {ligneNumero} : Ligne vide détectée.")
                contenuCorrect = False
                Continue For
            End If

            'Vérification de la longueur totale de la ligne
            If ligne.Length <> 3188 Then
                erreurs.Add($"Fichier {Path.GetFileName(filePath)} - Ligne {ligneNumero} : Longueur totale incorrecte. Longueur attendue : 3188, Longueur trouvée : {ligne.Length}.")
                contenuCorrect = False
            End If

            'Vérification des champs individuels
            Dim champs = DiviserLigneEnChamps(ligne)
            For j As Integer = 0 To champs.Length - 1
                If champs(j).Length > LongueursChamps(j) Then
                    erreurs.Add($"Fichier {Path.GetFileName(filePath)} - Ligne {ligneNumero}, Champ {j + 1} : Le champ dépasse les limites de la ligne.")
                    contenuCorrect = False
                End If
            Next
        Next

        Return contenuCorrect

    End Function

    Private Function ConvertirEnStructure(ligne As String) As FicheArticle

        'Convertir une ligne en structure Article
        'Note : Utiliser les positions fixes des champs si nécessaire
        'Exemple d'assignation (ajuster en fonction du format des fichiers)

        Dim article As New FicheArticle With {
            .Title = ligne.Substring(1, 18).Trim(),
            .Name = ligne.Substring(19, 90).Trim(),
            .Charge = ligne.Substring(109, 120).Trim(),
            .Institute = ligne.Substring(229, 120).Trim(),
            .Celebration = ligne.Substring(349, 120).Trim(),
            .Birth = ligne.Substring(469, 120).Trim(),
            .Death = ligne.Substring(589, 120).Trim(),
            .Otherparties = ligne.Substring(709, 120).Trim(),
            .Othernames = ligne.Substring(829, 120).Trim(),
            .Venerable = ligne.Substring(949, 120).Trim(),
            .Beatified = ligne.Substring(1069, 120).Trim(),
            .Canonized = ligne.Substring(1189, 120).Trim(),
            .Heading = ligne.Substring(1309, 120).Trim(),
            .Patron = ligne.Substring(1429, 120).Trim(),
            .Link = ligne.Substring(1549, 120).Trim(),
            .Image = ligne.Substring(1669, 120).Trim(),
            .Biography = ligne.Substring(1789, 1200).Trim(),
            .Origin = ligne.Substring(2989, 200).Trim()
        }

        Return article

    End Function

    Private Function ObtenirValeurChamp(article As FicheArticle, champ As String) As String

        'Obtenir la valeur d'un champ donné dans la structure Article
        Select Case champ
            Case "Title" : Return article.Title

            Case "Name" : Return article.Name

            Case "Charge" : Return article.Charge

            Case "Institute" : Return article.Institute

            Case "Celebration" : Return article.Celebration

            Case "Birth" : Return article.Birth

            Case "Death" : Return article.Death

            Case "Otherparties" : Return article.Otherparties

            Case "Othernames" : Return article.Othernames

            Case "Venerable" : Return article.Venerable

            Case "Beatified" : Return article.Beatified

            Case "Canonized" : Return article.Canonized

            Case "Heading" : Return article.Heading

            Case "Patron" : Return article.Patron

            Case "Link" : Return article.Link

            Case "Image" : Return article.Image

            Case "Biography" : Return article.Biography

            Case "Origin" : Return article.Origin

            Case Else : Return ""
        End Select

    End Function

    Private Sub CorrigerArticle(ByRef article As FicheArticle, taillesMax As Dictionary(Of String, Integer))

        'Exemple de correction en tronquant les valeurs trop longues
        article.Title = article.Title.Substring(0, System.Math.Min(article.Title.Length, taillesMax("Title")))
        article.Name = article.Name.Substring(0, System.Math.Min(article.Name.Length, taillesMax("Name")))
        article.Charge = article.Charge.Substring(0, System.Math.Min(article.Charge.Length, taillesMax("Charge")))
        article.Institute = article.Institute.Substring(0, System.Math.Min(article.Institute.Length, taillesMax("Institute")))
        article.Celebration = article.Celebration.Substring(0, System.Math.Min(article.Celebration.Length, taillesMax("Celebration")))
        article.Birth = article.Birth.Substring(0, System.Math.Min(article.Birth.Length, taillesMax("Birth")))
        article.Death = article.Death.Substring(0, System.Math.Min(article.Death.Length, taillesMax("Death")))
        article.Otherparties = article.Otherparties.Substring(0, System.Math.Min(article.Otherparties.Length, taillesMax("Otherparties")))
        article.Othernames = article.Othernames.Substring(0, System.Math.Min(article.Othernames.Length, taillesMax("Othernames")))
        article.Venerable = article.Venerable.Substring(0, System.Math.Min(article.Venerable.Length, taillesMax("Venerable")))
        article.Beatified = article.Beatified.Substring(0, System.Math.Min(article.Beatified.Length, taillesMax("Beatified")))
        article.Canonized = article.Canonized.Substring(0, System.Math.Min(article.Canonized.Length, taillesMax("Canonized")))
        article.Heading = article.Heading.Substring(0, System.Math.Min(article.Heading.Length, taillesMax("Heading")))
        article.Patron = article.Patron.Substring(0, System.Math.Min(article.Patron.Length, taillesMax("Patron")))
        article.Link = article.Link.Substring(0, System.Math.Min(article.Link.Length, taillesMax("Link")))
        article.Image = article.Image.Substring(0, System.Math.Min(article.Image.Length, taillesMax("Image")))
        article.Biography = article.Biography.Substring(0, System.Math.Min(article.Biography.Length, taillesMax("Biography")))
        article.Origin = article.Origin.Substring(0, System.Math.Min(article.Origin.Length, taillesMax("Origin")))

    End Sub

    Private Function ConvertirEnTexte(article As FicheArticle) As String
        Try
            'Assurez-vous que chaque champ n'est pas null avec If/Else ou une valeur par défaut.
            Dim ligne = $"{If(article.Title, String.Empty),-18}" &
        $"{If(article.Name, String.Empty),-90}" &
        $"{If(article.Charge, String.Empty),-120}" &
        $"{If(article.Institute, String.Empty),-120}" &
        $"{If(article.Celebration, String.Empty),-120}" &
        $"{If(article.Birth, String.Empty),-120}" &
        $"{If(article.Death, String.Empty),-120}" &
        $"{If(article.Otherparties, String.Empty),-120}" &
        $"{If(article.Othernames, String.Empty),-120}" &
        $"{If(article.Venerable, String.Empty),-120}" &
        $"{If(article.Beatified, String.Empty),-120}" &
        $"{If(article.Canonized, String.Empty),-120}" &
        $"{If(article.Heading, String.Empty),-120}" &
        $"{If(article.Patron, String.Empty),-120}" &
        $"{If(article.Link, String.Empty),-120}" &
        $"{If(article.Image, String.Empty),-120}" &
        $"{If(article.Biography, String.Empty),-1200}" &
        $"{If(article.Origin, String.Empty),-200}"

            Return ligne
        Catch ex As Exception
            'Gérer les erreurs ici (exemple : journaliser dans un fichier)
            MsgBox($"Erreur lors de la conversion en texte : {ex.Message}")
            'Retourner une valeur vide pour éviter une exception
            Return String.Empty
        End Try

    End Function

    Private Function GetTailleStructure() As Dictionary(Of String, Integer)
        'Retourne un dictionnaire des tailles maximales des champs
        Return New Dictionary(Of String, Integer) From {
{"Title", 18},
{"Name", 90},
{"Charge", 120},
{"Institute", 120},
{"Celebration", 120},
{"Birth", 120},
{"Death", 120},
{"Otherparties", 120},
{"Othernames", 120},
{"Venerable", 120},
{"Beatified", 120},
{"Canonized", 120},
{"Heading", 120},
{"Patron", 120},
{"Link", 120},
{"Image", 120},
{"Biography", 1200},
{"Origin", 200}
}
    End Function

    Public Sub AuditFichiersLibrairies()

        Dim directoryPath As String = Path.Combine(AppContext.BaseDirectory, "Librairies")
        If Not Directory.Exists(directoryPath) Then
            MessageBox.Show("Le répertoire Librairies est introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim fichiers = Directory.GetFiles(directoryPath, "*.librairie")
        If fichiers.Length = 0 Then
            MessageBox.Show("Aucun fichier .librairie trouvé dans le répertoire.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim erreurs As New List(Of String)()

        For Each fichier In fichiers
            Try
                Dim contenu = File.ReadAllText(fichier)
                'Exemple d'audit : Vérifier si une ligne dépasse 100 caractères
                Dim lignes = contenu.Split(New String() {vbCrLf}, StringSplitOptions.None)
                For Each ligne In lignes
                    If ligne.Length > 100 Then
                        erreurs.Add($"Fichier : {Path.GetFileName(fichier)} -> Ligne trop longue : {ligne.Substring(0, 50)}...")
                    End If
                Next
            Catch ex As Exception
                erreurs.Add($"Erreur lors de la lecture du fichier {Path.GetFileName(fichier)} : {ex.Message}")
            End Try
        Next

        If erreurs.Count > 0 Then
            File.WriteAllLines(Path.Combine(directoryPath, "audit_erreurs.txt"), erreurs)
            MessageBox.Show($"Audit terminé avec {erreurs.Count} erreurs. Voir audit_erreurs.txt.", "Audit terminé", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            MessageBox.Show("Audit terminé : aucun problème détecté.", "Audit terminé", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

    End Sub

    Private Sub SauvegarderRepertoire(sourcePath As String, destinationPath As String)

        Try

            'Assurez-vous que le répertoire de destination existe
            If Not Directory.Exists(destinationPath) Then
                Directory.CreateDirectory(destinationPath)
            End If

            'Copier chaque fichier dans le répertoire source
            For Each filePath As String In Directory.GetFiles(sourcePath, "*.librairie")
                Dim fileName As String = Path.GetFileName(filePath)
                Dim destFilePath As String = Path.Combine(destinationPath, fileName)

                File.Copy(filePath, destFilePath, overwrite:=True)
            Next

            'Copier les sous-répertoires si nécessaire
            For Each dirPath As String In Directory.GetDirectories(sourcePath)
                Dim dirName As String = Path.GetFileName(dirPath)
                Dim destDirPath As String = Path.Combine(destinationPath, dirName)

                SauvegarderRepertoire(dirPath, destDirPath)
            Next

            MsgBox("Sauvegarde du répertoire effectuée avec succès.")
        Catch ex As Exception
            MsgBox($"Erreur lors de la sauvegarde du répertoire : {ex.Message}")
        End Try

    End Sub

    'Gestionnaire d'événements pour le clic ListView1.
    Private Sub ListView1_Click(sender As Object, e As EventArgs) Handles ListView1.Click

        Try

            TreeView1.Nodes.Clear()
            TreeView1.Visible = False

            ViderChampsEtListes()
            PictureBox3.Visible = True

            'Assurez-vous qu'un élément est sélectionné.
            If ListView1.SelectedItems.Count > 0 Then
                'Obtenez le chemin complet du fichier sélectionné dans ListView.
                Dim selectedFilePath As String = Path.Combine(AppContext.BaseDirectory, "Librairies", ListView1.SelectedItems(0).Text)
                'Ouvrez le fichier sélectionné dans TextBox35.
                OpenFile(selectedFilePath)

                'Ajoutez le fichier à la liste des fichiers récents (en passant le chemin complet).
                AddRecentFile(selectedFilePath)

                'Mettez à jour le menu "Fichiers récents".
                SetupRecentFilesMenu()

                NumeroEncodage()

            End If

        Catch ex As Exception
            'Gérez l'exception ici, vous pouvez afficher un message d'erreur ou effectuer d'autres actions.
            MessageBox.Show("Une erreur s'est produite : " & ex.Message)

        End Try

    End Sub

    Private Sub NumeroEncodage()

        Dim Encodingnumero = ListView1.SelectedIndices(0)
        Dim Encodingpath As String = Path.Combine(AppContext.BaseDirectory, "Librairies", ListView1.Items(Encodingnumero).Text)

        Using reader As New StreamReader(Encodingpath, True)
            Dim encoding As Encoding = reader.CurrentEncoding
            Dim hasBom As Boolean = encoding.GetPreamble().Length > 0
            Dim bomText As String = If(hasBom, "avec BOM", "sans BOM")
            ToolStripStatusLabel7.Text = "Encodage : " & encoding.WebName & " " & bomText
        End Using

    End Sub

    Private Function RechercherFichierDOCX(nomPropre As String, dirPath As String) As String

        Dim files As String() = Directory.GetFiles(dirPath, "*.docx")
        Return files.FirstOrDefault(Function(f) Path.GetFileNameWithoutExtension(f).Equals(nomPropre, StringComparison.InvariantCultureIgnoreCase))

    End Function

    Private Function ObtenirCheminDOCX(nom As String) As String

        Dim nomPropre As String = NettoyerTitre(nom)
        Return Path.Combine(AppContext.BaseDirectory, "Téléchargements", nomPropre & ".docx")

        Dim dossier As String = Path.Combine(AppContext.BaseDirectory, "Téléchargements")
        nomPropre = NettoyerTitre(nom).Trim()

        MsgBox("nonPropre")

        'Vérifier si le dossier existe
        If Not Directory.Exists(dossier) Then
            MsgBox("Le répertoire spécifié n'existe pas.")
            Return Nothing
        End If

        'Nettoyer le nom
        nomPropre = Regex.Replace(nomPropre, "[^\w\s]", "")

        'Construire le chemin
        Dim cheminComplet As String = Path.Combine(dossier, nomPropre & ".docx")
        MsgBox($"Chemin généré : {cheminComplet}")

        Return cheminComplet

    End Function

    Public Function NettoyerNomFichierUnicode(input As String) As String

        If String.IsNullOrWhiteSpace(input) Then Return String.Empty

        Dim result As String = input.Trim()

        ' Supprimer uniquement les caractères interdits Windows
        For Each c As Char In Path.GetInvalidFileNameChars()
            result = result.Replace(c, "_"c)
        Next

        ' Supprimer espaces ou points finaux (interdit sous Windows)
        result = result.TrimEnd("."c, " "c)

        Return result
    End Function

    Private Function NettoyerTitre(nomComplet As String) As String

        Dim prefixes As String() = {"Bienheureuse ", "Bienheureuses ", "Bienheureux ", "Fête mariale ", "Fête religieuse ", "Saint ", "Sainte ", "Saintes ", "Saints ", "Sanctuaire marial ", "Servante de Dieu ", "Servantes de Dieu ", "Servants de Dieu ", "Serviteur de Dieu ", "Serviteurs de Dieu ", "Témoin de la foi ", "Vénérable ", "Vénérables "}

        For Each prefix In prefixes
            If nomComplet.StartsWith(prefix, StringComparison.InvariantCultureIgnoreCase) Then
                Return nomComplet.Substring(prefix.Length).Trim()
            End If
        Next

        'Retourner le titre d'origine si aucun préfixe trouvé
        Return nomComplet.Trim()

    End Function

    Public Sub RenommerFichier(
    directoryPath As String,
    oldFileName As String,
    newFileName As String)

        Try
            If Not Directory.Exists(directoryPath) Then
                MsgBox($"Dossier introuvable : {directoryPath}")
                Exit Sub
            End If

            Dim oldFilePath = Path.Combine(directoryPath, oldFileName)
            Dim newFilePath = Path.Combine(directoryPath, newFileName)

            If Not File.Exists(oldFilePath) Then
                MsgBox($"Fichier source introuvable : {oldFilePath}")
                Exit Sub
            End If

            ' 🚫 Empêcher l’écrasement
            If File.Exists(newFilePath) Then
                Dim name = Path.GetFileNameWithoutExtension(newFileName)
                Dim ext = Path.GetExtension(newFileName)
                Dim i As Integer = 1

                Do
                    newFilePath = Path.Combine(
            directoryPath,
            $"{name} ({i}){ext}")
                    i += 1
                Loop While File.Exists(newFilePath)
            End If

            If IsFileLocked(oldFilePath) Then
                MsgBox($"Le fichier est verrouillé : {oldFilePath}")
                Exit Sub
            End If

            File.Move(oldFilePath, newFilePath)

            MsgBox($"Renommage réussi : {newFilePath}")

        Catch ex As Exception
            MsgBox($"Erreur lors du renommage : {ex.Message}")
        End Try

    End Sub

    Private Sub AjouterAuJournal(message As String)

        Dim logFile As String = Path.Combine(AppContext.BaseDirectory, "Logs", "conversion_log.txt")

        'Vérifier si le dossier existe, sinon le créer
        Dim logDirectory As String = Path.GetDirectoryName(logFile)
        If Not Directory.Exists(logDirectory) Then
            Directory.CreateDirectory(logDirectory)
        End If

        'Ajouter le message au fichier journal
        File.AppendAllText(logFile, $"{Date.Now}: {message}{Environment.NewLine}")

    End Sub

    Public Sub SetupRecentFilesMenu()

        'Vérifier si le menu "Fichiers récents" existe.
        If EffacerFichiersRecentsMenuItem Is Nothing Then
            EffacerFichiersRecentsMenuItem = New ToolStripMenuItem("Fichiers récents")
        End If

        'Effacer les anciens éléments de menu.
        EffacerFichiersRecentsMenuItem.DropDownItems.Clear()

        'Récupérer la liste des fichiers récents à partir du fichier "Recent.txt".
        Dim recentFiles As List(Of String) = GetRecentFiles()

        'Ajouter les nouveaux éléments de menu pour chaque fichier récent.
        For Each filePath As String In recentFiles
            Dim fileName As String = Path.GetFileName(filePath)

            Dim menuItem As New ToolStripMenuItem(fileName)
            'Ajouter un gestionnaire d'événements pour le clic sur l'élément de menu.
            AddHandler menuItem.Click, AddressOf FichiersRecentsMenuItem_Click
            'Stocker le chemin du fichier dans la propriété Tag de l'élément de menu.
            menuItem.Tag = Path.GetFileName(filePath)

            'Ajouter l'élément de menu à FichiersRecentsMenuItem.
            EffacerFichiersRecentsMenuItem.DropDownItems.Add(menuItem)
        Next

        'S'assurer que FichiersRecentsMenuItem n'est pas déjà dans DonnéesToolStripMenuItem1.
        If Not DonnéesToolStripMenuItem1.DropDownItems.Contains(EffacerFichiersRecentsMenuItem) Then
            'Ajouter FichiersRecentsMenuItem avant "Quitter" dans DonnéesToolStripMenuItem1.
            DonnéesToolStripMenuItem1.DropDownItems.Insert(DonnéesToolStripMenuItem1.DropDownItems.Count - 1, EffacerFichiersRecentsMenuItem)
        End If

    End Sub

    Private Function GetRecentFiles() As List(Of String)

        Dim recentFiles As New List(Of String)

        If My.Settings.RecentFiles IsNot Nothing Then
            recentFiles.AddRange(My.Settings.RecentFiles.Cast(Of String))
        End If

        Return recentFiles

    End Function

    Private Sub OpenFile(selectedFilePath As String)

        'Vérifier si le chemin du fichier est valide.
        If Not String.IsNullOrEmpty(selectedFilePath) Then
            'Calculer le chemin complet.
            Dim fullPath As String = Path.Combine(Environment.CurrentDirectory, "Librairies", selectedFilePath)

            'Vérifier si le fichier existe avant d'essayer de l'ouvrir.
            If File.Exists(fullPath) Then
                'Le fichier existe, vous pouvez appeler OpenFile.
                Dim fileContent As String = File.ReadAllText(fullPath, Encoding.UTF8)
                TextBox35.Text = fileContent

                'Ajouter le fichier à la liste des fichiers récents.
                AddFileToRecentList(fullPath)
            Else
                'Le fichier n'existe pas.
                'MessageBox.Show("Le fichier n'existe pas. Chemin du fichier : " & fullPath)
            End If
        Else
            'Le chemin du fichier n'est pas valide.
            'MessageBox.Show("Le chemin du fichier est invalide.")
        End If

    End Sub

    Private Sub AddFileToRecentList(selectedFilePath As String)

        'Vérifier si la liste des fichiers récents existe.
        If My.Settings.RecentFiles IsNot Nothing Then

            'Vérifier si le fichier est déjà dans la liste.
            If Not My.Settings.RecentFiles.Contains(selectedFilePath) Then

                'Le fichier n'est pas déjà dans la liste des fichiers récents, vous pouvez l'ajouter.
                My.Settings.RecentFiles.Add(selectedFilePath)

                'Si le nombre de fichiers dépasse la limite, enlever le plus ancien.
                If My.Settings.RecentFiles.Count > MAX_RECENT_FILES Then
                    My.Settings.RecentFiles.RemoveAt(0)
                End If

                'Effectuer d'autres opérations associées à l'ajout d'un fichier récent.
                'Par exemple, mettre à jour l'interface utilisateur, enregistrer dans Recent.txt, etc.
                UpdateRecentFilesMenu(My.Settings.RecentFiles)
                SaveRecentFiles(My.Settings.RecentFiles.Cast(Of String)().ToList())
            End If
        Else
            'Initialiser la liste si elle est nulle.
            My.Settings.RecentFiles = New StringCollection From {
                selectedFilePath
            }

            'Effectuer d'autres opérations associées à l'ajout d'un fichier récent.
            'Par exemple, mettre à jour l'interface utilisateur, enregistrer dans Recent.txt, etc..
            UpdateRecentFilesMenu(My.Settings.RecentFiles)
            SaveRecentFiles(My.Settings.RecentFiles.Cast(Of String)().ToList())
        End If

    End Sub

    Private Sub AddRecentFile(filePath As String)

        If My.Settings.RecentFiles Is Nothing Then
            My.Settings.RecentFiles = New StringCollection()
        End If

        'Vérifier si le fichier est déjà dans la liste.
        If My.Settings.RecentFiles.Contains(filePath) Then
            My.Settings.RecentFiles.Remove(filePath)
        End If

        'Vérifier le nombre maximum autorisé.
        If My.Settings.RecentFiles.Count >= MAX_RECENT_FILES Then
            ' Si la limite est atteinte, retirez le fichier le plus ancien.
            My.Settings.RecentFiles.RemoveAt(0)
        End If

        'Ajouter le fichier à la liste des fichiers récents.
        My.Settings.RecentFiles.Add(filePath)

    End Sub

    Private Sub SaveRecentFiles(recentFiles As List(Of String))

        Try

            'Assurez-vous que la liste des fichiers récents n'est pas null.
            If recentFiles IsNot Nothing Then
                'Construire le chemin du fichier "Recent.txt".
                Dim filePath As String = Path.Combine(AppContext.BaseDirectory, "Logs", "Recent.txt")
                'Assurez-vous que le répertoire existe.
                Dim directoryPath As String = Path.Combine(AppContext.BaseDirectory, "Logs")
                If Not Directory.Exists(directoryPath) Then
                    Directory.CreateDirectory(directoryPath)
                End If

                'Écrivez le contenu dans le fichier "Recent.txt" seulement si la liste n'est pas vide.
                If recentFiles.Count > 0 Then
                    Dim fileContent As String = String.Join(Environment.NewLine, recentFiles)
                    File.WriteAllText(filePath, fileContent, Encoding.UTF8)
                End If
            Else
                'Affichez un message si la liste est null.
                MessageBox.Show("La liste des fichiers récents est null.")
            End If
        Catch ex As Exception
            MessageBox.Show($"Erreur lors de l'écriture dans Recent.txt : {ex.Message}")
        End Try

    End Sub

    Private Sub UpdateRecentFilesMenu(recentFiles As StringCollection)

        'Effacer les anciens éléments de menu.
        EffacerFichiersRecentsMenuItem.DropDownItems.Clear()
        'Ajouter les nouveaux éléments de menu pour chaque fichier récent.
        For Each filePath As String In recentFiles
            Dim fileName As String = Path.GetFileName(filePath)
            Dim menuItem As New ToolStripMenuItem(fileName)

            'Ajouter un gestionnaire d'événements pour le clic sur l'élément de menu.
            AddHandler menuItem.Click, AddressOf FichiersRecentsMenuItem_Click

            'Stocker le chemin du fichier dans la propriété Tag de l'élément de menu.
            menuItem.Tag = filePath
            EffacerFichiersRecentsMenuItem.DropDownItems.Add(menuItem)
        Next

    End Sub

    ' Cet événement est déclenché lorsqu'un élément du menu "Fichiers Récents" est cliqué
    Public Sub FichiersRecentsMenuItem_Click(sender As Object, e As EventArgs) Handles FichiersRecentsMenuItem.Click

        Try
            '... (autre code si vous en aviez laissé)

            ' 1. Sécurisation de l'expéditeur avec TryCast (au lieu de TypeOf + DirectCast)
            Dim clickedMenuItem As ToolStripMenuItem = TryCast(sender, ToolStripMenuItem)

            If clickedMenuItem IsNot Nothing Then

                ' Si l'utilisateur a cliqué sur le bouton pour effacer l'historique
                If clickedMenuItem.Text = "Effacer fichiers récents" Then
                    My.Settings.RecentFiles.Clear()
                    My.Settings.Save()
                    ' Mettez à jour l'interface utilisateur si nécessaire...
                    Exit Sub
                End If

                ' Assurez-vous que la propriété Tag contient bien le chemin du fichier
                If clickedMenuItem.Tag IsNot Nothing Then
                    filePath = clickedMenuItem.Tag.ToString()

                    If Not String.IsNullOrEmpty(filePath) Then
                        ' =================================================================
                        ' DEBUT DE LA CORRECTION : ON REMPLACE LA RECHERCHE PAR PREMIERE LETTRE
                        ' =================================================================

                        ' On extrait le NOM COMPLET de la librairie (ex: "A" ou "AAA")
                        Dim nomCompletRecherche As String = Path.GetFileNameWithoutExtension(filePath)

                        ' On cherche l'élément EXACT dans la ListView1
                        Dim itemExact As ListViewItem = Nothing
                        For Each item As ListViewItem In ListView1.Items
                            Dim nomItem As String = Path.GetFileNameWithoutExtension(item.Text)

                            ' Comparaison stricte (A n'est pas égal à AAA)
                            If nomItem.Equals(nomCompletRecherche, StringComparison.OrdinalIgnoreCase) Then
                                itemExact = item
                                Exit For ' Trouvé ! On arrête la boucle.
                            End If
                        Next

                        ' Si on a trouvé le bon fichier dans la liste, on le sélectionne
                        If itemExact IsNot Nothing Then
                            ListView1.SelectedItems.Clear()
                            itemExact.Selected = True
                            itemExact.EnsureVisible() ' Fait défiler la liste si besoin

                            ' Déclenche le processus de chargement que nous avons nettoyé ensemble
                            ListeToolStripMenuItem.PerformClick()
                        Else
                            ' Si la librairie récente n'existe plus physiquement dans la liste
                            MessageBox.Show($"La librairie '{nomCompletRecherche}' n'est plus disponible dans la liste.", "Prenommer")
                        End If

                        ' NOTE : Les lignes "HighlightItemByFirstLetter" et la recherche 
                        ' dans "TreeView1.Nodes" par première lettre ont été supprimées 
                        ' car elles provoquaient la bascule vers AAA.

                        ' =================================================================
                        ' FIN DE LA CORRECTION
                        ' =================================================================
                    Else
                        ' Afficher un message d'erreur si le chemin est vide
                        MessageBox.Show($"Le fichier récent n'existe pas : {filePath}")
                    End If
                End If
            End If

        Catch ex As Exception
            ' Changé NullReferenceException en Exception générale pour tout attraper proprement
            MessageBox.Show($"Une erreur s'est produite : {ex.Message}")
        End Try

    End Sub

    Private Sub RecentFileMenuItem_Click(sender As Object, e As EventArgs)

        Try

            ' 1. On convertit le sender de manière sécurisée
            Dim item = TryCast(sender, ToolStripMenuItem)

            ' 2. On extrait le nom du fichier si l'item existe et que son Tag est bien du texte
            Dim fileName As String = TryCast(item?.Tag, String)

            ' 3. On vérifie qu'on a bien récupéré un chemin valide avant de continuer
            If Not String.IsNullOrEmpty(fileName) Then

                'Construire le chemin complet du fichier.
                Dim filePath As String = Path.Combine(Environment.CurrentDirectory, "Librairies", fileName)

                'Vérifier si le fichier existe avant de l'ouvrir.
                If File.Exists(filePath) Then
                    'Ouvrir le fichier sélectionné dans le TextBox35.
                    OpenFile(filePath)

                    'Ajouter le fichier à la liste des fichiers récents.
                    AddRecentFile(filePath:=Path.GetFileName(filePath))

                    'Mettre à jour le menu "Fichiers récents".
                    SetupRecentFilesMenu()
                Else
                    'Afficher un message d'erreur si le fichier n'existe pas.
                    MessageBox.Show($"Le fichier récent n'existe pas : {filePath}")
                End If
            End If

        Catch ex As Exception
            'Gérer l'exception ici, vous pouvez afficher un message d'erreur ou effectuer d'autres actions.
            MessageBox.Show($"Une erreur s'est produite : {ex.Message}")
        End Try

    End Sub

    Private Sub RechercheAvancéeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RechercheAvancéeToolStripMenuItem.Click

        Dim oForm As Find
        oForm = New Find()
        oForm.Show()

    End Sub

    Public Function ConvertMarkdownToHtml(markdownText As String, Optional useExtensions As Boolean = True) As String

        Try

            MsgBox("Menu Convert Markdown détecté !")

            'Construire le pipeline avec ou sans extensions avancées
            Dim pipeline As MarkdownPipeline = If(useExtensions,
New MarkdownPipelineBuilder().UseAdvancedExtensions().Build(),
New MarkdownPipelineBuilder().Build())

            'Convertir Markdown en HTML
            Return Markdown.ToHtml(markdownText, pipeline)

        Catch ex As Exception
            'Gérer les erreurs et enregistrer dans un journal
            File.AppendAllText("error_log.txt", $"{Date.Now}: {ex.Message}{Environment.NewLine}")
            Return "<p>Une erreur s'est produite lors de la conversion Markdown vers HTML.</p>"
        End Try

    End Function

    'Gestionnaire d'événements pour le clic sur "Voir sur GitHub"
    Private Sub VoirSurGithubToolStripMenuItem_Click(sender As Object, e As EventArgs)

        Try
            Process.Start("https://github.com/prenommer/urban-succotash/blob/main/README.md")

        Catch ex As Exception
            MessageBox.Show("Impossible de charger la page Web." & vbCrLf & ex.Message)
        End Try

    End Sub

    Private Sub LinkLabel1_Click(sender As Object, e As EventArgs) Handles LinkLabel1.Click

        'Créez un LinkLabel avec le texte du lien.
        Dim linkLabel1 As New LinkLabel With {
.Text = "CC BY-SA 4.0"
}
        linkLabel1.LinkArea = New LinkArea(0, linkLabel1.Text.Length) ' Rend tout le texte du LinkLabel cliquable.

        'Gérez l'événement LinkClicked.
        AddHandler linkLabel1.LinkClicked, AddressOf LinkLabel1_Click

    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked

        Try
            'Précisez que le lien a été visité.
            LinkLabel1.LinkVisited = True

            'Accédez à une URL.
            Process.Start("https://creativecommons.org/licenses/by-sa/4.0/deed.fr")

        Catch ex As Exception
            MessageBox.Show("Impossible de charger la page Web." & vbCrLf & ex.Message)
        End Try

    End Sub

    Private Sub ClearRecentFilesButton_Click(sender As Object, e As EventArgs) Handles ClearRecentFilesButton.Click

        'Vérifiez si la collection des fichiers récents existe.
        If My.Settings.RecentFiles IsNot Nothing Then
            'Effacez tous les éléments de la collection.
            My.Settings.RecentFiles?.Clear()

            'Sauvegardez les changements.
            My.Settings.Save()
        End If

    End Sub

    'Fonction pour rechercher le nœud du TreeView1 en fonction de la première lettre.
    Public Function FindNodeByFirstLetter(nodes As TreeNodeCollection, firstLetter As Char) As TreeNode

        For Each node As TreeNode In nodes
            If node.Text.Length > 0 AndAlso Char.ToUpper(node.Text(0)) = Char.ToUpper(firstLetter) Then
                Return node
            End If

            'Rechercher récursivement dans les nœuds enfants.
            Dim foundNode As TreeNode = FindNodeByFirstLetter(node.Nodes, firstLetter)
            If foundNode IsNot Nothing Then
                Return foundNode
            End If
        Next

        'Aucun nœud correspondant trouvé.
        Return Nothing

    End Function

    Private Sub HighlightItemByFirstLetter(firstLetter As String)

        'Parcourir tous les éléments dans le ListView.
        For Each item As ListViewItem In ListView1.Items
            'Récupérer le texte de l'élément.
            Dim itemText As String = item.Text

            'Vérifier si le texte commence par la première lettre spécifiée.
            If itemText.StartsWith(firstLetter, StringComparison.OrdinalIgnoreCase) Then
                'Appliquer une mise en forme à l'élément (par exemple, changer la couleur de fond).

                item.Selected = True
                item.EnsureVisible()

                ListeToolStripBouton.PerformClick()

            Else
                'Remettre la mise en forme à la normale pour les autres éléments.
                item.BackColor = SystemColors.Control    'Window
            End If

        Next

    End Sub

    Public Sub UpdateFileList()

        For Each filePath As String In CreatedFiles
            Dim fileName As String = Path.GetFileName(filePath)
            Dim icon As Icon = ExtractIconFromFile(filePath)

            If icon IsNot Nothing Then
                ImageList1.Images.Add(icon.ToBitmap())
                Dim item As New ListViewItem(fileName) With {
        .ImageIndex = ImageList1.Images.Count - 1
    }
                ListView1.Items.Add(item)

                'Après avoir créé un nouveau fichier.
                SetFileIconAssociation(".librairie", Path.Combine(AppContext.BaseDirectory, "Registre", "librairie.ico"), 0)

                icon.Dispose()

            Else
                'Si vous ne pouvez pas obtenir l'icône, ajoutez simplement l'élément sans image.
                ListView1.Items.Add(fileName)

            End If

        Next

        'Forcer le rafraîchissement du ListView.
        ListView1.Refresh()

        Create.CreateLibrairieFileList()

    End Sub

    'Fonction pour obtenir l'icône associée à un fichier.
    Private Function GetFileIcon(filePath As String) As Icon

        Try
            'SHGetFileInfo nécessite une structure SHFILEINFO pour stocker les informations.
            Dim shinfo As New SHFILEINFO()

            'Obtenir l'icône associée au fichier.
            Dim flags As UInteger = SHGFI_ICON Or SHGFI_SMALLICON Or SHGFI_USEFILEATTRIBUTES
            SHGetFileInfo(filePath, 0, shinfo, CUInt(Marshal.SizeOf(shinfo)), flags)

            'Convertir le handle d'icône en objet Icon.
            Dim icon As Icon = Icon.FromHandle(shinfo.hIcon)

            Return icon

        Catch ex As Exception
            'Gérer l'exception ici (par exemple, l'icône n'a pas pu être obtenue).
            Return Nothing
        End Try

    End Function

    'Fonction pour extraire l'icône associée à un fichier en utilisant l'association par extension.
    Public Function ExtractIconFromFile(filePath As String) As Icon

        Dim extension As String = Path.GetExtension(filePath)
        Dim keyName As String = $"Software\Classes\.librairie\DefaultIcon"
        Dim defaultValue As String = ""

        'Ouvrir la clé du Registre.
        Using key As RegistryKey = Registry.CurrentUser.OpenSubKey(keyName)
            If key IsNot Nothing Then
                'Lire la valeur de l'icône par défaut.
                Dim iconPath As String = DirectCast(key.GetValue(Nothing, defaultValue), String)

                If Not String.IsNullOrEmpty(iconPath) Then
                    'Créer une icône à partir du chemin spécifié.
                    Return New Icon(iconPath)
                End If
            End If
        End Using

        'Si l'extraction échoue, retourner Nothing.
        Return Nothing

    End Function

    Public Sub SetFileIconAssociation(extension As String, iconPath As String, iconIndex As Integer)

        Dim keyName As String = $"Software\Classes\.librairie\DefaultIcon"

        Using key As RegistryKey = Registry.CurrentUser.CreateSubKey(keyName)
            key.SetValue("", $"{iconPath},{iconIndex}")
        End Using

    End Sub

    Public Sub UpdateForm()

        'Réinitialisez ou mettez à jour tous les éléments nécessaires.
        'Par exemple, vous pouvez appeler des fonctions de mise à jour pour différents composants, ListView, etc.
        UpdateFileList() ' Une fonction que vous auriez pour mettre à jour la liste des fichiers.
        '... Ajoutez d'autres mises à jour si nécessaire.

    End Sub

    Private Sub RegistryFunction()

        Dim regKey As RegistryKey = Nothing

        Try

            'Ouverture de la clé du registre.
            regKey = Registry.CurrentUser.OpenSubKey("Prenommer.librairie", True)

            'Opérations sur le registre.
            Dim extensionKey As String = ".librairie"
            Dim keyPath As String = extensionKey & "\shell\open\command"
            Dim icotouse As String = Path.Combine(AppContext.BaseDirectory, "Registre", "librairie.ico")

            'Vérifiez si l'extension est déjà associée à votre application.
            If Registry.ClassesRoot.OpenSubKey(extensionKey) Is Nothing Then
                'Si ce n'est pas le cas, associez l'extension .librairie à votre application.
                Registry.ClassesRoot.CreateSubKey(extensionKey).SetValue("", "Prenommer", RegistryValueKind.String)
            End If

            'Associez le chemin d'exécution de votre application aux fichiers .librairie.
            Dim executablePath As String = AppContext.BaseDirectory ' Remplacez par le chemin complet de votre exécutable.
            Registry.ClassesRoot.CreateSubKey(keyPath).SetValue("", $" ""{executablePath}"" ""%1"" ", RegistryValueKind.String)

            'Associez le chemin de l'icône par défaut à votre extension .librairie.
            Registry.ClassesRoot.CreateSubKey(extensionKey & "\DefaultIcon").SetValue("", icotouse, RegistryValueKind.String)

            'Sauvegarde du registre (exemple).
            BackupRegistry()

            'Si une exception spécifique au registre peut se produire, ajoutez un bloc Catch pour cette exception.

        Catch secEx As System.Security.SecurityException
            'Gérer l'exception de sécurité ici.
            MessageBox.Show(secEx.ToString())
        Catch uaEx As UnauthorizedAccessException
            'Gérer l'exception d'accès non autorisé ici.
            MessageBox.Show(uaEx.ToString())
        Catch ex As Exception
            'Gérer les autres exceptions ici.
            MessageBox.Show(ex.ToString())
        Finally
            'Fermer la clé du registre dans tous les cas.
            regKey?.Close()
        End Try

    End Sub

    Private Sub BackupRegistry()

        'Créer la clé OpenWithProgids sous la clé .librairie
        Dim librairieKey As RegistryKey = Registry.ClassesRoot.OpenSubKey(".librairie", True)
        If librairieKey IsNot Nothing Then
            Dim openWithProgidsKey As RegistryKey = librairieKey.CreateSubKey("OpenWithProgids")
            openWithProgidsKey.SetValue("Prenommer.librairie", "")
            openWithProgidsKey.Close()
            librairieKey.Close()
        End If

        Dim regFilePath As String = Path.Combine(AppContext.BaseDirectory, "Registre", "Prenommer.reg")
        Dim regKeyPath As String = "HKEY_CLASSES_ROOT\.librairie"

        ' 1. VÉRIFICATION ET CRÉATION DU DOSSIER CIBLE
        Dim regFolderPath As String = Path.Combine(AppContext.BaseDirectory, "Registre")
        If Not Directory.Exists(regFolderPath) Then
            Directory.CreateDirectory(regFolderPath)
        End If

        ' 2. Supprimer le fichier existant s'il existe déjà
        If Computer.FileSystem.FileExists(regFilePath) Then
            Try
                Computer.FileSystem.DeleteFile(regFilePath)
            Catch ex As Exception
                MessageBox.Show("Erreur lors de la suppression du fichier existant : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End Try
        End If

        Try
            'Créer un nouveau processus pour exécuter la commande regedit
            Using proc As New Process()
                proc.StartInfo.FileName = "regedit.exe"
                proc.StartInfo.Arguments = $"/e ""{regFilePath}"" ""{regKeyPath}"""
                proc.StartInfo.UseShellExecute = True ' Changer cette ligne
                proc.Start()

                'Attendre que le processus se termine
                proc.WaitForExit()
            End Using
        Catch ex As FileNotFoundException
            'Gérer l'exception FileNotFoundException spécifiquement
            MessageBox.Show("Fichier ou assembly introuvable : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            'Gérer toute autre exception ici
            MessageBox.Show("Erreur lors de la sauvegarde du registre : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub EffacerFichiersRecents_Click(sender As Object, e As EventArgs)

        'Vérifier si le menu Effacer fichiers récents n'a pas déjà été ajouté
        If EffacerFichiersRecentsMenuItem.DropDownItems.ContainsKey("EffacerFichiersRecentsMenuItem") Then
            'Le menu Effacer fichiers récents a déjà été ajouté, sortir de la méthode
            Return
        End If

        'Ajouter un séparateur sous le menu Fichiers récents
        EffacerFichiersRecentsMenuItem.DropDownItems.Add(New ToolStripSeparator())

        'Ajouter le menu Effacer fichiers récents
        Using EffacerFichiersRecentsMenuItem As New ToolStripMenuItem("Effacer fichiers récents") With {
.Name = "EffacerFichiersRecentsMenuItem"
}
            AddHandler EffacerFichiersRecentsMenuItem.Click, AddressOf EffacerFichiersRecentsMenuItem_Click
            EffacerFichiersRecentsMenuItem.DropDownItems.Add(EffacerFichiersRecentsMenuItem)

        End Using

    End Sub

    'Gestionnaire d'événements pour le clic sur EffacerFichiersRecentsMenuItem.
    Private Sub EffacerFichiersRecentsMenuItem_Click(sender As Object, e As EventArgs)
        'Appeler la méthode pour effacer les fichiers récents.
        EffacerFichiersRecents()
        'Mettre à jour l'interface utilisateur pour refléter les changements, si nécessaire.
    End Sub

    'Gestionnaire d'événements pour le clic sur EffacerFichiersRecentsMenuItem.
    Private Sub EffacerFichiersRecents()

        'Code pour effacer les fichiers récents.
        Using writer As New StreamWriter(Path.Combine(AppContext.BaseDirectory, "Logs", "Recent.txt"), False)
            'Le fichier est ouvert avec un StreamWriter qui va écrire dans le fichier.
            'La deuxième valeur False spécifie que le contenu actuel du fichier doit être effacé.
        End Using

        'Vous pouvez utiliser My.Settings.RecentFiles.Clear() pour effacer la collection des fichiers récents.
        My.Settings.RecentFiles.Clear()

        'Sauvegardez les changements.
        My.Settings.Save()

        'Mettez à jour l'interface utilisateur pour refléter les changements, si nécessaire.
        SetupRecentFilesMenu()

    End Sub

    Private AcroPath As String = Path.Combine(AppContext.BaseDirectory, "Aide", "CC BY-SA 4.0 DEED.pdf")
    Private directoryPath As String
    Private arguments As String

    Private Sub CreativeCommonsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CreativeCommonsToolStripMenuItem.Click

        Try
            ' Chemin vers le fichier PDF de la licence
            Dim licencePath As String = Path.Combine(AppContext.BaseDirectory, "Aide", "CC BY-SA 4.0 DEED.pdf")

            If File.Exists(licencePath) Then
                ' La propriété UseShellExecute = True délègue l'ouverture au lecteur par défaut du système
                Dim psi As New ProcessStartInfo() With {
                .FileName = licencePath,
                .UseShellExecute = True
            }
                Process.Start(psi)
            Else
                MessageBox.Show("Le fichier de licence est introuvable à l'adresse suivante :" & vbCrLf & licencePath,
                            "Fichier manquant",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MessageBox.Show($"Erreur lors de l'ouverture du fichier de licence : {ex.Message}")
        End Try

    End Sub

    Public Sub ToutVider(conteneur As System.Windows.Forms.Control)
        ' On parcourt chaque contrôle présent sur le formulaire
        For Each c As System.Windows.Forms.Control In conteneur.Controls

            ' Si c'est une TextBox ou une RichTextBox
            If TypeOf c Is TextBox Or TypeOf c Is RichTextBox Then
                c.Text = "" ' On vide le texte
                c.BackColor = SystemColors.Window ' On remet le fond blanc
            End If

            ' Si le contrôle contient lui-même d'autres contrôles (ex: un Panel)
            ' On appelle la fonction à nouveau (récursion)
            If c.HasChildren Then
                ToutVider(c)
            End If
        Next
    End Sub

    'Fonction pour obtenir l'index d'un nœud
    Private Function GetNodeIndex(treeNode As TreeNode) As Integer

        Return treeNode.Index

    End Function

    Public Function FindNodeByText(nodes As TreeNodeCollection, text As String) As TreeNode

        ' --- NOTRE DETECTEUR DE BUG ---
        If text = "AAA" Then
            Dim pileAppels As New StackTrace()
            Debug.Print("--- ATTENTION : Recherche de AAA déclenchée par : ---")
            Debug.Print(pileAppels.ToString())
            ' Stop ' <-- Enlevez la apostrophe au début de cette ligne pour mettre le code en pause ici
        End If
        ' ------------------------------

        If String.IsNullOrEmpty(text) Then Return Nothing

        Dim cleanText As String = text.Trim()

        For Each node As TreeNode In nodes
            Dim nodeText As String = node.Text.Trim()

            ' --- SÉCURITÉ ABSOLUE ---
            ' 1. On vérifie que les deux textes ont EXACTEMENT la même longueur (A = 1, AAA = 3)
            ' 2. On fait la comparaison exacte
            If nodeText.Length = cleanText.Length Then
                If nodeText.Equals(cleanText, StringComparison.OrdinalIgnoreCase) Then
                    Return node
                End If
            End If

            ' Recherche récursive
            Dim found = FindNodeByText(node.Nodes, cleanText)
            If found IsNot Nothing Then
                Return found
            End If
        Next
        Return Nothing
    End Function

    Private Function FindNodeRecursive(node As TreeNode, text As String) As TreeNode

        If node.Text = text Then
            Return node
        End If
        For Each childNode As TreeNode In node.Nodes
            Dim foundNode As TreeNode = FindNodeRecursive(childNode, text)
            If foundNode IsNot Nothing Then
                Return foundNode
            End If
        Next
        Return Nothing

    End Function

    Public Shared Function SearchAllTreeNodes(parentNode As TreeNode, match As Func(Of TreeNode, Boolean)) As TreeNode

        If match(parentNode) Then
            Return parentNode
        End If

        For Each childNode As TreeNode In parentNode.Nodes
            Dim foundNode As TreeNode = SearchAllTreeNodes(childNode, match)
            If foundNode IsNot Nothing Then
                Return foundNode
            End If
        Next

        Return Nothing

    End Function

    Private Sub AfficherBiographie(selectedNode As TreeNode)

        If selectedNode IsNot Nothing Then
            'Mise à jour du texte de TextBox31 avec la biographie liée au nœud sélectionné
            TextBox31.Text = selectedNode.Text
        Else
            TextBox31.Text = "Aucun nœud sélectionné."
        End If

    End Sub

    'Méthode pour sélectionner un nœud spécifique (par exemple, lors de la création ou de la modification)
    Public Sub SelectionnerNoeudParTexte(texteRecherche As String)

        'Fonction récursive pour rechercher un nœud par texte
        RechercherEtSelectionnerNoeud(TreeView1.Nodes, texteRecherche)

    End Sub

    Private Sub RechercherEtSelectionnerNoeud(parentNodes As TreeNodeCollection, texteRecherche As String)

        For Each NodX As TreeNode In parentNodes
            If NodX.Text = texteRecherche Then
                TreeView1.SelectedNode = NodX  'Sélection du nœud correspondant
                TreeView1.Focus() 'Mise au focus
                Exit Sub                       'Arrête la recherche dès qu'on trouve
            End If

            'Recherche dans les enfants du nœud actuel
            If NodX.Nodes.Count > 0 Then
                RechercherEtSelectionnerNoeud(NodX.Nodes, texteRecherche)
            End If
        Next

    End Sub

    Public Shared Function GetAppVersion() As String

        Dim versionInfo As System.Version = Reflection.Assembly.GetExecutingAssembly().GetName().Version
        Dim version As String = $"{versionInfo.Major}.{versionInfo.Minor}.{versionInfo.Build}.{versionInfo.Revision}"

        'Si une version RC est utilisée, l'ajouter au numéro de version
        If Not String.IsNullOrEmpty(VERSION_RC) Then
            version &= $"-{VERSION_RC}"
        End If

        Return version

    End Function

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        'On transforme keyData en KeyEventArgs pour lire KeyCode + modificateurs
        Dim e As New KeyEventArgs(keyData)

        'Si un raccourci correspond → on exécute et on bloque la touche
        If ExecuteKeyAction(e) Then
            Return True
        End If
        'Sinon, comportement normal
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    'Exemple de méthode
    Private Sub RafraichirAffichage()
        MessageBox.Show("Affichage rafraîchi !")
    End Sub

    'Gestionnaire d'événements pour le clic sur le bouton d'ouverture de fichier
    Private WithEvents OpenFileButton As ToolStripMenuItem
    Private imagePath As String
    Private nomImage As String

    Private Sub OpenFileButton_Click(sender As Object, e As EventArgs) Handles OpenFileButton.Click

        If OpenFileDialog.ShowDialog() = DialogResult.OK Then
            Dim chemin As String = OpenFileDialog.FileName

            ' Vérification avant l'analyse
            If IsFileLocked(chemin) Then
                MessageBox.Show("Le fichier est actuellement utilisé par un autre programme. " &
                                "Veuillez le fermer avant de continuer.",
                                "Fichier Verrouillé", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else
                ' Si tout est OK, on lance l'analyse
                AnalyserFichierLibrairie(chemin)
            End If
        End If
    End Sub

    ' Fonction utilitaire pour tester le verrouillage
    Private Function IsFileLocked(filePath As String) As Boolean
        Try
            ' On tente d'ouvrir le fichier avec un accès exclusif
            Using stream As FileStream = File.Open(filePath,
                FileMode.Open, FileAccess.ReadWrite, FileShare.None)
                Return False ' Pas de verrou
            End Using
        Catch ex As IOException
            ' Si une IOException est levée, le fichier est probablement utilisé
            Return True
        End Try
    End Function

    Private Sub ChargerBouton_Click(sender As Object, e As EventArgs)
        Try
            ' 1. Déclaration et ouverture de la boîte de dialogue
            Using ofd As New System.Windows.Forms.OpenFileDialog()
                ofd.Filter = "Fichiers XML (*.xml)|*.xml"
                ofd.Title = "Sélectionner votre fichier Prénommer"

                If ofd.ShowDialog() = DialogResult.OK Then
                    ' 2. L'appel se fait ICI, quand on est SÛR que l'utilisateur a choisi un fichier
                    ChargerChampsDepuisXML(ofd.FileName)

                    MessageBox.Show("Chargement réussi !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End Using

        Catch ex As Exception
            ' En cas d'erreur de lecture du fichier
            MessageBox.Show("Erreur lors de l'ouverture : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)

            ' Pas besoin de "Finally" ici pour charger les champs !
        End Try
    End Sub

    Public Sub ChargerChampsDepuisXML(cheminFichier As String)
        Try
            Dim xmlDoc As New XmlDocument()
            xmlDoc.Load(cheminFichier)

            ' On cible le noeud parent <Fiche>
            Dim noeudFiche As XmlNode = xmlDoc.SelectSingleNode("//Fiche")

            If noeudFiche IsNot Nothing Then
                ' On boucle sur chaque enfant (Title, Name, Charge, Origin...)
                For Each champ As XmlNode In noeudFiche.ChildNodes

                    Dim nomBase As String = champ.Name ' Récupère "Name", "Title", etc.
                    Dim valeur As String = champ.InnerText

                    ' 1. On tente avec le préfixe "txt"
                    Dim ctrl As System.Windows.Forms.Control() = Controls.Find("txt" & nomBase, True)

                    ' 2. Si on ne trouve rien, on tente avec "rtb"
                    If ctrl.Length = 0 Then
                        ctrl = Controls.Find("rtb" & nomBase, True)
                    End If

                    ' 3. Si un contrôle est trouvé, on le remplit
                    If ctrl.Length > 0 Then
                        ctrl(0).Text = valeur
                    End If
                Next
            End If
        Catch ex As Exception
            MessageBox.Show("Erreur lors du chargement : " & ex.Message)
        End Try
    End Sub

    Private Sub OuvrirXMLToolStripMenuItem_Click(sender As Object, e As EventArgs)
        Try
            ' On utilise "ofd" pour éviter le conflit de nom
            Using ofd As New System.Windows.Forms.OpenFileDialog()
                ofd.Filter = "Fichiers XML (*.xml)|*.xml"
                ofd.Title = "Ouvrir un dossier Prénommer"
                ofd.InitialDirectory = AppContext.BaseDirectory ' Ouvre là où se trouve le logiciel

                If ofd.ShowDialog() = DialogResult.OK Then
                    ' On appelle la fameuse procédure
                    ChargerChampsDepuisXML(ofd.FileName)

                    ' Optionnel : On affiche un petit message de confirmation
                    MessageBox.Show("Les 17 champs ont été chargés avec succès.", "Importation", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur lors du chargement : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SauvegarderChampsEnXML(chemin As String)
        Dim settings As New XmlWriterSettings() With {.Indent = True}

        Using writer As XmlWriter = XmlWriter.Create(chemin, settings)
            writer.WriteStartDocument()
            writer.WriteStartElement("DonneesFormulaire")

            ' On boucle sur les 17 TextBox (ou tous les contrôles de type TextBox)
            For Each ctrl As System.Windows.Forms.Control In Controls
                If TypeOf ctrl Is TextBox Or TypeOf ctrl Is RichTextBox Then
                    writer.WriteStartElement("Champ")
                    writer.WriteAttributeString("ID", ctrl.Name)
                    writer.WriteString(ctrl.Text)
                    writer.WriteEndElement()
                End If
            Next

            writer.WriteEndElement()
            writer.WriteEndDocument()
        End Using
    End Sub

    Private Sub btnOuverture_Click(sender As Object, e As EventArgs)
        ' 1. On prépare la fenêtre de sélection
        Using ofd As New System.Windows.Forms.OpenFileDialog()
            ofd.Title = "Choisir une fiche de Saint"
            ofd.Filter = "Fichiers XML (*.xml)|*.xml"

            ' 2. Si l'utilisateur clique sur "Ouvrir"
            If ofd.ShowDialog() = DialogResult.OK Then
                ' 3. On appelle la procédure avec le chemin du fichier choisi
                ChargerChampsDepuisXML(ofd.FileName)
            End If
        End Using
    End Sub



    '' Private _chargementEnCours As Boolean = False

    Private Sub TreeView1_AfterSelect(sender As Object, e As TreeViewEventArgs) Handles TreeView1.AfterSelect
        If _chargementEnCours Then Exit Sub
        If e Is Nothing OrElse e.Node Is Nothing Then Exit Sub
        If TreeView1.SelectedNode Is Nothing Then Exit Sub
        If e.Node.Level = 0 Then Exit Sub

        Dim ligne As String = TryCast(e.Node.Tag, String)
        If Not String.IsNullOrEmpty(ligne) Then
            AfficherLigneDansChamps(ligne)
        End If
    End Sub

    Private Sub TreeView1_NodeMouseClick(sender As Object, e As TreeNodeMouseClickEventArgs) Handles TreeView1.NodeMouseClick
        If _chargementEnCours OrElse e.Node Is Nothing Then Exit Sub
        If e.Node.Level = 0 Then Exit Sub

        If TreeView1.SelectedNode Is e.Node Then
            Dim ligne As String = TryCast(e.Node.Tag, String)
            If Not String.IsNullOrEmpty(ligne) Then
                AfficherLigneDansChamps(ligne)
            End If
        End If
    End Sub

    Private Function ObtenirPremierNoeudEnfant(arbre As TreeView) As TreeNode
        If arbre Is Nothing OrElse arbre.Nodes.Count = 0 Then
            Return Nothing
        End If

        Dim premierParent As TreeNode = arbre.Nodes(0)
        Return If(premierParent Is Nothing OrElse premierParent.Nodes.Count = 0, Nothing, premierParent.Nodes(0))
    End Function

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles ToolStripButton1.Click
        If ListView1.SelectedItems.Count = 0 Then Return

        ActualiserBoutonsDepuisFichier(ListView1.SelectedItems(0).Text)

        Dim firstNode As TreeNode = ObtenirPremierNoeudEnfant(TreeView1)
        If firstNode Is Nothing Then
            ' Aucun nœud enfant disponible (ex. après réduction ou liste vide)
            TreeView1.SelectedNode = If(TreeView1.Nodes.Count > 0, TreeView1.Nodes(0), Nothing)
            Return
        End If

        If Not firstNode.IsVisible Then
            firstNode.EnsureVisible()
        End If

        TreeView1.SelectedNode = firstNode
        firstNode.BackColor = System.Drawing.Color.Yellow
        firstNode.ForeColor = System.Drawing.Color.Black

        If firstNode.Level = 0 OrElse firstNode.Text = "Librairie" Then Return

        Dim ligne As String = TryCast(firstNode.Tag, String)
        If Not String.IsNullOrEmpty(ligne) Then
            AfficherLigneDansChamps(ligne)
        End If
    End Sub

    Private Sub ActualiserBoutonsDepuisFichier(nomFichier As String)

        If String.IsNullOrWhiteSpace(nomFichier) Then
            ToolStripButton1.Enabled = False
            ToolStripButton4.Enabled = False
            Return
        End If

        Dim cheminComplet As String = Path.Combine(AppContext.BaseDirectory, "Librairies", nomFichier)
        If Not File.Exists(cheminComplet) Then
            ToolStripButton1.Enabled = False
            ToolStripButton4.Enabled = False
            Return
        End If

        Dim aDesLignes As Boolean = False
        For Each ligne As String In File.ReadLines(cheminComplet, Encoding.UTF8)
            If Not String.IsNullOrWhiteSpace(ligne) Then
                aDesLignes = True
                Exit For
            End If
        Next

        If Not aDesLignes Then
            ToolStripButton1.Enabled = False
            ToolStripButton4.Enabled = False
            Return
        End If

        ActualiserEtatBoutonsNavigation()

    End Sub

    Private Sub ActualiserEtatBoutonsNavigation()
        If TreeView1.InvokeRequired Then
            TreeView1.Invoke(New MethodInvoker(AddressOf ActualiserEtatBoutonsNavigation))
            Return
        End If

        'If isChargementTreeView Then Return

        Dim aFichierValide As Boolean = False
        If ListView1.SelectedItems.Count > 0 Then
            Dim cheminLibrairie As String = Path.Combine(
            AppContext.BaseDirectory,
            "Librairies",
            ListView1.SelectedItems(0).Text
        )
            aFichierValide = File.Exists(cheminLibrairie) AndAlso New FileInfo(cheminLibrairie).Length > 0
        End If

        Dim aPremierEnfant As Boolean = ObtenirPremierNoeudEnfant(TreeView1) IsNot Nothing
        Dim aDernierEnfant As Boolean = ObtenirDernierNoeudEnfant(TreeView1) IsNot Nothing

        ToolStripButton1.Enabled = aFichierValide AndAlso aPremierEnfant
        ToolStripButton4.Enabled = aFichierValide AndAlso aDernierEnfant
    End Sub

    Private Function ObtenirDernierNoeudEnfant(arbre As TreeView) As TreeNode
        If arbre Is Nothing OrElse arbre.Nodes.Count = 0 Then
            Return Nothing
        End If

        Dim dernierParent As TreeNode = arbre.Nodes(arbre.Nodes.Count - 1)
        Return If(dernierParent Is Nothing OrElse dernierParent.Nodes.Count = 0, Nothing, dernierParent.Nodes(dernierParent.Nodes.Count - 1))
    End Function

    Private Sub ToolStripButton4_Click(sender As Object, e As EventArgs) Handles ToolStripButton4.Click
        If ListView1.SelectedItems.Count = 0 Then Return

        If TreeView1.Nodes.Count = 0 OrElse TreeView1.Nodes(0).Nodes.Count = 0 Then
            TreeView1.SelectedNode = If(TreeView1.Nodes.Count > 0, TreeView1.Nodes(0), Nothing)
            Return
        End If

        Dim rootNode As TreeNode = TreeView1.Nodes(0)
        Dim lastNode As TreeNode = rootNode.Nodes(rootNode.Nodes.Count - 1)

        If Not lastNode.IsVisible Then
            lastNode.EnsureVisible()
        End If

        TreeView1.SelectedNode = lastNode

        Dim ligne As String = TryCast(lastNode.Tag, String)
        If Not String.IsNullOrEmpty(ligne) Then
            AfficherLigneDansChamps(ligne)
        End If
    End Sub

    'Gestionnaire d'événements pour la perte de focus de TextBox1
    Private Sub TextBox1_Leave(sender As Object, e As EventArgs) Handles TextBox1.Leave

        userInput = TextBox1.Text.Trim()
        TextBox1.Text = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(userInput.ToLower())

        TextBox1.BackColor = System.Drawing.Color.White  ' Retour au blanc

    End Sub

    Public Sub ShowUpdateNotification(nouvelleVersion As String)
        Dim message As String = String.Format("La version {0} est disponible. Souhaitez-vous vous rendre sur la page de téléchargement ?", nouvelleVersion)

        Dim reponse As DialogResult = MessageBox.Show(message, "Mise à jour disponible", MessageBoxButtons.YesNo, MessageBoxIcon.Information)

        If reponse = DialogResult.Yes Then
            ' 🚀 On ouvre le site
            OuvrirPageTelechargement(URL_PAGE_TELECHARGEMENT)
            ' On ferme l'application car elle doit être mise à jour pour continuer
            Application.Exit()
        Else
            ' 🚪 Si l'utilisateur dit "Non", on ferme aussi car la version est trop ancienne
            MessageBox.Show("L'application va se fermer. Veuillez installer la mise à jour pour continuer.")
            Application.Exit()
        End If
    End Sub

    ''' <summary>
    ''' Ouvre l'URL spécifiée dans le navigateur par défaut de l'utilisateur.
    ''' </summary>
    Private Sub OuvrirPageTelechargement(url As String)
        Try
            ' On utilise ProcessStartInfo pour garantir la compatibilité avec Windows 10/11
            Dim psi As New ProcessStartInfo(url) With {
            .UseShellExecute = True
        }
            Process.Start(psi)
        Catch ex As Exception
            ' En cas de problème (ex: pas de navigateur installé), on prévient l'utilisateur
            MessageBox.Show("Impossible d'ouvrir le lien : " & ex.Message,
                        "Erreur de navigation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)
        End Try
    End Sub

    Public Function AfficherMsgBox(msg As String) As Integer

        Return MsgBox(msg)

    End Function

    Private Function TrouverTousLesListViews(parent As System.Windows.Forms.Control) As List(Of ListView)

        Dim liste As New List(Of ListView)
        For Each ctrl As System.Windows.Forms.Control In parent.Controls
            If TypeOf ctrl Is ListView Then
                liste.Add(TryCast(ctrl, ListView))
            End If
            'Appel récursif pour les enfants
            liste.AddRange(TrouverTousLesListViews(ctrl))
        Next
        Return liste
    End Function

    Private Sub CustomDrawNode(sender As Object, e As DrawTreeNodeEventArgs)
        e.DrawDefault = False 'Empêche le dessin automatique

        Dim offsetX As Integer = -8 'Décalage horizontal du texte
        Dim textBounds As New System.Drawing.Rectangle(e.Bounds.X + offsetX, e.Bounds.Y,
                                    e.Bounds.Width - offsetX, e.Bounds.Height)

        'Efface le fond pour éviter les superpositions
        e.Graphics.FillRectangle(SystemBrushes.Window, e.Bounds)

        'Dessine le texte sans chevauchement
        TextRenderer.DrawText(e.Graphics, e.Node.Text, TreeView1.Font, textBounds, System.Drawing.Color.Black,
                          TextFormatFlags.VerticalCenter Or TextFormatFlags.Left)
    End Sub

    'Gestionnaire générique pour GotFocus
    Private Sub Txt_GotFocus(sender As Object, e As EventArgs)

        Dim txt As TextBox = CType(sender, TextBox)
        txt.BackColor = System.Drawing.Color.FromArgb(240, 240, 240)

    End Sub

    'Gestionnaire générique pour LostFocus
    Private Sub Txt_LostFocus(sender As Object, e As EventArgs)

        Dim txt As TextBox = CType(sender, TextBox)
        txt.BackColor = System.Drawing.Color.White 'ou la couleur de fond par défaut

    End Sub

    Private Sub ToolStripMenuItem9_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem9.Click
        ' 1. On vérifie qu'un nœud est bien sélectionné dans le TreeView
        If TreeView1.SelectedNode IsNot Nothing Then

            Dim noeud As TreeNode = TreeView1.SelectedNode

            ' 2. Sécurité : On s'assure que c'est un nœud ENFANT (pas le parent paralysé)
            ' Si Nodes.Count = 0, c'est qu'il n'a pas de sous-dossier, c'est le bon !
            If noeud.Nodes.Count = 0 Then

                ' 3. On récupère la TextBox proprement
                Dim tb As TextBox = TryCast(FindControlRecursive(Me, "txtAuditObservations"), TextBox)
                If tb IsNot Nothing Then
                    ' On prépare l'affichage
                    tb.Text = $"Analyse lancée pour : {noeud.Text}..." & Environment.NewLine
                    txtAuditObservations.Visible = True

                    ' 🚀 4. C'est ICI qu'on démarre la grosse machine d'analyse !
                    Liredesfichierstexte()
                Else
                    MessageBox.Show("La zone de texte 'txtAuditObservations' est introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If

            Else
                ' Cas où l'utilisateur a cliqué sur le gros dossier parent
                MessageBox.Show("Veuillez sélectionner un élément enfant valide (pas un dossier parent) pour lancer l'analyse.", "Sélection incorrecte", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Else
            ' Cas où absolument rien n'est sélectionné dans l'arbre
            MessageBox.Show("Veuillez d'abord sélectionner un élément dans le TreeView.", "Avertissement", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Async Sub Liredesfichierstexte(Optional forceCorrigeAuto As Boolean = False)

        Try
            ' Annuler une éventuelle ancienne tâche encore active par sécurité
            _cts?.Cancel()
            _cts = New CancellationTokenSource()
            Dim token As CancellationToken = _cts.Token

            ' 1. On prépare le chemin proprement
            Dim dir As String = Path.Combine(AppContext.BaseDirectory, "Librairies")

            ' 2. Sécurité indispensable : le dossier existe-t-il ?
            If Not Directory.Exists(dir) Then
                txtAuditObservations.AppendText($"Dossier 'Librairies' introuvable : {dir}" & Environment.NewLine)
                Return ' On quitte proprement avant le crash
            End If

            ' 3. Votre déclaration (Sécurisée désormais)
            Dim files = Directory.GetFiles(dir, "*.librairie").ToList()

            ' 4. Votre sécurité si la liste est vide
            If files.Count = 0 Then
                txtAuditObservations.AppendText("Aucun fichier .librairie trouvé." & Environment.NewLine)
                Return
            End If

            ' Récupérer options via dialog UI
            Dim dlg As New AuditOptionsForm()
            If dlg.ShowDialog(Me) <> DialogResult.OK Then
                txtAuditObservations.AppendText("🔎 Audit annulé par l'utilisateur." & Environment.NewLine)
                Return
            End If

            Dim includeEmpty = dlg.IncludeEmpty
            Dim includeLength = dlg.IncludeLength
            Dim includeOverflow = dlg.IncludeOverflow
            Dim corrigeAuto = dlg.CorrigeAuto Or forceCorrigeAuto

            txtAuditObservations.Clear()
            txtAuditObservations.AppendText("🔎 Audit (filtres) : " & Environment.NewLine)
            txtAuditObservations.AppendText($" - Lignes vides : {If(includeEmpty, "Oui", "Non")}" & Environment.NewLine)
            txtAuditObservations.AppendText($" - Longueur totale : {If(includeLength, "Oui", "Non")}" & Environment.NewLine)
            txtAuditObservations.AppendText($" - Débordements de champs : {If(includeOverflow, "Oui", "Non")}" & Environment.NewLine)
            txtAuditObservations.AppendText($" - Correction automatique : {If(corrigeAuto, "Oui", "Non")}" & Environment.NewLine & Environment.NewLine)

            ' Configuration structure
            Dim keys = {"Title", "Name", "Charge", "Institute", "Celebration", "Birth", "Death", "Otherparties", "Othernames", "Venerable", "Beatified", "Canonized", "Heading", "Patron", "Link", "Image", "Biography", "Origin"}
            Dim tailles = GetTailleStructure()
            Dim widths = keys.Select(Function(k) If(tailles.ContainsKey(k), tailles(k), 0)).ToArray()
            Dim totalWidth As Integer = widths.Sum()

            ' Initialiser progressbar
            Try
                ToolStripProgressBar1.Style = ProgressBarStyle.Continuous
                ToolStripProgressBar1.Minimum = 0
                ToolStripProgressBar1.Maximum = files.Count
                ToolStripProgressBar1.Value = 0
                ToolStripProgressBar1.Visible = True
            Catch
                ' Protection si le contrôle n'est pas encore instancié
            End Try

            Dim report As New List(Of String) From {
            $"Audit démarré : {Date.Now:yyyy-MM-dd HH:mm:ss}",
            $"Répertoire : {dir}",
            $"Longueur attendue par ligne : {totalWidth}",
            String.Empty
        }
            Dim overallAnyError As Boolean = False

            ' Déclaration propre des handlers de progression (Pas de CType répétitifs)
            Dim progressFile As IProgress(Of Integer) = New Progress(Of Integer)(Sub(idx)
                                                                                     Try
                                                                                         ToolStripProgressBar1.Value = idx
                                                                                     Catch
                                                                                     End Try
                                                                                 End Sub)

            Dim progressMessage As IProgress(Of String) = New Progress(Of String)(Sub(msg)
                                                                                      txtAuditObservations.AppendText(msg & Environment.NewLine)
                                                                                      txtAuditObservations.SelectionStart = txtAuditObservations.TextLength
                                                                                      txtAuditObservations.ScrollToCaret()
                                                                                  End Sub)

            ' ==========================================
            ' 2. TRAITEMENT LOURD (Thread d'arrière-plan via Task.Run)
            ' ==========================================
            Await Tasks.Task.Run(Sub()
                                     ' Correction : Utilisation d'une boucle indexée pour le suivi de la ProgressBar
                                     For fileIndex As Integer = 0 To files.Count - 1

                                         ' 🛑 SÉCURITÉ : Si l'utilisateur a appuyé sur Échap, on stoppe TOUT immédiatement
                                         If token.IsCancellationRequested Then Exit For

                                         Dim filePath = files(fileIndex)
                                         Dim fileName = Path.GetFileName(filePath)

                                         ' Rapports de progression sécurisés
                                         progressMessage.Report($"🔁 Début audit : {fileName}")
                                         progressMessage.Report($"📁 Chemin : {filePath}")

                                         Dim fileReport As New List(Of String) From {
                    $"--- {fileName} ---",
                    $"Chemin : {filePath}"
                }
                                         Dim correctedLines As New List(Of String)
                                         Dim fileHadError As Boolean = False
                                         Dim correctedAnyLine As Boolean = False

                                         Dim lines As List(Of String)
                                         Try
                                             lines = File.ReadAllLines(filePath, Encoding.UTF8).ToList()
                                         Catch ex As Exception
                                             report.Add($"Erreur lecture fichier {fileName} : {ex.Message}")
                                             progressMessage.Report($"⚠️ Erreur lecture : {fileName} -> {ex.Message}")
                                             Continue For
                                         End Try

                                         For i As Integer = 0 To lines.Count - 1

                                             If token.IsCancellationRequested Then Exit For

                                             Dim line = If(lines(i), String.Empty)
                                             Dim errorsThisLine As New List(Of String)
                                             Dim safeLine = If(line.Length < totalWidth, line.PadRight(totalWidth, " "c), line)

                                             If String.IsNullOrWhiteSpace(line) Then
                                                 If includeEmpty Then errorsThisLine.Add("VIDE")
                                             End If
                                             If line.Length <> totalWidth Then
                                                 If includeLength Then errorsThisLine.Add($"LONGUEUR({line.Length})")
                                             End If

                                             Dim pos As Integer = 0
                                             For f As Integer = 0 To widths.Length - 1
                                                 Dim w = widths(f)
                                                 Dim field As String = If(pos + w <= safeLine.Length, safeLine.Substring(pos, w), safeLine.Substring(pos))
                                                 Dim trimmed = field.Trim()
                                                 If trimmed.Length > w Then
                                                     If includeOverflow Then errorsThisLine.Add($"DÉBORD champ {f + 1}({keys(f)}) {trimmed.Length}/{w}")
                                                 End If
                                                 pos += w
                                             Next

                                             If errorsThisLine.Count > 0 Then
                                                 fileHadError = True
                                                 overallAnyError = True
                                                 fileReport.Add($"Ligne {i + 1} : {String.Join(" | ", errorsThisLine)}")

                                                 If includeOverflow Then
                                                     pos = 0
                                                     For f As Integer = 0 To widths.Length - 1
                                                         Dim w = widths(f)
                                                         Dim field As String = If(pos + w <= safeLine.Length, safeLine.Substring(pos, w), safeLine.Substring(pos))
                                                         Dim trimmed = field.Trim()
                                                         If trimmed.Length > 0 Then
                                                             fileReport.Add($"   Champ {f + 1} ({keys(f)}) : '{trimmed}' ({trimmed.Length}/{w})")
                                                         End If
                                                         pos += w
                                                     Next
                                                 End If
                                             End If

                                             ' Correction automatique
                                             If corrigeAuto AndAlso errorsThisLine.Count > 0 Then
                                                 Dim sb As New StringBuilder(totalWidth)
                                                 pos = 0
                                                 For f As Integer = 0 To widths.Length - 1
                                                     Dim w = widths(f)
                                                     Dim field As String = If(pos + w <= safeLine.Length, safeLine.Substring(pos, w), String.Empty)
                                                     Dim v = field.Trim()
                                                     If v.Length > w Then v = v.Substring(0, w)
                                                     sb.Append(v.PadRight(w, " "c))
                                                     pos += w
                                                 Next
                                                 correctedLines.Add(sb.ToString())
                                                 correctedAnyLine = True
                                             Else
                                                 correctedLines.Add(lines(i))
                                             End If
                                         Next

                                         ' Structuration du rapport global
                                         If Not fileHadError Then
                                             report.Add($"Fichier {fileName} : OK (Chemin: {filePath})")
                                         Else
                                             report.AddRange(fileReport)
                                         End If
                                         report.Add(String.Empty)

                                         ' Sauvegarde si corrections effectuées
                                         If corrigeAuto AndAlso correctedAnyLine Then
                                             Try
                                                 Dim bakPath = filePath & ".bak"
                                                 If Not File.Exists(bakPath) Then File.Copy(filePath, bakPath)
                                                 File.WriteAllLines(filePath, correctedLines, Encoding.UTF8)
                                                 report.Add($"Fichier corrigé et sauvegardé (backup) : {fileName} -> {Path.GetFileName(bakPath)}")
                                                 report.Add(String.Empty)
                                             Catch ex As Exception
                                                 report.Add($"Échec écriture corrigée {fileName} : {ex.Message}")
                                                 report.Add(String.Empty)
                                             End Try
                                         End If

                                         ' Mise à jour de la barre de progression (sécurisée)
                                         progressFile.Report(fileIndex + 1)
                                     Next
                                 End Sub)

            ' ==========================================
            ' 3. RAPPORT FINAL & OUVERTURE DE NOTEPAD (Thread UI)
            ' ==========================================

            If Not _cts.IsCancellationRequested Then

                Dim reportsDir = Path.Combine(AppContext.BaseDirectory, "Logs")
                If Not Directory.Exists(reportsDir) Then Directory.CreateDirectory(reportsDir)

                Dim timestamp = Date.Now.ToString("yyyyMMdd_HHmmss")
                Dim reportPath = Path.Combine(reportsDir, $"audit_report_{timestamp}.txt")

                ' Écriture asynchrone du rapport final pour ne pas bloquer l'IHM
                If overallAnyError Then
                    Await Tasks.Task.Run(Sub() File.WriteAllLines(reportPath, report, Encoding.UTF8))
                    txtAuditObservations.AppendText($"⚠️ Anomalies détectées. Rapport : {reportPath}{Environment.NewLine}")
                Else
                    Await Tasks.Task.Run(Sub() File.WriteAllText(reportPath, $"Audit réalisé : aucune anomalie détectée ({Date.Now})", Encoding.UTF8))
                    txtAuditObservations.AppendText($"✅ Aucun problème détecté. Rapport : {reportPath}{Environment.NewLine}")
                End If

                ' Enregistrement silencieux dans les paramètres
                Try
                    My.Settings.LastAuditReport = reportPath
                    My.Settings.Save()
                Catch
                End Try

                ' Ouverture automatique du fichier généré
                Try
                    Dim psi As New ProcessStartInfo(reportPath) With {.UseShellExecute = True}
                    Process.Start(psi)
                Catch
                End Try

            End If

        Catch ex As Exception
            txtAuditObservations.AppendText("Erreur Liredesfichierstexte : " & ex.Message & Environment.NewLine)
        End Try

        ' Réinitialisation finale de la Progress Bar
        ToolStripProgressBar1.Value = 0

    End Sub

    ' Code à l'intérieur de votre Formulaire (Form)
    Private Sub DemarrerAudit()
        ' 1. Déclaration et initialisation du gestionnaire de progression
        ' Le code entre parenthèses s'exécutera TOUJOURS sur le thread de l'IHM
        Dim progressMessage As New Progress(Of String)(Sub(message As String)
                                                           ' On ajoute le message dans la ListBox
                                                           ListBoxLogs.Items.Add(message)

                                                           ' Optionnel : Scroller automatiquement vers le bas
                                                           ListBoxLogs.TopIndex = ListBoxLogs.Items.Count - 1
                                                       End Sub)

        ' 2. Appel de votre méthode asynchrone en lui passant l'objet
        ' (Ici, j'imagine le nom de votre méthode principale)
        ExecuterTraitementGlobal(progressMessage)

    End Sub

    Public Async Sub ExecuterTraitementGlobal(progressMessage As Object)

        ' ==========================================
        ' 1. VOS PRÉPARATIONS (Thread UI)
        ' ==========================================
        ' Exemple : Sécurité si la liste de fichiers est vide
        Dim files As List(Of String) = Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "Librairies"), "*.librairie").ToList()

        If files Is Nothing OrElse files.Count = 0 Then
            MessageBox.Show(Me, "Aucun fichier à analyser.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Désactiver l'interface pour éviter le double-clic parasite
        'BtnLancerAudit.Enabled = False
        ToolStripMenuItem9.Enabled = False

        ' Conversion propre de l'interface de progression
        Dim progress As IProgress(Of String) = TryCast(progressMessage, IProgress(Of String))

        ' ==========================================
        ' 2. LE TRAITEMENT (Thread en arrière-plan)
        ' ==========================================
        Await Tasks.Task.Run(Sub()
                                 For Each filePath In files
                                     Dim fileName = Path.GetFileName(filePath)
                                     progress?.Report($"🔁 Début audit : {fileName}")

                                     ' --- DÉBUT DU TRAITEMENT SÉCURISÉ POUR CHAQUE FICHIER ---

                                     ' A. Vérification du verrouillage du fichier
                                     If IsFileLocked(filePath) Then
                                         progress?.Report($"❌ Impossible d'accéder à {fileName} (Fichier verrouillé par un autre processus).")
                                         Continue For ' On passe au fichier suivant sans planter !
                                     End If

                                     ' B. Analyse du contenu avec notre TextFieldParser corrigé
                                     Try
                                         ' On appelle notre fonction Helper du module CheckHelper
                                         Dim resultatAudit As String = AnalyserFichierLibrairie(filePath)

                                         ' On renvoie le résultat ou les alertes à l'interface graphique
                                         progress?.Report(resultatAudit)
                                         progress?.Report($"✅ Fin audit : {fileName}")
                                         progress?.Report(New String("-"c, 40)) ' Ligne de séparation visuelle

                                     Catch ex As Exception
                                         progress?.Report($"💥 Erreur critique sur le fichier {fileName} : {ex.Message}")
                                     End Try

                                     ' --- FIN DU TRAITEMENT POUR CE FICHIER ---
                                 Next
                             End Sub)


        ' ==========================================
        ' 3. FINALISATION (Retour automatique sur le Thread UI)
        ' ==========================================
        ' Une fois le "Await" terminé, le code revient ici tout seul.
        ' On peut réactiver les boutons de l'interface de manière sécurisée.
        'BtnLancerAudit.Enabled = True
        ToolStripMenuItem9.Enabled = True
        progress?.Report("🎉 Tous les fichiers ont été traités !")

    End Sub

    Private Sub OpenLastAuditReport()
        Try
            Dim lastPath As String = String.Empty

            'Essayer My.Settings (plusieurs noms possibles)
            Try
                Dim props = My.Settings.Properties.Cast(Of System.Configuration.SettingsProperty)().Select(Function(p) p.Name).ToList()
                If props.Contains("LastAuditReport") Then
                    lastPath = If(My.Settings.LastAuditReport, String.Empty)
                ElseIf props.Contains("LastEditReport") Then
                    lastPath = If(My.Settings.LastEditReport, String.Empty)
                End If
            Catch
                'Ignore si My.Settings non accessible
            End Try

            'Fallback : fichier Logs\last_audit_report.txt contenant le chemin
            If String.IsNullOrWhiteSpace(lastPath) Then
                Dim fallbackFile As String = Path.Combine(AppContext.BaseDirectory, "Logs", "last_audit_report.txt")
                If File.Exists(fallbackFile) Then
                    Try
                        lastPath = File.ReadAllText(fallbackFile, Encoding.UTF8).Trim()
                    Catch
                        lastPath = String.Empty
                    End Try
                End If
            End If

            If String.IsNullOrWhiteSpace(lastPath) OrElse Not File.Exists(lastPath) Then
                MessageBox.Show("Aucun rapport d'audit trouvé ou fichier supprimé.", "Rapport audit", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Process.Start(New ProcessStartInfo(lastPath) With {.UseShellExecute = True})

        Catch ex As Exception
            MessageBox.Show("Impossible d'ouvrir le rapport : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    'Handler pour un menu "Ouvrir dernier rapport" (attachez ce handler au ToolStripMenuItem souhaité)
    Private Sub ToolStripMenuItemOpenLastReport_Click(sender As Object, e As EventArgs) 'Handles ToolStripMenuItemOpenLastReport.Click

        OpenLastAuditReport()

    End Sub

    'Helper minimal pour éviter doublons ; renvoie True si au moins une erreur détectée dans lines
    Private Function AnyListHasErrors(lines As String(), widths As Integer(), totalWidth As Integer) As Boolean

        For Each line In lines
            If String.IsNullOrWhiteSpace(line) Then Return True
            If line.Length <> totalWidth Then Return True
            Dim pos As Integer = 0
            ' On change "w" par "largeur" pour ne plus confondre avec l'import "W"
            For Each largeur In widths     'For Each w In widths
                If pos >= line.Length Then Return True
                Dim field = If(pos + largeur <= line.Length, line.Substring(pos, System.Math.Min(largeur, line.Length - pos)), String.Empty)
                If field.Length > largeur Then Return True
                pos += largeur
            Next
        Next
        Return False

    End Function

    'Retourne un aperçu tronqué et sécurisé pour le rapport
    Private Function TrimmedPreview(s As String, maxLen As Integer) As String

        If s Is Nothing Then Return String.Empty
        If maxLen <= 0 Then Return String.Empty
        Dim t = s.Trim()
        If t.Length <= maxLen Then Return t
        Return t.Substring(0, maxLen) & "…"

    End Function

    Private Function SélectionnerFichierLibrairie() As String

        Dim openFileDialog As New System.Windows.Forms.OpenFileDialog With {
            .Filter = "Fichiers Librairie (*.librairie)|*.librairie|Tous les fichiers (*.*)|*.*",
            .Title = "Sélectionnez un fichier de librairie"
        }

        Dim result = openFileDialog.ShowDialog()

        Return If(CType(result, DialogResult) = DialogResult.OK, openFileDialog.FileName, Nothing)

    End Function

    Private Sub txtAuditObservations_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAuditObservations.KeyDown

        If e.KeyCode = Keys.Escape Then
            txtAuditObservations.Visible = False
            e.SuppressKeyPress = True 'Empêche le bip système
        End If

    End Sub

    Private Sub btnAnnuler_Click(sender As Object, e As EventArgs) Handles btnAnnuler.Click
        'Code exécuté quand on clique sur Annuler ou qu'on appuie sur Échap
        'MessageBox.Show("Annulation demandée.")
        Main_KeyDown(Me, New KeyEventArgs(Keys.Escape))
    End Sub

    Private Sub AjouterUneLigneAuTableau(table As Table, libelle As String, valeur As String)
        Dim row As New TableRow()

        ' Cellule Libellé (Gras + Largeur fixe)
        Dim cell1 As New TableCell()
        cell1.Append(New TableCellProperties(
        New TableCellWidth() With {.Type = TableWidthUnitValues.Dxa, .Width = "3500"}))

        Dim para1 As New Paragraph(
        New Run(
            New RunProperties(New Bold()),
            New Text(libelle & " :")))
        cell1.Append(para1)

        ' Cellule Valeur
        Dim cell2 As New TableCell(
        New Paragraph(
            New Run(
                New Text(valeur))))

        row.Append(cell1, cell2)
        table.Append(row)
    End Sub

    Private Function GetDebuggerDisplay() As String
        Return ToString()
    End Function

    Private Function FicheEstVide() As Boolean
        Return String.IsNullOrWhiteSpace(TextBox1.Text) AndAlso
           String.IsNullOrWhiteSpace(TextBox2.Text) AndAlso
           String.IsNullOrWhiteSpace(TextBox4.Text) AndAlso
           String.IsNullOrWhiteSpace(TextBox15.Text) AndAlso
           String.IsNullOrWhiteSpace(TextBox5.Text) AndAlso
           String.IsNullOrWhiteSpace(TextBox7.Text) AndAlso
           String.IsNullOrWhiteSpace(TextBox9.Text) AndAlso
           String.IsNullOrWhiteSpace(TextBox13.Text) AndAlso
           String.IsNullOrWhiteSpace(TextBox18.Text) AndAlso
           String.IsNullOrWhiteSpace(TextBox23.Text) AndAlso
           String.IsNullOrWhiteSpace(TextBox24.Text) AndAlso
           String.IsNullOrWhiteSpace(TextBox25.Text) AndAlso
           String.IsNullOrWhiteSpace(TextBox26.Text) AndAlso
           String.IsNullOrWhiteSpace(TextBox28.Text) AndAlso
           String.IsNullOrWhiteSpace(TextBox29.Text) AndAlso
           String.IsNullOrWhiteSpace(TextBox33.Text) AndAlso
           String.IsNullOrWhiteSpace(TextBox31.Text) AndAlso
           String.IsNullOrWhiteSpace(RichTextBox1.Text)
    End Function

    Private Sub Main_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then

            ' 1. On ordonne l'arrêt immédiat du thread d'arrière-plan s'il tourne
            If _cts IsNot Nothing Then
                _cts.Cancel()
                _cts.Dispose()
                _cts = Nothing
            End If

            ' 2. Réinitialisation du TreeView et du ListView
            'If TreeView1 IsNot Nothing Then TreeView1.SelectedNode = Nothing
            'If ListView1 IsNot Nothing Then ListView1.Items.Clear()

            ' 3. Cette fois, comme le thread est mort, la TextBox va s'effacer ET RESTER CACHÉE !
            If txtAuditObservations IsNot Nothing Then
                txtAuditObservations.Clear()
                txtAuditObservations.Visible = False
            End If

            ' 4. Réinitialisation de la barre de progression
            If ToolStripProgressBar1 IsNot Nothing Then ToolStripProgressBar1.Value = 0

            e.Handled = True
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub Main_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        ' Pensez à libérer le fichier de log à la fermeture de l'application
        Log.CloseAndFlush()
    End Sub

    Private Sub TextBox1_Enter(sender As Object, e As EventArgs) Handles TextBox1.Enter
        TextBox1.BackColor = System.Drawing.Color.Gainsboro
    End Sub

    Private Sub TreeView1_LostFocus(sender As Object, e As EventArgs) Handles TreeView1.LostFocus

    End Sub
End Class

Public Class FreeImageInterop
    <DllImport("FreeImage.dll", EntryPoint:="FreeImage_Initialise", SetLastError:=True)>
    Public Shared Sub FreeImage_Initialise(loadLocalPluginsOnly As Boolean)
    End Sub

    <DllImport("FreeImage.dll", EntryPoint:="FreeImage_DeInitialise", SetLastError:=True)>
    Public Shared Sub FreeImage_DeInitialise()
    End Sub

    <DllImport("FreeImage.dll", EntryPoint:="FreeImage_Load", SetLastError:=True)>
    Public Shared Function FreeImage_Load(format As Integer, filename As String, flags As Integer) As IntPtr
    End Function

    <DllImport("FreeImage.dll", EntryPoint:="FreeImage_Save", SetLastError:=True)>
    Public Shared Function FreeImage_Save(format As Integer, dib As IntPtr, filename As String, flags As Integer) As Boolean
    End Function

    <DllImport("FreeImage.dll", EntryPoint:="FreeImage_Unload", SetLastError:=True)>
    Public Shared Sub FreeImage_Unload(dib As IntPtr)
    End Sub

    'Enumération des formats FreeImage
    Public Const FIF_WEBP As Integer = 34 ' Format WebP
    Public Const FIF_PNG As Integer = 13  ' Format PNG

End Class