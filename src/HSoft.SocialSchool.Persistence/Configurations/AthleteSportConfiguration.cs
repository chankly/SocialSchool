using HSoft.SocialSchool.Domain.Entities.Athletes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HSoft.SocialSchool.Persistence.Configurations
{
    internal sealed class AthleteSportConfiguration : IEntityTypeConfiguration<AthleteSport>
    {
        public void Configure(EntityTypeBuilder<AthleteSport> builder)
        {
            builder.ToTable("AthleteSports");

            builder.HasKey(athleteSport => athleteSport.Id);
            builder.Property(athleteSport => athleteSport.Id).ValueGeneratedNever();
            builder.Property(athleteSport => athleteSport.IsActive).IsRequired();

            // La relación con Athlete se configura en AthleteConfiguration, desde el lado principal.
            builder.HasOne(athleteSport => athleteSport.Sport)
                .WithMany()
                .HasForeignKey(athleteSport => athleteSport.SportId)
                .OnDelete(DeleteBehavior.Restrict);

            // Una sola relación por deportista y deporte: el estado cambia, la fila no se duplica.
            builder.HasIndex(athleteSport => new { athleteSport.AthleteId, athleteSport.SportId })
                .IsUnique()
                .HasDatabaseName("IX_AthleteSports_AthleteId_SportId");

            // Las maniobras cuelgan de la relación para que no puedan existir sin el deporte que las cobija.
            builder.HasMany(athleteSport => athleteSport.DeclaredSkills)
                .WithOne()
                .HasForeignKey(athleteSkill => athleteSkill.AthleteSportId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
