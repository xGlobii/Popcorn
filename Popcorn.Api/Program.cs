using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Popcorn.Api.Data;
using Popcorn.Api.Handlers;
using Popcorn.Api.Services;
using Scalar.AspNetCore;
using System.Net.Http.Headers;

namespace Popcorn.Api
{
	public class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			var corsPolicy = "PopcornApiPolicy";

			// Add services to the container.

			builder.Services.AddControllers();
			// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
			builder.Services.AddOpenApi();
			builder.Services.AddRouting(options => options.LowercaseUrls = true);

			builder.Services.AddHttpClient("TMDB", options =>
			{
				options.BaseAddress = new Uri("https://api.themoviedb.org/3/");
				options.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", builder.Configuration["TmdbApiKey"]);
			});

			builder.Services.AddScoped<ISearchService, TmdbSearchService>();
			builder.Services.AddScoped<IMoviesService, TmdbMoviesService>();
			builder.Services.AddScoped<ITvSeriesService, TmdbTvSeriesService>();
			builder.Services.AddScoped<IPeopleService, TmdbPeopleService>();
			builder.Services.AddScoped<IMainService, TmdbMainService>();
			builder.Services.AddScoped<IAuthService, AuthService>();
			builder.Services.AddScoped<IActivityService, ActivityService>();
			builder.Services.AddScoped<ILibraryService, LibraryService>();
			builder.Services.AddScoped<IProfileService, ProfileService>();

			builder.Services.AddAuthentication("session")
				.AddScheme<AuthenticationSchemeOptions, SessionAuthenticationHandler>("session", null)
				.AddCookie("External")
				.AddGoogle(options =>
				{
					options.ClientId = builder.Configuration["Authentication:Google:ClientId"] ?? throw new NotImplementedException("Google Client Id is not set");
					options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"] ?? throw new NotImplementedException("Google Secret is not set");
					options.ClaimActions.MapJsonKey("email_verified", "email_verified");
					options.SignInScheme = "External";
				});

			builder.Services.AddCors(options =>
			{
				options.AddPolicy(name: corsPolicy, policy =>
				{
					policy.WithOrigins("https://localhost:7224")
						.AllowAnyMethod()
						.AllowAnyHeader()
						.AllowCredentials();
				});
			});

			builder.Services.AddDbContext<AppDbContext>(options =>
			options.UseSqlServer(builder.Configuration["ConnectionStrings:DbConnectionString"]));

			var app = builder.Build();

			// Configure the HTTP request pipeline.
			if (app.Environment.IsDevelopment())
			{
				app.MapOpenApi();
				app.MapScalarApiReference();
			}

			app.UseHttpsRedirection();

			app.UseCors(corsPolicy);

			app.UseAuthentication();
			app.UseAuthorization();

			app.MapControllers();

			app.Run();
		}
	}
}
