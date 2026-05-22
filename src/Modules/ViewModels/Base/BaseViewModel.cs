using System;

namespace src.Modules.ViewModels.Base
{
    public abstract class BaseViewModel
    {
        public Guid Id { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime UpdatedAt { get; init; }
    }
}