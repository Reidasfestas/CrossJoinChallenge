namespace CrossJoinChallenge.Web.Controllers;

using Microsoft.AspNetCore.Mvc;
using CrossJoinChallenge.Web.Models;

public class CompanyController : Controller
{
    private static List<Company> companies = new();

    public IActionResult Index()
    {
        return View(companies);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Company company)
    {
        if (!ModelState.IsValid)
            return View(company);

        companies.Add(company);

        return RedirectToAction("Index");
    }

    public IActionResult Edit(Guid id)
    {
        var company = companies.First(x => x.CompanyID == id);
        return View(company);
    }

    [HttpPost]
    public IActionResult Edit(Company company)
    {
        var existing = companies.First(x => x.CompanyID == company.CompanyID);

        existing.Address = company.Address;
        existing.Country = company.Country;
        existing.NIF = company.NIF;

        return RedirectToAction("Index");
    }
}