using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Popcorn.Api.Services;
using Popcorn.Shared.Dto;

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
					SameSite = SameSiteMode.None
				};

				Response.Cookies.Append("session", result.SessionId, options);
				return Ok();
			}
			else
				return Unauthorized();
		}

		[Authorize]
		[HttpPost]
		[Route("logout")]
		public async Task<ActionResult> Logout()
		{
			var sessionId = ""; // Here will be sessionId from cookie

			var result = await _authService.Logout(sessionId);

			if (result)
				return Ok();
			else
				return BadRequest();
		}
	}
}
