using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using TwitterClone.API.Attributes;
using TwitterClone.API.Extensions;
using TwitterClone.Application.Dtos.Role;
using TwitterClone.Application.Dtos.User;
using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Constants;
using TwitterClone.Domain.Entities;

namespace TwitterClone.API.Controllers
{
    // api/Users
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IUserService _userService;
        public UsersController(IConfiguration configuration, IUserService userService )
        {
            _configuration = configuration;
            _userService = userService;// DI injection
        }

        // GET /api/Users
        [HttpGet]
        [ProducesResponseType(typeof(List<UserDto>), StatusCodes.Status200OK)]
        public IActionResult GetUsers()
        {
            return Ok( _userService.GetUsers() );
        }

        // GET /api/Users/{id}
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetUserById([FromRoute] Guid id)
        {
            var user = _userService.GetUserById(id);
            if(user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        // POST /api/Users
        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult CreateUser([FromBody] CreateUserDto createUserDto )
        {
            var createdUser = _userService.CreateUser(createUserDto);
            if( createdUser == null)
            {
                // Input is already validated by [ApiController], so the only failure left is a taken email.
                return Conflict($"A user with email '{createUserDto.Email}' already exists.");
            }

            //return Ok(createdUser);
            return CreatedAtAction(nameof(GetUserById), new { id = createdUser.Id }, createdUser);
        }

        // PATCH /api/Users/{id}/phoneNumber
        [HttpPatch("{id}/phoneNumber")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult UpdateUserPhoneNumber([FromRoute] Guid id, [FromBody, Required, Phone] string phoneNumber)
        {
            var user = _userService.UpdateUserPhoneNumber(id, phoneNumber);
            if( user == null )
            {
                return NotFound();
            }
            
            return Ok(user);

        }

        // PUT /api/Users/{id}
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult UpdateUser([FromRoute] Guid id, [FromBody] UpdateUserDto updateUserDto)
        {
            if (id != User.GetUserId()) return Forbid();

            return UpdateMe(updateUserDto);

        }

        // DELETE /api/Users/{id}
        [HttpDelete("{id}")]
        [HasPermission(PermissionNames.UsersDelete)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteUser([FromRoute] Guid id)
        {
            var isDeleted = _userService.DeleteUser(id);
            if(isDeleted == false)
            {
                return NotFound();
            }

            return NoContent();

        }

        // GET /api/users/me
        [HttpGet("me")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetMe()
        {
            var user = _userService.GetUserById(User.GetUserId()); // User is a ClaimsPrincipal, and GetUserId() is an extension method to get the user id from the claims.
            return user is null ? NotFound() : Ok(user);
        }

        // PUT /api/users/me
        [HttpPut("me")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult UpdateMe([FromBody] UpdateUserDto updateUserDto)
        {
            var user = _userService.UpdateUser(User.GetUserId(), updateUserDto);
            return user is null ? NotFound() : Ok(user);
        }

        // PUT /api/users/{id}/roles   body: { "roles": ["Moderator"] }
        [HttpPut("{id}/roles")]
        [HasPermission(PermissionNames.RolesManage)]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult SetRoles([FromRoute] Guid id, [FromBody] SetUserRolesDto setUserRolesDto)
        {
            var result = _userService.SetRoles(
                User.GetUserId(),
                User.IsInRole(RoleNames.SuperAdmin),
                id,
                setUserRolesDto.Roles
            );

            return result.Status switch
            {
                SetRolesStatus.Ok => Ok(result.User),
                SetRolesStatus.NotFound => NotFound(),
                SetRolesStatus.InvalidRole => BadRequest(new { field = "roles", message = result.Error }),
                _ => StatusCode(StatusCodes.Status403Forbidden, new { field = "roles", message = result.Error }),
            };
        }

    }
}
