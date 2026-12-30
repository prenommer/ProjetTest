Option Strict On

Namespace Prenommer
    Public Class TextBoxEx
        Inherits TextBox

        '#Region "Enums, Structures etc."
        Private Structure RestorableItem
            Public Property EditType As EditType
            Public Property Position As Integer
            Public Property Text As String
            Public Overrides Function ToString() As String
                Return "Position: " & Position & " Action: " & EditType.ToString & " Text: " & Text
            End Function
        End Structure

        Private Enum EditType
            None
            Inserted
            Deleted
            BackSpace
        End Enum

        Private Enum WindowMessages
            WM_LBUTTONDOWN = &H201
            WM_RBUTTONDOWN = &H204
            WM_MBUTTONDOWN = &H207
            WM_KEYDOWN = &H100
            WM_KEYUP = &H101
        End Enum
        '#End Region

        Private WithEvents UndoRedoHandler As UndoRedoClass(Of RestorableItem)
        Private IsTyping As Boolean

        Public Shadows ReadOnly Property CanUndo() As Boolean
            Get
                Return UndoRedoHandler.CanUndo
            End Get
        End Property

        Public ReadOnly Property CanRedo() As Boolean
            Get
                Return UndoRedoHandler.CanRedo
            End Get
        End Property

        Public Sub New()
            UndoRedoHandler = New UndoRedoClass(Of RestorableItem)
        End Sub

        Public Shadows Sub Undo()
            UpdateLastRestorableItem()
            UndoRestorableItem(UndoRedoHandler.CurrentItem)
            UndoRedoHandler.Undo()
        End Sub

        Public Shadows Sub Redo()
            UndoRedoHandler.Redo()
            RedoRestorableItem(UndoRedoHandler.CurrentItem)
        End Sub

        Protected Overrides Sub WndProc(ByRef m As Message)
            Select Case m.Msg
                Case WindowMessages.WM_LBUTTONDOWN, WindowMessages.WM_RBUTTONDOWN, WindowMessages.WM_MBUTTONDOWN
                    UpdateLastRestorableItem()

                Case WindowMessages.WM_KEYDOWN
                    Dim keyCode As Keys = CType(m.WParam, Keys) And Keys.KeyCode
                    Select Case keyCode
                        Case Keys.Up, Keys.Down, Keys.Left, Keys.Right, Keys.PageUp, Keys.PageDown, Keys.Home, Keys.End, Keys.Control, Keys.Alt, Keys.Escape, Keys.F1 To Keys.F12
                            UpdateLastRestorableItem()

                        Case Keys.Enter
                            AddRestorableItem(EditType.Inserted, SelectionStart, vbCrLf)
                            IsTyping = True

                        Case Keys.Back
                            If SelectionLength = 0 Then
                                If SelectionStart > 0 Then
                                    AddRestorableItem(EditType.BackSpace, SelectionStart - 1, Text.Substring(SelectionStart - 1, 1))
                                End If
                            Else
                                AddRestorableItem(EditType.Deleted, SelectionStart, SelectedText)
                            End If

                        Case Keys.Delete
                            If SelectionLength = 0 Then
                                If SelectionStart < TextLength Then
                                    AddRestorableItem(EditType.Deleted, SelectionStart, Text.Substring(SelectionStart, 1))
                                End If
                            Else
                                AddRestorableItem(EditType.Deleted, SelectionStart, SelectedText)
                            End If

                        Case Else
                            If Not IsTyping Then
                                If SelectionLength > 0 Then
                                    AddRestorableItem(EditType.Deleted, SelectionStart, SelectedText)
                                End If
                                AddRestorableItem(EditType.Inserted, SelectionStart, "")
                                IsTyping = True
                            End If
                    End Select
            End Select

            MyBase.WndProc(m)
        End Sub

        Private Sub AddRestorableItem(editType As EditType, position As Integer, text As String)
            UpdateLastRestorableItem()
            With UndoRedoHandler
                If .CurrentItem.EditType = EditType.Inserted AndAlso String.IsNullOrEmpty(.CurrentItem.Text) Then
                    'reuse the current item
                Else
                    UndoRedoHandler.AddItem(New RestorableItem)
                End If
                .CurrentItem.EditType = editType
                .CurrentItem.Position = position
                .CurrentItem.Text = text
            End With
        End Sub

        Private Sub UpdateLastRestorableItem()
            If IsTyping Then
                With UndoRedoHandler.CurrentItem
                    If .EditType = EditType.Inserted Then
                        Dim startPos As Integer = .Position
                        Dim endPos As Integer = SelectionStart
                        If startPos >= 0 AndAlso startPos < Text.Length AndAlso endPos > startPos Then
                            Dim length As Integer = Math.Min(endPos - startPos, Text.Length - startPos)
                            .Text = Text.Substring(startPos, length)
                        Else
                            .Text = String.Empty
                        End If
                    End If
                    IsTyping = False
                End With
            End If
        End Sub

        Private Sub UndoRestorableItem(restorableItem As RestorableItem)
            With restorableItem
                SelectionStart = .Position
                Select Case .EditType
                    Case EditType.Inserted
                        SelectionLength = .Text.Length
                        SelectedText = ""
                    Case EditType.BackSpace
                        SelectedText = .Text
                    Case EditType.Deleted
                        SelectedText = .Text
                End Select
            End With
        End Sub

        Private Sub RedoRestorableItem(restorableItem As RestorableItem)
            With restorableItem
                SelectionStart = .Position
                SelectionLength = 0
                Select Case .EditType
                    Case EditType.Inserted
                        SelectedText = .Text
                    Case EditType.BackSpace
                        SelectionLength = 1
                        SelectedText = ""
                    Case EditType.Deleted
                        SelectionLength = .Text.Length
                        SelectedText = ""
                End Select
            End With
        End Sub
    End Class
End Namespace