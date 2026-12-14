using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Popcorn.Api.Services;
using Popcorn.Shared.Dto;
using System.Security.Claims;

namespace Popcorn.Api.Controllers
{
	[ApiController]
	[Route("api/v1/auth")]
	public class AuthController : ControllerBase
	{
		private readonly IAuthService _authService;

		public AuthController(IAuthService authService)
		{
			_authService = authService;
		}

		[HttpPost]
		[Route("register")]
		public async Task<ActionResult> Register([FromBody] RegisterDto dto)
		{
			var result = await _authService.Register(dto);

			if (result)
				return Ok();
			else
				return BadRequest();
		}

		[HttpPost]
		[Route("login")]
		public async Task<ActionResult<AuthTokensDto>> Login([FromBody] LoginDto dto)
		{
			var result = await _authService.Login(dto);

			if (result != null)
			{
				var options = new CookieOptions
				{
					Expires = result.ValieDue,
					HttpOnly = true,
					Secure = true,
					SameSite = SameSiteMode.Lax
				};

				Response.Cookies.Append("session", result.SessionId, options);
				return Ok();
			}
			else
				return Unauthorized();
		}

		[Authorize, HttpGet, Route("me")]
		public MeDto Me()
		{
			Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out Guid userId);

			var dto = new MeDto
			{
				UserId = userId,
				Username = User.FindFirstValue(ClaimTypes.Name) ?? ""
			};

			return dto;
		}

		[HttpPost]
		[Route("logout")]
		public async Task<ActionResult> Logout()
		{
			Request.Cookies.TryGetValue("session", out var sessionId);

			if (sessionId == null)
				return Ok();

			await _authService.Logout(sessionId);

			var options = new CookieOptions
			{
				SameSite = SameSiteMode.Lax,
				Secure = true,
				HttpOnly = true
			};

			Response.Cookies.Delete("session", options);

			return Ok();
		}
	}
}
