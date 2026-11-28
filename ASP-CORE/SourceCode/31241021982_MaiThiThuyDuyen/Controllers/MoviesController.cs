
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Net;
using _31241021982_MaiThiThuyDuyen.Data;
using _31241021982_MaiThiThuyDuyen.Extension;
using _31241021982_MaiThiThuyDuyen.Models;
using _31241021982_MaiThiThuyDuyen.Services;

namespace _31241021982_MaiThiThuyDuyen.Controllers;

public class MoviesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly EmailServiceNew _emailService;
    private readonly ILogger<MoviesController> _logger;

    public MoviesController(
        ApplicationDbContext context,
        IWebHostEnvironment env,
        EmailServiceNew emailService,
        ILogger<MoviesController> logger)
    {
        _context = context;
        _env = env;
        _emailService = emailService;
        _logger = logger;
    }

    // ======================================
    // TRANG CHU VA LOC SAN PHAM
    // ======================================

    public async Task<IActionResult> Index(int? genreId)
    {
        var query = _context.Movies
            .Include(x => x.GenreObj)
            .AsQueryable();

        if (genreId.HasValue)
        {
            query = query.Where(
                x => x.GenreID == genreId.Value);
        }

        var movies = await query
            .OrderBy(x => x.ID)
            .ToListAsync();

        ViewBag.Genres = await _context.Genres
            .OrderBy(x => x.ID)
            .ToListAsync();

        ViewBag.SelectedGenreId = genreId;

        return View(movies);
    }

    // ======================================
    // CHI TIET SAN PHAM
    // ======================================

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var movie = await _context.Movies
            .Include(x => x.GenreObj)
            .FirstOrDefaultAsync(x => x.ID == id);

        return movie == null
            ? NotFound()
            : View(movie);
    }

    // ======================================
    // ADMIN: CREATE
    // ======================================

    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        ViewData["GenreID"] = new SelectList(
            _context.Genres, "ID", "Name");

        return View();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Movie movie)
    {
        if (ModelState.IsValid)
        {
            movie.PicturePath =
                await SaveImageAsync(movie.PictureUpload)
                ?? "/images/no-image.jpg";

            _context.Add(movie);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        ViewData["GenreID"] = new SelectList(
            _context.Genres,
            "ID",
            "Name",
            movie.GenreID);

        return View(movie);
    }

    // ======================================
    // ADMIN: EDIT
    // ======================================

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var movie = await _context.Movies.FindAsync(id);

        if (movie == null)
            return NotFound();

        ViewData["GenreID"] = new SelectList(
            _context.Genres,
            "ID",
            "Name",
            movie.GenreID);

        return View(movie);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Movie movie)
    {
        if (id != movie.ID)
            return NotFound();

        var existing = await _context.Movies.FindAsync(id);

        if (existing == null)
            return NotFound();

        if (ModelState.IsValid)
        {
            existing.Title = movie.Title;
            existing.Summary = movie.Summary;
            existing.ReleaseDate = movie.ReleaseDate;
            existing.GenreID = movie.GenreID;
            existing.Price = movie.Price;
            existing.Rated = movie.Rated;

            existing.PicturePath =
                await SaveImageAsync(movie.PictureUpload)
                ?? existing.PicturePath;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        ViewData["GenreID"] = new SelectList(
            _context.Genres,
            "ID",
            "Name",
            movie.GenreID);

        movie.PicturePath = existing.PicturePath;

        return View(movie);
    }

    // ======================================
    // ADMIN: DELETE
    // ======================================

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var movie = await _context.Movies
            .Include(x => x.GenreObj)
            .FirstOrDefaultAsync(x => x.ID == id);

        return movie == null
            ? NotFound()
            : View(movie);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _context.Movies.FindAsync(id);

        if (movie != null)
        {
            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    // ======================================
    // SHOPPING CART
    // ======================================

    public IActionResult AddToCart(int id)
    {
        var movie = _context.Movies.Find(id);

        if (movie == null)
            return RedirectToAction(nameof(Index));

        var cart = HttpContext.Session
            .GetObject<List<CartItem>>("Cart") ?? new();

        var item = cart.FirstOrDefault(
            x => x.MovieId == id);

        if (item == null)
        {
            cart.Add(new CartItem
            {
                MovieId = id,
                Title = movie.Title,
                Price = movie.Price,
                PicturePath = movie.PicturePath,
                Quantity = 1
            });
        }
        else
        {
            item.Quantity++;
        }

        HttpContext.Session.SetObject("Cart", cart);

        return RedirectToAction(nameof(Cart));
    }

    public IActionResult Cart()
    {
        var cart = HttpContext.Session
            .GetObject<List<CartItem>>("Cart") ?? new();

        return View(cart);
    }

    public IActionResult RemoveFromCart(int id)
    {
        var cart = HttpContext.Session
            .GetObject<List<CartItem>>("Cart") ?? new();

        cart.RemoveAll(x => x.MovieId == id);

        HttpContext.Session.SetObject("Cart", cart);

        return RedirectToAction(nameof(Cart));
    }

    public IActionResult UpdateQuantity(
        int id,
        int quantity)
    {
        var cart = HttpContext.Session
            .GetObject<List<CartItem>>("Cart") ?? new();

        var item = cart.FirstOrDefault(
            x => x.MovieId == id);

        if (item != null)
        {
            item.Quantity = Math.Clamp(
                quantity, 1, 99);
        }

        HttpContext.Session.SetObject("Cart", cart);

        return RedirectToAction(nameof(Cart));
    }

    // ======================================
    // CHECKOUT GET
    // ======================================

    public IActionResult Checkout()
    {
        var cart = HttpContext.Session
            .GetObject<List<CartItem>>("Cart") ?? new();

        if (!cart.Any())
            return RedirectToAction(nameof(Cart));

        return View(new ShippingDetail());
    }

    // ======================================
    // CHECKOUT POST + EMAIL
    // ======================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(
        ShippingDetail detail)
    {
        var cart = HttpContext.Session
            .GetObject<List<CartItem>>("Cart") ?? new();

        if (!cart.Any())
        {
            ModelState.AddModelError(
                "", "Giỏ hàng đang trống.");
        }

        if (ModelState.IsValid)
        {
            var total = cart.Sum(
                x => x.Price * x.Quantity);

            var order = new HoaDon
            {
                NgayLap = DateTime.Now,
                TongTien = total,
                TenKhachHang = detail.Name,
                Email = detail.Email
            };

            foreach (var item in cart)
            {
                order.ChiTietHoaDons.Add(
                    new ChiTietHoaDon
                    {
                        MaMovie = item.MovieId,
                        SoLuong = item.Quantity
                    });
            }

            // 1. LUU DON HANG VA THONG TIN GIAO HANG
            _context.HoaDons.Add(order);
            _context.ShippingDetails.Add(detail);

            await _context.SaveChangesAsync();

            // 2. SOAN EMAIL XAC NHAN
            // HtmlEncode de tranh chen HTML tu du lieu khach
            string Enc(string value) =>
                WebUtility.HtmlEncode(value ?? "");

            var body = new StringBuilder();

            body.AppendLine(
                "<div style='font-family:Arial,sans-serif;" +
                "color:#27211d;max-width:600px;margin:auto'>");

            body.AppendLine(
                "<h1 style='color:#94754b'>" +
                "BLACKCAT ATELIER</h1>");

            body.AppendLine(
                "<p>THE ART OF DARKNESS</p>");

            body.AppendLine("<hr>");

            body.AppendLine(
                $"<h2>Order Confirmation #{order.MaHoaDon}</h2>");

            body.AppendLine(
                $"<p>Xin chao <strong>{Enc(detail.Name)}</strong>,</p>");

            body.AppendLine(
                "<p>BLACKCAT da nhan duoc don hang cua ban. " +
                "Cam on ban da mua sam tai BLACKCAT!</p>");

            body.AppendLine(
                "<h3>Chi tiet don hang</h3><ul>");

            foreach (var item in cart)
            {
                var subtotal =
                    item.Price * item.Quantity;

                body.AppendLine(
                    $"<li>{item.Quantity} x " +
                    $"{Enc(item.Title)} — " +
                    $"{subtotal:N0} VND</li>");
            }

            body.AppendLine("</ul>");

            body.AppendLine(
                $"<p><strong>Tong thanh toan: " +
                $"{total:N0} VND</strong></p>");

            body.AppendLine("<hr>");

            body.AppendLine(
                "<h3>Thong tin giao hang</h3>");

            body.AppendLine(
                $"<p>Ho ten: {Enc(detail.Name)}</p>");

            body.AppendLine(
                $"<p>Dia chi: {Enc(detail.Address)}</p>");

            body.AppendLine(
                $"<p>So dien thoai: {Enc(detail.Mobile)}</p>");

            body.AppendLine(
                "<p>BLACKCAT se lien he voi ban " +
                "de xac nhan giao hang.</p>");

            body.AppendLine(
                "<p style='color:#94754b'>" +
                "BLACKCAT ATELIER ✦</p>");

            body.AppendLine("</div>");

            // 3. GUI EMAIL SAU KHI LUU DATABASE
            // Neu SMTP loi, don hang van duoc luu.
            var emailSent = await _emailService
                .SendOrderEmailAsync(
                    detail.Email,
                    $"BLACKCAT - Xac nhan don hang #{order.MaHoaDon}",
                    body.ToString());

            if (!emailSent)
            {
                _logger.LogWarning(
                    "Da luu don hang {OrderId}, " +
                    "nhung chua gui duoc email xac nhan.",
                    order.MaHoaDon);
            }

            // 4. XOA GIO HANG
            HttpContext.Session.Remove("Cart");

            // 5. CHUYEN SANG TRANG CAM ON
            return RedirectToAction(
                nameof(CheckoutCompleted));
        }

        return View(detail);
    }

    // ======================================
    // TRANG XAC NHAN DON HANG
    // ======================================

    public IActionResult CheckoutCompleted()
    {
        return View();
    }

    // ======================================
    // LUU HINH ANH
    // ======================================

    private async Task<string> SaveImageAsync(
        IFormFile file)
    {
        if (file == null || file.Length == 0)
            return null;

        var ext = Path.GetExtension(file.FileName)
            .ToLowerInvariant();

        if (!new[]
            {
                ".jpg", ".jpeg", ".png",
                ".gif", ".webp"
            }.Contains(ext))
        {
            return null;
        }

        var folder = Path.Combine(
            _env.WebRootPath, "images");

        Directory.CreateDirectory(folder);

        var fileName =
            Guid.NewGuid().ToString("N") + ext;

        await using var stream =
            System.IO.File.Create(
                Path.Combine(folder, fileName));

        await file.CopyToAsync(stream);

        return "/images/" + fileName;
    }
}
