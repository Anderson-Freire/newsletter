using src.Modules.Entities.Newsletter.Smtp;
using src.Modules.ValueObjects;
using src.Modules.ViewModels.Newsletter.SmtpConfig.Write;

namespace src.Modules.Mapper.Smtp
{
    public static class UpdateSmtpConfigMapper
    {
        public static void MapToEntity(
            this SmtpConfig entity,
            UpdateSmtpConfigFormModel form,
            EncryptedPassword encryptedPassword)
        {
            if (!string.IsNullOrWhiteSpace(form.Host))
                entity.Host = form.Host;

            if (form.Port > 0)
                entity.Port = form.Port;

            entity.Encryption = form.Encryption;

            if (!string.IsNullOrWhiteSpace(form.Username))
            {
                entity.Username = form.Username;
                entity.FromAddress = form.Username;
            }

            if (encryptedPassword is not null)
                entity.Password = encryptedPassword;

            if (!string.IsNullOrWhiteSpace(form.FromName))
                entity.FromName = form.FromName;

            entity.IsActive = form.IsActive;
            entity.Touch();
        }
    }
}