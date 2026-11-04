using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Preschool.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddBirthCertificateAndIdNumberUniqueness : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BirthCertificateNumber",
                table: "Students",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "IdNumber",
                table: "Guardians",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateTable(
                name: "IdNumberChangeLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntityType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EntityId = table.Column<int>(type: "int", nullable: false),
                    OldValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NewValue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChangedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IdNumberChangeLogs", x => x.Id);
                });

            // Backfill existing students with unique placeholder cert numbers
            // so the unique index can be created without duplicates.
            migrationBuilder.Sql(@"
                WITH numbered AS (
                    SELECT Id, ROW_NUMBER() OVER (ORDER BY Id) AS rn
                    FROM Students
                    WHERE BirthCertificateNumber = ''
                )
                UPDATE s
                SET BirthCertificateNumber = 'LEGACY-' + RIGHT('0000' + CAST(n.rn AS varchar(4)), 4)
                FROM Students s
                INNER JOIN numbered n ON s.Id = n.Id;
            ");

            migrationBuilder.CreateIndex(
                name: "IX_Students_BirthCertificateNumber",
                table: "Students",
                column: "BirthCertificateNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Guardians_IdNumber",
                table: "Guardians",
                column: "IdNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IdNumberChangeLogs");

            migrationBuilder.DropIndex(
                name: "IX_Students_BirthCertificateNumber",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Guardians_IdNumber",
                table: "Guardians");

            migrationBuilder.DropColumn(
                name: "BirthCertificateNumber",
                table: "Students");

            migrationBuilder.AlterColumn<string>(
                name: "IdNumber",
                table: "Guardians",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);
        }
    }
}
