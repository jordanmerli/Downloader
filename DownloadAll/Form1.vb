Public Class Form1
    Public Mem1 As String, Mem2 As String
    Public WithEvents TCP As New System.Net.WebClient
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        SaveFileDialog1.FileName = TextBox1.Text
        SaveFileDialog1.FileName = Replace(TextBox1.Text, "/", "_")
        If Button1.Text = "Download" Then
            On Error GoTo Err
            DialogResult = SaveFileDialog1.ShowDialog()
            If DialogResult = Windows.Forms.DialogResult.OK Then
                TCP.DownloadFileAsync(New Uri(TextBox1.Text), SaveFileDialog1.FileName)
                Button1.Text = "Stop"
                TextBox1.Enabled = False
            End If
        Else
            TCP.CancelAsync()
            TextBox1.Enabled = True
            Button1.Text = "Download"
        End If
        Exit Sub
Err:    MessageBox.Show("Errore! " & ErrorToString(), "Errore!", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub
    Private Sub PrgChngd(ByVal sender As Object, ByVal e As System.Net.DownloadProgressChangedEventArgs) Handles TCP.DownloadProgressChanged
        ProgressBar1.Value = e.ProgressPercentage
        If e.TotalBytesToReceive > 1073741824 Then
            Mem1 = Math.Round((((e.TotalBytesToReceive / 1024) / 1024) / 1024), 2) & " GB"
        Else
            Mem1 = Math.Round((((e.TotalBytesToReceive / 1024) / 1024)), 2) & " MB"
        End If
        Label3.Text = Mem1
        If e.BytesReceived > 1073741824 Then
            Mem2 = Math.Round((((e.BytesReceived / 1024) / 1024) / 1024), 2) & " GB"
        Else
            Mem2 = Math.Round((((e.BytesReceived / 1024) / 1024)), 2) & " MB"
        End If
        Label4.Text = Mem2
        Label5.Text = e.ProgressPercentage & "%"
    End Sub
    Private Sub PrgComplete(ByVal sender As Object, ByVal e As System.ComponentModel.AsyncCompletedEventArgs) Handles TCP.DownloadFileCompleted
        If e.Cancelled = True Then
            MessageBox.Show("Errore! Il download non è stato completato!", "Errore!", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Else
            MessageBox.Show("Il Download è stato completato con successo!", "Download Completo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
        TextBox1.Enabled = True
        Button1.Text = "Download"
    End Sub
    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Process.Start("http://jordanmerli.sitiwebs.com")
    End Sub
    Private Sub LinkLabel2_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        Process.Start("mailto:joe_nanoteck@hotmail.it")
    End Sub
End Class
