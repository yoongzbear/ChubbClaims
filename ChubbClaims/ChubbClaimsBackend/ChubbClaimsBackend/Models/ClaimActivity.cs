namespace ChubbClaimsBackend.Models;

public class ClaimActivity
{
    public int Id { get; set; }
    public int ClaimId { get; set; }
    public Claim Claim { get; set; } = null!;
    public int AuthorUserId { get; set; }
    public User Author { get; set; } = null!;
    public ActivityKind Kind { get; set; }
    public string Note { get; set; } = string.Empty;
    public ClaimStatus? ResultingStatus { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
