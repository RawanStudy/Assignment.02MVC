using Assignment._02MVC.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assignment._02MVC.Configurations
{
    public class TrainerConfiguration: GymUserConfiguratin<Trainer> , IEntityTypeConfiguration<Trainer>
    {
        public new void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(x => x.CreateAt).HasDefaultValue("GetDate").HasColumnName("HireDate");
            base.Configure(builder);
        }
    }
}
