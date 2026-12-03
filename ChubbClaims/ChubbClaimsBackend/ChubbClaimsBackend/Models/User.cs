namespace ChubbClaimsBackend.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public UserRole Role { get; set; }

    public ICollection<Claim> Claims { get; set; } = new List<Claim>();
    public ICollection<Claim> AssignedClaims { get; set; } = new List<Claim>();
}
