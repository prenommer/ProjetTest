Imports System.Drawing

Public Class ProgressBarPourcent
    Inherits ProgressBar

    Public Sub New()
        ' Permet de redessiner la barre
        SetStyle(ControlStyles.UserPaint, True)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim rect As Rectangle = e.ClipRectangle

        ' Dessin de la partie remplie
        rect.Width = CInt(rect.Width * (Value / Maximum))
        If ProgressBarRenderer.IsSupported Then
            ProgressBarRenderer.DrawHorizontalBar(e.Graphics, e.ClipRectangle)
        End If

        Dim fillRect As New Rectangle(0, 0, rect.Width, e.ClipRectangle.Height)
        e.Graphics.FillRectangle(Brushes.LightGreen, fillRect)

        ' Texte centré
        Dim percentText As String = Value.ToString() & " %"
        Using f As New Font(Font.FontFamily, Font.Size, FontStyle.Bold)
            Dim textSize As SizeF = e.Graphics.MeasureString(percentText, f)
            Dim textX As Single = (Width - textSize.Width) / 2
            Dim textY As Single = (Height - textSize.Height) / 2
            e.Graphics.DrawString(percentText, f, Brushes.Black, textX, textY)
        End Using
    End Sub
End Class