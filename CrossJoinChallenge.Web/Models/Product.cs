namespace CrossJoinChallenge.Web.Models;

public class Product
{
    public Guid ProductID { get; set; } = Guid.NewGuid();
    public Product? DependentProduct { get; set; }
    public ProductType ProductType { get; set; }
}