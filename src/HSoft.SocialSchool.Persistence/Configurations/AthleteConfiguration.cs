using HSoft.SocialSchool.Domain.Entities.Athletes;
using HSoft.SocialSchool.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HSoft.SocialSchool.Persistence.Configurations
{
    internal sealed class AthleteConfiguration : IEntityTypeConfiguration<Athlete>
    {
        public void Configure(EntityTypeBuilder<Athlete> builder)
        {
            builder.ToTable("Athletes");

            builder.HasKey(athlete => athlete.Id);
            builder.Property(athlete => athlete.Id).ValueGeneratedNever();

            builder.Property(athlete => athlete.FirstName).IsRequired().HasMaxLength(200);
            builder.Property(athlete => athlete.LastName).IsRequired().HasMaxLength(200);
            builder.Property(athlete => athlete.Country).HasMaxLength(100);
            builder.Property(athlete => athlete.City).HasMaxLength(100);
            builder.Property(athlete => athlete.ProfilePictureUrl).HasMaxLength(2048);
            builder.Property(athlete => athlete.Biography).HasMaxLength(1000);
            builder.Property(e => e.DateOfBirth)
                    .HasConversion(
                        v => v.ToDateTime(TimeOnly.MinValue), // DateOnly -> DateTime (para guardar)
                        v => DateOnly.FromDateTime(v)         // DateTime -> DateOnly (para leer)
                    )
                    .HasColumnType("date");

            // El perfil comparte la clave primaria con su cuenta, de modo que no puede existir sin ella.
            builder.HasOne<User>()
                .WithOne()
                .HasForeignKey<Athlete>(athlete => athlete.Id)
                .OnDelete(DeleteBehavior.Cascade);

            // Son proyecciones de solo lectura sobre las relaciones, no navegaciones: sin esto, EF inventa una
            // relación con Sport y otra con AthleteSkill que no existen en el modelo.
            builder.Ignore(athlete => athlete.PracticedSports);
            builder.Ignore(athlete => athlete.DeclaredSkills);

            // Se declara desde el lado principal para que EF use el backing field de la colección. La relación
            // conserva las maniobras cuando el deporte deja de practicarse, así que no se mapea el deporte
            // como muchos-a-muchos.
            builder.HasMany(athlete => athlete.PracticedSportRelations)
                .WithOne()
                .HasForeignKey(athleteSport => athleteSport.AthleteId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
