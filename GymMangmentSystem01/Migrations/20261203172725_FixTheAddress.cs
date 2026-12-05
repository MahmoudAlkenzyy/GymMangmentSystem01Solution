using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymMangmentSystem01.Migrations
{
    /// <inheritdoc />
    public partial class FixTheAddress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address_CreatedAt",
                table: "Trainers");

            migrationBuilder.DropColumn(
                name: "Address_CreatedBy",
                table: "Trainers");

            migrationBuilder.DropColumn(
                name: "Address_Id",
                table: "Trainers");

            migrationBuilder.DropColumn(
                name: "Address_UpdatedAt",
                table: "Trainers");

            migrationBuilder.DropColumn(
                name: "Address_CreatedAt",
                table: "Member");

            migrationBuilder.DropColumn(
                name: "Address_CreatedBy",
                table: "Member");

            migrationBuilder.DropColumn(
                name: "Address_Id",
                table: "Member");

            migrationBuilder.DropColumn(
                name: "Address_UpdatedAt",
                table: "Member");

            migrationBuilder.RenameColumn(
                name: "Address_street",
                table: "Trainers",
                newName: "Address_Street");

            migrationBuilder.RenameColumn(
                name: "price",
                table: "Plans",
                newName: "Price");

            migrationBuilder.RenameColumn(
                name: "Address_street",
                table: "Member",
                newName: "Address_Street");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Address_Street",
                table: "Trainers",
                newName: "Address_street");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "Plans",
                newName: "price");

            migrationBuilder.RenameColumn(
                name: "Address_Street",
                table: "Member",
                newName: "Address_street");

            migrationBuilder.AddColumn<DateTime>(
                name: "Address_CreatedAt",
                table: "Trainers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Address_CreatedBy",
                table: "Trainers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Address_Id",
                table: "Trainers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "Address_UpdatedAt",
                table: "Trainers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Address_CreatedAt",
                table: "Member",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Address_CreatedBy",
                table: "Member",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Address_Id",
                table: "Member",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "Address_UpdatedAt",
                table: "Member",
                type: "datetime2",
                nullable: true);
        }
    }
}
