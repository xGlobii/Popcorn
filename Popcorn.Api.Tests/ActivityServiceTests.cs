using Popcorn.Api.Data;
using Popcorn.Api.Models.Entities;
using Popcorn.Api.Services;
using Popcorn.Shared.Dto;
using Popcorn.Shared.Enums;

namespace Popcorn.Api.Tests
{
	public class ActivityServiceTests
	{
		[Fact]
		public async Task UpsertAsync_NewItem_AddsActivity()
		{
			// Arrange
			AppDbContext dbContext = TestDbContextFactory.CreateDbContext();
			IActivityService service = new ActivityService(dbContext);

			var user = new User
			{
				Email = "test@test.pl",
				Username = "test"
			};

			dbContext.Users.Add(user);
			await dbContext.SaveChangesAsync();

			// Act
			var result = await service.UpsertAsync(new ActivityDto
			{
				Title = "Test",
				MediaType = "movie",
				PosterPath = "",
				Status = ActivityStatus.ToWatch,
				TmdbId = 1
			}, user.Id);

			// Assert
			Assert.True(result);
			Assert.Equal(1, dbContext.Activities.Count());
			Assert.Equal(1, dbContext.MediaItem.Count());
		}

		[Fact]
		public async Task UpsertAsync_ExistingItem_ChangeStatus()
		{
			// Arrange
			AppDbContext dbContext = TestDbContextFactory.CreateDbContext();
			IActivityService service = new ActivityService(dbContext);

			var user = new User
			{
				Email = "test@test.pl",
				Username = "test"
			};

			dbContext.Users.Add(user);
			await dbContext.SaveChangesAsync();

			await service.UpsertAsync(new ActivityDto
			{
				Title = "Test",
				MediaType = "movie",
				PosterPath = "",
				Status = ActivityStatus.ToWatch,
				TmdbId = 1
			}, user.Id);


			// Act
			var result = await service.UpsertAsync(new ActivityDto
			{
				Title = "Test",
				MediaType = "movie",
				PosterPath = "",
				Status = ActivityStatus.Watched,
				TmdbId = 1
			}, user.Id);

			// Assert
			Assert.True(result);
			Assert.Equal(1, dbContext.Activities.Count());
			Assert.Equal(Status.Watched, dbContext.Activities.First().Status);
			Assert.Equal(1, dbContext.MediaItem.Count());
		}

		[Fact]
		public async Task DeleteAsync_NonExistingItem_ReturnFalse()
		{
			// Arrange
			AppDbContext dbContext = TestDbContextFactory.CreateDbContext();
			IActivityService service = new ActivityService(dbContext);

			var user = new User
			{
				Email = "test@test.pl",
				Username = "test"
			};

			dbContext.Users.Add(user);
			await dbContext.SaveChangesAsync();

			// Act
			var result = await service.DeleteAsync("movie", 1, user.Id);

			// Assert
			Assert.False(result);
			Assert.Equal(0, dbContext.Activities.Count());
			Assert.Equal(0, dbContext.MediaItem.Count());
		}

		[Fact]
		public async Task DeleteAsync_ExistingItem_ReturnTrue()
		{
			// Arrange
			AppDbContext dbContext = TestDbContextFactory.CreateDbContext();
			IActivityService service = new ActivityService(dbContext);

			var user = new User
			{
				Email = "test@test.pl",
				Username = "test"
			};

			dbContext.Users.Add(user);
			await dbContext.SaveChangesAsync();

			await service.UpsertAsync(new ActivityDto
			{
				Title = "Test",
				MediaType = "movie",
				PosterPath = "",
				Status = ActivityStatus.ToWatch,
				TmdbId = 1
			}, user.Id);


			// Act
			var result = await service.DeleteAsync("movie", 1, user.Id);

			// Assert
			Assert.True(result);
			Assert.Equal(0, dbContext.Activities.Count());
			Assert.Equal(1, dbContext.MediaItem.Count());
		}
	}
}
