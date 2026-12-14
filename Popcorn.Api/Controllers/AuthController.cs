using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Popcorn.Api.Data;
using Popcorn.Api.Models.Entities;
using Popcorn.Api.Services;
using Popcorn.Shared.Dto;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Popcorn.Api.Controllers
{
	[ApiController]
	[Route("api/v1/auth")]
	public class AuthController : ControllerBase
	{
		private readonly IAuthService _authService;
		private readonly AppDbContext _dbContext;

		public AuthController(IAuthService authService, AppDbContext dbContext)
		{
			_authService = authService;
			_dbContext = dbContext;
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
		public async Task<ActionResult> Login([FromBody] LoginDto dto)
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

		[HttpGet, Route("google")]
		public IActionResult Google()
		{
			return Challenge(new AuthenticationProperties { RedirectUri = "/api/v1/auth/google/callback" }, "Google");
		}

		[HttpGet, Route("google/callback")]
		public async Task<IActionResult> Callback()
		{
			var result = await HttpContext.AuthenticateAsync("External");

			if(result.Succeeded)
			{
				var googleId = result.Principal.FindFirstValue(ClaimTypes.NameIdentifier);
				var email = result.Principal.FindFirstValue(ClaimTypes.Email);
				var emailVerified = result.Principal.FindFirstValue("email_verified");

				if (email == null || emailVerified == null)
					return Redirect("https://localhost:7224/login");

				var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.GoogleId == googleId);

				if(user == null)
				{
					var isEmailRegistered = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);

					if(isEmailRegistered == null)
					{
						var baseName = email.Split('@').First();
						if (baseName.Length > 46)
							baseName = baseName.Substring(0, 46);

						if (baseName.Any(char.IsDigit) && !await _dbContext.Users.AnyAsync(u => u.Username == baseName))
						{
							user = new User
							{
								Email = email,
								GoogleId = googleId,
								Username = baseName
							};
						}	
						else
						{
							for (int i = 0; i < 6; i++)
							{
								var candidate = baseName + RandomNumberGenerator.GetInt32(1000, 10000);

								if (!await _dbContext.Users.AnyAsync(u => u.Username == candidate))
								{
									user = new User
									{
										Email = email,
										GoogleId = googleId,
										Username = candidate
									};
									break;
								}
							}
						}
					}
					else
					{
						if(emailVerified.ToLower() == "false")
						{
							return Redirect("https://localhost:7224/login");
						}
						else
						{
							isEmailRegistered.GoogleId = googleId;
							user = isEmailRegistered;
						}
					}
				}

				if(user == null)
					return Redirect("https://localhost:7224/login");

				var sessionId = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
				var validDue = DateTime.UtcNow.AddDays(7);

				_dbContext.UserSessions.Add(new UserSession
				{
					ValidDue = validDue,
					SessionIdHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sessionId))),
					User = user
				});

				await _dbContext.SaveChangesAsync();

				var options = new CookieOptions
				{
					Expires = validDue,
					HttpOnly = true,
					SameSite = SameSiteMode.Lax,
					Secure = true
				};

				Response.Cookies.Append("session", sessionId, options);

				await HttpContext.SignOutAsync("External");

				return Redirect("https://localhost:7224/");
			}

			return Redirect("https://localhost:7224/login");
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
