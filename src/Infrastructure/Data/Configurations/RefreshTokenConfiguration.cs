using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductsApi.Domain.Entities;

namespace ProductsApi.Infrastructure.Data.Configurations
{
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.ToTable("RefreshToken");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Token)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(r => r.UserId)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(r => r.CreatedByIp)
                .HasMaxLength(100);

            builder.Property(r => r.RevokedByIp)
                .HasMaxLength(100);

            builder.Property(r => r.ReplacedByToken)
                .HasMaxLength(500);
        }
    }
}
