using Microsoft.EntityFrameworkCore;
using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;
using TwitterClone.Infrastructure.Persistence;

namespace TwitterClone.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        //private readonly List<User> _users = new List<User>();
        private readonly TwitterCloneDbContext _context;
        public UserRepository(TwitterCloneDbContext context)
        {
            _context = context;
        }

        public User AddUser(User user)
        {
            // _users.Add(user);
            _context.Users.Add(user);
            _context.SaveChanges();

            return user;
        }

        public bool DeleteUser(User user)
        {
            // return _users.Remove(user);
            var existingUser = _context.Users.SingleOrDefault(u => u.Id == user.Id);

            if (existingUser == null)
                return false;

            _context.Users.Remove(existingUser);
            _context.SaveChanges();

            return true;
        }

        // IMPORTANT: Lazy Loading & Eager Loading (we are using Eager Loading here)
        public User? GetUserByEmail(string email)
        {
            //return _users.SingleOrDefault(x => string.Equals(x.Email, email.Trim(), StringComparison.OrdinalIgnoreCase) );
            //var normalizedEmail = email.Trim().ToLower();

            // this is lazy loading, we need to use eager loading to load the roles and permissions
            /*return _context.Users.SingleOrDefault(
                x => x.Email.ToLower() == normalizedEmail
            );*/

            // this is eager loading, we need to use Include to load the roles and permissions
            var userQueryable = _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                        .ThenInclude(r => r.RolePermissions)
                            .ThenInclude(rp => rp.Permission)
                .Where(u => u.Email == email);

            var queryString = userQueryable.ToQueryString(); // for debugging, to see the generated SQL query

            return userQueryable.SingleOrDefault();
        }

        public User? GetUserById(Guid id)
        {
            //return _users.SingleOrDefault(x => x.Id == id);
            //return _context.Users.SingleOrDefault(u => u.Id == id);

            var userQueryable = _context.Users
                 .Include(u => u.UserRoles)
                     .ThenInclude(ur => ur.Role)
                         .ThenInclude(r => r.RolePermissions)
                             .ThenInclude(rp => rp.Permission)
                 .Where(u => u.Id == id);

            var queryString = userQueryable.ToQueryString();

            return userQueryable.SingleOrDefault();
        }

        public List<User> GetUsers()
        {
            //return _users.ToList();
            return _context.Users.ToList();
        }

        public User UpdateUser(User user) // replace fully
        {
            //_users.RemoveAll(x => x.Id == user.Id);
            //_users.Add(user)
            _context.Users.Update(user);
            _context.SaveChanges();
            return user;
        }
        public void AddUserRole(UserRole userRole)
        {
            _context.UserRoles.Add(userRole);
            _context.SaveChanges();
        }

        public void RemoveUserRole(UserRole userRole)
        {
            _context.UserRoles.Remove(userRole);
            _context.SaveChanges();
        }

    }
}
