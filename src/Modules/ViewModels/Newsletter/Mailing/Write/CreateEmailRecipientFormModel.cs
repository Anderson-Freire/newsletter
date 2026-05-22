using System;
using System.Collections.Generic;

namespace src.Modules.ViewModels.Newsletter.Mailing.Write
{
    public sealed class CreateEmailRecipientFormModel
    {
        public string Name { get; set; }
        public string Email { get; set; }

        public bool IsActive { get; set; }

        public IReadOnlyList<string> MailingListIds { get; set; } = [];
    }
}