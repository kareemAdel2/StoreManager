using Microsoft.AspNetCore.Mvc;
using StoreManager.Models;
using Microsoft.EntityFrameworkCore;
using StoreManager.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace StoreManager.Controllers
{
    public class ProductsController : Controller
    {
        private readonly StoreDbContext _context;
        public ProductsController(StoreDbContext context)
        {
            _context = context;
        }
        public async Task <IActionResult> Index()
        {
            var products = await _context.Products.Include(p => p.Category).ToListAsync();
            return View(products);
        }
        [ HttpGet]
        public async Task <IActionResult> Create()
        {
            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(),"Id","Name");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task <IActionResult> Create(Product product)
        {
            if (!ModelState.IsValid) {
                ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name",product.CategoryId);
                return View(product);
            }
           _context.Products.Add(product);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task <IActionResult> Edit(Guid id)
        {

           
            var product = await _context.Products.FirstOrDefaultAsync(p=> p.Id == id);

            if(product == null)
            {
                return NotFound();
            }
            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name",product.CategoryId);

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task <IActionResult> Edit(Guid id,Product Product)
        {
            if(id != Product.Id)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name",Product.Id);
                return View(Product);
            }
            _context.Products.Update(Product);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task <IActionResult> Delete(Guid id)
        {
            var product = await _context.Products.FirstOrDefaultAsync (p=> p.Id == id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
          
           
            return RedirectToAction(nameof(Index));
        }
    }
}
