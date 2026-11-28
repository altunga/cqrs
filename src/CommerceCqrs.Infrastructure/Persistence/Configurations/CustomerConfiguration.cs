using CommerceCqrs.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CommerceCqrs.Infrastructure.Persistence.Configurations;

public sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(c => c.LastName).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Email).HasMaxLength(256).IsRequired();
        builder.Property(c => c.PhoneNumber).HasMaxLength(40).IsRequired();
        builder.Property(c => c.Tier).HasConversion<string>().HasMaxLength(20);

        builder.Ignore(c => c.FullName);

        builder.OwnsOne(c => c.ShippingAddress, addr =>
        {
            addr.Property(a => a.Street).HasColumnName("ShippingStreet").HasMaxLength(200).IsRequired();
            addr.Property(a => a.City).HasColumnName("ShippingCity").HasMaxLength(100).IsRequired();
            addr.Property(a => a.State).HasColumnName("ShippingState").HasMaxLength(100).IsRequired();
            addr.Property(a => a.PostalCode).HasColumnName("ShippingPostalCode").HasMaxLength(20).IsRequired();
            addr.Property(a => a.Country).HasColumnName("ShippingCountry").HasMaxLength(100).IsRequired();
        });

        builder.HasIndex(c => c.Email).IsUnique();
        builder.HasIndex(c => c.Tier);

        builder.HasQueryFilter(c => !c.IsDeleted);
    }
}
