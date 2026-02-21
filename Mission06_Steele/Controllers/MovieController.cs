using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mission06_Steele.Models;

namespace Mission06_Steele.Controllers;

public class MovieController : Controller
{
    private MovieContext _context;

    public MovieController(MovieContext temp)
    {
        _context = temp;
    }

    public IActionResult Index()
    {
        var movies = _context.Movies
            .Include(m => m.Category)   // <-- load related category
            .ToList();

        return View(movies);
    }
    
    // GET for AddMovie
    [HttpGet]
    public IActionResult AddMovie()
    {
        ViewBag.Categories = _context.Categories.ToList();
        return View();
    }

    // POST for AddMovie
    [HttpPost]
    public IActionResult AddMovie(Movie response)
    {
        if (ModelState.IsValid)
        {
            _context.Movies.Add(response);
            _context.SaveChanges();

            return View("Confirmation", response);
        }

        // reload categories if validation fails
        ViewBag.Categories = _context.Categories.ToList();
        return View(response);
    }
    
    // GET: Movie/Edit/5
    public IActionResult Edit(int id)
    {
        var movie = _context.Movies.FirstOrDefault(m => m.MovieId == id);

        if (movie == null)
        {
            return NotFound();
        }

        // Pass list of categories for dropdown
        ViewBag.Categories = _context.Categories.ToList();

        return View(movie);
    }

// POST: Movie/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Movie movie)
    {
        if (ModelState.IsValid)
        {
            _context.Movies.Update(movie);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // If validation fails, reload categories for dropdown
        ViewBag.Categories = _context.Categories.ToList();
        return View(movie);
    }
    
    // GET: Movie/Delete/5
    public IActionResult Delete(int id)
    {
        var movie = _context.Movies
            .Include(m => m.Category)
            .FirstOrDefault(m => m.MovieId == id);

        if (movie == null)
        {
            return NotFound();
        }

        return View(movie);
    } 
    
    // POST: Movie/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var movie = _context.Movies.Find(id);
        if (movie != null)
        {
            _context.Movies.Remove(movie);
            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }
}