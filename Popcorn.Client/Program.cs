using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Popcorn.Client.HttpHandlers;
using Popcorn.Client.Services;

namespace Popcorn.Client
{
	public class Program
	{
		public static async Task Main(string[] args)
		{
			var builder = WebAssemblyHostBuilder.CreateDefault(args);
			builder.RootComponents.Add<App>("#app");
			builder.RootComponents.Add<HeadOutlet>("head::after");

			builder.Services.AddTransient<CookieDelegationHandler>();

			builder.Services.AddHttpClient("Api", options =>
			options.BaseAddress = new Uri("https://localhost:7177"))
				.AddHttpMessageHandler<CookieDelegationHandler>();

			builder.Services.AddAuthorizationCore();
			builder.Services.AddScoped<CookieAuthenticationStateProvider>();
			builder.Services.AddScoped<AuthenticationStateProvider>(provider => 
			provider.GetRequiredService<CookieAuthenticationStateProvider>());

			builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("Api"));

			await builder.Build().RunAsync();
		}
	}
}
