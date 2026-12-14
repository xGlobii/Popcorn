using Popcorn.Api.Models.DTOs;
using Popcorn.Shared.Dto;

namespace Popcorn.Api.Services
{
	public interface IAuthService
	{
		public Task<bool> Register(RegisterDto dto);
		public Task<CookieSessionDto?> Login(LoginDto dto);
		public Task<bool> Logout(string sessionId);
	}
}
