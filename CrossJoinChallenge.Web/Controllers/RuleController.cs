namespace CrossJoinChallenge.Web.Controllers;

using Microsoft.AspNetCore.Mvc;
using CrossJoinChallenge.Web.Models;
using CrossJoinChallenge.Web.Services;

public class RuleController : Controller
{
    private readonly RuleManager _ruleManager;

    public RuleController(RuleManager ruleManager)
    {
        _ruleManager = ruleManager;
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Rule rule)
    {
        _ruleManager.SetRequired(
            rule.ClassName,
            rule.FieldName,
            rule.Condition,
            rule.IsRequired
        );

        return RedirectToAction("Index");
    }
}