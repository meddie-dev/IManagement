Imports Google.Apis.Auth.OAuth2
Imports Google.Apis.Gmail.v1
Imports Google.Apis.Gmail.v1.Data
Imports Google.Apis.Services
Imports Google.Apis.Util.Store
Imports System.IO
Imports System.Net.Mail
Imports System.Text
Imports System.Threading

Public Class GmailServiceHelper
    Private Const ApplicationName As String = "InventoryAPI"
    Private ReadOnly Scopes As String() = {GmailService.Scope.GmailSend}
    Private credPath As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "InventoryAPI", "token.json")
    Private credentialsFile As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "credentials.json")

    Public Function GetService() As GmailService
        Dim credential As UserCredential
        Using stream = New FileStream(credentialsFile, FileMode.Open, FileAccess.Read)
            Dim folder = Path.GetDirectoryName(credPath)
            If Not Directory.Exists(folder) Then Directory.CreateDirectory(folder)
            credential = GoogleWebAuthorizationBroker.AuthorizeAsync(
                GoogleClientSecrets.Load(stream).Secrets,
                Scopes,
                "user",
                CancellationToken.None,
                New FileDataStore(folder, True)
            ).Result
        End Using

        Return New GmailService(New BaseClientService.Initializer() With {
            .HttpClientInitializer = credential,
            .ApplicationName = ApplicationName
        })
    End Function

    Private Function CreateRawMessage(fromAddress As String, toAddress As String, subject As String, bodyHtml As String) As String
        Dim mail = New MailMessage()
        mail.From = New MailAddress(fromAddress, "MOTORCYCLE INVENTORY")
        mail.To.Add(New MailAddress(toAddress))
        mail.Subject = subject
        mail.IsBodyHtml = True
        mail.Body = bodyHtml

        Using msgStream As New MemoryStream()
            Dim contentBytes As Byte()
            Using w As New StreamWriter(msgStream, Encoding.UTF8, 1024, True)
                w.WriteLine($"From: {mail.From.Address}")
                w.WriteLine($"To: {mail.To(0).Address}")
                w.WriteLine($"Subject: {mail.Subject}")
                w.WriteLine("MIME-Version: 1.0")
                w.WriteLine("Content-Type: text/html; charset=utf-8")
                w.WriteLine()
                w.WriteLine(mail.Body)
                w.Flush()
                msgStream.Position = 0
                contentBytes = New Byte(msgStream.Length - 1) {}
                msgStream.Read(contentBytes, 0, contentBytes.Length)
            End Using
            Dim base64 = Convert.ToBase64String(contentBytes)
            base64 = base64.Replace("+", "-").Replace("/", "_").Replace("=", "")
            Return base64
        End Using
    End Function

    Public Sub SendEmail(fromAddress As String, toAddress As String, subject As String, htmlBody As String)
        Dim service = GetService()
        Dim raw = CreateRawMessage(fromAddress, toAddress, subject, htmlBody)
        Dim message = New Message() With {.Raw = raw}
        service.Users.Messages.Send(message, "me").Execute()
    End Sub
End Class
