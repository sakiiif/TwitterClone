using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TwitterClone.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSuperAdminRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "ModifiedAt", "ModifiedBy", "Name" },
                values: new object[] { new Guid("0c714c45-7dc6-4472-a4e7-9febe5a9666b"), new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "SuperAdmin" });

            // 1. Every existing user gets the "User" role (SeedData.UserRoleId).
            migrationBuilder.Sql("""
                    INSERT INTO "UserRoles" ("UserId", "RoleId", "Id", "AssignedAt", "CreatedAt", "CreatedBy")
                    SELECT u."Id", '93ae645f-3ab3-40c5-b070-260e1d9d42c0', gen_random_uuid(), now(), now(), '00000000-0000-0000-0000-000000000000'
                    FROM "Users" u
                    WHERE NOT EXISTS (
                        SELECT 1 FROM "UserRoles" ur
                        WHERE ur."UserId" = u."Id" AND ur."RoleId" = '93ae645f-3ab3-40c5-b070-260e1d9d42c0');
                    """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("0c714c45-7dc6-4472-a4e7-9febe5a9666b"));
        }
    }
}
