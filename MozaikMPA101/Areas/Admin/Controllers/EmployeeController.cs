using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Scaffolding.Internal;
using MozaikMPA101.Contexts;
using MozaikMPA101.Models;
using MozaikMPA101.ViewModels;
using MozaikMPA101.ViewModels.Employee;

namespace MozaikMPA101.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class EmployeeController(AppDbContext _context,IWebHostEnvironment _environment) : Controller
    {

        public async Task<IActionResult> Index()
        {
            List<EmployeeGetVM> employeeVMs = await _context.Employees.Select(x => new EmployeeGetVM()
            {
                Id = x.Id,
                PositionName = x.Position.Name,
                Name = x.Name
            }).ToListAsync();
            return View(employeeVMs);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            List<Position> positions = await _context.Positions.ToListAsync();
            ViewBag.Positions = positions;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(EmployeeCreateVM model)
        {
            List<Position> positions =await _context.Positions.ToListAsync();
            ViewBag.Positions = positions;

            if (!ModelState.IsValid)
            {
                return View(model);
            }
         
            string folderPath = Path.Combine(_environment.WebRootPath, "images");
            string uniqueName = Guid.NewGuid().ToString() + model.Image.FileName;
            string imagePath = Path.Combine(folderPath, uniqueName);
            FileStream stream = new FileStream(imagePath, FileMode.Create);

           

            await model.Image.CopyToAsync(stream);
            Employee employee = new()
            {
                Name = model.Name,
                ImageUrl=uniqueName,
                PositionId=model.PositionId
                

            };
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var foundEmployee = await _context.Employees.FirstOrDefaultAsync(x => x.Id == id);
            _context.Employees.Remove(foundEmployee);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
