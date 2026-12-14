namespace Popcorn.Api.Models.Entities
{
	public class User
	{
		public Guid Id { get; set; }
		public string Username { get; set; } = string.Empty;
		public string Email { get; set; } = string.Empty;
		public string? HashedPassword { get; set; }
		public string? GoogleId { get; set; }
		public DateTime CreationTime { get; set; } = DateTime.UtcNow;
		public ICollection<UserSession> Sessions { get; set; } = new List<UserSession>();
		public ICollection<ActivityItem> Activities { get; set; } = new List<ActivityItem>();
	}
}
