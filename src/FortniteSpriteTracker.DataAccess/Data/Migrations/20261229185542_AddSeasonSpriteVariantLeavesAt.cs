using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FortniteSpriteTracker.DataAccess.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSeasonSpriteVariantLeavesAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // The earlier release-date migration has no discovery metadata. Repair fresh
            // databases without touching existing release dates, including on rollback.
            migrationBuilder.Sql("""
                ALTER TABLE "SeasonSpriteVariants"
                ADD COLUMN IF NOT EXISTS "ReleasedAt" timestamp with time zone;
                """);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "LeavesAt",
                table: "SeasonSpriteVariants",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_SeasonSpriteVariants_Availability",
                table: "SeasonSpriteVariants",
                sql: "\"LeavesAt\" > \"ReleasedAt\"");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_SeasonSpriteVariants_Availability",
                table: "SeasonSpriteVariants");

            migrationBuilder.DropColumn(
                name: "LeavesAt",
                table: "SeasonSpriteVariants");
        }
    }
}
