using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ToDoListTask.Migrations;

/// <inheritdoc />
public partial class _20261224233328_add_file_column : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "File",
            table: "Tasks",
            type: "nvarchar(max)",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "File",
            table: "Tasks");
    }
}
