using System;
using System.Collections.Generic;
using System.Text;
using TwitterClone.Application.Dtos.Role;

namespace TwitterClone.Application.Interfaces
{
    public interface IRoleService
    {
        List<RoleDto> GetRoles();
    }
}
