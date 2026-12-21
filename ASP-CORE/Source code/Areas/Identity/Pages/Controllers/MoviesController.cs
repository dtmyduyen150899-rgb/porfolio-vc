using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _89244020101_DinhThiMyDuyen.Data;
using _89244020101_DinhThiMyDuyen.Extension;
using _89244020101_DinhThiMyDuyen.Models;

namespace _89244020101_DinhThiMyDuyen.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        public MoviesController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // Lưu file ảnh vào wwwroot/images, trả về đường dẫn để lưu trong CSDL
        private async Task<string> SaveImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0) return null;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }.Contains(ext)) return null;

            var folder = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid().ToString("N") + ext;
            using var stream = System.IO.File.Create(Path.Combine(folder, fileName));
            await file.CopyToAsync(stream);
            return "/images/" + fileName;
        }

        // GET: Movies
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Movies.Include(m => m.GenreObj);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name");
            return View();
        }

        // POST: Movies/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie)
        {
            if (movie.GenreID.HasValue)
            {
                var genre = await _context.Genres.FindAsync(movie.GenreID.Value);
                movie.Genre = genre?.Name;
            }

            if (ModelState.IsValid)
            {
                // Không upload thì dùng ảnh mặc định
                movie.PicturePath = await SaveImageAsync(movie.PictureUpload) ?? "/images/no-image.jpg";
                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // POST: Movies/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movie movie)
        {
            if (id != movie.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var newPath = await SaveImageAsync(movie.PictureUpload);
                    if (newPath != null)
                        movie.PicturePath = newPath;
                    else if (string.IsNullOrEmpty(movie.PicturePath))
                        movie.PicturePath = "/images/no-image.jpg";

                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovieExists(movie.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Movies/AddToCart/5
        public ActionResult AddToCart(int id)
        {
            // Kiểm tra Id movie tồn tại hay không
            var movie = _context.Movies.Where(x => x.ID == id).FirstOrDefault();
            if (movie == null)
            {
                return RedirectToAction("Index");
            }

            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

            // Kiểm tra sản phẩm đã có trong giỏ chưa
            var chiTietHoaDon = hoaDon.ChiTietHoaDons.Where(x => x.MaMovie == id).FirstOrDefault();
            if (chiTietHoaDon == null)
            {
                chiTietHoaDon = new ChiTietHoaDon();
                chiTietHoaDon.MaMovie = id;
                chiTietHoaDon.MovieObj = movie;
                chiTietHoaDon.SoLuong = 1;
                hoaDon.ChiTietHoaDons.Add(chiTietHoaDon);
            }
            else
            {
                chiTietHoaDon.SoLuong++;
            }

            hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x => x.SoLuong * x.MovieObj.Price);
            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);
            return View(hoaDon);
        }

        // GET: Movies/RemoveFromCart?maMovies=1
        public ActionResult RemoveFromCart(int maMovies)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
            var chiTietHoaDon = hoaDon.ChiTietHoaDons.Where(x => x.MaMovie == maMovies).FirstOrDefault();
            if (chiTietHoaDon != null)
            {
                hoaDon.ChiTietHoaDons.Remove(chiTietHoaDon);
            }

            hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x => x.SoLuong * x.MovieObj.Price);
            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);
            return View("AddToCart", hoaDon);
        }

        [HttpGet]
        public IActionResult Checkout()
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
            if (hoaDon == null || hoaDon.ChiTietHoaDons.Count == 0)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(new ShippingDetail());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(ShippingDetail shippingDetail)
        {
            var gioHang = HttpContext.Session.Get<HoaDon>("HoaDon");
            if (gioHang == null || gioHang.ChiTietHoaDons.Count == 0)
            {
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return View(shippingDetail);
            }

            var chiTietGioHang = gioHang.ChiTietHoaDons.ToList();
            if (chiTietGioHang.Any(x => x.SoLuong <= 0))
            {
                ModelState.AddModelError(string.Empty, "Giỏ hàng có số lượng không hợp lệ.");
                return View(shippingDetail);
            }

            var movieIds = chiTietGioHang.Select(x => x.MaMovie).Distinct().ToList();
            var movies = await _context.Movies
                .Where(movie => movieIds.Contains(movie.ID))
                .ToDictionaryAsync(movie => movie.ID);

            if (movies.Count != movieIds.Count)
            {
                ModelState.AddModelError(string.Empty, "Một hoặc nhiều phim trong giỏ hàng không còn tồn tại.");
                return View(shippingDetail);
            }

            var hoaDonMoi = new HoaDon
            {
                NgayLap = DateTime.UtcNow
            };

            foreach (var chiTiet in chiTietGioHang)
            {
                var movie = movies[chiTiet.MaMovie];
                hoaDonMoi.ChiTietHoaDons.Add(new ChiTietHoaDon
                {
                    MaMovie = movie.ID,
                    MovieObj = movie,
                    SoLuong = chiTiet.SoLuong
                });
                hoaDonMoi.TongTien += movie.Price * chiTiet.SoLuong;
            }

            shippingDetail.ReleaseDate = DateTime.UtcNow;
            _context.HoaDons.Add(hoaDonMoi);
            _context.ShippingDetails.Add(shippingDetail);
            await _context.SaveChangesAsync();

            HttpContext.Session.Remove("HoaDon");
            return RedirectToAction(nameof(CheckoutCompleted));
        }

        [HttpGet]
        public IActionResult CheckoutCompleted()
        {
            return View();
        }

        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.ID == id);
        }
    }
}