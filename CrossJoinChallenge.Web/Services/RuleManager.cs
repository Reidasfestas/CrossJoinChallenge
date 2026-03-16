namespace CrossJoinChallenge.Web.Services;

using CrossJoinChallenge.Web.Models;

public class RuleManager
{
    private readonly List<Rule> _rules = [];

    public void SetRequired(string className, string fieldName, Func<object, bool> condition, bool isRequired)
    {
        _rules.Add(new Rule
        {
            ClassName = className,
            FieldName = fieldName,
            Condition = condition,
            IsRequired = isRequired
        });
    }

    public List<Rule> GetRulesFor(string className)
    {
        return _rules.Where(r => r.ClassName == className).ToList();
    }

    public bool Validate(object obj)
    {
        var className = obj.GetType().Name;
        var rules = GetRulesFor(className);

        foreach (var rule in rules)
        {
            // If the condition is not met, skip the rule
            if (!rule.Condition(obj))
                continue;

            // Dynamicly get the property value of the object based on the rule's FieldName
            var propertyInfo = obj.GetType().GetProperty(rule.FieldName);
            if (propertyInfo == null)
            {
                throw new InvalidOperationException(
                    $"Property '{rule.FieldName}' does not exist on type '{obj.GetType().Name}'."
                );
            }
            
            // Get the value of the property
            var value = propertyInfo.GetValue(obj);

            // If the field is required and the value is null or empty, validation fails 
            if (rule.IsRequired && (value == null || string.IsNullOrWhiteSpace(value.ToString())))
            {
                return false;
            }
        }

        return true;
    }
}