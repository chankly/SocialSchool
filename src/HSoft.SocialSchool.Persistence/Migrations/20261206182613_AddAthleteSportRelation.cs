using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HSoft.SocialSchool.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAthleteSportRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // La tabla implícita se aparta para poder crear la nueva sin chocar con los nombres de sus claves
            // foráneas, que en MySQL son únicos por esquema.
            migrationBuilder.Sql("RENAME TABLE `AthleteSports` TO `AthleteSportsOld`;");

            // MySQL exige DROP FOREIGN KEY para las claves foráneas; el proveedor genera DROP CONSTRAINT, que
            // solo vale para las restricciones de comprobación.
            migrationBuilder.Sql(
                "ALTER TABLE `AthleteSportsOld` DROP FOREIGN KEY `FK_AthleteSports_Athletes_AthleteId`;");

            migrationBuilder.Sql(
                "ALTER TABLE `AthleteSportsOld` DROP FOREIGN KEY `FK_AthleteSports_Sports_SportId`;");

            migrationBuilder.CreateTable(
                name: "AthleteSports",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    AthleteId = table.Column<Guid>(type: "char(36)", nullable: false),
                    SportId = table.Column<Guid>(type: "char(36)", nullable: false),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AthleteSports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AthleteSports_Athletes_AthleteId",
                        column: x => x.AthleteId,
                        principalTable: "Athletes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AthleteSports_Sports_SportId",
                        column: x => x.SportId,
                        principalTable: "Sports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            // Los deportes que se practicaban hasta ahora siguen practicándose.
            migrationBuilder.Sql(
                "INSERT INTO `AthleteSports` (`Id`, `AthleteId`, `SportId`, `IsActive`) " +
                "SELECT UUID(), `AthleteId`, `SportId`, 1 FROM `AthleteSportsOld`;");

            migrationBuilder.CreateIndex(
                name: "IX_AthleteSports_AthleteId_SportId",
                table: "AthleteSports",
                columns: new[] { "AthleteId", "SportId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AthleteSports_SportId",
                table: "AthleteSports",
                column: "SportId");

            migrationBuilder.DropTable(
                name: "AthleteSportsOld");

            // Las maniobras pasan a colgar de la relación de deporte, que se resuelve por deportista y deporte.
            migrationBuilder.AddColumn<Guid>(
                name: "AthleteSportId",
                table: "AthleteSkills",
                type: "char(36)",
                nullable: true);

            migrationBuilder.Sql(
                "UPDATE `AthleteSkills` AS `athleteSkill` " +
                "INNER JOIN `Skills` AS `skill` ON `skill`.`Id` = `athleteSkill`.`SkillId` " +
                "INNER JOIN `AthleteSports` AS `relation` " +
                "ON `relation`.`AthleteId` = `athleteSkill`.`AthleteId` AND `relation`.`SportId` = `skill`.`SportId` " +
                "SET `athleteSkill`.`AthleteSportId` = `relation`.`Id`;");

            migrationBuilder.Sql(
                "ALTER TABLE `AthleteSkills` DROP FOREIGN KEY `FK_AthleteSkills_Athletes_AthleteId`;");

            migrationBuilder.DropIndex(
                name: "IX_AthleteSkills_AthleteId_SkillId",
                table: "AthleteSkills");

            migrationBuilder.DropColumn(
                name: "AthleteId",
                table: "AthleteSkills");

            // Falla si queda alguna maniobra sin relación de deporte: es una inconsistencia que hay que ver,
            // no un hueco que se rellene en silencio.
            migrationBuilder.AlterColumn<Guid>(
                name: "AthleteSportId",
                table: "AthleteSkills",
                type: "char(36)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "char(36)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AthleteSkills_AthleteSportId_SkillId",
                table: "AthleteSkills",
                columns: new[] { "AthleteSportId", "SkillId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AthleteSkills_AthleteSports_AthleteSportId",
                table: "AthleteSkills",
                column: "AthleteSportId",
                principalTable: "AthleteSports",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "ALTER TABLE `AthleteSkills` DROP FOREIGN KEY `FK_AthleteSkills_AthleteSports_AthleteSportId`;");

            migrationBuilder.DropIndex(
                name: "IX_AthleteSkills_AthleteSportId_SkillId",
                table: "AthleteSkills");

            migrationBuilder.AddColumn<Guid>(
                name: "AthleteId",
                table: "AthleteSkills",
                type: "char(36)",
                nullable: true);

            migrationBuilder.Sql(
                "UPDATE `AthleteSkills` AS `athleteSkill` " +
                "INNER JOIN `AthleteSports` AS `relation` ON `relation`.`Id` = `athleteSkill`.`AthleteSportId` " +
                "SET `athleteSkill`.`AthleteId` = `relation`.`AthleteId`;");

            migrationBuilder.DropColumn(
                name: "AthleteSportId",
                table: "AthleteSkills");

            migrationBuilder.AlterColumn<Guid>(
                name: "AthleteId",
                table: "AthleteSkills",
                type: "char(36)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "char(36)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AthleteSkills_AthleteId_SkillId",
                table: "AthleteSkills",
                columns: new[] { "AthleteId", "SkillId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AthleteSkills_Athletes_AthleteId",
                table: "AthleteSkills",
                column: "AthleteId",
                principalTable: "Athletes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            // La vuelta atrás reconstruye el muchos-a-muchos implícito: las relaciones inactivas y las
            // maniobras de esos deportes se pierden.
            migrationBuilder.Sql("RENAME TABLE `AthleteSports` TO `AthleteSportsRelation`;");

            migrationBuilder.Sql(
                "ALTER TABLE `AthleteSportsRelation` DROP FOREIGN KEY `FK_AthleteSports_Athletes_AthleteId`;");

            migrationBuilder.Sql(
                "ALTER TABLE `AthleteSportsRelation` DROP FOREIGN KEY `FK_AthleteSports_Sports_SportId`;");

            migrationBuilder.CreateTable(
                name: "AthleteSports",
                columns: table => new
                {
                    AthleteId = table.Column<Guid>(type: "char(36)", nullable: false),
                    SportId = table.Column<Guid>(type: "char(36)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AthleteSports", x => new { x.AthleteId, x.SportId });
                    table.ForeignKey(
                        name: "FK_AthleteSports_Athletes_AthleteId",
                        column: x => x.AthleteId,
                        principalTable: "Athletes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AthleteSports_Sports_SportId",
                        column: x => x.SportId,
                        principalTable: "Sports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.Sql(
                "INSERT INTO `AthleteSports` (`AthleteId`, `SportId`) " +
                "SELECT `AthleteId`, `SportId` FROM `AthleteSportsRelation` WHERE `IsActive` = 1;");

            migrationBuilder.CreateIndex(
                name: "IX_AthleteSports_SportId",
                table: "AthleteSports",
                column: "SportId");

            migrationBuilder.DropTable(
                name: "AthleteSportsRelation");
        }
    }
}
