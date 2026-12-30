Public Class ListViewNumericComparer
    Implements System.Collections.IComparer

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
        Dim pa = Double.TryParse(sa, Globalization.NumberStyles.Any, Globalization.CultureInfo.CurrentCulture, da)
        Dim pb = Double.TryParse(sb, Globalization.NumberStyles.Any, Globalization.CultureInfo.CurrentCulture, db)

        Dim cmp As Integer
        If pa AndAlso pb Then
            cmp = da.CompareTo(db)
        Else
            cmp = String.Compare(sa, sb, StringComparison.CurrentCultureIgnoreCase)
        End If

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