namespace CrossJoinChallenge.Web.Models;

public class Proposal
{
    public Guid ProposalID { get; set; } = Guid.NewGuid();

    public Lead Lead { get; set; }

    public List<Product> Products { get; set; } = new List<Product>();

    public decimal ProductionCost { get; set; }

    public int MonthlyProducedProducts { get; set; }

    public decimal ExpectedMonthlyProfit { get; set; }

    public Status Status { get; set; } = Status.Draft;
}