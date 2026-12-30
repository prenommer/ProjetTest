Public Class LongTextMessageBox
    Inherits Form

    Private ReadOnly txtMessage As TextBox
    Private ReadOnly btnOk As Button
    Private ReadOnly btnCancel As Button
    Private ReadOnly btnCopy As Button
    Private ReadOnly picIcon As PictureBox

    Public Sub New(message As String,
                   Optional title As String = "Message",
                   Optional iconType As MessageBoxIcon = MessageBoxIcon.Information,
                   Optional align As HorizontalAlignment = HorizontalAlignment.Left)

        ' Paramètres de la fenêtre
        Text = title
        Size = New Size(600, 400)
        StartPosition = FormStartPosition.CenterScreen
        FormBorderStyle = FormBorderStyle.Sizable ' 🔹 Redimensionnable

        ' Zone de texte
        txtMessage = New TextBox With {
            .Multiline = True,
            .ScrollBars = ScrollBars.Vertical,
            .ReadOnly = True,
            .Dock = DockStyle.Fill,
            .Text = message,
            .SelectionStart = 0,
            .SelectionLength = 0,
            .TextAlign = align,
            .Font = New Drawing.Font("Consolas", 8.75, FontStyle.Regular) ' 🔹 Police monospace : Lucida Console
            }

        ' Icône
        picIcon = New PictureBox With {
            .SizeMode = PictureBoxSizeMode.CenterImage,
            .Dock = DockStyle.Left,
            .Width = 64
        }

        Select Case iconType
            Case MessageBoxIcon.Information
                picIcon.Image = SystemIcons.Information.ToBitmap()
            Case MessageBoxIcon.Warning
                picIcon.Image = SystemIcons.Warning.ToBitmap()
            Case MessageBoxIcon.Error
                picIcon.Image = SystemIcons.Error.ToBitmap()
            Case MessageBoxIcon.Question
                picIcon.Image = SystemIcons.Question.ToBitmap()
            Case MessageBoxIcon.None
                Exit Select
            Case Else
                picIcon.Image = Nothing
        End Select

        ' Bouton OK
        btnOk = New Button With {
            .Text = "OK",
            .DialogResult = DialogResult.OK,
            .Width = 100
        }

        ' Bouton Annuler
        btnCancel = New Button With {
            .Text = "Annuler",
            .DialogResult = DialogResult.Cancel,
            .Width = 100
        }

        ' Bouton Copier
        btnCopy = New Button With {
            .Text = "Copier",
            .Width = 100
        }
        AddHandler btnCopy.Click, AddressOf CopierTexte

        ' 🔹 TableLayoutPanel pour organiser les zones
        Dim panelButtons As New TableLayoutPanel With {
            .Dock = DockStyle.Bottom,
            .Height = 50,
            .ColumnCount = 3,
            .RowCount = 1
        }
        panelButtons.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33))
        panelButtons.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 34))
        panelButtons.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33))

        ' 🔹 FlowLayoutPanel pour regrouper OK et Annuler côte à côte
        Dim innerPanel As New FlowLayoutPanel With {
            .FlowDirection = FlowDirection.LeftToRight,
            .Anchor = AnchorStyles.None,
            .AutoSize = True
        }
        innerPanel.Controls.Add(btnOk)
        innerPanel.Controls.Add(btnCancel)

        ' Placement des boutons
        panelButtons.Controls.Add(btnCopy, 0, 0)      ' Copie à gauche
        panelButtons.Controls.Add(innerPanel, 1, 0)   ' OK + Annuler au centre

        ' Layout principal
        Dim mainPanel As New Panel With {
            .Dock = DockStyle.Fill
        }
        mainPanel.Controls.Add(txtMessage)
        mainPanel.Controls.Add(picIcon)

        Controls.Add(mainPanel)
        Controls.Add(panelButtons)

        ' Définir les boutons par défaut
        AcceptButton = btnOk
        CancelButton = btnCancel
        ActiveControl = btnOk
    End Sub

    ' Méthode statique pour l’appeler facilement
    Public Shared Function ShowLongMessage(message As String,
                                           Optional title As String = "Message",
                                           Optional iconType As MessageBoxIcon = MessageBoxIcon.Information,
                                           Optional align As HorizontalAlignment = HorizontalAlignment.Left) As DialogResult
        Dim box As New LongTextMessageBox(message, title, iconType, align)
        Return box.ShowDialog()
    End Function

    ' Action du bouton Copier
    Private Sub CopierTexte(sender As Object, e As EventArgs)
        Clipboard.SetText(txtMessage.Text)
        MessageBox.Show("Texte copié dans le presse-papiers.", "Copier", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class