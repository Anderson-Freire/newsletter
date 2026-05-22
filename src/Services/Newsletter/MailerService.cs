using System;
using System.IO;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

using SmtpClientNet = System.Net.Mail.SmtpClient;
using SmtpMailMessage = System.Net.Mail.MailMessage;
using MailAddressNet = System.Net.Mail.MailAddress;
using AttachmentNet = System.Net.Mail.Attachment;

using src.Modules.Entities.Newsletter.Smtp;
using src.Modules.ValueObjects;
using src.Modules.Enums;
using src.Services.Interfaces.Newsletter;
using src.Data.Repositories.Interfaces.Newsletter.Smtp;

namespace src.Services.Newsletter
{
    public sealed class MailerService(
        ISmtpConfigRepository repository,
        IEncryptionService encryption
    ) : IMailerService
    {
        public async Task SendAsync(MailMessage message, CancellationToken ct = default)
        {
            var config = await repository.GetActiveAsync(ct)
                ?? throw new InvalidOperationException(
                    "Nenhuma configuração SMTP ativa encontrada."
                );

            await SendWithConfigAsync(message, config, ct);
        }

        public async Task SendWithConfigAsync(
            MailMessage message,
            SmtpConfig config,
            CancellationToken ct = default
        )
        {
            Console.WriteLine($"CipherText: {config.Password.CipherText}");
            Console.WriteLine($"Iv: {config.Password.Iv}");

            var plainPassword = encryption.Decrypt(
                config.Password.CipherText,
                config.Password.Iv
            );

            var fromAddress = message.FromAddress ?? config.FromAddress;
            var fromName = message.FromName ?? config.FromName;

            using var mail = new SmtpMailMessage();

            mail.From = new MailAddressNet(fromAddress, fromName);
            mail.Subject = message.Subject;
            mail.Body = message.Body;
            mail.IsBodyHtml = message.IsHtml;

            foreach (var to in message.To)
                mail.To.Add(to);

            foreach (var cc in message.Cc)
                mail.CC.Add(cc);

            foreach (var bcc in message.Bcc)
                mail.Bcc.Add(bcc);

            if (message.ReplyTo is not null)
            {
                mail.ReplyToList.Add(
                    new MailAddressNet(message.ReplyTo)
                );
            }

            foreach (var attachment in message.Attachments)
            {
                var stream = new MemoryStream(attachment.Content);

                mail.Attachments.Add(
                    new AttachmentNet(
                        stream,
                        attachment.FileName,
                        attachment.ContentType
                    )
                );
            }

            using var client = new SmtpClientNet(config.Host, config.Port)
            {
                EnableSsl = config.Encryption == SmtpEncryption.Tls,
                Credentials = new NetworkCredential(
                    config.Username,
                    plainPassword
                )
            };

            await client.SendMailAsync(mail, ct);
        }
    }
}