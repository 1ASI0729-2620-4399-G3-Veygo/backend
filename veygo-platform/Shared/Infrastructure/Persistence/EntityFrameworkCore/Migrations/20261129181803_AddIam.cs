using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace Veygo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Migrations
{
    /// <inheritdoc />
    public partial class AddIam : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    full_name = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false),
                    email = table.Column<string>(type: "varchar(254)", maxLength: 254, nullable: false),
                    password_hash = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    role = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    phone = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    document_number = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    driver_license_number = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
                    driver_license_category = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true),
                    driver_license_issued_at = table.Column<DateTime>(type: "date", nullable: true),
                    driver_license_expires_at = table.Column<DateTime>(type: "date", nullable: true),
                    driver_license_verified = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    district = table.Column<string>(type: "varchar(60)", maxLength: 60, nullable: false),
                    owner_type = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
                    photo_url = table.Column<string>(type: "longtext", nullable: false),
                    identity_verified = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    rating = table.Column<double>(type: "double", nullable: false),
                    reviews_count = table.Column<int>(type: "int", nullable: false),
                    birth_date = table.Column<DateTime>(type: "date", nullable: true),
                    address = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    bio = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false),
                    password_updated_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    preferences_notifications = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    preferences_promotions = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    preferences_two_factor = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    preferences_dark_mode = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_users", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "i_x_users_email",
                table: "users",
                column: "email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
