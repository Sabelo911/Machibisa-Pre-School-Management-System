using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Preschool.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FilterStudentGuardianUniqueIndexOnNotDeleted : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StudentGuardians_StudentId_GuardianId",
                table: "StudentGuardians");

            migrationBuilder.CreateIndex(
                name: "IX_StudentGuardians_StudentId_GuardianId",
                table: "StudentGuardians",
                columns: new[] { "StudentId", "GuardianId" },
                unique: true,
                filter: "[IsDeleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StudentGuardians_StudentId_GuardianId",
                table: "StudentGuardians");

            migrationBuilder.CreateIndex(
                name: "IX_StudentGuardians_StudentId_GuardianId",
                table: "StudentGuardians",
                columns: new[] { "StudentId", "GuardianId" },
                unique: true);
        }
    }
}
