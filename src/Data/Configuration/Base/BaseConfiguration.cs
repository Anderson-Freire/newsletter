using src.Modules.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace src.Data.Configuration.Base
{
    public abstract class BaseEntityConfiguration<T> : IEntityTypeConfiguration<T>
        where T : BaseEntity
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.CreatedAt)
            .HasColumnType("timestamp")
            .IsRequired();

            builder.Property(e => e.UpdatedAt)
            .HasColumnType("timestamp")
            .IsRequired();
        }
    }
}