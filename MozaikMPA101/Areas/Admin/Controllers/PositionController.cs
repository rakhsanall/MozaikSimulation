using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MozaikMPA101.Contexts;
using MozaikMPA101.Models;
using MozaikMPA101.ViewModels.Position;

namespace MozaikMPA101.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PositionController(AppDbContext _context) : Controller
    {

        public async Task<IActionResult> Index()
        {
            var positions = await _context.Positions.ToListAsync();
            return View(positions);
        }

        public IActionResult Update(int id)
        {
            var position = _context.Positions.FirstOrDefault(x => x.Id == id);

            PositionUpdateVM model = new()
            {
                Id = position.Id,
                Name = position.Name
            };

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Update(PositionUpdateVM model)
        {
           if(!ModelState.IsValid)
                {
                return View(model);
            }
            Position foundPosition = await _context.Positions.FirstOrDefaultAsync(x => x.Id == model.Id);
            foundPosition.Name = model.Name;
            _context.Positions.Update(foundPosition);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");

        }


    }
}
