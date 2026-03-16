namespace CrossJoinChallenge.Web.Models;

public class Company
{
    public Guid CompanyID { get; set; } = Guid.NewGuid();
    public int NIF { get; set; }

    public string Address { get; set; }

    public string Country { get; set; } 

    public Status Status { get; set; } = Status.Draft;

    public string Stakeholeder { get; set; }    

    public int Contact { get; set; }
}