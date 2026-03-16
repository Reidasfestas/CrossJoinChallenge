using System.ComponentModel.DataAnnotations;

namespace CrossJoinChallenge.Web.Models;

public class Rule
{
    public string ClassName { get; set; }

    public string FieldName { get; set; }

    public Func<object, bool> Condition { get; set; }

    public bool IsRequired { get; set; }
}