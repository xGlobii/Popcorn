using Popcorn.Api.Data;
using Popcorn.Api.Models.Entities;
using Popcorn.Api.Services;
using Popcorn.Shared.Dto;

namespace Popcorn.Api.Tests
{
	public class AuthServiceTests
	{
		[Fact]
		public async Task Register_NewUser_ReturnTrue()
		{
			// Arrange
			AppDbContext dbContext = TestDbContextFactory.CreateDbContext();
			IAuthService service = new AuthService(dbContext);

			// Act
			var result = await service.Register(new RegisterDto
			{
				Email = "test@test.pl",
				Username = "testUsername",
				Password = "testpassword123",
				ConfirmPassword = "testpassword123"
			});

			// Assert
			Assert.True(result);
			Assert.Equal(1, dbContext.Users.Count());
		}

		[Fact]
		public async Task Register_SameEmail_ReturnFalse()
		{
			// Arrange
			AppDbContext dbContext = TestDbContextFactory.CreateDbContext();
			IAuthService service = new AuthService(dbContext);
			await service.Register(new RegisterDto
			{
				Email = "test@test.pl",
				Username = "testUsername",
				Password = "testpassword123",
				ConfirmPassword = "testpassword123"
			});

			// Act
			var result = await service.Register(new RegisterDto
			{
				Email = "test@test.pl",
				Username = "newTestUsername",
				Password = "testpassword123",
				ConfirmPassword = "testpassword123"
			});

			// Assert
			Assert.False(result);
			Assert.Equal(1, dbContext.Users.Count());
		}

		[Fact]
		public async Task Register_SameUsername_ReturnFalse()
		{
			// Arrange
			AppDbContext dbContext = TestDbContextFactory.CreateDbContext();
			IAuthService service = new AuthService(dbContext);
			await service.Register(new RegisterDto
			{
				Email = "test@test.pl",
				Username = "testUsername",
				Password = "testpassword123",
				ConfirmPassword = "testpassword123"
			});

			// Act
			var result = await service.Register(new RegisterDto
			{
				Email = "test1@test.pl",
				Username = "testUsername",
				Password = "testpassword123",
				ConfirmPassword = "testpassword123"
			});

			// Assert
			Assert.False(result);
			Assert.Equal(1, dbContext.Users.Count());
		}

		[Fact]
		public async Task Login_CorrectPassword_ReturnSession()
		{
			// Arrange
			AppDbContext dbContext = TestDbContextFactory.CreateDbContext();
			IAuthService service = new AuthService(dbContext);
			await service.Register(new RegisterDto
			{
				Email = "test@test.pl",
				Username = "testUsername",
				Password = "testpassword123",
				ConfirmPassword = "testpassword123"
			});

			// Act
			var result = await service.Login(new LoginDto
			{
				Email = "test@test.pl",
				Password = "testpassword123"
			});

			// Assert
			Assert.NotNull(result);
			Assert.Equal(1, dbContext.UserSessions.Count());
		}

		[Fact]
		public async Task Login_WrongPassword_ReturnNull()
		{
			// Arrange
			AppDbContext dbContext = TestDbContextFactory.CreateDbContext();
			IAuthService service = new AuthService(dbContext);
			await service.Register(new RegisterDto
			{
				Email = "test@test.pl",
				Username = "testUsername",
				Password = "testpassword123",
				ConfirmPassword = "testpassword123"
			});

			// Act
			var result = await service.Login(new LoginDto
			{
				Email = "test@test.pl",
				Password = "testpassword"
			});

			// Assert
			Assert.Null(result);
			Assert.Equal(0, dbContext.UserSessions.Count());
		}

		[Fact]
		public async Task Login_GoogleOnlyAccount_ReturnNull()
		{
			// Arrange
			AppDbContext dbContext = TestDbContextFactory.CreateDbContext();
			IAuthService service = new AuthService(dbContext);
			dbContext.Users.Add(new User
			{
				GoogleId = "123",
				Username = "test",
				Email = "testemail@test.pl"
			});
			await dbContext.SaveChangesAsync();

			// Act
			var result = await service.Login(new LoginDto
			{
				Email = "testemail@test.pl",
				Password = "testpassword"
			});

			// Assert
			Assert.Null(result);
			Assert.Equal(0, dbContext.UserSessions.Count());
		}

		[Fact]
		public async Task Logout_ExistingSession_RemoveSession()
		{
			// Arrange
			AppDbContext dbContext = TestDbContextFactory.CreateDbContext();
			IAuthService service = new AuthService(dbContext);
			await service.Register(new RegisterDto
			{
				Email = "test@test.pl",
				Username = "testUsername",
				Password = "testpassword123",
				ConfirmPassword = "testpassword123"
			});

			var result = await service.Login(new LoginDto
			{
				Email = "test@test.pl",
				Password = "testpassword123"
			});

			Assert.NotNull(result);

			// Act
			await service.Logout(result.SessionId);

			// Assert
			Assert.Equal(0, dbContext.UserSessions.Count());
		}

		[Fact]
		public async Task Logout_CalledTwice_DoesNotThrow()
		{
			// Arrange
			AppDbContext dbContext = TestDbContextFactory.CreateDbContext();
			IAuthService service = new AuthService(dbContext);
			await service.Register(new RegisterDto
			{
				Email = "test@test.pl",
				Username = "testUsername",
				Password = "testpassword123",
				ConfirmPassword = "testpassword123"
			});

			var result = await service.Login(new LoginDto
			{
				Email = "test@test.pl",
				Password = "testpassword123"
			});

			Assert.NotNull(result);
			await service.Logout(result.SessionId);

			// Act
			await service.Logout(result.SessionId);

			// Assert
			Assert.Equal(0, dbContext.UserSessions.Count());
		}

		[Fact]
		public async Task Logout_NonExistingSession_DoesNotThrow()
		{
			// Arrange
			AppDbContext dbContext = TestDbContextFactory.CreateDbContext();
			IAuthService service = new AuthService(dbContext);
			await service.Register(new RegisterDto
			{
				Email = "test@test.pl",
				Username = "testUsername",
				Password = "testpassword123",
				ConfirmPassword = "testpassword123"
			});

			var result = await service.Login(new LoginDto
			{
				Email = "test@test.pl",
				Password = "testpassword123"
			});

			Assert.NotNull(result);

			// Act
			await service.Logout("auiodhfg");

			// Assert
			Assert.Equal(1, dbContext.UserSessions.Count());
		}
	}
}
