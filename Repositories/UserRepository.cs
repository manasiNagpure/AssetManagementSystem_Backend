using AssetManagementSystem.Contexts;
using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using log4net;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AssetManagementSystem.Repositories
{
    public class UserRepository : IRepository<string, User>
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(UserRepository));
        private readonly AssetManagementContext _context;
        public UserRepository(AssetManagementContext context)
        {
            _context = context;
        }

        public async Task<User> Add(User entity)
        {
            log.Info($"Adding user: {entity.Username}");
            _context.Users.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<User> Update(string key, User entity)
        {
            log.Info($"Updating user: {key}");
            var user = await _context.Users.FindAsync(key);
            if (user == null)
            {
                log.Warn($"User not found for update: {key}");
                return null;
            }
            _context.Entry(user).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User> Delete(string key)
        {
            log.Info($"Deleting user: {key}");
            var user = await _context.Users.FindAsync(key);
            if (user == null)
            {
                log.Warn($"User not found for delete: {key}");
                return null;
            }
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User> GetById(string key)
        {
            log.Info($"Getting user by id: {key}");
            return await _context.Users.FindAsync(key);
        }

        public async Task<IEnumerable<User>> GetAll()
        {
            log.Info("Getting all users");
            return await _context.Users.ToListAsync();
        }

        // 👇 ADDED: Pagination support!
        public async Task<IEnumerable<User>> GetPaged(int pageNumber, int pageSize)
        {
            log.Info($"Getting paged users: page={pageNumber}, size={pageSize}");
            return await _context.Users
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}
