using Microsoft.AspNetCore.Mvc;
using Mission06_Steele.Models;

namespace Mission06_Steele.Controllers;

public class MovieController : Controller
{
    private MovieContext _context;

    public MovieController(MovieContext temp)
    {
        _context = temp;
    }

    // GET
    [HttpGet]
    public IActionResult AddMovie()
    {
        return View();
    }

    // POST
    [HttpPost]
    public IActionResult AddMovie(Movie response)
    {
        if (ModelState.IsValid)
        {
            _context.Movies.Add(response);
            _context.SaveChanges();

            return View("Confirmation", response);
        }
        else
        {
            return View(response);
        }
    }
}