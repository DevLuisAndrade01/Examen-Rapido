Public Class Form1
    Dim tiempo_crono As Integer = 0
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim numero1 As Integer = 59
        Dim resultado As Integer = segundos Mod 60
        Dim residuo As Integer = numero1 Mod 60
        Label1.Text = resultado.ToString() & " - " & residuo.ToString()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Timer1.Start()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Timer1.Stop()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Timer1.Stop()
        horas.Text = "00"
        minutos.Text = "00"
        segundos.Text = "00"
        microsegundos.Text = "00"
    End Sub


    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        segundos.Text += 1
        segundos.Text = tiempo_crono.ToString()
        If segundos.Text = 59 Then
            minutos.Text += 1
            segundos.Text = "00"
        End If
        If minutos.Text = 59 Then
            horas.Text += 1
            minutos.Text = "00"
        End If
    End Sub
End Class
