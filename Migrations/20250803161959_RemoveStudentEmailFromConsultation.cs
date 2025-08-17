using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Witsehub.Migrations
{
    /// <inheritdoc />
    public partial class RemoveStudentEmailFromConsultation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StudentEmail",
                table: "Consultations");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StudentEmail",
                table: "Consultations",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}

