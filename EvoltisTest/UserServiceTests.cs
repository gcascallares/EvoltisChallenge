using Application.Services;
using Domain.Models;
using Evoltis.Application.Common.Interfaces;
using Evoltis.Application.Repositories.Interfaces;
using Moq;

namespace EvoltisTest
{
    public class UserServiceTests
    {
        private readonly Mock<IGenericRepository<User>> _userRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly UserService _userService;
        public UserServiceTests()
        {
            _userRepositoryMock = new Mock<IGenericRepository<User>>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _userService = new UserService(_userRepositoryMock.Object, _unitOfWorkMock.Object);
        }

        [Fact]
        public async Task GetById_ShouldReturnUser_WhenUserExists()
        {
            var user = new User { Id = 10, Name = "Test2", Email = "test2@test.com" };

            _userRepositoryMock.Setup(r => r.GetByIdAsync(10))
                               .ReturnsAsync(user);
            var result = await _userService.GetById(10);
            Assert.NotNull(result);
            Assert.Equal("Test2", result.Name);
        }

        [Fact]
        public async Task GetById_ShouldThrowException_WhenUserNotFound()
        {
            _userRepositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<int>(), null))
                               .ReturnsAsync((User)null);
            await Assert.ThrowsAsync<Application.Common.Exceptions.GetUserException>(
                async () => await _userService.GetById(99));
        }
    }
}
