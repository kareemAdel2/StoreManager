using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreManager.Data;
using StoreManager.Models;
// تأكد من إضافة using لمجلد Data و Models و ViewModels عندك

public class OrdersController : Controller
{
    private readonly StoreDbContext _context; // عدّل الاسم لو DbContext عندك باسم تاني

    public OrdersController(StoreDbContext context)
    {
        _context = context;
    }

    // 1. لعرض قائمة الأوردرات (اختياري ومفيد للمراجعة بعد الحفظ)
    public async Task<IActionResult> Index()
    {
        var orders = await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        return View(orders);
    }

    // 2. فتح صفحة إنشاء أوردر جديد (GET)
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        // بنبعت المنتجات المتاحة في المخزون عشان نعرضها في الصفحة
        ViewBag.Products = await _context.Products.ToListAsync();

        return View(new CreateOrderRequest());
    }

    // 3. استقبال الفورم وحفظ الأوردر وعناصره (POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateOrderRequest request)
    {
        // لو المستخدم بعت صفوف فاضية نشيلها الأول
        var validItems = request.Items?
            .Where(i => i.ProductId != Guid.Empty && i.Quantity > 0)
            .ToList();

        if (validItems == null || !validItems.Any())
        {
            ModelState.AddModelError("", "لازم تختار منتج واحد على الأقل بكمية أكبر من صفر.");
            ViewBag.Products = await _context.Products.Where(p => p.StockQuantity > 0).ToListAsync();
            return View(request);
        }

        var order = new Order
        {
            OrderDate = DateTime.Now,
            OrderItems = new List<OrderItem>()
        };

        decimal totalAmount = 0;

        foreach (var item in validItems)
        {
            var product = await _context.Products.FindAsync(item.ProductId);
            if (product == null)
            {
                ModelState.AddModelError("", "أحد المنتجات المختارة غير موجود.");
              
                return View(request);
            }

            if (product.StockQuantity < item.Quantity)
            {
                ModelState.AddModelError("", $"الكمية المطلوبة من ({product.Name}) أكبر من المتاح في المخزون ({product.StockQuantity}).");
              
                return View(request);
            }

            // خصم الكمية من المخزون
            product.StockQuantity -= item.Quantity;

            // إضافة العنصر للأوردر
            var orderItem = new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = product.Price
            };

            totalAmount += orderItem.Quantity * orderItem.UnitPrice;
            order.OrderItems.Add(orderItem);
        }

        order.TotalAmount = totalAmount;

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}