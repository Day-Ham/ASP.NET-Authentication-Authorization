using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JWTAuthDotNet9.Migrations.DonationDb
{
    /// <inheritdoc />
    public partial class SyncUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserId",
                table: "DonationRecords");

            migrationBuilder.AddColumn<string>(
                name: "BloodType",
                table: "DonationRecords",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NameOfStaff",
                table: "DonationRecords",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BloodType",
                table: "DonationRecords");

            migrationBuilder.DropColumn(
                name: "NameOfStaff",
                table: "DonationRecords");

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "DonationRecords",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }
    }
}
