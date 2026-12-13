using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddSpecialtyForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Los usuarios sin especialidad quedan con NULL (la llave foránea admite NULL)
            migrationBuilder.Sql("UPDATE \"Users\" SET \"Specialty\" = NULL WHERE TRIM(\"Specialty\") = '';");

            // Si algún técnico tuviera una especialidad que no está en el catálogo, se agrega al catálogo
            migrationBuilder.Sql(
                "INSERT INTO \"Specialties\" (\"Name\") " +
                "SELECT DISTINCT u.\"Specialty\" FROM \"Users\" u " +
                "WHERE u.\"Specialty\" IS NOT NULL " +
                "AND NOT EXISTS (SELECT 1 FROM \"Specialties\" s WHERE s.\"Name\" = u.\"Specialty\");");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Specialties_Name",
                table: "Specialties",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Specialty",
                table: "Users",
                column: "Specialty");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Specialties_Specialty",
                table: "Users",
                column: "Specialty",
                principalTable: "Specialties",
                principalColumn: "Name",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Specialties_Specialty",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_Specialty",
                table: "Users");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Specialties_Name",
                table: "Specialties");
        }
    }
}
