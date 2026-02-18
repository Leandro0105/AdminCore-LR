
Imports System.Windows.Forms.DataVisualization.Charting
Imports Capa_de_Funcionalidades
Public Class frmMenuPrincipal
    Private Sub frmMenuPrincipal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Panel1.BackColor = Temas.MenuColor
        Chart1.Series.Clear()

        Dim serie As New Series("Ventas")
        serie.ChartType = SeriesChartType.Column
        serie.Points.AddXY("ENERO", "$15.000.000")
        serie.Points.AddXY("FEBRERO", "$22.000.000")
        serie.Points.AddXY("MARZO", "$18.000.000")

        Chart1.Series.Add(serie)
    End Sub

    Private Sub AbrirFormulario(frm As Form)

        Panel3.Controls.Clear()

        frm.TopLevel = False
        frm.FormBorderStyle = FormBorderStyle.None
        frm.Dock = DockStyle.Fill

        Panel3.Controls.Add(frm)
        frm.Show()

    End Sub
End Class
