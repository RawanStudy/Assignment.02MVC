using Assignment._02MVC.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assignment._02MVC.Configurations
{
    public class MemberConfiguration : GymUserConfiguratin<Member>, IEntityTypeConfiguration<Member>
    {
        public new void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(x => x.CreateAt).HasDefaultValue("GetDate").HasColumnName("JoinDate");
            base.Configure(builder);
        }
    }
}
