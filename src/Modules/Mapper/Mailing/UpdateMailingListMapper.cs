
using src.Modules.Entities.Newsletter.Mailing;
using src.Modules.ViewModels.Newsletter.Mailing.Write;

namespace src.Modules.Mapper.Mailing
{
    public static class UpdateMailingListMapper
    {
        public static void MapToEntity(
            this MailingList entity,
            UpdateMailingListFormModel form)
        {
            if(!string.IsNullOrWhiteSpace(form.Name))
            entity.Name = form.Name;

            if(!string.IsNullOrWhiteSpace(form.Description))
            entity.Description = form.Description;

            entity.IsActive = form.IsActive;
            entity.Touch();
        }
    }
}