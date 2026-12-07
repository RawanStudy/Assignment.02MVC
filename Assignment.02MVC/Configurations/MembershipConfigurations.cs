using Assignment._02MVC.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assignment._02MVC.Configurations
{
    public class MembershipConfigurations : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.HasKey(x => x.id);
            builder.Property(x => x.CreateAt).HasDefaultValue("GetDate");
            builder.HasOne(ms => ms.Plan).WithMany(p => p.PlanSubscriptions).HasForeignKey(ms => ms.PlanId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(ms=>ms.Member).WithMany(m=>m.MembershipSubscriptions).HasForeignKey(ms=>ms.MemberId).OnDelete(DeleteBehavior.Restrict);
            builder.Ignore(x => x.Status);
        }
    }
}
