using Assignment._02MVC.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assignment._02MVC.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(x => x.CreateAt).HasDefaultValue("GetDate");
            builder.ToTable(x =>
            {
                x.HasCheckConstraint("DurationDays_Check", "DurationDays between 1 and 365");

            });
        }
    }
}
