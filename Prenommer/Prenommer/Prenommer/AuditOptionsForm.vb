' 🔹 Classe simple pour tri alphabétique sur une colonne donnée
Imports System.Windows.Forms

Public Class AuditOptionsForm
    Inherits Form

    Public Property IncludeEmpty As Boolean
    Public Property IncludeLength As Boolean
    Public Property IncludeOverflow As Boolean
    Public Property CorrigeAuto As Boolean

    Private ReadOnly chkEmpty As CheckBox
    Private ReadOnly chkLength As CheckBox
    Private ReadOnly chkOverflow As CheckBox
    Private ReadOnly chkAuto As CheckBox
    Private ReadOnly btnOK As Button
    Private ReadOnly btnCancel As Button

    Public Sub New()

        Text = "Options d'audit"
        FormBorderStyle = FormBorderStyle.FixedDialog
        StartPosition = FormStartPosition.CenterParent
        ClientSize = New Size(420, 170)
        MaximizeBox = False
        MinimizeBox = False
        ShowInTaskbar = False

        chkEmpty = New CheckBox() With {.Text = "Inclure les lignes vides", .AutoSize = True, .Left = 12, .Top = 12}
        chkLength = New CheckBox() With {.Text = "Inclure les longueurs totales incorrectes", .AutoSize = True, .Left = 12, .Top = 38}
        chkOverflow = New CheckBox() With {.Text = "Inclure les débordements de champs", .AutoSize = True, .Left = 12, .Top = 64}
        chkAuto = New CheckBox() With {.Text = "Activer correction automatique (créera .bak)", .AutoSize = True, .Left = 12, .Top = 90}

        btnOK = New Button() With {.Text = "OK", .DialogResult = DialogResult.OK, .Width = 90, .Left = 240, .Top = 120}
        btnCancel = New Button() With {.Text = "Annuler", .DialogResult = DialogResult.Cancel, .Width = 90, .Left = 330, .Top = 120}

        AddHandler btnOK.Click, AddressOf BtnOK_Click

        Controls.AddRange(New Control() {chkEmpty, chkLength, chkOverflow, chkAuto, btnOK, btnCancel})
        AcceptButton = btnOK
        CancelButton = btnCancel

        ' Charger valeurs sauvegardées (My.Settings) — tolérant l'absence des clefs
        Try
            chkEmpty.Checked = Settings.IncludeEmpty
        Catch
            chkEmpty.Checked = True
        End Try

        Try
            chkLength.Checked = Settings.IncludeLength
        Catch
            chkLength.Checked = True
        End Try

        Try
            chkOverflow.Checked = Settings.IncludeOverflow
        Catch
            chkOverflow.Checked = True
        End Try

        Try
            chkAuto.Checked = Settings.CorrigeAuto
        Catch
            chkAuto.Checked = False
        End Try

    End Sub

    Private Sub BtnOK_Click(sender As Object, e As EventArgs)

        IncludeEmpty = chkEmpty.Checked
        IncludeLength = chkLength.Checked
        IncludeOverflow = chkOverflow.Checked
        CorrigeAuto = chkAuto.Checked

        ' Sauvegarder dans My.Settings si disponible (silencieux en cas d'absence)
        Try
            Settings.IncludeEmpty = IncludeEmpty
            Settings.IncludeLength = IncludeLength
            Settings.IncludeOverflow = IncludeOverflow
            Settings.CorrigeAuto = CorrigeAuto
            Settings.Save()
        Catch
            ' Silencieux : My.Settings peut ne pas contenir ces propriétés dans la configuration du projet.
        End Try

        DialogResult = DialogResult.OK
        Close()

    End Sub

End Class