
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _31241021982_MaiThiThuyDuyen.Data;

namespace _31241021982_MaiThiThuyDuyen.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly ApplicationDbContext _context;

    public OrdersController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Danh sách đơn hàng
    public async Task<IActionResult> Index()
    {
        var orders = await _context.HoaDons
            .Include(x => x.ChiTietHoaDons)
            .OrderByDescending(x => x.NgayLap)
            .ToListAsync();

        return View(orders);
    }

    // Chi tiết đơn hàng
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var order = await _context.HoaDons
            .Include(x => x.ChiTietHoaDons)
                .ThenInclude(x => x.MovieObj)
            .FirstOrDefaultAsync(x => x.MaHoaDon == id);

        if (order == null) return NotFound();

        return View(order);
    }
}
