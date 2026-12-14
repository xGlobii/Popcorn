using BC = BCrypt.Net.BCrypt;
using Popcorn.Api.Data;
using Popcorn.Api.Models.Entities;
using Popcorn.Shared.Dto;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Security.Cryptography;
using Popcorn.Api.Models.DTOs;

namespace Popcorn.Api.Services
{
	public class AuthService : IAuthService
	{
		private readonly AppDbContext _dbContext;

		public AuthService(AppDbContext dbContext)
		{
			_dbContext = dbContext;
		}

		public async Task<bool> Register(RegisterDto dto)
		{
			if (await _dbContext.Users.AnyAsync(u => u.Username == dto.Username))
				return false;

			if (await _dbContext.Users.AnyAsync(u => u.Email == dto.Email))
				return false;

			string passwordHash = BC.HashPassword(dto.Password);

			try
			{
				await _dbContext.AddAsync(new User
				{
					Email = dto.Email,
					HashedPassword = passwordHash,
					Username = dto.Username
				});

				await _dbContext.SaveChangesAsync();
				return true;

			}
			catch (Exception)
			{
				return false;
			}
		}

		public async Task<CookieSessionDto?> Login(LoginDto dto)
		{
			var user = await _dbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == dto.Email);

			if (user == null)
				return null;

			if (user.HashedPassword == null)
				return null;

			if (BC.Verify(dto.Password, user.HashedPassword))
			{
				var sessionId = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

				try
				{
					var validDue = DateTime.UtcNow.AddDays(7);

					_dbContext.UserSessions.Add(new UserSession
					{
						SessionIdHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sessionId))),
						UserId = user.Id,
						ValidDue = validDue
					});

					await _dbContext.SaveChangesAsync();

					return new CookieSessionDto
					{
						SessionId = sessionId,
						ValieDue = validDue
					};
				}
				catch (Exception)
				{
					return null;
				}
			}

			return null;
		}
		public async Task Logout(string sessionId)
		{
			var session = await _dbContext.UserSessions.FirstOrDefaultAsync(us => us.SessionIdHash == Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sessionId))));

			if (session == null)
				return;

			_dbContext.Remove(session);
			await _dbContext.SaveChangesAsync();
		}
	}
}
