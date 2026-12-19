using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HSoft.SocialSchool.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedSkillsCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Skills",
                columns: new[] { "Id", "IsActive", "Name", "SportId" },
                values: new object[,]
                {
                    { new Guid("e0000000-0000-4000-8000-000000000001"), true, "Drop in", new Guid("a1b2c3d4-0001-4000-8000-000000000001") },
                    { new Guid("e0000000-0000-4000-8000-000000000002"), true, "Ollie", new Guid("a1b2c3d4-0001-4000-8000-000000000001") },
                    { new Guid("e0000000-0000-4000-8000-000000000003"), true, "Kickflip", new Guid("a1b2c3d4-0001-4000-8000-000000000001") },
                    { new Guid("e0000000-0000-4000-8000-000000000004"), true, "Manual", new Guid("a1b2c3d4-0001-4000-8000-000000000001") },
                    { new Guid("e0000000-0000-4000-8000-000000000005"), true, "Grind 50-50", new Guid("a1b2c3d4-0001-4000-8000-000000000001") },
                    { new Guid("e0000000-0000-4000-8000-000000000006"), true, "Take off", new Guid("a1b2c3d4-0002-4000-8000-000000000002") },
                    { new Guid("e0000000-0000-4000-8000-000000000007"), true, "Bottom turn", new Guid("a1b2c3d4-0002-4000-8000-000000000002") },
                    { new Guid("e0000000-0000-4000-8000-000000000008"), true, "Cutback", new Guid("a1b2c3d4-0002-4000-8000-000000000002") },
                    { new Guid("e0000000-0000-4000-8000-000000000009"), true, "Aerial", new Guid("a1b2c3d4-0002-4000-8000-000000000002") },
                    { new Guid("e0000000-0000-4000-8000-000000000010"), true, "Tube ride", new Guid("a1b2c3d4-0002-4000-8000-000000000002") },
                    { new Guid("e0000000-0000-4000-8000-000000000011"), true, "Ollie", new Guid("a1b2c3d4-0003-4000-8000-000000000003") },
                    { new Guid("e0000000-0000-4000-8000-000000000012"), true, "Tail grab", new Guid("a1b2c3d4-0003-4000-8000-000000000003") },
                    { new Guid("e0000000-0000-4000-8000-000000000013"), true, "Boardslide", new Guid("a1b2c3d4-0003-4000-8000-000000000003") },
                    { new Guid("e0000000-0000-4000-8000-000000000014"), true, "Powder turn", new Guid("a1b2c3d4-0003-4000-8000-000000000003") },
                    { new Guid("e0000000-0000-4000-8000-000000000015"), true, "Giro de 360", new Guid("a1b2c3d4-0003-4000-8000-000000000003") },
                    { new Guid("e0000000-0000-4000-8000-000000000016"), true, "Bunny hop", new Guid("a1b2c3d4-0004-4000-8000-000000000004") },
                    { new Guid("e0000000-0000-4000-8000-000000000017"), true, "Manual", new Guid("a1b2c3d4-0004-4000-8000-000000000004") },
                    { new Guid("e0000000-0000-4000-8000-000000000018"), true, "Barspin", new Guid("a1b2c3d4-0004-4000-8000-000000000004") },
                    { new Guid("e0000000-0000-4000-8000-000000000019"), true, "Tabletop", new Guid("a1b2c3d4-0004-4000-8000-000000000004") },
                    { new Guid("e0000000-0000-4000-8000-000000000020"), true, "Salto de 180", new Guid("a1b2c3d4-0004-4000-8000-000000000004") },
                    { new Guid("e0000000-0000-4000-8000-000000000021"), true, "Precision jump", new Guid("a1b2c3d4-0005-4000-8000-000000000005") },
                    { new Guid("e0000000-0000-4000-8000-000000000022"), true, "Cat leap", new Guid("a1b2c3d4-0005-4000-8000-000000000005") },
                    { new Guid("e0000000-0000-4000-8000-000000000023"), true, "Wall run", new Guid("a1b2c3d4-0005-4000-8000-000000000005") },
                    { new Guid("e0000000-0000-4000-8000-000000000024"), true, "Vault", new Guid("a1b2c3d4-0005-4000-8000-000000000005") },
                    { new Guid("e0000000-0000-4000-8000-000000000025"), true, "Dash", new Guid("a1b2c3d4-0005-4000-8000-000000000005") },
                    { new Guid("e0000000-0000-4000-8000-000000000026"), true, "Aseguramiento", new Guid("a1b2c3d4-0006-4000-8000-000000000006") },
                    { new Guid("e0000000-0000-4000-8000-000000000027"), true, "Bloque", new Guid("a1b2c3d4-0006-4000-8000-000000000006") },
                    { new Guid("e0000000-0000-4000-8000-000000000028"), true, "Rappel", new Guid("a1b2c3d4-0006-4000-8000-000000000006") },
                    { new Guid("e0000000-0000-4000-8000-000000000029"), true, "Travesía", new Guid("a1b2c3d4-0006-4000-8000-000000000006") },
                    { new Guid("e0000000-0000-4000-8000-000000000030"), true, "Nose grab", new Guid("a1b2c3d4-0003-4000-8000-000000000003") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000006"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000007"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000008"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000009"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000010"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000011"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000012"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000013"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000014"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000015"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000016"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000017"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000018"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000019"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000020"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000021"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000022"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000023"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000024"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000025"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000026"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000027"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000028"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000029"));

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: new Guid("e0000000-0000-4000-8000-000000000030"));
        }
    }
}
