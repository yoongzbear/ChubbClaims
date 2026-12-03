namespace ChubbClaimsBackend.Models;

public enum ClaimType
{
    Vehicle = 0,
    Property = 1
}

public enum ClaimStatus
{
    Applied = 0,
    Reviewing = 1,
    Accepted = 2,
    Settled = 3,
    Rejected = 4
}

public enum UserRole
{
    Claimant = 0,
    Staff = 1,
    Manager = 2
}

public enum ActivityKind
{
    AdditionalInfo = 0,
    Assessment = 1,
    Decision = 2
}

/// <summary>
/// Outcome a staff member records while assessing a claim.
/// Reviewing keeps the claim open; Accepted means it can be settled.
/// </summary>
public enum AssessOutcome
{
    Reviewing = 1,
    Accepted = 2
}
