' 🔹 Classe simple pour tri alphabétique sur une colonne donnée
Public Class ListViewItemComparer
    Implements IComparer

    Private col As Integer

    Public Sub New(column As Integer)
        col = column
    End Sub

    Public Function Compare(x As Object, y As Object) As Integer Implements IComparer.Compare
        Return String.Compare(CType(x, ListViewItem).SubItems(col).Text,
                              CType(y, ListViewItem).SubItems(col).Text)
    End Function
End Class

' 🔹 Classe avancée pour tri dynamique avec ordre et type
Public Class ListViewColumnSorter
    Implements IComparer

    Public SortColumn As Integer = 0
    Public Order As SortOrder = SortOrder.Ascending

    Public Function Compare(x As Object, y As Object) As Integer Implements IComparer.Compare
        Dim itemX As ListViewItem = CType(x, ListViewItem)
        Dim itemY As ListViewItem = CType(y, ListViewItem)

        Dim textX As String = itemX.SubItems(SortColumn).Text
        Dim textY As String = itemY.SubItems(SortColumn).Text
        Dim result As Integer

        Select Case SortColumn
            Case 1 ' Index → tri numérique
                Dim numX, numY As Integer
                If Integer.TryParse(textX, numX) AndAlso Integer.TryParse(textY, numY) Then
                    result = numX.CompareTo(numY)
                Else
                    result = String.Compare(textX, textY)
                End If

            Case 2 ' Horodatage → tri par date
                Dim dateX, dateY As DateTime
                If Date.TryParse(textX, dateX) AndAlso Date.TryParse(textY, dateY) Then
                    result = Date.Compare(dateX, dateY)
                Else
                    result = String.Compare(textX, textY)
                End If

            Case Else ' Tri alphabétique
                result = String.Compare(textX, textY)
        End Select

        If Order = SortOrder.Descending Then
            result *= -1
        End If

        Return result
    End Function
End Class