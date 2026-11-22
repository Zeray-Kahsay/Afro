using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Afro.API.src.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PropertyTypeAndPurposeAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Remove old indexes before replacing the enum columns.
            migrationBuilder.DropIndex(
                name: "IX_Properties_Purpose",
                table: "Properties");

            migrationBuilder.DropIndex(
                name: "IX_Properties_Type",
                table: "Properties");


            // 2. Create PropertyPurposes table.
            migrationBuilder.CreateTable(
                name: "PropertyPurposes",
                columns: table => new
                {
                    Id = table.Column<Guid>(
                        type: "uniqueidentifier",
                        nullable: false),

                    Code = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false),

                    Name = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: false),

                    Description = table.Column<string>(
                        type: "nvarchar(500)",
                        maxLength: 500,
                        nullable: true),

                    IsActive = table.Column<bool>(
                        type: "bit",
                        nullable: false),

                    DisplayOrder = table.Column<int>(
                        type: "int",
                        nullable: false),

                    CreatedAtUtc = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: false),

                    UpdatedAtUtc = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyPurposes", x => x.Id);
                });


            // 3. Create PropertyTypes table.
            migrationBuilder.CreateTable(
                name: "PropertyTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(
                        type: "uniqueidentifier",
                        nullable: false),

                    Code = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false),

                    Name = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: false),

                    Description = table.Column<string>(
                        type: "nvarchar(500)",
                        maxLength: 500,
                        nullable: true),

                    IsActive = table.Column<bool>(
                        type: "bit",
                        nullable: false),

                    DisplayOrder = table.Column<int>(
                        type: "int",
                        nullable: false),

                    CreatedAtUtc = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: false),

                    UpdatedAtUtc = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyTypes", x => x.Id);
                });


            // 4. Insert PropertyPurpose seed records.
            migrationBuilder.InsertData(
                table: "PropertyPurposes",
                columns: new[]
                {
            "Id",
            "Code",
            "Name",
            "Description",
            "IsActive",
            "DisplayOrder",
            "CreatedAtUtc",
            "UpdatedAtUtc"
                },
                values: new object[,]
                {
            {
                new Guid("b1000000-0000-0000-0000-000000000001"),
                "RENT",
                "Rent",
                "Property available for rental.",
                true,
                1,
                new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            {
                new Guid("b1000000-0000-0000-0000-000000000002"),
                "SALE",
                "Sale",
                "Property available for purchase.",
                true,
                2,
                new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
                });


            // 5. Insert PropertyType seed records.
            migrationBuilder.InsertData(
                table: "PropertyTypes",
                columns: new[]
                {
            "Id",
            "Code",
            "Name",
            "Description",
            "IsActive",
            "DisplayOrder",
            "CreatedAtUtc",
            "UpdatedAtUtc"
                },
                values: new object[,]
                {
            {
                new Guid("a1000000-0000-0000-0000-000000000001"),
                "HOUSE",
                "House",
                "Standalone residential house.",
                true,
                1,
                new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            {
                new Guid("a1000000-0000-0000-0000-000000000002"),
                "APARTMENT",
                "Apartment",
                "Residential apartment unit.",
                true,
                2,
                new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            {
                new Guid("a1000000-0000-0000-0000-000000000003"),
                "GUEST_HOUSE",
                "Guest House",
                "Guest house or short-stay accommodation.",
                true,
                3,
                new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            {
                new Guid("a1000000-0000-0000-0000-000000000004"),
                "COMMERCIAL",
                "Commercial",
                "Commercial property for business purposes.",
                true,
                4,
                new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            {
                new Guid("a1000000-0000-0000-0000-000000000005"),
                "LAND",
                "Land",
                "Land available for sale or rent.",
                true,
                5,
                new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
                });


            // 6. Add nullable FK columns temporarily.
            migrationBuilder.AddColumn<Guid>(
                name: "PropertyPurposeId",
                table: "Properties",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PropertyTypeId",
                table: "Properties",
                type: "uniqueidentifier",
                nullable: true);


            // 7. Migrate existing enum values to configuration IDs.
            migrationBuilder.Sql(
                """
        UPDATE Properties
        SET PropertyPurposeId =
            CASE Purpose
                WHEN 1 THEN 'b1000000-0000-0000-0000-000000000001'
                WHEN 2 THEN 'b1000000-0000-0000-0000-000000000002'
            END;

        UPDATE Properties
        SET PropertyTypeId =
            CASE Type
                WHEN 1 THEN 'a1000000-0000-0000-0000-000000000001'
                WHEN 2 THEN 'a1000000-0000-0000-0000-000000000002'
                WHEN 3 THEN 'a1000000-0000-0000-0000-000000000003'
                WHEN 4 THEN 'a1000000-0000-0000-0000-000000000004'
                WHEN 5 THEN 'a1000000-0000-0000-0000-000000000005'
            END;
        """);


            // 8. Ensure all existing records were mapped.
            migrationBuilder.Sql(
                """
        IF EXISTS (
            SELECT 1
            FROM Properties
            WHERE PropertyPurposeId IS NULL
               OR PropertyTypeId IS NULL
        )
        BEGIN
            THROW 50001,
                'Property configuration migration failed: unmapped records exist.',
                1;
        END;
        """);


            // 9. Make the new FK columns required.
            migrationBuilder.AlterColumn<Guid>(
                name: "PropertyPurposeId",
                table: "Properties",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "PropertyTypeId",
                table: "Properties",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);


            // 10. Create indexes.
            migrationBuilder.CreateIndex(
                name: "IX_Properties_PropertyPurposeId",
                table: "Properties",
                column: "PropertyPurposeId");

            migrationBuilder.CreateIndex(
                name: "IX_Properties_PropertyTypeId",
                table: "Properties",
                column: "PropertyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyPurposes_Code",
                table: "PropertyPurposes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PropertyPurposes_IsActive_DisplayOrder",
                table: "PropertyPurposes",
                columns: new[] { "IsActive", "DisplayOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_PropertyTypes_Code",
                table: "PropertyTypes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PropertyTypes_IsActive_DisplayOrder",
                table: "PropertyTypes",
                columns: new[] { "IsActive", "DisplayOrder" });


            // 11. Create foreign keys.
            migrationBuilder.AddForeignKey(
                name: "FK_Properties_PropertyPurposes_PropertyPurposeId",
                table: "Properties",
                column: "PropertyPurposeId",
                principalTable: "PropertyPurposes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Properties_PropertyTypes_PropertyTypeId",
                table: "Properties",
                column: "PropertyTypeId",
                principalTable: "PropertyTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);


            // 12. Remove old enum columns only after successful migration.
            migrationBuilder.DropColumn(
                name: "Purpose",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Properties");
        }
        // protected override void Up(MigrationBuilder migrationBuilder)
        // {
        //     migrationBuilder.DropIndex(
        //         name: "IX_Properties_Purpose",
        //         table: "Properties");

        //     migrationBuilder.DropIndex(
        //         name: "IX_Properties_Type",
        //         table: "Properties");

        //     migrationBuilder.DropColumn(
        //         name: "Purpose",
        //         table: "Properties");

        //     migrationBuilder.DropColumn(
        //         name: "Type",
        //         table: "Properties");

        //     migrationBuilder.AddColumn<Guid>(
        //         name: "PropertyPurposeId",
        //         table: "Properties",
        //         type: "uniqueidentifier",
        //         nullable: false,
        //         defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        //     migrationBuilder.AddColumn<Guid>(
        //         name: "PropertyTypeId",
        //         table: "Properties",
        //         type: "uniqueidentifier",
        //         nullable: false,
        //         defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        //     migrationBuilder.CreateTable(
        //         name: "PropertyPurposes",
        //         columns: table => new
        //         {
        //             Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
        //             Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
        //             Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
        //             Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
        //             IsActive = table.Column<bool>(type: "bit", nullable: false),
        //             DisplayOrder = table.Column<int>(type: "int", nullable: false),
        //             CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
        //             UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
        //         },
        //         constraints: table =>
        //         {
        //             table.PrimaryKey("PK_PropertyPurposes", x => x.Id);
        //         });

        //     migrationBuilder.CreateTable(
        //         name: "PropertyTypes",
        //         columns: table => new
        //         {
        //             Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
        //             Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
        //             Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
        //             Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
        //             IsActive = table.Column<bool>(type: "bit", nullable: false),
        //             DisplayOrder = table.Column<int>(type: "int", nullable: false),
        //             CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
        //             UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
        //         },
        //         constraints: table =>
        //         {
        //             table.PrimaryKey("PK_PropertyTypes", x => x.Id);
        //         });

        //     migrationBuilder.InsertData(
        //         table: "PropertyPurposes",
        //         columns: new[] { "Id", "Code", "CreatedAtUtc", "Description", "DisplayOrder", "IsActive", "Name", "UpdatedAtUtc" },
        //         values: new object[,]
        //         {
        //             { new Guid("b1000000-0000-0000-0000-000000000001"), "RENT", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Property available for rental.", 1, true, "Rent", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
        //             { new Guid("b1000000-0000-0000-0000-000000000002"), "SALE", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Property available for purchase.", 2, true, "Sale", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
        //         });

        //     migrationBuilder.InsertData(
        //         table: "PropertyTypes",
        //         columns: new[] { "Id", "Code", "CreatedAtUtc", "Description", "DisplayOrder", "IsActive", "Name", "UpdatedAtUtc" },
        //         values: new object[,]
        //         {
        //             { new Guid("a1000000-0000-0000-0000-000000000001"), "HOUSE", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Standalone residential house.", 1, true, "House", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
        //             { new Guid("a1000000-0000-0000-0000-000000000002"), "APARTMENT", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Residential apartment unit.", 2, true, "Apartment", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
        //             { new Guid("a1000000-0000-0000-0000-000000000003"), "GUEST_HOUSE", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Guest house or short-stay accomodation.", 3, true, "Guest House", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
        //             { new Guid("a1000000-0000-0000-0000-000000000004"), "COMMERCIAL", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Commercial property for business purposes.", 4, true, "Commercial", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
        //             { new Guid("a1000000-0000-0000-0000-000000000005"), "LAND", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Land available for sale or rent.", 5, true, "Land", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
        //         });

        //     migrationBuilder.CreateIndex(
        //         name: "IX_Properties_PropertyPurposeId",
        //         table: "Properties",
        //         column: "PropertyPurposeId");

        //     migrationBuilder.CreateIndex(
        //         name: "IX_Properties_PropertyTypeId",
        //         table: "Properties",
        //         column: "PropertyTypeId");

        //     migrationBuilder.CreateIndex(
        //         name: "IX_PropertyPurposes_Code",
        //         table: "PropertyPurposes",
        //         column: "Code",
        //         unique: true);

        //     migrationBuilder.CreateIndex(
        //         name: "IX_PropertyPurposes_IsActive_DisplayOrder",
        //         table: "PropertyPurposes",
        //         columns: new[] { "IsActive", "DisplayOrder" });

        //     migrationBuilder.CreateIndex(
        //         name: "IX_PropertyTypes_Code",
        //         table: "PropertyTypes",
        //         column: "Code",
        //         unique: true);

        //     migrationBuilder.CreateIndex(
        //         name: "IX_PropertyTypes_IsActive_DisplayOrder",
        //         table: "PropertyTypes",
        //         columns: new[] { "IsActive", "DisplayOrder" });

        //     migrationBuilder.AddForeignKey(
        //         name: "FK_Properties_PropertyPurposes_PropertyPurposeId",
        //         table: "Properties",
        //         column: "PropertyPurposeId",
        //         principalTable: "PropertyPurposes",
        //         principalColumn: "Id",
        //         onDelete: ReferentialAction.Restrict);

        //     migrationBuilder.AddForeignKey(
        //         name: "FK_Properties_PropertyTypes_PropertyTypeId",
        //         table: "Properties",
        //         column: "PropertyTypeId",
        //         principalTable: "PropertyTypes",
        //         principalColumn: "Id",
        //         onDelete: ReferentialAction.Restrict);
        // }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Properties_PropertyPurposes_PropertyPurposeId",
                table: "Properties");

            migrationBuilder.DropForeignKey(
                name: "FK_Properties_PropertyTypes_PropertyTypeId",
                table: "Properties");

            migrationBuilder.DropTable(
                name: "PropertyPurposes");

            migrationBuilder.DropTable(
                name: "PropertyTypes");

            migrationBuilder.DropIndex(
                name: "IX_Properties_PropertyPurposeId",
                table: "Properties");

            migrationBuilder.DropIndex(
                name: "IX_Properties_PropertyTypeId",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "PropertyPurposeId",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "PropertyTypeId",
                table: "Properties");

            migrationBuilder.AddColumn<int>(
                name: "Purpose",
                table: "Properties",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "Properties",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Properties_Purpose",
                table: "Properties",
                column: "Purpose");

            migrationBuilder.CreateIndex(
                name: "IX_Properties_Type",
                table: "Properties",
                column: "Type");
        }
    }
}
