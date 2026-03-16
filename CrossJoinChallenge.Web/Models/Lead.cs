namespace CrossJoinChallenge.Web.Models;

public class Lead
{
    public Guid LeadID { get; set; } = Guid.NewGuid();

    public Company Company { get; set; }

    public string Country => Company.Country;

    public BusinessType BusinessType { get; set; }

    public Status Status { get; set; } = Status.Draft;
}