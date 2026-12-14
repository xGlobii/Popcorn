namespace Popcorn.Api.Models.DTOs
{
	public class CookieSessionDto
	{
		public string SessionId { get; set; } = string.Empty;
		public DateTime ValieDue { get; set; }
	}
}
