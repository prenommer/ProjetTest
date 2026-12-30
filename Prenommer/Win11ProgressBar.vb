Imports Microsoft.VisualBasic
Imports System.ComponentModel
Imports System.Drawing.Drawing2D

Public Class Win11ProgressBar
    Inherits Control

    Private _value As Integer = 0
    Private _maximum As Integer = 100
    Private _barColor As Color = Color.FromArgb(0, 120, 215) ' Bleu Windows 11

    <Category("Behavior")>
    Public Property Maximum As Integer
        Get
            Return _maximum
        End Get
        Set(value As Integer)
            If value < 1 Then value = 1
            _maximum = value
            Invalidate()
        End Set
    End Property

    <Category("Behavior")>
    Public Property Value As Integer
        Get
            Return _value
        End Get
        Set(value As Integer)
            If value < 0 Then value = 0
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
        Me.DoubleBuffered = True
        Me.ForeColor = Color.White
        Me.Font = New Font("Segoe UI", 9, FontStyle.Bold)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        ' Fond arrondi
        Dim rect As Rectangle = New Rectangle(0, 0, Width - 1, Height - 1)
        Dim path As GraphicsPath = RoundedRect(rect, 10)
        g.FillPath(New SolidBrush(Color.FromArgb(230, 230, 230)), path)

        ' Barre de progression arrondie
        Dim percent As Single = CSng(_value) / _maximum
        Dim fillWidth As Integer = CInt((Width - 1) * percent)

        If fillWidth > 0 Then
            Dim fillRect As New Rectangle(0, 0, fillWidth, Height - 1)
            Dim fillPath As GraphicsPath = RoundedRect(fillRect, 10)
            g.FillPath(New SolidBrush(_barColor), fillPath)
        End If

        ' Texte centré
        Dim percentText As String = CInt(percent * 100) & " %"
        Dim textSize As SizeF = g.MeasureString(percentText, Font)
        g.DrawString(percentText, Font, Brushes.Black,
                     (Width - textSize.Width) / 2,
                     (Height - textSize.Height) / 2)
    End Sub

    Private Function RoundedRect(rect As Rectangle, radius As Integer) As GraphicsPath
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