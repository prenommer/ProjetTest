' ============================================================
'  FICHIER : Traitement.vb
'  MODULE  : Traitement (WinForms)
'  OBJET   : Lecture, analyse et export des librairies .librairie
'
'  VERSION : 1.0.0
'  DATE    : 2026-02-12
'  AUTEUR  : Claude (avec consolidation assistée)
'
'  NOTES :
'   - Version consolidée (Option A + Option B)
'   - Code nettoyé, sécurisé contre Nothing
'   - Classe unique : Partial Public Class Traitement
'   - Suppression des doublons et de la classe parasite
'   - Commentaires pédagogiques légers
' ============================================================

Imports System.Globalization
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports Excel = Microsoft.Office.Interop.Excel

Partial Public Class Traitement
    Inherits Form

    ' ============================
    ' Champs et variables globales
    ' ============================
    Private champs As List(Of ChampDef)
    Private toutesLesLignes As New List(Of Dictionary(Of String, String))
    Private cts As Threading.CancellationTokenSource

    Private lignesFichier As String()
    Private compteurOK As Integer = 0
    Private compteurErreur As Integer = 0
    Private compteurIncomplet As Integer = 0
    Private animationStep As Integer = 0
    Private columnSorter As New ListViewColumnSorter()
    Private item As ListViewItem
    Private indexPourAffichage As Integer
    Private valeurs As String
    Private nomChamp As String
    Private donnees As String()
    Private dernierFichierTraite As String = Nothing
    Private enCours As Boolean = False
    Private Shortcuts As New Dictionary(Of Keys, Action)
    Private loadDéjàFait As Boolean = False

    ' Dictionnaire des mots-clés et leurs couleurs
    Private keywordColors As New Dictionary(Of String, Color) From {
        {"DEP. TOTAL", Color.Red},
        {"OK", Color.Green}
    }

    ' Tri ListView
    Public sortColumn As Integer = -1
    Public sortOrder As SortOrder = SortOrder.Ascending

    Private dossierExport As String = Path.Combine(AppContext.BaseDirectory, "Export")

    ' ============================
    ' Constructeur
    ' ============================
    Public Sub New()

        InitializeComponent()

        AddHandler Button1.Click, AddressOf Button1_Click
        AddHandler Button4.Click, AddressOf Button4_Click
        AddHandler QuitterToolStripMenuItem.Click, AddressOf QuitterToolStripMenuItem_Click

        InitShortcuts()
    End Sub

    Private Async Sub Treatment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            If loadDéjàFait Then Exit Sub
            loadDéjàFait = True

            InitialiserListView()
            InitialiserChamps()
            ToolStripStatusLabel1.Text = "Bienvenue sur Prenommer. Prêt !"

            TextBox1.ReadOnly = True
            TextBox1.BackColor = SystemColors.Control

            If String.IsNullOrEmpty(Settings.Librairie) Then
                MessageBox.Show("Bienvenue dans l'outil de traitement des librairies. Veuillez choisir une librairie pour commencer.",
                            "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ChoisirLibrairie(Settings.Librairie)
                Exit Sub
            End If

            Dim nomFichier As String = Path.GetFileName(Settings.Librairie)
            Dim cheminRelatif As String = Path.Combine(AppContext.BaseDirectory, "Librairies", nomFichier)
            TextBox1.Text = cheminRelatif

            If Not File.Exists(cheminRelatif) Then
                MessageBox.Show("Le fichier de librairie est introuvable. Veuillez en sélectionner un autre.",
                            "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                ChoisirLibrairie(Settings.Librairie)
                Exit Sub
            End If

            Dim nbLignes As Integer = File.ReadAllLines(cheminRelatif).Length
            Label5.Text = nbLignes.ToString("N0", CultureInfo.InvariantCulture).Replace(",", Chr(160)) & " enregistrement(s)"

            Label6.Text = "Taille brute : "

            Dim size As Long = FileLen(cheminRelatif)
            Label11.Text = size.ToString("N0", CultureInfo.InvariantCulture).Replace(",", Chr(160)) & " octets"

            Label12.Text = CStr(Now)

            Dim timeStamp As Date = FileDateTime(cheminRelatif)
            Dim message As String = cheminRelatif & " a été modifié pour la dernière fois le "
            message &= timeStamp.ToString("dddd dd/MM/yyyy 'à' HH:mm:ss") & "."
            TextBox3.Text = message

            Await ChargerLibrairie(cheminRelatif)

        Catch ex As UnauthorizedAccessException
            MessageBox.Show("Accès refusé au fichier ou dossier : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As IOException
            MessageBox.Show("Erreur d'entrée/sortie (ex: fichier déjà ouvert dans Excel) : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Erreur inattendue : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ============================
    ' Raccourcis clavier globaux
    ' ============================
    Private Sub InitShortcuts()
        Shortcuts(Keys.Escape) = Sub() Close()
        Shortcuts(Keys.F2) = Sub() Close()
        Shortcuts(Keys.D) = Sub()
                                If System.Windows.Forms.Control.ModifierKeys = Keys.Alt Then
                                    Button4.PerformClick()
                                End If
                            End Sub
        Shortcuts(Keys.L) = Sub()
                                If System.Windows.Forms.Control.ModifierKeys = Keys.Control Then
                                    Button1.PerformClick()
                                End If
                            End Sub
        Shortcuts(Keys.E) = Sub()
                                If System.Windows.Forms.Control.ModifierKeys = Keys.Control Then
                                    ExporterAuFormatCSVToolStripMenuItem.PerformClick()
                                End If
                            End Sub
        Shortcuts(Keys.P) = Sub()
                                If System.Windows.Forms.Control.ModifierKeys = Keys.Alt Then
                                    ChoisirPoliceToolStripMenuItem.PerformClick()
                                End If
                            End Sub
    End Sub

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If keyData = Keys.Escape OrElse keyData = Keys.F2 Then
            QuitterToolStripMenuItem_Click(Nothing, Nothing)
            Return True
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Sub Treatment_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If Shortcuts.ContainsKey(e.KeyCode) AndAlso ModifierKeys <> Keys.None Then
            Shortcuts(e.KeyCode).Invoke()
            e.SuppressKeyPress = True
        End If

        If e.KeyCode = Keys.Escape OrElse e.KeyCode = Keys.F2 Then
            QuitterToolStripMenuItem_Click(Nothing, Nothing)
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs)
        If Not String.IsNullOrEmpty(TxtRecherche.Text) Then
            TxtRecherche.Clear()
        End If

        Label12.Text = CStr(Now)
        ToolStripStatusLabel1.Text = "Bienvenue sur Prenommer. Prêt !"
        ListBox1.Items.Clear()

        If EstLibrairiePrete() Then
            ' Le fichier est garanti présent, on peut travailler sereinement
            ChoisirLibrairie(Settings.Librairie)
        Else
            ' La fonction a déjà affiché le message d'erreur, on arrête juste l'exécution
            Exit Sub
        End If

    End Sub

    Private Sub QuitterToolStripMenuItem_Click(sender As Object, e As EventArgs)
        Close()
    End Sub

    ' ============================
    ' TextBox1 modifiée
    ' ============================
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs)
        If String.IsNullOrWhiteSpace(TextBox1.Text) Then Exit Sub

        Try
            If File.Exists(TextBox1.Text) Then
                Label5.Text = File.ReadAllLines(TextBox1.Text).Length.ToString("N0", CultureInfo.InvariantCulture).Replace(",", Chr(160)) & " enregistrement(s)"
                Dim size As Long = FileLen(TextBox1.Text)
                Label11.Text = size.ToString("N0", CultureInfo.InvariantCulture).Replace(",", Chr(160)) & " octets"

                Dim TimeStamp As Date = FileDateTime(TextBox1.Text)
                Dim Message As String = TextBox1.Text & " a été modifié pour la dernière fois le "
                Message &= TimeStamp.ToString("dddd dd/MM/yyyy 'à' HH:mm:ss") & "."
                TextBox3.Text = Message
            End If

        Catch ex As FileNotFoundException
            MessageBox.Show("Erreur : le fichier spécifié est introuvable.", "Prenommer", MessageBoxButtons.OK, MessageBoxIcon.Error)
            MessageBox.Show("Détails : " & ex.Message)
        Catch ex As Exception
            MessageBox.Show("Une erreur inattendue est survenue : " & ex.Message)
        End Try
    End Sub

    ' ============================
    ' Initialisation des champs
    ' ============================
    Private Sub InitialiserChamps()
        champs = New List(Of ChampDef) From {
            New ChampDef With {.Nom = "Nom complet", .Debut = 18, .LongueurMax = 89, .Index = -1},
            New ChampDef With {.Nom = "Index", .Debut = 0, .LongueurMax = 0, .Index = -1},
            New ChampDef With {.Nom = "Horodatage", .Debut = 0, .LongueurMax = 0, .Index = -1},
            New ChampDef With {.Nom = "Analyse", .Debut = 0, .LongueurMax = 0, .Index = -1}
        }
    End Sub

    ' ============================
    ' Initialisation du ListView
    ' ============================
    Private Sub InitialiserListView()
        Dim candidats() As String = {
        Path.Combine(AppContext.BaseDirectory, "librairie.ico"),
        Path.Combine("C:\Prenommer", "librairie.ico")
    }

        If ImageList1.Images.Count = 0 Then
            For Each chemin In candidats
                If File.Exists(chemin) Then
                    Using ico As New Icon(chemin)
                        ImageList1.Images.Add("librairie", ico)
                    End Using
                    Exit For
                End If
            Next
        End If

        With ListView1
            .View = View.Details
            .FullRowSelect = True
            .GridLines = True
            .SmallImageList = ImageList1
            .Columns.Clear()
            .Columns.Add("Nom complet", 200, HorizontalAlignment.Left)
            .Columns.Add("Index", 80, HorizontalAlignment.Center)
            .Columns.Add("Horodatage", 130, HorizontalAlignment.Center)
            .Columns.Add("Analyse", 100, HorizontalAlignment.Left)
        End With
    End Sub

    Private Async Sub ChoisirLibrairie(librairie As String)
        Dim nomFichier As String = Nothing

        Dim dlg As New OpenFileDialog With {
        .Title = "Sélectionner un fichier librairie",
        .InitialDirectory = Path.Combine(AppContext.BaseDirectory, "Librairies"),
        .Filter = "Fichiers librairie (*.librairie)|*.librairie|Tous les fichiers (*.*)|*.*",
        .Multiselect = False
    }

        ' Vérifier si l'utilisateur a cliqué sur Annuler
        If dlg.ShowDialog = DialogResult.Cancel Then
            MessageBox.Show("Opération annulée par l'utilisateur.", "Information",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        Else
            ' 1. On vérifie d'abord la validité de la sélection
            If Not String.IsNullOrEmpty(dlg.FileName) AndAlso File.Exists(dlg.FileName) Then
                ' 2. On n'extrait le nom et on ne sauvegarde que si tout est OK
                nomFichier = Path.GetFileName(dlg.FileName)
                Settings.Librairie = nomFichier
                Settings.Save()

                MessageBox.Show("Fichier sélectionné et sauvegardé : " & nomFichier, "Succès",
        MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                ' 3. Gestion du cas où l'utilisateur annule ou que le fichier est invalide
                MessageBox.Show("Sélection invalide. Les paramètres n'ont pas été modifiés.", "Erreur",
        MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub ' <-- Indispensable pour éviter que le code continue avec Nothing
            End If

            ' On reconstruit le chemin relatif propre
            Dim cheminRelatif As String = Path.Combine(AppContext.BaseDirectory, "Librairies", nomFichier)

            ' On affiche ce chemin (affichage uniquement)
            TextBox1.Text = cheminRelatif

            ' Vérification
            If Not File.Exists(cheminRelatif) Then
                MsgBox("Le fichier de librairie est introuvable.", MsgBoxStyle.Critical)
                Exit Sub
            End If

            ' --- Mise à jour des labels ---
            Dim nbLignes As Integer = File.ReadAllLines(cheminRelatif).Length
            Label5.Text = nbLignes.ToString("N0", CultureInfo.InvariantCulture).Replace(",", Chr(160)) & " enregistrement(s)"

            Dim size As Long = FileLen(cheminRelatif)
            Label11.Text = size.ToString("N0", CultureInfo.InvariantCulture).Replace(",", Chr(160)) & " octets"

            Label12.Text = CStr(Now)

            Dim timeStamp As Date = FileDateTime(cheminRelatif)
            Dim message As String = cheminRelatif & " a été modifié pour la dernière fois le "
            message &= timeStamp.ToString("dddd dd/MM/yyyy 'à' HH:mm:ss") & "."
            TextBox3.Text = message

            ' --- Chargement de la librairie ---
            Await ChargerLibrairie(cheminRelatif)
        End If
    End Sub

    Private Async Function ChargerLibrairie(cheminComplet As String) As Task(Of List(Of Dictionary(Of String, String)))
        ListView1.Items.Clear()

        ' On garde ta fonction d’origine, qui fait tout le placement
        Dim result As List(Of Dictionary(Of String, String)) = Await FillListViewFromCSVAsync(cheminComplet)

        Return If(result, New List(Of Dictionary(Of String, String)))
    End Function

    ' ============================
    ' Extraction des champs
    ' ============================
    Public Function ExtraireChamps(ligne As String) As Dictionary(Of String, String)
        Dim result As New Dictionary(Of String, String)
        InitialiserChamps()

        For Each champ In champs
            Dim valeur As String = ""

            If champ.Debut > 0 AndAlso champ.LongueurMax > 0 Then
                If ligne.Length > champ.Debut Then
                    Dim len As Integer = Math.Min(champ.LongueurMax, ligne.Length - champ.Debut)
                    valeur = ligne.Substring(champ.Debut, len).Trim()
                End If
            Else
                Select Case champ.Nom
                    Case "Horodatage"
                        valeur = Date.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    Case "Analyse"
                        Dim longueurExtrait As Integer = ligne.Length
                        valeur = If(longueurExtrait > 89, "❌ DEP. TOTAL", "✅ OK")
                    Case "Index"
                        valeur = ""
                End Select
            End If

            If champ.Nom = "Index" Then
                valeur = ExtraireIndex(valeur)
            End If

            result(champ.Nom) = valeur
        Next

        Return result
    End Function

    Private Function ExtraireIndex(val As String) As String
        If String.IsNullOrEmpty(val) Then Return ""
        Dim digits = New String(val.Where(Function(c) Char.IsDigit(c)).ToArray())
        Return digits
    End Function

    ' ============================
    ' Lecture et remplissage ListView
    ' ============================
    Private Function FillListViewFromCSVAsync(filePath As String) As Task(Of List(Of Dictionary(Of String, String)))

        toutesLesLignes = New List(Of Dictionary(Of String, String))

        Dim lecteurLibrairie As New TreatmentLogic()
        Dim listeEnregistrements As List(Of String) = Nothing

        Dim lines() As String = File.ReadAllLines(filePath)
        ProgressBarWin11.Minimum = 0
        ProgressBarWin11.Maximum = lines.Length
        ProgressBarWin11.Value = 0

        Try
            listeEnregistrements = lecteurLibrairie.LireLibrairie(filePath)
        Catch ex As Exception
            MessageBox.Show("Erreur critique lors de la lecture du fichier : " & ex.Message, "Erreur I/O", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Task.FromResult(toutesLesLignes)
        End Try

        If listeEnregistrements Is Nothing OrElse listeEnregistrements.Count = 0 Then
            Return Task.FromResult(toutesLesLignes)
        End If

        For indexLigne As Integer = 0 To listeEnregistrements.Count - 1
            Dim enregistrement As String = listeEnregistrements(indexLigne)
            Dim champsLocaux(16) As String
            Dim indexPourAffichage As String = (indexLigne + 1).ToString()

            champsLocaux(0) = enregistrement.Substring(17, 72).Trim()
            champsLocaux(1) = Date.Now.ToString("yyyy-MM-dd HH:mm:ss")

            Const LONGUEUR_MAX_PHYSIQUE As Integer = 3188
            champsLocaux(2) = If(enregistrement.Length > LONGUEUR_MAX_PHYSIQUE, "❌ DEP. TOTAL (" & enregistrement.Length.ToString() & ")", "✅ OK")

            Try
                Dim newItem As New ListViewItem(champsLocaux(0)) With {
                    .UseItemStyleForSubItems = False
                }

                newItem.SubItems.Add(indexPourAffichage)
                For i As Integer = 1 To champsLocaux.Length - 1
                    newItem.SubItems.Add(champsLocaux(i))
                Next

                Const INDEX_COLONNE_ANALYSE As Integer = 3
                If newItem.SubItems.Count > INDEX_COLONNE_ANALYSE Then
                    Dim statut As String = newItem.SubItems(INDEX_COLONNE_ANALYSE).Text
                    If statut.Contains("✅ OK") Then
                        newItem.SubItems(INDEX_COLONNE_ANALYSE).ForeColor = Color.ForestGreen
                    ElseIf statut.Contains("❌ DEP. TOTAL") Then
                        newItem.SubItems(INDEX_COLONNE_ANALYSE).ForeColor = Color.Red
                    End If
                End If

                ListView1.Items.Add(newItem)

                Dim ligneExport As New Dictionary(Of String, String) From {
                    {"NomComplet", champsLocaux(0)},
                    {"Analyse", champsLocaux(2)}
                }
                toutesLesLignes.Add(ligneExport)

                ProgressBarWin11.Value += 1
                Application.DoEvents()

            Catch exSub As Exception
                MessageBox.Show("Erreur de découpage Substring (ligne : " & indexPourAffichage & ") : " & exSub.Message, "Erreur Format", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Next

        Return Task.FromResult(toutesLesLignes)
    End Function

    ' ============================
    ' Remplir ListView à partir des données
    ' ============================
    Private Sub RemplirListView(donnees As List(Of Dictionary(Of String, String)))
        ListView1.Items.Clear()

        For Each ligne In donnees
            Dim nomComplet As String = If(ligne.ContainsKey("Nom complet"), ligne("Nom complet"), String.Empty)
            Dim item As New ListViewItem(nomComplet)

            Dim indexVal As String = If(ligne.ContainsKey("Index"), ligne("Index"), String.Empty)
            item.SubItems.Add(indexVal)
            item.Tag = indexVal

            For i As Integer = 1 To champs.Count - 1
                If String.Equals(champs(i).Nom, "Index", StringComparison.OrdinalIgnoreCase) Then Continue For
                item.SubItems.Add(If(ligne.ContainsKey(champs(i).Nom), ligne(champs(i).Nom), String.Empty))
            Next

            ListView1.Items.Add(item)
        Next
    End Sub

    ' ============================
    ' Tri du ListView
    ' ============================
    Private Sub ListView1_ColumnClick(sender As Object, e As ColumnClickEventArgs) Handles ListView1.ColumnClick
        If e.Column = sortColumn Then
            sortOrder = If(sortOrder = SortOrder.Ascending, SortOrder.Descending, SortOrder.Ascending)
        Else
            sortColumn = e.Column
            sortOrder = SortOrder.Ascending
        End If

        Select Case e.Column
            Case 0
                ListView1.ListViewItemSorter = New ListViewAlphaComparer(sortColumn, sortOrder)
            Case 1
                ListView1.ListViewItemSorter = New ListViewNumericComparer(sortColumn, sortOrder)
            Case 2
                ListView1.ListViewItemSorter = New ListViewDateSmartComparer(sortColumn, sortOrder)
            Case Else
                ListView1.ListViewItemSorter = New ListViewAlphaComparer(sortColumn, sortOrder)
        End Select

        ListView1.Sort()
        ReindexListView()
    End Sub

    Private Sub ReindexListView()
        Dim idxCol As Integer = -1
        For c As Integer = 0 To ListView1.Columns.Count - 1
            If String.Equals(ListView1.Columns(c).Text, "Index", StringComparison.OrdinalIgnoreCase) Then
                idxCol = c
                Exit For
            End If
        Next
        If idxCol = -1 Then Return

        For i As Integer = 0 To ListView1.Items.Count - 1
            Dim item = ListView1.Items(i)
            While item.SubItems.Count <= idxCol
                item.SubItems.Add(String.Empty)
            End While
            item.SubItems(idxCol).Text = (i + 1).ToString()
        Next
    End Sub

    Private Function ExporterCSV(donnees As List(Of Dictionary(Of String, String)), cheminExport As String) As Boolean
        ' Validation des paramètres
        If String.IsNullOrWhiteSpace(cheminExport) Then
            MessageBox.Show("Le chemin d'export est vide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If donnees Is Nothing OrElse donnees.Count = 0 Then
            MessageBox.Show("Aucune donnée à exporter.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return False
        End If

        Try
            ' Création du dossier si nécessaire (sécurisé contre les valeurs Null)
            Dim dossier As String = Path.GetDirectoryName(cheminExport)
            If Not String.IsNullOrEmpty(dossier) AndAlso Not Directory.Exists(dossier) Then
                Directory.CreateDirectory(dossier)
            End If

            Using sw As New StreamWriter(cheminExport, False, Encoding.UTF8)
                Dim champsCibles As New List(Of String) From {"Nom complet", "Index", "Horodatage", "Analyse"}

                ' Écriture de l'en-tête échappé
                sw.WriteLine(String.Join(";", champsCibles.Select(AddressOf EchapperChampCSV)))

                ' Parcours des lignes
                For Each ligne In donnees
                    Dim valeurs As New List(Of String)

                    ' Parcours des champs
                    For Each nomChamp In champsCibles
                        Dim cleRecherchee As String = nomChamp.ToLower()
                        Dim valeurChamp As String = String.Empty

                        If ligne.ContainsKey(cleRecherchee) Then
                            valeurChamp = If(ligne(cleRecherchee), String.Empty)
                        ElseIf ligne.ContainsKey(nomChamp) Then
                            valeurChamp = If(ligne(nomChamp), String.Empty)
                        End If

                        ' Protection du champ Index pour Excel
                        If nomChamp = "Index" Then
                            ' Échappement des guillemets internes pour la formule Excel
                            Dim valeurSecurisee As String = valeurChamp.Replace("""", """""")
                            valeurChamp = "=""" & valeurSecurisee & """"
                        End If

                        ' Ajout de la valeur échappée à la ligne
                        valeurs.Add(EchapperChampCSV(valeurChamp))
                    Next ' nomChamp

                    ' Écriture de la ligne complète
                    sw.WriteLine(String.Join(";", valeurs))
                Next ' ligne
            End Using ' sw

            Return True

        Catch ex As UnauthorizedAccessException
            MessageBox.Show("Accès refusé au fichier ou dossier : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Catch ex As IOException
            MessageBox.Show("Erreur d'entrée/sortie (ex: fichier déjà ouvert dans Excel) : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Catch ex As Exception
            MessageBox.Show("Erreur inattendue : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try

    End Function

    ''' <summary>
    ''' Échappe un champ CSV selon la norme (ajoute des guillemets si le champ contient ;, " ou un saut de ligne)
    ''' </summary>
    Private Function EchapperChampCSV(valeur As String) As String
        If String.IsNullOrEmpty(valeur) Then Return String.Empty

        ' Si la valeur contient ;, " ou un retour à la ligne, il faut l'entourer de guillemets
        If valeur.Contains(";") OrElse valeur.Contains("""") OrElse valeur.Contains(vbCr) OrElse valeur.Contains(vbLf) Then
            ' Doubler les guillemets existants selon la norme CSV
            Return $"""{valeur.Replace("""", """""")}"""
        End If

        Return valeur
    End Function

    ' ============================
    ' Export ListView vers CSV
    ' ============================
    Public Sub ExportListViewToCSV(lv As ListView, filePath As String)
        ' 1. Garde-fou utilisateur (Hors du bloc Try/Catch des erreurs système)
        If lv Is Nothing OrElse lv.Items.Count = 0 Then
            MessageBox.Show(
            "La liste est vide, aucun export n'a été effectué.",
            "Export impossible",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning
        )
            Exit Sub
        End If

        Try
            Dim sb As New StringBuilder()

            ' 2. Entêtes de colonnes
            Dim headers As New List(Of String)
            For Each col As ColumnHeader In lv.Columns
                headers.Add($"""{col.Text.Replace("""", """""")}""")
            Next
            sb.AppendLine(String.Join(";", headers))

            ' 3. Lignes de données
            For Each item As ListViewItem In lv.Items
                Dim row As New List(Of String) From {
                $"""{item.Text.Replace("""", """""")}"""
            }

                ' Note : La boucle commence bien à 1 pour ignorer SubItems(0) qui est le texte principal
                For i As Integer = 1 To item.SubItems.Count - 1
                    row.Add($"""{item.SubItems(i).Text.Replace("""", """""")}""")
                Next

                sb.AppendLine(String.Join(";", row))
            Next

            ' 1. S'assurer que le dossier parent (Export) existe sur le disque
            Dim directoryPath As String = Path.GetDirectoryName(filePath)
            If Not Directory.Exists(directoryPath) Then
                Directory.CreateDirectory(directoryPath)
            End If

            ' 4. Écriture avec UTF-8 (BOM inclus pour Excel)
            File.WriteAllText(filePath, sb.ToString(), New UTF8Encoding(True))

            MessageBox.Show(
            "Export CSV terminé avec succès.",
            "Succès",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

        Catch ex As UnauthorizedAccessException
            MessageBox.Show($"Accès refusé au fichier : {ex.Message}", "Erreur d'accès", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As IOException
            MessageBox.Show($"Erreur d'écriture dans le fichier : {ex.Message}", "Erreur d'écriture", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show($"Une erreur inattendue est survenue : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ============================
    ' Bouton Export CSV / Excel
    ' ============================
    Private Sub ExporterAuFormatCSVToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExporterAuFormatCSVToolStripMenuItem.Click
        Button4.PerformClick()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs)
        Dim icone As MessageBoxIcon = MessageBoxIcon.Information
        Dim Message As String = String.Empty
        Dim exportReussi As Boolean = True
        Dim cheminExport As String = Path.Combine(AppContext.BaseDirectory, "Export", "Export.csv")
        Dim dossierExport As String = Path.GetDirectoryName(cheminExport)

        Dim objMyExcel As Excel.Application = Nothing
        Try
            objMyExcel = New Excel.Application With {
                .Visible = False
            }
        Catch
            MessageBox.Show("Excel n'est pas correctement installé sur votre système.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

        VerifierEtLancerExcel()

        Dim NomApp = objMyExcel.Name
        Dim NomVersion = objMyExcel.Version
        objMyExcel.Quit()
        ReleaseComObject(objMyExcel)

        Label12.Text = "⏳ Vérification en cours : " & Now.ToString("HH:mm:ss")
        Label12.ForeColor = Color.White
        Label12.Font = New Drawing.Font(Label12.Font, FontStyle.Bold)

        MsgBox("Détection d'Excel : " & NomApp & " Version " & NomVersion, MsgBoxStyle.Information, "Info")

        MessageBox.Show("Préparation de l'exportation CSV vers Excel. Veuillez vous assurer qu'Excel est fermé avant de continuer.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
        MessageBox.Show("L'exportation CSV va commencer. Veuillez patienter...", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ExportListViewToCSV(ListView1, cheminExport)

        Dim total As Integer = toutesLesLignes.Count
        Dim erreurs As Integer = 0
        For Each ligne In toutesLesLignes
            If ligne.ContainsKey("Analyse") Then
                Dim contenu As String = If(ligne("Analyse"), "").Trim()
                If Not (contenu = "" OrElse contenu = "✅ OK" OrElse contenu = "❌ DEP. TOTAL") Then
                    erreurs += 1
                End If
            End If
        Next

        If exportReussi Then
            Message = "L'exportation CSV a été effectuée avec succès !"
            icone = MessageBoxIcon.Information

            Label12.Text = "✅ Vérification terminée : " & Now.ToString("HH:mm:ss")

            If File.Exists(cheminExport) Then
                Try
                    Process.Start(New ProcessStartInfo(cheminExport) With {.UseShellExecute = True})
                Catch ex As Exception
                    Process.Start("explorer.exe", dossierExport)
                End Try
            Else
                Process.Start("explorer.exe", dossierExport)
            End If
        Else
            If Message = String.Empty Then
                Message = "L'exportation CSV a échoué. Cause probable : source vide ou chemin invalide."
                icone = MessageBoxIcon.Warning
            End If
        End If

        ToolStripStatusLabel1.Text = $"📤 Export à {Date.Now:HH:mm:ss} — {total} ligne(s), {erreurs} erreur(s)"
        ToolStripStatusLabel1.ForeColor = If(erreurs = 0, Color.DarkGreen, Color.OrangeRed)
    End Sub

    ' ============================
    ' Lecture asynchrone du fichier (ListBox1)
    ' ============================
    Private Async Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Await LireFichierAsync("Bouton Lire")
    End Sub

    Private Async Function LireFichierAsync(Optional sourceAppel As String = "Inconnu") As Task
        Dim resumeTexte As New StringBuilder()
        Dim lignesAffichees As New HashSet(Of String)

        If enCours Then Exit Function
        enCours = True

        Try
            Dim cheminFichier As String = TextBox1.Text
            If String.IsNullOrWhiteSpace(cheminFichier) OrElse Not File.Exists(cheminFichier) Then
                MessageBox.Show("Fichier introuvable : " & cheminFichier, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Function
            End If

            ListBox1.Items.Clear()

            Dim champsLocaux = New List(Of ChampDef) From {
                New ChampDef With {.Nom = "Titre", .Position = 0, .Longueur = 18},
                New ChampDef With {.Nom = "Nom", .Position = 18, .Longueur = 90},
                New ChampDef With {.Nom = "Charge", .Position = 108, .Longueur = 120},
                New ChampDef With {.Nom = "Mission", .Position = 228, .Longueur = 120},
                New ChampDef With {.Nom = "Fete", .Position = 348, .Longueur = 120},
                New ChampDef With {.Nom = "Naissance", .Position = 468, .Longueur = 120},
                New ChampDef With {.Nom = "Deces", .Position = 588, .Longueur = 120},
                New ChampDef With {.Nom = "Autres", .Position = 708, .Longueur = 120},
                New ChampDef With {.Nom = "Noms", .Position = 828, .Longueur = 120},
                New ChampDef With {.Nom = "Vertus", .Position = 948, .Longueur = 120},
                New ChampDef With {.Nom = "Beatification", .Position = 1068, .Longueur = 120},
                New ChampDef With {.Nom = "Canonisation", .Position = 1188, .Longueur = 120},
                New ChampDef With {.Nom = "Titres", .Position = 1308, .Longueur = 120},
                New ChampDef With {.Nom = "Principal", .Position = 1428, .Longueur = 120},
                New ChampDef With {.Nom = "Lien", .Position = 1548, .Longueur = 120},
                New ChampDef With {.Nom = "Portrait", .Position = 1668, .Longueur = 120},
                New ChampDef With {.Nom = "Biographie", .Position = 1788, .Longueur = 1200},
                New ChampDef With {.Nom = "Source", .Position = 2988, .Longueur = 200}
            }

            Dim longueurAttendue As Integer = champsLocaux.Max(Function(c) c.Position + c.Longueur)

            Cursor = Cursors.WaitCursor

            Using fs As New FileStream(cheminFichier, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, useAsync:=True)
                Using sr As New StreamReader(fs)
                    Dim ligne As String
                    Dim compteurLignes As Integer = 0

                    Do
                        ligne = Await sr.ReadLineAsync()
                        If ligne Is Nothing Then Exit Do

                        If ligne.Length >= longueurAttendue Then
                            Dim valeurs As New List(Of String)
                            For Each champ In champsLocaux
                                If champ.Position < ligne.Length Then
                                    Dim longueurReelle As Integer = Math.Min(champ.Longueur, ligne.Length - champ.Position)
                                    Dim valeur As String = ligne.Substring(champ.Position, longueurReelle).Trim()
                                    valeurs.Add(If(String.IsNullOrEmpty(valeur), "   ", valeur))
                                Else
                                    valeurs.Add("   ")
                                End If
                            Next
                            Dim texteFinal As String = "✅ OK | " & String.Join(" | ", valeurs) & " | "
                            If lignesAffichees.Add(texteFinal) Then
                                ListBox1.Items.Add(texteFinal)
                                resumeTexte.AppendLine(texteFinal)
                            End If
                        Else
                            Dim texteErreur As String = $"⚠️ DEP. TOTAL ({ligne.Length} car.) {ligne.Trim()}"
                            If lignesAffichees.Add(texteErreur) Then
                                ListBox1.Items.Add(texteErreur)
                                resumeTexte.AppendLine(texteErreur)
                            End If
                        End If

                        compteurLignes += 1
                        If compteurLignes Mod 200 = 0 Then
                            Await Task.Yield()
                        End If
                    Loop
                End Using
            End Using

            If resumeTexte.Length > 0 Then
                AfficherResume(resumeTexte)
            End If

        Catch ex As Exception
            MessageBox.Show("Erreur lors de la lecture : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Cursor = Cursors.Default
            enCours = False
        End Try
    End Function

    ' ============================
    ' Affichage résumé long
    ' ============================
    Private Sub AfficherResume(resumeTexte As Object)
        Dim texte As String = String.Empty

        If resumeTexte IsNot Nothing Then
            texte = If(TypeOf resumeTexte Is StringBuilder, CType(resumeTexte, StringBuilder).ToString(), resumeTexte.ToString())
        End If

        If Not String.IsNullOrWhiteSpace(texte) Then
            Dim result As DialogResult = LongTextMessageBox.ShowLongMessage(texte, "Résumé du fichier", MessageBoxIcon.Information)
        End If
    End Sub

    ' ============================
    ' ListBox1 owner-draw
    ' ============================
    Private Sub ListBox1_DrawItem(sender As Object, e As DrawItemEventArgs) Handles ListBox1.DrawItem
        If e.Index < 0 Then Return

        Dim text As String = ListBox1.Items(e.Index).ToString()
        Dim colorToUse As Color = Color.Black

        For Each kvp In keywordColors
            If text.Contains(kvp.Key) Then
                colorToUse = kvp.Value
                Exit For
            End If
        Next

        e.DrawBackground()
        Using br As New SolidBrush(colorToUse)
            e.Graphics.DrawString(text, e.Font, br, e.Bounds)
        End Using
        e.DrawFocusRectangle()
    End Sub

    ' ============================
    ' Choix de la police du ListView
    ' ============================
    Private Sub ChoisirPoliceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ChoisirPoliceToolStripMenuItem.Click
        Dim dlg As New FontDialog With {
            .Font = ListView1.Font,
            .ShowColor = False,
            .ShowApply = False,
            .ShowEffects = True
        }

        If dlg.ShowDialog() = DialogResult.OK Then
            ListView1.Font = dlg.Font
        End If
    End Sub

    ' ============================
    ' Utilitaires Excel / COM
    ' ============================
    Public Sub SetColumnWidthStrict()
        Dim excelApp As New Excel.Application With {
            .Visible = False
        }

        Dim workbook As Excel.Workbook = excelApp.Workbooks.Add()
        Dim sheet As Excel.Worksheet = CType(workbook.Sheets(1), Excel.Worksheet)

        Dim col As Excel.Range = CType(sheet.Columns(3), Excel.Range)
        col.ColumnWidth = 100

        Dim colByName As Excel.Range = sheet.Range("C:C")
        colByName.ColumnWidth = 100

        col.AutoFit()

        ReleaseComObject(col)
        ReleaseComObject(colByName)
        ReleaseComObject(sheet)
        ReleaseComObject(workbook)
        ReleaseComObject(excelApp)
    End Sub

    Private Sub ReleaseComObject(obj As Object)
        Try
            If obj IsNot Nothing Then
                Marshal.ReleaseComObject(obj)
                obj = Nothing
            End If
        Finally
            GC.Collect()
            GC.WaitForPendingFinalizers()
        End Try
    End Sub

    ' ============================
    ' Normalisation de texte
    ' ============================
    Private Function NormaliserNomComplet(val As String) As String
        If String.IsNullOrWhiteSpace(val) Then Return ""
        val = val.Trim()
        val = RegularExpressions.Regex.Replace(val, "\s+", " ")
        Return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(val.ToLower())
    End Function

    ' ============================
    ' Debug : affichage des positions
    ' ============================
    Private Sub DebugAfficherPositions(lines() As String, Optional sampleCount As Integer = 5)
        If lines Is Nothing OrElse lines.Length = 0 Then Exit Sub

        Dim count = Math.Min(sampleCount, lines.Length)
        For i As Integer = 0 To count - 1
            Dim line = If(lines(i), "")
            Dim ruler As New StringBuilder()
            Dim tens As New StringBuilder()
            For p As Integer = 0 To Math.Max(0, line.Length - 1)
                ruler.Append((p Mod 10).ToString())
                tens.Append(If((p Mod 10) = 0, "|", ""))
            Next
            Debug.WriteLine($"--- LIGNE {i} (len={line.Length}) ---")
            Debug.WriteLine(ruler.ToString())
            If tens.ToString().Trim().Length > 0 Then Debug.WriteLine(tens.ToString())
            Debug.WriteLine(line)
        Next
    End Sub

    ' ============================
    ' Recherche dans le ListView
    ' ============================
    Private Sub TxtRecherche_TextChanged(sender As Object, e As EventArgs) Handles TxtRecherche.TextChanged
        Dim filtre As String = TxtRecherche.Text.Trim()

        ' Si la recherche est vide → réinitialiser l'affichage
        If String.IsNullOrEmpty(filtre) Then
            For Each item As ListViewItem In ListView1.Items
                item.BackColor = Color.White
                item.ForeColor = Color.Black
            Next
            Exit Sub
        End If

        Dim filtreLower As String = filtre.ToLower()

        ' Parcours des lignes du ListView
        For Each item As ListViewItem In ListView1.Items
            Dim texte As String = item.Text

            If texte IsNot Nothing AndAlso texte.ToLower().Contains(filtreLower) Then
                ' Ligne correspondante → mise en évidence
                item.BackColor = Color.LightYellow
                item.ForeColor = Color.Black
            Else
                ' Ligne non correspondante → grisée
                item.BackColor = Color.White
                item.ForeColor = Color.LightGray
            End If
        Next
    End Sub

    ''' <summary>
    ''' Vérifie si le fichier de librairie existe physiquement dans le dossier de l'application.
    ''' </summary>
    Public Function EstLibrairiePrete() As Boolean
        ' On récupère le nom et on enlève les espaces inutiles
        Dim nomFichier As String = Settings.Librairie?.Trim()

        ' Étape A : Est-ce qu'un nom est enregistré ?
        If String.IsNullOrEmpty(nomFichier) Then
            MessageBox.Show("Aucune librairie n'est sélectionnée.", "Erreur de configuration",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        ' Étape B : Est-ce que le fichier est bien présent dans le dossier du .exe ?
        Dim cheminLocal As String = Path.Combine(AppContext.BaseDirectory, "Librairies", nomFichier)

        ' Nouvelle vérification : Le fichier est-il utilisé par un autre programme ?
        ' 1. On vérifie d'abord si le fichier existe physiquement
        ' Si le fichier n'est pas là, on s'arrête tout de suite.
        If Not File.Exists(cheminLocal) Then
            MessageBox.Show("Le fichier '" & nomFichier & "' est introuvable dans le dossier du programme." & vbCrLf &
                            "Veuillez le replacer au bon endroit.", "Fichier manquant",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If

        ' 2. Si on arrive ici, c'est que le fichier EXISTE.
        ' Maintenant, on vérifie s'il est verrouillé (déjà ouvert ailleurs).
        Try
            Using fs As FileStream = File.Open(cheminLocal, FileMode.Open, FileAccess.Read, FileShare.None)
                ' Si on arrive ici, le fichier est libre et on peut l'utiliser.
                ' Le "Using" referme le fichier proprement.
            End Using
        Catch ex As IOException
            ' Si on tombe dans ce Catch, c'est UNIQUEMENT parce que le fichier est verrouillé
            MessageBox.Show("Le fichier '" & nomFichier & "' est déjà ouvert dans un autre programme." & vbCrLf &
                            "Veuillez le fermer avant de continuer.", "Fichier verrouillé",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End Try

        ' 3. Si tout s'est bien passé, on renvoie True
        Return True

    End Function

    ' ============================
    ' Comparateurs ListView
    ' ============================
    Private Class ListViewAlphaComparer
        Implements IComparer

        Private ReadOnly col As Integer
        Private ReadOnly order As SortOrder

        Public Sub New(column As Integer, sort As SortOrder)
            col = column
            order = sort
        End Sub

        Public Function Compare(x As Object, y As Object) As Integer Implements IComparer.Compare
            Dim a = TryCast(x, ListViewItem)
            Dim b = TryCast(y, ListViewItem)
            Dim sa = GetText(a, col)
            Dim sb = GetText(b, col)
            Dim cmp = String.Compare(sa, sb, StringComparison.CurrentCultureIgnoreCase)
            If order = SortOrder.Ascending Then Return cmp
            If order = SortOrder.Descending Then Return -cmp
            Return 0
        End Function

        Private Function GetText(item As ListViewItem, idx As Integer) As String
            If item Is Nothing Then Return String.Empty
            If idx < item.SubItems.Count Then Return item.SubItems(idx).Text
            Return String.Empty
        End Function
    End Class

    Private Class ListViewNumericComparer
        Implements IComparer

        Private ReadOnly col As Integer
        Private ReadOnly order As SortOrder

        Public Sub New(column As Integer, sort As SortOrder)
            col = column
            order = sort
        End Sub

        Public Function Compare(x As Object, y As Object) As Integer Implements IComparer.Compare
            Dim a = TryCast(x, ListViewItem)
            Dim b = TryCast(y, ListViewItem)
            Dim sa = GetText(a, col)
            Dim sb = GetText(b, col)

            Dim da As Double = 0, db As Double = 0
            Dim pa = Double.TryParse(sa, NumberStyles.Any, CultureInfo.CurrentCulture, da)
            Dim pb = Double.TryParse(sb, NumberStyles.Any, CultureInfo.CurrentCulture, db)

            Dim cmp = If(pa AndAlso pb, da.CompareTo(db), String.Compare(sa, sb, StringComparison.CurrentCultureIgnoreCase))

            If order = SortOrder.Ascending Then Return cmp
            If order = SortOrder.Descending Then Return -cmp
            Return 0
        End Function

        Private Function GetText(item As ListViewItem, idx As Integer) As String
            If item Is Nothing Then Return String.Empty
            If idx < item.SubItems.Count Then Return item.SubItems(idx).Text
            Return String.Empty
        End Function
    End Class

    Private Class ListViewDateSmartComparer
        Implements IComparer

        Private ReadOnly col As Integer
        Private ReadOnly order As SortOrder

        Public Sub New(column As Integer, sort As SortOrder)
            col = column
            order = sort
        End Sub

        Public Function Compare(x As Object, y As Object) As Integer Implements IComparer.Compare
            Dim a = TryCast(x, ListViewItem)
            Dim b = TryCast(y, ListViewItem)
            Dim sa = GetText(a, col)
            Dim sb = GetText(b, col)

            Dim da As Date, db As Date
            Dim pa = TryParseSmartDate(sa, da)
            Dim pb = TryParseSmartDate(sb, db)

            Dim cmp = If(pa AndAlso pb, da.CompareTo(db), String.Compare(sa, sb, StringComparison.CurrentCultureIgnoreCase))

            If order = SortOrder.Ascending Then Return cmp
            If order = SortOrder.Descending Then Return -cmp
            Return 0
        End Function

        Private Function TryParseSmartDate(s As String, ByRef dt As Date) As Boolean
            If String.IsNullOrWhiteSpace(s) Then Return False
            s = s.Trim()

            If s.Length = 14 AndAlso s.All(AddressOf Char.IsDigit) Then
                If Date.TryParseExact(s, "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, dt) Then
                    Return True
                End If
            End If

            If Date.TryParse(s, CultureInfo.CurrentCulture, DateTimeStyles.None, dt) Then Return True
            If Date.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, dt) Then Return True

            Dim formats = New String() {"yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd", "dd/MM/yyyy", "MM/dd/yyyy"}
            Return Date.TryParseExact(s, formats, CultureInfo.CurrentCulture, DateTimeStyles.None, dt)
        End Function

        Private Function GetText(item As ListViewItem, idx As Integer) As String
            If item Is Nothing Then Return String.Empty
            If idx < item.SubItems.Count Then Return item.SubItems(idx).Text
            Return String.Empty
        End Function
    End Class

    Private Sub VerifierEtLancerExcel()
        ' 1. On cherche si le composant Excel est enregistré sur la machine
        Dim officeType As Type = Type.GetTypeFromProgID("Excel.Application")

        If officeType Is Nothing Then
            ' Excel n'est PAS installé
            MessageBox.Show("Microsoft Excel ne semble pas être installé sur cet ordinateur.",
                            "Application manquante",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' 2. Excel est présent, on tente d'instancier l'application
        Try
            Dim excelApp As Object = Activator.CreateInstance(officeType)

            ' Votre code avec Prenommer/Excel ici...
            ' Ex: excelApp.Visible = True

        Catch ex As Exception
            ' Cas rare : Excel est présent dans le registre mais ne parvient pas à se lancer
            MessageBox.Show("Impossible de démarrer Excel : " & ex.Message,
                            "Erreur d'ouverture",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End Try
    End Sub

End Class