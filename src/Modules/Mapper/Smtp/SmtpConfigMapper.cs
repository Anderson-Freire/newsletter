using src.Modules.Entities.Newsletter.Smtp;
using src.Modules.ViewModels.Newsletter.SmtpConfig.Read;


namespace src.Modules.Mapper.Smtp
{
    public static class SmtpConfigMapper
    {
        public static SmtpConfigViewModel MapToViewModel(this SmtpConfig config)
        {
            return new SmtpConfigViewModel
            {
                Id = config.Id,
                Host = config.Host,
                Port = config.Port,
                Encryption = config.Encryption,
                Username = config.Username,
                FromName = config.FromName,
                FromAddress = config.Username,
                IsActive = config.IsActive,
                CreatedAt = config.CreatedAt,
                UpdatedAt = config.UpdatedAt
            };
        }
    }
}