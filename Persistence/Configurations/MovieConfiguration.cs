using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

public class MovieConfiguration : IEntityTypeConfiguration<Movie>
{
    public void Configure(EntityTypeBuilder<Movie> builder)
    {
        builder.ToTable("Movies");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Genre)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.ReleaseDate).IsRequired();
        builder.Property(x => x.Rating).IsRequired();

        builder.Property(x => x.Created)
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(x => x.LastModified)
            .HasDefaultValueSql("GETUTCDATE()");

        builder.HasIndex(x => x.Title);
    }
}
