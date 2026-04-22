using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TourGuide.Data;

namespace TourGuide.Controllers;

public class CitiesController : Controller
{
    private readonly TourGuideContext _context;

    public CitiesController(TourGuideContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? searchString)
    {
        var cities = await _context.Cities
            .OrderBy(city => city.Name)
            .ToListAsync();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            var term = searchString.Trim();
            cities = cities
                .Where(city => city.Name.Contains(term, StringComparison.CurrentCultureIgnoreCase))
                .ToList();
        }

        ViewBag.SearchString = searchString;
        return View(cities);
    }

    public async Task<IActionResult> Details(int id)
    {
        var city = await _context.Cities
            .Include(item => item.Attractions)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (city is null)
        {
            return NotFound();
        }

        return View(city);
    }
}
