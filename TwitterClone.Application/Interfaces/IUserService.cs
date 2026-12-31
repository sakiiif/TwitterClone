using System;
using System.Collections.Generic;
using System.Text;
using TwitterClone.Application.Dtos.Role;
using TwitterClone.Application.Dtos.User;

namespace TwitterClone.Application.Interfaces
{
    public interface IUserService
    {
        UserDto? CreateUser(CreateUserDto createUserDto);
        UserDto? GetUserById(Guid id);
        UserDto? UpdateUser(Guid id, UpdateUserDto updateUserDto);
        UserDto? UpdateUserPhoneNumber(Guid id, string phoneNumber);
        bool DeleteUser(Guid id);
        List<UserDto> GetUsers();
        SetRolesResult SetRoles(Guid actorId, bool actorIsSuperAdmin, Guid userId, List<string> roleNames);
    }
}
