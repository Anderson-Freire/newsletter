using System;
using System.Collections.Generic;

namespace src.Modules.ViewModels.Newsletter.Mailing.Write
{
    public sealed class UpdateMailingListFormModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }

        public IReadOnlyList<EmailInput> Emails { get; set; } = [];
    }
}