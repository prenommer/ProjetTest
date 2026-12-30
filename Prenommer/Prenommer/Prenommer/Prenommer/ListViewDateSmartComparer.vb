Public Class ListViewDateSmartComparer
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

        Dim da As Date, db As Date
        Dim pa = TryParseSmartDate(sa, da)
        Dim pb = TryParseSmartDate(sb, db)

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

    Private Function TryParseSmartDate(s As String, ByRef dt As Date) As Boolean
        If String.IsNullOrWhiteSpace(s) Then Return False
        s = s.Trim()

        ' Format compact yyyyMMddHHmmss
        If s.Length = 14 AndAlso s.All(AddressOf Char.IsDigit) Then
            If Date.TryParseExact(s, "yyyyMMddHHmmss", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, dt) Then
                Return True
            End If
        End If

        ' Essais avec la culture courante puis invariant
        If Date.TryParse(s, Globalization.CultureInfo.CurrentCulture, Globalization.DateTimeStyles.None, dt) Then Return True
        If Date.TryParse(s, Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, dt) Then Return True

        ' Quelques formats communs supplémentaires
        Dim formats = New String() {"yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd", "dd/MM/yyyy", "MM/dd/yyyy"}
        Return Date.TryParseExact(s, formats, Globalization.CultureInfo.CurrentCulture, Globalization.DateTimeStyles.None, dt)
    End Function

    Private Function GetText(item As ListViewItem, idx As Integer) As String
        If item Is Nothing Then Return String.Empty
        If idx < item.SubItems.Count Then Return item.SubItems(idx).Text
        Return String.Empty
    End Function
End Class