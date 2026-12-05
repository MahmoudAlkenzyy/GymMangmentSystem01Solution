using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymMangmentSystem01.Migrations
{
    /// <inheritdoc />
    public partial class RemoveDateOfJoin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateOfJoin",
                table: "Member");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "DateOfJoin",
                table: "Member",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));
        }
    }
}
