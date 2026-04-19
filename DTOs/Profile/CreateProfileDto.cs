namespace PortfolioWebAPI.DTOs.Profile
{
    public class CreateProfileDto
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;

        public string Email { get; set; } = null!;
        public string Bio { get; set; } = null!;
    }
}
