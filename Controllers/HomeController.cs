using Microsoft.AspNetCore.Mvc;

namespace COMP2139.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
    public IActionResult About() => View();

    [HttpGet]
    public IActionResult GeneralSearch(string? searchString, string? searchType)
    {
        if (string.IsNullOrWhiteSpace(searchString))
            return RedirectToAction(nameof(Index));

        var term = searchString.Trim();
        return searchType switch
        {
            "Projects" when term.Contains('/') || term.Contains('%') =>
                RedirectToAction("Search", "Project", new { area = "ProjectManagement", q = term }),
            "Projects" => RedirectToAction("Search", "Project", new { area = "ProjectManagement", searchString = term }),
            "Tasks" => RedirectToAction("Search", "ProjectTask", new { area = "ProjectManagement", searchString = term }),
            _ => RedirectToAction(nameof(Index))
        };
    }

    [Route("Home/Error/{statusCode:int?}")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult NotFound(int? statusCode)
    {
        if (statusCode is int code and >= 400 and <= 599)
            Response.StatusCode = code;

        return statusCode == 404 ? View("NotFound") : View("Error");
    }
}
