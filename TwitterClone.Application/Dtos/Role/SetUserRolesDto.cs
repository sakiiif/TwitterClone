using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TwitterClone.Application.Dtos.Role
{
    public class SetUserRolesDto
    {
        // The complete list of roles. "User" is always added.
        [Required]
        public List<string> Roles { get; set; } = new List<string>();
    }
}
