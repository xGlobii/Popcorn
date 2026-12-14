using Microsoft.AspNetCore.Components.WebAssembly.Http;

namespace Popcorn.Client.HttpHandlers
{
	public class CookieDelegationHandler : DelegatingHandler
	{
		protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
			return await base.SendAsync(request, cancellationToken);
		}
	}
}
