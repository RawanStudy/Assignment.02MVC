using Assignment._02MVC.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Assignment._02MVC.Configurations
{
    public class SessionConfigurations : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(X => X.CreateAt).HasDefaultValue("GETDATE()");
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("Session_CapacityConstrain", "Capacity Between 1 and 25");
                t.HasCheckConstraint("Session_StartEndCheck", "EndDate>StartDate");

            });
            builder.HasOne(s => s.trainer).WithMany(x => x.Sessions).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
