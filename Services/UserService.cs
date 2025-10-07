using Microsoft.EntityFrameworkCore;
using RBACService.Data;
using RBACService.Models;
using System.Security.Claims;

namespace RBACService.Services
{
    /// <summary>
    /// Implements the business logic for retrieving users based on roles.
    /// </summary>
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UserDto>> GetUsersAsync(ClaimsPrincipal principal)
        {
            if (principal == null)
            {
                return Enumerable.Empty<UserDto>();
            }

            // Extract role, ID, and department from the user's claims.
            var userRole = principal.FindFirstValue(ClaimTypes.Role);
            var userIdStr = principal.FindFirstValue(ClaimTypes.NameIdentifier);
            var userDepartment = principal.FindFirstValue("Department");

            if (string.IsNullOrEmpty(userRole) || !int.TryParse(userIdStr, out var userId) || string.IsNullOrEmpty(userDepartment))
            {
                return Enumerable.Empty<UserDto>(); // Not enough info, return empty
            }

            IQueryable<User> query = _context.Users.AsNoTracking();

            // Apply filtering logic based on the user's role.
            switch (userRole)
            {
                case nameof(Role.Admin):
                    // Admin can see everyone. No filter needed.
                    break;

                case nameof(Role.Manager):
                    // Manager can see users in their own department.
                    query = query.Where(u => u.Department == userDepartment);
                    break;

                case nameof(Role.Employee):
                    // Employee can only see their own record.
                    query = query.Where(u => u.Id == userId);
                    break;

                default:
                    // If role is unknown, return an empty list.
                    return Enumerable.Empty<UserDto>();
            }

            // Project the results to UserDto and execute the query.
            return await query
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    Role = u.Role.ToString(),
                    Department = u.Department
                })
                .ToListAsync();
        }

        public Task<IEnumerable<UserDto>> GetUsersAsync()
        {
            throw new NotImplementedException();
        }

    }
}
