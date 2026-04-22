using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TourGuide.Data;

namespace TourGuide.Controllers;

public class AttractionsController : Controller
{
    private readonly TourGuideContext _context;

    public AttractionsController(TourGuideContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Details(int id)
    {
        var attraction = await _context.Attractions
            .Include(item => item.City)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (attraction is null)
        {
            return NotFound();
        }

        return View(attraction);
    }
}
