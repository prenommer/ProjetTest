Imports System.ComponentModel
Imports System.Drawing.Drawing2D

Public Class Win11ProgressBar
    Inherits Control

    Private _minimum As Integer = 0
    Private _maximum As Integer = 100
    Private _value As Integer = 0
    Private _barColor As Color = Color.FromArgb(0, 120, 215) ' Bleu Windows 11

    <Category("Behavior")>
    Public Property Minimum As Integer
        Get
            Return _minimum
        End Get
        Set(value As Integer)
            If value < 0 Then value = 0
            _minimum = value
            If _value < _minimum Then _value = _minimum
            If _maximum <= _minimum Then _maximum = _minimum + 1
            Invalidate()
        End Set
    End Property

    <Category("Behavior")>
    Public Property Maximum As Integer
        Get
            Return _maximum
        End Get
        Set(value As Integer)
            If value <= _minimum Then value = _minimum + 1
            _maximum = value
            If _value > _maximum Then _value = _maximum
            Invalidate()
        End Set
    End Property

    <Category("Behavior")>
    Public Property Value As Integer
        Get
            Return _value
        End Get
        Set(value As Integer)
            If value < _minimum Then value = _minimum
            If value > _maximum Then value = _maximum
            _value = value
            Invalidate()
        End Set
    End Property

    <Category("Appearance")>
    Public Property BarColor As Color
        Get
            Return _barColor
        End Get
        Set(value As Color)
            _barColor = value
            Invalidate()
        End Set
    End Property

    Public Sub New()
        DoubleBuffered = True
        ForeColor = Color.Black
        Font = New Drawing.Font("Segoe UI", 9, FontStyle.Bold)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        ' Fond arrondi gris clair
        Dim rect As New Drawing.Rectangle(0, 0, Width - 1, Height - 1)
        Dim bgPath As GraphicsPath = RoundedRect(rect, 10)
        g.FillPath(New SolidBrush(Color.FromArgb(235, 235, 235)), bgPath)

        ' Calcul du pourcentage
        Dim range As Integer = _maximum - _minimum
        If range <= 0 Then range = 1
        Dim percent As Single = CSng(_value - _minimum) / range

        ' Largeur de la barre
        Dim fillWidth As Integer = CInt((Width - 1) * percent)

        ' Barre bleue arrondie
        If fillWidth > 0 Then
            Dim fillRect As New Drawing.Rectangle(0, 0, fillWidth, Height - 1)
            Dim fillPath As GraphicsPath = RoundedRect(fillRect, 10)
            g.FillPath(New SolidBrush(_barColor), fillPath)
        End If

        ' Texte centré
        Dim percentText As String = (percent * 100) & " %"
        Dim textSize As SizeF = g.MeasureString(percentText, MyBase.Font)
        g.DrawString(percentText, Font, Brushes.Black,
                     (Width - textSize.Width) / 2,
                     (Height - textSize.Height) / 2)
    End Sub

    Private Function RoundedRect(rect As Drawing.Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d As Integer = radius * 2

        path.AddArc(rect.X, rect.Y, d, d, 180, 90)
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
        path.CloseFigure()

        Return path
    End Function

End Class