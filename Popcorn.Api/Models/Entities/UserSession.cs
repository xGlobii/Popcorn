namespace Popcorn.Api.Models.Entities
{
	public class UserSession
	{
		public int Id { get; set; }
		public string SessionIdHash { get; set; } = string.Empty;
		public DateTime ValidDue { get; set; } = DateTime.UtcNow;
		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
		public Guid UserId { get; set; }
		public User? User { get; set; }
	}
}
