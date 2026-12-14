using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using System.Net;
using Popcorn.Shared.Dto;
using System.Net.Http.Json;

namespace Popcorn.Client.Services
{
	public class CookieAuthenticationStateProvider : AuthenticationStateProvider
	{
		private readonly HttpClient _client;

		public CookieAuthenticationStateProvider(HttpClient client)
		{
			_client = client;
		}

		public override async Task<AuthenticationState> GetAuthenticationStateAsync()
		{

			var result = await _client.GetAsync("/api/v1/auth/me");

			if(result.StatusCode == HttpStatusCode.OK)
			{
				var dto = await result.Content.ReadFromJsonAsync<MeDto>();

				if(dto == null)
				{
					return new AuthenticationState(new ClaimsPrincipal());
				}

				var claims = new List<Claim>
				{
					new Claim(ClaimTypes.NameIdentifier, dto.UserId.ToString()),
					new Claim(ClaimTypes.Name, dto.Username)
				};

				return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity(claims, "Popcorn Authentication")));
			}

			return new AuthenticationState(new ClaimsPrincipal());
		}

		public void UpdateAuthState()
		{
			NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
		}
	}
}
