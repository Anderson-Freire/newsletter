using src.Modules.Entities.Newsletter.Mailing;
using src.Modules.ViewModels.Newsletter.Mailing.Write;

namespace src.Modules.Mapper.Mailing
{
    public static class CreateMailingListMapper
    {
        public static MailingList MapToEntity(this CreateMailingListFormModel form)
        {
            return new MailingList
            {
                Name = form.Name,
                Description = form.Description,
                IsActive = form.IsActive,
            };
        }
    }
}