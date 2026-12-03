namespace ChubbClaimsBackend.Models;

public class Claim
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public ClaimType ClaimType { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public ClaimStatus Status { get; set; }
    public DateOnly IncidentDate { get; set; }
    public DateTimeOffset SubmittedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public int? AssignedStaffId { get; set; }
    public User? AssignedStaff { get; set; }

    public ICollection<ClaimActivity> Activities { get; set; } = new List<ClaimActivity>();
}
