using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TwitterClone.API.Attributes;
using TwitterClone.Application.Dtos.Role;
using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Constants;

namespace TwitterClone.API.Controllers
{
    // api/roles
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RolesController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RolesController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        // GET /api/roles
        [HttpGet]
        [HasPermission(PermissionNames.RolesManage)]
        [ProducesResponseType(typeof(List<RoleDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public IActionResult GetRoles()
        {
            return Ok(_roleService.GetRoles());
        }
    }
}
