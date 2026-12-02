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

        return searchType switch
        {
            "Projects" => RedirectToAction("Search", "Project", new { searchString = searchString.Trim() }),
            "Tasks" => RedirectToAction("Search", "ProjectTask", new { searchString = searchString.Trim() }),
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
