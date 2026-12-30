using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwitterClone.Domain.Constants;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Infrastructure.Persistence.SeedData
{
    // Every seeded row lives here. To add a role later, append rows and add a migration.
    // Never change or reuse an existing ID.

    // Seed data must be deterministic: fixed IDs and a fixed CreatedAt.
    // Guid.NewGuid() or DateTime.UtcNow here makes foreign keys point at rows that don't exist and makes EF regenerate the seed in every migration.
    // Anonymous objects are used because BaseEntity.CreatedAt has a private set
    public static class SeedData
    {
        private static readonly DateTime SeedCreatedAt = new DateTime(2026, 12, 3, 0, 0, 0, DateTimeKind.Utc);

        // Roles
        public static readonly Guid AdminRoleId = new Guid("01ac9372-5b27-44ab-ade9-5ca2fbfc27fb");
        public static readonly Guid ModeratorRoleId = new Guid("ee1dbff5-d40c-42c2-af43-69d9ae4b4fba");
        public static readonly Guid UserRoleId = new Guid("93ae645f-3ab3-40c5-b070-260e1d9d42c0");
        public static readonly Guid SuperAdminRoleId = new Guid("0c714c45-7dc6-4472-a4e7-9febe5a9666b");

        // Permissions
        public static readonly Guid UsersReadPermissionId = new Guid("4dd45eab-bc59-4912-882d-cf075f6e71de");
        public static readonly Guid UsersDeletePermissionId = new Guid("4bbbee16-b686-4b7c-8e24-a3f4ca2d4a0f");
        public static readonly Guid RolesManagePermissionId = new Guid("c2410038-61d9-40cc-be04-4ff9d0afc0bd");

        public static object[] Roles()
        {
            return new object[]
            {
                new { Id = AdminRoleId, Name = RoleNames.Admin, CreatedAt = SeedCreatedAt, CreatedBy = Guid.Empty },
                new { Id = ModeratorRoleId, Name = RoleNames.Moderator, CreatedAt = SeedCreatedAt, CreatedBy = Guid.Empty },
                new { Id = UserRoleId, Name = RoleNames.User, CreatedAt = SeedCreatedAt, CreatedBy = Guid.Empty },
                new { Id = SuperAdminRoleId, Name = RoleNames.SuperAdmin, CreatedAt = SeedCreatedAt, CreatedBy = Guid.Empty },
            };
        }
        public static object[] Permissions()
        {
            return new object[]
            {
                new { Id = UsersReadPermissionId, Name = PermissionNames.UsersRead, CreatedAt = SeedCreatedAt, CreatedBy = Guid.Empty },
                new { Id = UsersDeletePermissionId, Name = PermissionNames.UsersDelete, CreatedAt = SeedCreatedAt, CreatedBy = Guid.Empty },
                new { Id = RolesManagePermissionId, Name = PermissionNames.RolesManage, CreatedAt = SeedCreatedAt, CreatedBy = Guid.Empty },
            };
        }
        public static object[] RolePermissions()
        {
            return new object[]
            {
                // Admin: everything
                new { Id = new Guid("f0511f7e-746e-4791-9a01-50793a9e30dd"), RoleId = AdminRoleId, PermissionId = UsersReadPermissionId, CreatedAt = SeedCreatedAt, CreatedBy = Guid.Empty },
                new { Id = new Guid("99d0ee71-242e-45ec-a1ac-ebea6f09d76a"), RoleId = AdminRoleId, PermissionId = UsersDeletePermissionId, CreatedAt = SeedCreatedAt, CreatedBy = Guid.Empty },
                new { Id = new Guid("60e4855b-209f-4fe9-8cad-9ccaeb9ccc37"), RoleId = AdminRoleId, PermissionId = RolesManagePermissionId, CreatedAt = SeedCreatedAt, CreatedBy = Guid.Empty },

                // Moderator: read and delete users
                new { Id = new Guid("02e31f6d-c36d-483a-9cff-3d6b7cf22896"), RoleId = ModeratorRoleId, PermissionId = UsersReadPermissionId, CreatedAt = SeedCreatedAt, CreatedBy = Guid.Empty },
                new { Id = new Guid("4d219a04-9bdc-4d63-800f-bbba32d5977f"), RoleId = ModeratorRoleId, PermissionId = UsersDeletePermissionId, CreatedAt = SeedCreatedAt, CreatedBy = Guid.Empty },
            };
        }
    }
}