using System;
using System.Collections.Generic;
using System.Text;

namespace TwitterClone.Application.Dtos.Role
{
    public class RoleDto
    {
        public required Guid Id { get; set; }
        public required string Name { get; set; }
        public List<string> Permissions { get; set; } = new List<string>();

        // False for SuperAdmin: only the configuration grants it.
        public bool Assignable { get; set; }
    }
}
