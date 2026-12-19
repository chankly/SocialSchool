using HSoft.SocialSchool.Domain.Entities.Athletes;
using HSoft.SocialSchool.Domain.Entities.Sports;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HSoft.SocialSchool.Persistence.Configurations
{
    internal sealed class AthleteSkillConfiguration : IEntityTypeConfiguration<AthleteSkill>
    {
        public void Configure(EntityTypeBuilder<AthleteSkill> builder)
        {
            builder.ToTable("AthleteSkills");

            builder.HasKey(athleteSkill => athleteSkill.Id);
            builder.Property(athleteSkill => athleteSkill.Id).ValueGeneratedNever();

            // La relación con el deporte se configura en AthleteSportConfiguration, desde el lado principal;
            // aquí solo queda la dependencia del catálogo de maniobras.
            builder.HasOne(athleteSkill => athleteSkill.Skill)
                .WithMany()
                .HasForeignKey(athleteSkill => athleteSkill.SkillId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(athleteSkill => new { athleteSkill.AthleteSportId, athleteSkill.SkillId })
                .IsUnique()
                .HasDatabaseName("IX_AthleteSkills_AthleteSportId_SkillId");
        }
    }
}
