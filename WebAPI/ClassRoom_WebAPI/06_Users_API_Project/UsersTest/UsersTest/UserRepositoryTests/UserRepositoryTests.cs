
using _06_dbset_users_API_Project.Repository;
using _06_Users_API_Project.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsersTest.UserRepositoryTests
{
    public class UserRepositoryTests
    {

        private readonly UserRepository _userRepository;
        private readonly AppDbContext _context;

        public UserRepositoryTests()

        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
            _context = new AppDbContext(options);
            _userRepository = new UserRepository(_context);


        }

        [Fact]
        public async Task GetUserAsync_Returns_WhenUserExists()

        {
            int userId = 10;
            var user = new User { UserId = userId };
            await _context.dbset_users.AddAsync(user);
            await _context.SaveChangesAsync();

            var result = await _userRepository.GetUserByIdAsync(userId);

            Assert.Equal(user, result);
        }

    }
}