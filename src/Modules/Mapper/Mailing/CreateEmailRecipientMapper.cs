using src.Modules.Entities.Newsletter.Mailing;
using src.Modules.ViewModels.Newsletter.Mailing.Write;

namespace src.Modules.Mapper.Mailing
{
    public static class CreateEmailRecipientMapper
    {
        public static EmailRecipient MapToEntity(this CreateEmailRecipientFormModel form)
        {
            return new EmailRecipient
            {
                Name = form.Name,
                Email = form.Email,
                IsActive = form.IsActive,
            };
        }
    }
}