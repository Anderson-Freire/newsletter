using System.Threading;
using System.Threading.Tasks;
using src.Modules.Entities.Newsletter.Smtp;
using src.Modules.ValueObjects;

namespace src.Services.Interfaces.Newsletter
{
    public interface IMailerService
    {
        // Usa a SmtpConfig ativa do banco
        Task SendAsync(MailMessage message, CancellationToken ct = default);

        // Usa uma SmtpConfig específica
        Task SendWithConfigAsync(MailMessage message, SmtpConfig config, CancellationToken ct = default);
    }
}