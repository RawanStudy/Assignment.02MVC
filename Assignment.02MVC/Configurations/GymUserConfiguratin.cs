using Assignment._02MVC.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assignment._02MVC.Configurations
{
    public class GymUserConfiguratin<T> : IEntityTypeConfiguration <T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name).HasColumnType("Varchar").HasMaxLength(50);
            builder.Property(x => x.Phone).HasColumnType("Varchar").HasMaxLength(11);
            builder.HasIndex(x=>x.Email).IsUnique();
            builder.HasIndex(x => x.Phone).IsUnique();
            builder.ToTable(x => 
            {
                x.HasCheckConstraint("Email_Formatecheck", "Email like '_@_%_%'");
                x.HasCheckConstraint("Phone_Formatecheck", "Len(Phone)=11 and Phone like '010% or Phone like 011%  or Phone like 012%'");

            });
            builder.ComplexProperty(x => x.Address);
        }
    }
}
