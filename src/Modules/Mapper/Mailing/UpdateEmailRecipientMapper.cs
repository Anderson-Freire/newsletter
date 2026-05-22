
using src.Modules.Entities.Newsletter.Mailing;
using src.Modules.ViewModels.Newsletter.Mailing.Write;

namespace src.Modules.Mapper.Mailing
{
    public static class UpdateEmailRecipientMapper
    {
        public static void MapToEntity(
            this EmailRecipient entity,
            UpdateEmailRecipientFormModel form)
        {
            if(!string.IsNullOrWhiteSpace(form.Name))
                entity.Name = form.Name;

            if(!string.IsNullOrWhiteSpace(form.Email))
                entity.Email = form.Email;

            entity.IsActive = form.IsActive;
            entity.Touch(); 
        }
    }
}