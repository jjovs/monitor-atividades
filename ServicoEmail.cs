using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace MonitorProdutividade
{
    // CLASSE ServicoEmail
    // Responsabilidade: enviar o relatório por e-mail usando SMTP.
    // Usa a biblioteca MailKit (recomendada pela Microsoft) com conexão
    // TLS direta na porta 465 do Gmail. O relatório é enviado do próprio
    // usuário PARA o próprio usuário.
    public class ServicoEmail
    {
        public void Enviar(string email, string senhaApp, string assunto, string corpo)
        {
            MimeMessage msg = new MimeMessage();
            msg.From.Add(MailboxAddress.Parse(email));
            msg.To.Add(MailboxAddress.Parse(email));
            msg.Subject = assunto;
            msg.Body = new TextPart("plain") { Text = corpo };

            using (SmtpClient cliente = new SmtpClient())
            {
                // Porta 465 com SSL direto (mais estável que STARTTLS/587)
                cliente.Connect("smtp.gmail.com", 465, SecureSocketOptions.SslOnConnect);
                cliente.Authenticate(email, senhaApp);
                cliente.Send(msg);
                cliente.Disconnect(true);
            }
        }
    }
}
