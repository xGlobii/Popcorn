using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Popcorn.Api.Data;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;

namespace Popcorn.Api.Handlers
{
	public class SessionAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
	{
		private readonly AppDbContext _dbContext;

		public SessionAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder, AppDbContext dbContext)
			: base(options, logger, encoder)
		{
			_dbContext = dbContext;
		}

		protected async override Task<AuthenticateResult> HandleAuthenticateAsync()
		{
			var sessionId = Request.Cookies["session"];

			if (sessionId == null)
				return AuthenticateResult.NoResult();

			var session = await _dbContext.UserSessions
				.Include(us => us.User)
				.Where(us => us.SessionIdHash == Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sessionId))))
				.FirstOrDefaultAsync();

			if (session == null)
				return AuthenticateResult.Fail("Invalid session");

			if (session.ValidDue <= DateTime.UtcNow)
			{
				_dbContext.Remove(session);
				await _dbContext.SaveChangesAsync();
				return AuthenticateResult.Fail("The session has expired");
			}

			if (session.ValidDue <= DateTime.UtcNow.AddDays(2))
			{
				var validDue = DateTime.UtcNow.AddDays(7);

				session.ValidDue = validDue;
				await _dbContext.SaveChangesAsync();

				var options = new CookieOptions
				{
					Expires = validDue,
					HttpOnly = true,
					Secure = true,
					SameSite = SameSiteMode.Lax
				};

				Response.Cookies.Append("session", sessionId, options);
			}

			var claims = new List<Claim>
			{
				new Claim(ClaimTypes.Name, session.User!.Username),
				new Claim(ClaimTypes.NameIdentifier, session.User!.Id.ToString())
			};

			var identity = new ClaimsIdentity(claims, Scheme.Name);

			var claimsPrincipal = new ClaimsPrincipal(identity);

			var ticket = new AuthenticationTicket(claimsPrincipal, Scheme.Name);

			return AuthenticateResult.Success(ticket);
		}
	}
}
