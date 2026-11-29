using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using _31241026283_NguyenThiHoaiThuong.Data;
using _31241026283_NguyenThiHoaiThuong.Models;
using _31241026283_NguyenThiHoaiThuong.Extension;

namespace _31241026283_NguyenThiHoaiThuong.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        public MoviesController(ApplicationDbContext context, IWebHostEnvironment env, IConfiguration config)
        {
            _context = context;
            _env = env;
            _config = config;
        }
        // Lưu file ảnh vào wwwroot/images, trả về đường dẫn để lưu trong CSDL
        private async Task<string> SaveImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0) return null;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }.Contains(ext))
                return null;

            var folder = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid().ToString("N") + ext;

            using var stream = System.IO.File.Create(Path.Combine(folder, fileName));
            await file.CopyToAsync(stream);

            return "/images/" + fileName;
        }

        // GET: Movies
        public async Task<IActionResult> Index(int? genreId, string searchString)
        {
            var movies = _context.Movies.Include(m => m.GenreObj).AsQueryable();

            if (genreId.HasValue && genreId.Value > 0)
            {
                movies = movies.Where(m => m.GenreID == genreId.Value);
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                movies = movies.Where(m => m.Title.Contains(searchString));
            }

            ViewBag.Genres = await _context.Genres.ToListAsync();
            ViewBag.CurrentGenre = genreId;
            ViewBag.SearchString = searchString;

            return View(await movies.ToListAsync());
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
        [Authorize(Roles = "Admin")]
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
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Movie movie)
        {
            if (ModelState.IsValid)
            {
                // Không upload thì dùng ảnh mặc định
                movie.PicturePath = await SaveImageAsync(movie.PictureUpload)
                    ?? "/images/no-image.jpg";

                _context.Add(movie);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["GenreID"] = new SelectList(
                _context.Genres, "ID", "Name", movie.GenreID);

            return View(movie);
        }

        // GET: Movies/Edit/5
        [Authorize(Roles = "Admin")]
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
        [Authorize(Roles = "Admin")]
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

            ViewData["GenreID"] = new SelectList(
                _context.Genres, "ID", "Name", movie.GenreID);

            return View(movie);
        }

        // GET: Movies/Delete/5
        [Authorize(Roles = "Admin")]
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
        [Authorize(Roles = "Admin")]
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


        public IActionResult AddToCart(int? id = null)
        {
            // Lấy giỏ hàng từ Session
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon") ?? new HoaDon();

            // Nếu không có id hoặc id <= 0 (người dùng bấm nút xem giỏ hàng ở trên), hiển thị trang giỏ hàng
            if (!id.HasValue || id.Value <= 0)
            {
                return View(hoaDon);
            }

            // Kiểm tra Movie có tồn tại hay không
            var movie = _context.Movies
                .Where(x => x.ID == id.Value)
                .FirstOrDefault();

            if (movie == null)
            {
                return RedirectToAction("Index");
            }

            // Kiểm tra sản phẩm đã có trong giỏ hàng chưa
            var chiTietHoaDon = hoaDon.ChiTietHoaDons
                .Where(x => x.MaMovie == id.Value)
                .FirstOrDefault();

            if (chiTietHoaDon == null)
            {
                // Nếu chưa có thì thêm mới
                chiTietHoaDon = new ChiTietHoaDon();
                chiTietHoaDon.MaMovie = id.Value;
                chiTietHoaDon.MovieObj = movie;
                chiTietHoaDon.SoLuong = 1;

                hoaDon.ChiTietHoaDons.Add(chiTietHoaDon);
            }
            else
            {
                // Nếu đã có thì tăng số lượng
                chiTietHoaDon.SoLuong++;
            }

            // Tính tổng tiền giỏ hàng
            hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(
                x => x.SoLuong * x.MovieObj.Price
            );

            // Lưu giỏ hàng vào Session
            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);

            return View(hoaDon);
        }

        public IActionResult Cart()
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon") ?? new HoaDon();
            return View("AddToCart", hoaDon);
        }

        public ActionResult RemoveFromCart(int maMovies)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

            var chiTietHoaDon = hoaDon.ChiTietHoaDons
                .Where(x => x.MaMovie == maMovies)
                .FirstOrDefault();

            if (chiTietHoaDon != null)
            {
                hoaDon.ChiTietHoaDons.Remove(chiTietHoaDon);
            }

            hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(
                x => x.SoLuong * x.MovieObj.Price
            );

            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);

            return View("AddToCart", hoaDon);
        }

        // GET: Movies/Checkout
        public ActionResult Checkout()
        {
            return View(new ShippingDetail());
        }

        // POST: Movies/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Checkout(ShippingDetail detail)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

            if (hoaDon.ChiTietHoaDons.Count == 0)
            {
                ModelState.AddModelError("", "Sorry, your cart is empty!");
            }

            if (ModelState.IsValid)
            {
                // Lưu đơn hàng vào CSDL trên Somee
                var order = new HoaDon
                {
                    NgayLap = DateTime.Now,
                    TongTien = hoaDon.TongTien
                };

                foreach (var ct in hoaDon.ChiTietHoaDons)
                {
                    order.ChiTietHoaDons.Add(new ChiTietHoaDon
                    {
                        MaMovie = ct.MaMovie,
                        SoLuong = ct.SoLuong
                    });
                }

                _context.HoaDons.Add(order);
                _context.ShippingDetails.Add(detail);

                await _context.SaveChangesAsync();

                // Soạn nội dung email (HtmlEncode để tránh chèn mã HTML)
                Func<string, string> enc = System.Net.WebUtility.HtmlEncode;

                StringBuilder body = new StringBuilder()
                    .AppendLine("<p>A new order has been submitted</p><hr />")
                    .AppendLine("<p>Items:</p><ul>");

                foreach (var ct in hoaDon.ChiTietHoaDons)
                {
                    var subtotal = ct.MovieObj.Price * ct.SoLuong;

                    body.AppendLine(
                        $"<li>{ct.SoLuong} x {enc(ct.MovieObj.Title)} " +
                        $"(subtotal: {subtotal:N0})</li>"
                    );
                }

                body.AppendLine("</ul>")
                    .AppendLine(
                        $"<p>Total order value: {hoaDon.TongTien:N0}</p><hr />"
                    )
                    .AppendLine(
                        $"<p>Ship to:<br/>" +
                        $"{enc(detail.Name)}<br/>" +
                        $"{enc(detail.Address)}<br/>" +
                        $"{enc(detail.Mobile)}</p>"
                    );

                // Lấy thông tin Gmail từ cấu hình
                var gmail = _config["Email:Address"];
                var appPassword = _config["Email:AppPassword"];

                // Gửi email xác nhận đơn hàng
                await EmailServiceNew.SendMailGoogleSmtp(
                    gmail,
                    detail.Email,
                    "New order submitted!",
                    body.ToString(),
                    gmail,
                    appPassword
                );

                // Xóa giỏ hàng khỏi Session
                HttpContext.Session.Remove("HoaDon");

                return View("CheckoutCompleted");
            }

            return View(detail);
        }

        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.ID == id);
        }
    }
}
