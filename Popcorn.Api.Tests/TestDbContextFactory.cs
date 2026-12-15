using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Popcorn.Api.Data;

namespace Popcorn.Api.Tests
{
	public static class TestDbContextFactory
	{
		public static AppDbContext CreateDbContext()
		{
			var connection = new SqliteConnection("DataSource=:memory:");
			connection.Open();

			var options = new DbContextOptionsBuilder<AppDbContext>()
				.UseSqlite(connection)
				.Options;

			var context = new AppDbContext(options);
			context.Database.EnsureCreated();

			return context;
		}
	}
}
