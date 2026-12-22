using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CodeAssessment.Database.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Stk");

            migrationBuilder.CreateTable(
                name: "Products",
                schema: "Stk",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Price = table.Column<decimal>(type: "numeric", nullable: true),
                    Stock = table.Column<int>(type: "integer", nullable: false),
                    AllowNegativeStock = table.Column<bool>(type: "boolean", nullable: false),
                    CreateDateUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastUpdateUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Products",
                schema: "Stk",
                columns:
                [
                    "Id",
                    "Description",
                    "Price",
                    "Stock",
                    "AllowNegativeStock",
                    "CreateDateUtc",
                    "LastUpdateUtc"
                ],
                values: new object[,]
                {
                    { 100000, "Lens Cleaning Kit", 24.90m, 45, false, new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc) },
                    { 100001, "AntiFOG Lens Wipes - Pack 30", 8.50m, 120, false, new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc) },
                    { 100002, "DuraVision Platinum UV Lens", 89.90m, 32, false, new DateTime(2026, 12, 2, 11, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 2, 11, 0, 0, DateTimeKind.Utc) },
                    { 100003, "SmartLife Progressive Lens", 245.00m, 18, false, new DateTime(2026, 12, 2, 11, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 2, 11, 0, 0, DateTimeKind.Utc) },
                    { 100004, "PhotoFusion X Single Vision Lens", 135.50m, 25, false, new DateTime(2026, 12, 3, 9, 30, 0, DateTimeKind.Utc), new DateTime(2026, 12, 3, 9, 30, 0, DateTimeKind.Utc) },
                    { 100005, "Terra ED 8x42 Binoculars", 499.00m, 7, false, new DateTime(2026, 12, 3, 9, 30, 0, DateTimeKind.Utc), new DateTime(2026, 12, 3, 9, 30, 0, DateTimeKind.Utc) },
                    { 100006, "Victory SF 10x42 Binoculars", 2450.00m, 3, false, new DateTime(2026, 12, 4, 14, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 4, 14, 0, 0, DateTimeKind.Utc) },
                    { 100007, "Conquest V6 3-18x50 Rifle Scope", 1850.00m, 5, false, new DateTime(2026, 12, 4, 14, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 4, 14, 0, 0, DateTimeKind.Utc) },
                    { 100008, "Milvus 50mm f/1.4 Camera Lens", 1199.00m, 4, false, new DateTime(2026, 12, 5, 10, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 5, 10, 0, 0, DateTimeKind.Utc) },
                    { 100009, "Otus ML 85mm f/1.4 Camera Lens", 2499.00m, 2, false, new DateTime(2026, 12, 5, 10, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 5, 10, 0, 0, DateTimeKind.Utc) },
                    { 100010, "Stemi 305 Stereo Microscope", 1750.00m, 6, false, new DateTime(2026, 12, 6, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 6, 12, 0, 0, DateTimeKind.Utc) },
                    { 100011, "Primo Star Microscope", 3200.00m, 2, false, new DateTime(2026, 12, 6, 12, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 6, 12, 0, 0, DateTimeKind.Utc) },
                    { 100012, "Axio Lab.A1 Microscope", 4850.00m, 1, false, new DateTime(2026, 12, 7, 15, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 7, 15, 0, 0, DateTimeKind.Utc) },
                    { 100013, "Digital Inspection Camera", 675.00m, 9, true, new DateTime(2026, 12, 8, 8, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 8, 8, 0, 0, DateTimeKind.Utc) },
                    { 100014, "Optical Calibration Target", 310.00m, 14, false, new DateTime(2026, 12, 8, 8, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 8, 8, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.Sql("ALTER TABLE \"Stk\".\"Products\" ALTER COLUMN \"Id\" RESTART WITH 100015;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products",
                schema: "Stk");
        }
    }
}
