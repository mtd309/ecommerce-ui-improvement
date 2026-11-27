using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _31241021982_MaiThiThuyDuyen.Data;
using _31241021982_MaiThiThuyDuyen.Extension;
using _31241021982_MaiThiThuyDuyen.Models;

namespace _31241021982_MaiThiThuyDuyen.Controllers;

public class MoviesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;

    public MoviesController(ApplicationDbContext context, IWebHostEnvironment env)
    { _context = context; _env = env; }

    public async Task<IActionResult> Index()
        => View(await _context.Movies.Include(x => x.GenreObj).OrderBy(x => x.ID).ToListAsync());

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var movie = await _context.Movies.Include(x => x.GenreObj).FirstOrDefaultAsync(x => x.ID == id);
        return movie == null ? NotFound() : View(movie);
    }

    public IActionResult Create()
    {
        ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name");
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Movie movie)
    {
        if (ModelState.IsValid)
        {
            movie.PicturePath = await SaveImageAsync(movie.PictureUpload) ?? "/images/no-image.jpg";
            _context.Add(movie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
        return View(movie);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null) return NotFound();
        ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
        return View(movie);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Movie movie)
    {
        if (id != movie.ID) return NotFound();
        var existing = await _context.Movies.FindAsync(id);
        if (existing == null) return NotFound();
        if (ModelState.IsValid)
        {
            existing.Title = movie.Title; existing.Summary = movie.Summary;
            existing.ReleaseDate = movie.ReleaseDate; existing.GenreID = movie.GenreID;
            existing.Price = movie.Price; existing.Rated = movie.Rated;
            existing.PicturePath = await SaveImageAsync(movie.PictureUpload) ?? existing.PicturePath;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
        movie.PicturePath = existing.PicturePath;
        return View(movie);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var movie = await _context.Movies.Include(x => x.GenreObj).FirstOrDefaultAsync(x => x.ID == id);
        return movie == null ? NotFound() : View(movie);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie != null) _context.Movies.Remove(movie);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public IActionResult AddToCart(int id)
    {
        var movie = _context.Movies.Find(id);
        if (movie == null) return RedirectToAction(nameof(Index));
        var cart = HttpContext.Session.GetObject<List<CartItem>>("Cart") ?? new();
        var item = cart.FirstOrDefault(x => x.MovieId == id);
        if (item == null) cart.Add(new CartItem { MovieId = id, Title = movie.Title, Price = movie.Price, PicturePath = movie.PicturePath, Quantity = 1 });
        else item.Quantity++;
        HttpContext.Session.SetObject("Cart", cart);
        return RedirectToAction(nameof(Cart));
    }

    public IActionResult Cart()
    {
        var cart = HttpContext.Session.GetObject<List<CartItem>>("Cart") ?? new();
        return View(cart);
    }

    public IActionResult RemoveFromCart(int id)
    {
        var cart = HttpContext.Session.GetObject<List<CartItem>>("Cart") ?? new();
        cart.RemoveAll(x => x.MovieId == id);
        HttpContext.Session.SetObject("Cart", cart);
        return RedirectToAction(nameof(Cart));
    }

    public IActionResult UpdateQuantity(int id, int quantity)
    {
        var cart = HttpContext.Session.GetObject<List<CartItem>>("Cart") ?? new();
        var item = cart.FirstOrDefault(x => x.MovieId == id);
        if (item != null) item.Quantity = Math.Clamp(quantity, 1, 99);
        HttpContext.Session.SetObject("Cart", cart);
        return RedirectToAction(nameof(Cart));
    }

    public IActionResult Checkout()
    {
        if (!(HttpContext.Session.GetObject<List<CartItem>>("Cart") ?? new()).Any())
            return RedirectToAction(nameof(Cart));
        return View(new ShippingDetail());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(ShippingDetail detail)
    {
        var cart = HttpContext.Session.GetObject<List<CartItem>>("Cart") ?? new();
        if (!cart.Any()) ModelState.AddModelError("", "Giỏ hàng đang trống.");
        if (ModelState.IsValid)
        {
            var order = new HoaDon { NgayLap = DateTime.Now, TongTien = cart.Sum(x => x.Price * x.Quantity), TenKhachHang = detail.Name, Email = detail.Email };
            foreach (var item in cart)
                order.ChiTietHoaDons.Add(new ChiTietHoaDon { MaMovie = item.MovieId, SoLuong = item.Quantity });
            _context.HoaDons.Add(order);
            _context.ShippingDetails.Add(detail);
            await _context.SaveChangesAsync();
            HttpContext.Session.Remove("Cart");
            return RedirectToAction(nameof(CheckoutCompleted));
        }
        return View(detail);
    }

    public IActionResult CheckoutCompleted() => View();

    private async Task<string> SaveImageAsync(IFormFile file)
    {
        if (file == null || file.Length == 0) return null;
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }.Contains(ext)) return null;
        var folder = Path.Combine(_env.WebRootPath, "images");
        Directory.CreateDirectory(folder);
        var fileName = Guid.NewGuid().ToString("N") + ext;
        await using var stream = System.IO.File.Create(Path.Combine(folder, fileName));
        await file.CopyToAsync(stream);
        return "/images/" + fileName;
    }
}
