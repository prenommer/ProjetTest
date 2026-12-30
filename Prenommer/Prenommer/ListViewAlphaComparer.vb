' Comparers pour tri du ListView
Public Class ListViewAlphaComparer
    Implements System.Collections.IComparer

    Private ReadOnly col As Integer
    Private ReadOnly order As SortOrder

    Public Sub New(column As Integer, sort As SortOrder)
        col = column
        order = sort
    End Sub

    Public Function Compare(x As Object, y As Object) As Integer Implements System.Collections.IComparer.Compare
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