using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreManager.Data;
using StoreManager.Models;


namespace StoreManager.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly StoreDbContext _context;
        public CategoriesController(StoreDbContext context)
        {
            _context = context;
        }

            public async Task <IActionResult> Index()
           {
            var category = await _context.Categories.ToListAsync();
               return View(category);
            }
        [HttpGet]
        public  IActionResult Create()
        {
            
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            if (!ModelState.IsValid)
            {
                return View(category);
            }
            _context.Categories.Add(category);  
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
       
        public async Task<IActionResult> Edit(int id)
        {
            var category = _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (category == null)
            {
                return NotFound();
            }
            
            return View(category);
        }
        [HttpPost]

        public async Task<IActionResult> Edit(int id,Category category)
        {
            
            if (id != category.Id)
            {
                return NotFound();
            }
            if (!ModelState.IsValid){
                return View(category);
            }
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();

            return View(category);
        }
        [HttpPost]

        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c=>c.Id == id);
            if(category == null)
            {
                return NotFound();
            }
               _context.Categories.Remove(category);
                await _context.SaveChangesAsync();

            return View(category);
        }
    }
}
